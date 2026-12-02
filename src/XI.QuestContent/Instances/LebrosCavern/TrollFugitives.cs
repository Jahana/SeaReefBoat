// Troll Fugitives, the instance (Assault 23; Lebros Cavern, instance 6302, !instance 6302), a line-for-line port of
// scripts/zones/Lebros_Cavern/instances/troll_fugitives.lua (quest rework C5 I2). Only the GM !instance command makes
// this run (no xi.instance.lookup entry and no xi.assault content leads into it; ruling D2: ported, every hook waived,
// the fake checks pin each body). afterInstanceRegister: ASSAULT_START_OFFSET + 23 (23) and TIME_TO_COMPLETE.
// onInstanceCreated would spawn every ID.mob[23] entry and set the Rune of Release and the Ancient Lockbox, each when
// the run has it (but it raises, see below); onInstanceCreatedCallback sets the requester on the run and into the
// instanced zone. onInstanceTimeUpdate is xi.instance.updateInstanceTime with Lebros Cavern's texts; onInstanceFailure:
// MISSION_FAILED (10, 10) and 102 for each char; onInstanceProgressUpdate completes the run at 15 progress or more;
// onInstanceComplete: RUNE_UNLOCKED_POS (8, 8) for each char, the rune and the lockbox (each when there) NORMAL.
// onEventUpdate and onEventFinish are empty functions (fields the engine's event fallback finds, so Lebros Cavern's
// Zone.lua is not asked). Kept as the Lua has it: instance:getTimeLimit() / 60 is a Lua division, here an int one
// (whole and the same); each progress step at 15 or more completes the run again (a new onInstanceComplete);
// onInstanceCreated always raises: ID.mob[23] is { MOBS_START = { ... } } (scripts/zones/Lebros_Cavern/IDs.lua), so
// pairs hands SpawnMob a table and the call raises (ZonePairs throws on the non-number entry) before any mob spawns,
// and the rune and the lockbox are never set.
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.LebrosCavern
{
    public sealed class TrollFugitives : InstanceScript
    {
        public TrollFugitives() : base(6302, "Lebros_Cavern", "troll_fugitives") { }

        // xi.status.NORMAL (scripts/enum/status.codegen.lua:7)
        public const int StatusNormal = 0;
        // onInstanceCreated's setPos of the Rune of Release and of the Ancient Lockbox
        public const double RuneX = -376.272, RuneY = -9.893, RuneZ = 89.189;
        public const int RuneRot = 0;
        public const double BoxX = -384.097, BoxY = -10, BoxZ = 84.954;
        public const int BoxRot = 49;

        // ID.npc.<key> (zones[xi.zone.LEBROS_CAVERN]); nil raises
        static int NpcId(IInstanceContext q, string key) =>
            q.Engine.ZoneValue(Zone.LebrosCavern, "npc", key) ??
            throw new System.InvalidOperationException($"ID.npc.{key} is nil");

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Player.MessageSpecial(q.Text.Id(Text.LebrosCavern.ASSAULT_START_OFFSET) + 23, 23);
            q.Player.MessageSpecial(q.Text.Id(Text.LebrosCavern.TIME_TO_COMPLETE), instance.TimeLimit / 60);
        }

        public override void OnInstanceCreated(IInstanceContext q)
        {
            foreach (var v in q.Engine.ZonePairs(Zone.LebrosCavern, "mob", 23))
            {
                q.Engine.SpawnMob(v, q.Instance);
            }

            var rune = q.Engine.NpcById(NpcId(q, "RUNE_OF_RELEASE"), q.Instance);
            var box = q.Engine.NpcById(NpcId(q, "ANCIENT_LOCKBOX"), q.Instance);

            if (rune != null)
            {
                rune.SetPos(RuneX, RuneY, RuneZ, RuneRot);
            }

            if (box != null)
            {
                box.SetPos(BoxX, BoxY, BoxZ, BoxRot);
            }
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
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.LebrosCavern);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.LebrosCavern.MISSION_FAILED), 10, 10);
                v.StartEvent(102);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress >= 15)
            {
                q.Instance.Complete();
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.LebrosCavern.RUNE_UNLOCKED_POS), 8, 8);
            }

            var rune = q.Engine.NpcById(NpcId(q, "RUNE_OF_RELEASE"), q.Instance);
            var box = q.Engine.NpcById(NpcId(q, "ANCIENT_LOCKBOX"), q.Instance);

            if (rune != null)
            {
                rune.SetStatus(StatusNormal);
            }

            if (box != null)
            {
                box.SetStatus(StatusNormal);
            }
        }

        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
        }
    }
}
