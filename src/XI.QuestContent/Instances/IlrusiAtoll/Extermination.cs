// Extermination, the instance (Assault 43; Ilrusi Atoll, instance 5502, !instance 5502), a line-for-line port of
// scripts/zones/Ilrusi_Atoll/instances/extermination.lua (quest rework C5 I2). Only the GM !instance command makes this
// run (no xi.instance.lookup entry and no xi.assault content leads into it; ruling D2: ported, every hook waived, the
// fake checks pin each body). afterInstanceRegister: ASSAULT_43_START (43) and TIME_TO_COMPLETE. onInstanceCreated
// spawns every ID.mob[43] entry, sets the Rune of Release and the Ancient Lockbox at the run's end and closes _1jo,
// _jj3, _jj5 and _jjc (animation 8); onInstanceCreatedCallback sets the requester on the run and into the instanced
// zone. onInstanceTimeUpdate is xi.instance.updateInstanceTime with Ilrusi Atoll's texts; onInstanceFailure:
// MISSION_FAILED (10, 10) and 102 for each char; onInstanceProgressUpdate completes the run at exactly 20 progress;
// onInstanceComplete: RUNE_UNLOCKED_POS (8, 8) for each char, the rune and the lockbox NORMAL. onEventUpdate and
// onEventFinish are empty functions (fields the engine's event fallback finds, so Ilrusi Atoll's Zone.lua is not
// asked). Kept as the Lua has it: instance:getTimeLimit() / 60 is a Lua division, here an int one (the limit is the
// row's minutes times 60, so the quotient is whole and the same).
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.IlrusiAtoll
{
    public sealed class Extermination : InstanceScript
    {
        public Extermination() : base(5502, "Ilrusi_Atoll", "extermination") { }

        // xi.status.NORMAL (scripts/enum/status.codegen.lua:7)
        public const int StatusNormal = 0;
        // onInstanceCreated's setPos of the Rune of Release and of the Ancient Lockbox
        public const double RuneX = 290.857, RuneY = -3.424, RuneZ = 132.339;
        public const int RuneRot = 148;
        public const double BoxX = 293.637, BoxY = -3.376, BoxZ = 130.364;
        public const int BoxRot = 148;

        // ID.npc.<key> (zones[xi.zone.ILRUSI_ATOLL]); nil raises
        static int NpcId(IInstanceContext q, string key) =>
            q.Engine.ZoneValue(Zone.IlrusiAtoll, "npc", key) ??
            throw new System.InvalidOperationException($"ID.npc.{key} is nil");

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);

            q.Player.MessageSpecial(q.Text.Id(Text.IlrusiAtoll.ASSAULT_43_START), 43);
            q.Player.MessageSpecial(q.Text.Id(Text.IlrusiAtoll.TIME_TO_COMPLETE), instance.TimeLimit / 60);
        }

        public override void OnInstanceCreated(IInstanceContext q)
        {
            foreach (var v in q.Engine.ZonePairs(Zone.IlrusiAtoll, "mob", 43))
            {
                q.Engine.SpawnMob(v, q.Instance);
            }

            q.Engine.NpcById(NpcId(q, "RUNE_OF_RELEASE"), q.Instance).SetPos(RuneX, RuneY, RuneZ, RuneRot);
            q.Engine.NpcById(NpcId(q, "ANCIENT_LOCKBOX"), q.Instance).SetPos(BoxX, BoxY, BoxZ, BoxRot);
            q.Engine.NpcById(NpcId(q, "_1jo"), q.Instance).SetAnimation(8);
            q.Engine.NpcById(NpcId(q, "_jj3"), q.Instance).SetAnimation(8);
            q.Engine.NpcById(NpcId(q, "_jj5"), q.Instance).SetAnimation(8);
            q.Engine.NpcById(NpcId(q, "_jjc"), q.Instance).SetAnimation(8);
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q)
        {
            if (q.Instance != null)
            {
                q.Engine.SetInstance(q.Player, q.Instance);
                q.Player.SetPos(0, 0, 0, 0, q.Instance.ZoneId);
            }
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.IlrusiAtoll);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.IlrusiAtoll.MISSION_FAILED), 10, 10);
                v.StartEvent(102);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress == 20)
            {
                q.Instance.Complete();
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.IlrusiAtoll.RUNE_UNLOCKED_POS), 8, 8);
            }

            q.Engine.NpcById(NpcId(q, "RUNE_OF_RELEASE"), q.Instance).SetStatus(StatusNormal);
            q.Engine.NpcById(NpcId(q, "ANCIENT_LOCKBOX"), q.Instance).SetStatus(StatusNormal);
        }

        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
        }
    }
}
