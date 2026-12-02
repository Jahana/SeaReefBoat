// XI.Verify.Quests -- quest rework C3, branch B4 (Standalone): the thirteen orb fights of Waughroon Shrine. The data
// of each against its Lua file's (the expected rows below were read from each file's text at the Lua commit by a
// script, gen_checks.py over b4lua.py, with the items resolved through scripts/enum/item.lua, not from the port: the
// port's items go through Ids/Item.g.cs), Battlefield:new's defaults for the fields no file sets, the groups (each
// allDeath against the framework's handleAllMonstersDefeated over the same fakes), the loot, the coverage labels, the
// worn arm of each and the four shadowed by the same orb's earlier fight, Royal Jelly's two essential groups, and
// 3, 2, 1...'s own allDeath (timeBombExploded: 0, 1 and another value).
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // B4Data, B4Groups, B4Trade and B4WornPair are also used by the c3 B3 checks (C3BfstandB3.cs).

    // a list joined with ',', or '-' when the field is gone (a removed field then fails its check instead of throwing)
    static string B4List<T>(IEnumerable<T> xs) => xs == null ? "-" : string.Join(",", xs);

    // a battlefield's data in the Lua file's terms: zone, constant, maxPlayers, levelCap (0: none), timeLimit (s),
    // index, entryNpc, exitNpc, the orb and its wear and worn texts, the armouryCrates, the essential groups (';'
    // between groups, a spawned field set after the call in brackets)
    static string B4Data(BattlefieldScript s)
    {
        var d = s.Data;
        var r = d.RequiredItems;
        string crates = d.ArmouryCrates == null ? "-" : string.Join(",", d.ArmouryCrates.Select(c => c.Id.ToString()));
        string ess = d.EssentialMobs.Count == 0
            ? "-"
            : string.Join(";", d.EssentialMobs.Select(m => string.Join(",", m) +
                (m.Spawned == null ? "" : $"(spawned={(m.Spawned.Value ? "true" : "false")})")));
        return $"{d.ZoneId} {s.ConstName} {d.MaxPlayers} {d.LevelCap} {d.TimeLimit} {d.Index} " +
               $"{B4List(d.EntryNpcs)} {B4List(d.ExitNpcs)} {B4List(r?.Items)} " +
               $"{r?.WearMessage?.Zone}:{r?.WearMessage?.Name} {r?.WornMessage?.Zone}:{r?.WornMessage?.Name} " +
               $"{crates} {ess}";
    }

    // what an allDeath does over fakes (a crate at 77, the battlefield's own crate 0, the battlefield's local var
    // timeBombExploded at the given value): the battlefield's and the engine's calls
    static string B4AllDeathCalls(BattlefieldScript s, BattlefieldGroupCallback cb, double timeBombExploded = 0,
                                  string varName = "timeBombExploded")
    {
        var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, ArmouryCrate = 77 };
        if (timeBombExploded != 0) bf.LocalVars[varName] = timeBombExploded;
        var engine = new BattlefieldEngineFake();
        engine.Npcs[77] = new BattlefieldNpcFake { Id = 77, TargId = 7 };
        var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine };
        cb(q, new BattlefieldMobFake { Id = 1 });
        return string.Join(",", bf.Calls) + "|" + string.Join(",", engine.Calls);
    }

    // the groups in the Lua file's terms: mobs or ids (per area, '+' between ids, '~' before an offset),
    // superlink (true, else -: the engine reads false and nil alike), superlinkGroup, spawned, and each callback:
    // allDeath handleAllMonstersDefeated when it does what that does, function when it does so only while the
    // battlefield's timeBombExploded is not 1 (3, 2, 1...'s own function; its arms are checked on their own)
    static string B4Groups(BattlefieldScript s)
    {
        var d = s.Data;
        if (d.Groups.Count == 0) return "-";
        string hamd = B4AllDeathCalls(s, (q, m) => q.Framework.HandleAllMonstersDefeated(m));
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
                string at0 = B4AllDeathCalls(s, g.AllDeath), at1 = B4AllDeathCalls(s, g.AllDeath, 1);
                parts.Add("allDeath=" + (at0 == hamd && at1 == hamd ? "handleAllMonstersDefeated"
                                         : at0 == hamd && at1 == "|" ? "function" : "?"));
            }
            if (g.Death != null)
                parts.Add("death=" + char.ToLowerInvariant(g.Death.Method.Name[0]) + g.Death.Method.Name.Substring(1));
            if (g.Setup != null || g.RandomDeath != null || g.Stationary != null || g.MobIds != null || g.IsParty)
                parts.Add("other");
            return string.Join(";", parts);
        }));
    }

    // the C# framework's onEntryTrade over the given contents of the zone, in order: the orb traded by a lone
    // registrant, worn the given uses of 1; the action, each content's reached labels, the special messages (a
    // marker instead, which fails the check, when the orb or the entry NPC is gone)
    static string B4Trade(BattlefieldScript s, int worn, params BattlefieldScript[] zone)
    {
        int[] orb = s.Data.RequiredItems?.Items;
        string[] entry = s.Data.EntryNpcs;
        if (orb == null || orb.Length == 0 || entry == null || entry.Length == 0) return "no orb or no entry NPC";
        int item = orb[0];
        var (q, p) = C3Q1Ctx(s, entry[0]);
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
    static void RunC3B4Worn(BattlefieldScript s)
    {
        int item = s.Data.RequiredItems.Items[0];
        Check($"c3 B4: {s.Key}: the C# framework's onEntryTrade alone in the zone: the orb worn: ORB_IS_CRACKED with " +
              "0, 0, 0, the item (one use: battlefield.lua's last arm), no menu (requiredItems:worn); not worn: the " +
              "menu (the content's index bit)",
              $"none requiredItems:worn Player.MessageSpecial(300,0,0,0,{item})|" +
              $"event(32000,0,0,0,{1 << s.Data.Index},0,0,0,0)",
              $"{B4Trade(s, 1)}|{B4Trade(s, 0)}");
    }

    static string B4WornPair(BattlefieldScript first, BattlefieldScript second)
    {
        string got = B4Trade(second, 1, first, second);
        int[] orb = second.Data.RequiredItems?.Items;
        if (orb == null || orb.Length == 0) return got;
        int item = orb[0];
        string tail = $" Player.MessageSpecial(300,0,0,0,{item})";
        return got.EndsWith(tail, StringComparison.Ordinal) ? got.Substring(0, got.Length - tail.Length) : got;
    }

    // the groups the framework builds from addEssentialMobs (battlefield.lua:1285): names, spawned, superlink,
    // isParty, and the essential index whose allDeath the framework runs (handleAllMonstersDefeated, no callback of
    // the content's own)
    static string B4Essentials(BattlefieldScript s) =>
        string.Join(" | ", BattlefieldFramework.AddEssentialMobs(s.Data).Select(g =>
            $"{string.Join(",", g.Mobs)};" +
            $"spawned={(g.Spawned == null ? "-" : g.Spawned.Value ? "true" : "false")};" +
            $"superlink={g.Superlink};isParty={g.IsParty};" +
            $"essential={g.EssentialIndex};allDeath={(g.AllDeath == null ? "framework" : "own")}"));

    static void RunC3BfstandB4()
    {
        Console.WriteLine("\n== c3 B4: Waughroon Shrine, the thirteen orb fights ==");
        var cases = new (BattlefieldScript S, string File, string Data, string Groups, string Loot, string Labels)[]
        {
            (new QC.Battlefields.WaughroonShrine.ThreeTwoOne(), "scripts/battlefields/Waughroon_Shrine/3_2_1",
             $"{QC.Zone.WaughroonShrine} THREE_TWO_ONE 6 50 1800 5 BC_Entrance Burning_Circle 1177 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - -",
             "mobs=Time_Bomb;superlink=-;superlinkGroup=-;spawned=-;allDeath=function",
             "65535:10000:12000 | 928:10000x2 | 0:5000,17316:5000 | 16897:5000,16991:5000 | 13251:2000,13252:2000," +
             "13253:2000,13254:2000,13255:2000 | 700:400,702:400,703:400,644:400,737:400,645:400,738:400,653:400," +
             "745:400,654:400,746:400,895:400,887:400,902:400,866:400,859:400,1116:400,1122:400,4814:400,4818:400," +
             "4621:400,4719:400,4896:400,4902:400,4172:200,4174:200x2",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.BirdsOfAFeather(),
             "scripts/battlefields/Waughroon_Shrine/birds_of_a_feather",
             $"{QC.Zone.WaughroonShrine} BIRDS_OF_A_FEATHER 3 30 900 9 BC_Entrance Burning_Circle 1552 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - Macha,Neman",
             "-",
             "65535:10000:3000 | 847:10000 | 0:5000,4570:2500,847:2500x2 | 15285:250,15271:250,15272:250," +
             "15276:250,15281:250,15282:250,15284:250,15273:250,15279:250,15275:250,15283:250,15278:250,15277:250," +
             "15280:250,15274:250,14735:250,14734:250,14730:250,14736:250,13437:250,14731:250,14738:250,13435:250," +
             "14729:250,14733:250,14732:250,13439:250,13438:250,13436:250,14737:250,643:200,736:200,644:200," +
             "645:200,651:200,652:200,744:200,653:200,694:200,690:200,807:50,814:50,795:50,806:50,809:50,800:50," +
             "796:50,799:50,4132:100x2 | 4222:2250,4223:2250,5070:2000,4868:1000,4947:1000,4751:1000,4116:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.Copycat(), "scripts/battlefields/Waughroon_Shrine/copycat",
             $"{QC.Zone.WaughroonShrine} COPYCAT 6 0 1800 16 BC_Entrance Burning_Circle 1175 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED OSSCHAART+1," +
             $"OSSCHAART+7,OSSCHAART+13 -",
             "ids=OSSCHAART/OSSCHAART~6/OSSCHAART~12;superlink=-;superlinkGroup=-;spawned=-;" +
             "allDeath=handleAllMonstersDefeated | ids=OSSCHAART~2+OSSCHAART~3+OSSCHAART~4+OSSCHAART~5/" +
             "OSSCHAART~8+OSSCHAART~9+OSSCHAART~10+OSSCHAART~11/OSSCHAART~14+OSSCHAART~15+OSSCHAART~16+" +
             "OSSCHAART~17;superlink=-;superlinkGroup=-;spawned=false",
             "65535:10000:24000 | 655:10000 | 17275:2500,17509:2500,17207:2500,17944:2500 | 557:3500,935:3500," +
             "19024:1500,19025:1000,19026:1500 | 655:2500,747:2500,15327:5000 | 17700:2500,18006:2500,17842:2500," +
             "14762:2500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500,830:500," +
             "1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | 1110:625," +
             "836:625,658:625,837:625,942:2000,844:3500,1132:2000",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.CrustaceanConundrum(),
             "scripts/battlefields/Waughroon_Shrine/crustacean_conundrum",
             $"{QC.Zone.WaughroonShrine} CRUSTACEAN_CONUNDRUM 3 20 900 10 BC_Entrance Burning_Circle 1551 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - " +
             $"Heavy_Metal_Crab,Metal_Crab",
             "-",
             "65535:10000:1500 | 749:2000,660:1000,649:1000,17519:750,17993:750,16687:750,17202:750,18085:750," +
             "16959:750,17462:750,18045:750x2 | 4400:10000 | 0:5000,881:5000 | 4221:5000,17877:5000 | 1602:10000 |" +
             " 0:9500,1603:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.FinalBout(), "scripts/battlefields/Waughroon_Shrine/final_bout",
             $"{QC.Zone.WaughroonShrine} FINAL_BOUT 3 50 180 14 BC_Entrance Burning_Circle 1177 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - " +
             $"The_Waughroon_Kid",
             "-",
             "65535:10000:8000 | 1237:10000x2 | 0:5000,1237:5000 | 919:10000 | 15148:620,15149:620,15150:620," +
             "15151:620,14842:620,14844:620,14845:620,14843:620,13677:620,13676:620,13678:620,13679:620,13169:620," +
             "13166:620,13168:620,13167:620x2 | 4818:620,4814:620,4621:620,4719:620,1414:620,700:620,702:620," +
             "703:620,654:620,745:620,653:620,866:620,895:620,1122:620,859:620,887:620",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.GrimshellShocktroopers(),
             "scripts/battlefields/Waughroon_Shrine/grimshell_shocktroopers",
             $"{QC.Zone.WaughroonShrine} GRIMSHELL_SHOCKTROOPERS 6 60 1800 2 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED " +
             $"YOBHU_HIDEOUSMASK+6,YOBHU_HIDEOUSMASK+13,YOBHU_HIDEOUSMASK+20 -",
             "ids=YOBHU_HIDEOUSMASK+YOBHU_HIDEOUSMASK~1+YOBHU_HIDEOUSMASK~2+YOBHU_HIDEOUSMASK~3+" +
             "YOBHU_HIDEOUSMASK~4+YOBHU_HIDEOUSMASK~5/YOBHU_HIDEOUSMASK~7+YOBHU_HIDEOUSMASK~8+YOBHU_HIDEOUSMASK~9+" +
             "YOBHU_HIDEOUSMASK~10+YOBHU_HIDEOUSMASK~11+YOBHU_HIDEOUSMASK~12/YOBHU_HIDEOUSMASK~14+" +
             "YOBHU_HIDEOUSMASK~15+YOBHU_HIDEOUSMASK~16+YOBHU_HIDEOUSMASK~17+YOBHU_HIDEOUSMASK~18+" +
             "YOBHU_HIDEOUSMASK~19;superlink=true;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated",
             "65535:10000:18000 | 17574:2500,17615:2500,17430:2500,16788:2500 | 791:400,801:400,810:400,784:400," +
             "802:400,797:400,803:400,805:400,775:400,770:400,772:400,774:400,769:400,773:400,776:400,771:400," +
             "702:400,701:400,700:400,654:400,745:400,653:400,652:400,902:400,887:400 | 13403:4000,13624:4000," +
             "12351:2000 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400,770:400," +
             "772:400,774:400,769:400,773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400,652:400," +
             "902:400,887:400,4173:400 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400," +
             "770:400,772:400,774:400,769:400,773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400," +
             "652:400,902:400,887:400,4175:400 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400," +
             "775:400,770:400,772:400,774:400,769:400,773:400,776:400,771:400,701:400,702:400,700:400,654:400," +
             "745:400,653:400,652:400,902:400,887:400",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.GroveGuardians(),
             "scripts/battlefields/Waughroon_Shrine/grove_guardians",
             $"{QC.Zone.WaughroonShrine} GROVE_GUARDIANS 6 30 1800 11 BC_Entrance Burning_Circle 1552 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - " +
             $"Metsanneitsyt,Metsanhaltija",
             "-",
             "65535:10000:4000 | 572:3333,573:3333,575:3334 | 0:2500,13660:2500,13673:2500,13664:2500 | 0:2500," +
             "12391:2500,12401:2500,12396:2500 | 0:8000,643:200,736:200,644:200,645:200,651:200,652:200,744:200," +
             "653:200,694:200,690:200 | 0:5000,572:1666,573:1666,575:1667 | 4222:2500,4223:2500,5070:2000," +
             "4868:1000,4947:1000,4751:1000 | 1602:10000 | 0:9500,1603:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.HillsAreAlive(),
             "scripts/battlefields/Waughroon_Shrine/hills_are_alive",
             $"{QC.Zone.WaughroonShrine} HILLS_ARE_ALIVE 18 0 1800 12 BC_Entrance Burning_Circle 1553 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - " +
             $"Tartaruga_Gigante",
             "-",
             "65535:10000:32000 | 3343:10000 | 1441:2500,18047:1250,17939:1250,17937:1250,18351:1250,17464:1250," +
             "17575:1250 | 1442:2500,18211:1250,17576:1250,17245:1250,17838:1250,17996:1250,17578:1250 | 683:4500," +
             "908:4250,1312:750,14080:500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500," +
             "823:500,830:500,1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500," +
             "4175:500 | 1525:2500,683:3000,4205:1125,4201:1125,4199:1125,4203:1125 | 4209:1250,4207:1250," +
             "4211:1250,4213:1250,646:625,645:625,739:625,738:625,17698:2500 | 4135:2500,4119:2500,4173:2500," +
             "4175:2500 | 1110:625,836:625,658:625,837:625,942:2000,844:3500,1132:2000 | 722:1000,1446:2500," +
             "703:6000,831:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.OperationDesertSwarm(),
             "scripts/battlefields/Waughroon_Shrine/operation_desert_swarm",
             $"{QC.Zone.WaughroonShrine} OPERATION_DESERT_SWARM 6 0 1800 17 BC_Entrance Burning_Circle 1178 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - " +
             $"Platoon_Scorpion",
             "-",
             "65535:10000:24000 | 1473:8500,13552:500,901:1500 | 17207:2500,18005:2500,18217:2500,17793:2500 | " +
             "17624:5000,19027:1000,19025:1000,19024:2000,655:500,747:500 | 15295:2500,12407:2500,14871:2500," +
             "15294:2500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500,830:500," +
             "1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | 1110:625," +
             "836:625,658:625,837:625,942:2000,844:3500,1132:2000",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.PrehistoricPigeons(),
             "scripts/battlefields/Waughroon_Shrine/prehistoric_pigeons",
             $"{QC.Zone.WaughroonShrine} PREHISTORIC_PIGEONS 6 0 1800 18 BC_Entrance Burning_Circle 1180 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - Titanis_Max," +
             $"Titanis_Jax,Titanis_Xax,Titanis_Dax",
             "-",
             "65535:10000:24000 | 17827:2500,17699:2500,17275:2500,18053:2500 | 658:2000,843:4000,19027:1000," +
             "19025:1000,19026:2000 | 655:2500,747:2500,14765:5000 | 15325:2500,14872:2500,15181:2500,15387:2500 |" +
             " 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500,830:500,1132:500,887:500," +
             "902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | 1110:625,836:625,658:625," +
             "837:625,942:2000,844:3500,1132:2000",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.RoyalJelly(), "scripts/battlefields/Waughroon_Shrine/royal_jelly",
             $"{QC.Zone.WaughroonShrine} ROYAL_JELLY 3 40 900 13 BC_Entrance Burning_Circle 1131 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - " +
             $"Queen_Jelly(spawned=false);Princess_Jelly",
             "-",
             "65535:10000:5000 | 0:9000,13514:1000 | 14650:4000,17572:1000,17573:1000,17463:1000,17203:1000 | " +
             "14651:4000,17693:1000,17936:1000,17696:1000,4947:1000 | 4858:2500,4717:2000,4947:1500,749:1000," +
             "748:1000,775:100,770:100,772:100,774:100,769:100,773:100,776:100,771:100,811:100,793:100,790:100," +
             "808:100,792:100,788:100,815:100,798:100,701:100,699:100,4174:100,4172:100 | 4896:2000,4874:1000," +
             "4751:2000,4714:2000,666:1500,652:1500 | 637:10000x2",
             "essentialMobs:1,essentialMobs:2,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.UpInArms(), "scripts/battlefields/Waughroon_Shrine/up_in_arms",
             $"{QC.Zone.WaughroonShrine} UP_IN_ARMS 3 60 900 15 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED - Fee",
             "-",
             "65535:10000:15000 | 793:10000 | 792:10000x2 | 1311:10000x3 | 14666:5000,14662:5000 | 13175:4750," +
             "13176:4750,15185:500 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400," +
             "770:400,772:400,774:400,769:400,773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400," +
             "652:400,902:400,887:400,4173:200,4175:200 | 0:9999,17440:1",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.WaughroonShrine.WormsTurn(), "scripts/battlefields/Waughroon_Shrine/worms_turn",
             $"{QC.Zone.WaughroonShrine} WORMS_TURN 6 40 1800 1 BC_Entrance Burning_Circle 1131 " +
             $"{QC.Zone.WaughroonShrine}:A_CRACK_HAS_FORMED {QC.Zone.WaughroonShrine}:ORB_IS_CRACKED FLAYER_FRANZ+" +
             $"16,FLAYER_FRANZ+33,FLAYER_FRANZ+50 -",
             "ids=FLAYER_FRANZ+FLAYER_FRANZ~1+FLAYER_FRANZ~2+FLAYER_FRANZ~3+FLAYER_FRANZ~4+FLAYER_FRANZ~5+" +
             "FLAYER_FRANZ~6+FLAYER_FRANZ~7+FLAYER_FRANZ~8+FLAYER_FRANZ~9+FLAYER_FRANZ~10+FLAYER_FRANZ~11+" +
             "FLAYER_FRANZ~12+FLAYER_FRANZ~13+FLAYER_FRANZ~14+FLAYER_FRANZ~15/FLAYER_FRANZ~17+FLAYER_FRANZ~18+" +
             "FLAYER_FRANZ~19+FLAYER_FRANZ~20+FLAYER_FRANZ~21+FLAYER_FRANZ~22+FLAYER_FRANZ~23+FLAYER_FRANZ~24+" +
             "FLAYER_FRANZ~25+FLAYER_FRANZ~26+FLAYER_FRANZ~27+FLAYER_FRANZ~28+FLAYER_FRANZ~29+FLAYER_FRANZ~30+" +
             "FLAYER_FRANZ~31+FLAYER_FRANZ~32/FLAYER_FRANZ~34+FLAYER_FRANZ~35+FLAYER_FRANZ~36+FLAYER_FRANZ~37+" +
             "FLAYER_FRANZ~38+FLAYER_FRANZ~39+FLAYER_FRANZ~40+FLAYER_FRANZ~41+FLAYER_FRANZ~42+FLAYER_FRANZ~43+" +
             "FLAYER_FRANZ~44+FLAYER_FRANZ~45+FLAYER_FRANZ~46+FLAYER_FRANZ~47+FLAYER_FRANZ~48+FLAYER_FRANZ~49;" +
             "superlink=true;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated",
             "65535:10000:6000 | 13129:5000,748:250,749:250,775:250,770:250,772:250,774:250,769:250,773:250," +
             "776:250,771:250,811:250,793:250,790:250,808:250,792:250,788:250,815:250,798:250,699:250,4174:250 | " +
             "13404:5000,748:250,749:250,775:250,770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250," +
             "793:250,790:250,808:250,792:250,788:250,815:250,798:250,699:250,4172:250 | 13623:5000,748:250," +
             "749:250,775:250,770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250,793:250,790:250," +
             "808:250,792:250,788:250,815:250,798:250,701:250,699:250 | 12350:5000,748:250,749:250,775:250," +
             "770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250,793:250,790:250,808:250,792:250," +
             "788:250,815:250,798:250,701:250,699:250 | 4858:500,4717:3000,4947:1500,4896:1500,4874:500,4751:1500," +
             "4714:1500x2",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
        };
        foreach (var (s, file, data, groups, loot, labels) in cases)
        {
            string key = s.Key;
            Check($"c3 B4: {key}: validates clean, its key and LegacyPath",
                  $"|battlefield.{s.ConstName.ToLowerInvariant()}|{file}",
                  string.Join("; ", BattlefieldScriptValidator.Validate(s)) + $"|{key}|{s.LegacyPath}");
            Check($"c3 B4: {key}: the data against {file}.lua's text", data, B4Data(s));
            var d = s.Data;
            // the files set only zoneId, battlefieldId, maxPlayers, levelCap, timeLimit, index, entryNpc, exitNpc,
            // requiredItems and armouryCrates (gen_checks.py refuses a file that sets more)
            Check($"c3 B4: {key}: the fields the file leaves out are Battlefield:new's defaults",
                  "0 0 0 False - True False True True True 5 False False - - - 0 0 0 0 0 0 False False False",
                  $"{d.Area} {d.Title} {d.GrantXP} {d.GrantXPLockout} {d.LevelCapSetting ?? "-"} {d.AllowSubjob} " +
                  $"{d.AllowTrusts} {d.HasWipeGrace} {d.CanLoseExp} {d.ShowTimer} {d.DelayToExit} {d.IsMission} " +
                  $"{d.CleanupDebuffs} {(d.RequiredKeyItems == null ? "-" : "set")} " +
                  $"{(d.LossEventParams == null ? "-" : "set")} {(d.AllowedAreas == null ? "-" : "set")} " +
                  $"{d.CsParam7 + d.CsParam8} {d.Paths.Count} {d.ProxyFields.Count} {d.OnEventUpdate.Count} " +
                  $"{d.OnEventFinish.Count} {d.Callbacks.Count} {d.RequiredItems.Keep} " +
                  $"{d.RequiredItems.WornMessageArgs != null} {d.Experimental}");
            RunC3B4Worn(s);
            Check($"c3 B4: {key}: the groups against the file's content.groups", groups, B4Groups(s));
            Check($"c3 B4: {key}: the loot against the file's content.loot (ids through scripts/enum/item.lua)", loot,
                  C2BLoot(d));
            Check($"c3 B4: {key}: overrides no hook; its coverage labels", "|" + labels,
                  $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
                  string.Join(",", s.CoverageLabels()));
        }

        // 3, 2, 1...'s allDeath (3_2_1.lua:26-31): the win unless timeBombExploded is 1 (~= 1: another value wins too)
        var three = new QC.Battlefields.WaughroonShrine.ThreeTwoOne();
        string win = B4AllDeathCalls(three, (q, m) => q.Framework.HandleAllMonstersDefeated(m));
        Check("c3 B4: battlefield.three_two_one: the Time Bomb's allDeath: timeBombExploded 0: the framework's win " +
              "(the crate put in and shown, its listener added); 1: nothing; 2: the win",
              $"{win} / | / {win}",
              $"{B4AllDeathCalls(three, three.Data.Groups[0].AllDeath)} / " +
              $"{B4AllDeathCalls(three, three.Data.Groups[0].AllDeath, 1)} / " +
              $"{B4AllDeathCalls(three, three.Data.Groups[0].AllDeath, 2)}");
        Check("c3 B4: battlefield.three_two_one: the allDeath reads the battlefield's timeBombExploded: another var " +
              "at 1 (the bomb's own selfDestruct name) still wins",
              win, B4AllDeathCalls(three, three.Data.Groups[0].AllDeath, 1, "selfDestruct"));

        // Royal Jelly: two essential groups, the Queen's spawned false (royal_jelly.lua:24), the Princesses' as made
        Check("c3 B4: battlefield.royal_jelly: the framework's groups from addEssentialMobs: the Queen spawned " +
              "false, the Princesses as made; each superlinked, a party, its allDeath the framework's " +
              "(essentialMobs:<n>)",
              "Queen_Jelly;spawned=false;superlink=True;isParty=True;essential=1;allDeath=framework | " +
              "Princess_Jelly;spawned=-;superlink=True;isParty=True;essential=2;allDeath=framework",
              B4Essentials(new QC.Battlefields.WaughroonShrine.RoyalJelly()));

        // the four fights whose worn arm no trace reaches (their waivers): the same orb's earlier content in the
        // zone's order takes the cracked orb's trade (onEntryTrade stops at the first content requiring the items
        // with a worn message); this content's own arm is pinned by RunC3B4Worn above
        foreach (var (first, second) in new (BattlefieldScript, BattlefieldScript)[]
        {
            (new QC.Battlefields.WaughroonShrine.ThreeTwoOne(), new QC.Battlefields.WaughroonShrine.FinalBout()),
            (new QC.Battlefields.WaughroonShrine.BirdsOfAFeather(),
             new QC.Battlefields.WaughroonShrine.GroveGuardians()),
            (new QC.Battlefields.WaughroonShrine.GrimshellShocktroopers(),
             new QC.Battlefields.WaughroonShrine.UpInArms()),
            (new QC.Battlefields.WaughroonShrine.RoyalJelly(), new QC.Battlefields.WaughroonShrine.WormsTurn()),
        })
            Check($"c3 B4: {second.Key}: its worn arm is shadowed: with {first.Key} before it in the zone's order " +
                  "(the same orb), the cracked orb's trade reaches the first's worn arm only",
                  $"none {first.Key}:requiredItems:worn {second.Key}:-", B4WornPair(first, second));
    }
}
