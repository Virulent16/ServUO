using System;
using System.Collections.Generic;
using Server;
using Server.Gumps;
using Server.Network;

namespace Server.Custom.Transmog
{
    public class TransmogGump : Gump
    {
        private readonly Mobile _from;
        private readonly TransmogBook _book;
        private readonly TransmogCategory _category;
        private readonly Layer _selectedLayer;
        private readonly int _page;
        private const int ItemsPerPage = 12; // 4 columns x 3 rows

        public TransmogGump(Mobile from, TransmogBook book, TransmogCategory category, Layer selectedLayer, int page) : base(50, 50)
        {
            _from = from;
            _book = book;
            _category = category;
            _selectedLayer = TransmogSystem.NormalizeLayer(selectedLayer);
            _page = page;

            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);

            // Background frame
            AddBackground(0, 0, 620, 495, 9270);
            AddAlphaRegion(12, 12, 596, 471);

            // Title
            AddHtml(15, 18, 590, 25, "<CENTER><BASEFONT COLOR=#FFD700><B>Tome of Appearances</B></BASEFONT></CENTER>", false, false);

            // Top category tabs: Armor vs Clothing
            bool isArmor = _category == TransmogCategory.Armor;
            AddButton(195, 45, isArmor ? 4006 : 4005, 4007, 10, GumpButtonType.Reply, 0);
            AddHtml(230, 47, 100, 20, string.Format("<BASEFONT COLOR={0}><B>Armor</B></BASEFONT>", isArmor ? "#FFD700" : "#FFFFFF"), false, false);

            AddButton(340, 45, !isArmor ? 4006 : 4005, 4007, 11, GumpButtonType.Reply, 0);
            AddHtml(375, 47, 100, 20, string.Format("<BASEFONT COLOR={0}><B>Clothing</B></BASEFONT>", !isArmor ? "#FFD700" : "#FFFFFF"), false, false);

            // Left panel: Slots
            AddBackground(15, 72, 165, 355, 9350);
            int y = 82;
            for (int i = 0; i < TransmogSystem.SupportedLayers.Length; i++)
            {
                Layer layer = TransmogSystem.SupportedLayers[i];
                bool isSelected = layer == _selectedLayer;
                string label = TransmogSystem.GetLayerName(layer);

                AddButton(22, y, isSelected ? 4006 : 4005, 4007, 100 + i, GumpButtonType.Reply, 0);
                AddHtml(56, y + 2, 120, 20,
                    string.Format("<BASEFONT COLOR={0}>{1}</BASEFONT>", isSelected ? "#FFD700" : "#FFFFFF", label),
                    false, false);

                y += 24;
            }

            // Right panel: Unlocked appearances grid
            AddBackground(190, 72, 415, 355, 9350);
            List<int> unlocked = TransmogSystem.GetUnlockedForLayer(_from, _category, _selectedLayer);

            AddHtml(200, 80, 390, 22,
                string.Format("<CENTER><BASEFONT COLOR=#33CCFF>{0} — {1} ({2} unlocked)</BASEFONT></CENTER>",
                    isArmor ? "Armor" : "Clothing",
                    TransmogSystem.GetLayerName(_selectedLayer),
                    unlocked.Count),
                false, false);

            int startIndex = _page * ItemsPerPage;
            int endIndex = Math.Min(startIndex + ItemsPerPage, unlocked.Count);

            int col = 0;
            int row = 0;
            for (int i = startIndex; i < endIndex; i++)
            {
                int itemID = unlocked[i];
                int boxX = 205 + (col * 98);
                int boxY = 108 + (row * 94);

                AddBackground(boxX, boxY, 90, 88, 9200);
                AddItem(boxX + 20, boxY + 12, itemID, 0);

                // Apply button
                AddButton(boxX + 12, boxY + 62, 247, 248, 1000 + i, GumpButtonType.Reply, 0);

                col++;
                if (col >= 4)
                {
                    col = 0;
                    row++;
                }
            }

            if (unlocked.Count == 0)
            {
                AddHtml(205, 210, 385, 60,
                    string.Format("<CENTER><BASEFONT COLOR=#CCCCCC>No {0} appearances learned for this slot yet.<BR>Click 'Learn New Item' below to absorb one!</BASEFONT></CENTER>",
                        isArmor ? "armor" : "clothing"),
                    false, false);
            }

            // Pagination
            if (_page > 0)
            {
                AddButton(205, 396, 4014, 4016, 20, GumpButtonType.Reply, 0);
                AddLabel(240, 397, 1152, "Previous");
            }
            if (endIndex < unlocked.Count)
            {
                AddButton(560, 396, 4005, 4007, 21, GumpButtonType.Reply, 0);
                AddLabel(520, 397, 1152, "Next");
            }

            // Bottom action bar
            AddButton(20, 442, 4005, 4007, 1, GumpButtonType.Reply, 0);
            AddLabel(55, 443, 68, "Learn New Item (Consumes)");

            AddButton(260, 442, 4017, 4019, 2, GumpButtonType.Reply, 0);
            AddLabel(295, 443, 33, "Revert Item");

            AddHtml(420, 442, 185, 25,
                string.Format("<RIGHT><BASEFONT COLOR=#66FF66>Cost: {0} Slime</BASEFONT></RIGHT>", TransmogSystem.ApplyCost),
                false, false);
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            if (_book == null || _book.Deleted || !_book.IsChildOf(_from.Backpack))
                return;

            int id = info.ButtonID;
            if (id == 0) return;

            if (id == 1) // Learn new item
            {
                _book.BeginLearnTarget(_from);
                return;
            }

            if (id == 2) // Revert item
            {
                _book.BeginRevertTarget(_from);
                return;
            }

            if (id == 10) // Armor tab
            {
                _from.SendGump(new TransmogGump(_from, _book, TransmogCategory.Armor, _selectedLayer, 0));
                return;
            }

            if (id == 11) // Clothing tab
            {
                _from.SendGump(new TransmogGump(_from, _book, TransmogCategory.Clothing, _selectedLayer, 0));
                return;
            }

            if (id == 20 && _page > 0) // Prev page
            {
                _from.SendGump(new TransmogGump(_from, _book, _category, _selectedLayer, _page - 1));
                return;
            }

            if (id == 21) // Next page
            {
                _from.SendGump(new TransmogGump(_from, _book, _category, _selectedLayer, _page + 1));
                return;
            }

            // Slot selection buttons (100+)
            if (id >= 100 && id < 100 + TransmogSystem.SupportedLayers.Length)
            {
                Layer newLayer = TransmogSystem.SupportedLayers[id - 100];
                _from.SendGump(new TransmogGump(_from, _book, _category, newLayer, 0));
                return;
            }

            // Apply appearance buttons (1000+)
            if (id >= 1000)
            {
                int index = id - 1000;
                List<int> unlocked = TransmogSystem.GetUnlockedForLayer(_from, _category, _selectedLayer);
                if (index >= 0 && index < unlocked.Count)
                {
                    int targetItemID = unlocked[index];
                    _book.BeginApplyTarget(_from, _category, _selectedLayer, targetItemID);
                }
            }
        }
    }
}
