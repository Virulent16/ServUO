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
            Hue = 1153;
            Movable = false;
        }

        public CustomItemVendorStone(Serial serial)
            : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            if (!from.InRange(GetWorldLocation(), 2))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            from.CloseGump(typeof(CustomItemVendorStoneGump));
            from.SendGump(new CustomItemVendorStoneGump(from, this, 0));
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class CustomItemVendorStoneGump : Gump
    {
        private const int ItemsPerPage = 12;
        private const int PrevButtonID = 1;
        private const int NextButtonID = 2;

        private readonly CustomItemVendorStone m_Stone;
        private readonly int m_Page;

        public CustomItemVendorStoneGump(Mobile from, CustomItemVendorStone stone)
            : this(from, stone, 0)
        {
        }

        public CustomItemVendorStoneGump(Mobile from, CustomItemVendorStone stone, int page)
            : base(50, 50)
        {
            m_Stone = stone;

            int totalEntries = CustomItemVendorStone.Entries.Length;
            int totalPages = (int)Math.Ceiling(totalEntries / (double)ItemsPerPage);
            if (totalPages < 1)
                totalPages = 1;

            if (page < 0)
                page = 0;
            if (page >= totalPages)
                page = totalPages - 1;

            m_Page = page;

            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            int rowHeight = 32;
            int headerHeight = 68;
            int footerHeight = 46;
            int width = 460;
            int height = headerHeight + (ItemsPerPage * rowHeight) + footerHeight;

            AddPage(0);
            AddBackground(0, 0, width, height, 9270);
            AddHtml(0, 14, width, 24, "<center><basefont color=#FFFFFF>Custom Item Vendor Stone</basefont></center>", false, false);
            AddHtml(0, 38, width, 20, "<center><basefont color=#CCCCCC>Select an item to claim</basefont></center>", false, false);

            int start = m_Page * ItemsPerPage;
            int end = Math.Min(start + ItemsPerPage, totalEntries);
            int y = headerHeight;

            for (int i = start; i < end; i++)
            {
                CustomItemVendorStone.VendorEntry entry = CustomItemVendorStone.Entries[i];

                AddImageTiled(20, y, width - 40, rowHeight - 4, 2624);
                AddAlphaRegion(20, y, width - 40, rowHeight - 4);

                AddHtml(30, y + 4, 290, 22, "<basefont color=#FFFFFF>" + entry.Name + "</basefont>", false, false);
                AddHtml(325, y + 4, 65, 22, string.Format("<basefont color=#FFD700>{0}</basefont>", entry.Price == 0 ? "Free" : entry.Price.ToString("N0") + " gp"), false, false);
                AddButton(394, y + 4, 4005, 4007, 100 + i, GumpButtonType.Reply, 0);

                y += rowHeight;
            }

            int footerY = headerHeight + (ItemsPerPage * rowHeight) + 10;

            if (m_Page > 0)
            {
                AddButton(24, footerY, 4014, 4016, PrevButtonID, GumpButtonType.Reply, 0);
                AddHtml(60, footerY + 2, 80, 22, "<basefont color=#FFFFFF>Previous</basefont>", false, false);
            }

            AddHtml(0, footerY + 2, width, 22, string.Format("<center><basefont color=#CCCCCC>Page {0} of {1}</basefont></center>", m_Page + 1, totalPages), false, false);

            if (m_Page < totalPages - 1)
            {
                AddHtml(width - 108, footerY + 2, 50, 22, "<basefont color=#FFFFFF>Next</basefont>", false, false);
                AddButton(width - 58, footerY, 4005, 4007, NextButtonID, GumpButtonType.Reply, 0);
            }
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            Mobile from = sender.Mobile;

            if (from == null || from.Deleted || m_Stone == null || m_Stone.Deleted)
                return;

            if (info.ButtonID == PrevButtonID)
            {
                from.SendGump(new CustomItemVendorStoneGump(from, m_Stone, m_Page - 1));
                return;
            }

            if (info.ButtonID == NextButtonID)
            {
                from.SendGump(new CustomItemVendorStoneGump(from, m_Stone, m_Page + 1));
                return;
            }

            if (info.ButtonID < 100)
                return;

            int index = info.ButtonID - 100;
            if (index < 0 || index >= CustomItemVendorStone.Entries.Length)
                return;

            if (!from.InRange(m_Stone.GetWorldLocation(), 2))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            if (from.Backpack == null)
            {
                from.SendMessage(0x22, "You must have a backpack to claim items.");
                return;
            }

            CustomItemVendorStone.VendorEntry entry = CustomItemVendorStone.Entries[index];
            int price = entry.Price;

            if (price > 0)
            {
                bool paid = false;

                if (from.Backpack.ConsumeTotal(typeof(Gold), price))
                {
                    paid = true;
                }
                else if (Banker.Withdraw(from, price))
                {
                    paid = true;
                }

                if (!paid)
                {
                    from.SendMessage(0x22, "You need {0:N0} gold in your backpack or bank to buy {1}.", price, entry.Name);
                    from.SendGump(new CustomItemVendorStoneGump(from, m_Stone, m_Page));
                    return;
                }
            }

            Item item = entry.Factory();
            if (item == null)
            {
                from.SendMessage(0x22, "Unable to create that item.");
                return;
            }

            IAccountRestricted restricted = item as IAccountRestricted;
            if (restricted != null && from.Account != null)
            {
                restricted.Account = from.Account.Username;
            }

            if (!from.PlaceInBackpack(item))
            {
                item.MoveToWorld(from.Location, from.Map);
                from.SendMessage(0x35, "Your backpack was full, so your {0} was placed at your feet.", entry.Name);
            }
            else if (price > 0)
            {
                from.SendMessage(0x35, "You purchased {0} for {1:N0} gold.", entry.Name, price);
            }
            else
            {
                from.SendMessage(0x35, "You claimed {0} for free.", entry.Name);
            }

            from.SendGump(new CustomItemVendorStoneGump(from, m_Stone, m_Page));
        }
    }
}