// Preemptive Strike, the instance (Assault 12; Mamool Ja Training Grounds, instance 6601, !instance 6601), a
// line-for-line port of scripts/zones/Mamool_Ja_Training_Grounds/instances/preemptive_strike.lua (quest rework C5 I2).
// Only the GM !instance command makes this run (no xi.instance.lookup entry and no xi.assault content leads into it;
// ruling D2: ported, every hook waived, the fake checks pin each body). afterInstanceRegister: ASSAULT_START_OFFSET +
// 12 (12) and TIME_TO_COMPLETE. onInstanceCreated would spawn every ID.mob[1] entry and set the Rune of Release and the
// Ancient Lockbox at the run's end (but it raises, see below); onInstanceCreatedCallback sets the requester on the run
// and into the instanced zone. onInstanceTimeUpdate is xi.instance.updateInstanceTime with the zone's texts;
// onInstanceFailure: MISSION_FAILED (10, 10) and 102 for each char; onInstanceProgressUpdate completes the run at 13
// progress or more; onInstanceComplete: RUNE_UNLOCKED_POS (8, 8) for each char, the rune and the lockbox NORMAL.
// onEventUpdate and onEventFinish are empty functions (fields the engine's event fallback finds, so the zone's Zone.lua
// is not asked). Kept as the Lua has it: instance:getTimeLimit() / 60 is a Lua division, here an int one; the mobs are
// ID.mob[1], not ID.mob[12], and ID.mob[1] is nil (scripts/zones/Mamool_Ja_Training_Grounds/IDs.lua has only [12]), so
// onInstanceCreated always raises at pairs(nil) (ZonePairs throws on a nil table) before any mob spawns or the rune and
// the lockbox move; each progress step at 13 or more completes the run again.
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.MamoolJaTrainingGrounds
{
    public sealed class PreemptiveStrike : InstanceScript
    {
        public PreemptiveStrike() : base(6601, "Mamool_Ja_Training_Grounds", "preemptive_strike") { }

        // xi.status.NORMAL (scripts/enum/status.codegen.lua:7)
        public const int StatusNormal = 0;
        // onInstanceCreated's setPos of the Rune of Release and of the Ancient Lockbox
        public const double RuneX = -57, RuneY = 1, RuneZ = -101;
        public const int RuneRot = 49;
        public const double BoxX = -57, BoxY = 1, BoxZ = -104;
        public const int BoxRot = 49;

        // ID.npc.<key> (zones[xi.zone.MAMOOL_JA_TRAINING_GROUNDS]); nil raises
        static int NpcId(IInstanceContext q, string key) =>
            q.Engine.ZoneValue(Zone.MamoolJaTrainingGrounds, "npc", key) ??
            throw new System.InvalidOperationException($"ID.npc.{key} is nil");

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Player.MessageSpecial(q.Text.Id(Text.MamoolJaTrainingGrounds.ASSAULT_START_OFFSET) + 12, 12);
            q.Player.MessageSpecial(q.Text.Id(Text.MamoolJaTrainingGrounds.TIME_TO_COMPLETE), instance.TimeLimit / 60);
        }

        public override void OnInstanceCreated(IInstanceContext q)
        {
            foreach (var v in q.Engine.ZonePairs(Zone.MamoolJaTrainingGrounds, "mob", 1))
            {
                q.Engine.SpawnMob(v, q.Instance);
            }

            q.Engine.NpcById(NpcId(q, "RUNE_OF_RELEASE"), q.Instance).SetPos(RuneX, RuneY, RuneZ, RuneRot);
            q.Engine.NpcById(NpcId(q, "ANCIENT_LOCKBOX"), q.Instance).SetPos(BoxX, BoxY, BoxZ, BoxRot);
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
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.MamoolJaTrainingGrounds);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.MamoolJaTrainingGrounds.MISSION_FAILED), 10, 10);
                v.StartEvent(102);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress >= 13)
            {
                q.Instance.Complete();
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.MamoolJaTrainingGrounds.RUNE_UNLOCKED_POS), 8, 8);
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
