using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Server;
using Server.Items;

namespace Server.Custom.Transmog
{
    public enum TransmogCategory
    {
        Armor = 0,
        Clothing = 1
    }

    public static class TransmogSystem
    {
        private static readonly string SavePath = Path.Combine(Core.BaseDirectory, "Saves", "Transmog", "TransmogData.bin");

        // Cost in TransmogSlime to apply an appearance
        public const int ApplyCost = 1;

        // Player Serial -> Category (Armor/Clothing) -> Layer -> Set of unlocked ItemIDs
        private static readonly Dictionary<Serial, Dictionary<TransmogCategory, Dictionary<Layer, HashSet<int>>>> _collections =
            new Dictionary<Serial, Dictionary<TransmogCategory, Dictionary<Layer, HashSet<int>>>>();

        // Item Serial -> Original ItemID (so players can revert)
        private static readonly Dictionary<Serial, int> _originalItemIDs =
            new Dictionary<Serial, int>();

        // Supported wearable layers for the book UI
        // Note: In UO/ServUO, Plate/Leather/Bone/Chain/Ringmail legs all use Layer.Pants.
        // Any rare Layer.InnerLegs item is automatically mapped to Layer.Pants below,
        // while Armor and Clothing are kept completely separate via TransmogCategory.
        public static readonly Layer[] SupportedLayers = new Layer[]
        {
            Layer.Helm,
            Layer.Neck,
            Layer.InnerTorso,
            Layer.MiddleTorso,
            Layer.OuterTorso,
            Layer.Arms,
            Layer.Gloves,
            Layer.Pants,
            Layer.OuterLegs,
            Layer.Shoes,
            Layer.Cloak,
            Layer.Waist,
            Layer.Shirt
        };

        public static Layer NormalizeLayer(Layer layer)
        {
            if (layer == Layer.InnerLegs)
                return Layer.Pants;
            return layer;
        }

        public static bool TryGetCategory(Item item, out TransmogCategory category)
        {
            if (item is BaseArmor)
            {
                category = TransmogCategory.Armor;
                return true;
            }
            if (item is BaseClothing)
            {
                category = TransmogCategory.Clothing;
                return true;
            }
            category = TransmogCategory.Armor;
            return false;
        }

        public static string GetLayerName(Layer layer)
        {
            switch (NormalizeLayer(layer))
            {
                case Layer.Helm: return "Helm / Hat";
                case Layer.Neck: return "Neck / Gorget";
                case Layer.InnerTorso: return "Chest (Armor)";
                case Layer.MiddleTorso: return "Tunic / Surcoat";
                case Layer.OuterTorso: return "Robe / Outer";
                case Layer.Arms: return "Arms / Sleeves";
                case Layer.Gloves: return "Gloves";
                case Layer.Pants: return "Legs / Pants";
                case Layer.OuterLegs: return "Skirt / Apron";
                case Layer.Shoes: return "Boots / Shoes";
                case Layer.Cloak: return "Cloak";
                case Layer.Waist: return "Belt / Sash";
                case Layer.Shirt: return "Shirt";
                default: return layer.ToString();
            }
        }

        public static void Configure()
        {
            EventSink.WorldSave += OnSave;
            EventSink.WorldLoad += OnLoad;
        }

        public static bool IsValidLayer(Layer layer)
        {
            Layer norm = NormalizeLayer(layer);
            for (int i = 0; i < SupportedLayers.Length; i++)
            {
                if (SupportedLayers[i] == norm)
                    return true;
            }
            return false;
        }

        public static bool HasUnlocked(Mobile m, TransmogCategory category, Layer layer, int itemID)
        {
            if (m == null) return false;
            Layer norm = NormalizeLayer(layer);

            if (_collections.TryGetValue(m.Serial, out var catMap))
            {
                if (catMap.TryGetValue(category, out var layerMap))
                {
                    if (layerMap.TryGetValue(norm, out var set))
                        return set.Contains(itemID);
                }
            }
            return false;
        }

        public static bool UnlockAppearance(Mobile m, Item item)
        {
            if (m == null || item == null) return false;
            if (!TryGetCategory(item, out TransmogCategory category)) return false;
            if (!IsValidLayer(item.Layer)) return false;

            Layer norm = NormalizeLayer(item.Layer);

            if (!_collections.TryGetValue(m.Serial, out var catMap))
            {
                catMap = new Dictionary<TransmogCategory, Dictionary<Layer, HashSet<int>>>();
                _collections[m.Serial] = catMap;
            }

            if (!catMap.TryGetValue(category, out var layerMap))
            {
                layerMap = new Dictionary<Layer, HashSet<int>>();
                catMap[category] = layerMap;
            }

            if (!layerMap.TryGetValue(norm, out var set))
            {
                set = new HashSet<int>();
                layerMap[norm] = set;
            }

            // Always learn the item's current visual ItemID (or original if it was transmogged)
            int targetID = GetOriginalItemID(item);
            return set.Add(targetID);
        }

        public static List<int> GetUnlockedForLayer(Mobile m, TransmogCategory category, Layer layer)
        {
            var result = new List<int>();
            if (m == null) return result;
            Layer norm = NormalizeLayer(layer);

            if (_collections.TryGetValue(m.Serial, out var catMap))
            {
                if (catMap.TryGetValue(category, out var layerMap))
                {
                    if (layerMap.TryGetValue(norm, out var set))
                    {
                        result.AddRange(set);
                        result.Sort();
                    }
                }
            }
            return result;
        }

        public static int ClearCollection(Mobile m)
        {
            if (m == null) return 0;

            int removed = 0;
            if (_collections.TryGetValue(m.Serial, out var catMap))
            {
                foreach (var layerMap in catMap.Values)
                {
                    foreach (var set in layerMap.Values)
                    {
                        removed += set.Count;
                    }
                }
                _collections.Remove(m.Serial);
            }
            return removed;
        }

        public static int GetOriginalItemID(Item item)
        {
            if (item == null) return 0;
            if (_originalItemIDs.TryGetValue(item.Serial, out int origID))
                return origID;
            return item.ItemID;
        }

        public static bool IsTransmogged(Item item)
        {
            if (item == null) return false;
            return _originalItemIDs.ContainsKey(item.Serial);
        }

        public static bool ApplyTransmog(Mobile from, Item target, int newItemID)
        {
            if (from == null || target == null || target.Deleted) return false;

            // Check cost
            if (ApplyCost > 0)
            {
                if (from.Backpack == null || !from.Backpack.ConsumeTotal(typeof(TransmogSlime), ApplyCost))
                {
                    from.SendMessage(33, "You need {0} Transmog Slime in your backpack to apply an appearance.", ApplyCost);
                    return false;
                }
            }

            if (!_originalItemIDs.ContainsKey(target.Serial))
            {
                _originalItemIDs[target.Serial] = target.ItemID;

                // Lock the original weight so it doesn't inherit the new ItemID's tiledata weight
                target.Weight = target.Weight;

                // Lock the original name if the item doesn't already have a custom Name
                if (string.IsNullOrEmpty(target.Name))
                {
                    target.Name = GetDefaultDisplayName(target);
                }
            }

            // Only change ItemID — Hue, Name, Weight, and stats stay untouched
            target.ItemID = newItemID;
            target.InvalidateProperties();

            from.FixedParticles(0x373A, 10, 15, 5018, EffectLayer.Waist);
            from.PlaySound(0x1FA);
            from.SendMessage(68, "Appearance applied! Your item's name, weight, hue, and stats remain unchanged.");
            return true;
        }

        private static string GetDefaultDisplayName(Item item)
        {
            if (item == null) return null;

            // Grab the clean human-readable name from TileData (e.g., "plate chest" -> "Plate Chest")
            string tileName = item.ItemData.Name;
            if (!string.IsNullOrEmpty(tileName))
            {
                return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(tileName.Trim());
            }

            return null;
        }

        public static bool RevertTransmog(Mobile from, Item target)
        {
            if (from == null || target == null || target.Deleted) return false;

            if (_originalItemIDs.TryGetValue(target.Serial, out int origID))
            {
                target.ItemID = origID;
                _originalItemIDs.Remove(target.Serial);
                target.InvalidateProperties();

                from.PlaySound(0x1F5);
                from.SendMessage(68, "Your item has been restored to its original appearance.");
                return true;
            }

            from.SendMessage(33, "That item is not currently transmogged.");
            return false;
        }

        private static void OnSave(WorldSaveEventArgs e)
        {
            try
            {
                string dir = Path.GetDirectoryName(SavePath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                using (var fs = new FileStream(SavePath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new BinaryWriter(fs))
                {
                    writer.Write(1); // version 1: separated Armor & Clothing categories

                    // Save collections
                    writer.Write(_collections.Count);
                    foreach (var kvp in _collections)
                    {
                        writer.Write(kvp.Key.Value);
                        writer.Write(kvp.Value.Count);
                        foreach (var catKvp in kvp.Value)
                        {
                            writer.Write((int)catKvp.Key);
                            writer.Write(catKvp.Value.Count);
                            foreach (var layerKvp in catKvp.Value)
                            {
                                writer.Write((int)layerKvp.Key);
                                writer.Write(layerKvp.Value.Count);
                                foreach (int id in layerKvp.Value)
                                {
                                    writer.Write(id);
                                }
                            }
                        }
                    }

                    // Save original ItemIDs
                    writer.Write(_originalItemIDs.Count);
                    foreach (var kvp in _originalItemIDs)
                    {
                        writer.Write(kvp.Key.Value);
                        writer.Write(kvp.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TransmogSystem Save Error: {0}", ex.Message);
            }
        }

        private static void OnLoad()
        {
            if (!File.Exists(SavePath))
                return;

            try
            {
                using (var fs = new FileStream(SavePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var reader = new BinaryReader(fs))
                {
                    int version = reader.ReadInt32();

                    _collections.Clear();
                    int playerCount = reader.ReadInt32();

                    if (version == 0)
                    {
                        // Legacy format had no category split; place old entries under Armor
                        for (int i = 0; i < playerCount; i++)
                        {
                            Serial pSerial = reader.ReadInt32();
                            int layerCount = reader.ReadInt32();
                            var catMap = new Dictionary<TransmogCategory, Dictionary<Layer, HashSet<int>>>();
                            var layerMap = new Dictionary<Layer, HashSet<int>>();
                            for (int j = 0; j < layerCount; j++)
                            {
                                Layer layer = NormalizeLayer((Layer)reader.ReadInt32());
                                int idCount = reader.ReadInt32();
                                if (!layerMap.TryGetValue(layer, out var set))
                                {
                                    set = new HashSet<int>();
                                    layerMap[layer] = set;
                                }
                                for (int k = 0; k < idCount; k++)
                                {
                                    set.Add(reader.ReadInt32());
                                }
                            }
                            catMap[TransmogCategory.Armor] = layerMap;
                            _collections[pSerial] = catMap;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < playerCount; i++)
                        {
                            Serial pSerial = reader.ReadInt32();
                            int catCount = reader.ReadInt32();
                            var catMap = new Dictionary<TransmogCategory, Dictionary<Layer, HashSet<int>>>();
                            for (int c = 0; c < catCount; c++)
                            {
                                TransmogCategory category = (TransmogCategory)reader.ReadInt32();
                                int layerCount = reader.ReadInt32();
                                var layerMap = new Dictionary<Layer, HashSet<int>>();
                                for (int j = 0; j < layerCount; j++)
                                {
                                    Layer layer = NormalizeLayer((Layer)reader.ReadInt32());
                                    int idCount = reader.ReadInt32();
                                    if (!layerMap.TryGetValue(layer, out var set))
                                    {
                                        set = new HashSet<int>();
                                        layerMap[layer] = set;
                                    }
                                    for (int k = 0; k < idCount; k++)
                                    {
                                        set.Add(reader.ReadInt32());
                                    }
                                }
                                catMap[category] = layerMap;
                            }
                            _collections[pSerial] = catMap;
                        }
                    }

                    _originalItemIDs.Clear();
                    int itemCount = reader.ReadInt32();
                    for (int i = 0; i < itemCount; i++)
                    {
                        Serial iSerial = reader.ReadInt32();
                        int origID = reader.ReadInt32();
                        _originalItemIDs[iSerial] = origID;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TransmogSystem Load Error: {0}", ex.Message);
            }
        }
    }
}
