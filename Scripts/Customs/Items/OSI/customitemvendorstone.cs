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
            public int ItemID { get; private set; }
            public int Hue { get; private set; }
            public Func<Item> Factory { get; private set; }

            public VendorEntry(string name, int price, int itemID, int hue, Func<Item> factory)
            {
                Name = name;
                Price = price;
                ItemID = itemID;
                Hue = hue;
                Factory = factory;
            }
        }

        // Edit the prices here whenever you are ready to change them from 1 gp.
        public static readonly VendorEntry[] Entries = new VendorEntry[]
        {
            new VendorEntry("Ankh Of Devotion", 1, 0x99C7, 0x0AC0, delegate { return new AnkhOfDevotion(); }),
            new VendorEntry("Balron Bone Armor", 1, 0x144F, 1109, delegate { return new BalronBoneArmor(); }),
            new VendorEntry("Bogling Hide Mukluks", 1, 0x03FA, 0, delegate { return new BoglingHideMukluks(); }),
            new VendorEntry("Bo Staff", 1, 0xB4C3, 0x002E, delegate { return new BoStaff(); }),
            new VendorEntry("Enchanted Soulstone Vessel", 1, 0xA73F, 0, delegate { return new EnchantedSoulstoneVessel(); }),
            new VendorEntry("Escrima", 1, 0xB4C1, 0x002E, delegate { return new Escrima(); }),
            new VendorEntry("Gargish Bokuto", 1, 0xB4CD, 0x002E, delegate { return new GargishBokuto(); }),
            new VendorEntry("Gargish General Lethe's Epaulettes", 1, 0x9986, 1157, delegate { return new GargishGeneralLethesEpaulettes(); }),
            new VendorEntry("Gargish Lord Morphius' Epaulettes", 1, 0x9986, 1161, delegate { return new GargishLordMorphiusEpaulettes(); }),
            new VendorEntry("Gargish Otsuchi", 1, 0xB4CB, 0x002E, delegate { return new GargishOtsuchi(); }),
            new VendorEntry("Gargish Tanto", 1, 0xB4C9, 0x002E, delegate { return new GargishTanto(); }),
            new VendorEntry("General Lethe's Epaulettes", 1, 0x9985, 1157, delegate { return new GeneralLethesEpaulettes(); }),
            new VendorEntry("Lord Morphius' Epaulettes", 1, 0x9985, 1161, delegate { return new LordMorphiusEpaulettes(); }),
            new VendorEntry("Reagent Bag", 1, 0xE76, 0x48D, delegate { return new ReagentBag(); }),
            new VendorEntry("Tabard", 1, 0xA412, 0, delegate { return new Tabard(); }),
            new VendorEntry("Tachi", 1, 0xB4BF, 0x002E, delegate { return new Tachi(); }),
            new VendorEntry("Tanto", 1, 0xB4C7, 0x002E, delegate { return new Tanto(); }),
            new VendorEntry("Transmogrification Potion", 1, 0xF0E, 1161, delegate { return new TransmogrificationPotion(); })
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
        private const int ItemsPerPage = 9;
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

            int rowHeight = 46;
            int headerHeight = 68;
            int footerHeight = 46;
            int width = 500;
            int height = headerHeight + (ItemsPerPage * rowHeight) + footerHeight;

            AddPage(0);
            AddBackground(0, 0, width, height, 9270);
            AddHtml(0, 14, width, 24, "<center><basefont color=#FFFFFF>Custom Item Vendor Stone</basefont></center>", false, false);
            AddHtml(0, 38, width, 20, "<center><basefont color=#CCCCCC>Select an item to purchase</basefont></center>", false, false);

            int start = m_Page * ItemsPerPage;
            int end = Math.Min(start + ItemsPerPage, totalEntries);
            int y = headerHeight;

            for (int i = start; i < end; i++)
            {
                CustomItemVendorStone.VendorEntry entry = CustomItemVendorStone.Entries[i];

                AddImageTiled(20, y, width - 40, rowHeight - 4, 2624);
                AddAlphaRegion(20, y, width - 40, rowHeight - 4);

                AddItem(28, y + 4, entry.ItemID, entry.Hue);
                AddHtml(88, y + 11, 260, 22, "<basefont color=#FFFFFF>" + entry.Name + "</basefont>", false, false);
                AddHtml(350, y + 11, 78, 22, "<basefont color=#FFD700>" + entry.Price.ToString("N0") + " gp</basefont>", false, false);
                AddButton(434, y + 10, 4005, 4007, 100 + i, GumpButtonType.Reply, 0);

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
                from.SendMessage(0x22, "You must have a backpack to purchase items.");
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
            else
            {
                from.SendMessage(0x35, "You purchased {0} for {1:N0} gold.", entry.Name, price);
            }

            from.SendGump(new CustomItemVendorStoneGump(from, m_Stone, m_Page));
        }
    }
}