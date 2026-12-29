using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Custom.Transmog
{
    [CorpseName("a shifting slime corpse")]
    public class ShiftingSlime : BaseCreature
    {
        private DateTime _nextShift;

        // Body forms it can morph into during combat
        private static readonly int[] ShiftBodies = new int[]
        {
            51,  // Slime
            15,  // Fire Elemental
            16,  // Water Elemental
            14,  // Earth Elemental
            13,  // Air Elemental
            110, // Blood Elemental
            163  // Acid Elemental
        };

        [Constructable]
        public ShiftingSlime()
            : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "a shifting slime";
            Body = 51;
            BaseSoundID = 456;
            Hue = Utility.RandomList(1266, 1272, 1153, 1161, 1175);

            SetStr(250, 320);
            SetDex(90, 120);
            SetInt(100, 140);

            SetHits(350, 450);

            SetDamage(12, 18);

            SetDamageType(ResistanceType.Physical, 40);
            SetDamageType(ResistanceType.Poison, 60);

            SetResistance(ResistanceType.Physical, 40, 50);
            SetResistance(ResistanceType.Fire, 30, 45);
            SetResistance(ResistanceType.Cold, 30, 45);
            SetResistance(ResistanceType.Poison, 80, 90);
            SetResistance(ResistanceType.Energy, 35, 50);

            SetSkill(SkillName.Poisoning, 80.0, 95.0);
            SetSkill(SkillName.MagicResist, 75.0, 90.0);
            SetSkill(SkillName.Tactics, 80.0, 95.0);
            SetSkill(SkillName.Wrestling, 80.0, 95.0);

            Fame = 6500;
            Karma = -6500;
            VirtualArmor = 42;

            _nextShift = DateTime.UtcNow + TimeSpan.FromSeconds(10);
        }

        public ShiftingSlime(Serial serial) : base(serial)
        {
        }

        public override void OnThink()
        {
            base.OnThink();

            if (Combatant != null && DateTime.UtcNow >= _nextShift)
            {
                PerformShift();
                _nextShift = DateTime.UtcNow + TimeSpan.FromSeconds(Utility.RandomMinMax(12, 20));
            }
        }

        private void PerformShift()
        {
            Body = ShiftBodies[Utility.Random(ShiftBodies.Length)];
            Hue = Utility.RandomList(1266, 1272, 1153, 1161, 1175, 1165, 1365);

            FixedParticles(0x3728, 1, 13, 9912, Hue, 0, EffectLayer.Waist);
            PlaySound(0x1FE);
            Say("*shifts and ripples violently*");
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);

            // Always drop 1-3 Transmog Slime
            PackItem(new TransmogSlime(Utility.RandomMinMax(1, 3)));

            // 5% chance to drop an unbound Tome of Appearances
            if (Utility.RandomDouble() < 0.05)
            {
                PackItem(new TransmogBook());
            }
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
            _nextShift = DateTime.UtcNow + TimeSpan.FromSeconds(10);
        }
    }
}
