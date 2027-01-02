using System;
using Server;
using Server.Gumps;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    public class CustomItemVendorStone : Item
    {
        public class VendorEntry
        {
            public string Name { get; private set; }
            public int Price { get; private set; }
            public Func<Item> Factory { get; private set; }

            public VendorEntry(string name, int price, Func<Item> factory)
            {
                Name = name;
                Price = price;
                Factory = factory;
            }
        }

        // All items are set to 0 (Free). Change any 0 to a gp amount if you want to charge later.
        public static readonly VendorEntry[] Entries = new VendorEntry[]
        {
            new VendorEntry("Ankh Of Devotion", 0, delegate { return new AnkhOfDevotion(); }),
            new VendorEntry("Ankou's Soul Binder", 0, delegate { return new AnkousSoulBinder(); }),
            new VendorEntry("Artio's Vine Wrap", 0, delegate { return new ArtiosVineWrap(); }),
            new VendorEntry("Azarok's Leggings (Studded)", 0, delegate { return new AzaroksStuddedLegs(); }),
            new VendorEntry("Azarok's Legplates", 0, delegate { return new AzaroksLegplates(); }),
            new VendorEntry("Balron Bone Armor", 0, delegate { return new BalronBoneArmor(); }),
            new VendorEntry("Bo Staff", 0, delegate { return new BoStaff(); }),
            new VendorEntry("Bogling Hide Mukluks", 0, delegate { return new BoglingHideMukluks(); }),
            new VendorEntry("Dupre's Sigil", 0, delegate { return new DupresSigil(); }),
            new VendorEntry("Enchanted Soulstone Vessel", 0, delegate { return new EnchantedSoulstoneVessel(); }),
            new VendorEntry("Escrima", 0, delegate { return new Escrima(); }),
            new VendorEntry("Feudal Ghostwalkers", 0, delegate { return new FeudalGhostwalkers(); }),
            new VendorEntry("Gargish Ankou's Soul Binder", 0, delegate { return new GargishAnkousSoulBinder(); }),
            new VendorEntry("Gargish Azarok's Legplates", 0, delegate { return new GargishAzaroksLegplates(); }),
            new VendorEntry("Gargish Azarok's Stone Leggings", 0, delegate { return new GargishAzaroksStoneLegs(); }),
            new VendorEntry("Gargish Balron Bone Armor", 0, delegate { return new GargishBalronBoneArmor(); }),
            new VendorEntry("Gargish Bogling Hide Mukluks", 0, delegate { return new GargishBoglingHideMukluks(); }),
            new VendorEntry("Gargish Bokuto", 0, delegate { return new GargishBokuto(); }),
            new VendorEntry("Gargish Feudal Ghostwalkers", 0, delegate { return new GargishFeudalGhostwalkers(); }),
            new VendorEntry("Gargish General Lethe's Epaulettes", 0, delegate { return new GargishGeneralLethesEpaulettes(); }),
            new VendorEntry("Gargish Lord Morphius' Epaulettes", 0, delegate { return new GargishLordMorphiusEpaulettes(); }),
            new VendorEntry("Gargish Mushroom Apron", 0, delegate { return new GargishMushroomApron(); }),
            new VendorEntry("Gargish Otsuchi", 0, delegate { return new GargishOtsuchi(); }),
            new VendorEntry("Gargish Riftbreaker Wing", 0, delegate { return new GargishRiftbreakerWing(); }),
            new VendorEntry("Gargish Scabbard of Juo'nar", 0, delegate { return new GargishScabbardOfJuonar(); }),
            new VendorEntry("Gargish Sentinel's Necklace", 0, delegate { return new SentinelsNecklace(); }),
            new VendorEntry("Gargish Serpent Skin Wing Armor", 0, delegate { return new GargishSerpentSkinWingArmor(); }),
            new VendorEntry("Gargish Shadowbane Epaulettes", 0, delegate { return new GargishShadowbaneEpaulettes(); }),
            new VendorEntry("Gargish Shugenja's Raiment", 0, delegate { return new GargishShugenjasRaiment(); }),
            new VendorEntry("Gargish Solaria's Secret Poisons", 0, delegate { return new GargishSolariasSecretPoisons(); }),
            new VendorEntry("Gargish Tanto", 0, delegate { return new GargishTanto(); }),
            new VendorEntry("Gargish Umbrascale Champion's Aegis", 0, delegate { return new GargishUmbrascaleChampionsAegis(); }),
            new VendorEntry("Gargish Voidwoven Strand", 0, delegate { return new GargishVoidwovenStrand(); }),
            new VendorEntry("General Lethe's Epaulettes", 0, delegate { return new GeneralLethesEpaulettes(); }),
            new VendorEntry("Hexweaver's Idol", 0, delegate { return new HexweaversIdol(); }),
            new VendorEntry("Lord Morphius' Epaulettes", 0, delegate { return new LordMorphiusEpaulettes(); }),
            new VendorEntry("Mantle of the Archlich", 0, delegate { return new MantleOfTheArchlich(); }),
            new VendorEntry("Mushroom Apron", 0, delegate { return new MushroomApron(); }),
            new VendorEntry("Reagent Bag", 0, delegate { return new ReagentBag(); }),
            new VendorEntry("Riftbreaker Quiver", 0, delegate { return new RiftbreakerQuiver(); }),
            new VendorEntry("Riftwarden's Pendant", 0, delegate { return new RiftwardensPendant(); }),
            new VendorEntry("Rune Mailbox", 0, delegate { return new RuneMailbox(); }),
            new VendorEntry("Scabbard of Juo'nar", 0, delegate { return new ScabbardOfJuonar(); }),
            new VendorEntry("Sentinel's Mempo", 0, delegate { return new SentinelsMempo(); }),
            new VendorEntry("Serpent Skin Quiver", 0, delegate { return new SerpentSkinQuiver(); }),
            new VendorEntry("Shadowbane Epaulettes", 0, delegate { return new ShadowbaneEpaulettes(); }),
            new VendorEntry("Shugenja's Raiment", 0, delegate { return new ShugenjasRaiment(); }),
            new VendorEntry("Solaria's Secret Poisons", 0, delegate { return new SolariasSecretPoisons(); }),
            new VendorEntry("Storm Lord's Steel", 0, delegate { return new StormLordsSteel(); }),
            new VendorEntry("Tabard", 0, delegate { return new Tabard(); }),
            new VendorEntry("Tabard Of The False Prophet", 0, delegate { return new TabardOfTheFalseProphet(); }),
            new VendorEntry("Tachi", 0, delegate { return new Tachi(); }),
            new VendorEntry("Tanto", 0, delegate { return new Tanto(); }),
            new VendorEntry("Transmogrification Potion", 0, delegate { return new TransmogrificationPotion(); }),
            new VendorEntry("Umbrascale Ceremonial Dress", 0, delegate { return new UmbrascaleCeremonialDress(); }),
            new VendorEntry("Umbrascale Ceremonial Robe", 0, delegate { return new UmbrascaleCeremonialRobe(); }),
            new VendorEntry("Umbrascale Champion's Aegis", 0, delegate { return new UmbrascaleChampionsAegis(); }),
            new VendorEntry("Umbrascale Gargish Ceremonial Dress", 0, delegate { return new UmbrascaleGargishCeremonialDress(); }),
            new VendorEntry("Umbrascale Gargish Ceremonial Robe", 0, delegate { return new UmbrascaleGargishCeremonialRobe(); }),
            new VendorEntry("Veilkeeper's Branch", 0, delegate { return new VeilkeepersBranch(); }),
            new VendorEntry("Voidskipper Boots", 0, delegate { return new VoidskipperBoots(); }),
            new VendorEntry("Voidwoven Strand", 0, delegate { return new VoidwovenStrand(); }),
            new VendorEntry("Weeping Edge", 0, delegate { return new WeepingEdge(); })
        };

        [Constructable]
        public CustomItemVendorStone()
            : base(0xED4)
        {
            Name = "Custom Item Vendor Stone";