using System;
using Server;
using Server.Items;
using Server.Targeting;

namespace Server.Custom.Transmog
{
    public class TransmogBook : Item
    {
        private Mobile _owner;

        [CommandProperty(AccessLevel.GameMaster)]
        public Mobile Owner
        {
            get => _owner;
            set
            {
                _owner = value;
                InvalidateProperties();
            }
        }

        [Constructable]
        public TransmogBook() : base(0x2253)
        {
            Name = "Tome of Appearances";
            Hue = 1153;
            Weight = 1.0;
            LootType = LootType.Blessed;
        }

        public TransmogBook(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            if (_owner != null)
                list.Add(1060658, "Bound to\t{0}", _owner.Name);
            else
                list.Add("Unbound (Double-click to bind)");
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!IsChildOf(from.Backpack))
            {
                from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                return;
            }

            // Bind on first use
            if (_owner == null)
            {
                _owner = from;
                InvalidateProperties();
                from.SendMessage(68, "This Tome of Appearances is now bound to {0}.", from.Name);
            }
            else if (_owner != from)
            {
                from.SendMessage(33, "This tome is bound to {0} and cannot be used by you.", _owner.Name);
                return;
            }

            from.CloseGump(typeof(TransmogGump));
            from.SendGump(new TransmogGump(from, this, TransmogCategory.Armor, Layer.InnerTorso, 0));
        }

        public void BeginLearnTarget(Mobile from)
        {
            if (_owner != from) return;
            from.SendMessage(68, "Target an armor or clothing piece in your backpack to absorb its appearance. (This will CONSUME the item!)");
            from.Target = new LearnAppearanceTarget(this);
        }

        public void BeginApplyTarget(Mobile from, TransmogCategory category, Layer layer, int itemID)
        {
            if (_owner != from) return;
            from.SendMessage(68, "Target the {0} item in your backpack or equipped on you to apply this appearance. (Costs {1} Transmog Slime)",
                category == TransmogCategory.Armor ? "armor" : "clothing", TransmogSystem.ApplyCost);
            from.Target = new ApplyAppearanceTarget(this, category, layer, itemID);
        }

        public void BeginRevertTarget(Mobile from)
        {
            if (_owner != from) return;
            from.SendMessage(68, "Target a transmogged item to restore its original appearance.");
            from.Target = new RevertAppearanceTarget(this);
        }

        private class LearnAppearanceTarget : Target
        {
            private readonly TransmogBook _book;

            public LearnAppearanceTarget(TransmogBook book) : base(1, false, TargetFlags.None)
            {
                _book = book;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (_book.Deleted || !_book.IsChildOf(from.Backpack)) return;

                if (!(targeted is Item item))
                {
                    from.SendMessage(33, "You can only learn appearances from armor or clothing.");
                    return;
                }

                if (!item.IsChildOf(from.Backpack))
                {
                    from.SendMessage(33, "The item must be in your backpack.");
                    return;
                }

                if (!TransmogSystem.TryGetCategory(item, out TransmogCategory category))
                {
                    from.SendMessage(33, "That is not a valid piece of armor or clothing.");
                    return;
                }

                if (!TransmogSystem.IsValidLayer(item.Layer))
                {
                    from.SendMessage(33, "That item's layer is not supported by the Tome of Appearances.");
                    return;
                }

                if (TransmogSystem.UnlockAppearance(from, item))
                {
                    Layer learnedLayer = TransmogSystem.NormalizeLayer(item.Layer);
                    from.PlaySound(0x1F7);
                    from.FixedParticles(0x375A, 9, 20, 5027, EffectLayer.Waist);
                    from.SendMessage(68, "You absorbed the {0} appearance into your tome! The item was consumed.",
                        category == TransmogCategory.Armor ? "armor" : "clothing");
                    item.Delete();

                    from.CloseGump(typeof(TransmogGump));
                    from.SendGump(new TransmogGump(from, _book, category, learnedLayer, 0));
                }
                else
                {
                    from.SendMessage(33, "You have already learned that appearance!");
                }
            }
        }

        private class ApplyAppearanceTarget : Target
        {
            private readonly TransmogBook _book;
            private readonly TransmogCategory _category;
            private readonly Layer _layer;
            private readonly int _itemID;

            public ApplyAppearanceTarget(TransmogBook book, TransmogCategory category, Layer layer, int itemID) : base(1, false, TargetFlags.None)
            {
                _book = book;
                _category = category;
                _layer = TransmogSystem.NormalizeLayer(layer);
                _itemID = itemID;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (_book.Deleted || !_book.IsChildOf(from.Backpack)) return;

                if (!(targeted is Item item))
                {
                    from.SendMessage(33, "That is not a valid item.");
                    return;
                }

                bool inPack = item.IsChildOf(from.Backpack);
                bool equipped = item.Parent == from;

                if (!inPack && !equipped)
                {
                    from.SendMessage(33, "The item must be in your backpack or equipped on you.");
                    return;
                }

                if (!TransmogSystem.TryGetCategory(item, out TransmogCategory targetCategory))
                {
                    from.SendMessage(33, "You can only transmog armor or clothing.");
                    return;
                }

                if (targetCategory != _category)
                {
                    from.SendMessage(33, "You can only apply {0} appearances to {0} items.",
                        _category == TransmogCategory.Armor ? "armor" : "clothing");
                    return;
                }

                if (TransmogSystem.NormalizeLayer(item.Layer) != _layer)
                {
                    from.SendMessage(33, "That item does not match the selected slot ({0}).", TransmogSystem.GetLayerName(_layer));
                    return;
                }

                TransmogSystem.ApplyTransmog(from, item, _itemID);
                from.CloseGump(typeof(TransmogGump));
                from.SendGump(new TransmogGump(from, _book, _category, _layer, 0));
            }
        }

        private class RevertAppearanceTarget : Target
        {
            private readonly TransmogBook _book;

            public RevertAppearanceTarget(TransmogBook book) : base(1, false, TargetFlags.None)
            {
                _book = book;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (_book.Deleted || !_book.IsChildOf(from.Backpack)) return;

                if (targeted is Item item && (item.IsChildOf(from.Backpack) || item.Parent == from))
                {
                    TransmogSystem.RevertTransmog(from, item);
                }
                else
                {
                    from.SendMessage(33, "Target an item in your backpack or equipped on you.");
                }
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
            writer.Write(_owner);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            _owner = reader.ReadMobile();
        }
    }
}
