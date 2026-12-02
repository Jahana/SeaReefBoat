// Wamoura Farm Raid, the instance (Assault 27; Lebros Cavern), a line-for-line port of
// scripts/zones/Lebros_Cavern/instances/wamoura_farm_raid.lua (quest rework C5 I2). It has no instance_list row (row
// 6306 is a comment, sql/instance_list.sql:93), so the engine never loads it and no run of it exists, not even through
// the GM !instance command (ruling D2: ported, every hook waived, the fake checks pin each body; InstanceId 0).
// afterInstanceRegister: ASSAULT_START_OFFSET + 27 (27) and TIME_TO_COMPLETE. onInstanceCreated would spawn every
// ID.mob[27] entry (but it raises, see below); onInstanceCreatedCallback sets the requester on the run and into the
// instanced zone. onInstanceTimeUpdate is xi.instance.updateInstanceTime with Lebros Cavern's texts; onInstanceFailure:
// MISSION_FAILED (10, 10) and 102 for each char; onInstanceProgressUpdate completes the run at 15 progress or more;
// onInstanceComplete: RUNE_UNLOCKED_POS (7, 8) for each char, then the Rune of Release and the Ancient Lockbox (each
// when the run has it) set at the run's end and NORMAL. onEventUpdate and onEventFinish are empty functions. Kept as
// the Lua has it: instance:getTimeLimit() / 60 is a Lua division, here an int one; RUNE_UNLOCKED_POS (7, 8) where the
// others send (8, 8); each progress step at 15 or more completes the run again; onInstanceCreated always raises:
// ID.mob[27] is { MOBS_START = { ... } } (scripts/zones/Lebros_Cavern/IDs.lua), so pairs hands SpawnMob a table and the
// call raises (ZonePairs throws on the non-number entry) before any mob spawns.
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.LebrosCavern
{
    public sealed class WamouraFarmRaid : InstanceScript
    {
        public WamouraFarmRaid() : base("Lebros_Cavern", "wamoura_farm_raid") { }

        // xi.status.NORMAL (scripts/enum/status.codegen.lua:7)
        public const int StatusNormal = 0;
        // onInstanceComplete's setPos of the Rune of Release and of the Ancient Lockbox
        public const double RuneX = 414.29, RuneY = -40.64, RuneZ = 301.523;
        public const int RuneRot = 247;
        public const double BoxX = 410.41, BoxY = -41.12, BoxZ = 300.743;
        public const int BoxRot = 243;

        // ID.npc.<key> (zones[xi.zone.LEBROS_CAVERN]); nil raises
        static int NpcId(IInstanceContext q, string key) =>
            q.Engine.ZoneValue(Zone.LebrosCavern, "npc", key) ??
            throw new System.InvalidOperationException($"ID.npc.{key} is nil");

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Player.MessageSpecial(q.Text.Id(Text.LebrosCavern.ASSAULT_START_OFFSET) + 27, 27);
            q.Player.MessageSpecial(q.Text.Id(Text.LebrosCavern.TIME_TO_COMPLETE), instance.TimeLimit / 60);
        }

        public override void OnInstanceCreated(IInstanceContext q)
        {
            foreach (var v in q.Engine.ZonePairs(Zone.LebrosCavern, "mob", 27))
            {
                q.Engine.SpawnMob(v, q.Instance);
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
                v.MessageSpecial(q.Text.Id(Text.LebrosCavern.RUNE_UNLOCKED_POS), 7, 8);
            }

            var rune = q.Engine.NpcById(NpcId(q, "RUNE_OF_RELEASE"), q.Instance);
            var box = q.Engine.NpcById(NpcId(q, "ANCIENT_LOCKBOX"), q.Instance);

            if (rune != null)
            {
                rune.SetPos(RuneX, RuneY, RuneZ, RuneRot);
                rune.SetStatus(StatusNormal);
            }

            if (box != null)
            {
                box.SetPos(BoxX, BoxY, BoxZ, BoxRot);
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
