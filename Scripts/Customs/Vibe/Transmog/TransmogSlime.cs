using System;
using Server;

namespace Server.Custom.Transmog
{
    public class TransmogSlime : Item
    {
        [Constructable]
        public TransmogSlime() : this(1)
        {
        }

        [Constructable]
        public TransmogSlime(int amount) : base(0xF8E) // Slime / glob graphic
        {
            Name = "Transmog Slime";
            Hue = 1272; // Shimmering arcane green
            Stackable = true;
            Amount = amount;
            Weight = 0.1;
        }

        public TransmogSlime(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("Used with a Tome of Appearances");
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
