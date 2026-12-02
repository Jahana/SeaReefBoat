// XI.Verify.Quests -- quest rework C5 A1, the assaults after Leujaoam Cleansing over fakes: each one's data against its
// Lua file's last text, and each override (Requiem's, Imperial Agent Rescue's, Golden Salvage's onInstanceCreated,
// Imperial Agent Rescue's onHatchTrigger, its timers and findGate) with the calls read from the Lua text.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using XI.QuestContent.Assaults;

internal static partial class Program
{
    static void RunC5A1More()
    {
        C5A1Guard("excavation duty", RunC5A1Excavation);
        C5A1Guard("requiem", RunC5A1Requiem);
        C5A1Guard("imperial agent rescue", RunC5A1Agent);
        C5A1Guard("golden salvage", RunC5A1Salvage);
        C5A1Guard("seagull grounded", RunC5A1Seagull);
    }

    // a section that throws (an override's lookup of a text or a key the fake has not) fails as a check, so the run
    // still prints its RESULT line and the later sections run
    static void C5A1Guard(string section, Action run)
    {
        try
        {
            run();
        }
        catch (Exception e)
        {
            Bad($"c5 a1: {section}: threw {e.GetType().Name}: {e.Message}");
        }
    }

    // an assault's run of its own zone: the rune and the lockbox (ids 900, 901), the given npcs and mobs of the run
    sealed class C5A1Run
    {
        public InstanceContextFake Q;
        public InstanceRunFake Run;
        public InstanceEngineFake Engine;
        public AssaultEngineFake Assault;

        public string Calls(bool run = true) => string.Join(" | ",
            (run ? Run.Calls : new List<string>()).Concat(Engine.Calls).Concat(Assault.Calls));

        public BattlefieldNpcFake Npc(string key, int id)
        {
            var n = new BattlefieldNpcFake { Id = id };
            Assault.NpcIds[$"{Run.ZoneId}/{key}"] = id;
            Assault.Npcs[id] = n;
            return n;
        }

        public BattlefieldMobFake Mob(int id)
        {
            var m = new BattlefieldMobFake { Id = id };
            Assault.Mobs[id] = m;
            return m;
        }
    }

    static C5A1Run C5A1RunOf(AssaultScript s)
    {
        var d = s.Data;
        var engine = new InstanceEngineFake();
        var run = new InstanceRunFake { Id = d.InstanceId, ZoneId = d.ZoneId, TimeLimit = 1800 };
        var assault = new AssaultEngineFake { Instance = run };
        var q = new InstanceContextFake(s, engine) { Instance = run };
        q.Facets[typeof(IAssaultEngine)] = assault;
        q.Facets[typeof(IAssaultTables)] = new AssaultTablesFake();
        var r = new C5A1Run { Q = q, Run = run, Engine = engine, Assault = assault };
        r.Npc("RUNE_OF_RELEASE", 900);
        r.Npc("ANCIENT_LOCKBOX", 901);
        return r;
    }

    static string C5A1Spawns(int from, int to, Func<int, bool> skip = null, int instance = 0) =>
        string.Join(" | ", Enumerable.Range(from, to - from + 1).Where(i => skip == null || !skip(i))
            .Select(i => $"SpawnMob({i},{instance})"));

    static void RunC5A1Excavation()
    {
        var s = new QC.Assaults.LebrosCavern.ExcavationDuty();
        Check("c5 a1: excavation duty: the key, the LegacyPath and the validator",
              "instance.lebros_cavern.excavation_duty scripts/assaults/Lebros_Cavern/excavation_duty ",
              $"{s.Key} {s.LegacyPath} {string.Join(";", InstanceScriptValidator.Validate(s))}");
        C5A1CheckData("excavation duty", s.Data, "scripts/assaults/Lebros_Cavern/excavation_duty.lua",
                      "EXCAVATION_DUTY", "LEBROS_CAVERN", QC.Zone.LebrosCavern, QC.KeyItem.LebrosAssaultOrders);
        Check("c5 a1: excavation duty overrides no hook (InstanceAssault's every one)", "False",
              typeof(QC.Assaults.LebrosCavern.ExcavationDuty).GetMethods()
                  .Any(m => m.DeclaringType == typeof(QC.Assaults.LebrosCavern.ExcavationDuty) && m.IsVirtual)
                  .ToString());
    }

    static void RunC5A1Requiem()
    {
        var s = new QC.Assaults.Periqia.Requiem();
        Check("c5 a1: requiem: the key, the LegacyPath and the validator",
              "instance.periqia.requiem scripts/assaults/Periqia/requiem ",
              $"{s.Key} {s.LegacyPath} {string.Join(";", InstanceScriptValidator.Validate(s))}");
        C5A1CheckData("requiem", s.Data, "scripts/assaults/Periqia/requiem.lua", "REQUIEM", "PERIQIA",
                      QC.Zone.Periqia, QC.KeyItem.PeriqiaAssaultOrders);

        var r = C5A1RunOf(s);
        r.Engine.MobIds[$"{QC.Zone.Periqia}/PUTRID_IMMORTAL_GUARD"] = 100;
        for (int id = 100; id <= 122; id++) r.Mob(id);
        foreach (int pet in new[] { 106, 110, 112, 117, 120 }) r.Assault.Masters.Add(pet);
        var walls = new[] { r.Npc("_JKH", 950), r.Npc("_JKI", 951) };
        var doors = new[] { "_1KH", "_1KT", "_JK5", "_JK6", "_JK7" }.Select((k, i) => r.Npc(k, 960 + i)).ToList();
        r.Q.Script.OnInstanceCreated(r.Q);
        Check("c5 a1: requiem's onInstanceCreated: InstanceAssault's (the rune, the lockbox, the walls opened, the " +
              "listener), then PUTRID_IMMORTAL_GUARD + 0 to 22 spawned but the five with a master, then the five " +
              "doors closed",
              "SetPos(npc900,-490,-9.695,-329,0) | SetPos(npc901,-490,-9.985,-326,0) | AddLockboxListener(npc901) | " +
              C5A1Spawns(100, 122, i => new[] { 106, 110, 112, 117, 120 }.Contains(i), 5602) +
              " || walls 8/8 || doors 9/9/9/9/9",
              string.Join(" | ", r.Engine.Calls.Where(c => c.StartsWith("SpawnMob")).Prepend(
                      string.Join(" | ", r.Assault.Calls))) +
              $" || walls {string.Join("/", walls.SelectMany(w => w.Animations))}" +
              $" || doors {string.Join("/", doors.SelectMany(w => w.Animations))}");
        // the Lua's GetMobByID(mobID, instance):getMaster() on a mob the run lacks: a nil index
        var r2 = C5A1RunOf(s);
        r2.Engine.MobIds[$"{QC.Zone.Periqia}/PUTRID_IMMORTAL_GUARD"] = 100;
        r2.Npc("_JKH", 950);
        r2.Npc("_JKI", 951);
        string threw;
        try
        {
            r2.Q.Script.OnInstanceCreated(r2.Q);
            threw = "no throw";
        }
        catch (InvalidOperationException e)
        {
            threw = e.Message;
        }
        Check("c5 a1: requiem: a mob the run lacks raises (the Lua's getMaster on nil)",
              "attempt to index a nil value (mob 100)", threw);
    }

    static void RunC5A1Agent()
    {
        var s = new QC.Assaults.MamoolJaTrainingGrounds.ImperialAgentRescue();
        int zone = QC.Zone.MamoolJaTrainingGrounds;
        Check("c5 a1: imperial agent rescue: the key, the LegacyPath and the validator",
              "instance.mamool_ja_training_grounds.imperial_agent_rescue " +
              "scripts/assaults/Mamool_Ja_Training_Grounds/imperial_agent_rescue ",
              $"{s.Key} {s.LegacyPath} {string.Join(";", InstanceScriptValidator.Validate(s))}");
        C5A1CheckData("imperial agent rescue", s.Data,
                      "scripts/assaults/Mamool_Ja_Training_Grounds/imperial_agent_rescue.lua", "IMPERIAL_AGENT_RESCUE",
                      "MAMOOL_JA_TRAINING_GROUNDS", zone, QC.KeyItem.MamoolJaAssaultOrders);
        string text = C5A1LuaText("scripts/assaults/Mamool_Ja_Training_Grounds/imperial_agent_rescue.lua");
        if (text != null)
        {
            var rooms = System.Text.RegularExpressions.Regex.Matches(text,
                @"hatch = ID\.npc\.(\w+), x = *([-0-9.]+), y = *([-0-9.]+), z = *([-0-9.]+), rot = *(\d+)");
            Check("c5 a1: imperial agent rescue: agentRooms against the Lua text",
                  string.Join(";", rooms.Select(m => string.Join(",", m.Groups.Values.Skip(1).Select(g =>
                      double.TryParse(g.Value, System.Globalization.NumberStyles.Float,
                          System.Globalization.CultureInfo.InvariantCulture, out var v)
                          ? v.ToString(System.Globalization.CultureInfo.InvariantCulture) : g.Value)))),
                  string.Join(";", QC.Assaults.MamoolJaTrainingGrounds.ImperialAgentRescue.AgentRooms.Select(a =>
                      string.Join(",", a.Hatch, a.X.ToString(System.Globalization.CultureInfo.InvariantCulture),
                          a.Y.ToString(System.Globalization.CultureInfo.InvariantCulture),
                          a.Z.ToString(System.Globalization.CultureInfo.InvariantCulture), a.Rot))));
        }
        Check("c5 a1: imperial agent rescue: its content functions and timers",
              "onHatchTrigger,findGate shown,line,still,warp,rescued",
              $"{string.Join(",", s.ContentFunctions)} {string.Join(",", s.Timers.Select(t => t.Name))}");

        C5A1Run Agent(bool brujeel = true)
        {
            var r = C5A1RunOf(s);
            r.Engine.MobIds[$"{zone}/MAMOOL_JA_WARDER_WHM"] = 100;
            r.Engine.MobIds[$"{zone}/DILAPIDATED_GATE"] = 110;
            for (int id = 100; id <= 112; id++) r.Mob(id);
            r.Assault.Masters.Add(104);
            r.Npc("_JUL", 970);
            r.Npc("_JUM", 971);
            r.Npc("_JUN", 972);
            if (brujeel) r.Npc("BRUJEEL", 980);
            else r.Assault.NpcIds[$"{zone}/BRUJEEL"] = 980;
            r.Engine.Texts[$"{zone}/BRUJEEL_TEXT"] = 7545;
            return r;
        }
        {
            var r = Agent();
            r.Assault.Random.Enqueue(2);
            r.Q.Script.OnInstanceCreated(r.Q);
            Check("c5 a1: imperial agent rescue's onInstanceCreated: InstanceAssault's, the Warders to the gates + 2 " +
                  "but the pet, math.randomInt(1, 3) = 2: the second room's hatch in brujeelHatch, Brujeel there, " +
                  "hidden",
                  "Instance.SetLocalVar(brujeelHatch,971) | " + C5A1Spawns(100, 112, i => i == 104, 6600) +
                  " | SetPos(npc900,220,1.465,-504.999,0) | SetPos(npc901,220,1.619,-502.999,0) | " +
                  "AddLockboxListener(npc901) | math.randomInt(1,3,2) | SetPos(npc980,268.967,0.884,-582.156,124) | " +
                  "SetStatus(npc980,2)",
                  r.Calls());
        }
        {
            var r = Agent(brujeel: false);
            r.Assault.Random.Enqueue(3);
            r.Q.Script.OnInstanceCreated(r.Q);
            Check("c5 a1: imperial agent rescue's onInstanceCreated with no Brujeel: the room rolled, nothing after",
                  "math.randomInt(1,3,3) || no brujeelHatch",
                  r.Assault.Calls.Last() + " || " +
                  (r.Run.LocalVars.ContainsKey("brujeelHatch") ? "brujeelHatch" : "no brujeelHatch"));
        }
        {
            var r = Agent();
            r.Run.LocalVars["brujeelHatch"] = 971;
            var hatch = (BattlefieldNpcFake)r.Assault.Npcs[970];
            r.Q.Npc = hatch;
            ((AssaultScript)r.Q.Script).OnHatchTrigger(r.Q);
            Check("c5 a1: onHatchTrigger at another hatch: it opens (OPEN_DOOR) and is untargetable, nothing else",
                  "8 | SetUntargetable(npc970,True) | 971",
                  $"{string.Join(",", hatch.Animations)} | {r.Calls()} | {r.Run.LocalVars["brujeelHatch"]}");
        }
        {
            var r = Agent();
            r.Run.LocalVars["brujeelHatch"] = 971;
            r.Q.Npc = r.Assault.Npcs[971];
            ((AssaultScript)r.Q.Script).OnHatchTrigger(r.Q);
            string armed = r.Calls();
            r.Assault.Calls.Clear();
            r.Run.Calls.Clear();
            r.Assault.RunTimers();
            Check("c5 a1: onHatchTrigger at Brujeel's hatch: opened, brujeelHatch 0, Brujeel's 'deru', then the " +
                  "timers (2 s NORMAL, 7 s the text, 8 s animation NONE, 10/15/18 s the next lines, 20 s Warp, " +
                  "24/25 s the last lines, 31 s CUTSCENE_ONLY and progress 1)",
                  "Instance.SetLocalVar(brujeelHatch,0) | SetUntargetable(npc971,True) | " +
                  "EntityAnimationPacket(npc980,STATUS_VISIBLE) | Timer(npc980,2000,shown,0) | " +
                  "Timer(npc980,7000,line,7545) | Timer(npc980,8000,still,0) | Timer(npc980,10000,line,7546) | " +
                  "Timer(npc980,15000,line,7547) | Timer(npc980,18000,line,7548) | Timer(npc980,20000,warp,0) | " +
                  "Timer(npc980,24000,line,7549) | Timer(npc980,25000,line,7550) | Timer(npc980,31000,rescued,0)" +
                  " || SetStatus(npc980,0) | MessageText(npc980,npc980,7545) | MessageText(npc980,npc980,7546) | " +
                  "MessageText(npc980,npc980,7547) | MessageText(npc980,npc980,7548) | " +
                  "IndependentAnimation(npc980,npc980,261,0) | MessageText(npc980,npc980,7549) | " +
                  "MessageText(npc980,npc980,7550) | SetStatus(npc980,6) | Instance.SetProgress(1) || 8 | 0",
                  armed +
                  " || " + string.Join(" | ", r.Assault.Calls.Concat(r.Run.Calls)) +
                  $" || {string.Join(",", ((BattlefieldNpcFake)r.Assault.Npcs[971]).Animations)} | " +
                  string.Join(",", ((BattlefieldNpcFake)r.Assault.Npcs[980]).Animations));
        }
        {
            var r = Agent(brujeel: false);
            r.Run.LocalVars["brujeelHatch"] = 971;
            r.Q.Npc = r.Assault.Npcs[971];
            ((AssaultScript)r.Q.Script).OnHatchTrigger(r.Q);
            Check("c5 a1: onHatchTrigger at Brujeel's hatch with no Brujeel: brujeelHatch 0, nothing after",
                  "SetUntargetable(npc971,True) | Instance.SetLocalVar(brujeelHatch,0)",
                  string.Join(" | ", r.Assault.Calls.Concat(r.Run.Calls)));
        }

        // findGate: the first of the three gates alive, within 10 and faced
        string Gate(Action<C5A1Run, BattlefieldMobFake, BattlefieldMobFake[]> set)
        {
            var r = Agent();
            var mob = r.Mob(100);
            var gates = new[] { r.Mob(110), r.Mob(111), r.Mob(112) };
            foreach (var g in gates)
            {
                g.IsAlive = true;
                mob.Distances[g.Id] = 5;
                r.Assault.Facing.Add((100, g.Id));
            }
            set(r, mob, gates);
            var found = ((AssaultScript)r.Q.Script).FindGate(r.Q, mob);
            return found == null ? "nil" : found.Id.ToString();
        }
        Check("c5 a1: findGate: all good, the first dead, the first at 10, at 10.5, not faced, none in the run, " +
              "only the third, none",
              "110 111 110 111 111 111 112 nil",
              string.Join(" ", new[]
              {
                  Gate((r, m, g) => { }),
                  Gate((r, m, g) => g[0].IsAlive = false),
                  Gate((r, m, g) => m.Distances[110] = 10),
                  Gate((r, m, g) => m.Distances[110] = 10.5),
                  Gate((r, m, g) => r.Assault.Facing.Remove((100, 110))),
                  Gate((r, m, g) => r.Assault.Mobs.Remove(110)),
                  Gate((r, m, g) => g[0].IsAlive = g[1].IsAlive = false),
                  Gate((r, m, g) =>
                  {
                      foreach (var x in g) x.IsAlive = false;
                  }),
              }));
    }

    static void RunC5A1Salvage()
    {
        var s = new QC.Assaults.IlrusiAtoll.GoldenSalvage();
        int zone = QC.Zone.IlrusiAtoll;
        Check("c5 a1: golden salvage: the key, the LegacyPath and the validator",
              "instance.ilrusi_atoll.golden_salvage scripts/assaults/Ilrusi_Atoll/golden_salvage ",
              $"{s.Key} {s.LegacyPath} {string.Join(";", InstanceScriptValidator.Validate(s))}");
        C5A1CheckData("golden salvage", s.Data, "scripts/assaults/Ilrusi_Atoll/golden_salvage.lua",
                      "GOLDEN_SALVAGE", "ILRUSI_ATOLL", zone, QC.KeyItem.IlrusiAssaultOrders);
        string text = C5A1LuaText("scripts/assaults/Ilrusi_Atoll/golden_salvage.lua");
        if (text != null)
        {
            string body = text.Substring(text.IndexOf("local chestSpawnPoints", StringComparison.Ordinal));
            body = body.Substring(0, body.IndexOf("function content:onInstanceCreated", StringComparison.Ordinal));
            var regions = System.Text.RegularExpressions.Regex.Split(body, @"\[\s*\d+\]\s*=").Skip(1)
                .Select(rg => string.Join(",", System.Text.RegularExpressions.Regex.Matches(rg,
                        @"x = *([-0-9.]+), y = *([-0-9.]+), z = *([-0-9.]+)")
                    .Select(m => $"{N(m.Groups[1].Value)}/{N(m.Groups[2].Value)}/{N(m.Groups[3].Value)}")));
            Check("c5 a1: golden salvage: chestSpawnPoints against the Lua text",
                  string.Join(";", regions),
                  string.Join(";", QC.Assaults.IlrusiAtoll.GoldenSalvage.ChestSpawnPoints.Select(rg =>
                      string.Join(",", rg.Select(p => $"{F(p.X)}/{F(p.Y)}/{F(p.Z)}")))));
        }

        var r = C5A1RunOf(s);
        r.Engine.MobIds[$"{zone}/PERCIPIENT_FISH"] = 100;
        r.Engine.MobIds[$"{zone}/CURSED_CHEST"] = 108;
        var chests = Enumerable.Range(108, 12).Select(i => r.Mob(i)).ToList();
        r.Assault.Mobs.Remove(119);
        var walls = new[] { "_1jp", "_jja", "_jjb", "_1jo" }.Select((k, i) => r.Npc(k, 990 + i)).ToList();
        var bridges = new[] { "_1ji", "_1jj", "_1jq" }.Select((k, i) => r.Npc(k, 995 + i)).ToList();
        // the golden chest roll 5; the shuffle's 18 rolls: each value to the front (1), so the regions come reversed
        // (18, 17, ..., 1); each region's point roll: its last point
        r.Assault.Random.Enqueue(5);
        for (int i = 0; i < 18; i++) r.Assault.Random.Enqueue(1);
        var points = QC.Assaults.IlrusiAtoll.GoldenSalvage.ChestSpawnPoints;
        for (int i = 0; i < 12; i++) r.Assault.Random.Enqueue(points[17 - i].Count);
        r.Q.Script.OnInstanceCreated(r.Q);
        string expectSpawns = string.Join(" | ", Enumerable.Range(0, 11).Select(i =>
        {
            var p = points[17 - i][points[17 - i].Count - 1];
            return $"Mob.SetSpawn({p.X},{p.Y},{p.Z},0)";
        }));
        string rolls = "math.randomInt(0,11,5) | " +
                       string.Join(" | ", Enumerable.Range(0, 18).Select(i => $"math.randomInt(1,{i + 1},1)")) +
                       " | " + string.Join(" | ", Enumerable.Range(0, 12).Select(i =>
                           $"math.randomInt(1,{points[17 - i].Count},{points[17 - i].Count})"));
        Check("c5 a1: golden salvage's onInstanceCreated: the golden chest (CURSED_CHEST + randomInt(0, 11)), the " +
              "18 regions shuffled (utils.shuffle: randomInt(1, n + 1) each), a point of each of the first 12 for " +
              "chests 0 to 11 (one the run lacks: skipped), then InstanceAssault's (the walls opened, the fish and " +
              "chests spawned), then the three bridges closed",
              $"Instance.SetLocalVar([Chest]NonMimicId,113) || {rolls} || {expectSpawns} || " +
              C5A1Spawns(100, 107, null, 5500) + " | " + C5A1Spawns(108, 119, null, 5500) +
              " || walls 8/8/8/8 || bridges 9/9/9",
              string.Join(" | ", r.Run.Calls) + " || " +
              string.Join(" | ", r.Assault.Calls.Where(c => c.StartsWith("math.randomInt"))) + " || " +
              string.Join(" | ", chests.Where(c => r.Assault.Mobs.ContainsKey(c.Id)).SelectMany(c => c.Calls)) +
              " || " + string.Join(" | ", r.Engine.Calls) +
              $" || walls {string.Join("/", walls.SelectMany(n => n.Animations))}" +
              $" || bridges {string.Join("/", bridges.SelectMany(n => n.Animations))}");
        Check("c5 a1: utils.shuffle as the Lua's: a, b, c with the rolls 1, 1, 1 and 1, 1, 3", "c,b,a b,a,c",
              string.Join(",", AssaultFrameworkShuffle(new[] { 1, 1, 1 }, new[] { "a", "b", "c" })) + " " +
              string.Join(",", AssaultFrameworkShuffle(new[] { 1, 1, 3 }, new[] { "a", "b", "c" })));
    }

    // Seagull Grounded (Periqia, 5601): its onInstanceCreated (the branch rolls, the escort tick) and the escort state
    // machine pinned by fake checks. The full traverse the harness cannot drive (no follow/warp verb, GetSystemTime a
    // sub-day constant) is waived in the golden flow; its logic -- the route generation, the completion and the fail --
    // is pinned here against expected values, Excaliace's 400 ms tick fired by InstanceCallbackArgsFake.Fire.
    static (C5A1Run r, BattlefieldMobFake excaliace) C5A1SeagullRun(QC.Assaults.Periqia.SeagullGrounded s,
                                                                    bool spawned = true)
    {
        var r = C5A1RunOf(s);
        r.Engine.MobIds[$"{QC.Zone.Periqia}/EXCALIACE"] = 200;
        r.Engine.MobIds[$"{QC.Zone.Periqia}/DEBAUCHER"] = 300;
        r.Engine.Texts[$"{QC.Zone.Periqia}/EXCALIACE_MESSAGE_OFFSET"] = 7000;
        var excaliace = new BattlefieldMobFake { Id = 200, IsSpawned = spawned, MainLevel = 70, Script = s };
        r.Engine.MobsById[200] = excaliace;
        return (r, excaliace);
    }

    static void RunC5A1Seagull()
    {
        var ic = System.Globalization.CultureInfo.InvariantCulture;
        var s = new QC.Assaults.Periqia.SeagullGrounded();
        Check("c5 a1: seagull grounded: the key, the LegacyPath and the validator",
              "instance.periqia.seagull_grounded scripts/assaults/Periqia/seagull_grounded ",
              $"{s.Key} {s.LegacyPath} {string.Join(";", InstanceScriptValidator.Validate(s))}");
        C5A1CheckData("seagull grounded", s.Data, "scripts/assaults/Periqia/seagull_grounded.lua", "SEAGULL_GROUNDED",
                      "PERIQIA", QC.Zone.Periqia, QC.KeyItem.PeriqiaAssaultOrders);

        // the route generated from the four branch rolls: branch-independent waypoints 1..30, then the first side room
        // opens a there-and-back detour with a rejoin marker (the whole room's points escape to it). All West vs all
        // East: the counts and the first room's markers, with a few hand-checked coordinates (the rest of the traverse
        // is waived and its coordinates are accepted mutant survivors; see A1-finish-report.md).
        string P(QC.Assaults.Periqia.SeagullGrounded.RoutePoint p) =>
            $"{p.X.ToString(ic)}/{p.Y.ToString(ic)}/{p.Z.ToString(ic)}";
        var west = new InstanceRunFake();
        var east = new InstanceRunFake();
        foreach (var b in new[] { "sideRoomOne", "sideRoomTwo", "sideRoomThree", "lowerFork" })
        {
            west.LocalVars["[Seagull]" + b] = 1;
            east.LocalVars["[Seagull]" + b] = 0;
        }
        var wr = QC.Assaults.Periqia.SeagullGrounded.GenerateRoute(west);
        var er = QC.Assaults.Periqia.SeagullGrounded.GenerateRoute(east);
        Check("c5 a1: seagull grounded: GenerateRoute's counts, the first room's detour/rejoin/escape markers and the " +
              "branch-independent coordinates (all West then all East)",
              "123 | -240/-15.62/420 | -339.031/-16.135/311.706 | -340/-15.752/300 pause d43 | " +
              "-356.409/-16.132/299.665 e43 | e43 | r31 | -485/-9.811/-75 || 144 d41 r31 e41",
              $"{wr.Count} | {P(wr[0])} | {P(wr[29])} | {P(wr[30])} " +
              $"{(wr[30].Pause ? "pause" : "nopause")} d{wr[30].Detour} | {P(wr[31])} e{wr[31].EscapeVia} | " +
              $"e{wr[41].EscapeVia} | r{wr[42].Rejoin} | {P(wr[122])} || " +
              $"{er.Count} d{er[30].Detour} r{er[40].Rejoin} e{er[31].EscapeVia}");

        // onInstanceCreated: the four branch rolls in order (side rooms then the lower fork) into [Seagull] instance
        // vars, Excaliace looked up, the 400 ms escort tick armed on him
        {
            var (r, excaliace) = C5A1SeagullRun(s);
            foreach (int v in new[] { 1, 0, 1, 0 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            Check("c5 a1: seagull grounded's onInstanceCreated: the four branch vars rolled (sideRoomOne/Two/Three then " +
                  "lowerFork), Excaliace fetched and the 400 ms escort tick armed on him",
                  "Instance.SetLocalVar([Seagull]sideRoomOne,1) | Instance.SetLocalVar([Seagull]sideRoomTwo,0) | " +
                  "Instance.SetLocalVar([Seagull]sideRoomThree,1) | Instance.SetLocalVar([Seagull]lowerFork,0) || " +
                  "math.randomInt(0,1,1) | math.randomInt(0,1,0) | math.randomInt(0,1,1) | math.randomInt(0,1,0) | " +
                  "GetMobByID(200,5601) || Mob.Timer(400,escortTick)",
                  string.Join(" | ", r.Run.Calls) + " || " +
                  string.Join(" | ", r.Engine.Calls.Where(c => c.StartsWith("math.randomInt") ||
                                                               c.StartsWith("GetMobByID"))) + " || " +
                  string.Join(" | ", excaliace.Calls));
        }

        // onInstanceCreated with Excaliace not spawned: no tick armed (the Lua's `if excaliace then`)
        {
            var (r, excaliace) = C5A1SeagullRun(s, spawned: false);
            foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            Check("c5 a1: seagull grounded's onInstanceCreated with Excaliace not up: nothing armed on him",
                  "", string.Join(" | ", excaliace.Calls));
        }

        // the escort tick at the victory point (state Advancing, at the last waypoint): the goal reached -- his line,
        // the 2 s / 7 s timers (the second line, then progress 1), state Done
        {
            var (r, excaliace) = C5A1SeagullRun(s);
            foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            var route = QC.Assaults.Periqia.SeagullGrounded.GenerateRoute(r.Run);
            var goal = route[route.Count - 1];
            excaliace.LocalVars["state"] = 2;        // Advancing
            excaliace.LocalVars["escortSeen"] = 1000000;
            excaliace.LocalVars["waypoint"] = (uint)route.Count;
            excaliace.Pos = (goal.X, goal.Y, goal.Z, 0);
            r.Engine.SystemTime = 1000000;
            excaliace.Calls.Clear();
            r.Run.Calls.Clear();
            InstanceCallbackArgsFake.Fire(r.Q, excaliace);
            Check("c5 a1: seagull grounded's escort tick at the victory point: state Done, Excaliace's line, the 2 s " +
                  "and 7 s timers (the second line, progress 1), the tick rearmed",
                  "Mob.SetLocalVar(state,5) | Mob.ShowText(200,7001) | Mob.Timer(2000,announceArrival) | " +
                  "Mob.Timer(7000,setProgressDone) | Mob.Timer(400,escortTick)",
                  string.Join(" | ", excaliace.Calls));
        }

        // the escort tick fleeing at waypoint 1 (the escape point): the Assault fails -- his line, state Done, Fail()
        {
            var (r, excaliace) = C5A1SeagullRun(s);
            foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            var route = QC.Assaults.Periqia.SeagullGrounded.GenerateRoute(r.Run);
            var escape = route[0];
            excaliace.LocalVars["state"] = 3;        // Fleeing
            excaliace.LocalVars["waypoint"] = 1;
            excaliace.LocalVars["fleeTime"] = 2000000; // past the current time: no rest this tick
            excaliace.Pos = (escape.X, escape.Y, escape.Z, 0);
            r.Engine.SystemTime = 1000000;
            excaliace.Calls.Clear();
            r.Run.Calls.Clear();
            InstanceCallbackArgsFake.Fire(r.Q, excaliace);
            Check("c5 a1: seagull grounded's escort tick fleeing to the escape point (waypoint 1): his line, state " +
                  "Done, the Assault failed",
                  "Mob.ShowText(200,7003) | Mob.SetLocalVar(state,5) | Mob.Timer(400,escortTick) || Instance.Fail()",
                  string.Join(" | ", excaliace.Calls) + " || " + string.Join(" | ", r.Run.Calls));
        }

        // the flee tiers: an enemy near while Advancing, the line and the base speed by the level difference
        {
            var tiers = new[]
            {
                (Level: 68, Text: 7009, Speed: 40), // level difference -2 or less
                (Level: 70, Text: 7010, Speed: 52), // 0 or less
                (Level: 71, Text: 7011, Speed: 68), // 1 or less
                (Level: 72, Text: 7012, Speed: 80), // 2 or less
                (Level: 74, Text: 7013, Speed: 120), // 4 or less
            };
            var got = new List<string>();
            foreach (var tier in tiers)
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                var enemy = new BattlefieldMobFake { Id = 999, MainLevel = tier.Level, IsSpawned = true };
                enemy.IsAlive = true;
                r.Run.MobList.Add(enemy);
                excaliace.Distances[999] = 5;
                excaliace.LocalVars["state"] = 2;    // Advancing
                excaliace.LocalVars["waypoint"] = 20;
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls.Where(c => c.StartsWith("Mob.ShowText") ||
                                                                    c.StartsWith("Mob.SetBaseSpeed"))));
            }
            Check("c5 a1: seagull grounded's flee tiers: the line and the base speed by the enemy's level difference " +
                  "(-2, 0, 1, 2, 4)",
                  "Mob.ShowText(200,7009),Mob.SetBaseSpeed(40) | Mob.ShowText(200,7010),Mob.SetBaseSpeed(52) | " +
                  "Mob.ShowText(200,7011),Mob.SetBaseSpeed(68) | Mob.ShowText(200,7012),Mob.SetBaseSpeed(80) | " +
                  "Mob.ShowText(200,7013),Mob.SetBaseSpeed(120)",
                  string.Join(" | ", got));
        }

        // the escort tick idle-flee (Advancing, no enemy, not escorted for 10 s): the "Now's my chance!" line, speed
        // 80, catch window 10 s (catchableAt), a 20-30 s flee window (fleeTime), state Fleeing, the Math.Max redirect
        // (waypoint 20, a plain point, -> 19)
        {
            var (r, excaliace) = C5A1SeagullRun(s);
            foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            r.Engine.Rolls.Enqueue(25);          // RandomInt(20,30) for fleeTime
            excaliace.LocalVars["state"] = 2;    // Advancing
            excaliace.LocalVars["waypoint"] = 20; // a plain point: EscapeVia 0, Rejoin 0
            excaliace.LocalVars["escortSeen"] = 999990; // 1000000 - 10: exactly at the 10 s idle threshold (pins >= 10)
            r.Engine.SystemTime = 1000000;
            excaliace.Calls.Clear();
            InstanceCallbackArgsFake.Fire(r.Q, excaliace);
            Check("c5 a1: seagull grounded's escort tick idle-flee (Advancing, 10 s unescorted): the line, speed 80, " +
                  "catch window 10 s, flee window 20-30 s, state Fleeing, the Math.Max redirect (20 -> 19)",
                  "Mob.SetLocalVar(waypoint,19) | Mob.ClearPath() | Mob.ShowText(200,7014) | Mob.SetBaseSpeed(80) | " +
                  "Mob.SetLocalVar(catchableAt,1000010) | Mob.SetLocalVar(state,3) | Mob.SetLocalVar(fleeTime,1000025) | " +
                  "Mob.SetLocalVar(reachedAt,0) | Mob.SetLocalVar(waitTime,0)",
                  string.Join(" | ", excaliace.Calls.Where(c => !c.StartsWith("Mob.PathThrough") &&
                                                                c != "Mob.Timer(400,escortTick)")));
        }

        // the flee redirect ternary: the escape waypoint picked by the Math.Max fallback for a plain point (20 -> 19),
        // then EscapeVia (waypoint 32 -> route[31].escapeVia 43), then Rejoin (waypoint 43 -> route[42].rejoin 31).
        // Driven via idle-flee (no enemy, 10 s unescorted)
        {
            var got = new List<string>();
            foreach (uint wp in new uint[] { 20, 32, 43 })
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                excaliace.LocalVars["state"] = 2;
                excaliace.LocalVars["waypoint"] = wp;
                excaliace.LocalVars["escortSeen"] = 0;
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls.Where(c => c.StartsWith("Mob.SetLocalVar(waypoint,"))));
            }
            Check("c5 a1: seagull grounded's flee redirect: Math.Max (20 -> 19), EscapeVia (32 -> 43), Rejoin (43 -> 31)",
                  "Mob.SetLocalVar(waypoint,19) | Mob.SetLocalVar(waypoint,43) | Mob.SetLocalVar(waypoint,31)",
                  string.Join(" | ", got));
        }

        // the escort tick complain (Advancing, player within 2 yalms): clear the path, hold 3 s, and -- gated by
        // complainTime -- the "step back" line, then complainTime + 30 s so a second tick in the window stays silent
        {
            var (r, excaliace) = C5A1SeagullRun(s);
            foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            var p = C5A1Player(777);
            r.Run.CharList.Add(p);
            excaliace.Distances[777] = 1;         // within 2 yalms
            excaliace.LocalVars["state"] = 2;     // Advancing
            excaliace.LocalVars["waypoint"] = 20;
            excaliace.LocalVars["escortSeen"] = 1000000; // escorted this tick: no idle-flee
            r.Engine.SystemTime = 1000000;
            excaliace.Calls.Clear();
            InstanceCallbackArgsFake.Fire(r.Q, excaliace);
            var first = string.Join(" | ", excaliace.Calls.Where(c => !c.StartsWith("Mob.SetLocalVar(escortSeen") &&
                                                                      c != "Mob.Timer(400,escortTick)"));
            excaliace.Calls.Clear();
            InstanceCallbackArgsFake.Fire(r.Q, excaliace); // complainTime now in the future: no second line
            var second = string.Join(" | ", excaliace.Calls.Where(c => !c.StartsWith("Mob.SetLocalVar(escortSeen") &&
                                                                       c != "Mob.Timer(400,escortTick)"));
            Check("c5 a1: seagull grounded's escort tick complain (player within 2 yalms): clear, hold 3 s, the line " +
                  "once, then complainTime + 30 s silences the next tick",
                  "Mob.ClearPath() | Mob.SetLocalVar(waitTime,1000003) | Mob.ShowText(200,7015) | " +
                  "Mob.SetLocalVar(complainTime,1000030) || Mob.ClearPath() | Mob.SetLocalVar(waitTime,1000003)",
                  first + " || " + second);
        }

        // the escort tick catch (Fleeing, player within 6 yalms past the catch window): StopFleeing -- the "Damn" line,
        // speed reset to 40, clear the path, state Advancing, waypoint + 1, a 7 s hold
        {
            var (r, excaliace) = C5A1SeagullRun(s);
            foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            var p = C5A1Player(777);
            r.Run.CharList.Add(p);
            excaliace.Distances[777] = 5;          // within 6 yalms
            excaliace.LocalVars["state"] = 3;      // Fleeing
            excaliace.LocalVars["waypoint"] = 20;
            excaliace.LocalVars["catchableAt"] = 1000000; // the window has passed
            excaliace.LocalVars["fleeTime"] = 2000000;    // not yet time to rest
            r.Engine.SystemTime = 1000000;
            excaliace.Calls.Clear();
            InstanceCallbackArgsFake.Fire(r.Q, excaliace);
            Check("c5 a1: seagull grounded's escort tick catch (Fleeing, caught within 6 yalms): StopFleeing -- the " +
                  "line, speed 40, state Advancing, waypoint + 1, a 7 s hold",
                  "Mob.ShowText(200,7017) | Mob.SetBaseSpeed(40) | Mob.ClearPath() | Mob.SetLocalVar(state,2) | " +
                  "Mob.SetLocalVar(reachedAt,0) | Mob.SetLocalVar(waypoint,21) | Mob.SetLocalVar(waitTime,1000007)",
                  string.Join(" | ", excaliace.Calls.Where(c => !c.StartsWith("Mob.SetLocalVar(escortSeen") &&
                                                                c != "Mob.Timer(400,escortTick)")));
        }

        // the escort tick rest-entry (Fleeing, flee window elapsed, no one near to catch him): the "<Pant>" line, clear
        // the path, state Resting, a 30 s rest
        {
            var (r, excaliace) = C5A1SeagullRun(s);
            foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            excaliace.LocalVars["state"] = 3;      // Fleeing
            excaliace.LocalVars["waypoint"] = 20;
            excaliace.LocalVars["catchableAt"] = 0;
            excaliace.LocalVars["fleeTime"] = 1000000; // time to rest
            r.Engine.SystemTime = 1000000;
            excaliace.Calls.Clear();
            InstanceCallbackArgsFake.Fire(r.Q, excaliace);
            Check("c5 a1: seagull grounded's escort tick rest-entry (Fleeing, flee window elapsed, uncaught): the line, " +
                  "clear, state Resting, a 30 s rest",
                  "Mob.ShowText(200,7016) | Mob.ClearPath() | Mob.SetLocalVar(state,4) | " +
                  "Mob.SetLocalVar(waitTime,1000030)",
                  string.Join(" | ", excaliace.Calls.Where(c => c != "Mob.Timer(400,escortTick)")));
        }

        // the escort tick resting (state Resting). Four arms: player arrives (reachedAt stamped); held 2 s then
        // StopFleeing; player far before the rest timer (reachedAt cleared, nothing more); player far past it (re-flee,
        // StartFleeing with the idle 10 s catch window)
        {
            var got = new List<string>();

            // (a) player within 6, reachedAt unset -> stamp reachedAt
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                var p = C5A1Player(777);
                r.Run.CharList.Add(p);
                excaliace.Distances[777] = 5;
                excaliace.LocalVars["state"] = 4;   // Resting
                excaliace.LocalVars["reachedAt"] = 0;
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls.Where(c => !c.StartsWith("Mob.SetLocalVar(escortSeen") &&
                                                                    c != "Mob.Timer(400,escortTick)")));
            }

            // (b) player within 6, reachedAt + 2 s reached -> StopFleeing
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                var p = C5A1Player(777);
                r.Run.CharList.Add(p);
                excaliace.Distances[777] = 5;
                excaliace.LocalVars["state"] = 4;
                excaliace.LocalVars["reachedAt"] = 999998; // reachedAt + 2 == now
                excaliace.LocalVars["waypoint"] = 20;
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls.Where(c => !c.StartsWith("Mob.SetLocalVar(escortSeen") &&
                                                                    c != "Mob.Timer(400,escortTick)")));
            }

            // (c) player far, before the rest timer -> reachedAt cleared, nothing more
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                excaliace.LocalVars["state"] = 4;
                excaliace.LocalVars["reachedAt"] = 5;
                excaliace.LocalVars["waitTime"] = 2000000; // still resting
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls.Where(c => c != "Mob.Timer(400,escortTick)")));
            }

            // (d) player far, rest timer elapsed -> re-flee (StartFleeing, idle 10 s catch window, 20-30 s flee window)
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                r.Engine.Rolls.Enqueue(25);          // RandomInt(20,30) for fleeTime
                excaliace.LocalVars["state"] = 4;
                excaliace.LocalVars["reachedAt"] = 5;
                excaliace.LocalVars["waitTime"] = 1000000; // rest over
                excaliace.LocalVars["waypoint"] = 20;
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls.Where(c => !c.StartsWith("Mob.PathThrough") &&
                                                                    c != "Mob.Timer(400,escortTick)")));
            }

            Check("c5 a1: seagull grounded's escort tick resting: arrive (reachedAt stamped), held 2 s then StopFleeing, " +
                  "far before the timer (reachedAt cleared), far past it (re-flee)",
                  "Mob.SetLocalVar(reachedAt,1000000) | " +
                  "Mob.ShowText(200,7017),Mob.SetBaseSpeed(40),Mob.ClearPath(),Mob.SetLocalVar(state,2)," +
                  "Mob.SetLocalVar(reachedAt,0),Mob.SetLocalVar(waypoint,21),Mob.SetLocalVar(waitTime,1000007) | " +
                  "Mob.SetLocalVar(reachedAt,0) | " +
                  "Mob.SetLocalVar(reachedAt,0),Mob.ClearPath(),Mob.SetLocalVar(catchableAt,1000010)," +
                  "Mob.SetLocalVar(state,3),Mob.SetLocalVar(fleeTime,1000025),Mob.SetLocalVar(reachedAt,0)," +
                  "Mob.SetLocalVar(waitTime,0)",
                  string.Join(" | ", got));
        }

        // StartFleeing's timing on an enemy flee: the catch window is 15 s (catchableAt) and the flee window is
        // RandomInt(20,30) (fleeTime) -- the flee-tier check above filters these out, so pin them here
        {
            var (r, excaliace) = C5A1SeagullRun(s);
            foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
            r.Q.Script.OnInstanceCreated(r.Q);
            r.Engine.Rolls.Enqueue(22);          // RandomInt(20,30) for fleeTime
            var enemy = new BattlefieldMobFake { Id = 999, MainLevel = 70, IsSpawned = true };
            enemy.IsAlive = true;
            r.Run.MobList.Add(enemy);
            excaliace.Distances[999] = 5;
            excaliace.LocalVars["state"] = 2;     // Advancing
            excaliace.LocalVars["waypoint"] = 20;
            r.Engine.SystemTime = 1000000;
            excaliace.Calls.Clear();
            InstanceCallbackArgsFake.Fire(r.Q, excaliace);
            Check("c5 a1: seagull grounded's StartFleeing timing on an enemy flee: catch window 15 s, flee window " +
                  "20-30 s (RandomInt bounds pinned via the recorded roll)",
                  "Mob.SetLocalVar(catchableAt,1000015) | Mob.SetLocalVar(fleeTime,1000022) || math.randomInt(20,30,22)",
                  string.Join(" | ", excaliace.Calls.Where(c => c.Contains("catchableAt") || c.Contains("fleeTime"))) +
                  " || " + string.Join(" | ", r.Engine.Calls.Where(c => c.StartsWith("math.randomInt") &&
                                                                        !c.StartsWith("math.randomInt(0,1"))));
        }

        // the escort tick guard (scheduleEscortUpdate's `if not excaliace or instance:failed() or ...`): with the run
        // failed, completed, or Excaliace gone, the tick does nothing and does not rearm
        {
            var got = new List<string>();

            // run failed
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                r.Run.Failed = true;
                excaliace.LocalVars["state"] = 2;
                excaliace.LocalVars["waypoint"] = 20; // valid, so a mutant that bypasses the guard emits real calls
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls));
            }

            // run completed
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                r.Run.Completed = true;
                excaliace.LocalVars["state"] = 2;
                excaliace.LocalVars["waypoint"] = 20;
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls));
            }

            // Excaliace despawned
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                excaliace.IsSpawned = false;
                excaliace.LocalVars["state"] = 2;
                excaliace.LocalVars["waypoint"] = 20;
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls));
            }

            Check("c5 a1: seagull grounded's escort tick guard: failed, completed or despawned -> no work, no rearm",
                  " |  | ", string.Join(" | ", got));
        }

        // HandleStarting (WAITING done, walking the start points onto the route). At a start point the approach step
        // advances; once past them waypoint 19 and state Advancing. This pins StartPoints[0] (SG48) and the step (SG47)
        // locale-independently: a shifted or mis-indexed start point fails atPoint, so approachStep is never stamped
        {
            var got = new List<string>();

            // (a) standing on StartPoints[0] -> step 1 stamped (atPoint matches the exact coordinate)
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                excaliace.LocalVars["state"] = 1;   // Starting
                excaliace.LocalVars["approachStep"] = 0;
                excaliace.Pos = (-311.427, -16.171, 380.434, 0); // StartPoints[0]
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls.Where(c => c.StartsWith("Mob.SetLocalVar"))));
            }

            // (b) past the start points -> waypoint 19, state Advancing
            {
                var (r, excaliace) = C5A1SeagullRun(s);
                foreach (int v in new[] { 1, 1, 1, 1 }) r.Engine.Rolls.Enqueue(v);
                r.Q.Script.OnInstanceCreated(r.Q);
                excaliace.LocalVars["state"] = 1;
                excaliace.LocalVars["approachStep"] = 4; // all four start points walked
                r.Engine.SystemTime = 1000000;
                excaliace.Calls.Clear();
                InstanceCallbackArgsFake.Fire(r.Q, excaliace);
                got.Add(string.Join(",", excaliace.Calls.Where(c => c.StartsWith("Mob.SetLocalVar"))));
            }

            Check("c5 a1: seagull grounded's HandleStarting: on StartPoints[0] the step advances; past the start points " +
                  "waypoint 19 and state Advancing",
                  "Mob.SetLocalVar(approachStep,1) | Mob.SetLocalVar(waypoint,19),Mob.SetLocalVar(state,2)",
                  string.Join(" | ", got));
        }
    }

    static string N(string v) => F(double.Parse(v, System.Globalization.CultureInfo.InvariantCulture));
    static string F(double v) => v.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture);

    // utils.shuffle over the rolls given
    static List<string> AssaultFrameworkShuffle(int[] rolls, string[] input)
    {
        var e = new AssaultEngineFake();
        foreach (int r in rolls) e.Random.Enqueue(r);
        return AssaultFramework.Shuffle(e, input);
    }
}
