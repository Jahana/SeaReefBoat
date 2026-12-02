// XI.Verify.Quests -- quest rework C3, branch B8 (Standalone): the twelve fights of Boneyard Gully, Monarch Linn, the
// two Riverne sites and the four Spires. The data of each against its Lua file's (the expected rows below were read
// from each file's text at the Lua commit by a script, gen_checks_b8.py over b8lua.py, with the items resolved through
// scripts/enum/item.lua, the key items through key_item.codegen.lua and the named loot weights through xi.loot.weight,
// not from the port), Battlefield:new's defaults for the fields no file sets, the groups, the loot, the coverage
// labels, the key items (each member's), and the files' own functions over fakes: Sheep in Antlion's Clothing's
// setupBattlefield (each area's positions through utils.permgen's order, a missing mob, an area with none), Fire in the
// Sky's allDeath (the phase on each side of 4), Pulling the Plug's onBattlefieldTick (each part of the timer test, the
// redraw while the position repeats, each area's shields and their points, a dead or missing shield) and its
// content.positions, Ouryu Cometh's and The Wyrmking Descends' battlefieldEntry (the heal), and The Wyrmking Descends'
// entryRequirement. The position rows were read from the Lua files' text the same way. A helper that finds a field or
// handler missing returns a text the check then fails on, and each hook runs inside a catch that prints what it threw.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // a battlefield's data in the Lua file's terms: zone, constant, maxPlayers, levelCap (0: none), the levelCap
    // setting (-: none), timeLimit (s), index, area (0: none), the entry and exit NPCs, the key items and their message
    // (- -: no requiredKeyItems; zone:- no message), the requiredItems (-: none), the armouryCrates, the essential
    // groups (';' between groups), grantXP (0: none), experimental, allowTrusts
    static string B8Data(BattlefieldScript s)
    {
        var d = s.Data;
        var k = d.RequiredKeyItems;
        string kis = k == null || k.Items == null
            ? "- -"
            : $"{string.Join("/", k.Items.Select(i => string.Join("+", i.Ids ?? new int[0])))} " +
              $"{(k.Message == null ? s.Data.ZoneId + ":-" : $"{k.Message?.Zone}:{k.Message?.Name}")}";
        string ri = d.RequiredItems?.Items == null || d.RequiredItems.Items.Length == 0
            ? "-"
            : string.Join("/", d.RequiredItems.Items);
        string crates = d.ArmouryCrates == null ? "-" : string.Join(",", d.ArmouryCrates.Select(c => c.Id.ToString()));
        string ess = d.EssentialMobs.Count == 0
            ? "-"
            : string.Join(";", d.EssentialMobs.Select(m => string.Join(",", m)));
        string entries = d.EntryNpcs == null ? "-" : string.Join(",", d.EntryNpcs);
        string exits = d.ExitNpcs == null || d.ExitNpcs.Length == 0 ? "-" : string.Join(",", d.ExitNpcs);
        return $"{d.ZoneId} {s.ConstName} {d.MaxPlayers} {d.LevelCap} {d.LevelCapSetting ?? "-"} {d.TimeLimit} " +
               $"{d.Index} {d.Area} {entries} {exits} {kis} {ri} {crates} {ess} {d.GrantXP} {d.Experimental} " +
               $"{d.AllowTrusts}";
    }

    // the groups in the Lua file's terms (B7Groups' form): allDeath handleAllMonstersDefeated when it does what that
    // does over the same fakes with the battlefield's phase at 0 and at 4, function when it does so at 0 only (Fire in
    // the Sky's own; its arms are checked on their own)
    static string B8Groups(BattlefieldScript s)
    {
        var d = s.Data;
        if (d.Groups.Count == 0) return "-";
        string Calls(BattlefieldGroupCallback cb, double phase)
        {
            try { return B4AllDeathCalls(s, cb, phase, "phase"); }
            catch (Exception e) { return "threw " + e.GetType().Name + ": " + e.Message; }
        }
        string hamd = Calls((q, m) => q.Framework.HandleAllMonstersDefeated(m), 0);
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
            {
                string at0 = Calls(g.AllDeath, 0), at4 = Calls(g.AllDeath, 4);
                parts.Add("allDeath=" + (at0 == hamd && at4 == hamd ? "handleAllMonstersDefeated"
                                         : at0 == hamd && at4 == "|" ? "function" : "?"));
            }
            if (g.Death != null || g.Setup != null || g.RandomDeath != null || g.Stationary != null ||
                g.MobIds != null || g.IsParty)
                parts.Add("other");
            return string.Join(";", parts);
        }));
    }

    // a number as the position rows print it
    static string B8N(double v) => v.ToString(CultureInfo.InvariantCulture);

    // sheep_in_antlions_clothing.lua's antlionPositions, read from its text: per area, eleven x,y,z,rot
    static readonly Dictionary<int, string[]> B8SheepRows = new Dictionary<int, string[]>
    {
        [1] = new[]
        {
            "-516,0,-517,171", "-533,0.2,-460,171", "-552,2.2,-440,171", "-570,-3.6,-464,171", "-589,0.2,-484,171",
            "-527,0.2,-471,171", "-530,0.3,-478,171", "-574,0.6,-478,171", "-560,0,-476,171", "-596,0.2,-478,171",
            "-570,3,-433,171",
        },
        [2] = new[]
        {
            "43,0,40,7", "27,0.2,99,7", "7,2.2,117,7", "-11,-3.4,96,7", "-30,0.2,76,7", "32,0.2,89,7", "29,0.3,82,7",
            "-15,0.6,82,7", "-1,0,84,7", "-37,0.2,82,7", "-11,3,127,7",
        },
        [3] = new[]
        {
            "522,0,528,240", "505,0.2,585,240", "486,2.2,605,240", "468,-3.4,575,240", "449,0.2,555,240",
            "511,0.2,568,240", "508,0.3,561,240", "464,0.6,561,240", "478,0,563,240", "442,0.2,561,240",
            "468,3,606,240",
        },
    };

    // pulling_the_plug.lua's content.positions, read from its text: per area and shield, eight x,y,z
    static readonly Dictionary<(int Area, int Shield), string[]> B8PlugRows = new Dictionary<(int, int), string[]>
    {
        [(1, 1)] = new[]
        {
            "-249.45,60.75,-8.71", "-230.98,60.75,-8.65", "-230.65,60.75,9.29", "-249.31,60.75,10.03",
            "-224.921,60,-0.095", "-255.249,60,0.028", "-240.32,60,-14.79", "-224.921,60,-0.095",
        },
        [(1, 2)] = new[]
        {
            "-240.022,60.75,-9.15", "-230.69,60.75,-0.36", "-239.835,60.75,9.62", "-249.41,60.75,0.078",
            "-240.32,60,-14.79", "-240.32,60,-14.79", "-224.921,60,-0.095", "-255.249,60,0.028",
        },
        [(1, 3)] = new[]
        {
            "-230.98,60.75,-8.65", "-230.65,60.75,9.29", "-249.31,60.75,10.03", "-249.45,60.75,-8.71",
            "-255.249,60,0.028", "-224.921,60,-0.095", "-239.954,60,15.768", "-240.32,60,-14.79",
        },
        [(2, 1)] = new[]
        {
            "-9.45,0.75,-8.71", "10.98,0.75,-8.65", "10.65,0.75,9.29", "-9.31,0.75,10.03", "16.921,0,-0.095",
            "-15.249,0,0.028", "0.32,0,-14.79", "16.921,0,-0.095",
        },
        [(2, 2)] = new[]
        {
            "0.022,0.75,-9.15", "10.69,0.75,-0.36", "1.835,0.75,9.62", "-9.41,0.75,0.078", "0.32,0,-14.79",
            "0.32,0,-14.79", "16.921,0,-0.095", "-15.249,0,0.028",
        },
        [(2, 3)] = new[]
        {
            "10.98,0.75,-8.65", "10.65,0.75,9.29", "-9.31,0.75,10.03", "-9.45,0.75,-8.71", "-15.249,0,0.028",
            "16.921,0,-0.095", "-0.092,0,16.114", "0.32,0,-14.79",
        },
        [(3, 1)] = new[]
        {
            "231.45,-59.75,-8.71", "250.98,-59.75,-8.65", "250.65,-59.75,9.29", "231.31,-59.75,10.03",
            "256.921,-60,-0.095", "225.249,-60,0.028", "240.32,-60,-14.79", "256.921,-60,-0.095",
        },
        [(3, 2)] = new[]
        {
            "240.022,-59.75,-9.15", "250.69,-59.75,-0.36", "241.835,-59.75,9.62", "231.41,-59.75,0.078",
            "240.32,-60,-14.79", "240.32,-60,-14.79", "256.921,-60,-0.095", "225.249,-60,0.028",
        },
        [(3, 3)] = new[]
        {
            "250.98,-59.75,-8.65", "250.65,-59.75,9.29", "231.31,-59.75,10.03", "231.45,-59.75,-8.71",
            "225.249,-60,0.028", "256.921,-60,-0.095", "239.72,-60,16.031", "240.32,-60,-14.79",
        },
    };

    // the file's setupBattlefield over fakes in the given area: utils.permgen answering order (null: 1 to n), the
    // group 2 hunters and Tuchulcha by their ids (TUCHULCHA at 1000), each present unless listed missing; the engine's
    // calls, then each mob's calls
    static string B8Sheep(int area, int[] order, params int[] missing)
    {
        try
        {
            var s = new QC.Battlefields.BoneyardGully.SheepInAntlionsClothing();
            var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, ZoneId = s.Data.ZoneId, Area = area };
            var e = new BattlefieldEngineFake { PermgenResult = order };
            e.ZoneMobIds[$"{s.Data.ZoneId}:TUCHULCHA"] = 1000;
            var mobs = new List<BattlefieldMobFake>();
            for (int id = 1000; id < 1018; id++)
            {
                if (missing.Contains(id)) continue;
                var m = new BattlefieldMobFake { Id = id };
                mobs.Add(m);
                e.MobsById[id] = m;
            }
            var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = e };
            s.SetupBattlefield(q);
            return string.Join(",", e.Calls) + "|" + string.Join(",", bf.Calls) + "|" +
                   string.Join(" ", mobs.Where(m => m.Calls.Count > 0).Select(m => $"{m.Id}:" +
                       string.Join(",", m.Calls)));
        }
        catch (Exception ex)
        {
            return "threw " + ex.GetType().Name + ": " + ex.Message;
        }
    }

    // the calls setupBattlefield should make in the area: the hunters TUCHULCHA + (area - 1) * 6 + 1 to 3 put at
    // antlionPositions[area][order[1 to 3]], Tuchulcha's sand pits order[4 to 6]
    static string B8SheepWant(int area, int[] order, params int[] missing)
    {
        var rows = B8SheepRows[area];
        int baseId = 1000 + (area - 1) * 6;
        var parts = new List<string>();
        var tuch = !missing.Contains(baseId)
            ? $"{baseId}:Mob.SetLocalVar(sand_pit1,{order[3]}),Mob.SetLocalVar(sand_pit2,{order[4]})," +
              $"Mob.SetLocalVar(sand_pit3,{order[5]})"
            : null;
        if (tuch != null) parts.Add(tuch);
        for (int i = 1; i <= 3; i++)
            if (!missing.Contains(baseId + i))
                parts.Add($"{baseId + i}:Mob.SetPos({rows[order[i - 1] - 1]})");
        return $"Permgen(11)||{string.Join(" ", parts)}";
    }

    // the file's onBattlefieldTick over fakes: the area, the moveTimer and position local vars, GetSystemTime, the
    // RandomInt answers, the shields (MEMORY_RECEPTACLE_SHIELD at 2000) alive unless listed dead or missing; the
    // battlefield's and the engine's calls past the base tick's (the same tick on a twin of the fakes, the framework
    // only), then each shield's calls
    static string B8Plug(int area, double moveTimer, double position, uint now, int[] rolls, int[] dead = null,
                         int[] missing = null)
    {
        try
        {
            (BattlefieldContextFake Q, BattlefieldViewFake Bf, BattlefieldEngineFake E, List<BattlefieldMobFake> M)
                Ctx(BattlefieldScript s)
            {
                var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, ZoneId = s.Data.ZoneId, Area = area };
                if (moveTimer != 0) bf.LocalVars["moveTimer"] = moveTimer;
                if (position != 0) bf.LocalVars["position"] = position;
                var e = new BattlefieldEngineFake { SystemTime = now };
                foreach (int r in rolls) e.Rolls.Enqueue(r);
                e.ZoneMobIds[$"{s.Data.ZoneId}:MEMORY_RECEPTACLE_SHIELD"] = 2000;
                var mobs = new List<BattlefieldMobFake>();
                for (int id = 2000; id < 2030; id++)
                {
                    if (missing != null && missing.Contains(id)) continue;
                    var m = new BattlefieldMobFake { Id = id, IsSpawned = true, MaxHP = 100, HP = 100 };
                    if (dead != null && dead.Contains(id)) m.HP = 0;
                    mobs.Add(m);
                    e.MobsById[id] = m;
                }
                return (new BattlefieldContextFake(s) { Battlefield = bf, Engine = e }, bf, e, mobs);
            }
            var plug = new QC.Battlefields.SpireOfVahzl.PullingThePlug();
            var twin = Ctx(plug);
            twin.Q.Framework.OnBattlefieldTick(5);
            var real = Ctx(plug);
            plug.OnBattlefieldTick(real.Q, 5);
            string Past(List<string> all, List<string> prefix) =>
                all.Take(prefix.Count).SequenceEqual(prefix)
                    ? string.Join(",", all.Skip(prefix.Count))
                    : "the base tick's calls first not found: " + string.Join(",", all);
            return Past(real.Bf.Calls, twin.Bf.Calls) + "|" + Past(real.E.Calls, twin.E.Calls) + "|" +
                   string.Join(" ", real.M.Where(m => m.Calls.Count > 0).Select(m => $"{m.Id}:" +
                       string.Join(",", m.Calls)));
        }
        catch (Exception ex)
        {
            return "threw " + ex.GetType().Name + ": " + ex.Message;
        }
    }

    // the calls the tick should make when it moves: the draws (each roll asked as RandomInt(1,8)), the position and
    // the moveTimer now + 30 set, each living shield of the area (2000 + (area - 1) * 10 + 0 to 2) pathed to
    // content.positions[area][i + 1][newPosition]
    static string B8PlugWant(int area, int draws, int newPosition, uint now, params int[] skipped)
    {
        var parts = new List<string>();
        for (int i = 0; i <= 2; i++)
        {
            int id = 2000 + (area - 1) * 10 + i;
            if (skipped.Contains(id)) continue;
            parts.Add($"{id}:Mob.SetLocalVar(wasPathing,1),Mob.SetMobMod(65,0)," +
                      $"Mob.PathTo({B8PlugRows[(area, i + 1)][newPosition - 1]})");
        }
        return $"Battlefield.SetLocalVar(position,{newPosition}),Battlefield.SetLocalVar(moveTimer,{now + 30})|" +
               string.Join(",", Enumerable.Repeat("RandomInt(1,8)", draws)) + "|" + string.Join(" ", parts);
    }

    // healCharacter through the file's battlefieldEntry, as Q3b's check of Storms of Fate's: a char alive or dead,
    // with a pet or not; the char's calls, then the pet's
    static string B8Heal(BattlefieldScript s, bool alive, bool withPet)
    {
        try
        {
            var (q, p) = C3Q1Ctx(s, "x");
            p.IsAlive = alive;
            p.MaxHP = 1500;
            p.MaxMP = 700;
            var pet = new BattlefieldMobFake { Id = 5, MaxHP = 900, MaxMP = 300 };
            if (withPet) p.PetMob = pet;
            s.BattlefieldEntry(q);
            return string.Join(",", p.Calls) + "|" + string.Join(",", pet.Calls);
        }
        catch (Exception e)
        {
            return "threw " + e.GetType().Name + ": " + e.Message;
        }
    }

    static void RunC3BfstandB8()
    {
        var cases = new (BattlefieldScript S, string File, string Data, string Groups, string Loot, string Labels)[]
        {
            (new QC.Battlefields.BoneyardGully.LikeTheWind(),
             "scripts/battlefields/Boneyard_Gully/like_the_wind",
             "8 LIKE_THE_WIND 18 75 - 900 1 0 _081 _082,_084,_086 678 8:- - - Race_Runner 2000 True False",
             "-",
             "0:1400,1763:3100,1769:2400,1764:3100 | 0:9750,1842:250 | 0:3800,17946:1380,18358:1720,16976:1380," +
             "4990:1720 | 0:3800,17946:1380,18358:1720,16976:1380,4990:1720",
             "|essentialMobs:1,requiredKeyItems,loot,exit:_082,exit:_084,exit:_086"),
            (new QC.Battlefields.BoneyardGully.SheepInAntlionsClothing(),
             "scripts/battlefields/Boneyard_Gully/sheep_in_antlions_clothing",
             "8 SHEEP_IN_ANTLIONS_CLOTHING 18 75 - 900 2 0 _081 _082,_084,_086 678 8:- - TUCHULCHA+4,TUCHULCHA+10," +
             "TUCHULCHA+16 - 2500 False False",
             "ids=TUCHULCHA/TUCHULCHA~6/TUCHULCHA~12;superlink=-;superlinkGroup=-;spawned=-;" +
             "allDeath=handleAllMonstersDefeated | ids=TUCHULCHA~1+TUCHULCHA~2+TUCHULCHA~3/TUCHULCHA~7+TUCHULCHA~8+" +
             "TUCHULCHA~9/TUCHULCHA~13+TUCHULCHA~14+TUCHULCHA~15;superlink=-;superlinkGroup=-;spawned=-",
             "0:9750,1842:250 | 0:1500,1769:2500,1764:2500,1763:3500 | 0:7500,17829:500,17945:500,17467:500," +
             "13690:500,13109:500x2",
             "SetupBattlefield|hook:SetupBattlefield,group:1:allDeath,requiredKeyItems,loot,exit:_082,exit:_084," +
             "exit:_086"),
            (new QC.Battlefields.BoneyardGully.ShellWeDance(),
             "scripts/battlefields/Boneyard_Gully/shell_we_dance",
             "8 SHELL_WE_DANCE 18 75 - 1800 3 0 _081 _082,_084,_086 678 8:- - PARATA+8,PARATA+17,PARATA+26 - 3000 " +
             "False False",
             "ids=PARATA+PARATA~1/PARATA~9+PARATA~10/PARATA~18+PARATA~19;superlink=-;superlinkGroup=1;spawned=-;" +
             "allDeath=handleAllMonstersDefeated | ids=PARATA~2+PARATA~3+PARATA~4+PARATA~5+PARATA~6+PARATA~7/" +
             "PARATA~11+PARATA~12+PARATA~13+PARATA~14+PARATA~15+PARATA~16/PARATA~20+PARATA~21+PARATA~22+PARATA~23+" +
             "PARATA~24+PARATA~25;superlink=-;superlinkGroup=1;spawned=false",
             "1762:3750,1767:3750,1771:2500 | 0:9750,1842:250 | 0:2750,18099:1500,17365:1500,18015:1500,4990:2750x2",
             "|group:1:allDeath,requiredKeyItems,loot,exit:_082,exit:_084,exit:_086"),
            (new QC.Battlefields.MonarchLinn.BelovedOfTheAtlantes(),
             "scripts/battlefields/Monarch_Linn/beloved_of_the_atlantes",
             "31 BELOVED_OF_THE_ATLANTES 18 50 - 1800 5 0 SD_Entrance SD_BCNM_Exit_1,SD_BCNM_Exit_2,SD_BCNM_Exit_3 " +
             "674 31:TORN_FROM_YOUR_HANDS - - - 2500 False False",
             "mobs=Watch_Hippogryph;superlink=-;superlinkGroup=1;spawned=-;allDeath=handleAllMonstersDefeated | " +
             "mobs=Guard_Hippogryph;superlink=-;superlinkGroup=1;spawned=false",
             "678:10000x4 | 0:9750,1842:250 | 0:6000,17133:1000,16965:1000,18411:1000,17468:1000 | 0:3000,14682:1000," +
             "14684:1000,14683:1000,14685:1000,14687:1000,13551:1000,14686:1000",
             "|group:1:allDeath,requiredKeyItems,loot,exit:SD_BCNM_Exit_1,exit:SD_BCNM_Exit_2,exit:SD_BCNM_Exit_3"),
            (new QC.Battlefields.MonarchLinn.BugardInTheClouds(),
             "scripts/battlefields/Monarch_Linn/bugard_in_the_clouds",
             "31 BUGARD_IN_THE_CLOUDS 18 50 - 900 4 0 SD_Entrance SD_BCNM_Exit_1,SD_BCNM_Exit_2,SD_BCNM_Exit_3 674 " +
             "31:TORN_FROM_YOUR_HANDS - - - 2500 False False",
             "mobs=Hotupuku;superlink=-;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated",
             "0:9750,1842:250 | 678:10000x2 | 0:7000,17133:1000,16965:1000,18411:1000 | 0:6000,14682:1000,14684:1000," +
             "14683:1000,14685:1000",
             "|group:1:allDeath,requiredKeyItems,loot,exit:SD_BCNM_Exit_1,exit:SD_BCNM_Exit_2,exit:SD_BCNM_Exit_3"),
            (new QC.Battlefields.MonarchLinn.FireInTheSky(),
             "scripts/battlefields/Monarch_Linn/fire_in_the_sky",
             "31 FIRE_IN_THE_SKY 18 40 - 900 2 0 SD_Entrance SD_BCNM_Exit_1,SD_BCNM_Exit_2,SD_BCNM_Exit_3 674 " +
             "31:TORN_FROM_YOUR_HANDS - - - 2500 False False",
             "mobs=Razon;superlink=-;superlinkGroup=-;spawned=-;allDeath=function",
             "0:9750,1842:250 | 0:5000,17215:2500,16078:2500 | 0:3500,13550:2000,14675:1500,13549:3000",
             "|group:1:allDeath,requiredKeyItems,loot,exit:SD_BCNM_Exit_1,exit:SD_BCNM_Exit_2,exit:SD_BCNM_Exit_3"),
            (new QC.Battlefields.RiverneSiteA01.OuryuCometh(),
             "scripts/battlefields/Riverne_Site_A01/ouryu_cometh",
             "30 OURYU_COMETH 18 0 MAX_LEVEL 3600 0 1 Unstable_Displacement Spatial_Displacement_BC - - 1842 - - 0 " +
             "False False",
             "mobs=Ouryu;superlink=-;superlinkGroup=-;spawned=- | mobs=Water_Elemental,Earth_Elemental,Ziryu;" +
             "superlink=-;superlinkGroup=-;spawned=false",
             "-",
             "BattlefieldEntry|hook:BattlefieldEntry,exit:Spatial_Displacement_BC"),
            (new QC.Battlefields.RiverneSiteB01.WyrmkingDescends(),
             "scripts/battlefields/Riverne_Site_B01/wyrmking_descends",
             "29 WYRMKING_DESCENDS 18 0 MAX_LEVEL 3600 1 1 Unstable_Displacement SD_BCNM_Exit - - 2108 - - 0 False " +
             "False",
             "mobs=Bahamut_bv2;superlink=-;superlinkGroup=1;spawned=-;allDeath=handleAllMonstersDefeated | " +
             "mobs=Ouryu_bv2;superlink=-;superlinkGroup=1;spawned=false | mobs=Tiamat_bv2;superlink=-;" +
             "superlinkGroup=1;spawned=false | mobs=Jormungand_bv2;superlink=-;superlinkGroup=1;spawned=false | " +
             "mobs=Vrtra_bv2;superlink=-;superlinkGroup=1;spawned=false | mobs=Ziryu;superlink=-;superlinkGroup=-;" +
             "spawned=false | mobs=Water_Elemental;superlink=-;superlinkGroup=-;spawned=false | mobs=Earth_Elemental;" +
             "superlink=-;superlinkGroup=-;spawned=false | mobs=Pey;superlink=-;superlinkGroup=1;spawned=false | " +
             "mobs=Iruci;superlink=-;superlinkGroup=1;spawned=false | mobs=Airi;superlink=-;superlinkGroup=1;" +
             "spawned=false",
             "-",
             "BattlefieldEntry,EntryRequirement|hook:BattlefieldEntry,hook:EntryRequirement,group:1:allDeath," +
             "exit:SD_BCNM_Exit"),
            (new QC.Battlefields.SpireOfDem.YouAreWhatYouEat(),
             "scripts/battlefields/Spire_of_Dem/you_are_what_you_eat",
             "19 YOU_ARE_WHAT_YOU_EAT 18 30 - 1800 1 0 _0j0 _0j1,_0j2,_0j3 671 19:FADES_INTO_NOTHINGNESS - - - 3000 " +
             "False False",
             "mobs=Ingester;superlink=-;superlinkGroup=1;spawned=-;allDeath=handleAllMonstersDefeated | " +
             "mobs=Neoingester,Neogorger,Neosatiator,Wanderer_enm;superlink=-;superlinkGroup=1;spawned=false",
             "0:200,5286:100,5287:100,5288:100,5289:100,5290:100,5291:100,5292:100,5293:100x3 | 0:500,1800:100," +
             "1803:100,1805:100,1808:100,1811:100",
             "|group:1:allDeath,requiredKeyItems,loot,exit:_0j1,exit:_0j2,exit:_0j3"),
            (new QC.Battlefields.SpireOfHolla.Simulant(),
             "scripts/battlefields/Spire_of_Holla/simulant",
             "17 SIMULANT 18 30 - 1800 1 0 _0h0 _0h1,_0h2,_0h3 670 17:FADES_INTO_NOTHINGNESS - COGITATOR+4,COGITATOR+" +
             "9,COGITATOR+14 - 3000 False False",
             "ids=COGITATOR/COGITATOR~5/COGITATOR~10;superlink=-;superlinkGroup=1;spawned=-;" +
             "allDeath=handleAllMonstersDefeated | ids=COGITATOR~1+COGITATOR~2+COGITATOR~3/COGITATOR~6+COGITATOR~7+" +
             "COGITATOR~8/COGITATOR~11+COGITATOR~12+COGITATOR~13;superlink=-;superlinkGroup=1;spawned=false",
             "0:200,5286:100,5287:100,5288:100,5289:100,5290:100,5291:100,5292:100,5293:100x3 | 0:500,1798:100," +
             "1799:100,1802:100,1807:100,1810:100",
             "|group:1:allDeath,requiredKeyItems,loot,exit:_0h1,exit:_0h2,exit:_0h3"),
            (new QC.Battlefields.SpireOfMea.PlayingHost(),
             "scripts/battlefields/Spire_of_Mea/playing_host",
             "21 PLAYING_HOST 18 30 - 1800 1 0 _0l0 _0l1,_0l2,_0l3 672 21:FADES_INTO_NOTHINGNESS - ENVIER+4,ENVIER+9," +
             "ENVIER+14 - 3000 False False",
             "ids=ENVIER/ENVIER~5/ENVIER~10;superlink=-;superlinkGroup=1;spawned=-;" +
             "allDeath=handleAllMonstersDefeated | ids=ENVIER~1+ENVIER~2+ENVIER~3/ENVIER~6+ENVIER~7+ENVIER~8/" +
             "ENVIER~11+ENVIER~12+ENVIER~13;superlink=-;superlinkGroup=1;spawned=false",
             "0:200,5286:100,5287:100,5288:100,5289:100,5290:100,5291:100,5292:100,5293:100x3 | 0:500,1801:100," +
             "1804:100,1806:100,1809:100,1812:100",
             "|group:1:allDeath,requiredKeyItems,loot,exit:_0l1,exit:_0l2,exit:_0l3"),
            (new QC.Battlefields.SpireOfVahzl.PullingThePlug(),
             "scripts/battlefields/Spire_of_Vahzl/pulling_the_plug",
             "23 PULLING_THE_PLUG 18 50 - 1800 1 0 _0n0 _0n1,_0n2,_0n3 673 23:FADES_INTO_NOTHINGNESS - " +
             "MEMORY_RECEPTACLE_RED+9,MEMORY_RECEPTACLE_RED+19,MEMORY_RECEPTACLE_RED+29 - 3000 False False",
             "mobs=Memory_Receptacle_Red;superlink=-;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated | " +
             "mobs=Memory_Receptacle_Shield,Contemplator,Ingurgitator,Repiner,Neoingurgitator;superlink=-;" +
             "superlinkGroup=-;spawned=false",
             "5287:1250,5286:1250,5288:1250,5293:1250,5289:1250,5292:1250,5291:1250,5290:1250 | 1794:3334,1793:3333," +
             "1795:3333 | 1796:5000,1797:5000 | 0:7000,1790:1500,1792:1000,1791:500",
             "OnBattlefieldTick|hook:OnBattlefieldTick,group:1:allDeath,requiredKeyItems,loot,exit:_0n1,exit:_0n2," +
             "exit:_0n3"),
        };
        foreach (var (s, file, data, groups, loot, labels) in cases)
        {
            string key = s.Key;
            Check($"c3 B8: {key}: validates clean, its key and LegacyPath",
                  $"|battlefield.{s.ConstName.ToLowerInvariant()}|{file}",
                  string.Join("; ", BattlefieldScriptValidator.Validate(s)) + $"|{key}|{s.LegacyPath}");
            Check($"c3 B8: {key}: the data against {file}.lua's text", data, B8Data(s));
            var d = s.Data;
            var k = d.RequiredKeyItems;
            var r = d.RequiredItems;
            // the files set only the fields of the data row (b8lua.py refuses a file that sets more); content.positions
            // is Pulling the Plug's one proxy field (checked below)
            int proxies = s is QC.Battlefields.SpireOfVahzl.PullingThePlug ? 1 : 0;
            Check($"c3 B8: {key}: the fields the file leaves out are Battlefield:new's defaults",
                  $"0 False True True 5 False False - - 0 0 {proxies} 0 0 0 False False False False - - - False True " +
                  "True",
                  $"{d.Title} {d.GrantXPLockout} {d.HasWipeGrace} {d.ShowTimer} {d.DelayToExit} {d.IsMission} " +
                  $"{d.CleanupDebuffs} {(d.LossEventParams == null ? "-" : "set")} " +
                  $"{(d.AllowedAreas == null ? "-" : "set")} {d.CsParam7 + d.CsParam8} {d.Paths.Count} " +
                  $"{d.ProxyFields.Count} {d.OnEventUpdate.Count} {d.OnEventFinish.Count} {d.Callbacks.Count} " +
                  $"{k != null && k.OnlyInitiator} {k != null && k.Keep} {k?.MessageArgs != null} " +
                  $"{k?.DeleteMessage != null} {(r?.WearMessage == null ? "-" : "set")} " +
                  $"{(r?.WornMessage == null ? "-" : "set")} {(r?.WornMessageArgs == null ? "-" : "set")} " +
                  $"{r != null && r.Keep} {d.CanLoseExp} {d.AllowSubjob}");
            Check($"c3 B8: {key}: the groups against the file's content.groups", groups, B8Groups(s));
            Check($"c3 B8: {key}: the loot against the file's content.loot (ids through scripts/enum/item.lua, the " +
                  "named weights through xi.loot.weight)", loot, d.Loot.Count == 0 ? "-" : C2BLoot(d));
            Check($"c3 B8: {key}: the hooks it overrides; its coverage labels", labels,
                  $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
                  string.Join(",", s.CoverageLabels()));
            if (k == null) continue;

            // the key items: checkRequirements as the registrant with and without the key item, as another member
            // without and with it: each member's (no onlyInitiator)
            var kis = k.Items;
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
            Check($"c3 B8: {key}: checkRequirements: the registrant with the key item: true, without: false; another " +
                  "member without it: false (each member's), with it: true",
                  "True False False True",
                  $"{Req(true, true)} {Req(true, false)} {Req(false, false)} {Req(false, true)}");
        }

        RunC3BfstandB8Sheep();
        RunC3BfstandB8Fire();
        RunC3BfstandB8Plug();
        RunC3BfstandB8Riverne();
    }

    // Sheep in Antlion's Clothing's setupBattlefield
    static void RunC3BfstandB8Sheep()
    {
        int[] mixed = { 5, 9, 2, 7, 11, 1, 3, 4, 6, 8, 10 };
        int[] reversed = Enumerable.Range(1, 11).Reverse().ToArray();
        int[] fourth = { 4, 6, 7, 8, 1, 3, 2, 5, 9, 10, 11 };
        int[] eighth = { 8, 1, 3, 2, 4, 5, 6, 7, 9, 10, 11 };
        for (int area = 1; area <= 3; area++)
        {
            Check($"c3 B8: sheep: setupBattlefield in area {area}: the three hunters at antlionPositions[{area}] of " +
                  "permgen's first three, Tuchulcha's sand pits its next three",
                  B8SheepWant(area, mixed), B8Sheep(area, mixed));
            Check($"c3 B8: sheep: setupBattlefield in area {area}, permgen reversed",
                  B8SheepWant(area, reversed), B8Sheep(area, reversed));
            // with the two orders below, every one of the area's eleven rows puts a hunter somewhere
            Check($"c3 B8: sheep: setupBattlefield in area {area}, permgen 4, 6, 7 first",
                  B8SheepWant(area, fourth), B8Sheep(area, fourth));
            Check($"c3 B8: sheep: setupBattlefield in area {area}, permgen 8, 1, 3 first",
                  B8SheepWant(area, eighth), B8Sheep(area, eighth));
        }
        Check("c3 B8: sheep: setupBattlefield in area 1, permgen in order (1 to 11)",
              B8SheepWant(1, Enumerable.Range(1, 11).ToArray()), B8Sheep(1, null));
        Check("c3 B8: sheep: setupBattlefield in area 4 (antlionPositions[4] nil): nothing, not even the permgen",
              "||", B8Sheep(4, mixed));
        Check("c3 B8: sheep: setupBattlefield in area 0: nothing", "||", B8Sheep(0, mixed));
        Check("c3 B8: sheep: area 2 with its second hunter missing (GetMobByID nil): the other two set, the pits",
              B8SheepWant(2, mixed, 1008), B8Sheep(2, mixed, 1008));
        Check("c3 B8: sheep: area 3 with Tuchulcha missing: the hunters set, no sand pits",
              B8SheepWant(3, mixed, 1012), B8Sheep(3, mixed, 1012));
        Check("c3 B8: sheep: area 1 with the first hunter missing",
              B8SheepWant(1, mixed, 1001), B8Sheep(1, mixed, 1001));
        Check("c3 B8: sheep: area 1 with the third hunter missing",
              B8SheepWant(1, mixed, 1003), B8Sheep(1, mixed, 1003));
    }

    // Fire in the Sky's allDeath: handleAllMonstersDefeated while the battlefield's phase is below 4
    static void RunC3BfstandB8Fire()
    {
        var s = new QC.Battlefields.MonarchLinn.FireInTheSky();
        var cb = s.Data.Groups.Count > 0 ? s.Data.Groups[0].AllDeath : null;
        string At(double phase)
        {
            if (cb == null) return "no allDeath";
            try { return B4AllDeathCalls(s, cb, phase, "phase"); }
            catch (Exception e) { return "threw " + e.GetType().Name; }
        }
        string hamd = B4AllDeathCalls(s, (q, m) => q.Framework.HandleAllMonstersDefeated(m));
        Check("c3 B8: fire in the sky: allDeath at phase 0, 1, 3: handleAllMonstersDefeated (the crate); at 4 and 5: " +
              "nothing",
              $"{hamd} {hamd} {hamd} | |", $"{At(0)} {At(1)} {At(3)} {At(4)} {At(5)}");
        Check("c3 B8: fire in the sky: handleAllMonstersDefeated puts the fakes' crate in (the sides differ)",
              "True True", $"{hamd.Contains("InsertEntity")} {hamd.Contains("ShowCrate(77)")}");
    }

    // Pulling the Plug's onBattlefieldTick and content.positions
    static void RunC3BfstandB8Plug()
    {
        var s = new QC.Battlefields.SpireOfVahzl.PullingThePlug();
        const uint now = 5000;
        Check("c3 B8: plug: tick with no moveTimer (0): nothing past the base tick",
              "||", B8Plug(1, 0, 0, now, new[] { 3 }));
        Check("c3 B8: plug: tick with the moveTimer 1 s ahead: nothing",
              "||", B8Plug(1, now + 1, 2, now, new[] { 3 }));
        Check("c3 B8: plug: tick with the moveTimer reached exactly: the shields moved to the drawn position",
              B8PlugWant(1, 1, 3, now), B8Plug(1, now, 2, now, new[] { 3 }));
        Check("c3 B8: plug: tick with the moveTimer passed",
              B8PlugWant(1, 1, 3, now), B8Plug(1, now - 10, 2, now, new[] { 3 }));
        Check("c3 B8: plug: the moveTimer at 1, GetSystemTime 0: not reached (the second part alone)",
              "||", B8Plug(1, 1, 2, 0, new[] { 3 }));
        Check("c3 B8: plug: the moveTimer at 1 (the least set value), long reached: the shields moved",
              B8PlugWant(1, 1, 3, now), B8Plug(1, 1, 2, now, new[] { 3 }));
        Check("c3 B8: plug: the draw repeats the last position twice: drawn again until new",
              B8PlugWant(1, 3, 5, now), B8Plug(1, now, 2, now, new[] { 2, 2, 5 }));
        Check("c3 B8: plug: no last position (0): the first draw kept",
              B8PlugWant(1, 1, 1, now), B8Plug(1, now, 0, now, new[] { 1 }));
        for (int area = 1; area <= 3; area++)
            for (int pos = 1; pos <= 8; pos++)
                Check($"c3 B8: plug: area {area}, position {pos}: each shield pathed to its point",
                      B8PlugWant(area, 1, pos, now), B8Plug(area, now, pos == 1 ? 2 : 1, now, new[] { pos }));
        Check("c3 B8: plug: area 2 with its second shield dead: it is skipped",
              B8PlugWant(2, 1, 4, now, 2011), B8Plug(2, now, 1, now, new[] { 4 }, dead: new[] { 2011 }));
        Check("c3 B8: plug: area 3 with its first shield missing (GetMobByID nil): it is skipped",
              B8PlugWant(3, 1, 6, now, 2020), B8Plug(3, now, 1, now, new[] { 6 }, missing: new[] { 2020 }));
        Check("c3 B8: plug: area 1 with its third shield dead",
              B8PlugWant(1, 1, 7, now, 2002), B8Plug(1, now, 1, now, new[] { 7 }, dead: new[] { 2002 }));

        // content.positions: every area, shield and point against the file's table
        string Positions()
        {
            if (!s.Data.ProxyFields.TryGetValue("positions", out var v) || v is not object[] areas)
                return "no positions field";
            var rows = new List<string>();
            for (int a = 0; a < areas.Length; a++)
            {
                if (areas[a] is not object[] shields) return $"area {a + 1} not a table";
                for (int i = 0; i < shields.Length; i++)
                {
                    if (shields[i] is not object[] points) return $"area {a + 1} shield {i + 1} not a table";
                    rows.Add($"{a + 1} {i + 1} " + string.Join(" ", points.Select(p =>
                        p is Dictionary<string, object> t && t.Count == 3 && t.ContainsKey("x") && t.ContainsKey("y") &&
                        t.ContainsKey("z")
                            ? $"{B8N((double)t["x"])},{B8N((double)t["y"])},{B8N((double)t["z"])}"
                            : "?")));
                }
            }
            return string.Join("; ", rows);
        }
        Check("c3 B8: plug: content.positions (the proxy field) is the file's table, point by point",
              string.Join("; ", B8PlugRows.OrderBy(r => r.Key).Select(r =>
                  $"{r.Key.Area} {r.Key.Shield} {string.Join(" ", r.Value)}")),
              Positions());
    }

    // Ouryu Cometh's and The Wyrmking Descends' battlefieldEntry, and The Wyrmking Descends' entryRequirement
    static void RunC3BfstandB8Riverne()
    {
        foreach (BattlefieldScript s in new BattlefieldScript[]
        {
            new QC.Battlefields.RiverneSiteA01.OuryuCometh(), new QC.Battlefields.RiverneSiteB01.WyrmkingDescends(),
        })
        {
            Check($"c3 B8: {s.Key}: battlefieldEntry heals a living char: HP to its max, MP to its max, TP to 0",
                  "Player.SetHP(1500),Player.SetMP(700),Player.SetTP(0)|", B8Heal(s, true, false));
            Check($"c3 B8: {s.Key}: battlefieldEntry heals the pet of a living char the same way (its own maxima)",
                  "Player.SetHP(1500),Player.SetMP(700),Player.SetTP(0)|Mob.SetHP(900),Mob.SetMP(300),Mob.SetTP(0)",
                  B8Heal(s, true, true));
            Check($"c3 B8: {s.Key}: battlefieldEntry heals a dead char and its pet not at all",
                  "|", B8Heal(s, false, true));
        }

        var w = new QC.Battlefields.RiverneSiteB01.WyrmkingDescends();
        string Req(bool registrant, string quest)
        {
            try
            {
                var (q, p) = C3Q1Ctx(w, "Unstable_Displacement");
                if (quest == "completed") p.CompletedQuests.Add($"{QuestLog.Jeuno}/STORMS_OF_FATE");
                if (quest == "accepted") p.QuestStatuses[$"{QuestLog.Jeuno}/STORMS_OF_FATE"] = QuestStatus.Accepted;
                if (quest == "other") p.CompletedQuests.Add($"{QuestLog.Jeuno}/SHADOWS_OF_THE_DEPARTED");
                return w.EntryRequirement(q, registrant).ToString();
            }
            catch (Exception e)
            {
                return "threw " + e.GetType().Name;
            }
        }
        Check("c3 B8: wyrmking: entryRequirement: Storms of Fate completed: true as the registrant and as another; " +
              "accepted, none, or another Jeuno quest completed: false",
              "True True False False False False",
              $"{Req(true, "completed")} {Req(false, "completed")} {Req(true, "accepted")} {Req(false, "accepted")} " +
              $"{Req(true, "none")} {Req(true, "other")}");
    }
}
