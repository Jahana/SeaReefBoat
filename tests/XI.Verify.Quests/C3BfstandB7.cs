// XI.Verify.Quests -- quest rework C3, branch B7 (Standalone): the twelve ENM and ToAU fights of Bearclaw Pinnacle,
// Mine Shaft #2716, Navukgo Execution Chamber, Talacca Cove and The Shrouded Maw. The data of each against its Lua
// file's (the expected rows below were read from each file's text at the Lua commit by a script, gen_checks_b7.py over
// b7lua.py, with the items resolved through scripts/enum/item.lua, the key items through key_item.codegen.lua and the
// named loot weights through xi.loot.weight, not from the port), Battlefield:new's defaults for the fields no file
// sets, the groups, the loot, the coverage labels, the key items (each member's, or the initiator's alone), and the
// files' own functions over fakes: Automaton Assault's race gate (each part alone), its onBattlefieldInitialize (the
// group per race and area) and its crate (the earrings per race, WON with no cutsceneTimer); Pulling the Strings' job
// gate, its onBattlefieldInitialize and its crate (each job's pool, utils.randomEntry and both 20 percent rolls);
// When Hell Freezes Over's waves (onBattlefieldTick's two conditions, spawnSnowDevils' rolls, a missing mob, the
// enmity from wave 1 on, the area's base) and its allDeath; Follow the White Rabbit's handleDeath. A helper that finds
// a field or handler missing returns a text the check then fails on: none throws.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // a battlefield's data in the Lua file's terms: zone, constant, maxPlayers, levelCap (0: none), timeLimit (s),
    // index, the entry and exit NPCs, the key items (onlyInitiator, the message), the armouryCrates, the essential
    // groups (';' between groups), grantXP (0: none), allowSubjob
    static string B7Data(BattlefieldScript s)
    {
        var d = s.Data;
        var k = d.RequiredKeyItems;
        string kis = k == null || k.Items == null
            ? "-"
            : $"{string.Join("/", k.Items.Select(i => string.Join("+", i.Ids ?? new int[0])))} {k.OnlyInitiator} " +
              $"{k.Message?.Zone}:{k.Message?.Name}";
        string crates = d.ArmouryCrates == null ? "-" : string.Join(",", d.ArmouryCrates.Select(c => c.Id.ToString()));
        string ess = d.EssentialMobs.Count == 0
            ? "-"
            : string.Join(";", d.EssentialMobs.Select(m => string.Join(",", m)));
        string entries = d.EntryNpcs == null ? "-" : string.Join(",", d.EntryNpcs);
        string exits = d.ExitNpcs == null || d.ExitNpcs.Length == 0 ? "-" : string.Join(",", d.ExitNpcs);
        return $"{d.ZoneId} {s.ConstName} {d.MaxPlayers} {d.LevelCap} {d.TimeLimit} {d.Index} {entries} {exits} " +
               $"{kis} {crates} {ess} {d.GrantXP} {d.AllowSubjob}";
    }

    // B4AllDeathCalls over the file's own callback, a throw caught and printed (the check then fails on it)
    static string B7AllDeathCalls(BattlefieldScript s, BattlefieldGroupCallback cb)
    {
        try { return B4AllDeathCalls(s, cb); }
        catch (Exception e) { return "threw " + e.GetType().Name + ": " + e.Message; }
    }

    // the groups in the Lua file's terms: mobs or ids (per area, '+' between ids, '~' before an offset), superlink,
    // superlinkGroup, spawned, allDeath (handleAllMonstersDefeated when it does what that does over the same fakes,
    // own otherwise) and death (handleDeath: the content's own HandleDeath)
    static string B7Groups(BattlefieldScript s)
    {
        var d = s.Data;
        if (d.Groups.Count == 0) return "-";
        string hamd = B7AllDeathCalls(s, (q, m) => q.Framework.HandleAllMonstersDefeated(m));
        return string.Join(" | ", d.Groups.Select(g =>
        {
            var parts = new List<string>();
            if (g.Mobs != null) parts.Add("mobs=" + string.Join(",", g.Mobs));
            if (g.AreaMobIds != null)
                parts.Add("ids=" + string.Join("/", g.AreaMobIds.Select(a =>
                    string.Join("+", a.Select(m => m.ToString().Replace("+", "~"))))));
            parts.Add($"superlink={(g.Superlink ? "true" : "-")}");
            parts.Add($"superlinkGroup={(g.SuperlinkGroup?.ToString() ?? "-")}");
            parts.Add($"spawned={(g.Spawned == null ? "-" : g.Spawned.Value ? "true" : "false")}");
            if (g.AllDeath != null)
                parts.Add("allDeath=" + (B7AllDeathCalls(s, g.AllDeath) == hamd ? "handleAllMonstersDefeated" : "own"));
            if (g.Death != null)
                parts.Add("death=" + (g.Death.Method.Name == "HandleDeath" ? "handleDeath" : "?"));
            if (g.Setup != null || g.RandomDeath != null || g.Stationary != null || g.MobIds != null || g.IsParty)
                parts.Add("other");
            return string.Join(";", parts);
        }));
    }

    // a loot table's groups as C2BLoot prints a content's
    static string B7Pool(IReadOnlyList<BattlefieldLootGroup> groups) =>
        groups == null
            ? "no table"
            : string.Join(" | ", groups.Select(g =>
                string.Join(",", g.Entries.Select(e => $"{e.ItemId}:{e.Weight}" + (e.Amount is { } a ? $":{a}" : ""))) +
                (g.Quantity is { } q ? $"x{q}" : "")));

    // the file's onEntryEventUpdate on main (race, job as given; the BATTLEFIELD effect when held) with the alliance
    // members (main first) each in main's zone or not and of the given entity status; area 1 asked, registerBattlefield
    // answering 99: "base 99" when the call reached the framework (it registered), "refused" when the file answered
    // REQS_NOT_MET with noPosUpdate, the calls otherwise
    static string B7Gate(BattlefieldScript s, int race, int job, bool held,
                         params (int Race, bool SameZone, int Status)[] others)
    {
        try
        {
            var (q, p) = C3Q1Ctx(s, s.Data.EntryNpcs[0]);
            p.CharId = 7;
            p.RaceId = race;
            p.MainJob = job;
            p.RegisterResult = 99;
            if (held) p.StatusEffects.Add(BattlefieldConst.EffectBattlefield);
            var members = new List<IBattlefieldPlayer> { p };
            foreach (var (r, same, status) in others)
                members.Add(new BattlefieldPlayerFake
                {
                    RaceId = r, ZoneId = same ? p.ZoneId : p.ZoneId + 1, EntityStatus = status,
                });
            p.Members = members;
            int ret = s.OnEntryEventUpdate(q, 32000, 1);
            var calls = p.Calls.Where(c => c.StartsWith("Player.UpdateEvent", StringComparison.Ordinal) ||
                                           c.StartsWith("Player.RegisterBattlefield", StringComparison.Ordinal) ||
                                           c.StartsWith("Player.SetLocalVar", StringComparison.Ordinal)).ToList();
            if (calls.Any(c => c.StartsWith("Player.RegisterBattlefield", StringComparison.Ordinal)) &&
                calls.Contains("Player.UpdateEvent(99)"))
                return "base 99";
            if (ret == 0 && calls.SequenceEqual(new[]
                {
                    $"Player.UpdateEvent({BattlefieldConst.ReqsNotMet})", "Player.SetLocalVar(noPosUpdate,1)",
                }))
                return "refused";
            return $"{ret} {string.Join(",", calls)}";
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}";
        }
    }

    // the file's onBattlefieldInitialize over fakes: the initiator (id 7) of the given race and job, the battlefield
    // in the given area; the battlefield's calls, the groups the content was given (each area's ids) and whether the
    // first group's allDeath does what handleAllMonstersDefeated does
    static string B7Init(BattlefieldScript s, int race, int job, int area)
    {
        try
        {
            var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, Area = area, InitiatorValue = (7, "Me") };
            var engine = new BattlefieldEngineFake();
            engine.PlayersById[7] = new BattlefieldPlayerFake { CharId = 7, RaceId = race, MainJob = job };
            var content = new BattlefieldContentFake(s);
            var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine, Self = content };
            s.OnBattlefieldInitialize(q);
            string vars = string.Join(",",
                bf.Calls.Where(c => c.StartsWith("Battlefield.SetLocalVar", StringComparison.Ordinal)));
            if (content.GroupsSet == null) return vars + "|no groups set";
            string hamd = B4AllDeathCalls(s, (c, m) => c.Framework.HandleAllMonstersDefeated(m));
            string groups = string.Join(" | ", content.GroupsSet.Select(g =>
                string.Join("/", (g.AreaMobIds ?? new BattlefieldMobId[0][]).Select(a => string.Join("+", a))) +
                (g.AllDeath == null ? " no allDeath"
                 : B4AllDeathCalls(s, g.AllDeath) == hamd ? " handleAllMonstersDefeated" : " own")));
            return $"{vars}|{groups}";
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}";
        }
    }

    // the file's handleOpenArmouryCrate over fakes: the opener's battlefield holding the local var as given; the
    // engine's RandomInt answers and RandomEntry picks as queued; the loot table handleLootRolls was given, the
    // battlefield's calls and the engine's random calls
    static string B7Crate(BattlefieldScript s, string localVar, int value, int[] rolls = null, int[] picks = null)
    {
        try
        {
            var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId };
            bf.LocalVars[localVar] = value;
            var engine = new BattlefieldEngineFake();
            foreach (int r in rolls ?? new int[0]) engine.Rolls.Enqueue(r);
            foreach (int pk in picks ?? new int[0]) engine.EntryPicks.Enqueue(pk);
            var p = new BattlefieldPlayerFake { CharId = 7, ZoneId = s.Data.ZoneId, CurrentBattlefield = bf };
            var q = new BattlefieldContextFake(s) { Player = p, Engine = engine, Battlefield = bf };
            s.HandleOpenArmouryCrate(q, new BattlefieldNpcFake { Id = 77, TargId = 7 });
            string random = string.Join(",", engine.Calls.Where(c => c.StartsWith("Random", StringComparison.Ordinal)));
            return $"{(engine.LootTables.Count == 0 ? "no loot rolled" : B7Pool(engine.LootTables[0].Groups))}|" +
                   $"{string.Join(",", bf.Calls)}|{random}";
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}";
        }
    }

    // When Hell Freezes Over's onBattlefieldTick over fakes: the battlefield in the area with the local vars wave and
    // nextWaveDelay, GetSystemTime at now; the Snow Devils from 1000 (the area's base is 1000 + (area - 1) * 8), each
    // present unless missing; the players (alive or not); RandomInt answering as queued. The engine's spawn-related
    // calls, the mobs' calls and the battlefield's SetLocalVar calls
    static string B7HellTick(int area, double wave, double delay, uint now, int[] rolls, int[] missing = null,
                             bool[] playersAlive = null)
    {
        try
        {
            var s = new QC.Battlefields.BearclawPinnacle.WhenHellFreezesOver();
            var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, Area = area, Status = 1 };
            if (wave != 0) bf.LocalVars["wave"] = wave;
            if (delay != 0) bf.LocalVars["nextWaveDelay"] = delay;
            int pid = 50;
            foreach (bool alive in playersAlive ?? new bool[0])
                bf.PlayerList.Add(new BattlefieldPlayerFake { CharId = pid++, IsAlive = alive });
            var engine = new BattlefieldEngineFake { SystemTime = now, TimeRemaining = true };
            engine.ZoneMobIds[$"{QC.Zone.BearclawPinnacle}:{QC.Mob.BearclawPinnacle.SNOW_DEVIL}"] = 1000;
            var mobs = new List<BattlefieldMobFake>();
            for (int id = 1000; id < 1024; id++)
                if (missing == null || !missing.Contains(id))
                {
                    var m = new BattlefieldMobFake { Id = id };
                    mobs.Add(m);
                    engine.MobsById[id] = m;
                }
            foreach (int r in rolls ?? new int[0]) engine.Rolls.Enqueue(r);
            var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine };
            s.OnBattlefieldTick(q, 1);
            string mobCalls = string.Join(",", mobs.SelectMany(m => m.Calls.Select(c => $"{m.Id}:{c}")));
            string random = string.Join(",", engine.Calls.Where(c => c.StartsWith("Random", StringComparison.Ordinal)));
            string vars = string.Join(",", bf.Calls.Where(c =>
                c.StartsWith("Battlefield.SetLocalVar(wave", StringComparison.Ordinal) ||
                c.StartsWith("Battlefield.SetLocalVar(nextWaveDelay", StringComparison.Ordinal)));
            return $"{random}|{mobCalls}|{vars}";
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}";
        }
    }

    // When Hell Freezes Over's group allDeath over fakes: the battlefield's local var wave as given, GetSystemTime at
    // 100; the battlefield's calls and the engine's (B4AllDeathCalls' form)
    static string B7HellAllDeath(double wave)
    {
        var s = new QC.Battlefields.BearclawPinnacle.WhenHellFreezesOver();
        var cb = s.Data.Groups.Count > 0 ? s.Data.Groups[0].AllDeath : null;
        if (cb == null) return "no allDeath";
        var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, ArmouryCrate = 77 };
        if (wave != 0) bf.LocalVars["wave"] = wave;
        var engine = new BattlefieldEngineFake { SystemTime = 100 };
        engine.Npcs[77] = new BattlefieldNpcFake { Id = 77, TargId = 7 };
        var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine };
        try
        {
            cb(q, new BattlefieldMobFake { Id = 1 });
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}";
        }
        return string.Join(",", bf.Calls) + "|" + string.Join(",", engine.Calls);
    }

    // Follow the White Rabbit's handleDeath (each group's death) over fakes: BEARCLAW_RABBIT at 1000, the area's
    // rabbit and leverets at its base + 0 to 5 (base 1000 + (area - 1) * 7), each alive or dead as given (a missing
    // one: no mob by that id); the battlefield's and the engine's calls (B4AllDeathCalls' form), from the given
    // group's death
    static string B7RabbitDeath(int area, int[] alive, int[] missing = null, int group = 0)
    {
        var s = new QC.Battlefields.BearclawPinnacle.FollowTheWhiteRabbit();
        var cb = s.Data.Groups.Count > group ? s.Data.Groups[group].Death : null;
        if (cb == null) return "no death";
        var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, ArmouryCrate = 77, Area = area };
        var engine = new BattlefieldEngineFake();
        engine.Npcs[77] = new BattlefieldNpcFake { Id = 77, TargId = 7 };
        engine.ZoneMobIds[$"{QC.Zone.BearclawPinnacle}:{QC.Mob.BearclawPinnacle.BEARCLAW_RABBIT}"] = 1000;
        for (int id = 1000; id < 1021; id++)
            if (missing == null || !missing.Contains(id))
                engine.MobsById[id] = new BattlefieldMobFake { Id = id, IsAlive = alive.Contains(id) };
        var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine };
        try
        {
            cb(q, new BattlefieldMobFake { Id = 1 }, 1);
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}";
        }
        return string.Join(",", bf.Calls) + "|" + string.Join(",", engine.Calls);
    }

    static void RunC3BfstandB7()
    {
        Console.WriteLine("\n== c3 B7: the twelve ENM and ToAU fights of five zones ==");
        var cases = new (BattlefieldScript S, string File, string Data, string Groups, string Loot, string Labels)[]
        {
            (new QC.Battlefields.BearclawPinnacle.Brothers(),
             "scripts/battlefields/Bearclaw_Pinnacle/brothers",
             "6 BROTHERS 18 75 1800 3 Wind_Pillar_4 Wind_Pillar_Exit 677 False 6:ZEPHYR_RIPS - Eldertaur,Mindertaur " +
             "3500 True",
             "-",
             "0:9750,1842:250 | 0:2500,1762:2500,1767:2500,1771:2500 | 0:5500,15302:800,17277:700,17707:800," +
             "18098:800,4748:1400x2",
             "|essentialMobs:1,requiredKeyItems,loot,exit:Wind_Pillar_Exit"),
            (new QC.Battlefields.BearclawPinnacle.FollowTheWhiteRabbit(),
             "scripts/battlefields/Bearclaw_Pinnacle/follow_the_white_rabbit",
             "6 FOLLOW_THE_WHITE_RABBIT 18 75 1800 1 Wind_Pillar_2 Wind_Pillar_Exit 677 False 6:ZEPHYR_RIPS " +
             "BEARCLAW_RABBIT+6,BEARCLAW_RABBIT+13,BEARCLAW_RABBIT+21 - 2500 True",
             "ids=BEARCLAW_RABBIT/BEARCLAW_RABBIT~7/BEARCLAW_RABBIT~14;superlink=-;superlinkGroup=1;spawned=-;" +
             "death=handleDeath | ids=BEARCLAW_RABBIT~1+BEARCLAW_RABBIT~2+BEARCLAW_RABBIT~3+BEARCLAW_RABBIT~4+" +
             "BEARCLAW_RABBIT~5/BEARCLAW_RABBIT~8+BEARCLAW_RABBIT~9+BEARCLAW_RABBIT~10+BEARCLAW_RABBIT~11+" +
             "BEARCLAW_RABBIT~12/BEARCLAW_RABBIT~15+BEARCLAW_RABBIT~16+BEARCLAW_RABBIT~17+BEARCLAW_RABBIT~18+" +
             "BEARCLAW_RABBIT~19;superlink=-;superlinkGroup=1;spawned=false;death=handleDeath",
             "0:9750,1842:250 | 0:2500,1769:2500,1764:2500,1763:2500 | 0:5500,18380:800,17798:800,15301:800," +
             "14673:700,4748:1400x2",
             "|group:1:death,group:2:death,requiredKeyItems,loot,exit:Wind_Pillar_Exit"),
            (new QC.Battlefields.BearclawPinnacle.HolyCow(),
             "scripts/battlefields/Bearclaw_Pinnacle/holy_cow",
             "6 HOLY_COW 18 75 1800 4 Wind_Pillar_5 Wind_Pillar_Exit 677 False 6:ZEPHYR_RIPS - Apis 4000 True",
             "-",
             "0:9750,1842:250 | 0:2500,1762:2500,1767:2500,1771:2500 | 0:5500,13648:700,13694:800,17209:800," +
             "18356:800,4748:1400x2",
             "|essentialMobs:1,requiredKeyItems,loot,exit:Wind_Pillar_Exit"),
            (new QC.Battlefields.BearclawPinnacle.WhenHellFreezesOver(),
             "scripts/battlefields/Bearclaw_Pinnacle/when_hell_freezes_over",
             "6 WHEN_HELL_FREEZES_OVER 18 75 900 2 Wind_Pillar_3 Wind_Pillar_Exit 677 False 6:ZEPHYR_RIPS SNOW_DEVIL+" +
             "6,SNOW_DEVIL+14,SNOW_DEVIL+22 - 3000 True",
             "ids=SNOW_DEVIL+SNOW_DEVIL~1+SNOW_DEVIL~2+SNOW_DEVIL~3+SNOW_DEVIL~4+SNOW_DEVIL~5/SNOW_DEVIL~8+" +
             "SNOW_DEVIL~9+SNOW_DEVIL~10+SNOW_DEVIL~11+SNOW_DEVIL~12+SNOW_DEVIL~13/SNOW_DEVIL~16+SNOW_DEVIL~17+" +
             "SNOW_DEVIL~18+SNOW_DEVIL~19+SNOW_DEVIL~20+SNOW_DEVIL~21;superlink=true;superlinkGroup=-;spawned=false;" +
             "allDeath=own",
             "0:9750,1842:250 | 0:2500,1769:2500,1764:2500,1763:2500 | 0:5500,17210:700,18221:800,17593:800," +
             "13628:800,13647:800,4748:800x2",
             "OnBattlefieldTick|hook:OnBattlefieldTick,group:1:allDeath,requiredKeyItems,loot,exit:Wind_Pillar_Exit"),
            (new QC.Battlefields.MineShaft2716.AutomatonAssault(),
             "scripts/battlefields/Mine_Shaft_2716/automaton_assault",
             "13 AUTOMATON_ASSAULT 6 60 900 4 _0d0 _0d1,_0d2,_0d3 707 False 13:SNAPS_IN_TWO HUME_AUTOMATON+-1," +
             "HUME_AUTOMATON+5,HUME_AUTOMATON+11 - 2000 True",
             "-",
             "-",
             "HandleOpenArmouryCrate,OnBattlefieldInitialize,OnEntryEventUpdate|hook:HandleOpenArmouryCrate," +
             "hook:OnBattlefieldInitialize,hook:OnEntryEventUpdate,requiredKeyItems,exit:_0d1,exit:_0d2,exit:_0d3"),
            (new QC.Battlefields.MineShaft2716.BionicBug(),
             "scripts/battlefields/Mine_Shaft_2716/bionic_bug",
             "13 BIONIC_BUG 18 75 1800 2 _0d0 _0d1,_0d2,_0d3 676 False 13:SNAPS_IN_TWO - Bugboy 3000 True",
             "-",
             "1771:3334,1762:3333,1767:3333 | 0:9750,1842:250 | 0:6250,13695:750,15195:1000,18009:750,18056:750," +
             "4748:500 | 0:6250,13695:750,15195:1000,18009:750,18056:750,4748:500",
             "|essentialMobs:1,requiredKeyItems,loot,exit:_0d1,exit:_0d2,exit:_0d3"),
            (new QC.Battlefields.MineShaft2716.PullingTheStrings(),
             "scripts/battlefields/Mine_Shaft_2716/pulling_the_strings",
             "13 PULLING_THE_STRINGS 1 60 900 3 _0d0 _0d1,_0d2,_0d3 707 False 13:SNAPS_IN_TWO MOBLIN_FANTOCCINIMAN+1," +
             "MOBLIN_FANTOCCINIMAN+8,MOBLIN_FANTOCCINIMAN+15 - 2000 False",
             "ids=MOBLIN_FANTOCCINIMAN/MOBLIN_FANTOCCINIMAN~7/MOBLIN_FANTOCCINIMAN~14;superlink=-;superlinkGroup=1;" +
             "spawned=- | ids=MOBLIN_FANTOCCINIMAN~2/MOBLIN_FANTOCCINIMAN~9/MOBLIN_FANTOCCINIMAN~16;superlink=-;" +
             "superlinkGroup=1;spawned=-;allDeath=handleAllMonstersDefeated | ids=MOBLIN_FANTOCCINIMAN~3+" +
             "MOBLIN_FANTOCCINIMAN~4+MOBLIN_FANTOCCINIMAN~5+MOBLIN_FANTOCCINIMAN~6/MOBLIN_FANTOCCINIMAN~10+" +
             "MOBLIN_FANTOCCINIMAN~11+MOBLIN_FANTOCCINIMAN~12+MOBLIN_FANTOCCINIMAN~13/MOBLIN_FANTOCCINIMAN~17+" +
             "MOBLIN_FANTOCCINIMAN~18+MOBLIN_FANTOCCINIMAN~19+MOBLIN_FANTOCCINIMAN~20;superlink=-;superlinkGroup=1;" +
             "spawned=false",
             "-",
             "HandleOpenArmouryCrate,OnBattlefieldInitialize,OnEntryEventUpdate|hook:HandleOpenArmouryCrate," +
             "hook:OnBattlefieldInitialize,hook:OnEntryEventUpdate,group:2:allDeath,requiredKeyItems,exit:_0d1," +
             "exit:_0d2,exit:_0d3"),
            (new QC.Battlefields.NavukgoExecutionChamber.HappyCaster(),
             "scripts/battlefields/Navukgo_Execution_Chamber/happy_caster",
             "64 HAPPY_CASTER 6 0 1800 1 _1s0 _1s1,_1s2,_1s3 808 True 64:IMPERIAL_ORDER_BREAKS - Two-faced_Flan 0 " +
             "True",
             "-",
             "65535:50:12000 | 4211:50,4213:50,4207:50,4209:50 | 1886:50,1656:50,2146:50,935:50 | 4751:70,4736:70," +
             "4760:50,4868:50,4654:50,4818:50,4750:50,4780:50 | 2319:50 | 2175:50 | 0:140,14536:30,17719:30,18389:30," +
             "18486:30 | 0:140,1765:50,830:50,1615:30,2289:30,1829:10,2288:10,1132:10,1415:10 | 883:50,903:50,685:50," +
             "2228:50",
             "|essentialMobs:1,requiredKeyItems,loot,exit:_1s1,exit:_1s2,exit:_1s3"),
            (new QC.Battlefields.NavukgoExecutionChamber.ToughNutToCrack(),
             "scripts/battlefields/Navukgo_Execution_Chamber/tough_nut_to_crack",
             "64 TOUGH_NUT_TO_CRACK 6 60 1800 0 _1s0 _1s1,_1s2,_1s3 807 True 64:IMPERIAL_ORDER_BREAKS - " +
             "Watch_Wamoura 0 True",
             "-",
             "65535:10000:8000 | 0:5000,15785:1250,15977:1250,16218:1250,15612:1250 | 4205:2500,4203:2500,4199:2500," +
             "4201:2500 | 738:4000,645:4000,646:1000,739:1000 | 0:5000,738:2000,645:2000,646:500,739:500 | 0:5000," +
             "670:1250,2006:1250,1636:1250,703:1250 | 4765:1250,5030:1250,5074:1250,4812:1250,4822:1250,4816:1250," +
             "4903:1250,4902:1250 | 1887:2000,2309:2000,2301:2000,902:2000,2311:2000 | 2318:10000 | 2173:10000",
             "|essentialMobs:1,requiredKeyItems,loot,exit:_1s1,exit:_1s2,exit:_1s3"),
            (new QC.Battlefields.TalaccaCove.CallToArms(),
             "scripts/battlefields/Talacca_Cove/call_to_arms",
             "57 CALL_TO_ARMS 6 60 1800 0 _1l0 _1l1,_1l2,_1l3 807 True 57:IMPERIAL_ORDER_BREAKS - - 0 True",
             "mobs=Imp_Bandsman;superlink=-;superlinkGroup=-;spawned=- | mobs=Imp_Bandsman,Imp_Bandsman_Add;" +
             "superlink=-;superlinkGroup=-;spawned=false;allDeath=handleAllMonstersDefeated",
             "65535:10000:8000 | 4205:2500,4203:2500,4199:2500,4201:2500 | 1887:2500,2309:2500,2301:2500,703:2500 | " +
             "5074:1250,5030:1250,4765:1250,4812:1250,4822:1250,4816:1250,4903:1250,4902:1250 | 2318:10000 | " +
             "2163:10000 | 0:5000,15699:1250,16219:1250,15784:1250,15975:1250 | 0:4000,738:1500,645:1500,646:1500," +
             "739:1500",
             "|group:2:allDeath,requiredKeyItems,loot,exit:_1l1,exit:_1l2,exit:_1l3"),
            (new QC.Battlefields.TalaccaCove.ComplimentsToTheChef(),
             "scripts/battlefields/Talacca_Cove/compliments_to_the_chef",
             "57 COMPLIMENTS_TO_THE_CHEF 6 0 1800 1 _1l0 _1l1,_1l2,_1l3 808 True 57:IMPERIAL_ORDER_BREAKS - " +
             "Angler_Orobon 0 True",
             "-",
             "65535:50:12000 | 4211:50,4213:50,4207:50,4209:50 | 1886:50,1656:50,2146:50,935:50 | 4751:70,4736:70," +
             "4760:50,4868:50,4654:50,4818:50,4750:50,4780:50 | 2319:50 | 5563:50 | 0:140,1765:50,830:50,1615:30," +
             "2289:30,1829:10,2288:10,1132:10,1415:10 | 0:140,15894:10,16071:10,17852:10,2241:2,2249:2,2253:2,2265:2," +
             "2269:2,2257:2 | 883:50,903:50,685:50,2228:50",
             "|essentialMobs:1,requiredKeyItems,loot,exit:_1l1,exit:_1l2,exit:_1l3"),
            (new QC.Battlefields.TheShroudedMaw.TestYourMite(),
             "scripts/battlefields/The_Shrouded_Maw/test_your_mite",
             "10 TEST_YOUR_MITE 18 40 1800 1 MC_Entrance Memento_Circle 675 False 10:ASTRAL_DISINTEGRATES - Pasuk " +
             "3000 True",
             "-",
             "0:9750,1842:250 | 0:5000,14766:2500,15432:2500 | 0:3500,13550:2000,14675:1500,13549:3000",
             "|essentialMobs:1,requiredKeyItems,loot,exit:Memento_Circle"),
        };
        foreach (var (s, file, data, groups, loot, labels) in cases)
        {
            string key = s.Key;
            Check($"c3 B7: {key}: validates clean, its key and LegacyPath",
                  $"|battlefield.{s.ConstName.ToLowerInvariant()}|{file}",
                  string.Join("; ", BattlefieldScriptValidator.Validate(s)) + $"|{key}|{s.LegacyPath}");
            Check($"c3 B7: {key}: the data against {file}.lua's text", data, B7Data(s));
            var d = s.Data;
            var k = d.RequiredKeyItems;
            // the files set only the fields of the data row (b7lua.py refuses a file that sets more)
            Check($"c3 B7: {key}: the fields the file leaves out are Battlefield:new's defaults",
                  "0 - 0 False True True 5 False False - - 0 0 0 0 0 0 - False False False False True False",
                  $"{d.Title} {d.LevelCapSetting ?? "-"} {d.Area} {d.GrantXPLockout} {d.HasWipeGrace} {d.ShowTimer} " +
                  $"{d.DelayToExit} {d.IsMission} {d.CleanupDebuffs} {(d.LossEventParams == null ? "-" : "set")} " +
                  $"{(d.AllowedAreas == null ? "-" : "set")} {d.CsParam7 + d.CsParam8} {d.Paths.Count} " +
                  $"{d.ProxyFields.Count} {d.OnEventUpdate.Count} {d.OnEventFinish.Count} {d.Callbacks.Count} " +
                  $"{(d.RequiredItems == null ? "-" : "set")} {k != null && k.Keep} {k?.MessageArgs != null} " +
                  $"{k?.DeleteMessage != null} {d.Experimental} {d.CanLoseExp} {d.AllowTrusts}");
            Check($"c3 B7: {key}: the groups against the file's content.groups", groups, B7Groups(s));
            Check($"c3 B7: {key}: the loot against the file's content.loot (ids through scripts/enum/item.lua, the " +
                  "named weights through xi.loot.weight)", loot, d.Loot.Count == 0 ? "-" : C2BLoot(d));
            Check($"c3 B7: {key}: the hooks it overrides; its coverage labels", labels,
                  $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
                  string.Join(",", s.CoverageLabels()));

            // the key items: checkRequirements as the registrant with and without the key item, as another member
            // without and with it: each member's (no onlyInitiator) or the initiator's alone (onlyInitiator)
            var kis = k?.Items;
            int ki = kis != null && kis.Count > 0 && kis[0].Ids?.Length > 0 ? kis[0].Ids[0] : -1;
            string Req(bool registrant, bool held)
            {
                try
                {
                    var (q, p) = C3Q1Ctx(s, d.EntryNpcs[0]);
                    if (held) p.KeyItems[ki] = true;
                    return q.Framework.CheckRequirements(registrant).ToString();
                }
                catch (Exception e)
                {
                    return $"threw {e.GetType().Name}";
                }
            }
            bool only = file.Contains("Navukgo") || file.Contains("Talacca");
            Check($"c3 B7: {key}: checkRequirements: the registrant with the key item: true, without: false; another " +
                  (only ? "member without it: true (onlyInitiator)" : "member without it: false (each member's)") +
                  ", with it: true",
                  only ? "True False True True" : "True False False True",
                  $"{Req(true, true)} {Req(true, false)} {Req(false, false)} {Req(false, true)}");
        }

        // the onlyInitiator fights' onBattlefieldEnter: the initiator's key item deleted with IMPERIAL_ORDER_BREAKS,
        // another member's kept with no message
        foreach (BattlefieldScript s in new BattlefieldScript[]
        {
            new QC.Battlefields.NavukgoExecutionChamber.HappyCaster(),
            new QC.Battlefields.NavukgoExecutionChamber.ToughNutToCrack(),
            new QC.Battlefields.TalaccaCove.CallToArms(), new QC.Battlefields.TalaccaCove.ComplimentsToTheChef(),
        })
        {
            var kis = s.Data.RequiredKeyItems?.Items;
            int ki = kis != null && kis.Count > 0 && kis[0].Ids?.Length > 0 ? kis[0].Ids[0] : -1;
            string Enter(int charId)
            {
                try
                {
                    var bf = new BattlefieldViewFake
                    {
                        Id = s.Data.BattlefieldId, ZoneId = s.Data.ZoneId, InitiatorValue = (7, "Me"),
                    };
                    var p = new BattlefieldPlayerFake { CharId = charId, ZoneId = s.Data.ZoneId };
                    p.KeyItems[ki] = true;
                    var q = new BattlefieldContextFake(s) { Player = p, Battlefield = bf };
                    var e = (BattlefieldEngineFake)q.Engine;
                    foreach (var name in new[] { "IMPERIAL_ORDER_BREAKS", "ENTERING_THE_BATTLEFIELD_FOR",
                                                 "MEMBERS_OF_YOUR_PARTY", "TIME_LIMIT_FOR_THIS_BATTLE_IS" })
                        e.Texts[$"{s.Data.ZoneId}:{name}"] = 100 + e.Texts.Count;
                    s.OnBattlefieldEnter(q);
                    return string.Join(",", p.Calls);
                }
                catch (Exception e)
                {
                    return $"threw {e.GetType().Name}";
                }
            }
            string first = $"Player.SetLocalVar(battlefieldID,{s.Data.BattlefieldId}),";
            // the party size and the minutes as the data row pins them against the file
            string tail = $"Player.MessageSpecial(101,0,{s.Data.Index})," +
                          $"Player.MessageSpecial(102,0,0,0,{s.Data.MaxPlayers})," +
                          $"Player.MessageSpecial(103,0,0,0,{s.Data.TimeLimit / 60})";
            Check($"c3 B7: {s.Key}: onBattlefieldEnter: the initiator's key item deleted with IMPERIAL_ORDER_BREAKS " +
                  "(the key item); another member's kept, no message",
                  $"{first}Player.DelKeyItem({ki}),Player.MessageSpecial(100,{ki}),{tail} / {first}{tail}",
                  $"{Enter(7)} / {Enter(8)}");
        }

        // Automaton Assault's onEntryEventUpdate (automaton_assault.lua:44): with no BATTLEFIELD effect, each alliance
        // member in the player's zone and not DISAPPEAR must have the player's automaton slot (raceOffsets: a race
        // with none is nil, and nil matches nil); else REQS_NOT_MET with noPosUpdate, before the framework
        var automaton = new QC.Battlefields.MineShaft2716.AutomatonAssault();
        int disappear = BattlefieldConst.EntityDisappear;
        Check("c3 B7: battlefield.automaton_assault: onEntryEventUpdate: alone: the framework; with a Hume female " +
              "(the same slot): the framework; with a Tarutaru: REQS_NOT_MET; the Tarutaru in another zone: the " +
              "framework; the Tarutaru DISAPPEAR: the framework; the Tarutaru with the player holding the " +
              "BATTLEFIELD effect: the framework",
              "base 99 / base 99 / refused / base 99 / base 99 / base 99",
              string.Join(" / ", B7Gate(automaton, 1, 1, false), B7Gate(automaton, 1, 1, false, (2, true, 0)),
                  B7Gate(automaton, 1, 1, false, (5, true, 0)), B7Gate(automaton, 1, 1, false, (5, false, 0)),
                  B7Gate(automaton, 1, 1, false, (5, true, disappear)),
                  B7Gate(automaton, 1, 1, true, (5, true, 0))));
        Check("c3 B7: battlefield.automaton_assault: onEntryEventUpdate: each slot's two races pass together (Elvaan " +
              "3 and 4, Tarutaru 5 and 6), Mithra with Galka refused, Galka with Galka passes; a race with no slot " +
              "(0) with another such: the framework (nil matches nil), with a Hume: REQS_NOT_MET; a mismatch after a " +
              "match: REQS_NOT_MET; a Hume with a member of no slot (nil against 0): REQS_NOT_MET",
              "base 99 / base 99 / refused / base 99 / base 99 / refused / refused / refused",
              string.Join(" / ", B7Gate(automaton, 3, 1, false, (4, true, 0)),
                  B7Gate(automaton, 5, 1, false, (6, true, 0)), B7Gate(automaton, 7, 1, false, (8, true, 0)),
                  B7Gate(automaton, 8, 1, false, (8, true, 0)), B7Gate(automaton, 0, 1, false, (0, true, 0)),
                  B7Gate(automaton, 0, 1, false, (1, true, 0)),
                  B7Gate(automaton, 1, 1, false, (2, true, 0), (7, true, 0)),
                  B7Gate(automaton, 1, 1, false, (0, true, 0))));

        // its onBattlefieldInitialize (automaton_assault.lua:96): the initiator's race and slot kept, and the content's
        // groups replaced by one group of the area's four automatons (HUME_AUTOMATON + (area - 1) * 6 + 0 to 4, the
        // initiator's slot left out; the other areas' lists empty) whose allDeath is handleAllMonstersDefeated
        string A(params int[] offsets) =>
            string.Join("+", offsets.Select(o => o == 0 ? "HUME_AUTOMATON" : $"HUME_AUTOMATON+{o}"));
        string Kept(int race, int slot) =>
            $"Battlefield.SetLocalVar(initiatorRace,{race}),Battlefield.SetLocalVar(replacedSlot,{slot})|";
        string h = " handleAllMonstersDefeated";
        Check("c3 B7: battlefield.automaton_assault: onBattlefieldInitialize: a Hume male in area 1: race 1, slot " +
              "0, +1 to +4; a Galka in area 2: race 8, slot 4, +6 to +9; an Elvaan female in area 3: race 4, slot 1, " +
              "the Elvaan's +13 left out; a Mithra in area 1 (slot 3), a Tarutaru male (slot 2); a race with no slot " +
              "(0): slot 0, the Hume's left out",
              $"{Kept(1, 0)}{A(1, 2, 3, 4)}//{h} / {Kept(8, 4)}/{A(6, 7, 8, 9)}/{h} / " +
              $"{Kept(4, 1)}//{A(12, 14, 15, 16)}{h} / {Kept(7, 3)}{A(0, 1, 2, 4)}//{h} / " +
              $"{Kept(5, 2)}{A(0, 1, 3, 4)}//{h} / {Kept(0, 0)}{A(1, 2, 3, 4)}//{h}",
              string.Join(" / ", B7Init(automaton, 1, 1, 1), B7Init(automaton, 8, 1, 2), B7Init(automaton, 4, 1, 3),
                  B7Init(automaton, 7, 1, 1), B7Init(automaton, 5, 1, 1), B7Init(automaton, 0, 1, 1)));

        // its handleOpenArmouryCrate (automaton_assault.lua:146): handleLootRolls over getLootPool's table (a sack of
        // lugworm sand; each of the initiator's slot's two earrings at 2000 of 10000), then WON with no cutsceneTimer
        string won = $"Battlefield.SetStatus({BattlefieldConst.StatusWon})";
        string Pool(int e1, int e2) => $"{QC.Item.SackOfLugwormSand}:10000 | 0:8000,{e1}:2000 | 0:8000,{e2}:2000";
        Check("c3 B7: battlefield.automaton_assault: handleOpenArmouryCrate: the earrings of the initiator's race's " +
              "slot (Hume male, Elvaan female, Tarutaru female, Mithra, Galka): Belinky's and Quantz's, Desamilion's " +
              "and Melnina's, Waetoto's and Morukaka's, Ryakho's and Feyuh's, Zedoma's and Gayanj's; WON, no " +
              "cutsceneTimer",
              string.Join(" / ",
                  $"{Pool(QC.Item.BelinkysEarring, QC.Item.QuantzsEarring)}|{won}|",
                  $"{Pool(QC.Item.DesamilionsEarring, QC.Item.MelninasEarring)}|{won}|",
                  $"{Pool(QC.Item.WaetotosEarring, QC.Item.MorukakasEarring)}|{won}|",
                  $"{Pool(QC.Item.RyakhosEarring, QC.Item.FeyuhsEarring)}|{won}|",
                  $"{Pool(QC.Item.ZedomasEarring, QC.Item.GayanjsEarring)}|{won}|"),
              string.Join(" / ", B7Crate(automaton, "initiatorRace", 1), B7Crate(automaton, "initiatorRace", 4),
                  B7Crate(automaton, "initiatorRace", 6), B7Crate(automaton, "initiatorRace", 7),
                  B7Crate(automaton, "initiatorRace", 8)));
        // Pulling the Strings' onEntryEventUpdate (pulling_the_strings.lua:32): with no BATTLEFIELD effect, a main job
        // of DNC (19) or later: REQS_NOT_MET with noPosUpdate, before the framework
        var pulling = new QC.Battlefields.MineShaft2716.PullingTheStrings();
        Check("c3 B7: battlefield.pulling_the_strings: onEntryEventUpdate: WAR (1), PUP (18): the framework; DNC " +
              "(19), RUN (22): REQS_NOT_MET; DNC holding the BATTLEFIELD effect: the framework",
              "base 99 / base 99 / refused / refused / base 99",
              string.Join(" / ", B7Gate(pulling, 1, 1, false), B7Gate(pulling, 1, 18, false),
                  B7Gate(pulling, 1, 19, false), B7Gate(pulling, 1, 22, false), B7Gate(pulling, 1, 19, true)));
        // its onBattlefieldInitialize (pulling_the_strings.lua:49): the initiator's main job kept; the groups are the
        // file's own
        Check("c3 B7: battlefield.pulling_the_strings: onBattlefieldInitialize: the initiator's job kept (WAR, PUP); " +
              "no groups replaced",
              "Battlefield.SetLocalVar(initiatorJob,1)|no groups set / Battlefield.SetLocalVar(initiatorJob,18)|" +
              "no groups set",
              $"{B7Init(pulling, 1, 1, 1)} / {B7Init(pulling, 1, 18, 2)}");

        // its handleOpenArmouryCrate (pulling_the_strings.lua:197): getLootPool's table (a sack of little worm mulch at
        // 5000 of 10000; the job's item at 5000 of 10000: a PUP's picked by utils.randomEntry from the eight
        // attachments, then two 20 percent rolls each adding a group of one more picked attachment), WON with no
        // cutsceneTimer
        string mulch = $"0:5000,{QC.Item.SackOfLittleWormMulch}:5000";
        string att = string.Join(",", QC.Item.Attuner, QC.Item.TacticalProcessor, QC.Item.DrumMagazine,
            QC.Item.Equalizer, QC.Item.TargetMarker, QC.Item.ManaChanneler, QC.Item.Eraser, QC.Item.SmokeScreen);
        Check("c3 B7: battlefield.pulling_the_strings: handleOpenArmouryCrate: WAR: the Janizary earring; BRD (10): " +
              "the Getsul ring; COR (17): the Corsair bullet pouch; no random call; WON, no cutsceneTimer",
              $"{mulch} | 0:5000,{QC.Item.JanizaryEarring}:5000|{won}| / " +
              $"{mulch} | 0:5000,{QC.Item.GetsulRing}:5000|{won}| / " +
              $"{mulch} | 0:5000,{QC.Item.CorsairBulletPouch}:5000|{won}|",
              string.Join(" / ", B7Crate(pulling, "initiatorJob", 1), B7Crate(pulling, "initiatorJob", 10),
                  B7Crate(pulling, "initiatorJob", 17)));
        // every job's row of lootTables (pulling_the_strings.lua:121), the ids read from the Lua at the Lua commit:
        // jobs 1 to 17 one item each (no random call), PUP (18) the eight attachments utils.randomEntry picks from
        string Second(int job)
        {
            string got = B7Crate(pulling, "initiatorJob", job);
            string head = $"{mulch} | 0:5000,";
            int at = got.IndexOf(":5000|", head.Length, StringComparison.Ordinal);
            return got.StartsWith(head, StringComparison.Ordinal) && at > 0 && got.EndsWith($"|{won}|",
                StringComparison.Ordinal) ? got.Substring(head.Length, at - head.Length) : got;
        }
        Check("c3 B7: battlefield.pulling_the_strings: lootTables: each job's item, 1 to 17 (one item, no random " +
              "call), and the PUP's eight attachments, against the Lua's table",
              "1:14785 2:14786 3:18239 4:18240 5:14677 6:14678 7:18241 8:14679 9:14680 10:14681 11:14787 12:14788 " +
              "13:14789 14:18242 15:18243 16:18231 17:5342 | RandomEntry(2322,2323,2324,2325,2326,2327,2328,2329)," +
              "RandomInt(1,100),RandomInt(1,100)",
              string.Join(" ", Enumerable.Range(1, 17).Select(j => $"{j}:{Second(j)}")) + " | " +
              B7Crate(pulling, "initiatorJob", 18, new[] { 21, 21 }).Split('|').Last());
        string pick = $"RandomEntry({att})";
        string roll = "RandomInt(1,100)";
        Check("c3 B7: battlefield.pulling_the_strings: handleOpenArmouryCrate as a PUP: the pick (the third, the " +
              "drum magazine); rolls 21 and 21: no bonus; 20 and 21: one bonus group (the pick, the eraser); 21 and " +
              "20: one; 20 and 20: two (the attuner, the smoke screen); 1 and 100: one",
              $"{mulch} | 0:5000,{QC.Item.DrumMagazine}:5000|{won}|{pick},{roll},{roll} / " +
              $"{mulch} | 0:5000,{QC.Item.DrumMagazine}:5000 | {QC.Item.Eraser}:10000|{won}|{pick},{roll},{pick}," +
              $"{roll} / " +
              $"{mulch} | 0:5000,{QC.Item.DrumMagazine}:5000 | {QC.Item.Eraser}:10000|{won}|{pick},{roll},{roll}," +
              $"{pick} / " +
              $"{mulch} | 0:5000,{QC.Item.DrumMagazine}:5000 | {QC.Item.Attuner}:10000 | {QC.Item.SmokeScreen}:10000|" +
              $"{won}|{pick},{roll},{pick},{roll},{pick} / " +
              $"{mulch} | 0:5000,{QC.Item.DrumMagazine}:5000 | {QC.Item.Eraser}:10000|{won}|{pick},{roll},{pick}," +
              $"{roll}",
              string.Join(" / ", B7Crate(pulling, "initiatorJob", 18, new[] { 21, 21 }, new[] { 2 }),
                  B7Crate(pulling, "initiatorJob", 18, new[] { 20, 21 }, new[] { 2, 6 }),
                  B7Crate(pulling, "initiatorJob", 18, new[] { 21, 20 }, new[] { 2, 6 }),
                  B7Crate(pulling, "initiatorJob", 18, new[] { 20, 20 }, new[] { 2, 0, 7 }),
                  B7Crate(pulling, "initiatorJob", 18, new[] { 1, 100 }, new[] { 2, 6 })));

        // When Hell Freezes Over's onBattlefieldTick (when_hell_freezes_over.lua:116): after the base tick, a wave is
        // spawned when the local var wave is 0, or when nextWaveDelay is set and GetSystemTime has reached it.
        // spawnSnowDevils (:29): offset randomInt(0, 1) * 3, count randomInt(0, 2), the mobs base + offset + 0 to
        // count spawned (a missing one skipped), each from wave 1 on given the first alive player's enmity; then
        // nextWaveDelay 0 and wave + 1
        string sp = "Mob.Spawn(,)";
        string rolls = "RandomInt(0,1),RandomInt(0,2)";
        string reset = "Battlefield.SetLocalVar(nextWaveDelay,0),";
        string wv = "Battlefield.SetLocalVar(wave,";
        Check("c3 B7: battlefield.when_hell_freezes_over: onBattlefieldTick at wave 0: rolls 0 and 0: the base " +
              "alone; 1 and 2: base +3, +4, +5; area 2: base 1008; no enmity at wave 0; then nextWaveDelay 0, wave 1",
              $"{rolls}|1000:{sp}|{reset}{wv}1) / " +
              $"{rolls}|1003:{sp},1004:{sp},1005:{sp}|{reset}{wv}1) / " +
              $"{rolls}|1008:{sp}|{reset}{wv}1)",
              string.Join(" / ", B7HellTick(1, 0, 0, 100, new[] { 0, 0 }, playersAlive: new[] { true }),
                  B7HellTick(1, 0, 0, 100, new[] { 1, 2 }, playersAlive: new[] { true }),
                  B7HellTick(2, 0, 0, 100, new[] { 0, 0 }, playersAlive: new[] { true })));
        Check("c3 B7: battlefield.when_hell_freezes_over: onBattlefieldTick at wave 1: nextWaveDelay 0: nothing; 101 " +
              "at 100: nothing; 100 at 100: spawned, each mob given the first alive player's enmity (the dead first " +
              "player skipped, the third not reached), wave 2; 99 at 100 with two mobs: both",
              "|| / || / " +
              $"{rolls}|1000:{sp},1000:Mob.UpdateEnmity(51)|{reset}{wv}2) / " +
              $"{rolls}|1003:{sp},1003:Mob.UpdateEnmity(50),1004:{sp},1004:Mob.UpdateEnmity(50)|" +
              $"{reset}{wv}2)",
              string.Join(" / ", B7HellTick(1, 1, 0, 100, new[] { 0, 0 }, playersAlive: new[] { true }),
                  B7HellTick(1, 1, 101, 100, new[] { 0, 0 }, playersAlive: new[] { true }),
                  B7HellTick(1, 1, 100, 100, new[] { 0, 0 }, playersAlive: new[] { false, true, true }),
                  B7HellTick(1, 1, 99, 100, new[] { 1, 1 }, playersAlive: new[] { true })));
        Check("c3 B7: battlefield.when_hell_freezes_over: onBattlefieldTick: a missing mob is skipped (rolls 0 and " +
              "1, 1000 missing: 1001 alone); all missing: none, wave still + 1 (at wave 0, and at wave 2 with the " +
              "delay reached: wave 3); at wave 3 with no player: spawned, no enmity, wave 4",
              $"{rolls}|1001:{sp}|{reset}{wv}1) / " +
              $"{rolls}||{reset}{wv}1) / {rolls}||{reset}{wv}3) / " +
              $"{rolls}|1000:{sp}|{reset}{wv}4)",
              string.Join(" / ", B7HellTick(1, 0, 0, 100, new[] { 0, 1 }, new[] { 1000 }),
                  B7HellTick(1, 0, 0, 100, new[] { 0, 0 }, new[] { 1000 }),
                  B7HellTick(1, 2, 100, 100, new[] { 0, 0 }, new[] { 1000 }),
                  B7HellTick(1, 3, 50, 100, new[] { 0, 0 })));

        // its group's allDeath (when_hell_freezes_over.lua:101): wave 4 or more: handleAllMonstersDefeated; else
        // nextWaveDelay GetSystemTime() + 5
        var hell = new QC.Battlefields.BearclawPinnacle.WhenHellFreezesOver();
        string delay105 = "Battlefield.SetLocalVar(nextWaveDelay,105)";
        string hellWin = B4AllDeathCalls(hell, (q, m) => q.Framework.HandleAllMonstersDefeated(m));
        Check("c3 B7: battlefield.when_hell_freezes_over: the group's allDeath: wave 1, 3: nextWaveDelay 105 " +
              "(GetSystemTime 100 + 5); wave 4, 5: the win (handleAllMonstersDefeated)",
              $"{delay105}| / {delay105}| / {hellWin} / {hellWin}",
              string.Join(" / ", B7HellAllDeath(1), B7HellAllDeath(3), B7HellAllDeath(4), B7HellAllDeath(5)));

        // Follow the White Rabbit's handleDeath (follow_the_white_rabbit.lua:28), both groups' death: the area's base
        // is BEARCLAW_RABBIT + (area - 1) * 7; any of +0 to +5 alive: nothing; else handleAllMonstersDefeated (a
        // missing mob counts as dead: the Lua's 'rabbit and rabbit:isAlive()')
        var rabbit = new QC.Battlefields.BearclawPinnacle.FollowTheWhiteRabbit();
        string rwin = B4AllDeathCalls(rabbit, (q, m) => q.Framework.HandleAllMonstersDefeated(m));
        Check("c3 B7: battlefield.follow_the_white_rabbit: handleDeath in area 1: all six dead: the win; +0, +1, +5 " +
              "alive alone: nothing; +6 (the crate's id) alive: the win; group 2's death the same: +3 alive: " +
              "nothing, none: the win",
              $"{rwin} / | / | / | / {rwin} / | / {rwin}",
              string.Join(" / ", B7RabbitDeath(1, new int[0]), B7RabbitDeath(1, new[] { 1000 }),
                  B7RabbitDeath(1, new[] { 1001 }), B7RabbitDeath(1, new[] { 1005 }),
                  B7RabbitDeath(1, new[] { 1006 }), B7RabbitDeath(1, new[] { 1003 }, group: 1),
                  B7RabbitDeath(1, new int[0], group: 1)));
        Check("c3 B7: battlefield.follow_the_white_rabbit: handleDeath: no mob by an id counts as dead: the rabbit " +
              "missing: the win; the rabbit missing and +2 alive: nothing; area 2 with area 1's six alive: the win; " +
              "its +0 (1007) or +5 (1012) alive: nothing; area 3's +5 (1019) alive: nothing",
              $"{rwin} / | / {rwin} / | / | / |",
              string.Join(" / ", B7RabbitDeath(1, new int[0], new[] { 1000 }),
                  B7RabbitDeath(1, new[] { 1002 }, new[] { 1000 }),
                  B7RabbitDeath(2, new[] { 1000, 1001, 1002, 1003, 1004, 1005 }),
                  B7RabbitDeath(2, new[] { 1007 }), B7RabbitDeath(2, new[] { 1012 }),
                  B7RabbitDeath(3, new[] { 1019 })));
    }
}
