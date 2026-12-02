// Doomvoid, the instance (Ghoyus' Reverie, instance 12900, !instance 12900), a line-for-line port of
// scripts/zones/Ghoyus_Reverie/instances/doomvoid.lua (quest rework C5 I2; the three doomvoid files are the same text).
// Only the GM !instance command makes this run (no lookup entry and no script leads into it; ruling D2: ported, every
// hook waived, the fake checks pin each body). onInstanceCreated, afterInstanceRegister, onInstanceTimeUpdate,
// onInstanceProgressUpdate and onInstanceComplete are empty functions (fields the engine calls);
// onInstanceCreatedCallback sets the requester on the run and into the instanced zone; onInstanceFailure sends every
// char of the run to Mhaura (-34.2, -16, 58, 32).
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.GhoyusReverie
{
    public sealed class Doomvoid : InstanceScript
    {
        public Doomvoid() : base(12900, "Ghoyus_Reverie", "doomvoid") { }

        // onInstanceFailure's setPos: Mhaura (zone 249)
        public const double ExitX = -34.2, ExitY = -16, ExitZ = 58;
        public const int ExitRot = 32, ExitZone = 249;

        public override void OnInstanceCreated(IInstanceContext q)
        {
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q)
        {
            if (q.Instance != null)
            {
                q.Engine.SetInstance(q.Player, q.Instance);
                q.Player.SetPos(0, 0, 0, 0, q.Instance.ZoneId);
            }
        }

        public override void AfterInstanceRegister(IInstanceContext q)
        {
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed)
        {
        }

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();
            foreach (var v in chars)
            {
                v.SetPos(ExitX, ExitY, ExitZ, ExitRot, ExitZone);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
        }
    }
}
