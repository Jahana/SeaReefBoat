// The Black Coffin, the instance (The Ashu Talif, instance 6000, !instance 6000), a line-for-line port of
// scripts/zones/The_Ashu_Talif/instances/the_black_coffin.lua (quest rework C5 I1). ToAU 15 The Black Coffin
// (Missions/Toau/TheBlackCoffin.cs) sends the char here; Arrapago Reef's Cutter enters through xi.instance (Lua,
// instance.lua's lookup row 6000). registryRequirements: the mission current and the Ephramadian Gold Coin;
// entryRequirements: this mission or a later one and the coin. onInstanceCreated: progress 0, wave2Spawned 0, Gessho
// and the five of wave 1 (ID.mob.ASHU_CREW_OFFSET + 0 to 4) spawned; onInstanceCreatedCallback is xi.instance's;
// afterInstanceRegister: the coin fades (FADES_INTO_NOTHINGNESS) and is taken, TIME_TO_COMPLETE (the limit in
// minutes); onInstanceTimeUpdate is xi.instance.updateInstanceTime with The Ashu Talif's texts. onInstanceFailure: for
// each char, MISSION_FAILED (10, 10) and 102. onInstanceProgressUpdate (each crew death adds 1: the Ashu Talif Crew
// scripts): at 5 or more, once (wave2Spawned), wave 2 (the Captain, ID.mob.ASHU_CAPTAIN_OFFSET, and the four after it)
// is spawned; the four crew are made untargetable with their names hidden and stunned 5 s, and a 5 s timer
// (untargetCrew) gives both back; Gessho, alive, engages the second of wave 2 after 5 s (engageWave2); the Captain at
// 10 s (captainJump) sets jump 1, OVERPOWERED_CREW and the jmp0 animation, at 12 s (captainLand) jump 2, the position
// and spawn (0, -22, 13, 192), jmp1 and TEST_YOUR_BLADES, then 2 s on (captainReady) his name, his target and NO_MOVE
// 0. onInstanceComplete (the Captain's own script completes the run at 20% HP): Gessho's NO_DESPAWN behaviour bit
// cleared and Gessho despawned, wave 2 despawned, status 2 for each char on this mission at status 1, and 102 for each.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.TheAshuTalif
{
    public sealed class TheBlackCoffin : InstanceScript
    {
        public TheBlackCoffin() : base(6000, "The_Ashu_Talif", "the_black_coffin") { }

        const int ToauLog = MissionLog.Toau;
        const int ThisMission = Mission.Toau.TheBlackCoffin;
        // xi.behavior.NO_DESPAWN (scripts/enum/behavior.codegen.lua:8)
        public const int BehaviorNoDespawn = 0x00000001;
        // xi.mobMod.NO_MOVE (scripts/enum/mob_mod.codegen.lua:72)
        public const int MobModNoMove = 65;
        // xi.animationString.JUMP_0, JUMP_1 (scripts/enum/animation_string.lua:92-93)
        public const string AnimationJump0 = "jmp0", AnimationJump1 = "jmp1";
        // the Captain's landing: { x = 0, y = -22, z = 13, rot = 192 }
        public const double LandX = 0, LandY = -22, LandZ = 13;
        public const int LandRot = 192;

        // ID.mob.<key> (zones[xi.zone.THE_ASHU_TALIF]); nil raises, as the Lua's arithmetic on it does
        static int MobId(IInstanceContext q, string key) =>
            q.Engine.ZoneMobId(Zone.TheAshuTalif, key) ??
            throw new System.InvalidOperationException($"ID.mob.{key} is nil");

        // crewTable[wave]: the five of a wave, in the table's order
        static int[] Crew(IInstanceContext q, int wave)
        {
            int first = MobId(q, wave == 1 ? "ASHU_CREW_OFFSET" : "ASHU_CAPTAIN_OFFSET");
            return new[] { first, first + 1, first + 2, first + 3, first + 4 };
        }

        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.CurrentMission(ToauLog) == ThisMission &&
            q.Player.HasKeyItem(KeyItem.EphramadianGoldCoin);

        public override bool EntryRequirements(IInstanceContext q) =>
            q.Player.CurrentMission(ToauLog) >= ThisMission &&
            q.Player.HasKeyItem(KeyItem.EphramadianGoldCoin);

        public override void OnInstanceCreated(IInstanceContext q)
        {
            q.Instance.SetProgress(0);
            q.Instance.SetLocalVar("wave2Spawned", 0);
            q.Engine.SpawnMob(MobId(q, "GESSHO"), q.Instance);
            foreach (int mobId in Crew(q, 1))
            {
                q.Engine.SpawnMob(mobId, q.Instance);
            }
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Player.MessageSpecial(q.Text.Id(Text.TheAshuTalif.FADES_INTO_NOTHINGNESS), KeyItem.EphramadianGoldCoin);
            q.Player.DelKeyItem(KeyItem.EphramadianGoldCoin);
            q.Player.MessageSpecial(q.Text.Id(Text.TheAshuTalif.TIME_TO_COMPLETE), instance.TimeLimit / 60);
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.TheAshuTalif);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var c in chars)
            {
                c.MessageSpecial(q.Text.Id(Text.TheAshuTalif.MISSION_FAILED), 10, 10);
                c.StartEvent(102);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            // 2nd Wave: Spawn all mobs and apply transition logic with a delay before mobs are targetable
            if (progress >= 5 && q.Instance.LocalVar("wave2Spawned") == 0)
            {
                q.Instance.SetLocalVar("wave2Spawned", 1);

                int captainId = MobId(q, "ASHU_CAPTAIN_OFFSET");
                foreach (int mobId in Crew(q, 2))
                {
                    q.Engine.SpawnMob(mobId, q.Instance);

                    if (mobId != captainId)
                    {
                        var mob = q.Engine.MobById(mobId, q.Instance);
                        if (mob != null)
                        {
                            mob.SetUntargetable(true);
                            mob.HideName(true);
                            mob.Stun(5000);
                            mob.Timer(5000, UntargetCrew);
                        }
                    }
                }

                // Gessho automatically engages the 2nd wave if he is alive
                var gessho = q.Engine.MobById(MobId(q, "GESSHO"), q.Instance);
                if (gessho != null && gessho.IsAlive)
                {
                    gessho.Timer(5000, EngageWave2, q.Instance);
                }

                // Captain jumps down after 10s (message + animation) then lands at 12s
                var captain = q.Engine.MobById(captainId, q.Instance);
                if (captain != null)
                {
                    captain.Timer(10000, CaptainJump);
                    captain.Timer(12000, CaptainLand);
                }
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var players = q.Instance.Chars();

            int gesshoId = MobId(q, "GESSHO");
            var gessho = q.Engine.MobById(gesshoId, q.Instance);
            if (gessho != null)
            {
                gessho.SetBehavior(gessho.GetBehavior() & ~BehaviorNoDespawn);
                q.Engine.DespawnMob(gesshoId, q.Instance);
            }

            foreach (int mobId in Crew(q, 2))
            {
                q.Engine.DespawnMob(mobId, q.Instance);
            }

            foreach (var player in players)
            {
                if (player.CurrentMission(ToauLog) == ThisMission && player.MissionStatus(ToauLog) == 1)
                {
                    player.SetMissionStatus(ToauLog, 2);
                }

                player.StartEvent(102);
            }
        }

        // ---- the timers' closures ----

        // mob:timer(5000, function(m) ...): the crew member targetable again, its name shown
        static readonly InstanceCallback UntargetCrew = new InstanceCallback("untargetCrew", (q, a) =>
        {
            var m = a.Entity;
            m.SetUntargetable(false);
            m.HideName(false);
        });

        // gessho:timer(5000, function(gesshoMob) ...), over the hook's instance: Gessho engages crewTable[2][2]
        static readonly InstanceCallback EngageWave2 = new InstanceCallback("engageWave2", (q, a) =>
        {
            var instance = a.CapturedInstance(0);
            a.Entity.UpdateEnmity(q.Engine.MobById(Crew(q, 2)[1], instance));
        });

        // captain:timer(10000, function(m) ...)
        static readonly InstanceCallback CaptainJump = new InstanceCallback("captainJump", (q, a) =>
        {
            var m = a.Entity;
            m.SetLocalVar("jump", 1);
            m.ShowText(m, q.Text.Id(Text.TheAshuTalif.OVERPOWERED_CREW));
            m.EntityAnimationPacket(AnimationJump0);
        });

        // captain:timer(12000, function(m) ...)
        static readonly InstanceCallback CaptainLand = new InstanceCallback("captainLand", (q, a) =>
        {
            var m = a.Entity;
            m.SetLocalVar("jump", 2);
            m.SetPos(LandX, LandY, LandZ, LandRot);
            m.SetSpawn(LandX, LandY, LandZ, LandRot);
            m.EntityAnimationPacket(AnimationJump1);
            m.ShowText(m, q.Text.Id(Text.TheAshuTalif.TEST_YOUR_BLADES));
            m.Timer(2000, CaptainReady);
        });

        // m:timer(2000, function(captainArg) ...), inside captainLand
        static readonly InstanceCallback CaptainReady = new InstanceCallback("captainReady", (q, a) =>
        {
            var captainArg = a.Entity;
            captainArg.HideName(false);
            captainArg.SetUntargetable(false);
            captainArg.SetMobMod(MobModNoMove, 0);
        });

        static readonly IReadOnlyList<InstanceCallback> AllCallbacks =
            new List<InstanceCallback> { UntargetCrew, EngageWave2, CaptainJump, CaptainLand, CaptainReady }
                .AsReadOnly();

        public override IReadOnlyList<InstanceCallback> Callbacks => AllCallbacks;
    }
}
