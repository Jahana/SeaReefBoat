// Nashmeira's Plea, the instance (Nyzul Isle, instance 7701, !instance 7701), a line-for-line port of
// scripts/zones/Nyzul_Isle/instances/nashmeiras_plea.lua (quest rework C5 I1). ToAU 44 Nashmeira's Plea
// (Missions/Toau/NashmeirasPlea.cs) sends the char here; Alzadaal Undersea Ruins' Runic Seal (_20m) enters through
// xi.instance (Lua, instance.lua's lookup row 7701). registryRequirements: the mission current, the Mythril Mirror and
// status 1; entryRequirements: this mission or a later one. onInstanceCreated spawns Raubahn and Razfahd;
// onInstanceCreatedCallback is xi.instance's, then 405's update (3 x 7) for each party member in the entrance zone;
// afterInstanceRegister: TIME_TO_COMPLETE (the limit in minutes), the mirror taken (no message); onInstanceTimeUpdate
// is xi.instance.updateInstanceTime with Nyzul Isle's texts. onInstanceFailure: for each char, MISSION_FAILED (10, 10)
// and 1. onInstanceProgressUpdate (each of Raubahn's deaths adds 1, Razfahd's half HP 1: their scripts): at 4 Raubahn
// and Razfahd despawned, each char plays 203 and is set at the entry position, and Alexander is spawned; at 5 (his
// despawn) the run completes. onInstanceComplete: status 2 for each char on this mission at status 1, and each sent to
// Alzadaal Undersea Ruins at 0, 0, 0. onEventFinish is an empty function.
// Kept as the Lua has it: the empty onEventFinish is a field, so it answers every event finish in the run in place of
// Nyzul Isle's Zone.lua (ZoneHost.Events' fallback): the failure's 1, finished, sends no char out (the zone's own csid
// 1 finish never runs).
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.NyzulIsle
{
    public sealed class NashmeirasPlea : InstanceScript
    {
        public NashmeirasPlea() : base(7701, "Nyzul_Isle", "nashmeiras_plea") { }

        const int ToauLog = MissionLog.Toau;
        const int ThisMission = Mission.Toau.NashmeirasPlea;

        // ID.mob.<key> (zones[xi.zone.NYZUL_ISLE]); nil raises, as the Lua's use of it does
        static int MobId(IInstanceContext q, string key) =>
            q.Engine.ZoneMobId(Zone.NyzulIsle, key) ??
            throw new System.InvalidOperationException($"ID.mob.{key} is nil");

        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.CurrentMission(ToauLog) == ThisMission &&
            q.Player.HasKeyItem(KeyItem.MythrilMirror) &&
            q.Player.MissionStatus(ToauLog) == 1;

        public override bool EntryRequirements(IInstanceContext q) =>
            q.Player.CurrentMission(ToauLog) >= ThisMission;

        public override void OnInstanceCreated(IInstanceContext q)
        {
            q.Engine.SpawnMob(MobId(q, "RAUBAHN"), q.Instance);
            q.Engine.SpawnMob(MobId(q, "RAZFAHD"), q.Instance);
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q)
        {
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

            // Kill the Nyzul Isle update spam
            foreach (var v in q.Player.Party())
            {
                if (v.ZoneId == q.Instance.EntranceZoneId)
                {
                    v.UpdateEvent(405, 3, 3, 3, 3, 3, 3, 3);
                }
            }
        }

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Player.MessageSpecial(q.Text.Id(Text.NyzulIsle.TIME_TO_COMPLETE), instance.TimeLimit / 60);

            q.Player.DelKeyItem(KeyItem.MythrilMirror);
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.NyzulIsle);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.NyzulIsle.MISSION_FAILED), 10, 10);
                v.StartEvent(1);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress == 4)
            {
                var chars = q.Instance.Chars();
                var entryPos = q.Instance.EntryPos();

                q.Engine.DespawnMob(MobId(q, "RAUBAHN"), q.Instance);
                q.Engine.DespawnMob(MobId(q, "RAZFAHD"), q.Instance);
                foreach (var v in chars)
                {
                    v.StartEvent(203);
                    v.SetPos(entryPos.X, entryPos.Y, entryPos.Z, entryPos.Rot);
                }

                q.Engine.SpawnMob(MobId(q, "ALEXANDER"), q.Instance);
            }
            else if (progress == 5)
            {
                q.Instance.Complete();
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                if (v.CurrentMission(ToauLog) == ThisMission && v.MissionStatus(ToauLog) == 1)
                {
                    v.SetMissionStatus(ToauLog, 2);
                }

                v.SetPos(0, 0, 0, 0, Zone.AlzadaalUnderseaRuins);
            }
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
        }
    }
}
