using System;

namespace Server.Items
{
    public class FeudalCloakOfElements : Cloak
    {
        public override bool IsArtifact { get { return true; } }

        [Constructable]
        public FeudalCloakOfElements()
        {
            Name = "Feudal Cloak of Elements";
            Hue = 1160;
            Weight = 4.0;

            switch (Utility.Random(5))
            {
                case 0:
                    SAAbsorptionAttributes.EaterFire = 15;
                    Resistances.Fire = 15;
                    break;
                case 1:
                    SAAbsorptionAttributes.EaterCold = 15;
                    Resistances.Cold = 15;
                    break;
                case 2:
                    SAAbsorptionAttributes.EaterPoison = 15;
                    Resistances.Poison = 15;
                    break;
                case 3:
                    SAAbsorptionAttributes.EaterEnergy = 15;
                    Resistances.Energy = 15;
                    break;
                case 4:
                    SAAbsorptionAttributes.EaterKinetic = 15;
                    Resistances.Physical = 15;
                    break;
            }

            Attributes.RegenHits = 2;
            Attributes.RegenStam = 3;
            Attributes.RegenMana = 2;
        }

        public FeudalCloakOfElements(Serial serial)
            : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }

    public class WingArmorOfElements : GargishLeatherWingArmor
    {
        public override bool IsArtifact { get { return true; } }

        [Constructable]
        public WingArmorOfElements()
        {
            Name = "Wing Armor of Elements";
            Hue = 1160;
            Weight = 2.0;

            switch (Utility.Random(5))
            {
                case 0:
                    AbsorptionAttributes.EaterFire = 15;
                    Resistances.Fire = 15;
                    break;
                case 1:
                    AbsorptionAttributes.EaterCold = 15;
                    Resistances.Cold = 15;
                    break;
                case 2:
                    AbsorptionAttributes.EaterPoison = 15;
                    Resistances.Poison = 15;
                    break;
                case 3:
                    AbsorptionAttributes.EaterEnergy = 15;
                    Resistances.Energy = 15;
                    break;
                case 4:
                    AbsorptionAttributes.EaterKinetic = 15;
                    Resistances.Physical = 15;
                    break;
            }

            Attributes.RegenHits = 2;
            Attributes.RegenStam = 3;
            Attributes.RegenMana = 2;
        }

        public WingArmorOfElements(Serial serial)
            : base(serial)
        {
        }

        public override int InitMinHits { get { return 255; } }
        public override int InitMaxHits { get { return 255; } }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }
}