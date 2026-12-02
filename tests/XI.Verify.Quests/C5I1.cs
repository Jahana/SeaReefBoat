// XI.Verify.Quests -- quest rework C5, branch I1: the six mission and quest instances (The Black Coffin, Against All
// Odds, Path of Darkness, Nashmeira's Plea, Waking the Colossus / Divine Interference, Light in the Darkness) over
// fakes, and the instance callbacks I1 adds to the kind (InstanceCallback). The expected calls were read from the Lua
// files' text at the Lua commit (e638adae: scripts/zones/The_Ashu_Talif/instances/*.lua,
// scripts/zones/Nyzul_Isle/instances/{path_of_darkness,nashmeiras_plea,waking_the_colossus}.lua,
// scripts/zones/Ruhotz_Silvermines/instances/light_in_the_darkness.lua), not from the port. Each part of each
// condition decides alone here; the arms the flows do not show (the timers' bodies before a move, the failure loop of
// Light in the Darkness, the second sides of the conditions) are pinned here, and the positions and enum values are
// read from the Lua text (the deleted files' last text, as the legacy gate finds it).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    const int C5Gessho = 17022979, C5Crew = 17022980, C5Captain = 17022985;

    // a Lua file's text: in the tree, else its last text in git's history (LuaQuestTexts); null in a SNAPSHOT tree
    static string C5I1LuaText(string rel)
    {
        string root = QuestsLuaRoot();
        if (root == null || File.Exists(Path.Combine(root, "SNAPSHOT"))) return null;
        var texts = LuaQuestTexts(root, new[] { rel }, out _);
        if (texts != null && texts.TryGetValue(rel, out var text)) return text;
        Bad($"c5 i1: no text of {rel}");
        return null;
    }

    // the first match of pattern in a Lua file's text, its groups joined by ','; snapshot when there is no tree
    static string C5I1LuaMatch(string rel, string pattern, string snapshot)
    {
        string text = C5I1LuaText(rel);
        if (text == null) return snapshot;
        var m = Regex.Match(text, pattern);
        if (!m.Success)
        {
            Bad($"c5 i1: {pattern} not found in {rel}");
            return "?";
        }
        return string.Join(",", m.Groups.Cast<Group>().Skip(1).Select(g => g.Value));
    }

    // a Lua number written invariantly (-22.000 as -22), as the fakes record a double
    static string C5I1Num(string s) =>
        double.Parse(s, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);

    static BattlefieldPlayerFake C5I1Player(int id, int toau = -1, int toauStatus = 0, params int[] keyItems)
    {
        var p = new BattlefieldPlayerFake { CharId = id };
        if (toau >= 0) p.CurrentMissions[(int)MissionLog.ToAU] = toau;
        p.MissionStatuses[(int)MissionLog.ToAU] = toauStatus;
        foreach (int k in keyItems) p.KeyItems[k] = true;
        return p;
    }

    static (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) C5I1Ctx(InstanceScript script,
        int runId, int zone, BattlefieldPlayerFake player = null)
    {
        var engine = new InstanceEngineFake();
        foreach (var (name, id) in new[]
                 {
                     ("FADES_INTO_NOTHINGNESS", 7001), ("TIME_TO_COMPLETE", 7002), ("MISSION_FAILED", 7003),
                     ("OVERPOWERED_CREW", 7004), ("TEST_YOUR_BLADES", 7005), ("LIGHTNING_CELL_SPARKS", 7006),
                 })
            engine.Texts[$"{zone}/{name}"] = id;
        var run = new InstanceRunFake { Id = runId, TimeLimit = 1800, EntranceZoneId = 72 };
        var q = new InstanceContextFake(script, engine) { Player = player, Instance = run };
        if (player != null) engine.Instances[player.CharId] = run;
        return (q, run, engine);
    }

    static void RunC5I1()
    {
        Console.WriteLine("\n== c5 i1: the six mission and quest instances and the instance callbacks over fakes ==");
        RunC5I1Kind();
        RunC5I1BlackCoffin();
        RunC5I1AgainstAllOdds();
        RunC5I1PathOfDarkness();
        RunC5I1Nashmeira();
        RunC5I1Colossus();
        RunC5I1Light();
    }

    // an instance script of the test with two callbacks of the same name
    sealed class C5I1TwiceNamed : InstanceScript
    {
        public C5I1TwiceNamed() : base(9997, "Test_Zone", "test_twice") { }
        static readonly InstanceCallback A = new InstanceCallback("same", (q, a) => { });
        static readonly InstanceCallback B = new InstanceCallback("same", (q, a) => { });
        static readonly IReadOnlyList<InstanceCallback> All = new List<InstanceCallback> { A, B }.AsReadOnly();
        public override IReadOnlyList<InstanceCallback> Callbacks => All;
    }

    // an instance script of the test with a null callback and one off the name pattern (review N3)
    sealed class C5I1BadNames : InstanceScript
    {
        public C5I1BadNames() : base(9996, "Test_Zone", "test_bad") { }
        static readonly InstanceCallback Bad = new InstanceCallback("1bad", (q, a) => { });
        static readonly IReadOnlyList<InstanceCallback> All = new List<InstanceCallback> { null, Bad }.AsReadOnly();
        public override IReadOnlyList<InstanceCallback> Callbacks => All;
    }

    static void RunC5I1Kind()
    {
        var coffin = new QC.Instances.TheAshuTalif.TheBlackCoffin();
        var scripts = new InstanceScript[]
        {
            coffin, new QC.Instances.TheAshuTalif.AgainstAllOdds(), new QC.Instances.NyzulIsle.PathOfDarkness(),
            new QC.Instances.NyzulIsle.NashmeirasPlea(), new QC.Instances.NyzulIsle.WakingTheColossus(),
            new QC.Instances.RuhotzSilvermines.LightInTheDarkness(),
        };
        Check("c5 i1: the keys",
              "instance.the_ashu_talif.the_black_coffin instance.the_ashu_talif.against_all_odds " +
              "instance.nyzul_isle.path_of_darkness instance.nyzul_isle.nashmeiras_plea " +
              "instance.nyzul_isle.waking_the_colossus instance.ruhotz_silvermines.light_in_the_darkness",
              string.Join(" ", scripts.Select(s => s.Key)));
        Check("c5 i1: the instance ids", "6000 6001 7700 7701 7702 9300",
              string.Join(" ", scripts.Select(s => s.InstanceId)));
        Check("c5 i1: the LegacyPaths (the zones path)",
              "scripts/zones/The_Ashu_Talif/instances/the_black_coffin scripts/zones/The_Ashu_Talif/instances/" +
              "against_all_odds scripts/zones/Nyzul_Isle/instances/path_of_darkness scripts/zones/Nyzul_Isle/" +
              "instances/nashmeiras_plea scripts/zones/Nyzul_Isle/instances/waking_the_colossus scripts/zones/" +
              "Ruhotz_Silvermines/instances/light_in_the_darkness",
              string.Join(" ", scripts.Select(s => s.LegacyPath)));
        Check("c5 i1: the validator passes the six", "||||||",
              string.Join("|", scripts.Select(s => string.Join(";", InstanceScriptValidator.Validate(s)))) + "|");
        Check("c5 i1: the validator refuses a callback name twice", "callback same twice",
              string.Join(";", InstanceScriptValidator.Validate(new C5I1TwiceNamed())));
        Check("c5 i1: the validator refuses a null callback and a name off the pattern",
              "a null callback;callback name 1bad",
              string.Join(";", InstanceScriptValidator.Validate(new C5I1BadNames())));
        // each script's hooks are the Lua table's fields: the ones the file sets (PoD's event hooks are comments, NP's
        // onEventFinish an empty function, LitD's onInstanceProgressUpdate an empty function)
        string nine = "instance:registryRequirements,instance:entryRequirements,instance:afterInstanceRegister," +
                      "instance:onInstanceCreated,instance:onInstanceCreatedCallback,instance:onInstanceTimeUpdate," +
                      "instance:onInstanceFailure,instance:onInstanceProgressUpdate,instance:onInstanceComplete";
        Check("c5 i1: the labels: The Black Coffin's nine and its five callbacks",
              nine + ",callback:untargetCrew,callback:engageWave2,callback:captainJump,callback:captainLand," +
              "callback:captainReady", string.Join(",", coffin.CoverageLabels()));
        Check("c5 i1: the labels: Against All Odds, Path of Darkness, Light in the Darkness: the nine",
              $"{nine}|{nine}|{nine}", string.Join(",", scripts[1].CoverageLabels()) + "|" +
                                      string.Join(",", scripts[2].CoverageLabels()) + "|" +
                                      string.Join(",", scripts[5].CoverageLabels()));
        Check("c5 i1: the labels: Nashmeira's Plea and Waking the Colossus: the nine and onEventFinish",
              $"{nine},instance:onEventFinish|{nine},instance:onEventFinish",
              string.Join(",", scripts[3].CoverageLabels()) + "|" + string.Join(",", scripts[4].CoverageLabels()));

        // an arming refused: another script's callback, no script, a negative delay, a capture of another kind
        var other = new BattlefieldMobFake { Id = 1, Script = new QC.Instances.TheAshuTalif.AgainstAllOdds() };
        var mine = new BattlefieldMobFake { Id = 2, Script = coffin };
        var cb = coffin.Callbacks[0];
        string Arm(BattlefieldMobFake m, int ms, params object[] captures)
        {
            try
            {
                m.Timer(ms, cb, captures);
                return "armed";
            }
            catch (Exception e)
            {
                return e.GetType().Name;
            }
        }
        Check("c5 i1: an arming: another script's, none, a negative delay, a string capture refused; an instance, " +
              "an entity, a number, nil taken",
              "InvalidOperationException InvalidOperationException ArgumentOutOfRangeException ArgumentException armed",
              $"{Arm(other, 5)} {Arm(new BattlefieldMobFake { Id = 3 }, 5)} {Arm(mine, -1)} {Arm(mine, 5, "x")} " +
              $"{Arm(mine, 5, new InstanceRunFake(), mine, 3, null)}");
        var charEntity = new BattlefieldMobFake { Id = 4, Script = coffin, IsChar = true };
        Check("c5 i1: an arming on a char's entity refused (mobs only: the callback's call has no player)",
              "InvalidOperationException 0", $"{Arm(charEntity, 5)} {charEntity.InstanceTimers.Count}");
    }

    // The Black Coffin
    static (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) C5Coffin(
        BattlefieldPlayerFake player = null)
    {
        var c = C5I1Ctx(new QC.Instances.TheAshuTalif.TheBlackCoffin(), 6000, QC.Zone.TheAshuTalif, player);
        c.Engine.MobIds["60/GESSHO"] = C5Gessho;
        c.Engine.MobIds["60/ASHU_CREW_OFFSET"] = C5Crew;
        c.Engine.MobIds["60/ASHU_CAPTAIN_OFFSET"] = C5Captain;
        return c;
    }

    static void RunC5I1BlackCoffin()
    {
        const int bc = QC.Mission.Toau.TheBlackCoffin, coin = QC.KeyItem.EphramadianGoldCoin;
        string Req(bool registry, int toau, bool hasCoin)
        {
            var (q, _, _) = C5Coffin(hasCoin ? C5I1Player(1, toau, 0, coin) : C5I1Player(1, toau));
            return (registry ? q.Script.RegistryRequirements(q) : q.Script.EntryRequirements(q)).ToString();
        }
        Check("c5 i1: coffin registryRequirements: current + coin, current only, coin with a later mission, coin " +
              "with an earlier one", "True False False False",
              $"{Req(true, bc, true)} {Req(true, bc, false)} {Req(true, bc + 1, true)} {Req(true, bc - 1, true)}");
        Check("c5 i1: coffin entryRequirements: current + coin, a later mission + coin, an earlier one + coin, " +
              "current with none", "True True False False",
              $"{Req(false, bc, true)} {Req(false, bc + 1, true)} {Req(false, bc - 1, true)} {Req(false, bc, false)}");
        {
            var (q, run, engine) = C5Coffin();
            Check("c5 i1: coffin onInstanceCreated: progress 0, wave2Spawned 0, Gessho, then wave 1 in order",
                  "Instance.SetProgress(0) | Instance.SetLocalVar(wave2Spawned,0) | " +
                  $"SpawnMob({C5Gessho},6000) | " +
                  string.Join(" | ", Enumerable.Range(0, 5).Select(i => $"SpawnMob({C5Crew + i},6000)")),
                  C5Run(() => q.Script.OnInstanceCreated(q), run, engine));
        }
        {
            var p = C5I1Player(1, bc, 1, coin);
            var (q, run, engine) = C5Coffin(p);
            Check("c5 i1: coffin afterInstanceRegister: the coin fades (always), goes, the minutes",
                  $"1:Player.MessageSpecial(7001,{coin}) | 1:Player.DelKeyItem({coin}) | " +
                  "1:Player.MessageSpecial(7002,30)",
                  C5Run(() => q.Script.AfterInstanceRegister(q), run, engine, new[] { p }));
            engine.Calls.Clear();
            Check("c5 i1: coffin onInstanceCreatedCallback and onInstanceTimeUpdate are xi.instance's",
                  "xi.instance.onInstanceCreatedCallback(1,6000) | xi.instance.updateInstanceTime(6000,61,60)",
                  C5Run(() =>
                  {
                      q.Script.OnInstanceCreatedCallback(q);
                      q.Script.OnInstanceTimeUpdate(q, 61);
                  }, run, engine));
        }
        {
            var a = C5I1Player(1, bc);
            var b = C5I1Player(2, bc + 1);
            var (q, run, engine) = C5Coffin();
            run.CharList.AddRange(new[] { a, b });
            Check("c5 i1: coffin onInstanceFailure: MISSION_FAILED and 102 for each",
                  "1:Player.MessageSpecial(7003,10,10) | 1:Player.StartEvent(102) | " +
                  "2:Player.MessageSpecial(7003,10,10) | 2:Player.StartEvent(102)",
                  C5Run(() => q.Script.OnInstanceFailure(q), run, engine, new[] { a, b }));
        }
        // wave 2: the crew and the Captain answered by GetMobByID; Gessho alive or not
        (InstanceContextFake, InstanceRunFake, InstanceEngineFake, BattlefieldMobFake[]) Wave2(bool gesshoAlive,
            bool gesshoThere = true)
        {
            var (q, run, engine) = C5Coffin();
            var mobs = Enumerable.Range(0, 5).Select(i => new BattlefieldMobFake
            {
                Id = C5Captain + i, IsSpawned = true, HP = 100, Script = q.Script,
            }).ToArray();
            foreach (var m in mobs) engine.MobsById[m.Id] = m;
            var gessho = new BattlefieldMobFake { Id = C5Gessho, IsSpawned = true, HP = 100, Script = q.Script };
            gessho.IsAlive = gesshoAlive;
            if (gesshoThere) engine.MobsById[C5Gessho] = gessho;
            return (q, run, engine, mobs.Append(gessho).ToArray());
        }
        {
            var (q, run, engine, mobs) = Wave2(true);
            Check("c5 i1: coffin onInstanceProgressUpdate below 5: nothing", "",
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 4), run, engine, null, mobs));
            string crew(int i) => $"GetMobByID({C5Captain + i},6000)";
            string expected = "Instance.SetLocalVar(wave2Spawned,1) | " +
                $"SpawnMob({C5Captain},6000) | SpawnMob({C5Captain + 1},6000) | {crew(1)} | " +
                $"SpawnMob({C5Captain + 2},6000) | {crew(2)} | SpawnMob({C5Captain + 3},6000) | {crew(3)} | " +
                $"SpawnMob({C5Captain + 4},6000) | {crew(4)} | GetMobByID({C5Gessho},6000) | {crew(0)} | " +
                $"{C5Captain}:Mob.Timer(10000,captainJump) | {C5Captain}:Mob.Timer(12000,captainLand) | " +
                string.Join(" | ", Enumerable.Range(1, 4).Select(i =>
                    $"{C5Captain + i}:Mob.SetUntargetable(True) | {C5Captain + i}:Mob.HideName(True) | " +
                    $"{C5Captain + i}:Mob.Stun(5000) | {C5Captain + i}:Mob.Timer(5000,untargetCrew)")) +
                $" | {C5Gessho}:Mob.Timer(5000,engageWave2)";
            Check("c5 i1: coffin onInstanceProgressUpdate at 5: wave 2 spawned (the Captain no untargetable, no " +
                  "timer of his own but his jump), the crew hidden 5 s, Gessho's timer, the Captain's two",
                  expected, C5Run(() => q.Script.OnInstanceProgressUpdate(q, 5), run, engine, null, mobs));
            run.Calls.Clear();
            engine.Calls.Clear();
            foreach (var m in mobs) m.Calls.Clear();
            Check("c5 i1: coffin onInstanceProgressUpdate at 6 once wave 2 is out: nothing", "",
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 6), run, engine, null, mobs));
            var (q7, run7, engine7, _) = Wave2(true);
            Check("c5 i1: coffin onInstanceProgressUpdate at 7 on a new run: wave 2 (>= 5, not == 5)",
                  "Instance.SetLocalVar(wave2Spawned,1)",
                  C5Run(() => q7.Script.OnInstanceProgressUpdate(q7, 7), run7, engine7).Split(" | ")[0]);

            // the timers fired, each with its arming's captures
            var gessho = mobs[5];
            var crew1 = mobs[1];
            var captain = mobs[0];
            engine.Calls.Clear();
            InstanceCallbackArgsFake.Fire(q, crew1);
            Check("c5 i1: coffin untargetCrew: the crew member targetable again, its name shown",
                  $"{C5Captain + 1}:Mob.SetUntargetable(False) | {C5Captain + 1}:Mob.HideName(False)",
                  C5Run(() => { }, null, engine, null, new[] { crew1 }));
            engine.Calls.Clear();
            gessho.Calls.Clear();
            InstanceCallbackArgsFake.Fire(q, gessho);
            Check("c5 i1: coffin engageWave2: Gessho engages crewTable[2][2] of the captured instance",
                  $"GetMobByID({C5Captain + 1},6000) | {C5Gessho}:Mob.UpdateEnmity({C5Captain + 1})",
                  C5Run(() => { }, null, engine, null, new[] { gessho }));
            captain.Calls.Clear();
            engine.Calls.Clear();
            InstanceCallbackArgsFake.Fire(q, captain, 0);
            Check("c5 i1: coffin captainJump: jump 1, OVERPOWERED_CREW, jmp0 (the Lua enum's)",
                  $"{C5Captain}:Mob.SetLocalVar(jump,1) | {C5Captain}:Mob.ShowText({C5Captain},7004) | " +
                  $"{C5Captain}:Mob.EntityAnimationPacket(" +
                  C5I1LuaMatch("scripts/enum/animation_string.lua", @"JUMP_0\s*=\s*'([a-z0-9]+)'", "jmp0") + ")",
                  C5Run(() => { }, null, engine, null, new[] { captain }));
            captain.Calls.Clear();
            engine.Calls.Clear();
            InstanceCallbackArgsFake.Fire(q, captain, 1);
            string land = C5I1LuaMatch("scripts/zones/The_Ashu_Talif/instances/the_black_coffin.lua",
                @"pos\s*=\s*\{\s*x\s*=\s*([-0-9.]+),\s*y\s*=\s*([-0-9.]+),\s*z\s*=\s*([-0-9.]+),\s*rot\s*=\s*([0-9]+)",
                "0,-22,13,192");
            var lp = land.Split(',');
            string pos = string.Join(",", lp.Take(3).Select(C5I1Num)) + "," + lp[3];
            Check("c5 i1: coffin captainLand: jump 2, the landing (setPos, setSpawn), jmp1, TEST_YOUR_BLADES, the " +
                  "2 s timer",
                  $"{C5Captain}:Mob.SetLocalVar(jump,2) | {C5Captain}:Mob.SetPos({pos}) | " +
                  $"{C5Captain}:Mob.SetSpawn({pos}) | {C5Captain}:Mob.EntityAnimationPacket(" +
                  C5I1LuaMatch("scripts/enum/animation_string.lua", @"JUMP_1\s*=\s*'([a-z0-9]+)'", "jmp1") + ") | " +
                  $"{C5Captain}:Mob.ShowText({C5Captain},7005) | {C5Captain}:Mob.Timer(2000,captainReady)",
                  C5Run(() => { }, null, engine, null, new[] { captain }));
            captain.Calls.Clear();
            engine.Calls.Clear();
            InstanceCallbackArgsFake.Fire(q, captain, 2);
            Check("c5 i1: coffin captainReady: his name, his target, NO_MOVE 0 (the Lua enum's)",
                  $"{C5Captain}:Mob.HideName(False) | {C5Captain}:Mob.SetUntargetable(False) | " +
                  $"{C5Captain}:Mob.SetMobMod(" +
                  C5LuaNumber("scripts/enum/mob_mod.codegen.lua", "NO_MOVE", 65) + ",0)",
                  C5Run(() => { }, null, engine, null, new[] { captain }));
        }
        {
            var (q, run, engine, mobs) = Wave2(false);
            string all = C5Run(() => q.Script.OnInstanceProgressUpdate(q, 5), run, engine, null, mobs);
            Check("c5 i1: coffin wave 2 with Gessho dead: no Gessho timer", "False",
                  all.Contains("engageWave2").ToString());
            var (q2, run2, engine2, mobs2) = Wave2(true, gesshoThere: false);
            string none = C5Run(() => q2.Script.OnInstanceProgressUpdate(q2, 5), run2, engine2, null, mobs2);
            Check("c5 i1: coffin wave 2 with no Gessho (nil): no Gessho timer, the Captain's still", "False True",
                  $"{none.Contains("engageWave2")} {none.Contains("captainJump")}");
        }
        {
            var on = C5I1Player(1, bc, 1);
            var done = C5I1Player(2, bc, 2);
            var later = C5I1Player(3, bc + 1, 1);
            var (q, run, engine) = C5Coffin();
            var gessho = new BattlefieldMobFake { Id = C5Gessho, IsSpawned = true, HP = 100 };
            gessho.SetBehavior(3);
            gessho.Calls.Clear();
            engine.MobsById[C5Gessho] = gessho;
            run.CharList.AddRange(new[] { on, done, later });
            int noDespawn = Convert.ToInt32(C5I1LuaMatch("scripts/enum/behavior.codegen.lua",
                @"NO_DESPAWN\s*=\s*0x([0-9A-Fa-f]+)", "1"), 16);
            Check("c5 i1: coffin onInstanceComplete: Gessho's NO_DESPAWN cleared (3 to 2) and despawned, wave 2 " +
                  "despawned, status 2 for the one on this mission at status 1, 102 each (the mobs' calls last)",
                  $"GetMobByID({C5Gessho},6000) | DespawnMob({C5Gessho},6000) | " +
                  string.Join(" | ", Enumerable.Range(0, 5).Select(i => $"DespawnMob({C5Captain + i},6000)")) +
                  $" | 1:Player.SetMissionStatus({(int)MissionLog.ToAU},2) | 1:Player.StartEvent(102) | " +
                  $"2:Player.StartEvent(102) | 3:Player.StartEvent(102) | {C5Gessho}:Mob.SetBehavior({3 & ~noDespawn})",
                  C5Run(() => q.Script.OnInstanceComplete(q), run, engine, new[] { on, done, later },
                        new[] { gessho }));
            var (q2, run2, engine2) = C5Coffin();
            Check("c5 i1: coffin onInstanceComplete with no Gessho: no behaviour, no despawn of him", "False",
                  C5Run(() => q2.Script.OnInstanceComplete(q2), run2, engine2).Contains($"DespawnMob({C5Gessho},")
                      .ToString());
        }
    }

    static void RunC5I1AgainstAllOdds()
    {
        const int flt = QC.KeyItem.LifeFloat;
        string Reg(bool hasFloat, QuestStatus status, int prog)
        {
            var p = hasFloat ? C5I1Player(1, -1, 0, flt) : C5I1Player(1);
            p.QuestStatuses["AhtUrghan/AGAINST_ALL_ODDS"] = status;
            p.QuestVars["AhtUrghan/AGAINST_ALL_ODDS/Prog"] = prog;
            var (q, _, _) = C5I1Ctx(new QC.Instances.TheAshuTalif.AgainstAllOdds(), 6001, QC.Zone.TheAshuTalif, p);
            return q.Script.RegistryRequirements(q).ToString();
        }
        Check("c5 i1: odds registryRequirements: all three, no float, completed, Prog 2, Prog 0",
              "True False False False False",
              $"{Reg(true, QuestStatus.Accepted, 1)} {Reg(false, QuestStatus.Accepted, 1)} " +
              $"{Reg(true, QuestStatus.Completed, 1)} {Reg(true, QuestStatus.Accepted, 2)} " +
              $"{Reg(true, QuestStatus.Accepted, 0)}");
        {
            var (q, run, engine) = C5I1Ctx(new QC.Instances.TheAshuTalif.AgainstAllOdds(), 6001,
                                           QC.Zone.TheAshuTalif, C5I1Player(1));
            engine.MobIds["60/GOWAM"] = 17022977;
            engine.MobIds["60/YAZQUHL"] = 17022978;
            Check("c5 i1: odds entryRequirements: true for anyone (the Lua's TODO)", "True",
                  q.Script.EntryRequirements(q).ToString());
            Check("c5 i1: odds onInstanceCreated: Gowam, then Yazquhl",
                  "SpawnMob(17022977,6001) | SpawnMob(17022978,6001)",
                  C5Run(() => q.Script.OnInstanceCreated(q), run, engine));
            var p = (BattlefieldPlayerFake)q.Player;
            engine.Calls.Clear();
            Check("c5 i1: odds afterInstanceRegister: the float fades and goes for one without it too, the minutes",
                  $"1:Player.MessageSpecial(7001,{flt}) | 1:Player.DelKeyItem({flt}) | " +
                  "1:Player.MessageSpecial(7002,30)",
                  C5Run(() => q.Script.AfterInstanceRegister(q), run, engine, new[] { p }));
            Check("c5 i1: odds onInstanceProgressUpdate: 1 nothing, 2 complete, 3 nothing",
                  "||Instance.Complete()||",
                  "|" + C5Run(() => q.Script.OnInstanceProgressUpdate(q, 1), run, engine) + "|" +
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 2), run, engine) + "|" +
                  C5Run(() =>
                  {
                      run.Calls.Clear();
                      q.Script.OnInstanceProgressUpdate(q, 3);
                  }, run, engine) + "|");
        }
        {
            BattlefieldPlayerFake P(int id, QuestStatus s, int prog)
            {
                var p = C5I1Player(id);
                p.QuestStatuses["AhtUrghan/AGAINST_ALL_ODDS"] = s;
                p.QuestVars["AhtUrghan/AGAINST_ALL_ODDS/Prog"] = prog;
                return p;
            }
            var a = P(1, QuestStatus.Accepted, 1);
            var b = P(2, QuestStatus.Accepted, 2);
            var c = P(3, QuestStatus.Completed, 1);
            var (q, run, engine) = C5I1Ctx(new QC.Instances.TheAshuTalif.AgainstAllOdds(), 6001, QC.Zone.TheAshuTalif);
            run.CharList.AddRange(new[] { a, b, c });
            Check("c5 i1: odds onInstanceComplete: Prog 2 and Wait 0 for the one accepted at Prog 1, 102 each",
                  "1:Player.SetQuestVar(AhtUrghan,AGAINST_ALL_ODDS,Prog,2) | " +
                  "1:Player.SetQuestVar(AhtUrghan,AGAINST_ALL_ODDS,Wait,0) | 1:Player.StartEvent(102) | " +
                  "2:Player.StartEvent(102) | 3:Player.StartEvent(102)",
                  C5Run(() => q.Script.OnInstanceComplete(q), run, engine, new[] { a, b, c }));
            run.Calls.Clear();
            Check("c5 i1: odds onInstanceFailure: MISSION_FAILED and 102 for each",
                  "1:Player.MessageSpecial(7003,10,10) | 1:Player.StartEvent(102) | " +
                  "2:Player.MessageSpecial(7003,10,10) | 2:Player.StartEvent(102) | " +
                  "3:Player.MessageSpecial(7003,10,10) | 3:Player.StartEvent(102)",
                  C5Run(() =>
                  {
                      foreach (var x in new[] { a, b, c }) x.Calls.Clear();
                      q.Script.OnInstanceFailure(q);
                  }, run, engine, new[] { a, b, c }));
        }
    }

    // the party loop of the Nyzul instances' onInstanceCreatedCallback: one member in the entrance zone, one not
    static string C5I1NyzulCallback(InstanceScript script, int runId)
    {
        var main = C5I1Player(1);
        main.ZoneId = 72;
        var away = C5I1Player(2);
        away.ZoneId = 77;
        var near = C5I1Player(3);
        near.ZoneId = 72;
        main.PartyList = new List<IBattlefieldPlayer> { main, away, near };
        var (q, run, engine) = C5I1Ctx(script, runId, QC.Zone.NyzulIsle, main);
        return C5Run(() => q.Script.OnInstanceCreatedCallback(q), run, engine, new[] { main, away, near });
    }

    static (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) C5Darkness(
        BattlefieldPlayerFake player = null)
    {
        var c = C5I1Ctx(new QC.Instances.NyzulIsle.PathOfDarkness(), 7700, QC.Zone.NyzulIsle, player);
        c.Engine.MobIds["77/AMNAF_BLU"] = 17093132;
        c.Engine.MobIds["77/AMNAF_PSYCHEFLAYER"] = 17093133;
        c.Engine.MobIds["77/NAJA_SALAHEEM"] = 17093142;
        c.Engine.NpcIds["77/DOOR_OFFSET"] = 17093400;
        return c;
    }

    static void RunC5I1PathOfDarkness()
    {
        const int pod = QC.Mission.Toau.PathOfDarkness, route = QC.KeyItem.NyzulIsleRoute;
        string Reg(int toau, int status, bool hasRoute)
        {
            var (q, _, _) = C5Darkness(hasRoute ? C5I1Player(1, toau, status, route) : C5I1Player(1, toau, status));
            return q.Script.RegistryRequirements(q).ToString();
        }
        Check("c5 i1: darkness registryRequirements: all three, no route, status 0, status 2, a later mission",
              "True False False False False",
              $"{Reg(pod, 1, true)} {Reg(pod, 1, false)} {Reg(pod, 0, true)} {Reg(pod, 2, true)} " +
              $"{Reg(pod + 1, 1, true)}");
        string Entry(int toau)
        {
            var (q, _, _) = C5Darkness(C5I1Player(1, toau));
            return q.Script.EntryRequirements(q).ToString();
        }
        Check("c5 i1: darkness entryRequirements: this mission, a later one, an earlier one", "True True False",
              $"{Entry(pod)} {Entry(pod + 1)} {Entry(pod - 1)}");
        Check("c5 i1: darkness onInstanceCreatedCallback: xi.instance's, then 405 (3 x 7) for each party member " +
              "in the entrance zone only",
              "xi.instance.onInstanceCreatedCallback(1,7700) | 1:Player.UpdateEvent(405,3,3,3,3,3,3,3) | " +
              "3:Player.UpdateEvent(405,3,3,3,3,3,3,3)",
              C5I1NyzulCallback(new QC.Instances.NyzulIsle.PathOfDarkness(), 7700));
        {
            var with = C5I1Player(1, pod, 1, route);
            var (q, run, engine) = C5Darkness(with);
            Check("c5 i1: darkness afterInstanceRegister with the route: the minutes, the route taken, then its " +
                  "fade, the fireflies",
                  $"AddTempItem(1,{QC.Item.UnderseaRuinsFireflies}) | 1:Player.MessageSpecial(7002,30) | " +
                  $"1:Player.DelKeyItem({route}) | 1:Player.MessageSpecial(7001,{route})",
                  C5Run(() => q.Script.AfterInstanceRegister(q), run, engine, new[] { with }));
            var without = C5I1Player(2, pod);
            var (q2, run2, engine2) = C5Darkness(without);
            Check("c5 i1: darkness afterInstanceRegister without the route: the minutes and the fireflies",
                  $"AddTempItem(2,{QC.Item.UnderseaRuinsFireflies}) | 2:Player.MessageSpecial(7002,30)",
                  C5Run(() => q2.Script.AfterInstanceRegister(q2), run2, engine2, new[] { without }));
        }
        {
            var (q, run, engine) = C5Darkness();
            Check("c5 i1: darkness onInstanceCreated: Amnaf, then Naja; onInstanceTimeUpdate xi.instance's",
                  "SpawnMob(17093132,7700) | SpawnMob(17093142,7700) | xi.instance.updateInstanceTime(7700,5,77)",
                  C5Run(() =>
                  {
                      q.Script.OnInstanceCreated(q);
                      q.Script.OnInstanceTimeUpdate(q, 5);
                  }, run, engine));
        }
        string Progress(int progress, bool naja = true, bool door = true)
        {
            var (q, run, engine) = C5Darkness();
            var n = new BattlefieldMobFake { Id = 17093142 };
            if (naja) engine.MobsById[n.Id] = n;
            var d = new InstanceNpcFake { Id = 17093408 };
            if (door) engine.NpcsById[d.Id] = d;
            string s = C5Run(() => q.Script.OnInstanceProgressUpdate(q, progress), run, engine, null, new[] { n });
            return d.Animations.Count == 0 ? s : s + " | door " + string.Join(",", d.Animations);
        }
        Check("c5 i1: darkness onInstanceProgressUpdate: 9 and 20 nothing, 10 and 19 Amnaf despawned", "||" +
              "DespawnMob(17093132,7700)|DespawnMob(17093132,7700)",
              $"{Progress(9)}|{Progress(20)}|{Progress(10)}|{Progress(19)}");
        Check("c5 i1: darkness onInstanceProgressUpdate 24: Naja ready 0 and Stage 2, Amnaf spawned; no Naja: " +
              "Amnaf only; 23 and 25 nothing",
              "GetMobByID(17093142,7700) | SpawnMob(17093132,7700) | 17093142:Mob.SetLocalVar(ready,0) | " +
              "17093142:Mob.SetLocalVar(Stage,2)|GetMobByID(17093142,7700) | SpawnMob(17093132,7700)||",
              $"{Progress(24)}|{Progress(24, naja: false)}|{Progress(23)}|{Progress(25)}");
        Check("c5 i1: darkness onInstanceProgressUpdate: 30 and 39 Amnaf despawned, 29 and 40 nothing",
              "DespawnMob(17093132,7700)|DespawnMob(17093132,7700)||",
              $"{Progress(30)}|{Progress(39)}|{Progress(29)}|{Progress(40)}");
        int openDoor = C5LuaNumber("scripts/enum/animation.codegen.lua", "OPEN_DOOR", 8);
        Check("c5 i1: darkness onInstanceProgressUpdate 48: the Psycheflayer, Naja ready 0 and Stage 3, the door " +
              "(DOOR_OFFSET + 8) opened (the Lua enum's OPEN_DOOR); no Naja, no door: the Psycheflayer only",
              "SpawnMob(17093133,7700) | GetMobByID(17093142,7700) | GetNPCByID(17093408,7700) | " +
              "17093142:Mob.SetLocalVar(ready,0) | 17093142:Mob.SetLocalVar(Stage,3) | door " + openDoor +
              "|SpawnMob(17093133,7700) | GetMobByID(17093142,7700) | GetNPCByID(17093408,7700)",
              $"{Progress(48)}|{Progress(48, naja: false, door: false)}");
        Check("c5 i1: darkness onInstanceProgressUpdate: 50 complete, 49 and 51 nothing", "Instance.Complete()||",
              $"{Progress(50)}|{Progress(49)}|{Progress(51)}");
        {
            var on = C5I1Player(1, pod, 1);
            var done = C5I1Player(2, pod, 2);
            var later = C5I1Player(3, pod + 1, 1);
            var (q, run, engine) = C5Darkness();
            run.CharList.AddRange(new[] { on, done, later });
            string exit = C5I1LuaMatch("scripts/zones/Nyzul_Isle/instances/path_of_darkness.lua",
                @"setPos\(([-0-9.]+),\s*([-0-9.]+),\s*([-0-9.]+),\s*([0-9]+),\s*([0-9]+)\)", "0,0,0,0,72");
            Check("c5 i1: darkness onInstanceComplete: status 2 for the one at status 1 on this mission, each sent " +
                  "to Alzadaal (the Lua's setPos)",
                  $"1:Player.SetMissionStatus({(int)MissionLog.ToAU},2) | 1:Player.SetPos({exit}) | " +
                  $"2:Player.SetPos({exit}) | 3:Player.SetPos({exit})",
                  C5Run(() => q.Script.OnInstanceComplete(q), run, engine, new[] { on, done, later }));
            foreach (var p in new[] { on, done, later }) p.Calls.Clear();
            run.CharList.RemoveAt(2);
            Check("c5 i1: darkness onInstanceFailure: MISSION_FAILED and 1 for each",
                  "1:Player.MessageSpecial(7003,10,10) | 1:Player.StartEvent(1) | " +
                  "2:Player.MessageSpecial(7003,10,10) | 2:Player.StartEvent(1)",
                  C5Run(() => q.Script.OnInstanceFailure(q), null, new InstanceEngineFake(),
                        new[] { on, done }));
        }
    }

    static void RunC5I1Nashmeira()
    {
        const int np = QC.Mission.Toau.NashmeirasPlea, mirror = QC.KeyItem.MythrilMirror;
        (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) Ctx(BattlefieldPlayerFake p = null)
        {
            var c = C5I1Ctx(new QC.Instances.NyzulIsle.NashmeirasPlea(), 7701, QC.Zone.NyzulIsle, p);
            c.Engine.MobIds["77/RAUBAHN"] = 17093145;
            c.Engine.MobIds["77/RAZFAHD"] = 17093143;
            c.Engine.MobIds["77/ALEXANDER"] = 17093144;
            c.Run.TimeLimit = 2700;
            c.Run.Entry = (-444, -4, 420, 127);
            return c;
        }
        string Reg(int toau, int status, bool hasMirror)
        {
            var (q, _, _) = Ctx(hasMirror ? C5I1Player(1, toau, status, mirror) : C5I1Player(1, toau, status));
            return q.Script.RegistryRequirements(q).ToString();
        }
        Check("c5 i1: plea registryRequirements: all three, no mirror, status 0, status 2, a later mission",
              "True False False False False",
              $"{Reg(np, 1, true)} {Reg(np, 1, false)} {Reg(np, 0, true)} {Reg(np, 2, true)} {Reg(np + 1, 1, true)}");
        string Entry(int toau)
        {
            var (q, _, _) = Ctx(C5I1Player(1, toau));
            return q.Script.EntryRequirements(q).ToString();
        }
        Check("c5 i1: plea entryRequirements: this mission, a later one, an earlier one", "True True False",
              $"{Entry(np)} {Entry(np + 1)} {Entry(np - 1)}");
        Check("c5 i1: plea onInstanceCreatedCallback: xi.instance's, then 405 for the members in the entrance zone",
              "xi.instance.onInstanceCreatedCallback(1,7701) | 1:Player.UpdateEvent(405,3,3,3,3,3,3,3) | " +
              "3:Player.UpdateEvent(405,3,3,3,3,3,3,3)",
              C5I1NyzulCallback(new QC.Instances.NyzulIsle.NashmeirasPlea(), 7701));
        {
            var p = C5I1Player(1, np, 1, mirror);
            var (q, run, engine) = Ctx(p);
            Check("c5 i1: plea afterInstanceRegister: the minutes (45), the mirror taken, no message; " +
                  "onInstanceCreated: Raubahn, then Razfahd",
                  $"SpawnMob(17093145,7701) | SpawnMob(17093143,7701) | 1:Player.MessageSpecial(7002,45) | " +
                  $"1:Player.DelKeyItem({mirror})",
                  C5Run(() =>
                  {
                      q.Script.AfterInstanceRegister(q);
                      q.Script.OnInstanceCreated(q);
                  }, run, engine, new[] { p }));
        }
        {
            var a = C5I1Player(1, np, 1);
            var b = C5I1Player(2, np, 2);
            var (q, run, engine) = Ctx();
            run.CharList.AddRange(new[] { a, b });
            Check("c5 i1: plea onInstanceProgressUpdate 4: both despawned, 203 and the entry position for each, " +
                  "Alexander spawned",
                  "DespawnMob(17093145,7701) | DespawnMob(17093143,7701) | SpawnMob(17093144,7701) | " +
                  "1:Player.StartEvent(203) | 1:Player.SetPos(-444,-4,420,127) | 2:Player.StartEvent(203) | " +
                  "2:Player.SetPos(-444,-4,420,127)",
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 4), run, engine, new[] { a, b }));
            foreach (var p in new[] { a, b }) p.Calls.Clear();
            engine.Calls.Clear();
            Check("c5 i1: plea onInstanceProgressUpdate: 5 complete, 3 and 6 nothing", "Instance.Complete()||",
                  C5Run(() => q.Script.OnInstanceProgressUpdate(q, 5), run, engine) + "|" +
                  C5Run(() =>
                  {
                      run.Calls.Clear();
                      q.Script.OnInstanceProgressUpdate(q, 3);
                      q.Script.OnInstanceProgressUpdate(q, 6);
                  }, run, engine, new[] { a, b }) + "|");
            run.Calls.Clear();
            Check("c5 i1: plea onInstanceComplete: status 2 for the one at status 1, each sent to Alzadaal",
                  $"1:Player.SetMissionStatus({(int)MissionLog.ToAU},2) | 1:Player.SetPos(0,0,0,0,72) | " +
                  "2:Player.SetPos(0,0,0,0,72)",
                  C5Run(() => q.Script.OnInstanceComplete(q), run, engine, new[] { a, b }));
            foreach (var p in new[] { a, b }) p.Calls.Clear();
            Check("c5 i1: plea onInstanceFailure: MISSION_FAILED and 1 for each; onEventFinish does nothing",
                  "1:Player.MessageSpecial(7003,10,10) | 1:Player.StartEvent(1) | " +
                  "2:Player.MessageSpecial(7003,10,10) | 2:Player.StartEvent(1)",
                  C5Run(() =>
                  {
                      q.Script.OnInstanceFailure(q);
                      q.Player = a;
                      q.Script.OnEventFinish(q, 1, 0);
                  }, run, engine, new[] { a, b }));
        }
    }

    static void RunC5I1Colossus()
    {
        const int cell = QC.KeyItem.LightningCell;
        (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) Ctx(BattlefieldPlayerFake p = null)
        {
            var c = C5I1Ctx(new QC.Instances.NyzulIsle.WakingTheColossus(), 7702, QC.Zone.NyzulIsle, p);
            c.Engine.MobIds["77/ALEXANDER_WTC"] = 17093148;
            c.Run.TimeLimit = 900;
            return c;
        }
        BattlefieldPlayerFake P(int id, bool hasCell, int waking, int divine)
        {
            var p = hasCell ? C5I1Player(id, -1, 0, cell) : C5I1Player(id);
            p.QuestVars["AhtUrghan/WAKING_THE_COLOSSUS/Prog"] = waking;
            p.QuestVars["AhtUrghan/DIVINE_INTERFERENCE/Prog"] = divine;
            return p;
        }
        string Req(bool registry, bool hasCell, int waking, int divine)
        {
            var (q, _, _) = Ctx(P(1, hasCell, waking, divine));
            return (registry ? q.Script.RegistryRequirements(q) : q.Script.EntryRequirements(q)).ToString();
        }
        foreach (bool registry in new[] { true, false })
            Check($"c5 i1: colossus {(registry ? "registry" : "entry")}Requirements: the cell with Waking 3, with " +
                  "Divine 3, with both 2; no cell with Waking 3, with Divine 3", "True True False False False",
                  $"{Req(registry, true, 3, 0)} {Req(registry, true, 2, 3)} {Req(registry, true, 2, 2)} " +
                  $"{Req(registry, false, 3, 0)} {Req(registry, false, 0, 3)}");
        Check("c5 i1: colossus onInstanceCreatedCallback: xi.instance's, then 405 for the members in the entrance " +
              "zone", "xi.instance.onInstanceCreatedCallback(1,7702) | 1:Player.UpdateEvent(405,3,3,3,3,3,3,3) | " +
                      "3:Player.UpdateEvent(405,3,3,3,3,3,3,3)",
              C5I1NyzulCallback(new QC.Instances.NyzulIsle.WakingTheColossus(), 7702));
        {
            var p = P(1, true, 3, 0);
            var (q, run, engine) = Ctx(p);
            Check("c5 i1: colossus afterInstanceRegister: the minutes (15), the cell taken, LIGHTNING_CELL_SPARKS; " +
                  "onInstanceCreated: Alexander",
                  $"SpawnMob(17093148,7702) | 1:Player.MessageSpecial(7002,15) | 1:Player.DelKeyItem({cell}) | " +
                  $"1:Player.MessageSpecial(7006,{cell})",
                  C5Run(() =>
                  {
                      q.Script.AfterInstanceRegister(q);
                      q.Script.OnInstanceCreated(q);
                  }, run, engine, new[] { p }));
            Check("c5 i1: colossus onInstanceProgressUpdate: 1 complete, 0 and 2 nothing", "Instance.Complete()",
                  C5Run(() =>
                  {
                      run.Calls.Clear();
                      q.Script.OnInstanceProgressUpdate(q, 0);
                      q.Script.OnInstanceProgressUpdate(q, 1);
                      q.Script.OnInstanceProgressUpdate(q, 2);
                  }, run, new InstanceEngineFake()));
        }
        {
            BattlefieldPlayerFake S(int id, QuestStatus waking, QuestStatus divine)
            {
                var p = C5I1Player(id);
                p.QuestStatuses["AhtUrghan/WAKING_THE_COLOSSUS"] = waking;
                p.QuestStatuses["AhtUrghan/DIVINE_INTERFERENCE"] = divine;
                return p;
            }
            var w = S(1, QuestStatus.Accepted, QuestStatus.Accepted);
            var d = S(2, QuestStatus.Completed, QuestStatus.Accepted);
            var n = S(3, QuestStatus.Completed, QuestStatus.Completed);
            var (q, run, engine) = Ctx();
            run.CharList.AddRange(new[] { w, d, n });
            Check("c5 i1: colossus onInstanceComplete: 1 each, then Waking's Prog 4 when Waking is accepted (Divine " +
                  "too: Waking first), else Divine's, else nothing",
                  "1:Player.StartEvent(1) | 1:Player.SetQuestVar(AhtUrghan,WAKING_THE_COLOSSUS,Prog,4) | " +
                  "2:Player.StartEvent(1) | 2:Player.SetQuestVar(AhtUrghan,DIVINE_INTERFERENCE,Prog,4) | " +
                  "3:Player.StartEvent(1)",
                  C5Run(() => q.Script.OnInstanceComplete(q), run, engine, new[] { w, d, n }));
            foreach (var p in new[] { w, d, n }) p.Calls.Clear();
            Check("c5 i1: colossus onInstanceFailure: MISSION_FAILED and 1 for each",
                  "1:Player.MessageSpecial(7003,10,10) | 1:Player.StartEvent(1) | " +
                  "2:Player.MessageSpecial(7003,10,10) | 2:Player.StartEvent(1) | " +
                  "3:Player.MessageSpecial(7003,10,10) | 3:Player.StartEvent(1)",
                  C5Run(() => q.Script.OnInstanceFailure(q), run, engine, new[] { w, d, n }));
            foreach (var p in new[] { w, d, n }) p.Calls.Clear();
            engine.Instances[w.CharId] = run;
            q.Player = w;
            string exit = C5I1LuaMatch("scripts/zones/Nyzul_Isle/instances/waking_the_colossus.lua",
                @"setPos\(([-0-9.]+),\s*([-0-9.]+),\s*([-0-9.]+),\s*([0-9]+),\s*xi\.zone\.ALZADAAL_UNDERSEA_RUINS\)",
                "180,-0.05,20,0");
            var e = exit.Split(',');
            string pos = string.Join(",", e.Take(3).Select(C5I1Num)) + "," + e[3] + ",72";
            Check("c5 i1: colossus onEventFinish 1: each char of the player's run sent to Alzadaal (the Lua's " +
                  "setPos); 51: nothing",
                  $"1:Player.SetPos({pos}) | 2:Player.SetPos({pos}) | 3:Player.SetPos({pos})",
                  C5Run(() =>
                  {
                      q.Script.OnEventFinish(q, 1, 0);
                      q.Script.OnEventFinish(q, 51, 0);
                  }, null, new InstanceEngineFake(), new[] { w, d, n }));
            engine.Instances.Clear();
            Check("c5 i1: colossus onEventFinish with no instance raises before the csid check (getChars on nil)",
                  "threw InvalidOperationException: attempt to index local 'instance'",
                  C5Run(() => q.Script.OnEventFinish(q, 51, 0), null, new InstanceEngineFake()));
        }
    }

    static void RunC5I1Light()
    {
        const int key = QC.KeyItem.MineShaftKey, off = 17158192;
        const string prog = "Quest[7][19]Prog";
        (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) Ctx(BattlefieldPlayerFake p = null)
        {
            var c = C5I1Ctx(new QC.Instances.RuhotzSilvermines.LightInTheDarkness(), 9300, QC.Zone.RuhotzSilvermines,
                            p);
            c.Engine.MobIds["93/SAPPHIRINE_QUADAV_OFFSET"] = off;
            return c;
        }
        {
            var (q, _, _) = Ctx(C5I1Player(1, -1, 0, key));
            var (q2, _, _) = Ctx(C5I1Player(2));
            Check("c5 i1: light registry and entryRequirements: the key, none", "True True False False",
                  $"{q.Script.RegistryRequirements(q)} {q.Script.EntryRequirements(q)} " +
                  $"{q2.Script.RegistryRequirements(q2)} {q2.Script.EntryRequirements(q2)}");
            var (q3, run3, engine3) = Ctx(C5I1Player(3));
            Check("c5 i1: light onInstanceCreated: the ten Quadav (offset + 0 to 9)",
                  string.Join(" | ", Enumerable.Range(0, 10).Select(i => $"SpawnMob({off + i},9300)")),
                  C5Run(() => q3.Script.OnInstanceCreated(q3), run3, engine3));
        }
        string Register(QuestStatus status, int progVar)
        {
            var p = C5I1Player(1, -1, 0, key);
            p.QuestStatuses["CrystalWar/LIGHT_IN_THE_DARKNESS"] = status;
            p.CharVars[prog] = progVar;
            var (q, run, engine) = Ctx(p);
            return C5Run(() => q.Script.AfterInstanceRegister(q), run, engine, new[] { p });
        }
        Check("c5 i1: light afterInstanceRegister: the key taken, then 4 when accepted at Prog 4 or 7 only",
              $"1:Player.DelKeyItem({key}) | 1:Player.StartEvent(4)|1:Player.DelKeyItem({key}) | " +
              $"1:Player.StartEvent(4)|1:Player.DelKeyItem({key})|1:Player.DelKeyItem({key})|" +
              $"1:Player.DelKeyItem({key})",
              $"{Register(QuestStatus.Accepted, 4)}|{Register(QuestStatus.Accepted, 7)}|" +
              $"{Register(QuestStatus.Accepted, 5)}|{Register(QuestStatus.Completed, 4)}|" +
              $"{Register(QuestStatus.Available, 7)}");
        string Count(int dead, bool missing = false)
        {
            var (q, run, engine) = Ctx();
            for (int i = 0; i <= 9; i++)
            {
                if (missing && i == 0) continue;
                engine.MobsById[off + i] = new BattlefieldMobFake
                {
                    Id = off + i, IsSpawned = true, HP = i < dead ? 0 : 1,
                };
            }
            q.Script.OnInstanceTimeUpdate(q, 5);
            return string.Join(",", run.Calls);
        }
        Check("c5 i1: light onInstanceTimeUpdate: 6 dead nothing, 7 and 10 complete, 7 with the first nil (6 " +
              "counted) nothing", "|Instance.Complete()|Instance.Complete()|",
              $"{Count(6)}|{Count(7)}|{Count(10)}|{Count(7, missing: true)}");
        {
            BattlefieldPlayerFake V(int id, int progVar)
            {
                var p = C5I1Player(id);
                p.CharVars[prog] = progVar;
                return p;
            }
            var four = V(1, 4);
            var seven = V(2, 7);
            var five = V(3, 5);
            var (q, run, engine) = Ctx();
            run.CharList.AddRange(new[] { four, seven, five });
            string fail = C5I1LuaMatch("scripts/zones/Ruhotz_Silvermines/instances/light_in_the_darkness.lua",
                @"setPos\(([-0-9.]+),\s*([-0-9.]+),\s*([-0-9.]+),\s*([0-9]+),\s*([0-9]+)\)",
                "-385.602,21.97,456.359,0,90");
            var f = fail.Split(',');
            string pos = string.Join(",", f.Take(3).Select(C5I1Num)) + "," + f[3] + "," + f[4];
            Check("c5 i1: light onInstanceFailure: Prog 4 becomes 7 (7 and 5 stay), each sent to the Corroded Door " +
                  "(the Lua's setPos)",
                  $"1:Player.SetCharVar({prog},7,0) | 1:Player.SetPos({pos}) | 2:Player.SetPos({pos}) | " +
                  $"3:Player.SetPos({pos})",
                  C5Run(() => q.Script.OnInstanceFailure(q), run, engine, new[] { four, seven, five }));
            var four2 = V(1, 4);
            var seven2 = V(2, 7);
            var five2 = V(3, 5);
            var (q2, run2, engine2) = Ctx();
            run2.CharList.AddRange(new[] { four2, seven2, five2 });
            Check("c5 i1: light onInstanceComplete: Prog 4 and 7 become 5 (5 stays), 10000 each; " +
                  "onInstanceProgressUpdate nothing",
                  $"1:Player.SetCharVar({prog},5,0) | 1:Player.StartEvent(10000) | 2:Player.SetCharVar({prog},5,0) | " +
                  "2:Player.StartEvent(10000) | 3:Player.StartEvent(10000)",
                  C5Run(() =>
                  {
                      q2.Script.OnInstanceComplete(q2);
                      q2.Script.OnInstanceProgressUpdate(q2, 3);
                  }, run2, engine2, new[] { four2, seven2, five2 }));
        }
    }
}
