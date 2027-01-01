using System;

namespace Server.Items
{
    public class Pokedex : BaseEquippableItem
    {
        [Constructable]
        public Pokedex() : base(46381) // Hex equivalent: 0xB52D
        {
            Name = "Pokedex";
            Weight = 1.0;
            Layer = Layer.TwoHanded;
        }

        public Pokedex(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}