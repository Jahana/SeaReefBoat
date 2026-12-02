// XI.Verify.Quests -- quest rework C5, branch I2: Nyzul Isle Investigation, Ambuscade and the eleven instance scripts
// only the GM !instance command reaches or the engine never loads (Extermination, Troll Fugitives, Wamoura Farm Raid,
// Preemptive Strike, the four Salvage remnants, the three doomvoids), each hook over fakes, both sides of each
// condition. The expected calls were read from the Lua files' text at the Lua commit (c6a0bce8, the files as at
// 72a082f0), not from the ports. The flows reach Nyzul's entry, floor 1 and its failure and Ambuscade's run; the
// eleven others are waived whole (reachable only through !instance, or no instance_list row), so these checks pin
// every hook body; Nyzul's floor generation (pickSetPoint: the boss floor, the free floor and its timer, the
// objective list, the gear objective, the runes) and the arms its flows do not reach are pinned here too.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // the hook run in a catch: the run's calls, the engine's, then each other fake's (a player's and a mob's with
    // "<id>:", an NPC's as it records them), or what it threw
    static string C5I2Run(Action hook, InstanceRunFake run, InstanceEngineFake engine, params object[] others)
    {
        try
        {
            hook();
        }
        catch (Exception e)
        {
            return "threw " + e.GetType().Name + ": " + e.Message;
        }
        var all = new List<string>();
        if (run != null) all.AddRange(run.Calls);
        all.AddRange(engine.Calls);
        foreach (var o in others)
        {
            switch (o)
            {
                case BattlefieldPlayerFake p:
                    all.AddRange(p.Calls.Select(c => $"{p.CharId}:{c}"));
                    break;
                case BattlefieldMobFake m:
                    all.AddRange(m.Calls.Select(c => $"{m.Id}:{c}"));
                    break;
                case InstanceNpcFake n:
                    all.AddRange(n.Calls);
                    break;
            }
        }
        return string.Join(" | ", all);
    }

    // a context of the script over a new engine and run (the player's run registered), each text name given the
    // number 7000 + its place
    static (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) C5I2Ctx(
        InstanceScript script, int zone, int runId, BattlefieldPlayerFake player = null, params string[] texts)
    {
        var engine = new InstanceEngineFake();
        for (int i = 0; i < texts.Length; i++) engine.Texts[$"{zone}/{texts[i]}"] = 7000 + i;
        var run = new InstanceRunFake { Id = runId, ZoneId = zone, TimeLimit = 1800 };
        var q = new InstanceContextFake(script, engine) { Player = player, Instance = run };
        if (player != null) engine.Instances[player.CharId] = run;
        return (q, run, engine);
    }

    static BattlefieldPlayerFake C5I2Player(int id, int level = 75, bool keyItem = false, int keyItemId = 0)
    {
        var p = new BattlefieldPlayerFake { CharId = id, MainLevel = level };
        if (keyItem) p.KeyItems[keyItemId] = true;
        return p;
    }

    static void RunC5I2()
    {
        Console.WriteLine("\n== c5 i2: Nyzul, Ambuscade and the unreachable instance scripts over fakes ==");
        RunC5I2Kind();
        RunC5I2Doomvoids();
        RunC5I2Assaults();
        RunC5I2Ambuscade();
        RunC5I2Nyzul();
        RunC5I2NyzulFloors();
        RunC5I2SilverSea();
        RunC5I2Arrapago();
        RunC5I2Bhaflau();
        RunC5I2Zhayolm();
    }

    static void RunC5I2Kind()
    {
        var all = new InstanceScript[]
        {
            new QC.Instances.NyzulIsle.NyzulIsleInvestigation(), new QC.Instances.MaquetteAbdhaljsLegionB.Ambuscade(),
            new QC.Instances.IlrusiAtoll.Extermination(), new QC.Instances.LebrosCavern.TrollFugitives(),
            new QC.Instances.LebrosCavern.WamouraFarmRaid(),
            new QC.Instances.MamoolJaTrainingGrounds.PreemptiveStrike(),
            new QC.Instances.ZhayolmRemnants.ZhayolmRemnants(), new QC.Instances.ArrapagoRemnants.ArrapagoRemnants(),
            new QC.Instances.BhaflauRemnants.BhaflauRemnants(), new QC.Instances.SilverSeaRemnants.SilverSeaRemnants(),
            new QC.Instances.EverbloomHollow.Doomvoid(), new QC.Instances.GhoyusReverie.Doomvoid(),
            new QC.Instances.RuhotzSilvermines.Doomvoid(),
        };
        Check("c5 i2: the keys and instance_list ids (0: no row)",
              "instance.nyzul_isle.nyzul_isle_investigation=7704 instance.maquette_abdhaljs-legion_b.ambuscade=30000 " +
              "instance.ilrusi_atoll.extermination=5502 instance.lebros_cavern.troll_fugitives=6302 " +
              "instance.lebros_cavern.wamoura_farm_raid=0 instance.mamool_ja_training_grounds.preemptive_strike=6601 " +
              "instance.zhayolm_remnants.zhayolm_remnants=7300 instance.arrapago_remnants.arrapago_remnants=7400 " +
              "instance.bhaflau_remnants.bhaflau_remnants=7500 instance.silver_sea_remnants.silver_sea_remnants=7600 " +
              "instance.everbloom_hollow.doomvoid=0 instance.ghoyus_reverie.doomvoid=12900 " +
              "instance.ruhotz_silvermines.doomvoid=0",
              string.Join(" ", all.Select(s => $"{s.Key}={s.InstanceId}")));
        Check("c5 i2: the LegacyPaths (the zones files)",
              "scripts/zones/Nyzul_Isle/instances/nyzul_isle_investigation " +
              "scripts/zones/Maquette_Abdhaljs-Legion_B/instances/ambuscade " +
              "scripts/zones/Ilrusi_Atoll/instances/extermination " +
              "scripts/zones/Lebros_Cavern/instances/troll_fugitives " +
              "scripts/zones/Lebros_Cavern/instances/wamoura_farm_raid " +
              "scripts/zones/Mamool_Ja_Training_Grounds/instances/preemptive_strike " +
              "scripts/zones/Zhayolm_Remnants/instances/zhayolm_remnants " +
              "scripts/zones/Arrapago_Remnants/instances/arrapago_remnants " +
              "scripts/zones/Bhaflau_Remnants/instances/bhaflau_remnants " +
              "scripts/zones/Silver_Sea_Remnants/instances/silver_sea_remnants " +
              "scripts/zones/Everbloom_Hollow/instances/doomvoid scripts/zones/Ghoyus_Reverie/instances/doomvoid " +
              "scripts/zones/Ruhotz_Silvermines/instances/doomvoid",
              string.Join(" ", all.Select(s => s.LegacyPath)));
        Check("c5 i2: the validator passes the thirteen", "",
              string.Join(";", all.SelectMany(s => InstanceScriptValidator.Validate(s))));
        const string nine = "instance:afterInstanceRegister,instance:onInstanceCreated," +
                            "instance:onInstanceCreatedCallback,instance:onInstanceTimeUpdate," +
                            "instance:onInstanceFailure," +
                            "instance:onInstanceProgressUpdate,instance:onInstanceComplete";
        string Labels(InstanceScript s) => string.Join(",", s.CoverageLabels());
        Check("c5 i2: the labels are the Lua files' fields (Hooks' order): Nyzul and the remnants with their " +
              "requirements, Arrapago with none (no registryRequirements or entryRequirements in its file); Nyzul's " +
              "free-floor callback after its hooks",
              "instance:registryRequirements,instance:entryRequirements," + nine +
              ",instance:onEventUpdate,instance:onEventFinish,callback:freeFloorDone | " +
              "instance:registryRequirements,instance:entryRequirements," + nine +
              ",instance:onEventUpdate,instance:onEventFinish,instance:onTriggerAreaEnter," +
              "instance:onTriggerAreaLeave | " +
              nine + ",instance:onEventUpdate,instance:onEventFinish,instance:onTriggerAreaEnter | " +
              "instance:registryRequirements,instance:entryRequirements," + nine +
              ",instance:onEventUpdate,instance:onEventFinish,instance:onTriggerAreaEnter",
              $"{Labels(all[0])} | {Labels(all[6])} | {Labels(all[7])} | {Labels(all[8])}");
        Check("c5 i2: ... Silver Sea as Bhaflau; Ambuscade and the four assaults the seven and the two event hooks; " +
              "the doomvoids the seven",
              $"True | {nine},instance:onEventUpdate,instance:onEventFinish x5 | {nine} x3",
              $"{Labels(all[9]) == Labels(all[8])} | " +
              (all.Skip(1).Take(5).Select(Labels).Distinct().SingleOrDefault() ?? "differ") + " x5 | " +
              (all.Skip(10).Select(Labels).Distinct().SingleOrDefault() ?? "differ") + " x3");
        Check("c5 i2: the doomvoids' class names (three classes, by zone)", "Doomvoid Doomvoid Doomvoid",
              string.Join(" ", all.Skip(10).Select(s => s.GetType().Name)));
    }

    static void RunC5I2Doomvoids()
    {
        foreach (var (script, zone, id) in new (InstanceScript, int, int)[]
                 {
                     (new QC.Instances.EverbloomHollow.Doomvoid(), QC.Zone.EverbloomHollow, 0),
                     (new QC.Instances.GhoyusReverie.Doomvoid(), QC.Zone.GhoyusReverie, 12900),
                     (new QC.Instances.RuhotzSilvermines.Doomvoid(), QC.Zone.RuhotzSilvermines, 0),
                 })
        {
            string name = $"c5 i2: doomvoid ({zone})";
            var p = C5I2Player(1);
            var (q, run, engine) = C5I2Ctx(script, zone, id, p);
            Check($"{name}: onInstanceCreated, afterInstanceRegister, onInstanceTimeUpdate, onInstanceProgressUpdate " +
                  "and onInstanceComplete do nothing", "",
                  C5I2Run(() =>
                  {
                      q.Script.OnInstanceCreated(q);
                      q.Script.AfterInstanceRegister(q);
                      q.Script.OnInstanceTimeUpdate(q, 1000);
                      q.Script.OnInstanceProgressUpdate(q, 5);
                      q.Script.OnInstanceComplete(q);
                  }, run, engine, p));
            Check($"{name}: onInstanceCreatedCallback sets the char on the run and into its zone",
                  $"setInstance(1,instance) | 1:Player.SetPos(0,0,0,0,{zone})",
                  C5I2Run(() => q.Script.OnInstanceCreatedCallback(q), run, engine, p));
            var p2 = C5I2Player(2);
            var (q2, run2, engine2) = C5I2Ctx(script, zone, id, p2);
            q2.Instance = null;
            Check($"{name}: onInstanceCreatedCallback with no run: nothing", "",
                  C5I2Run(() => q2.Script.OnInstanceCreatedCallback(q2), run2, engine2, p2));
            var a = C5I2Player(3);
            var b = C5I2Player(4);
            var (q3, run3, engine3) = C5I2Ctx(script, zone, id);
            run3.CharList.AddRange(new[] { a, b });
            Check($"{name}: onInstanceFailure sends each char to Mhaura",
                  "3:Player.SetPos(-34.2,-16,58,32,249) | 4:Player.SetPos(-34.2,-16,58,32,249)",
                  C5I2Run(() => q3.Script.OnInstanceFailure(q3), run3, engine3, a, b));
        }
    }

    // the three assaults with runes (Extermination, Troll Fugitives, Preemptive Strike) and Wamoura Farm Raid
    static void RunC5I2Assaults()
    {
        string[] texts = { "ASSAULT_START_OFFSET", "ASSAULT_43_START", "TIME_TO_COMPLETE", "MISSION_FAILED",
                           "RUNE_UNLOCKED_POS" };
        // zone, run id, the start text's number and argument, the mob list's key, the progress that completes
        // (and whether a step above it does too), the rune and box positions
        var cases = new (InstanceScript Script, int Zone, int Run, string Name, int StartText, int StartArg,
            object MobKey, int Done, bool Above, string Rune, string Box, bool CreatedNpcs, bool NilChecked)[]
        {
            (new QC.Instances.IlrusiAtoll.Extermination(), QC.Zone.IlrusiAtoll, 5502, "extermination", 7001, 43, 43,
             20, false, "290.857,-3.424,132.339,148", "293.637,-3.376,130.364,148", true, false),
            (new QC.Instances.LebrosCavern.TrollFugitives(), QC.Zone.LebrosCavern, 6302, "troll fugitives",
             7000 + 23, 23, 23, 15, true, "-376.272,-9.893,89.189,0", "-384.097,-10,84.954,49", true, true),
            (new QC.Instances.LebrosCavern.WamouraFarmRaid(), QC.Zone.LebrosCavern, 0, "wamoura farm raid",
             7000 + 27, 27, 27, 15, true, "414.29,-40.64,301.523,247", "410.41,-41.12,300.743,243", false, true),
            (new QC.Instances.MamoolJaTrainingGrounds.PreemptiveStrike(), QC.Zone.MamoolJaTrainingGrounds, 6601,
             "preemptive strike", 7000 + 12, 12, 1, 13, true, "-57,1,-101,49", "-57,1,-104,49", true, false),
        };
        const int rune = 17100001, box = 17100002;
        foreach (var c in cases)
        {
            string name = $"c5 i2: {c.Name}";
            InstanceEngineFake Ids(InstanceEngineFake e, bool npcs = true)
            {
                e.ZoneValues[$"{c.Zone}/npc/RUNE_OF_RELEASE"] = rune;
                e.ZoneValues[$"{c.Zone}/npc/ANCIENT_LOCKBOX"] = box;
                e.ZoneValues[$"{c.Zone}/npc/_1jo"] = 17100003;
                e.ZoneValues[$"{c.Zone}/npc/_jj3"] = 17100004;
                e.ZoneValues[$"{c.Zone}/npc/_jj5"] = 17100005;
                e.ZoneValues[$"{c.Zone}/npc/_jjc"] = 17100006;
                e.ZonePairLists[$"{c.Zone}/mob/{c.MobKey}"] = new[] { 17100100, 17100101 };
                if (npcs)
                    for (int id = rune; id <= 17100006; id++) e.NpcsById[id] = new InstanceNpcFake { Id = id };
                return e;
            }
            object[] Npcs(InstanceEngineFake e) => e.NpcsById.Values.Cast<object>().ToArray();
            {
                var p = C5I2Player(1);
                var (q, run, engine) = C5I2Ctx(c.Script, c.Zone, c.Run, p, texts);
                Check($"{name}: afterInstanceRegister: the start text and the minutes",
                      $"1:Player.MessageSpecial({c.StartText},{c.StartArg}) | 1:Player.MessageSpecial(7002,30)",
                      C5I2Run(() => q.Script.AfterInstanceRegister(q), run, engine, p));
            }
            {
                var (q, run, engine) = C5I2Ctx(c.Script, c.Zone, c.Run);
                Ids(engine);
                string spawns = $"SpawnMob(17100100,{c.Run}) | SpawnMob(17100101,{c.Run})";
                string expected = c.Name switch
                {
                    "extermination" =>
                        spawns + $" | GetNPCByID({rune},{c.Run}) | GetNPCByID({box},{c.Run}) | " +
                        $"GetNPCByID(17100003,{c.Run}) | GetNPCByID(17100004,{c.Run}) | " +
                        $"GetNPCByID(17100005,{c.Run}) | GetNPCByID(17100006,{c.Run}) | " +
                        $"Npc{rune}.SetPos({c.Rune}) | Npc{box}.SetPos({c.Box}) | Npc17100003.SetAnimation(8) | " +
                        "Npc17100004.SetAnimation(8) | Npc17100005.SetAnimation(8) | Npc17100006.SetAnimation(8)",
                    "wamoura farm raid" => spawns,
                    _ => spawns + $" | GetNPCByID({rune},{c.Run}) | GetNPCByID({box},{c.Run}) | " +
                         $"Npc{rune}.SetPos({c.Rune}) | Npc{box}.SetPos({c.Box})",
                };
                Check($"{name}: onInstanceCreated spawns the mob list" +
                      (c.CreatedNpcs ? " and sets the rune and the box" : " (no NPC)"),
                      expected, C5I2Run(() => q.Script.OnInstanceCreated(q), run, engine, Npcs(engine)));
                if (c.NilChecked && c.CreatedNpcs)
                {
                    var (qn, runn, enginen) = C5I2Ctx(c.Script, c.Zone, c.Run);
                    Ids(enginen, npcs: false);
                    Check($"{name}: onInstanceCreated with no rune or box in the run: looked up, not set",
                          spawns + $" | GetNPCByID({rune},{c.Run}) | GetNPCByID({box},{c.Run})",
                          C5I2Run(() => qn.Script.OnInstanceCreated(qn), runn, enginen));
                }
                if (!c.NilChecked)
                {
                    var (qn, runn, enginen) = C5I2Ctx(c.Script, c.Zone, c.Run);
                    Ids(enginen, npcs: false);
                    Check($"{name}: onInstanceCreated with no rune in the run raises (no nil check in the Lua)",
                          "threw NullReferenceException",
                          C5I2Run(() => qn.Script.OnInstanceCreated(qn), runn, enginen).Split(':')[0]);
                }
                var (qm, runm, enginem) = C5I2Ctx(c.Script, c.Zone, c.Run);
                Check($"{name}: onInstanceCreated with no mob list raises (pairs over nil)",
                      $"threw InvalidOperationException: pairs over nil: {c.Zone}/mob/{c.MobKey}",
                      C5I2Run(() => qm.Script.OnInstanceCreated(qm), runm, enginem));
                if (c.Name != "extermination")
                {
                    // the tree's data (review N1): Lebros Cavern's ID.mob[23] and [27] are { MOBS_START = { ... } },
                    // so pairs hands SpawnMob a table; Mamool Ja's ID.mob[1] is nil (only [12] is there)
                    var (qr, runr, enginer) = C5I2Ctx(c.Script, c.Zone, c.Run);
                    Ids(enginer);
                    enginer.ZonePairLists.Clear();
                    bool nilList = c.Name == "preemptive strike";
                    if (nilList) enginer.ZonePairLists[$"{c.Zone}/mob/12"] = new[] { 17100100, 17100101 };
                    else enginer.ZonePairTables.Add($"{c.Zone}/mob/{c.MobKey}");
                    string got = C5I2Run(() => qr.Script.OnInstanceCreated(qr), runr, enginer);
                    int calls = runr.Calls.Count + enginer.Calls.Count +
                                enginer.NpcsById.Values.OfType<InstanceNpcFake>().Sum(n => n.Calls.Count);
                    Check($"{name}: onInstanceCreated on the tree's ID.mob raises before any spawn or setPos " +
                          (nilList ? "(ID.mob[1] nil)" : $"(ID.mob[{c.MobKey}] a table of a table)"),
                          (nilList ? $"threw InvalidOperationException: pairs over nil: {c.Zone}/mob/1"
                                   : "threw InvalidOperationException: pairs: a table where a number was looked for") +
                          " | 0 calls",
                          got + $" | {calls} calls");
                }
            }
            {
                var p = C5I2Player(2);
                var (q, run, engine) = C5I2Ctx(c.Script, c.Zone, c.Run, p);
                Check($"{name}: onInstanceCreatedCallback sets the char on the run and into its zone; with no run " +
                      "nothing",
                      $"setInstance(2,instance) | 2:Player.SetPos(0,0,0,0,{c.Zone})|",
                      C5I2Run(() => q.Script.OnInstanceCreatedCallback(q), run, engine, p) + "|" +
                      C5I2Run(() =>
                      {
                          var (q0, _, _) = C5I2Ctx(c.Script, c.Zone, c.Run, C5I2Player(3));
                          q0.Instance = null;
                          q0.Script.OnInstanceCreatedCallback(q0);
                      }, null, new InstanceEngineFake()));
                engine.Calls.Clear();
                Check($"{name}: onInstanceTimeUpdate is xi.instance.updateInstanceTime with the zone's texts",
                      $"xi.instance.updateInstanceTime({c.Run},61000,{c.Zone})",
                      C5I2Run(() => q.Script.OnInstanceTimeUpdate(q, 61000), run, engine));
            }
            {
                var a = C5I2Player(4);
                var b = C5I2Player(5);
                var (q, run, engine) = C5I2Ctx(c.Script, c.Zone, c.Run, null, texts);
                run.CharList.AddRange(new[] { a, b });
                Check($"{name}: onInstanceFailure: MISSION_FAILED and 102 for each char",
                      "4:Player.MessageSpecial(7003,10,10) | 4:Player.StartEvent(102) | " +
                      "5:Player.MessageSpecial(7003,10,10) | 5:Player.StartEvent(102)",
                      C5I2Run(() => q.Script.OnInstanceFailure(q), run, engine, a, b));
            }
            {
                string Progress(int progress)
                {
                    var (q, run, engine) = C5I2Ctx(c.Script, c.Zone, c.Run);
                    return C5I2Run(() => q.Script.OnInstanceProgressUpdate(q, progress), run, engine);
                }
                Check($"{name}: onInstanceProgressUpdate below {c.Done}: nothing; at it: complete; above it: " +
                      (c.Above ? "complete" : "nothing"),
                      $"|Instance.Complete()|{(c.Above ? "Instance.Complete()" : "")}",
                      $"{Progress(c.Done - 1)}|{Progress(c.Done)}|{Progress(c.Done + 1)}");
            }
            {
                var a = C5I2Player(6);
                var b = C5I2Player(7);
                var (q, run, engine) = C5I2Ctx(c.Script, c.Zone, c.Run, null, texts);
                Ids(engine);
                run.CharList.AddRange(new[] { a, b });
                string unlocked = c.Name == "wamoura farm raid" ? "7,8" : "8,8";
                string npcCalls = c.Name == "wamoura farm raid"
                    ? $"Npc{rune}.SetPos({c.Rune}) | Npc{rune}.SetStatus(0) | Npc{box}.SetPos({c.Box}) | " +
                      $"Npc{box}.SetStatus(0)"
                    : $"Npc{rune}.SetStatus(0) | Npc{box}.SetStatus(0)";
                Check($"{name}: onInstanceComplete: RUNE_UNLOCKED_POS ({unlocked}) for each char, the rune and the " +
                      "box NORMAL" + (c.Name == "wamoura farm raid" ? " at the run's end" : ""),
                      $"GetNPCByID({rune},{c.Run}) | GetNPCByID({box},{c.Run}) | " +
                      $"6:Player.MessageSpecial(7004,{unlocked}) | 7:Player.MessageSpecial(7004,{unlocked}) | " +
                      npcCalls,
                      C5I2Run(() => q.Script.OnInstanceComplete(q), run, engine,
                          new object[] { a, b }.Concat(Npcs(engine)).ToArray()));
                if (c.NilChecked)
                {
                    var (qn, runn, enginen) = C5I2Ctx(c.Script, c.Zone, c.Run, null, texts);
                    Ids(enginen, npcs: false);
                    Check($"{name}: onInstanceComplete with no rune or box in the run: looked up, not set",
                          $"GetNPCByID({rune},{c.Run}) | GetNPCByID({box},{c.Run})",
                          C5I2Run(() => qn.Script.OnInstanceComplete(qn), runn, enginen));
                }
            }
            {
                var p = C5I2Player(8);
                var (q, run, engine) = C5I2Ctx(c.Script, c.Zone, c.Run, p);
                Check($"{name}: onEventUpdate and onEventFinish are empty functions", "",
                      C5I2Run(() =>
                      {
                          q.Script.OnEventUpdate(q, 102, 0);
                          q.Script.OnEventFinish(q, 102, 1);
                      }, run, engine, p));
            }
        }
    }

    static void RunC5I2Ambuscade()
    {
        var script = new QC.Instances.MaquetteAbdhaljsLegionB.Ambuscade();
        const int zone = QC.Zone.MaquetteAbdhaljsLegionB;
        {
            var (q, run, engine) = C5I2Ctx(script, zone, 30000);
            engine.ZonePairLists[$"{zone}/mob"] = new[] { 17952867, 17952868 };
            Check("c5 i2: ambuscade onInstanceCreated spawns every ID.mob entry, in pairs' order",
                  "SpawnMob(17952867,30000) | SpawnMob(17952868,30000)",
                  C5I2Run(() => q.Script.OnInstanceCreated(q), run, engine));
        }
        {
            var p = C5I2Player(1);
            var (q, run, engine) = C5I2Ctx(script, zone, 30000, p);
            Check("c5 i2: ambuscade onInstanceCreatedCallback sets the char on the run and into its zone",
                  $"setInstance(1,instance) | 1:Player.SetPos(0,0,0,0,{zone})",
                  C5I2Run(() => q.Script.OnInstanceCreatedCallback(q), run, engine, p));
            engine.Calls.Clear();
            p.Calls.Clear();
            q.Instance = null;
            Check("c5 i2: ambuscade onInstanceCreatedCallback with no run: nothing", "",
                  C5I2Run(() => q.Script.OnInstanceCreatedCallback(q), run, engine, p));
        }
        {
            var p = C5I2Player(2);
            var (q, run, engine) = C5I2Ctx(script, zone, 30000, p);
            run.TimeLimit = 1800;
            Check("c5 i2: ambuscade afterInstanceRegister: the countdown of the run's time limit", "countdown(2,1800)",
                  C5I2Run(() => q.Script.AfterInstanceRegister(q), run, engine, p));
        }
        {
            string Tick(params bool[] alive)
            {
                var (q, run, engine) = C5I2Ctx(script, zone, 30000);
                for (int i = 0; i < alive.Length; i++)
                    run.MobList.Add(new BattlefieldMobFake
                    {
                        Id = 100 + i, IsSpawned = alive[i], HP = alive[i] ? 1 : 0,
                    });
                return C5I2Run(() => q.Script.OnInstanceTimeUpdate(q, 1000), run, engine);
            }
            Check("c5 i2: ambuscade onInstanceTimeUpdate completes when no mob of the run is alive (none, all dead), " +
                  "not while one is (the first, the last)",
                  "Instance.Complete()|Instance.Complete()||",
                  $"{Tick()}|{Tick(false, false)}|{Tick(true, false)}|{Tick(false, true)}");
        }
        {
            var (q, run, engine) = C5I2Ctx(script, zone, 30000);
            Check("c5 i2: ambuscade onInstanceFailure and onInstanceComplete are xi.ambuscade's; " +
                  "onInstanceProgressUpdate an empty function",
                  "xi.ambuscade.onInstanceFailure(instance) | xi.ambuscade.onInstanceComplete(instance)",
                  C5I2Run(() =>
                  {
                      q.Script.OnInstanceFailure(q);
                      q.Script.OnInstanceProgressUpdate(q, 3);
                      q.Script.OnInstanceComplete(q);
                  }, run, engine));
        }
        {
            var p = C5I2Player(3);
            var (q, run, engine) = C5I2Ctx(script, zone, 30000, p);
            Check("c5 i2: ambuscade onEventUpdate does nothing; onEventFinish of 10001 sends the char to Mhaura, of " +
                  "another csid nothing",
                  "3:Player.SetPos(-34.2,-16,58,32,249)",
                  C5I2Run(() =>
                  {
                      q.Script.OnEventUpdate(q, 10001, 0);
                      q.Script.OnEventFinish(q, 10000, 0);
                      q.Script.OnEventFinish(q, 10001, 0);
                  }, run, engine, p));
        }
    }

    static readonly string[] C5I2NyzulTexts =
    {
        "COMMENCE", "TIME_TO_COMPLETE", "KEYITEM_LOST", "MISSION_FAILED", "WELCOME_TO_FLOOR", "OBJECTIVE_TEXT_OFFSET",
        "ELIMINATE_ALL_ENEMIES",
    };

    static (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine) C5I2NyzulCtx(
        BattlefieldPlayerFake player = null) =>
        C5I2Ctx(new QC.Instances.NyzulIsle.NyzulIsleInvestigation(), QC.Zone.NyzulIsle, 7704, player,
                C5I2NyzulTexts);

    static void RunC5I2Nyzul()
    {
        const int orders = QC.KeyItem.NyzulIsleAssaultOrders;
        string Req(bool entry, bool has)
        {
            var (q, _, _) = C5I2NyzulCtx(C5I2Player(1, 75, has, orders));
            return (entry ? q.Script.EntryRequirements(q) : q.Script.RegistryRequirements(q)).ToString();
        }
        Check("c5 i2: nyzul registryRequirements and entryRequirements: the assault orders",
              "True False True False", $"{Req(false, true)} {Req(false, false)} {Req(true, true)} {Req(true, false)}");
        {
            var (q, run, engine) = C5I2NyzulCtx();
            Check("c5 i2: nyzul onInstanceCreated and onInstanceComplete are empty functions", "",
                  C5I2Run(() =>
                  {
                      q.Script.OnInstanceCreated(q);
                      q.Script.OnInstanceComplete(q);
                  }, run, engine));
        }
        {
            var p = C5I2Player(1);
            var near = C5I2Player(2);
            var far = C5I2Player(3);
            p.ZoneId = near.ZoneId = QC.Zone.AlzadaalUnderseaRuins;
            far.ZoneId = QC.Zone.NyzulIsle;
            p.PartyList = new List<IBattlefieldPlayer> { p, near, far };
            var (q, run, engine) = C5I2NyzulCtx(p);
            run.EntranceZoneId = QC.Zone.AlzadaalUnderseaRuins;
            Check("c5 i2: nyzul onInstanceCreatedCallback: xi.instance's, then 405 updated with seven 3s for each " +
                  "party member in the entrance zone",
                  "xi.instance.onInstanceCreatedCallback(1,7704) | 1:Player.UpdateEvent(405,3,3,3,3,3,3,3) | " +
                  "2:Player.UpdateEvent(405,3,3,3,3,3,3,3)",
                  C5I2Run(() => q.Script.OnInstanceCreatedCallback(q), run, engine, p, near, far));
        }
        {
            var p = C5I2Player(4, 75, true, orders);
            var (q, run, engine) = C5I2NyzulCtx(p);
            run.TimeLimit = 1800;
            Check("c5 i2: nyzul afterInstanceRegister: COMMENCE (51) and TIME_TO_COMPLETE by messageName, the " +
                  "fireflies, assaultEntered, the orders taken with KEYITEM_LOST",
                  $"messageName(4,7000,4,51) | messageName(4,7001,4,30) | " +
                  $"AddTempItem(4,{QC.Item.UnderseaRuinsFireflies}) | 4:Player.SetCharVar(assaultEntered,1,0) | " +
                  $"4:Player.DelKeyItem({orders}) | 4:Player.MessageSpecial(7002,{orders})",
                  C5I2Run(() => q.Script.AfterInstanceRegister(q), run, engine, p));
        }
        {
            var (q, run, engine) = C5I2NyzulCtx();
            Check("c5 i2: nyzul onInstanceTimeUpdate is xi.instance.updateInstanceTime with Nyzul Isle's texts",
                  $"xi.instance.updateInstanceTime(7704,3000,{QC.Zone.NyzulIsle})",
                  C5I2Run(() => q.Script.OnInstanceTimeUpdate(q, 3000), run, engine));
        }
        {
            var a = C5I2Player(5);
            var b = C5I2Player(6);
            var (q, run, engine) = C5I2NyzulCtx();
            run.CharList.AddRange(new[] { a, b });
            Check("c5 i2: nyzul onInstanceFailure: MISSION_FAILED (10, 10) and cutscene 1 for each char",
                  "5:Player.MessageSpecial(7003,10,10) | 5:Player.StartCutscene(1) | " +
                  "6:Player.MessageSpecial(7003,10,10) | 6:Player.StartCutscene(1)",
                  C5I2Run(() => q.Script.OnInstanceFailure(q), run, engine, a, b));
        }
        {
            string Progress(int progress, bool handled)
            {
                var (q, run, engine) = C5I2NyzulCtx();
                if (handled) engine.Truths["xi.nyzul.handleProgress"] = true;
                return C5I2Run(() => q.Script.OnInstanceProgressUpdate(q, progress), run, engine);
            }
            Check("c5 i2: nyzul onInstanceProgressUpdate: nothing at 0; above, xi.nyzul.handleProgress, and on its " +
                  "true xi.nyzul.activateRuneOfTransfer",
                  "|xi.nyzul.handleProgress(instance,3)|" +
                  "xi.nyzul.handleProgress(instance,3) | xi.nyzul.activateRuneOfTransfer(instance)",
                  $"{Progress(0, true)}|{Progress(3, false)}|{Progress(3, true)}");
        }
        {
            var p = C5I2Player(7);
            var (q, run, engine) = C5I2NyzulCtx(p);
            run.LocalVars["runeHandler"] = 8;
            Check("c5 i2: nyzul onEventUpdate: 95 from one not the rune handler, and another csid: nothing", "",
                  C5I2Run(() =>
                  {
                      q.Script.OnEventUpdate(q, 95, 0);
                      q.Script.OnEventUpdate(q, 94, 0);
                  }, run, engine, p));
        }
        {
            var p = C5I2Player(7);
            var other = C5I2Player(8);
            var (q, run, engine) = C5I2NyzulCtx(p);
            run.CharList.AddRange(new[] { p, other });
            Check("c5 i2: nyzul onEventFinish of 1 sends every char of the run to Alzadaal Undersea Ruins",
                  $"7:Player.SetPos(0,0,0,0,{QC.Zone.AlzadaalUnderseaRuins}) | " +
                  $"8:Player.SetPos(0,0,0,0,{QC.Zone.AlzadaalUnderseaRuins})",
                  C5I2Run(() => q.Script.OnEventFinish(q, 1, 0), run, engine, p, other));
        }
        {
            var p = C5I2Player(7);
            var (q, run, engine) = C5I2NyzulCtx(p);
            run.LocalVars["runeHandler"] = 7;
            Check("c5 i2: nyzul onEventFinish of 95 from the rune handler: the mobs, the pathos, the handler cleared",
                  "Instance.SetLocalVar(runeHandler,0) | xi.nyzul.prepareMobs(instance) | " +
                  "xi.nyzul.removePathos(instance) | xi.nyzul.addFloorPathos(instance)",
                  C5I2Run(() => q.Script.OnEventFinish(q, 95, 1), run, engine, p));
            run.Calls.Clear();
            engine.Calls.Clear();
            run.LocalVars["runeHandler"] = 8;
            Check("c5 i2: nyzul onEventFinish of 95 from another char, and of another csid: nothing", "",
                  C5I2Run(() =>
                  {
                      q.Script.OnEventFinish(q, 95, 1);
                      q.Script.OnEventFinish(q, 51, 0);
                  }, run, engine, p));
        }
    }

    // pickSetPoint, through 95's update from the rune handler: the floor layouts, the runes and the objectives
    static void RunC5I2NyzulFloors()
    {
        const string objective = "xi.nyzul.objective.", gear = "xi.nyzul.gearObjective.";
        const int offset = 17093001, entrance = 17093000;
        (InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine, BattlefieldPlayerFake P,
            BattlefieldPlayerFake Other, InstanceNpcFake[] Runes) Floor(int floor, int stage, int[] rolls,
                int firstStatus = QC.Instances.NyzulIsle.NyzulIsleInvestigation.StatusNormal,
                int secondStatus = QC.Instances.NyzulIsle.NyzulIsleInvestigation.StatusDisappear,
                bool freeFloorUsed = false, bool secondRune = true)
        {
            var p = C5I2Player(1);
            var other = C5I2Player(2);
            var (q, run, engine) = C5I2NyzulCtx(p);
            run.CharList.AddRange(new[] { p, other });
            run.LocalVars["runeHandler"] = 1;
            run.LocalVars["Nyzul_Current_Floor"] = floor;
            if (freeFloorUsed) run.LocalVars["freeFloor"] = 1;
            run.Stage = stage;
            engine.Globals[objective + "ELIMINATE_ENEMY_LEADER"] = 1;
            engine.Globals[objective + "ELIMINATE_ALL_ENEMIES"] = 5;
            engine.Globals[objective + "FREE_FLOOR"] = 6;
            engine.Globals[gear + "AVOID_AGRO"] = 1;
            engine.Globals[gear + "DO_NOT_DESTROY"] = 2;
            engine.GlobalLengths["xi.nyzul.FloorLayout"] = 5;
            for (int i = 0; i <= 4; i++)
                engine.GlobalEntries[$"xi.nyzul.FloorLayout[{i}]"] = new[] { 10.0 * i, -0.5, 20.0 * i };
            engine.ZoneValues[$"{QC.Zone.NyzulIsle}/npc/RUNE_OF_TRANSFER_OFFSET"] = offset;
            engine.ZoneValues[$"{QC.Zone.NyzulIsle}/npc/RUNE_OF_TRANSFER_ENTRANCE"] = entrance;
            var runes = new List<InstanceNpcFake>
            {
                new InstanceNpcFake { Id = offset, Status = firstStatus, Script = q.Script },
            };
            if (secondRune)
                runes.Add(new InstanceNpcFake { Id = offset + 1, Status = secondStatus, Script = q.Script });
            runes.Add(new InstanceNpcFake { Id = entrance, Script = q.Script });
            foreach (var n in runes) engine.NpcsById[n.Id] = n;
            foreach (int r in rolls) engine.Rolls.Enqueue(r);
            return (q, run, engine, p, other, runes.ToArray());
        }
        string Update((InstanceContextFake Q, InstanceRunFake Run, InstanceEngineFake Engine, BattlefieldPlayerFake P,
            BattlefieldPlayerFake Other, InstanceNpcFake[] Runes) f) =>
            C5I2Run(() => f.Q.Script.OnEventUpdate(f.Q, 95, 0), f.Run, f.Engine,
                new object[] { f.P, f.Other }.Concat(f.Runes).ToArray());

        Check("c5 i2: nyzul floor 20 (every 20th): Eliminate enemy leader on layout 0, the first disappeared rune " +
              "set there, the chars told the floor and the objective",
              "Instance.SetLocalVar(Nyzul_Isle_FloorLayout,3) | Instance.SetLocalVar(gearObjective,0) | " +
              "Instance.SetStage(1) | Instance.SetLocalVar(Nyzul_Isle_FloorLayout,0) | " +
              "Instance.SetLocalVar(menuChoice,1) | " +
              "math.randomInt(1,4,3) | GetNPCByID(17093001,7704) | GetNPCByID(17093002,7704) | " +
              "messageName(1,7004,1,20,20) | messageName(1,7006,1) | messageName(2,7004,2,20,20) | " +
              "messageName(2,7006,2) | math.randomInt(1,20,1) | " +
              "1:Player.SetPos(0,-0.5,0) | 2:Player.SetPos(0,-0.5,0) | " +
              "Npc17093002.SetAnimationSub(0) | Npc17093002.SetPos(0,-0.5,0,) | Npc17093002.SetStatus(0)",
              Update(Floor(20, 3, new[] { 3, 1 })));
        {
            var f = Floor(3, 2, new[] { 2, 1, 7 });
            string got = Update(f);
            Check("c5 i2: nyzul a free floor (a draw of 1 in 30, none yet): FREE_FLOOR, the freeFloor var, the " +
                  "entrance rune's 9 s timer; the chars told the floor only",
                  "Instance.SetLocalVar(Nyzul_Isle_FloorLayout,2) | Instance.SetLocalVar(gearObjective,0) | " +
                  "Instance.SetStage(6) | Instance.SetLocalVar(freeFloor,1) | Instance.SetLocalVar(menuChoice,7) | " +
                  "math.randomInt(1,4,2) | math.randomInt(1,30,1) | GetNPCByID(17093000,7704) | " +
                  "GetNPCByID(17093001,7704) | GetNPCByID(17093002,7704) | " +
                  "messageName(1,7004,1,3,3) | messageName(2,7004,2,3,3) | math.randomInt(1,20,7) | " +
                  "1:Player.SetPos(20,-0.5,40) | 2:Player.SetPos(20,-0.5,40) | " +
                  "Npc17093002.SetAnimationSub(0) | Npc17093002.SetPos(20,-0.5,40,) | Npc17093002.SetStatus(0) | " +
                  "Npc17093000.Timer(9000,freeFloorDone)",
                  got);
            f.Run.Calls.Clear();
            var entranceRune = f.Runes.Single(r => r.Id == entrance);
            var armed = entranceRune.InstanceTimers;
            Check("c5 i2: nyzul ... the timer armed on I1's seam: 9000 ms, freeFloorDone, the run captured",
                  "9000 freeFloorDone True",
                  armed.Count != 1 ? $"{armed.Count} timers"
                      : $"{armed[0].Ms} {armed[0].Callback.Name} " +
                        $"{armed[0].Captures.Length == 1 && armed[0].Captures[0] == f.Run}");
            var q = new InstanceContextFake(f.Q.Script, f.Engine);
            string fired = C5I2Run(() => InstanceCallbackArgsFake.Fire(q, entranceRune), f.Run,
                                   new InstanceEngineFake());
            Check("c5 i2: nyzul ... the timer fired: the captured run gets progress 15, callback:freeFloorDone reached",
                  "Instance.SetProgress(15)|callback:freeFloorDone",
                  fired + "|" + string.Join(",", q.ReachedLabels));
        }
        {
            // the NPC arming's checks (InstanceCallback.CheckArming, as live): another script's callback, a delay
            // below 0, and no script are refused
            var other = new QC.Instances.TheAshuTalif.TheBlackCoffin().Callbacks[0];
            var nyzul = new QC.Instances.NyzulIsle.NyzulIsleInvestigation();
            var mine = nyzul.Callbacks.Single();
            string Arm(InstanceScript s, InstanceCallback cb, int ms)
            {
                var n = new InstanceNpcFake { Id = 17093000, Script = s };
                try
                {
                    n.Timer(ms, cb, new InstanceRunFake { Id = 7704 });
                    return "armed " + string.Join(",", n.Calls);
                }
                catch (Exception e)
                {
                    return e.GetType().Name;
                }
            }
            Check("c5 i2: nyzul an NPC's timer: its own callback armed; another script's, a negative delay or no " +
                  "script refused",
                  "armed Npc17093000.Timer(9000,freeFloorDone)|InvalidOperationException|" +
                  "ArgumentOutOfRangeException|InvalidOperationException",
                  $"{Arm(nyzul, mine, 9000)}|{Arm(nyzul, other, 9000)}|{Arm(nyzul, mine, -1)}|{Arm(null, mine, 0)}");
            Check("c5 i2: nyzul the coverage labels: the ten hooks and callback:freeFloorDone",
                  "callback:freeFloorDone",
                  nyzul.CoverageLabels().Last());
        }
        Check("c5 i2: nyzul a draw of 1 with the free floor used: the objective list (1 to 5) without the stage's " +
              "place (2), the pick, a gear objective on a draw of 5 or less (AVOID_AGRO to DO_NOT_DESTROY)",
              "Instance.SetLocalVar(Nyzul_Isle_FloorLayout,1) | Instance.SetLocalVar(gearObjective,0) | " +
              "Instance.SetStage(1) | Instance.SetLocalVar(gearObjective,2) | Instance.SetLocalVar(menuChoice,4) | " +
              "math.randomInt(1,4,1) | math.randomInt(1,30,1) | utils.randomEntry({1 3 4 5}) | " +
              "math.randomInt(1,30,5) | math.randomInt(1,2,2) | GetNPCByID(17093001,7704) | " +
              "GetNPCByID(17093002,7704) | messageName(1,7004,1,4,4) | messageName(1,7006,1) | " +
              "messageName(2,7004,2,4,4) | messageName(2,7006,2) | math.randomInt(1,20,4) | " +
              "1:Player.SetPos(10,-0.5,20) | 1:Player.MessageSpecial(7008) | 2:Player.SetPos(10,-0.5,20) | " +
              "2:Player.MessageSpecial(7008) | " +
              "Npc17093002.SetAnimationSub(0) | Npc17093002.SetPos(10,-0.5,20,) | Npc17093002.SetStatus(0)",
              Update(Floor(4, 2, new[] { 1, 1, 5, 2, 4 }, freeFloorUsed: true)));
        Check("c5 i2: nyzul stage 0 and stage 6 keep the whole list; a draw above 5: no gear objective; the first " +
              "rune disappeared is the one set (the second not looked up)",
              "utils.randomEntry({1 2 3 4 5}) | GetNPCByID(17093001,7704) | Npc17093001.SetStatus(0)|" +
              "utils.randomEntry({1 2 3 4 5}) | GetNPCByID(17093001,7704) | Npc17093001.SetStatus(0)",
              string.Join("|", new[] { 0, 6 }.Select(stage =>
              {
                  var f = Floor(5, stage, new[] { 1, 2, 6, 3 },
                      firstStatus: QC.Instances.NyzulIsle.NyzulIsleInvestigation.StatusDisappear);
                  return string.Join(" | ", Update(f).Split(" | ").Where(c =>
                      c.StartsWith("utils.") || c.StartsWith("GetNPCByID") || c.Contains("SetStatus")));
              })));
        Check("c5 i2: nyzul stage 1 takes the first place out, stage 5 the last",
              "utils.randomEntry({2 3 4 5})|utils.randomEntry({1 2 3 4})",
              string.Join("|", new[] { 1, 5 }.Select(stage => string.Join(" | ",
                  Update(Floor(5, stage, new[] { 1, 2, 6, 3 })).Split(" | ")
                      .Where(c => c.StartsWith("utils."))))));
        Check("c5 i2: nyzul with the last stage's place past the list's end (7): nothing taken out; a rune not " +
              "in the run skipped, none disappeared: none set",
              "utils.randomEntry({1 2 3 4 5}) | GetNPCByID(17093001,7704) | GetNPCByID(17093002,7704)",
              string.Join(" | ", Update(Floor(5, 7, new[] { 1, 2, 6, 3 }, secondStatus:
                      QC.Instances.NyzulIsle.NyzulIsleInvestigation.StatusNormal, secondRune: false))
                  .Split(" | ").Where(c => c.StartsWith("utils.") || c.StartsWith("GetNPCByID") ||
                                           c.Contains("SetStatus"))));
    }

    static void RunC5I2SilverSea()
    {
        var script = new QC.Instances.SilverSeaRemnants.SilverSeaRemnants();
        const int zone = QC.Zone.SilverSeaRemnants, permit = QC.KeyItem.RemnantsPermit;
        string Req(bool entry, int level, bool has)
        {
            var (q, _, _) = C5I2Ctx(script, zone, 7600, C5I2Player(1, level, has, permit));
            return (entry ? q.Script.EntryRequirements(q) : q.Script.RegistryRequirements(q)).ToString();
        }
        Check("c5 i2: silver sea registryRequirements and entryRequirements: level 65 and the Remnants Permit",
              "True False False True False False",
              $"{Req(false, 65, true)} {Req(false, 64, true)} {Req(false, 65, false)} " +
              $"{Req(true, 65, true)} {Req(true, 64, true)} {Req(true, 99, false)}");
        {
            var p = C5I2Player(1, 75, true, permit);
            var (q, run, engine) = C5I2Ctx(script, zone, 7600, p);
            Check("c5 i2: silver sea onInstanceCreated: stage 1, progress 1; onInstanceCreatedCallback " +
                  "xi.instance's; " +
                  "onInstanceTimeUpdate xi.instance.updateInstanceTime",
                  "Instance.SetStage(1) | Instance.SetProgress(1) | xi.instance.onInstanceCreatedCallback(1,7600) | " +
                  $"xi.instance.updateInstanceTime(7600,1000,{zone})",
                  C5I2Run(() =>
                  {
                      q.Script.OnInstanceCreated(q);
                      q.Script.OnInstanceCreatedCallback(q);
                      q.Script.OnInstanceTimeUpdate(q, 1000);
                  }, run, engine));
            engine.Calls.Clear();
            run.Calls.Clear();
            Check("c5 i2: silver sea afterInstanceRegister: MAIN to BACK unequipped, the five pathos, the fireflies, " +
                  "the permit taken",
                  string.Join(" | ", Enumerable.Range(0, 16).Select(i => $"unequipItem(1,{i})")) +
                  $" | AddTempItem(1,{QC.Item.CageOfSRemnantsFireflies}) | " +
                  "1:Player.AddStatusEffectForDuration(259,65535,6000) | " +
                  "1:Player.AddStatusEffectForDuration(260,1,6000) | " +
                  "1:Player.AddStatusEffectForDuration(262,63,6000) | " +
                  "1:Player.AddStatusEffectForDuration(261,3,6000) | " +
                  "1:Player.AddStatusEffectForDuration(263,511,6000) | " +
                  $"1:Player.DelKeyItem({permit})",
                  C5I2Run(() => q.Script.AfterInstanceRegister(q), run, engine, p));
        }
        {
            var a = C5I2Player(2);
            var b = C5I2Player(3);
            var (q, run, engine) = C5I2Ctx(script, zone, 7600, null, "MISSION_FAILED");
            run.CharList.AddRange(new[] { a, b });
            run.MobList.Add(new BattlefieldMobFake { Id = 17080001 });
            run.MobList.Add(new BattlefieldMobFake { Id = 17080002 });
            Check("c5 i2: silver sea onInstanceFailure: every mob of the run despawned, then MISSION_FAILED and 1 " +
                  "for each char",
                  "DespawnMob(17080001,7600) | DespawnMob(17080002,7600) | " +
                  "2:Player.MessageSpecial(7000,10,10) | 2:Player.StartCutscene(1) | " +
                  "3:Player.MessageSpecial(7000,10,10) | 3:Player.StartCutscene(1)",
                  C5I2Run(() => q.Script.OnInstanceFailure(q), run, engine, a, b));
        }
        {
            var p = C5I2Player(4);
            var other = C5I2Player(5);
            var (q, run, engine) = C5I2Ctx(script, zone, 7600, p);
            run.CharList.AddRange(new[] { p, other });
            q.TriggerArea = new InstanceTriggerAreaFake { Id = 1 };
            Check("c5 i2: silver sea onTriggerAreaEnter, onInstanceProgressUpdate, onInstanceComplete, " +
                  "onEventUpdate: " +
                  "empty functions; onEventFinish of 1 sends every char to Alzadaal (580, 0, 500, 192), of 2 nothing",
                  $"4:Player.SetPos(580,0,500,192,{QC.Zone.AlzadaalUnderseaRuins}) | " +
                  $"5:Player.SetPos(580,0,500,192,{QC.Zone.AlzadaalUnderseaRuins})",
                  C5I2Run(() =>
                  {
                      q.Script.OnTriggerAreaEnter(q);
                      q.Script.OnInstanceProgressUpdate(q, 1);
                      q.Script.OnInstanceComplete(q);
                      q.Script.OnEventUpdate(q, 1, 1);
                      q.Script.OnEventFinish(q, 1, 0);
                  }, run, engine, p, other));
            p.Calls.Clear();
            other.Calls.Clear();
            Check("c5 i2: silver sea onEventFinish of 2 (option 1): nothing", "",
                  C5I2Run(() => q.Script.OnEventFinish(q, 2, 1), run, engine, p, other));
        }
    }

    static void RunC5I2Arrapago()
    {
        var script = new QC.Instances.ArrapagoRemnants.ArrapagoRemnants();
        const int zone = QC.Zone.ArrapagoRemnants;
        string[] texts = { "TIME_TO_COMPLETE", "SALVAGE_START", "MISSION_FAILED" };
        {
            var p = C5I2Player(1);
            var (q, run, engine) = C5I2Ctx(script, zone, 7400, p, texts);
            run.TimeLimit = 6000;
            Check("c5 i2: arrapago afterInstanceRegister: the minutes, SALVAGE_START, the five pathos " +
                  "(Obliviscence with no power), slots 0 to 15 unequipped",
                  string.Join(" | ", Enumerable.Range(0, 16).Select(i => $"unequipItem(1,{i})")) +
                  " | 1:Player.MessageSpecial(7000,100) | 1:Player.MessageSpecial(7001,1) | " +
                  "1:Player.AddStatusEffectForDuration(259,65535,6000) | " +
                  "1:Player.AddStatusEffectForDuration(260,6000) | 1:Player.AddStatusEffectForDuration(262,63,6000) " +
                  "| " +
                  "1:Player.AddStatusEffectForDuration(261,3,6000) | 1:Player.AddStatusEffectForDuration(263,511,6000)",
                  C5I2Run(() => q.Script.AfterInstanceRegister(q), run, engine, p));
        }
        {
            var (q, run, engine) = C5I2Ctx(script, zone, 7400);
            engine.ZonePairLists[$"{zone}/npc/1/1"] = new[] { 17081001, 17081002 };
            var npc = new InstanceNpcFake { Id = 17081002 };
            engine.NpcsById[npc.Id] = npc;
            Check("c5 i2: arrapago onInstanceCreated: each NPC of ID.npc[1][1] NORMAL when the run has it, stage 1, " +
                  "progress 0",
                  "Instance.SetStage(1) | Instance.SetProgress(0) | GetNPCByID(17081001,7400) | " +
                  "GetNPCByID(17081002,7400) | Npc17081002.SetStatus(0)",
                  C5I2Run(() => q.Script.OnInstanceCreated(q), run, engine, npc));
        }
        {
            var p = C5I2Player(2);
            var (q, run, engine) = C5I2Ctx(script, zone, 7400, p);
            Check("c5 i2: arrapago onInstanceCreatedCallback sets the char on the run and into its zone; " +
                  "onInstanceTimeUpdate xi.instance.updateInstanceTime; onInstanceComplete and onEventUpdate empty",
                  $"setInstance(2,instance) | xi.instance.updateInstanceTime(7400,2000,{zone}) | " +
                  $"2:Player.SetPos(0,0,0,0,{zone})",
                  C5I2Run(() =>
                  {
                      q.Script.OnInstanceCreatedCallback(q);
                      q.Script.OnInstanceTimeUpdate(q, 2000);
                      q.Script.OnInstanceComplete(q);
                      q.Script.OnEventUpdate(q, 200, 1);
                  }, run, engine, p));
            var a = C5I2Player(3);
            var (qf, runf, enginef) = C5I2Ctx(script, zone, 7400, null, texts);
            runf.CharList.Add(a);
            Check("c5 i2: arrapago onInstanceFailure: MISSION_FAILED (10, 10) and 1 for each char",
                  "3:Player.MessageSpecial(7002,10,10) | 3:Player.StartEvent(1)",
                  C5I2Run(() => qf.Script.OnInstanceFailure(qf), runf, enginef, a));
        }
        {
            string Area(int id)
            {
                var p = C5I2Player(4);
                var (q, run, engine) = C5I2Ctx(script, zone, 7400, p);
                q.TriggerArea = new InstanceTriggerAreaFake { Id = id };
                return C5I2Run(() => q.Script.OnTriggerAreaEnter(q), run, engine, p);
            }
            Check("c5 i2: arrapago onTriggerAreaEnter: areas up to 11 play 199 + area, 12 nothing",
                  "4:Player.StartEvent(200)|4:Player.StartEvent(210)|", $"{Area(1)}|{Area(11)}|{Area(12)}");
        }
        // ID.mob / ID.npc of the remnants' floors: each key a distinct number (path -> 17082000 + its place)
        InstanceEngineFake Ids(InstanceEngineFake e)
        {
            string[] mob =
            {
                "1/2/rampart", "1/2/mobs_end", "2/0/astrologer", "2/1/mobs_start", "2/1/mobs_end", "2/2/princess",
                "2/3/wahzil", "2/4/mobs_start", "3/1/mobs_start", "3/1/mobs_end", "3/2/mobs_start", "3/2/mobs_end",
                "3/qiqirn_mine_2", "4/1/mobs_start", "4/1/mobs_end", "4/1/rampart2", "4/2/mobs_start", "4/2/mobs_end",
                "4/2/rampart2", "4/qiqirn_mine_1", "5/1/1/mobs_start", "5/1/1/mobs_end", "5/1/2/mobs_start",
                "5/1/2/mobs_end", "5/1/3/mobs_start", "5/1/3/mobs_end", "5/1/rampart1", "5/1/rampart2",
                "5/1/rampart3", "5/2/chariot", "6/1/mobs_start", "6/1/mobs_end", "6/rampart1", "6/rampart2",
                "6/rampart4", "6/treasure_hunter1", "6/treasure_hunter2", "6/qiqirn_mine_1", "6/qiqirn_mine_2",
                "7/1/chariot", "2/4/mobs_end",
            };
            for (int i = 0; i < mob.Length; i++) e.ZoneValues[$"{zone}/mob/{mob[i]}"] = 100 * (i + 1);
            e.ZoneValues[$"{zone}/npc/2/2/SLOT"] = 17083001;
            e.ZoneValues[$"{zone}/npc/2/2/SOCKET"] = 17083002;
            e.ZoneValues[$"{zone}/npc/6/DOOR"] = 17083003;
            return e;
        }
        int M(InstanceEngineFake e, string path) => e.ZoneValues[$"{zone}/mob/{path}"];
        {
            string Progress(int stage, int progress, Action<InstanceEngineFake> setup = null)
            {
                var (q, run, engine) = C5I2Ctx(script, zone, 7400);
                Ids(engine);
                run.Stage = stage;
                setup?.Invoke(engine);
                return C5I2Run(() => q.Script.OnInstanceProgressUpdate(q, progress), run, engine,
                    engine.NpcsById.Values.Cast<object>().ToArray());
            }
            var e0 = Ids(new InstanceEngineFake());
            Check("c5 i2: arrapago onInstanceProgressUpdate: the rampart (1/10), the slot (2/2), the socket (2/3), " +
                  "the astrologer (3/1), the door's start time (6/1); other pairs nothing (1/9, 2/1, 3/2, 6/2, 4/1)",
                  $"SpawnMob({M(e0, "1/2/rampart")},7400)|" +
                  "GetNPCByID(17083001,7400) | Npc17083001.SetStatus(0)|" +
                  "GetNPCByID(17083002,7400) | Npc17083002.SetStatus(0)|" +
                  $"SpawnMob({M(e0, "2/0/astrologer")},7400)|" +
                  "GetNPCByID(17083003,7400) | Npc17083003.SetLocalVar(start,5000)|||||",
                  string.Join("|", new (int, int)[] { (1, 10), (2, 2), (2, 3), (3, 1), (6, 1), (1, 9), (2, 1), (3, 2),
                      (6, 2), (4, 1) }.Select(sp => Progress(sp.Item1, sp.Item2, e =>
                  {
                      e.SystemTime = 5000;
                      foreach (int id in new[] { 17083001, 17083002, 17083003 })
                          e.NpcsById[id] = new InstanceNpcFake { Id = id };
                  }))));
            string Door(uint start, uint now, bool there = true) => Progress(7, 0, e =>
            {
                e.SystemTime = now;
                if (there)
                    e.NpcsById[17083003] = new InstanceNpcFake { Id = 17083003, LocalVars = { ["start"] = start } };
            });
            Check("c5 i2: arrapago 7/0: the door's current time; the four mobs within 420 s (420 exactly), not after " +
                  "(421); no door: looked up only",
                  "GetNPCByID(17083003,7400) | " +
                  $"SpawnMob({M(e0, "6/treasure_hunter1")},7400) | SpawnMob({M(e0, "6/treasure_hunter2")},7400) | " +
                  $"SpawnMob({M(e0, "6/qiqirn_mine_1")},7400) | SpawnMob({M(e0, "6/qiqirn_mine_2")},7400) | " +
                  "Npc17083003.SetLocalVar(current,1420)|" +
                  "GetNPCByID(17083003,7400) | Npc17083003.SetLocalVar(current,1421)|" +
                  "GetNPCByID(17083003,7400)",
                  $"{Door(1000, 1420)}|{Door(1000, 1421)}|{Door(1000, 1420, there: false)}");
        }
        {
            string Finish(int csid, int option)
            {
                var p = C5I2Player(5);
                var (q, run, engine) = C5I2Ctx(script, zone, 7400, p);
                Ids(engine);
                // the ranges two wide: mobs_end = mobs_start + 1 (rampart to mobs_end: 100 .. 200, a wide range)
                foreach (var k in engine.ZoneValues.Keys.Where(k => k.EndsWith("mobs_end") &&
                             engine.ZoneValues.ContainsKey(k.Replace("mobs_end", "mobs_start"))).ToList())
                    engine.ZoneValues[k] = engine.ZoneValues[k.Replace("mobs_end", "mobs_start")] + 1;
                engine.ZoneValues[$"{zone}/mob/1/2/mobs_end"] = engine.ZoneValues[$"{zone}/mob/1/2/rampart"] + 1;
                engine.ZoneValues[$"{zone}/mob/2/0/astrologer"] = engine.ZoneValues[$"{zone}/mob/2/4/mobs_start"] + 1;
                engine.ZoneValues[$"{zone}/mob/3/qiqirn_mine_2"] = engine.ZoneValues[$"{zone}/mob/3/1/mobs_start"] + 1;
                engine.ZoneValues[$"{zone}/mob/4/qiqirn_mine_1"] = engine.ZoneValues[$"{zone}/mob/4/1/mobs_start"] + 1;
                engine.ZoneValues[$"{zone}/mob/5/2/chariot"] = engine.ZoneValues[$"{zone}/mob/5/1/1/mobs_start"] + 1;
                engine.ZoneValues[$"{zone}/mob/6/rampart4"] = engine.ZoneValues[$"{zone}/mob/6/rampart1"] + 1;
                return C5I2Run(() => q.Script.OnEventFinish(q, csid, option), run, engine);
            }
            string S(int id) => $"SpawnMob({id},7400)";
            string D(int id) => $"DespawnMob({id},7400)";
            string Two(Func<int, string> f, int first) => $"{f(first)} | {f(first + 1)}";
            var e = Ids(new InstanceEngineFake());
            int V(string path) => M(e, path);
            Check("c5 i2: arrapago onEventFinish 200 (option 1): the floor's mobs, progress 1, the first floor's " +
                  "rampart to mobs_end despawned; option 0 nothing",
                  $"Instance.SetProgress(1) | {Two(S, V("2/1/mobs_start"))} | {Two(D, V("1/2/rampart"))}|",
                  $"{Finish(200, 1)}|{Finish(200, 0)}");
            Check("c5 i2: arrapago onEventFinish 203 (option 1): the fourth group, progress 4",
                  $"Instance.SetProgress(4) | {Two(S, V("2/4/mobs_start"))} | {Two(D, V("1/2/rampart"))}",
                  Finish(203, 1));
            Check("c5 i2: arrapago onEventFinish 204 (option 1): the third floor's two groups, progress 1, " +
                  "mobs_start of [2][4] to the astrologer, the princess and Wahzil despawned",
                  $"Instance.SetProgress(1) | {Two(S, V("3/1/mobs_start"))} | {Two(S, V("3/2/mobs_start"))} | " +
                  $"{Two(D, V("2/4/mobs_start"))} | {D(V("2/2/princess"))} | {D(V("2/3/wahzil"))}",
                  Finish(204, 1));
            string four1 = $"Instance.SetProgress(1) | {S(V("4/1/mobs_start"))} | {S(V("4/1/rampart2"))} | " +
                           $"{S(V("4/1/mobs_start") + 1)} | {S(V("4/1/rampart2"))} | {Two(D, V("3/1/mobs_start"))}";
            Check("c5 i2: arrapago onEventFinish 205 with any option (kept: `csid == 205 or csid == 206 and option " +
                  "== 1`), the rampart2 spawn inside the mobs loop; 206 only on option 1",
                  $"{four1}|{four1}|Instance.SetProgress(2) | {S(V("4/2/mobs_start"))} | {S(V("4/2/rampart2"))} | " +
                  $"{S(V("4/2/mobs_start") + 1)} | {S(V("4/2/rampart2"))} | {Two(D, V("3/1/mobs_start"))}|",
                  $"{Finish(205, 1)}|{Finish(205, 0)}|{Finish(206, 1)}|{Finish(206, 0)}");
            string five1 = "Instance.SetProgress(1) | " +
                           $"{Two(S, V("5/1/1/mobs_start"))} | {Two(S, V("5/1/2/mobs_start"))} | " +
                           $"{Two(S, V("5/1/3/mobs_start"))} | {S(V("5/1/rampart1"))} | {S(V("5/1/rampart2"))} | " +
                           $"{S(V("5/1/rampart3"))} | {Two(D, V("4/1/mobs_start"))}";
            Check("c5 i2: arrapago onEventFinish 207 with any option (kept, as 205), 208 only on option 1 " +
                  "(no [5][2] groups: raises)",
                  $"{five1}|{five1}|threw InvalidOperationException: ID.mob[5][2][1].mobs_start is nil|",
                  $"{Finish(207, 1)}|{Finish(207, 0)}|{Finish(208, 1)}|{Finish(208, 0)}");
            Check("c5 i2: arrapago onEventFinish 209 (option 1): the sixth floor, two ramparts, progress 1, " +
                  "[5][1][1].mobs_start to [5][2].chariot despawned; 210: the chariot, progress 1, rampart1 to 4 " +
                  "despawned; 211 nothing",
                  $"Instance.SetProgress(1) | {Two(S, V("6/1/mobs_start"))} | {S(V("6/rampart1"))} | " +
                  $"{S(V("6/rampart2"))} | {Two(D, V("5/1/1/mobs_start"))}|" +
                  $"Instance.SetProgress(1) | {S(V("7/1/chariot"))} | {Two(D, V("6/rampart1"))}||",
                  $"{Finish(209, 1)}|{Finish(210, 1)}|{Finish(211, 1)}|{Finish(210, 0)}");
        }
    }

    static void RunC5I2Bhaflau()
    {
        var script = new QC.Instances.BhaflauRemnants.BhaflauRemnants();
        const int zone = QC.Zone.BhaflauRemnants, permit = QC.KeyItem.RemnantsPermit;
        string[] texts = { "NOTHING_HAPPENS", "TIME_TO_COMPLETE", "SALVAGE_START" };
        string Req(bool entry, int level, bool has)
        {
            var (q, _, _) = C5I2Ctx(script, zone, 7500, C5I2Player(1, level, has, permit));
            return (entry ? q.Script.EntryRequirements(q) : q.Script.RegistryRequirements(q)).ToString();
        }
        Check("c5 i2: bhaflau registryRequirements and entryRequirements: level 65 and the Remnants Permit",
              "True False False True False False",
              $"{Req(false, 65, true)} {Req(false, 64, true)} {Req(false, 65, false)} " +
              $"{Req(true, 70, true)} {Req(true, 64, true)} {Req(true, 65, false)}");
        {
            var p = C5I2Player(1, 75, true, permit);
            var (q, run, engine) = C5I2Ctx(script, zone, 7500, p);
            Check("c5 i2: bhaflau onInstanceCreated: stage 1, progress 1, DOOR_1_0 unsealed; the callback, the time " +
                  "update and the failure xi.instance's and xi.salvage's; progress and complete empty",
                  "Instance.SetStage(1) | Instance.SetProgress(1) | " +
                  "xi.salvage.unsealDoors(instance,ID.npc.DOOR_1_0) | " +
                  $"xi.instance.onInstanceCreatedCallback(1,7500) | " +
                  $"xi.instance.updateInstanceTime(7500,1000,{zone}) | " +
                  "xi.salvage.onFailure(instance)",
                  C5I2Run(() =>
                  {
                      q.Script.OnInstanceCreated(q);
                      q.Script.OnInstanceCreatedCallback(q);
                      q.Script.OnInstanceTimeUpdate(q, 1000);
                      q.Script.OnInstanceFailure(q);
                      q.Script.OnInstanceProgressUpdate(q, 3);
                      q.Script.OnInstanceComplete(q);
                  }, run, engine));
            engine.Calls.Clear();
            run.Calls.Clear();
            Check("c5 i2: bhaflau afterInstanceRegister: MAIN to BACK unequipped, the five pathos, the fireflies, " +
                  "the " +
                  "permit taken",
                  string.Join(" | ", Enumerable.Range(0, 16).Select(i => $"unequipItem(1,{i})")) +
                  $" | AddTempItem(1,{QC.Item.CageOfBRemnantsFireflies}) | " +
                  "1:Player.AddStatusEffectForDuration(259,65535,6000) | " +
                  "1:Player.AddStatusEffectForDuration(260,1,6000) | " +
                  "1:Player.AddStatusEffectForDuration(262,63,6000) | " +
                  "1:Player.AddStatusEffectForDuration(261,3,6000) | " +
                  "1:Player.AddStatusEffectForDuration(263,511,6000) | " +
                  $"1:Player.DelKeyItem({permit})",
                  C5I2Run(() => q.Script.AfterInstanceRegister(q), run, engine, p));
        }
        string Ctx(Action<InstanceContextFake, InstanceRunFake, InstanceEngineFake> setup,
                   Action<InstanceContextFake> hook, bool hasRun = true)
        {
            var p = C5I2Player(2);
            var (q, run, engine) = C5I2Ctx(script, zone, 7500, p, texts);
            if (!hasRun) engine.Instances.Remove(2);
            setup(q, run, engine);
            run.Calls.Clear();
            return C5I2Run(() => hook(q), run, engine, p);
        }
        string Area(int id, int stage, double stageComplete, double exitPoint, bool completed, bool hasRun = true) =>
            Ctx((q, run, _) =>
            {
                q.TriggerArea = new InstanceTriggerAreaFake { Id = id };
                run.Stage = stage;
                run.LocalVars["stageComplete"] = stageComplete;
                run.LocalVars["exitPoint"] = exitPoint;
                run.Completed = completed;
            }, q => q.Script.OnTriggerAreaEnter(q), hasRun);
        Check("c5 i2: bhaflau onTriggerAreaEnter: areas to 8 on a completed stage offer 199 + area (not on an open " +
              "one); 9 and up at the exit point: 208 on a completed run, else NOTHING_HAPPENS; not at it, or no run: " +
              "nothing",
              "startOptionalCutscene(2,207,1)||startOptionalCutscene(2,208,1)|2:Player.MessageSpecial(7000)||",
              $"{Area(8, 3, 3, 0, false)}|{Area(8, 3, 2, 0, false)}|{Area(9, 5, 5, 9, true)}|" +
              $"{Area(10, 5, 5, 10, false)}|{Area(10, 5, 5, 9, true)}|{Area(1, 3, 3, 0, false, hasRun: false)}");
        string Update(int csid, int option, double transportUser = 0, int stage = 2, double stageComplete = 2,
                      double destination = 1, bool hasRun = true, int roll = 9) =>
            Ctx((q, run, engine) =>
            {
                run.Stage = stage;
                run.LocalVars["stageComplete"] = stageComplete;
                run.LocalVars["transportUser"] = transportUser;
                run.LocalVars["dormantArea"] = 1;
                run.LocalVars["destination"] = destination;
                engine.ZoneArrays[$"{zone}/pos/{stage}/1/enter"] = new[] { -340.0, 0, -530, 192 };
                engine.ZoneArrays[$"{zone}/pos/{stage}/1/exit"] = new[] { 420.0, 16, -291, 64 };
                engine.Rolls.Enqueue(roll);
            }, q => q.Script.OnEventUpdate(q, csid, option), hasRun);
        Check("c5 i2: bhaflau onEventUpdate 5: the char set at the dormant area's enter (destination 1) or exit",
              "2:Player.SetPos(-340,0,-530,192)|2:Player.SetPos(420,16,-291,64)",
              $"{Update(5, 0)}|{Update(5, 0, destination: 0)}");
        Check("c5 i2: bhaflau onEventUpdate option 1 on a completed stage with a transport user: released (then " +
              "nothing more); csid 4: no transport update; no run, option 0 or an open stage: nothing",
              "release(2)||||",
              $"{Update(200, 1, transportUser: 7)}|{Update(4, 1)}|{Update(200, 1, hasRun: false)}|" +
              $"{Update(200, 0)}|{Update(200, 1, stageComplete: 1)}");
        Check("c5 i2: bhaflau onEventUpdate option 1: 200 to stage 2 (the two entrances), 202 to stage 3 / 2 (the " +
              "four doors), 205 to 4 / 1 (the two exits), 207 to 5 / 1 with an exit point drawn (9 to 10)",
              "Instance.SetStage(2) | Instance.SetProgress(0) | xi.salvage.onTransportUpdate(2,instance) | " +
              "xi.salvage.unsealDoors(instance,ID.npc.DOOR_2_EAST_ENTRANCE) | " +
              "xi.salvage.unsealDoors(instance,ID.npc.DOOR_2_WEST_ENTRANCE)|" +
              "Instance.SetStage(3) | Instance.SetProgress(2) | xi.salvage.onTransportUpdate(2,instance) | " +
              "xi.salvage.unsealDoors(instance,{ ID.npc.DOOR_3_SW_ENTRANCE, ID.npc.DOOR_3_NW_ENTRANCE, " +
              "ID.npc.DOOR_3_NE_ENTRANCE, ID.npc.DOOR_3_SE_ENTRANCE })|" +
              "Instance.SetStage(4) | Instance.SetProgress(1) | xi.salvage.onTransportUpdate(2,instance) | " +
              "xi.salvage.unsealDoors(instance,{ ID.npc.DOOR_4_EAST_EXIT, ID.npc.DOOR_4_WEST_EXIT })|" +
              "Instance.SetStage(5) | Instance.SetProgress(1) | Instance.SetLocalVar(exitPoint,10) | " +
              "xi.salvage.onTransportUpdate(2,instance) | xi.salvage.unsealDoors(instance,ID.npc.DOOR_5_1) | " +
              "math.randomInt(9,10,10)|" +
              "Instance.SetStage(4) | Instance.SetProgress(2) | xi.salvage.onTransportUpdate(2,instance) | " +
              "xi.salvage.unsealDoors(instance,{ ID.npc.DOOR_4_EAST_EXIT, ID.npc.DOOR_4_WEST_EXIT })|" +
              "xi.salvage.onTransportUpdate(2,instance)",
              $"{Update(200, 1)}|{Update(202, 1)}|{Update(205, 1)}|{Update(207, 1, roll: 10)}|{Update(206, 1)}|" +
              $"{Update(208, 1)}");
        Check("c5 i2: bhaflau onEventUpdate option 1: 204 to stage 3 / 4 (the four doors)",
              "Instance.SetStage(3) | Instance.SetProgress(4) | xi.salvage.onTransportUpdate(2,instance) | " +
              "xi.salvage.unsealDoors(instance,{ ID.npc.DOOR_3_SW_ENTRANCE, ID.npc.DOOR_3_NW_ENTRANCE, " +
              "ID.npc.DOOR_3_NE_ENTRANCE, ID.npc.DOOR_3_SE_ENTRANCE })",
              Update(204, 1));
        string Finish(int csid, int option, double transportUser = 2, int stage = 3, int progress = 1,
                      bool hasRun = true) =>
            Ctx((q, run, _) =>
            {
                run.Stage = stage;
                run.Progress = progress;
                run.LocalVars["transportUser"] = transportUser;
                run.CharList.Add(q.Player);
                run.CharList.Add(C5I2Player(9));
            }, q => q.Script.OnEventFinish(q, csid, option), hasRun);
        Check("c5 i2: bhaflau onEventFinish: 1 to Alzadaal, 101 the minutes (100) and SALVAGE_START, 208 on " +
              "option 1 cutscene 1 for every char (the other char's own record not shown), on option 0 nothing; " +
              "no run: nothing",
              $"2:Player.SetPos(0,0,0,0,{QC.Zone.AlzadaalUnderseaRuins})|" +
              "2:Player.MessageSpecial(7001,100) | 2:Player.MessageSpecial(7002,1)|2:Player.StartCutscene(1)||",
              $"{Finish(1, 0)}|{Finish(101, 0)}|{Finish(208, 1, transportUser: 0)}|" +
              $"{Finish(208, 0, transportUser: 0)}|{Finish(1, 1, hasRun: false)}");
        Check("c5 i2: bhaflau onEventFinish option 1 from the transport user on 200 to 207: the group teleported " +
              "and the stage's group spawned (mobTable[stage][progress].STAGE_START); another char, option 0 or " +
              "209: none",
              "xi.salvage.teleportGroup(2) | xi.salvage.spawnGroup(instance,{ ID.mob.TROLL_GEMOLOGIST[4], " +
              "ID.mob.TROLL_SMELTER[8], ID.mob.TROLL_CAMEIST[8], ID.mob.TROLL_IRONWORKER[9], " +
              "utils.slice(ID.mob.TROLL_ENGRAVER, 7, 9) })|" +
              "xi.salvage.teleportGroup(2) | xi.salvage.spawnGroup(instance,{ ID.mob.EMPATHIC_FLAN })|||",
              $"{Finish(201, 1)}|{Finish(200, 1, stage: 2, progress: 0)}|{Finish(201, 1, transportUser: 3)}|" +
              $"{Finish(201, 0)}|{Finish(209, 1)}");
        Check("c5 i2: bhaflau onEventFinish 208 on option 1 from the transport user: the cutscene only (no " +
              "teleport: 208 is past 207)",
              "2:Player.StartCutscene(1)", Finish(208, 1));
        Check("c5 i2: bhaflau mobTable: a stage or progress it lacks raises (stage 1, 3 / 5)",
              "threw InvalidOperationException: attempt to index mobTable[1] (a nil value)|" +
              "threw InvalidOperationException: attempt to index mobTable[3][5] (a nil value)",
              $"{Finish(200, 1, stage: 1)}|{Finish(204, 1, stage: 3, progress: 5)}".Replace(
                  "xi.salvage.teleportGroup(2) | ", ""));
        Check("c5 i2: bhaflau mobTable's other entries",
              "{ utils.slice(ID.mob.BLACK_PUDDING, 8, 14) } { ID.mob.TROLL_CAMEIST[7], ID.mob.TROLL_GEMOLOGIST[3], " +
              "ID.mob.TROLL_SMELTER[7], ID.mob.TROLL_LAPIDARIST[3], utils.slice(ID.mob.TROLL_STONEWORKER, 7, 9) } " +
              "{ utils.slice(ID.mob.BLACK_PUDDING, 1, 7) } { utils.slice(ID.mob.ARCHAIC_GEAR, 27, 36), " +
              "ID.mob.ARCHAIC_CHARIOT[2], utils.slice(ID.mob.ARCHAIC_GEARS, 8, 12) } " +
              "{ utils.slice(ID.mob.ARCHAIC_GEAR, 17, 26), ID.mob.ARCHAIC_CHARIOT[1], " +
              "utils.slice(ID.mob.ARCHAIC_GEARS, 3, 7) } { ID.mob.LONG_BOWED_CHARIOT } | 2:0 3:1,2,3,4 4:1,2 5:1",
              string.Join(" ", new[] { (3, 2), (3, 3), (3, 4), (4, 1), (4, 2), (5, 1) }
                  .Select(sp => QC.Instances.BhaflauRemnants.BhaflauRemnants.StageStart(sp.Item1, sp.Item2))) +
              " | " + string.Join(" ", QC.Instances.BhaflauRemnants.BhaflauRemnants.MobTable.OrderBy(kv => kv.Key)
                  .Select(kv => $"{kv.Key}:{string.Join(",", kv.Value.Keys.OrderBy(k => k))}")));
    }

    static void RunC5I2Zhayolm()
    {
        var script = new QC.Instances.ZhayolmRemnants.ZhayolmRemnants();
        const int zone = QC.Zone.ZhayolmRemnants, permit = QC.KeyItem.RemnantsPermit;
        string[] texts = { "NOT_RESPONDING", "TIME_TO_COMPLETE", "SALVAGE_START" };
        string Req(bool entry, int level, bool has)
        {
            var (q, _, _) = C5I2Ctx(script, zone, 7300, C5I2Player(1, level, has, permit));
            return (entry ? q.Script.EntryRequirements(q) : q.Script.RegistryRequirements(q)).ToString();
        }
        Check("c5 i2: zhayolm registryRequirements and entryRequirements: level 65 and the Remnants Permit",
              "True False False True False False False",
              $"{Req(false, 65, true)} {Req(false, 64, true)} {Req(false, 65, false)} " +
              $"{Req(true, 65, true)} {Req(true, 64, true)} {Req(true, 1, true)} {Req(true, 65, false)}");
        InstanceEngineFake Ids(InstanceEngineFake e)
        {
            string[] npc = { "DOOR_1_0", "DOOR_4_2", "SOCKET", "SLOT" };
            for (int i = 0; i < npc.Length; i++)
            {
                e.ZoneValues[$"{zone}/npc/{npc[i]}"] = 17084001 + i;
                e.NpcsById[17084001 + i] = new InstanceNpcFake { Id = 17084001 + i };
            }
            for (int i = 4; i <= 8; i++) e.ZoneValues[$"{zone}/mob/POROGGO_MADAME/{i}"] = 17085000 + i;
            return e;
        }
        {
            var (q, run, engine) = C5I2Ctx(script, zone, 7300);
            Ids(engine);
            engine.VanadielDayOfTheWeek = 0;
            engine.SystemTime = 123456;
            Check("c5 i2: zhayolm onInstanceCreated: stage 1, progress 1, dayElement (the day + 1), timeEntered, the " +
                  "first floor's group, DOOR_1_0 unSealed",
                  "Instance.SetStage(1) | Instance.SetProgress(1) | Instance.SetLocalVar(dayElement,1) | " +
                  "Instance.SetLocalVar(timeEntered,123456) | xi.salvage.spawnGroup(instance,{ ID.mob.PUK, " +
                  "ID.mob.ZIZ, ID.mob.VAGRANT_LINDWURM, ID.mob.BULL_BUGARD, " +
                  "utils.slice(ID.mob.MAMOOL_JA_ZENIST, 1, 4) }) | GetNPCByID(17084001,7300) | " +
                  "Npc17084001.SetLocalVar(unSealed,1)",
                  C5I2Run(() => q.Script.OnInstanceCreated(q), run, engine, engine.NpcsById[17084001]));
        }
        {
            var p = C5I2Player(1);
            var (q, run, engine) = C5I2Ctx(script, zone, 7300, p);
            Check("c5 i2: zhayolm onInstanceCreatedCallback xi.instance's, afterInstanceRegister " +
                  "xi.salvage.instanceRegister with the fireflies, the failure xi.salvage's; progress, complete empty",
                  "xi.instance.onInstanceCreatedCallback(1,7300) | " +
                  $"xi.salvage.instanceRegister(1,{QC.Item.CageOfZRemnantsFireflies}) | xi.salvage.onFailure(instance)",
                  C5I2Run(() =>
                  {
                      q.Script.OnInstanceCreatedCallback(q);
                      q.Script.AfterInstanceRegister(q);
                      q.Script.OnInstanceFailure(q);
                      q.Script.OnInstanceProgressUpdate(q, 1);
                      q.Script.OnInstanceComplete(q);
                  }, run, engine, p));
        }
        {
            int[] pathos = { 259, 260, 262, 261, 263 };
            string Tick(int stage, int progress, double spawned5th, params int[] effectOf)
            {
                var (q, run, engine) = C5I2Ctx(script, zone, 7300);
                Ids(engine);
                run.Stage = stage;
                run.Progress = progress;
                run.LocalVars["spawned5th"] = spawned5th;
                for (int i = 0; i < effectOf.Length; i++)
                {
                    var c = C5I2Player(10 + i);
                    if (effectOf[i] != 0) c.StatusEffects.Add(effectOf[i]);
                    run.CharList.Add(c);
                }
                return C5I2Run(() => q.Script.OnInstanceTimeUpdate(q, 1000), run, engine);
            }
            string u = $"xi.instance.updateInstanceTime(7300,1000,{zone})";
            Check("c5 i2: zhayolm onInstanceTimeUpdate: the time update; on stage 5 progress 1 with three chars " +
                  "free of the pathos Poroggo Madame 7 (once), each pathos keeping one from the count; progress 2 " +
                  "with one: 6; spawned5th set, another stage, or too few: the time update only",
                  $"Instance.SetLocalVar(spawned5th,1) | {u} | SpawnMob(17085007,7300)|" +
                  string.Join("|", pathos.Select(_ => u)) + "|" +
                  $"Instance.SetLocalVar(spawned5th,1) | {u} | SpawnMob(17085006,7300)|{u}|{u}|{u}|{u}",
                  Tick(5, 1, 0, 0, 0, 0) + "|" +
                  string.Join("|", pathos.Select(e => Tick(5, 1, 0, 0, 0, e))) + "|" +
                  Tick(5, 2, 0, 0, 259) + "|" + Tick(5, 2, 0, 259) + "|" + Tick(5, 1, 1, 0, 0, 0) + "|" +
                  Tick(4, 1, 0, 0, 0, 0) + "|" + Tick(5, 3, 0, 0, 0, 0));
        }
        string Ctx(Action<InstanceContextFake, InstanceRunFake, InstanceEngineFake, BattlefieldPlayerFake> setup,
                   Action<InstanceContextFake> hook)
        {
            var p = C5I2Player(2);
            var (q, run, engine) = C5I2Ctx(script, zone, 7300, p, texts);
            Ids(engine);
            setup(q, run, engine, p);
            run.Calls.Clear();
            p.Calls.Clear();
            return C5I2Run(() => hook(q), run, engine,
                new object[] { p }.Concat(engine.NpcsById.Values).Concat(engine.MobsById.Values).ToArray());
        }
        string Area(int id, double stageComplete, bool completed, double exitPoint = 0, int responded = 0,
                    double notComplete = 0) =>
            Ctx((q, run, _, p) =>
            {
                q.TriggerArea = new InstanceTriggerAreaFake { Id = id };
                run.Stage = 4;
                run.LocalVars["stageComplete"] = stageComplete;
                run.Completed = completed;
                run.LocalVars["exitPoint"] = exitPoint;
                run.LocalVars["notComplete"] = notComplete;
                p.PlayerLocalVars["responded"] = responded;
            }, q => q.Script.OnTriggerAreaEnter(q));
        Check("c5 i2: zhayolm onTriggerAreaEnter on a completed stage or run: areas to 11 offer 199 + area; the " +
              "exit point once a char (responded) 211; elsewhere nothing",
              "startOptionalCutscene(2,210,1)|startOptionalCutscene(2,200,1)|" +
              "startOptionalCutscene(2,211,1) | 2:Player.SetLocalVar(responded,1)||",
              $"{Area(11, 4, false)}|{Area(1, 0, true)}|{Area(12, 4, false, exitPoint: 12)}|" +
              $"{Area(12, 4, false, exitPoint: 12, responded: 1)}|{Area(13, 4, false, exitPoint: 12)}");
        Check("c5 i2: zhayolm onTriggerAreaEnter on an open stage: area 9 on the 4th floor's return offers 206; " +
              "else NOT_RESPONDING once (responded)",
              "startOptionalCutscene(2,206,1)|2:Player.MessageSpecial(7000) | 2:Player.SetLocalVar(responded,1)|" +
              "|2:Player.MessageSpecial(7000) | 2:Player.SetLocalVar(responded,1)",
              $"{Area(9, 0, false, notComplete: 1)}|{Area(9, 0, false)}|{Area(3, 0, false, responded: 1)}|" +
              $"{Area(10, 0, false, notComplete: 1)}");
        string Leave(int responded) => Ctx((q, _, _, p) => p.PlayerLocalVars["responded"] = responded,
            q => q.Script.OnTriggerAreaLeave(q));
        Check("c5 i2: zhayolm onTriggerAreaLeave clears responded (1), else nothing",
              "2:Player.SetLocalVar(responded,0)||", $"{Leave(1)}|{Leave(0)}|{Leave(2)}");
        string Update(int csid, int option, double transportUser = 0, double stageComplete = 3, int progress = 2,
                      double killedNMs = 0, double notComplete = 0, int roll = 2) =>
            Ctx((q, run, engine, _) =>
            {
                run.Stage = 3;
                run.Progress = progress;
                run.LocalVars["stageComplete"] = stageComplete;
                run.LocalVars["transportUser"] = transportUser;
                run.LocalVars["killedNMs"] = killedNMs;
                run.LocalVars["notComplete"] = notComplete;
                engine.Rolls.Enqueue(roll);
            }, q => q.Script.OnEventUpdate(q, csid, option));
        const string tu = "xi.salvage.onTransportUpdate(2,instance)";
        Check("c5 i2: zhayolm onEventUpdate: a transport user set, option 0 or an open stage (no return): nothing; " +
              "option 1 on a completed stage: the transport update for every csid (kept: `csid ~= 3 or csid ~= " +
              "211`), 3 and 211 included",
              $"|||{tu}|{tu}",
              $"{Update(200, 1, transportUser: 5)}|{Update(200, 0)}|{Update(200, 1, stageComplete: 2)}|" +
              $"{Update(3, 1)}|{Update(211, 1)}");
        Check("c5 i2: zhayolm onEventUpdate option 1: 200 to 203 to stage 2 / csid - 199, 204 to 3 / 0 (doors 3_1 " +
              "and 3_2), 205 to 4 / 1 (DOOR_4_1), 206 to 4 / a draw of 2 to 3 (DOOR_4_2), 207 to 5 / 2, 208 to 5 / 1",
              $"Instance.SetStage(2) | Instance.SetProgress(1) | {tu}|" +
              $"Instance.SetStage(2) | Instance.SetProgress(4) | {tu}|" +
              $"Instance.SetStage(3) | Instance.SetProgress(0) | {tu} | " +
              "xi.salvage.unsealDoors(instance,{ ID.npc.DOOR_3_1, ID.npc.DOOR_3_2 })|" +
              $"Instance.SetStage(4) | Instance.SetProgress(1) | {tu} | " +
              "xi.salvage.unsealDoors(instance,ID.npc.DOOR_4_1)|" +
              $"Instance.SetStage(4) | Instance.SetProgress(3) | {tu} | math.randomInt(2,3,3) | " +
              "xi.salvage.unsealDoors(instance,ID.npc.DOOR_4_2)|" +
              $"Instance.SetStage(5) | Instance.SetProgress(2) | {tu}|" +
              $"Instance.SetStage(5) | Instance.SetProgress(1) | {tu}",
              $"{Update(200, 1)}|{Update(203, 1)}|{Update(204, 1)}|{Update(205, 1)}|{Update(206, 1, roll: 3)}|" +
              $"{Update(207, 1)}|{Update(208, 1)}");
        Check("c5 i2: zhayolm onEventUpdate option 1: 209 to 6 / 1 with Poroggo Madame 8 after four NMs (not three), " +
              "210 to 7 / 1 (DOOR_7_1)",
              $"Instance.SetStage(6) | Instance.SetProgress(1) | {tu} | SpawnMob(17085008,7300)|" +
              $"Instance.SetStage(6) | Instance.SetProgress(1) | {tu}|" +
              $"Instance.SetStage(7) | Instance.SetProgress(1) | {tu} | " +
              "xi.salvage.unsealDoors(instance,ID.npc.DOOR_7_1)",
              $"{Update(209, 1, killedNMs: 4)}|{Update(209, 1, killedNMs: 3)}|{Update(210, 1)}");
        Check("c5 i2: zhayolm onEventUpdate, the 4th floor's return (206, option 1, notComplete, the stage open): " +
              "the transport update, DOOR_4_2 closed (9) and targetable, unsealed, notComplete cleared, the other " +
              "path (2 to 3, else 2); another csid or notComplete 0: nothing",
              $"Instance.SetLocalVar(notComplete,0) | Instance.SetProgress(3) | {tu} | " +
              "GetNPCByID(17084002,7300) | GetNPCByID(17084002,7300) | " +
              "xi.salvage.unsealDoors(instance,ID.npc.DOOR_4_2) | Npc17084002.SetAnimation(9) | " +
              "Npc17084002.SetUntargetable(False)|" +
              $"Instance.SetLocalVar(notComplete,0) | Instance.SetProgress(2) | {tu} | " +
              "GetNPCByID(17084002,7300) | GetNPCByID(17084002,7300) | " +
              "xi.salvage.unsealDoors(instance,ID.npc.DOOR_4_2) | Npc17084002.SetAnimation(9) | " +
              "Npc17084002.SetUntargetable(False)||",
              $"{Update(206, 1, stageComplete: 2, notComplete: 1)}|" +
              $"{Update(206, 1, stageComplete: 2, notComplete: 1, progress: 3)}|" +
              $"{Update(205, 1, stageComplete: 2, notComplete: 1)}|{Update(206, 1, stageComplete: 2)}");
        string Finish(int csid, int option, double transportUser = 2, int stage = 2, int progress = 1,
                      uint now = 1000, double timeEntered = 0, uint spawned = 0, bool boss = true) =>
            Ctx((q, run, engine, p) =>
            {
                run.Stage = stage;
                run.Progress = progress;
                run.LocalVars["transportUser"] = transportUser;
                run.LocalVars["timeEntered"] = timeEntered;
                run.CharList.Add(p);
                engine.SystemTime = now;
                engine.Rolls.Enqueue(13);
                if (boss)
                    foreach (int i in new[] { 4, 5 })
                    {
                        var m = new BattlefieldMobFake { Id = 17085000 + i };
                        m.LocalVars["spawned"] = spawned;
                        engine.MobsById[m.Id] = m;
                    }
            }, q => q.Script.OnEventFinish(q, csid, option));
        Check("c5 i2: zhayolm onEventFinish: 1 sends every char to Alzadaal (-580, 0, -433, 64), 101 the minutes " +
              "(100) and SALVAGE_START, 211 on option 1 cutscene 1 for every char",
              $"2:Player.SetPos(-580,0,-433,64,{QC.Zone.AlzadaalUnderseaRuins})|" +
              "2:Player.MessageSpecial(7001,100) | 2:Player.MessageSpecial(7002,1)|2:Player.StartCutscene(1)|",
              $"{Finish(1, 0, transportUser: 0)}|{Finish(101, 0, transportUser: 0)}|" +
              $"{Finish(211, 1, transportUser: 0)}|{Finish(211, 0, transportUser: 0)}");
        string sp(string group) => $"xi.salvage.teleportGroup(2) | xi.salvage.spawnGroup(instance,{group})";
        const string ne = "{ NORTH_EAST = { utils.slice(ID.mob.DRACO_LIZARD, 9, 16) } }";
        Check("c5 i2: zhayolm onEventFinish option 1 from the transport user on 200 to 210: the group teleported, " +
              "the stage's group; 200 the socket NORMAL, 203 the slot; another char, option 0: none; 211 its " +
              "cutscene only",
              $"{sp(ne)} | GetNPCByID(17084003,7300) | Npc17084003.SetStatus(0)|" +
              $"{sp("{ NORTH_WEST = { utils.slice(ID.mob.WYVERN, 1, 8) } }")} | GetNPCByID(17084004,7300) | " +
              "Npc17084004.SetStatus(0)|" +
              $"{sp("{ SOUTH_EAST = { utils.slice(ID.mob.DRACO_LIZARD, 1, 8) } }")}|||2:Player.StartCutscene(1)",
              $"{Finish(200, 1)}|{Finish(203, 1, progress: 4)}|{Finish(201, 1, progress: 2)}|" +
              $"{Finish(200, 1, transportUser: 3)}|{Finish(200, 0)}|{Finish(211, 1)}");
        const string south = "{ ID.mob.MAMOOL_JA_ZENIST[13], ID.mob.MAMOOL_JA_SPEARMAN[9], " +
                             "ID.mob.MAMOOL_JA_STRAPER[8], ID.mob.MAMOOL_JA_BOUNDER[5], ID.mob.FIRST_RAMPART[1], " +
                             "ID.mob.SECOND_RAMPART[1], ID.mob.THIRD_RAMPART[1], ID.mob.FOURTH_RAMPART[1], " +
                             "utils.slice(ID.mob.POROGGO_GENT, 5, 12) }";
        string boss4 = $"{sp(south)} | GetMobByID(17085004,7300) | SpawnMob(17085004,7300) | " +
                       "17085004:Mob.SetLocalVar(spawned,1)";
        Check("c5 i2: zhayolm onEventFinish 205: Poroggo Madame 4 within 47 minutes of the entry (2820 s exactly) " +
              "and " +
              "not spawned; later, spawned, or none in the run: not",
              $"{boss4}|{sp(south)} | GetMobByID(17085004,7300)|" +
              $"{sp(south)} | GetMobByID(17085004,7300)|{sp(south)} | GetMobByID(17085004,7300)",
              $"{Finish(205, 1, stage: 4, now: 2820)}|{Finish(205, 1, stage: 4, now: 2821)}|" +
              $"{Finish(205, 1, stage: 4, spawned: 1)}|{Finish(205, 1, stage: 4, boss: false)}");
        string north2 = "{ utils.slice(ID.mob.MAMOOL_JA_SAVANT, 12, 13), utils.slice(ID.mob.MAMOOL_JA_SOPHIST, 10, " +
                        "11), utils.slice(ID.mob.MAMOOL_JA_MIMICKER, 13, 14), ID.mob.FIRST_RAMPART[2], " +
                        "ID.mob.SECOND_RAMPART[2], ID.mob.THIRD_RAMPART[2], ID.mob.FOURTH_RAMPART[2], " +
                        "utils.slice(ID.mob.POROGGO_GENT, 13, 24) }";
        Check("c5 i2: zhayolm onEventFinish 206: Poroggo Madame 5 within 30 minutes (1800 s exactly), not after",
              $"{sp(north2)} | GetMobByID(17085005,7300) | SpawnMob(17085005,7300) | " +
              $"17085005:Mob.SetLocalVar(spawned,1)|{sp(north2)} | GetMobByID(17085005,7300)",
              $"{Finish(206, 1, stage: 4, progress: 2, now: 1800)}|{Finish(206, 1, stage: 4, progress: 2, now: 1801)}");
        string five(int progress) => progress == 2
            ? "{ FIRST_ROOM_GEAR = { utils.slice(ID.mob.ARCHAIC_GEAR, 1, 8) }, SECOND_ROOM_GEAR = " +
              "{ utils.slice(ID.mob.ARCHAIC_GEAR, 17, 20) }, THIRD_ROOM_GEAR = { utils.slice(ID.mob.ARCHAIC_GEAR, 9, " +
              "16) }, utils.slice(ID.mob.ARCHAIC_RAMPART, 3, 6), ID.mob.ARCHAIC_CHARIOT[2] }"
            : "{ FIRST_ROOM_GEARS = { utils.slice(ID.mob.ARCHAIC_GEARS, 1, 8) }, GEARS_NO_PATH = " +
              "{ utils.slice(ID.mob.ARCHAIC_GEARS, 9, 12) }, SECOND_ROOM_GEARS = { utils.slice(ID.mob.ARCHAIC_GEARS, " +
              "25, 32) }, THIRD_ROOM_GEARS = { utils.slice(ID.mob.ARCHAIC_GEARS, 13, 24) }, " +
              "utils.slice(ID.mob.ARCHAIC_RAMPART, 7, 10), ID.mob.ARCHAIC_CHARIOT[2] }";
        Check("c5 i2: zhayolm onEventFinish 207 (DOOR_5_2), 208 (DOOR_5_1), 209 (nothing more), 210 (an exit point " +
              "drawn, 12 to 13)",
              $"{sp(five(2))} | xi.salvage.unsealDoors(instance,ID.npc.DOOR_5_2)|" +
              $"{sp(five(1))} | xi.salvage.unsealDoors(instance,ID.npc.DOOR_5_1)|" +
              $"{sp("{ ID.mob.ARCHAIC_CHARIOT[3], utils.slice(ID.mob.ARCHAIC_RAMPART, 11, 12) }")}|" +
              $"Instance.SetLocalVar(exitPoint,13) | {sp("{ ID.mob.BATTLECLAD_CHARIOT }")} | " +
              "math.randomInt(12,13,13)",
              $"{Finish(207, 1, stage: 5, progress: 2)}|{Finish(208, 1, stage: 5, progress: 1)}|" +
              $"{Finish(209, 1, stage: 6, progress: 1)}|{Finish(210, 1, stage: 7, progress: 1)}");
        Check("c5 i2: zhayolm mobTable's stage 3 (the two paths) and stage 4 / 3; a stage it lacks raises",
              "{ SOUTH_PATH = { utils.slice(ID.mob.MAMOOL_JA_ZENIST, 6, 12), utils.slice(ID.mob.MAMOOL_JA_SPEARMAN, " +
              "2, 8), utils.slice(ID.mob.MAMOOL_JA_STRAPER, 1, 7), utils.slice(ID.mob.MAMOOL_JA_BOUNDER, 2, 4), " +
              "ID.mob.ARCHAIC_RAMPART[1] }, NORTH_PATH = { utils.slice(ID.mob.MAMOOL_JA_SAVANT, 2, 11), " +
              "utils.slice(ID.mob.MAMOOL_JA_SOPHIST, 1, 10), utils.slice(ID.mob.MAMOOL_JA_MIMICKER, 1, 12), " +
              "ID.mob.ARCHAIC_RAMPART[2] } } | { utils.slice(ID.mob.MAMOOL_JA_SAVANT, 14, 15), " +
              "utils.slice(ID.mob.MAMOOL_JA_SOPHIST, 12, 13), utils.slice(ID.mob.MAMOOL_JA_MIMICKER, 15, 16), " +
              "ID.mob.FIRST_RAMPART[3], ID.mob.SECOND_RAMPART[3], ID.mob.THIRD_RAMPART[3], ID.mob.FOURTH_RAMPART[3], " +
              "utils.slice(ID.mob.POROGGO_GENT, 25, 36) } | " +
              "threw InvalidOperationException: attempt to index mobTable[8] (a nil value)",
              $"{QC.Instances.ZhayolmRemnants.ZhayolmRemnants.StageStart(3, 0)} | " +
              $"{QC.Instances.ZhayolmRemnants.ZhayolmRemnants.StageStart(4, 3)} | " +
              Finish(200, 1, stage: 8).Replace("xi.salvage.teleportGroup(2) | ", ""));
    }
}
