using System;
using System.Collections.Generic;
using System.Reflection;
using Server;
using Server.Commands;
using Server.Items;
using Server.Mobiles;
using Server.Targeting;

namespace Server.Custom.Transmog
{
    public static class TransmogCommands
    {
        public static void Initialize()
        {
            CommandSystem.Register("TransmogUnlockAll", AccessLevel.GameMaster, new CommandEventHandler(OnUnlockAll));
            CommandSystem.Register("TransmogClear", AccessLevel.GameMaster, new CommandEventHandler(OnClear));
        }

        [Usage("TransmogUnlockAll")]
        [Description("Targets a player or staff member to unlock all BaseArmor and BaseClothing appearances in their Tome of Appearances.")]
        private static void OnUnlockAll(CommandEventArgs e)
        {
            e.Mobile.SendMessage(68, "Target yourself, a player, or a staff member to unlock all transmog appearances.");
            e.Mobile.Target = new TransmogTarget(true);
        }

        [Usage("TransmogClear")]
        [Description("Targets a player or staff member to clear all unlocked transmog appearances.")]
        private static void OnClear(CommandEventArgs e)
        {
            e.Mobile.SendMessage(68, "Target yourself, a player, or a staff member to clear their transmog collection.");
            e.Mobile.Target = new TransmogTarget(false);
        }

        private class TransmogTarget : Target
        {
            private readonly bool _unlockAll;

            public TransmogTarget(bool unlockAll) : base(-1, false, TargetFlags.None)
            {
                _unlockAll = unlockAll;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (!(targeted is Mobile target) || !target.Player)
                {
                    from.SendMessage(33, "Please target a player or staff character.");
                    return;
                }

                if (_unlockAll)
                {
                    UnlockAllFor(from, target);
                }
                else
                {
                    ClearFor(from, target);
                }
            }
        }

        private static void UnlockAllFor(Mobile caller, Mobile target)
        {
            int unlockedCount = 0;
            int checkedCount = 0;

            foreach (Assembly asm in ScriptCompiler.Assemblies)
            {
                foreach (Type t in asm.GetTypes())
                {
                    if (t.IsAbstract) continue;
                    if (!typeof(BaseArmor).IsAssignableFrom(t) && !typeof(BaseClothing).IsAssignableFrom(t))
                        continue;

                    ConstructorInfo ctor = t.GetConstructor(Type.EmptyTypes);
                    if (ctor == null) continue;

                    Item temp = null;
                    try
                    {
                        temp = Activator.CreateInstance(t) as Item;
                        if (temp == null) continue;

                        checkedCount++;
                        if (TransmogSystem.IsValidLayer(temp.Layer) && TransmogSystem.UnlockAppearance(target, temp))
                        {
                            unlockedCount++;
                        }
                    }
                    catch
                    {
                        // Skip any special/broken item constructors safely
                    }
                    finally
                    {
                        if (temp != null && !temp.Deleted)
                        {
                            temp.Delete();
                        }
                    }
                }
            }

            caller.SendMessage(68, "Transmog unlock complete for {0}: Scanned {1} item types and unlocked {2} new appearances.",
                target.Name, checkedCount, unlockedCount);

            if (target != caller)
            {
                target.SendMessage(68, "{0} has unlocked {1} new appearances in your Tome of Appearances.",
                    caller.Name, unlockedCount);
            }
        }

        private static void ClearFor(Mobile caller, Mobile target)
        {
            int removed = TransmogSystem.ClearCollection(target);
            target.CloseGump(typeof(TransmogGump));

            if (removed > 0)
            {
                caller.SendMessage(68, "Cleared {0}'s transmog collection! Removed {1} unlocked appearance(s).",
                    target.Name, removed);

                if (target != caller)
                {
                    target.SendMessage(33, "{0} has cleared your Tome of Appearances collection.", caller.Name);
                }
            }
            else
            {
                caller.SendMessage(33, "{0}'s transmog collection is already empty.", target.Name);
            }
        }
    }
}
