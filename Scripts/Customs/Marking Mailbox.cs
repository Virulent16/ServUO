using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Items
{
    [Flipable(0x09AB, 0x09AC)]
    public class RuneMailbox : Container
    {
        [Constructable]
        public RuneMailbox() : base(0x09AB)
        {
            Name = "rune mailbox";
            Weight = 10.0;
        }

        public RuneMailbox(Serial serial) : base(serial)
        {
        }

        public override bool OnDragDrop(Mobile from, Item dropped)
        {
            RecallRune rune = dropped as RecallRune;

            if (rune == null)
            {
                from.SendMessage(
                    0x22,
                    "Only a blank recall rune can be placed in this mailbox."
                );

                return false;
            }

            if (rune.Marked)
            {
                from.SendMessage(
                    0x22,
                    "That rune is already marked."
                );

                return false;
            }

            if (!from.InRange(GetWorldLocation(), 2))
            {
                from.SendMessage(
                    0x22,
                    "You are too far away from the mailbox."
                );

                return false;
            }

            // Mark the rune at the player's current location.
            rune.Mark(from);

            if (!rune.Marked)
            {
                from.SendMessage(
                    0x22,
                    "The rune could not be marked."
                );

                return false;
            }

            if (rune.Name == null || rune.Name.Length == 0)
                rune.Name = "Mailbox Rune";

            if (base.OnDragDrop(from, dropped))
            {
                from.SendMessage(
                    0x59,
                    "The rune has been marked at your current location."
                );

                return true;
            }

            return false;
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);

            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);

            int version = reader.ReadInt();
        }
    }
}