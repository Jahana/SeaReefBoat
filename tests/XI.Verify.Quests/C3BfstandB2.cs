// XI.Verify.Quests -- quest rework C3, branch B2 (Standalone): the thirteen orb fights of Balga's Dais. The data of
// each against its Lua file's (the expected rows below were read from each file's text at the Lua commit by a script,
// gen_checks.py over b2lua.py, with the items resolved through scripts/enum/item.lua, not from the port: the port's
// items go through Ids/Item.g.cs), Battlefield:new's defaults for the fields no file sets, the groups (each allDeath
// against the framework's handleAllMonstersDefeated over the same fakes), the loot, the coverage labels, and the two
// functions of their own: Royale Ramble's handleDeath (each of the six cardians alone keeping the fight on, the
// area's offset, the ids around the six) and Treasure and Tribulations' handleCrateDefeated (the crate shown and its
// listener added, no insertEntity; no crate, nothing).
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // a battlefield's data in the Lua file's terms: zone, constant, maxPlayers, levelCap (0: none), timeLimit (s),
    // index, entryNpc, exitNpc, the orb and its wear and worn texts, the armouryCrates, the essential mobs
    static string B2Data(BattlefieldScript s)
    {
        var d = s.Data;
        var r = d.RequiredItems;
        string crates = d.ArmouryCrates == null ? "-" : string.Join(",", d.ArmouryCrates.Select(c => c.Id.ToString()));
        string ess = d.EssentialMobs.Count == 0
            ? "-" : string.Join(";", d.EssentialMobs.Select(m => string.Join(",", m)));
        return $"{d.ZoneId} {s.ConstName} {d.MaxPlayers} {d.LevelCap} {d.TimeLimit} {d.Index} " +
               $"{string.Join(",", d.EntryNpcs)} {string.Join(",", d.ExitNpcs)} {string.Join(",", r.Items)} " +
               $"{r.WearMessage?.Zone}:{r.WearMessage?.Name} {r.WornMessage?.Zone}:{r.WornMessage?.Name} " +
               $"{crates} {ess}";
    }

    // what an allDeath does over fakes (a crate at 77, the battlefield's own crate 0): the battlefield's and the
    // engine's calls
    static string B2AllDeathCalls(BattlefieldScript s, BattlefieldGroupCallback cb)
    {
        var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, ArmouryCrate = 77 };
        var engine = new BattlefieldEngineFake();
        engine.Npcs[77] = new BattlefieldNpcFake { Id = 77, TargId = 7 };
        var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine };
        string threw = "";
        try
        {
            cb(q, new BattlefieldMobFake { Id = 1 });
        }
        catch (Exception e)
        {
            threw = $"threw {e.GetType().Name}: ";
        }
        return threw + string.Join(",", bf.Calls) + "|" + string.Join(",", engine.Calls);
    }

    // the groups in the Lua file's terms: mobs or ids (per area, '+' between ids, '~' before an offset),
    // superlink (true, else -: the engine reads false and nil alike), superlinkGroup, spawned, and each callback:
    // allDeath when it does what handleAllMonstersDefeated does, death by its function's name
    static string B2Groups(BattlefieldScript s)
    {
        var d = s.Data;
        if (d.Groups.Count == 0) return "-";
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
                parts.Add("allDeath=" + (B2AllDeathCalls(s, g.AllDeath) ==
                                         B2AllDeathCalls(s, (q, m) => q.Framework.HandleAllMonstersDefeated(m))
                    ? "handleAllMonstersDefeated" : "?"));
            if (g.Death != null)
                parts.Add("death=" + char.ToLowerInvariant(g.Death.Method.Name[0]) + g.Death.Method.Name.Substring(1));
            if (g.Setup != null || g.RandomDeath != null || g.Stationary != null || g.MobIds != null || g.IsParty)
                parts.Add("other");
            return string.Join(";", parts);
        }));
    }

    // a group's death run over fakes: "" when it ran, else what kept it from running (no death function, or what
    // it threw), so a check prints [FAIL] instead of the run crashing
    static string B2Death(IBattlefieldContext q, BattlefieldGroup g)
    {
        if (g.Death == null) return "no death: ";
        try
        {
            g.Death(q, new BattlefieldMobFake { Id = 1 }, 1);
            return "";
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}: ";
        }
    }

    // Royale Ramble's handleDeath over fakes: KING_OF_CUPS at 1000, the given ids alive (the rest of 999..1014 dead),
    // 1003 left out of the zone when missing; what the battlefield and the engine did (empty: the fight goes on)
    static string B2RoyaleDeath(int area, int[] alive, bool missing = false)
    {
        var s = new QC.Battlefields.BalgasDais.RoyaleRamble();
        var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, Area = area, ArmouryCrate = 77 };
        var engine = new BattlefieldEngineFake();
        engine.ZoneMobIds[$"{QC.Zone.BalgasDais}:{QC.Mob.BalgasDais.KING_OF_CUPS}"] = 1000;
        engine.Npcs[77] = new BattlefieldNpcFake { Id = 77, TargId = 7 };
        for (int id = 999; id <= 1014; id++)
            if (!(missing && id == 1003))
                engine.MobsById[id] = new BattlefieldMobFake { Id = id, IsAlive = alive.Contains(id) };
        var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine };
        string first = B2Death(q, s.Data.Groups[0]) + string.Join(",", bf.Calls) + "|" +
                       string.Join(",", engine.Calls);
        // the second group's death is the same function
        bf.Calls.Clear();
        engine.Calls.Clear();
        string second = B2Death(q, s.Data.Groups[1]) + string.Join(",", bf.Calls) + "|" +
                        string.Join(",", engine.Calls);
        return first == second ? first : first + " / " + second;
    }

    // Treasure and Tribulations' handleCrateDefeated over fakes: the battlefield's crate id, and whether the zone has
    // that NPC
    static string B2CrateDefeated(int crate, bool exists)
    {
        var s = new QC.Battlefields.BalgasDais.TreasureAndTribulations();
        var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, ArmouryCrate = crate };
        var engine = new BattlefieldEngineFake();
        if (exists) engine.Npcs[crate] = new BattlefieldNpcFake { Id = crate, TargId = 9 };
        var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine };
        return B2Death(q, s.Data.Groups[0]) + string.Join(",", bf.Calls) + "|" + string.Join(",", engine.Calls);
    }

    // the C# framework's onEntryTrade over the given contents of the zone, in order: the orb traded by a lone
    // registrant, worn the given uses of 1; the action, each content's reached labels, the special messages
    static string B2Trade(BattlefieldScript s, int worn, params BattlefieldScript[] zone)
    {
        int item = s.Data.RequiredItems.Items[0];
        var (q, p) = C3Q1Ctx(s, s.Data.EntryNpcs[0]);
        p.MainLevel = 75;
        var trade = new BattlefieldPlayerFake();
        trade.TradeItems[item] = 1;
        q.Trade = trade;
        var e = (BattlefieldEngineFake)q.Engine;
        e.Texts[$"{s.Data.ZoneId}:ORB_IS_CRACKED"] = 300;
        var contents = (zone.Length == 0 ? new[] { s } : zone)
            .Select(c => new BattlefieldContentFake(c) { WornMessage = e.Text(c.Data.ZoneId, "ORB_IS_CRACKED") })
            .ToList();
        e.ByZone[s.Data.ZoneId] = contents.Cast<IBattlefieldContent>().ToList();
        e.Uses[item] = 1;
        p.WornUsesByItem[item] = worn;
        var action = BattlefieldFramework.OnEntryTrade(q);
        var said = p.Calls.Where(c => c.StartsWith("Player.MessageSpecial", StringComparison.Ordinal));
        string reached = zone.Length == 0
            ? string.Join(",", contents[0].ReachedLabels)
            : string.Join(" ", contents.Select((c, i) =>
                $"{zone[i].Key}:{(c.ReachedLabels.Count == 0 ? "-" : string.Join(",", c.ReachedLabels))}"));
        return $"{(action == null ? "none" : action.ToString())} {reached} {string.Join(",", said)}".TrimEnd();
    }

    // the C# framework's onEntryTrade on the content alone in its zone: the orb worn (1 of its 1 use): ORB_IS_CRACKED
    // with the item, no menu (requiredItems:worn); not worn: the menu with the content's index bit
    static void RunC3B2Worn(BattlefieldScript s)
    {
        int item = s.Data.RequiredItems.Items[0];
        Check($"c3 B2: {s.Key}: the C# framework's onEntryTrade alone in the zone: the orb worn: ORB_IS_CRACKED with " +
              "0, 0, 0, the item (one use: battlefield.lua's last arm), no menu (requiredItems:worn); not worn: the " +
              "menu (the content's index bit)",
              $"none requiredItems:worn Player.MessageSpecial(300,0,0,0,{item})|" +
              $"event(32000,0,0,0,{1 << s.Data.Index},0,0,0,0)",
              $"{B2Trade(s, 1)}|{B2Trade(s, 0)}");
    }

    static string B2WornPair(BattlefieldScript first, BattlefieldScript second)
    {
        string got = B2Trade(second, 1, first, second);
        int item = second.Data.RequiredItems.Items[0];
        string tail = $" Player.MessageSpecial(300,0,0,0,{item})";
        return got.EndsWith(tail, StringComparison.Ordinal) ? got.Substring(0, got.Length - tail.Length) : got;
    }

    static void RunC3BfstandB2()
    {
        Console.WriteLine("\n== c3 B2: Balga's Dais, the thirteen orb fights ==");
        var cases = new (BattlefieldScript S, string File, string Data, string Groups, string Loot, string Labels)[]
        {
            (new QC.Battlefields.BalgasDais.CharmingTrio(), "scripts/battlefields/Balgas_Dais/charming_trio",
             $"{QC.Zone.BalgasDais} CHARMING_TRIO 3 20 900 9 BC_Entrance Burning_Circle 1551 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - Prune,Pepper,Phoedme",
             "-",
             "65535:10000:1500 | 749:2000,825:500,827:500,824:500,826:500,17820:750,17786:750,17202:750,18209:750," +
             "18171:750,18170:750,17271:750,17462:750,17571:750,17692:750x2 | 924:10000 | 0:4000,924:2000," +
             "915:2000,930:2000 | 4112:3500,4113:3500,4898:2500,4853:500 | 1603:10000 | 0:9500,1601:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.CreepingDoom(), "scripts/battlefields/Balgas_Dais/creeping_doom",
             $"{QC.Zone.BalgasDais} CREEPING_DOOM 3 30 900 8 BC_Entrance Burning_Circle 1552 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - Bitoso",
             "-",
             "65535:10000:3000 | 816:10000 | 0:5000,816:5000x2 | 14735:500,14734:500,14730:500,14736:500," +
             "13437:500,14731:500,14738:500,13435:500,14729:500,14733:500,14732:500,13439:500,13436:500,13438:500," +
             "14737:500,643:200,736:200,644:200,645:200,651:200,652:200,744:200,653:200,694:200,690:200,807:50," +
             "814:50,795:50,806:50,809:50,800:50,796:50,799:50,4132:100x2 | 1134:4500,5070:2000,4751:1000," +
             "4868:1000,4947:1000,4116:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.DivinePunishers(), "scripts/battlefields/Balgas_Dais/divine_punishers",
             $"{QC.Zone.BalgasDais} DIVINE_PUNISHERS 6 60 1800 2 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED VOO_TOLU_THE_GHOSTFIST+" +
             $"6,VOO_TOLU_THE_GHOSTFIST+13,VOO_TOLU_THE_GHOSTFIST+20 -",
             "ids=VOO_TOLU_THE_GHOSTFIST+VOO_TOLU_THE_GHOSTFIST~1+VOO_TOLU_THE_GHOSTFIST~2+" +
             "VOO_TOLU_THE_GHOSTFIST~3+VOO_TOLU_THE_GHOSTFIST~4+VOO_TOLU_THE_GHOSTFIST~5/VOO_TOLU_THE_GHOSTFIST~7+" +
             "VOO_TOLU_THE_GHOSTFIST~8+VOO_TOLU_THE_GHOSTFIST~9+VOO_TOLU_THE_GHOSTFIST~10+" +
             "VOO_TOLU_THE_GHOSTFIST~11+VOO_TOLU_THE_GHOSTFIST~12/VOO_TOLU_THE_GHOSTFIST~14+" +
             "VOO_TOLU_THE_GHOSTFIST~15+VOO_TOLU_THE_GHOSTFIST~16+VOO_TOLU_THE_GHOSTFIST~17+" +
             "VOO_TOLU_THE_GHOSTFIST~18+VOO_TOLU_THE_GHOSTFIST~19;superlink=true;superlinkGroup=-;spawned=-;" +
             "allDeath=handleAllMonstersDefeated",
             "65535:10000:18000 | 16726:2500,17647:2500,17491:2500,17429:2500 | 791:400,801:400,810:400,784:400," +
             "802:400,797:400,803:400,805:400,775:400,770:400,772:400,774:400,769:400,773:400,776:400,771:400," +
             "702:400,701:400,700:400,654:400,745:400,653:400,652:400,902:400,887:400 | 13555:4000,13624:4000," +
             "13236:2000 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400,770:400," +
             "772:400,774:400,769:400,773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400,652:400," +
             "902:400,887:400,4173:400 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400," +
             "770:400,772:400,774:400,769:400,773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400," +
             "652:400,902:400,887:400,4175:400 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400," +
             "775:400,770:400,772:400,774:400,769:400,773:400,776:400,771:400,701:400,702:400,700:400,654:400," +
             "745:400,653:400,652:400,902:400,887:400 | 0:8000,13054:1000,13952:1000",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.EarlyBirdCatchesTheWyrm(),
             "scripts/battlefields/Balgas_Dais/early_bird_catches_the_wyrm",
             $"{QC.Zone.BalgasDais} EARLY_BIRD_CATCHES_THE_WYRM 18 0 1800 11 BC_Entrance Burning_Circle 1553 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - Wyrm",
             "-",
             "65535:10000:32000 | 3339:10000 | 1441:2500,17694:1250,18047:1250,17937:1250,18173:1250,17823:1250," +
             "17575:1250 | 1442:2500,17695:1250,18088:1250,17576:1250,17245:1250,17996:1250,17789:1250 | " +
             "4486:5200,4272:3500,17928:800,13189:500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500," +
             "942:500,823:500,830:500,1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500," +
             "4174:500,4175:500 | 1526:2500,1313:7500 | 4209:1250,4207:1250,4211:1250,4213:1250,1132:2500," +
             "17582:2500 | 4135:2500,4119:2500,4173:2500,4175:2500 | 1110:625,836:625,658:625,837:625,942:2000," +
             "844:3500,1132:2000 | 722:1000,1446:2500,703:6000,831:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.HaremScarem(), "scripts/battlefields/Balgas_Dais/harem_scarem",
             $"{QC.Zone.BalgasDais} HAREM_SCAREM 6 30 1800 10 BC_Entrance Burning_Circle 1552 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - Nenaunir," +
             $"Nenaunirs_Wife",
             "-",
             "65535:10000:4000 | 4359:10000 | 0:2500,13669:2500,13665:2500,13661:2500 | 0:2500,12392:2500," +
             "12397:2500,12402:2500 | 0:8000,643:200,736:200,644:200,645:200,651:200,652:200,744:200,653:200," +
             "694:200,690:200 | 0:5000,4751:714,4868:713,5070:1430,4947:713,4716:1430 | 828:3333,826:3333," +
             "827:3334 | 1603:10000 | 0:9500,1601:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.MoaConstrictors(), "scripts/battlefields/Balgas_Dais/moa_constrictors",
             $"{QC.Zone.BalgasDais} MOA_CONSTRICTORS 6 0 1800 17 BC_Entrance Burning_Circle 1180 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - Giant_Moa",
             "-",
             "65535:10000:24000 | 854:10000x2 | 17207:2500,18005:2500,17451:2500,18053:2500 | 0:3000,1014:3000," +
             "19027:1000,19025:1000,19026:2000 | 655:2500,747:2500,12408:5000 | 15325:2500,14872:2500,15181:2500," +
             "15387:2500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500,830:500," +
             "1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | 1110:625," +
             "836:625,658:625,837:625,942:2000,844:3500,1132:2000",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.RapidRaptors(), "scripts/battlefields/Balgas_Dais/rapid_raptors",
             $"{QC.Zone.BalgasDais} RAPID_RAPTORS 3 50 900 13 BC_Entrance Burning_Circle 1177 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - Dromiceiomimus",
             "-",
             "65535:10000:15000 | 853:10000x3 | 15148:620,15149:620,15150:620,15151:620,14842:620,14844:620," +
             "14845:620,14843:620,13677:620,13676:620,13678:620,13679:620,13169:620,13166:620,13168:620," +
             "13167:620x2 | 700:400,702:400,703:400,644:400,737:400,645:400,738:400,653:400,745:400,654:400," +
             "746:400,895:400,887:400,902:400,866:400,859:400,1116:400,1122:400,4814:400,4818:400,4621:400," +
             "4719:400,4896:400,4902:400,4172:200,4174:200x2",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.RoyalSuccession(), "scripts/battlefields/Balgas_Dais/royal_succession",
             $"{QC.Zone.BalgasDais} ROYAL_SUCCESSION 3 40 900 12 BC_Entrance Burning_Circle 1131 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - Opo-opo_Monarch," +
             $"Opo-opo_Heir,Myrmidon_Spo-spo,Myrmidon_Apu-apu,Myrmidon_Epa-epa",
             "-",
             "65535:10000:5000 | 17821:1000,17787:1000,17994:1000,17463:1000,13164:4000,775:100,770:100,772:100," +
             "774:100,769:100,773:100,776:100,771:100,811:100,793:100,790:100,808:100,792:100,788:100,815:100," +
             "798:100,749:100,701:100,699:100,4174:100 | 17573:1000,17572:1000,17995:1000,17203:1000,13165:4000," +
             "775:100,770:100,772:100,774:100,769:100,773:100,776:100,771:100,811:100,793:100,790:100,808:100," +
             "792:100,788:100,815:100,798:100,749:100,701:100,699:100,4172:100 | 4858:3000,4717:2000,4947:2000," +
             "748:3000 | 4896:2000,4874:1000,4751:2000,4714:2000,829:3000 | 4468:10000 | 4596:10000",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.RoyaleRamble(), "scripts/battlefields/Balgas_Dais/royale_ramble",
             $"{QC.Zone.BalgasDais} ROYALE_RAMBLE 6 0 1800 16 BC_Entrance Burning_Circle 1178 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED KING_OF_CUPS+6," +
             $"KING_OF_CUPS+13,KING_OF_CUPS+20 -",
             "ids=KING_OF_CUPS+KING_OF_CUPS~1+KING_OF_CUPS~2+KING_OF_CUPS~3/KING_OF_CUPS~7+KING_OF_CUPS~8+" +
             "KING_OF_CUPS~9+KING_OF_CUPS~10/KING_OF_CUPS~14+KING_OF_CUPS~15+KING_OF_CUPS~16+KING_OF_CUPS~17;" +
             "superlink=-;superlinkGroup=1;spawned=-;death=handleDeath | ids=KING_OF_CUPS~4+KING_OF_CUPS~5/" +
             "KING_OF_CUPS~11+KING_OF_CUPS~12/KING_OF_CUPS~18+KING_OF_CUPS~19;superlink=-;superlinkGroup=1;" +
             "spawned=false;death=handleDeath",
             "65535:10000:24000 | 972:2500,985:2500,998:2500,1011:2500 | 747:10000 | 17275:2500,17509:2500," +
             "17699:2500,18097:2500 | 15186:6000,19027:1000,19025:1000,19024:2000 | 15295:2500,12407:2500," +
             "14871:2500,15294:2500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500," +
             "830:500,1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | " +
             "1110:625,836:625,658:625,837:625,942:2000,844:3500,1132:2000",
             "group:1:death,group:2:death,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.SeasonsGreetings(), "scripts/battlefields/Balgas_Dais/seasons_greetings",
             $"{QC.Zone.BalgasDais} SEASONS_GREETINGS 6 0 1800 15 BC_Entrance Burning_Circle 1175 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED GILAGOGE_TLUGVI+4," +
             $"GILAGOGE_TLUGVI+9,GILAGOGE_TLUGVI+14 -",
             "ids=GILAGOGE_TLUGVI+GILAGOGE_TLUGVI~1+GILAGOGE_TLUGVI~2+GILAGOGE_TLUGVI~3/GILAGOGE_TLUGVI~5+" +
             "GILAGOGE_TLUGVI~6+GILAGOGE_TLUGVI~7+GILAGOGE_TLUGVI~8/GILAGOGE_TLUGVI~10+GILAGOGE_TLUGVI~11+" +
             "GILAGOGE_TLUGVI~12+GILAGOGE_TLUGVI~13;superlink=-;superlinkGroup=-;spawned=-;" +
             "allDeath=handleAllMonstersDefeated",
             "65535:10000:24000 | 1446:3500,722:3500,19024:1500,19025:1000,19026:1500 | 18378:2000,17451:2000," +
             "18217:2000,17589:2000,17207:2000 | 655:2500,747:2500,15328:5000 | 17700:2500,18006:2500,17842:2500," +
             "14762:2500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500,830:500," +
             "1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | 1110:625," +
             "836:625,658:625,837:625,942:2000,844:3500,1132:2000",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.SteamedSprouts(), "scripts/battlefields/Balgas_Dais/steamed_sprouts",
             $"{QC.Zone.BalgasDais} STEAMED_SPROUTS 6 40 1800 1 BC_Entrance Burning_Circle 1131 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED DVOROVOI+8,DVOROVOI+17," +
             $"DVOROVOI+26 -",
             "ids=DVOROVOI+DVOROVOI~1+DVOROVOI~2+DVOROVOI~3+DVOROVOI~4+DVOROVOI~5+DVOROVOI~6+DVOROVOI~7/" +
             "DVOROVOI~9+DVOROVOI~10+DVOROVOI~11+DVOROVOI~12+DVOROVOI~13+DVOROVOI~14+DVOROVOI~15+DVOROVOI~16/" +
             "DVOROVOI~18+DVOROVOI~19+DVOROVOI~20+DVOROVOI~21+DVOROVOI~22+DVOROVOI~23+DVOROVOI~24+DVOROVOI~25;" +
             "superlink=true;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated",
             "65535:10000:6000 | 13405:5000,748:250,749:250,775:250,770:250,772:250,774:250,769:250,773:250," +
             "776:250,771:250,811:250,793:250,790:250,808:250,792:250,788:250,815:250,798:250,699:250,4174:250 | " +
             "12349:5000,748:250,749:250,775:250,770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250," +
             "793:250,790:250,808:250,792:250,788:250,815:250,798:250,699:250,4172:250 | 13237:5000,748:250," +
             "749:250,775:250,770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250,793:250,790:250," +
             "808:250,792:250,788:250,815:250,798:250,701:250,699:250 | 13127:5000,748:250,749:250,775:250," +
             "770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250,793:250,790:250,808:250,792:250," +
             "788:250,815:250,798:250,701:250,699:250 | 4858:500,4717:3000,4947:1500,4896:1500,4874:500,4751:1500," +
             "4714:1500x2",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.TreasureAndTribulations(),
             "scripts/battlefields/Balgas_Dais/treasure_and_tribulations",
             $"{QC.Zone.BalgasDais} TREASURE_AND_TRIBULATIONS 6 50 1800 4 BC_Entrance Burning_Circle 1177 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - -",
             "mobs=Small_Box,Medium_Box,Large_Box;superlink=-;superlinkGroup=-;spawned=-;death=handleCrateDefeated",
             "65535:10000:1734 | 13292:625,13287:625,13300:625,13298:625,13293:625,13289:625,13286:625,13294:625," +
             "13296:625,13299:625,13290:625,13295:625,13288:625,13291:625,13297:625,13447:625 | 13548:3500," +
             "13447:250,4818:250,859:250,4172:250,653:250,4902:250,4814:250,4719:250,4621:250,703:250,887:250," +
             "700:250,738:250,737:250,645:250,644:250,745:250,654:250,746:250,702:250,895:250,902:250,1116:250," +
             "1122:250,866:250",
             "group:1:death,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.BalgasDais.WildWildWhiskers(), "scripts/battlefields/Balgas_Dais/wild_wild_whiskers",
             $"{QC.Zone.BalgasDais} WILD_WILD_WHISKERS 3 60 900 14 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.BalgasDais}:A_CRACK_HAS_FORMED {QC.Zone.BalgasDais}:ORB_IS_CRACKED - Macan_Gadangan",
             "-",
             "65535:10000:15000 | 1591:10000x3 | 646:10000 | 5253:10000 | 4213:10000 | 15293:3500,15292:6500 | " +
             "14663:5000,14665:5000 | 0:9500,15185:500 | 769:400,771:400,770:400,772:400,773:400,774:400,776:400," +
             "775:400,791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,700:400,702:400,652:400," +
             "653:400,745:400,654:400,4173:600,4175:600",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
        };
        foreach (var (s, file, data, groups, loot, labels) in cases)
        {
            string key = s.Key;
            Check($"c3 B2: {key}: validates clean, its key and LegacyPath",
                  $"|battlefield.{s.ConstName.ToLowerInvariant()}|{file}",
                  string.Join("; ", BattlefieldScriptValidator.Validate(s)) + $"|{key}|{s.LegacyPath}");
            Check($"c3 B2: {key}: the data against {file}.lua's text", data, B2Data(s));
            var d = s.Data;
            // the files set only zoneId, battlefieldId, maxPlayers, levelCap, timeLimit, index, entryNpc, exitNpc,
            // requiredItems and armouryCrates (gen_checks.py refuses a file that sets more)
            Check($"c3 B2: {key}: the fields the file leaves out are Battlefield:new's defaults",
                  "0 0 0 False - True False True True True 5 False False - - - 0 0 0 0 0 0 False False False",
                  $"{d.Area} {d.Title} {d.GrantXP} {d.GrantXPLockout} {d.LevelCapSetting ?? "-"} {d.AllowSubjob} " +
                  $"{d.AllowTrusts} {d.HasWipeGrace} {d.CanLoseExp} {d.ShowTimer} {d.DelayToExit} {d.IsMission} " +
                  $"{d.CleanupDebuffs} {(d.RequiredKeyItems == null ? "-" : "set")} " +
                  $"{(d.LossEventParams == null ? "-" : "set")} {(d.AllowedAreas == null ? "-" : "set")} " +
                  $"{d.CsParam7 + d.CsParam8} {d.Paths.Count} {d.ProxyFields.Count} {d.OnEventUpdate.Count} " +
                  $"{d.OnEventFinish.Count} {d.Callbacks.Count} {d.RequiredItems.Keep} " +
                  $"{d.RequiredItems.WornMessageArgs != null} {d.Experimental}");
            RunC3B2Worn(s);
            Check($"c3 B2: {key}: the groups against the file's content.groups", groups, B2Groups(s));
            Check($"c3 B2: {key}: the loot against the file's content.loot (ids through scripts/enum/item.lua)", loot,
                  C2BLoot(d));
            Check($"c3 B2: {key}: overrides no hook; its coverage labels", "|" + labels,
                  $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
                  string.Join(",", s.CoverageLabels()));
        }

        // Royale Ramble's handleDeath: any of the area's six cardians alive keeps the fight on; none alive (or a
        // missing one) opens the crate as handleAllMonstersDefeated does
        string win = B2AllDeathCalls(new QC.Battlefields.BalgasDais.RoyaleRamble(),
                                     (q, m) => q.Framework.HandleAllMonstersDefeated(m));
        Check("c3 B2: royale_ramble handleDeath: none of KING_OF_CUPS + 0..5 alive in area 1: the framework's win " +
              "(the crate put in and shown, its listener added)", win, B2RoyaleDeath(1, Array.Empty<int>()));
        Check("c3 B2: royale_ramble handleDeath: each of KING_OF_CUPS + 0..5 alone alive in area 1: nothing",
              "|,|,|,|,|,|", string.Join(",", Enumerable.Range(1000, 6).Select(id => B2RoyaleDeath(1, new[] { id }))));
        Check("c3 B2: royale_ramble handleDeath: area 1, alive only just outside the six (KING_OF_CUPS - 1, + 6): " +
              "the win", $"{win} {win}", $"{B2RoyaleDeath(1, new[] { 999 })} {B2RoyaleDeath(1, new[] { 1006 })}");
        Check("c3 B2: royale_ramble handleDeath: area 2 counts KING_OF_CUPS + 7..12: each alone alive, nothing",
              "|,|,|,|,|,|", string.Join(",", Enumerable.Range(1007, 6).Select(id => B2RoyaleDeath(2, new[] { id }))));
        Check("c3 B2: royale_ramble handleDeath: area 2, alive only in area 1's six or at + 13: the win",
              $"{win} {win}", $"{B2RoyaleDeath(2, new[] { 1000, 1005 })} {B2RoyaleDeath(2, new[] { 1013 })}");
        Check("c3 B2: royale_ramble handleDeath: a cardian GetMobByID cannot find counts as not alive", win,
              B2RoyaleDeath(1, Array.Empty<int>(), missing: true));

        // the four fights whose worn arm no trace reaches (their waivers): the same orb's earlier content in the
        // zone's order takes the cracked orb's trade (onEntryTrade stops at the first content requiring the items
        // with a worn message); this content's own arm is pinned by RunC3B2Worn above
        foreach (var (first, second) in new (BattlefieldScript, BattlefieldScript)[]
        {
            (new QC.Battlefields.BalgasDais.CreepingDoom(), new QC.Battlefields.BalgasDais.HaremScarem()),
            (new QC.Battlefields.BalgasDais.RoyalSuccession(), new QC.Battlefields.BalgasDais.SteamedSprouts()),
            (new QC.Battlefields.BalgasDais.RapidRaptors(), new QC.Battlefields.BalgasDais.TreasureAndTribulations()),
            (new QC.Battlefields.BalgasDais.DivinePunishers(), new QC.Battlefields.BalgasDais.WildWildWhiskers()),
        })
            Check($"c3 B2: {second.Key}: its worn arm is shadowed: with {first.Key} before it in the zone's order " +
                  "(the same orb), the cracked orb's trade reaches the first's worn arm only",
                  $"none {first.Key}:requiredItems:worn {second.Key}:-", B2WornPair(first, second));

        // Treasure and Tribulations' handleCrateDefeated
        Check("c3 B2: treasure_and_tribulations handleCrateDefeated: the battlefield's crate shown, its listener " +
              "added, nothing put in the battlefield", "|ShowCrate(55),AddCrateListener(55)",
              B2CrateDefeated(55, true));
        Check("c3 B2: treasure_and_tribulations handleCrateDefeated: no NPC for the crate id: nothing", "|",
              B2CrateDefeated(56, false));
    }
}
