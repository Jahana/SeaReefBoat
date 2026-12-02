// Path of Darkness, the instance (Nyzul Isle, instance 7700, !instance 7700), a line-for-line port of
// scripts/zones/Nyzul_Isle/instances/path_of_darkness.lua (quest rework C5 I1). ToAU 42 Path of Darkness
// (Missions/Toau/PathOfDarkness.cs) sends the char here; Alzadaal Undersea Ruins' Runic Seal (_20m) enters through
// xi.instance (Lua, instance.lua's lookup row 7700). registryRequirements: the mission current, the Nyzul Isle Route
// and status 1; entryRequirements: this mission or a later one. onInstanceCreated spawns Amnaf (BLU) and Naja
// Salaheem; onInstanceCreatedCallback is xi.instance's, then 405's update (3 x 7) for each party member in the entrance
// zone (the Nyzul Isle update spam ended); afterInstanceRegister: TIME_TO_COMPLETE (the limit in minutes), the route,
// when held, taken (FADES_INTO_NOTHINGNESS), the Undersea Ruins Fireflies (a temporary item); onInstanceTimeUpdate is
// xi.instance.updateInstanceTime with Nyzul Isle's texts. onInstanceFailure: for each char, MISSION_FAILED (10, 10)
// and 1. onInstanceProgressUpdate (Amnaf's fight and despawn add 10 each, each Imperial Gear's despawn 1, the
// Psycheflayer's despawn 2: their scripts): 10 to 19 Amnaf despawned; 24 Naja's ready 0 and Stage 2, Amnaf spawned
// again; 30 to 39 Amnaf despawned; 48 the Psycheflayer spawned, Naja's ready 0 and Stage 3, the door
// (ID.npc.DOOR_OFFSET + 8) opened (OPEN_DOOR); 50 the run completed. onInstanceComplete: status 2 for each char on this
// mission at status 1, and each sent to Alzadaal Undersea Ruins at 0, 0, 0. The script has no event hooks (they are
// comments in the Lua), so Nyzul Isle's Zone.lua answers its events.
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.NyzulIsle
{
    public sealed class PathOfDarkness : InstanceScript
    {
        public PathOfDarkness() : base(7700, "Nyzul_Isle", "path_of_darkness") { }

        const int ToauLog = MissionLog.Toau;
        const int ThisMission = Mission.Toau.PathOfDarkness;
        // xi.animation.OPEN_DOOR (scripts/enum/animation.codegen.lua:14)
        public const int AnimationOpenDoor = 8;

        // ID.mob.<key>, ID.npc.<key> (zones[xi.zone.NYZUL_ISLE]); nil raises, as the Lua's use of it does
        static int MobId(IInstanceContext q, string key) =>
            q.Engine.ZoneMobId(Zone.NyzulIsle, key) ??
            throw new System.InvalidOperationException($"ID.mob.{key} is nil");
        static int NpcId(IInstanceContext q, string key) =>
            q.Engine.ZoneNpcId(Zone.NyzulIsle, key) ??
            throw new System.InvalidOperationException($"ID.npc.{key} is nil");

        // Requirements for the first player registering the instance
        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.CurrentMission(ToauLog) == ThisMission &&
            q.Player.HasKeyItem(KeyItem.NyzulIsleRoute) &&
            q.Player.MissionStatus(ToauLog) == 1;

        // Requirements for further players entering an already-registered instance
        public override bool EntryRequirements(IInstanceContext q) =>
            q.Player.CurrentMission(ToauLog) >= ThisMission;

        // Called on the instance once it is created and ready
        public override void OnInstanceCreated(IInstanceContext q)
        {
            q.Engine.SpawnMob(MobId(q, "AMNAF_BLU"), q.Instance);
            q.Engine.SpawnMob(MobId(q, "NAJA_SALAHEEM"), q.Instance);
        }

        // Once the instance is ready inform the requester that it's ready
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

        // When the player zones into the instance
        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);

            // NOTE: Time Limit observed in capture prior to KI fading (the Lua's note)
            q.Player.MessageSpecial(q.Text.Id(Text.NyzulIsle.TIME_TO_COMPLETE), instance.TimeLimit / 60);

            if (q.Player.HasKeyItem(KeyItem.NyzulIsleRoute))
            {
                q.Player.DelKeyItem(KeyItem.NyzulIsleRoute);
                q.Player.MessageSpecial(q.Text.Id(Text.NyzulIsle.FADES_INTO_NOTHINGNESS), KeyItem.NyzulIsleRoute);
            }

            q.Engine.AddTempItem(q.Player, Item.UnderseaRuinsFireflies);
        }

        // Instance "tick"
        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.NyzulIsle);

        // On fail
        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.NyzulIsle.MISSION_FAILED), 10, 10);
                v.StartEvent(1);
            }
        }

        // When something in the instance calls: instance:setProgress(...)
        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress >= 10 && progress < 20)
            {
                q.Engine.DespawnMob(MobId(q, "AMNAF_BLU"), q.Instance);
            }
            else if (progress == 24)
            {
                var naja = q.Engine.MobById(MobId(q, "NAJA_SALAHEEM"), q.Instance);

                if (naja != null)
                {
                    naja.SetLocalVar("ready", 0);
                    naja.SetLocalVar("Stage", 2);
                }

                q.Engine.SpawnMob(MobId(q, "AMNAF_BLU"), q.Instance);
            }
            else if (progress >= 30 && progress < 40)
            {
                q.Engine.DespawnMob(MobId(q, "AMNAF_BLU"), q.Instance);
            }
            else if (progress == 48)
            {
                q.Engine.SpawnMob(MobId(q, "AMNAF_PSYCHEFLAYER"), q.Instance);

                var naja = q.Engine.MobById(MobId(q, "NAJA_SALAHEEM"), q.Instance);
                if (naja != null)
                {
                    naja.SetLocalVar("ready", 0);
                    naja.SetLocalVar("Stage", 3);
                }

                var door = q.Engine.NpcById(NpcId(q, "DOOR_OFFSET") + 8, q.Instance);
                if (door != null)
                {
                    door.SetAnimation(AnimationOpenDoor);
                }
            }
            else if (progress == 50)
            {
                q.Instance.Complete();
            }
        }

        // On win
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
    }
}
