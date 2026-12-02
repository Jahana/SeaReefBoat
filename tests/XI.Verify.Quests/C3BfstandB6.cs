// XI.Verify.Quests -- quest rework C3, branch B6 (Standalone): the twelve fights of Chamber of Oracles, Ghelsba
// Outpost, Jade Sepulcher, La'Loff Amphitheater, Sacrificial Chamber and Throne Room. The data of each against its Lua
// file's (the expected rows below were read from each file's text at the Lua commit by a script, gen_checks.py over
// b6lua.py, with the items resolved through scripts/enum/item.lua, the key items through key_item.codegen.lua and the
// named loot weights through xi.loot.weight, not from the port), Battlefield:new's defaults for the fields no file
// sets, the groups (each allDeath against the framework's handleAllMonstersDefeated over the same fakes), the loot,
// the coverage labels, the worn arm of each item fight and the two shadowed by the same orb's earlier fight, the Jade
// Sepulcher key items (the initiator's alone, used up on entry), Divine Might's entryRequirement (each part alone),
// Amphibian Assault's own allDeath (handleDeath: each of the five mobs alive, a missing mob, the area's offset) and
// LootWeight against xi.loot.weight.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // a battlefield's data in the Lua file's terms: zone, constant, maxPlayers, levelCap (0: none) and its setting
    // name (-: none), timeLimit (s), index, area (0: none), the entry and exit NPCs, the required item with its wear
    // and worn texts and the worn text's args (-: none), the key items (onlyInitiator, the message), the
    // armouryCrates, the essential groups (';' between groups), canLoseExp, allowTrusts
    static string B6Data(BattlefieldScript s)
    {
        var d = s.Data;
        var r = d.RequiredItems;
        string items = r == null || r.Items == null || r.Items.Length == 0
            ? "-"
            : $"{string.Join(",", r.Items)} {r.WearMessage?.Zone}:{r.WearMessage?.Name} " +
              $"{r.WornMessage?.Zone}:{r.WornMessage?.Name} " +
              (r.WornMessageArgs == null ? "-" : string.Join(",", r.WornMessageArgs));
        var k = d.RequiredKeyItems;
        string kis = k == null
            ? "-"
            : $"{string.Join("/", k.Items.Select(i => string.Join("+", i.Ids)))} {k.OnlyInitiator} " +
              $"{k.Message?.Zone}:{k.Message?.Name}";
        string crates = d.ArmouryCrates == null ? "-" : string.Join(",", d.ArmouryCrates.Select(c => c.Id.ToString()));
        string ess = d.EssentialMobs.Count == 0
            ? "-"
            : string.Join(";", d.EssentialMobs.Select(m => string.Join(",", m) +
                (m.Spawned == null ? "" : $"(spawned={(m.Spawned.Value ? "true" : "false")})")));
        string exits = d.ExitNpcs == null || d.ExitNpcs.Length == 0 ? "-" : string.Join(",", d.ExitNpcs);
        return $"{d.ZoneId} {s.ConstName} {d.MaxPlayers} {d.LevelCap} {d.LevelCapSetting ?? "-"} {d.TimeLimit} " +
               $"{d.Index} {d.Area} {string.Join(",", d.EntryNpcs)} {exits} {items} {kis} {crates} {ess} " +
               $"{d.CanLoseExp} {d.AllowTrusts}";
    }

    // the groups in the Lua file's terms (B4Groups' format): allDeath handleAllMonstersDefeated when it does what that
    // does, won when it only sets the battlefield's status to WON (Divine Might's function), handleDeath when it is
    // the content's own HandleDeath (Amphibian Assault's; its arms are checked on their own)
    static string B6Groups(BattlefieldScript s)
    {
        var d = s.Data;
        if (d.Groups.Count == 0) return "-";
        string hamd = B4AllDeathCalls(s, (q, m) => q.Framework.HandleAllMonstersDefeated(m));
        string won = $"Battlefield.SetStatus({BattlefieldConst.StatusWon})|";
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
                string at = g.AllDeath.Method.Name == "HandleDeath" ? null : B4AllDeathCalls(s, g.AllDeath);
                parts.Add("allDeath=" + (at == null ? "handleDeath"
                                         : at == hamd ? "handleAllMonstersDefeated" : at == won ? "won" : "?"));
            }
            if (g.Death != null || g.Setup != null || g.RandomDeath != null || g.Stationary != null ||
                g.MobIds != null || g.IsParty)
                parts.Add("other");
            return string.Join(";", parts);
        }));
    }

    // the C# framework's onEntryTrade (B4Trade's) with each content's own worn text (ORB_IS_CRACKED, or Divine
    // Might's INK_HAS_FADED with its args as a message table), resolved to 300; the registrant has Divine Might
    // accepted (its entryRequirement). A content without its worn message (the field removed) runs no trade: the
    // data row's [FAIL] already reports it, and the check reading this result fails on the text
    static string B6Trade(BattlefieldScript s, int worn, params BattlefieldScript[] zone)
    {
        if ((zone.Length == 0 ? new[] { s } : zone).Any(c => c.Data.RequiredItems?.WornMessage == null))
            return "no worn message";
        int item = s.Data.RequiredItems.Items[0];
        var (q, p) = C3Q1Ctx(s, s.Data.EntryNpcs[0]);
        p.MainLevel = 75;
        p.QuestStatuses[$"{QuestLog.Outlands}/DIVINE_MIGHT"] = QuestStatus.Accepted;
        var trade = new BattlefieldPlayerFake();
        trade.TradeItems[item] = 1;
        q.Trade = trade;
        var e = (BattlefieldEngineFake)q.Engine;
        var contents = (zone.Length == 0 ? new[] { s } : zone).Select(c =>
        {
            var r = c.Data.RequiredItems;
            e.Texts[$"{c.Data.ZoneId}:{r.WornMessage.Value.Name}"] = 300;
            int text = e.Text(c.Data.ZoneId, r.WornMessage.Value.Name).Value;
            return new BattlefieldContentFake(c)
            {
                WornMessage = r.WornMessageArgs == null ? text : null,
                WornMessageTable = r.WornMessageArgs == null
                    ? null
                    : new[] { text }.Concat(r.WornMessageArgs).ToArray(),
            };
        }).ToList();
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

    // the C# framework's onEntryTrade on the content alone in its zone: the item worn (1 of its 1 use): the worn
    // text with 0, 0, 0, the item (battlefield.lua's last arm) or the file's message table, no menu
    // (requiredItems:worn); not worn: the menu with the content's index bit
    static void RunC3B6Worn(BattlefieldScript s)
    {
        int item = s.Data.RequiredItems.Items[0];
        string args = s.Data.RequiredItems.WornMessageArgs == null
            ? $"0,0,0,{item}"
            : string.Join(",", s.Data.RequiredItems.WornMessageArgs);
        Check($"c3 B6: {s.Key}: the C# framework's onEntryTrade alone in the zone: the item worn: its worn text " +
              "(0, 0, 0, the item; or the file's table), no menu (requiredItems:worn); not worn: the menu (the " +
              "content's index bit)",
              $"none requiredItems:worn Player.MessageSpecial(300,{args})|" +
              $"event(32000,0,0,0,{1 << s.Data.Index},0,0,0,0)",
              $"{B6Trade(s, 1)}|{B6Trade(s, 0)}");
    }

    static string B6WornPair(BattlefieldScript first, BattlefieldScript second)
    {
        string got = B6Trade(second, 1, first, second);
        string tail = $" Player.MessageSpecial(300,0,0,0,{second.Data.RequiredItems.Items[0]})";
        return got.EndsWith(tail, StringComparison.Ordinal) ? got.Substring(0, got.Length - tail.Length) : got;
    }

    // Amphibian Assault's HandleDeath over fakes: Qull at 1000, the area's five mobs at its base + 0, 1, 2, 3 and 5
    // (base 1000 + (area - 1) * 6), each alive or dead as given (a missing one: no mob by that id); the
    // battlefield's and the engine's calls (B4AllDeathCalls' form)
    static string B6AmphibianDeath(int area, int[] alive, int[] missing = null)
    {
        var s = new QC.Battlefields.SacrificialChamber.AmphibianAssault();
        var bf = new BattlefieldViewFake { Id = s.Data.BattlefieldId, ArmouryCrate = 77, Area = area };
        var engine = new BattlefieldEngineFake();
        engine.Npcs[77] = new BattlefieldNpcFake { Id = 77, TargId = 7 };
        engine.ZoneMobIds[$"{QC.Zone.SacrificialChamber}:{QC.Mob.SacrificialChamber.QULL_THE_FALLSTOPPER}"] = 1000;
        for (int id = 1000; id < 1018; id++)
            if (missing == null || !missing.Contains(id))
                engine.MobsById[id] = new BattlefieldMobFake { Id = id, IsAlive = alive.Contains(id) };
        var q = new BattlefieldContextFake(s) { Battlefield = bf, Engine = engine };
        // null-safe: a removed allDeath leaves both call lists empty, so the checks fail instead of throwing
        s.Data.Groups[0].AllDeath?.Invoke(q, new BattlefieldMobFake { Id = 1 });
        return string.Join(",", bf.Calls) + "|" + string.Join(",", engine.Calls);
    }

    static void RunC3BfstandB6()
    {
        Console.WriteLine("\n== c3 B6: the twelve fights of six zones ==");
        var cases = new (BattlefieldScript S, string File, string Data, string Groups, string Loot, string Labels)[]
        {
            (new QC.Battlefields.ChamberOfOracles.EyeOfTheStorm(),
             "scripts/battlefields/Chamber_of_Oracles/eye_of_the_storm",
             "168 EYE_OF_THE_STORM 6 0 - 1800 6 0 SC_Entrance Shimmering_Circle 1178 168:A_CRACK_HAS_FORMED " +
             "168:ORB_IS_CRACKED - - - Radiant_Wyvern,Blizzard_Wyvern,Lightning_Wyvern,Chaos_Wyvern True False",
             "-",
             "65535:10000:24000 | 1124:10000 | 1122:10000 | 18373:1875,17998:1875,17938:1875,17579:1875,658:625," +
             "837:625,836:625,1110:625 | 18092:2500,19025:2000,19024:1500,19027:1500,4175:1250,4174:1250 | 0:1500," +
             "18089:1500,17999:1500,17790:1500,17246:1500,4902:500,4613:500,4748:500,4659:500,4774:500 | 645:550," +
             "737:560,644:560,738:550,702:560,700:560,703:550,942:550,823:560,830:560,1132:550,887:550,902:550," +
             "866:550,895:560,1465:560,4172:560,4173:560 | 0:3600,645:400,737:400,644:400,738:400,702:400,700:400," +
             "703:400,942:400,823:400,830:400,1132:400,887:400,902:400,866:400,895:400,1465:400 | 0:3000,1110:425," +
             "836:425,658:425,837:425,942:1400,844:2450,1132:1400",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Shimmering_Circle"),
            (new QC.Battlefields.ChamberOfOracles.LegionXiComitatensis(),
             "scripts/battlefields/Chamber_of_Oracles/legion_xi_comitatensis",
             "168 LEGION_XI_COMITATENSIS 6 60 - 1800 1 0 SC_Entrance Shimmering_Circle 1130 168:A_CRACK_HAS_FORMED " +
             "168:ORB_IS_CRACKED - - - Secutor_XI-XXXII,Retiarius_XI-XIX,Hoplomachus_XI-XXVI,Centurio_XI-I True False",
             "-",
             "65535:10000:18000 | 13148:2500,13159:2500,13149:2500,13158:2500 | 751:5000,4896:1000,4874:1000," +
             "4751:1000,4714:1000,4621:1000 | 751:5000,737:500,645:500,1262:500,1258:500,1255:500,1256:500,1259:500," +
             "1261:500,1260:500,1257:500 | 13152:2500,13156:2500,13154:2500,13151:2500 | 791:400,801:400,810:400," +
             "784:400,802:400,797:400,803:400,805:400,775:400,770:400,772:400,774:400,769:400,773:400,776:400," +
             "771:400,702:400,700:400,654:400,745:400,653:400,652:400,902:400,887:400,4173:200,4175:200x2",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Shimmering_Circle"),
            (new QC.Battlefields.ChamberOfOracles.ScarletKing(),
             "scripts/battlefields/Chamber_of_Oracles/the_scarlet_king",
             "168 SCARLET_KING 6 0 - 1800 7 0 SC_Entrance Shimmering_Circle 1180 168:A_CRACK_HAS_FORMED " +
             "168:ORB_IS_CRACKED - - - Purson True False",
             "-",
             "65535:10000:24000 | 1116:10000 | 1163:10000 | 18372:1875,18048:1875,17577:1875,17997:1875,658:625," +
             "837:625,836:625,1110:625 | 17825:2500,19026:1500,19024:1500,19027:2000,4175:1250,4174:1250 | 0:1500," +
             "17998:1500,18373:1500,17579:1500,17938:1500,4902:500,4613:500,4748:500,4659:500,4774:500 | 645:550," +
             "737:560,644:560,738:550,702:560,700:560,703:550,942:550,823:560,830:560,1132:550,887:550,902:550," +
             "866:550,895:560,1465:560,4172:560,4173:560 | 0:3600,645:400,737:400,644:400,738:400,702:400,700:400," +
             "703:400,942:400,823:400,830:400,1132:400,887:400,902:400,866:400,895:400,1465:400 | 0:3000,1110:435," +
             "836:435,658:435,837:435,942:1400,844:2450,1132:1400",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Shimmering_Circle"),
            (new QC.Battlefields.GhelsbaOutpost.PetrifyingPair(),
             "scripts/battlefields/Ghelsba_Outpost/petrifying_pair",
             "140 PETRIFYING_PAIR 3 30 - 900 3 1 Hut_Door - 1552 140:A_CRACK_HAS_FORMED 140:ORB_IS_CRACKED - - " +
             "KALAMAINU+2 Kalamainu,Kilioa True False",
             "-",
             "65535:10000:3000 | 852:10000 | 0:5000,852:5000 | 0:9000,13014:1000 | 15285:500,15271:500,15272:500," +
             "15276:500,15281:500,15282:500,15284:500,15273:500,15279:500,15275:500,15283:500,15278:500,15277:500," +
             "15280:500,15274:500,643:200,736:200,644:200,645:200,651:200,652:200,744:200,653:200,694:200,690:200," +
             "807:50,814:50,795:50,806:50,809:50,800:50,796:50,799:50,4132:100x2 | 17867:4500,4877:900,4878:900," +
             "4876:900,5070:950,4868:450,4751:450,4947:450,4116:500",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot"),
            (new QC.Battlefields.GhelsbaOutpost.ToadalRecall(),
             "scripts/battlefields/Ghelsba_Outpost/toadal_recall",
             "140 TOADAL_RECALL 6 30 - 1800 4 1 Hut_Door - 1552 140:A_CRACK_HAS_FORMED 140:ORB_IS_CRACKED - - " +
             "TOADPILLOW+4 Toadpillow,Toadsquab,Toadbolster,Toadcushion True False",
             "-",
             "65535:10000:4000 | 4386:2500,4373:2500,4375:2500,4374:2500 | 0:2500,12389:2500,12399:2500,12394:2500 | " +
             "0:2500,13667:2500,13671:2500,13663:2500 | 0:8000,643:200,736:200,644:200,645:200,651:200,652:200," +
             "744:200,653:200,694:200,690:200 | 0:5000,4386:1250,4373:1250,4375:1250,4374:1250 | 0:1000,1601:3000," +
             "1602:3000,1603:3000",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot"),
            (new QC.Battlefields.GhelsbaOutpost.WingsOfFury(),
             "scripts/battlefields/Ghelsba_Outpost/wings_of_fury",
             "140 WINGS_OF_FURY 3 20 - 900 2 1 Hut_Door - 1551 140:A_CRACK_HAS_FORMED 140:ORB_IS_CRACKED - - " +
             "COLO_COLO+3 Colo-colo,Furies True False",
             "-",
             "65535:10000:1500 | 749:2000,775:250,770:250,772:250,774:250,769:250,773:250,776:250,771:250,17786:750," +
             "17820:750,16687:750,17993:750,18170:750,18085:750,17571:750,16959:750x2 | 891:10000 | 0:3500," +
             "13548:1500,922:5000 | 4900:2500,4744:2500,4745:2500,4746:2500",
             "|essentialMobs:1,requiredItems:wear,requiredItems:worn,loot"),
            (new QC.Battlefields.JadeSepulcher.ShadowsOfTheMind(),
             "scripts/battlefields/Jade_Sepulcher/Shadows_of_the_Mind",
             "67 SHADOWS_OF_THE_MIND 6 0 - 1800 1 0 _1v0 _1v1,_1v2,_1v3 - 808 True 67:IMPERIAL_ORDER_BREAKS - - True " +
             "False",
             "mobs=Phantom_Puk;superlink=-;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated | " +
             "mobs=Phantom_Puk_Clone;superlink=-;superlinkGroup=-;spawned=false",
             "65535:50:12000 | 4211:50,4213:50,4207:50,4209:50 | 1886:50,1656:50,2146:50,935:50 | 4751:70,4736:70," +
             "4760:50,4868:50,4654:50,4818:50,4750:50,4780:50 | 2319:50 | 2148:50 | 0:140,17720:30,18026:30,15528:30," +
             "18114:30 | 0:140,1765:50,830:50,1615:30,2289:30,1829:10,2288:10,1132:10,1415:10 | 883:50,903:50,685:50," +
             "2228:50",
             "|group:1:allDeath,requiredKeyItems,loot,exit:_1v1,exit:_1v2,exit:_1v3"),
            (new QC.Battlefields.JadeSepulcher.MakingAMockery(),
             "scripts/battlefields/Jade_Sepulcher/making_a_mockery",
             "67 MAKING_A_MOCKERY 6 60 - 1800 0 0 _1v0 _1v1,_1v2,_1v3 - 807 True 67:IMPERIAL_ORDER_BREAKS - " +
             "Mocking_Colibri True False",
             "-",
             "65535:50:8000 | 4205:50,4203:50,4199:50,4201:50 | 2301:70,2309:50,1887:30,703:30 | 4765:50,5074:50," +
             "5030:50,4812:50,4822:50,4816:50,4903:50,4902:50,2245:10,2249:10,2257:10 | 2318:50 | 2150:50 | 0:140," +
             "645:50,902:50,2006:30,1636:30,670:10,2308:10 | 0:140,16217:30,14944:30,17718:30,15976:30 | 738:100," +
             "645:100,646:50,739:30,902:30",
             "|essentialMobs:1,requiredKeyItems,loot,exit:_1v1,exit:_1v2,exit:_1v3"),
            (new QC.Battlefields.LaloffAmphitheater.DivineMight(),
             "scripts/battlefields/LaLoff_Amphitheater/divine_might",
             "180 DIVINE_MIGHT 18 0 MAX_LEVEL 1800 5 0 qm1_1,qm1_2,qm1_3,qm1_4,qm1_5 - 1550 180:THE_SEAL_FADES " +
             "180:INK_HAS_FADED 1550 - - - False True",
             "ids=ARK_ANGEL_HM~24+ARK_ANGEL_MR~22+ARK_ANGEL_EV~16+ARK_ANGEL_TT~14+ARK_ANGEL_GK~12/ARK_ANGEL_HM~32+" +
             "ARK_ANGEL_MR~30+ARK_ANGEL_EV~24+ARK_ANGEL_TT~22+ARK_ANGEL_GK~20/ARK_ANGEL_HM~40+ARK_ANGEL_MR~38+" +
             "ARK_ANGEL_EV~32+ARK_ANGEL_TT~30+ARK_ANGEL_GK~28;superlink=true;superlinkGroup=-;spawned=-;allDeath=won " +
             "| ids=ARK_ANGEL_MR~23/ARK_ANGEL_MR~31/ARK_ANGEL_MR~39;superlink=-;superlinkGroup=-;spawned=false | " +
             "ids=ARK_ANGEL_MR~24/ARK_ANGEL_MR~32/ARK_ANGEL_MR~40;superlink=-;superlinkGroup=-;spawned=false | " +
             "ids=ARK_ANGEL_GK~13/ARK_ANGEL_GK~21/ARK_ANGEL_GK~29;superlink=-;superlinkGroup=-;spawned=false",
             "",
             "EntryRequirement|hook:EntryRequirement,group:1:allDeath,requiredItems:wear,requiredItems:worn"),
            (new QC.Battlefields.SacrificialChamber.AmphibianAssault(),
             "scripts/battlefields/Sacrificial_Chamber/amphibian_assault",
             "163 AMPHIBIAN_ASSAULT 6 60 - 1800 2 0 _4j0 _4j2,_4j3,_4j4 1130 163:A_CRACK_HAS_FORMED " +
             "163:ORB_IS_CRACKED - - QULL_THE_FALLSTOPPER+4,QULL_THE_FALLSTOPPER+10,QULL_THE_FALLSTOPPER+16 - True " +
             "False",
             "ids=QULL_THE_FALLSTOPPER+QULL_THE_FALLSTOPPER~1+QULL_THE_FALLSTOPPER~2+QULL_THE_FALLSTOPPER~3/" +
             "QULL_THE_FALLSTOPPER~6+QULL_THE_FALLSTOPPER~7+QULL_THE_FALLSTOPPER~8+QULL_THE_FALLSTOPPER~9/" +
             "QULL_THE_FALLSTOPPER~12+QULL_THE_FALLSTOPPER~13+QULL_THE_FALLSTOPPER~14+QULL_THE_FALLSTOPPER~15;" +
             "superlink=-;superlinkGroup=1;spawned=-;allDeath=handleDeath | ids=QULL_THE_FALLSTOPPER~5/" +
             "QULL_THE_FALLSTOPPER~11/QULL_THE_FALLSTOPPER~17;superlink=true;superlinkGroup=-;spawned=false;" +
             "allDeath=handleDeath",
             "65535:10000:18000 | 13152:2500,13155:2500,13150:2500,13160:2500 | 751:5000,4896:1000,4874:1000," +
             "4751:1000,4714:1000,4621:1000 | 751:5000,737:500,645:500,1262:500,1258:500,1255:500,1256:500,1261:500," +
             "1259:500,1260:500,1257:500 | 13156:2000,13154:2000,13148:2000,13151:2000,13158:2000 | 791:400,801:400," +
             "810:400,784:400,802:400,797:400,803:400,805:400,775:400,770:400,772:400,774:400,769:400,773:400," +
             "776:400,771:400,702:400,700:400,654:400,745:400,653:400,652:400,902:400,887:400,4173:200,4175:200x2",
             "|group:1:allDeath,group:2:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:_4j2,exit:_4j3," +
             "exit:_4j4"),
            (new QC.Battlefields.SacrificialChamber.JungleBoogymen(),
             "scripts/battlefields/Sacrificial_Chamber/jungle_boogymen",
             "163 JUNGLE_BOOGYMEN 6 60 - 1800 1 0 _4j0 _4j2,_4j3,_4j4 1130 163:A_CRACK_HAS_FORMED 163:ORB_IS_CRACKED " +
             "- - SABLE_TONGUED_GONBERRY+4,SABLE_TONGUED_GONBERRY+11,SABLE_TONGUED_GONBERRY+18 - True False",
             "ids=SABLE_TONGUED_GONBERRY+SABLE_TONGUED_GONBERRY~1+SABLE_TONGUED_GONBERRY~2+SABLE_TONGUED_GONBERRY~3/" +
             "SABLE_TONGUED_GONBERRY~7+SABLE_TONGUED_GONBERRY~8+SABLE_TONGUED_GONBERRY~9+SABLE_TONGUED_GONBERRY~10/" +
             "SABLE_TONGUED_GONBERRY~14+SABLE_TONGUED_GONBERRY~15+SABLE_TONGUED_GONBERRY~16+" +
             "SABLE_TONGUED_GONBERRY~17;superlink=true;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated " +
             "| ids=SABLE_TONGUED_GONBERRY~5/SABLE_TONGUED_GONBERRY~12/SABLE_TONGUED_GONBERRY~19;superlink=-;" +
             "superlinkGroup=-;spawned=- | ids=SABLE_TONGUED_GONBERRY~6/SABLE_TONGUED_GONBERRY~13/" +
             "SABLE_TONGUED_GONBERRY~20;superlink=-;superlinkGroup=-;spawned=false",
             "65535:10000:18000 | 13153:2500,13156:2500,13157:2500,13161:2500 | 751:5000,4896:1000,4874:1000," +
             "4751:1000,4714:1000,4621:1000 | 751:5000,737:500,645:500,1262:500,1258:500,1255:500,1256:500,1261:500," +
             "1259:500,1260:500,1257:500 | 13155:2500,13148:2500,13151:2500,13158:2500 | 791:400,801:400,810:400," +
             "784:400,802:400,797:400,803:400,805:400,775:400,770:400,772:400,774:400,769:400,773:400,776:400," +
             "771:400,702:400,700:400,654:400,745:400,653:400,652:400,902:400,887:400,4173:200,4175:200x2",
             "|group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:_4j2,exit:_4j3,exit:_4j4"),
            (new QC.Battlefields.ThroneRoom.KindredSpirits(),
             "scripts/battlefields/Throne_Room/kindred_spirits",
             "165 KINDRED_SPIRITS 6 60 - 1800 2 0 _4l1 _4l2,_4l3,_4l4 1130 165:A_CRACK_HAS_FORMED 165:ORB_IS_CRACKED " +
             "- - GRAND_MARQUIS_CHOMIEL+4,GRAND_MARQUIS_CHOMIEL+11,GRAND_MARQUIS_CHOMIEL+18 - True False",
             "ids=GRAND_MARQUIS_CHOMIEL+GRAND_MARQUIS_CHOMIEL~1+GRAND_MARQUIS_CHOMIEL~2+GRAND_MARQUIS_CHOMIEL~3/" +
             "GRAND_MARQUIS_CHOMIEL~7+GRAND_MARQUIS_CHOMIEL~8+GRAND_MARQUIS_CHOMIEL~9+GRAND_MARQUIS_CHOMIEL~10/" +
             "GRAND_MARQUIS_CHOMIEL~14+GRAND_MARQUIS_CHOMIEL~15+GRAND_MARQUIS_CHOMIEL~16+GRAND_MARQUIS_CHOMIEL~17;" +
             "superlink=true;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated | " +
             "ids=GRAND_MARQUIS_CHOMIEL~5/GRAND_MARQUIS_CHOMIEL~12/GRAND_MARQUIS_CHOMIEL~19;superlink=-;" +
             "superlinkGroup=-;spawned=- | ids=GRAND_MARQUIS_CHOMIEL~6/GRAND_MARQUIS_CHOMIEL~13/" +
             "GRAND_MARQUIS_CHOMIEL~20;superlink=-;superlinkGroup=-;spawned=false",
             "65535:10000:18000 | 17574:500,17647:500,17615:500,17429:500,17648:500,17430:500,16726:500,17379:500," +
             "16684:500,17190:500,17491:500,16788:500,17235:800,18172:800,17822:800,17788:800,18087:800x3 | 791:400," +
             "801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400,770:400,772:400,774:400,769:400," +
             "773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400,652:400,902:400,887:400,4173:200," +
             "4175:200 | 4749:2500,4754:2500,5030:2500,4897:2500 | 886:10000",
             "|group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:_4l2,exit:_4l3,exit:_4l4"),
        };
        foreach (var (s, file, data, groups, loot, labels) in cases)
        {
            string key = s.Key;
            Check($"c3 B6: {key}: validates clean, its key and LegacyPath",
                  $"|battlefield.{s.ConstName.ToLowerInvariant()}|{file}",
                  string.Join("; ", BattlefieldScriptValidator.Validate(s)) + $"|{key}|{s.LegacyPath}");
            Check($"c3 B6: {key}: the data against {file}.lua's text", data, B6Data(s));
            var d = s.Data;
            var k = d.RequiredKeyItems;
            // the files set only the fields of the data row (gen_checks.py refuses a file that sets more)
            Check($"c3 B6: {key}: the fields the file leaves out are Battlefield:new's defaults",
                  "0 0 False True True True 5 False False - - 0 0 0 0 0 0 False False False False False",
                  $"{d.Title} {d.GrantXP} {d.GrantXPLockout} {d.AllowSubjob} {d.HasWipeGrace} {d.ShowTimer} " +
                  $"{d.DelayToExit} {d.IsMission} {d.CleanupDebuffs} {(d.LossEventParams == null ? "-" : "set")} " +
                  $"{(d.AllowedAreas == null ? "-" : "set")} {d.CsParam7 + d.CsParam8} {d.Paths.Count} " +
                  $"{d.ProxyFields.Count} {d.OnEventUpdate.Count} {d.OnEventFinish.Count} {d.Callbacks.Count} " +
                  $"{d.RequiredItems?.Keep ?? false} {k != null && k.Keep} {k?.MessageArgs != null} " +
                  $"{k?.DeleteMessage != null} {d.Experimental}");
            if (d.RequiredItems != null && d.RequiredItems.Items.Length > 0) RunC3B6Worn(s);
            Check($"c3 B6: {key}: the groups against the file's content.groups", groups, B6Groups(s));
            Check($"c3 B6: {key}: the loot against the file's content.loot (ids through scripts/enum/item.lua, the " +
                  "named weights through xi.loot.weight)", loot, C2BLoot(d));
            Check($"c3 B6: {key}: the hooks it overrides; its coverage labels", labels,
                  $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
                  string.Join(",", s.CoverageLabels()));
        }

        // the two fights whose worn arm no trace reaches (their waivers): the same orb's earlier content in the
        // zone's order takes the cracked orb's trade (onEntryTrade stops at the first content requiring the items
        // with a worn message); this content's own arm is pinned by RunC3B6Worn above
        foreach (var (first, second) in new (BattlefieldScript, BattlefieldScript)[]
        {
            (new QC.Battlefields.GhelsbaOutpost.PetrifyingPair(), new QC.Battlefields.GhelsbaOutpost.ToadalRecall()),
            (new QC.Battlefields.SacrificialChamber.AmphibianAssault(),
             new QC.Battlefields.SacrificialChamber.JungleBoogymen()),
        })
            Check($"c3 B6: {second.Key}: its worn arm is shadowed: with {first.Key} before it in the zone's order " +
                  "(the same orb), the cracked orb's trade reaches the first's worn arm only",
                  $"none {first.Key}:requiredItems:worn {second.Key}:-", B6WornPair(first, second));

        // Amphibian Assault's handleDeath (amphibian_assault.lua): the area's base is QULL_THE_FALLSTOPPER +
        // (area - 1) * 6; any of +0, +1, +2, +3 and +5 alive: nothing; else handleAllMonstersDefeated (a missing mob
        // counts as dead: the Lua's 'mob and mob:isAlive()')
        var amphibian = new QC.Battlefields.SacrificialChamber.AmphibianAssault();
        string win = B4AllDeathCalls(amphibian, (q, m) => q.Framework.HandleAllMonstersDefeated(m));
        Check("c3 B6: battlefield.amphibian_assault: handleDeath in area 1: all five dead: the win (the crate put in " +
              "and shown, its listener added); +0, +1, +2, +3 or +5 alive alone: nothing; +4 (the crate's id) alive: " +
              "the win",
              $"{win} / | / | / | / | / | / {win}",
              string.Join(" / ", new[]
              {
                  B6AmphibianDeath(1, new int[0]), B6AmphibianDeath(1, new[] { 1000 }),
                  B6AmphibianDeath(1, new[] { 1001 }), B6AmphibianDeath(1, new[] { 1002 }),
                  B6AmphibianDeath(1, new[] { 1003 }), B6AmphibianDeath(1, new[] { 1005 }),
                  B6AmphibianDeath(1, new[] { 1004 }),
              }));
        Check("c3 B6: battlefield.amphibian_assault: handleDeath: no mob by an id counts as dead: the wyvern " +
              "missing: the win; all five missing: the win; the wyvern missing and +0 alive: nothing",
              $"{win} / {win} / |",
              $"{B6AmphibianDeath(1, new int[0], new[] { 1005 })} / " +
              $"{B6AmphibianDeath(1, new int[0], new[] { 1000, 1001, 1002, 1003, 1005 })} / " +
              $"{B6AmphibianDeath(1, new[] { 1000 }, new[] { 1005 })}");
        Check("c3 B6: battlefield.amphibian_assault: handleDeath reads the battlefield's own area: area 2 with area " +
              "1's six alive: the win; its +0 (1006) or +5 (1011) alive: nothing; area 3's +5 (1017) alive: nothing",
              $"{win} / | / | / |",
              $"{B6AmphibianDeath(2, new[] { 1000, 1001, 1002, 1003, 1004, 1005 })} / " +
              $"{B6AmphibianDeath(2, new[] { 1006 })} / {B6AmphibianDeath(2, new[] { 1011 })} / " +
              $"{B6AmphibianDeath(3, new[] { 1017 })}");

        // Divine Might's entryRequirement (divine_might.lua): DIVINE_MIGHT or DIVINE_MIGHT_REPEAT (Outlands) at least
        // accepted, for the registrant and the others alike
        var divine = new QC.Battlefields.LaloffAmphitheater.DivineMight();
        string Entry(string quest, QuestStatus status, bool registrant)
        {
            var (q, p) = C3Q1Ctx(divine, "qm1_1");
            if (quest != null) p.QuestStatuses[$"{QuestLog.Outlands}/{quest}"] = status;
            return divine.EntryRequirement(q, registrant).ToString();
        }
        Check("c3 B6: battlefield.divine_might: entryRequirement: neither quest: false; Divine Might accepted, " +
              "completed; Divine Might (Repeat) accepted, completed: true each alone; as no registrant the same",
              "False True True True True False True",
              string.Join(" ", Entry(null, 0, true), Entry("DIVINE_MIGHT", QuestStatus.Accepted, true),
                  Entry("DIVINE_MIGHT", QuestStatus.Completed, true),
                  Entry("DIVINE_MIGHT_REPEAT", QuestStatus.Accepted, true),
                  Entry("DIVINE_MIGHT_REPEAT", QuestStatus.Completed, true), Entry(null, 0, false),
                  Entry("DIVINE_MIGHT_REPEAT", QuestStatus.Accepted, false)));

        // the Jade Sepulcher key items (onlyInitiator, message IMPERIAL_ORDER_BREAKS): the registrant must hold it,
        // the others need not; on entry the initiator's is used up with the message, another member's is kept
        foreach (BattlefieldScript s in new BattlefieldScript[]
        {
            new QC.Battlefields.JadeSepulcher.ShadowsOfTheMind(), new QC.Battlefields.JadeSepulcher.MakingAMockery(),
        })
        {
            // null-safe: with the key items removed, -1 (the data row's [FAIL] reports it; these checks fail too)
            var kis = s.Data.RequiredKeyItems?.Items;
            int ki = kis != null && kis.Count > 0 && kis[0].Ids?.Length > 0 ? kis[0].Ids[0] : -1;
            string Req(bool registrant, bool held)
            {
                var (q, p) = C3Q1Ctx(s, "_1v0");
                if (held) p.KeyItems[ki] = true;
                return q.Framework.CheckRequirements(registrant).ToString();
            }
            Check($"c3 B6: {s.Key}: checkRequirements: the registrant with the key item: true, without: false; " +
                  "another member without it: true (onlyInitiator)",
                  "True False True", $"{Req(true, true)} {Req(true, false)} {Req(false, false)}");
            string Enter(int charId)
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
            string first = $"Player.SetLocalVar(battlefieldID,{s.Data.BattlefieldId}),";
            string tail = $"Player.MessageSpecial(101,0,{s.Data.Index}),Player.MessageSpecial(102,0,0,0,6)," +
                          "Player.MessageSpecial(103,0,0,0,30)";
            Check($"c3 B6: {s.Key}: onBattlefieldEnter: the initiator's key item deleted with IMPERIAL_ORDER_BREAKS " +
                  "(the key item); another member's kept, no message",
                  $"{first}Player.DelKeyItem({ki}),Player.MessageSpecial(100,{ki}),{tail} / {first}{tail}",
                  $"{Enter(7)} / {Enter(8)}");
        }

        Check("c3 B6: LootWeight against xi.loot.weight (battlefield.lua:49-58): EXTREMELY_LOW, VERY_LOW, LOW, " +
              "NORMAL, HIGH, VERY_HIGH, EXTREMELY_HIGH",
              "2 10 30 50 70 100 140",
              string.Join(" ", QC.Battlefields.LootWeight.ExtremelyLow, QC.Battlefields.LootWeight.VeryLow,
                  QC.Battlefields.LootWeight.Low, QC.Battlefields.LootWeight.Normal, QC.Battlefields.LootWeight.High,
                  QC.Battlefields.LootWeight.VeryHigh, QC.Battlefields.LootWeight.ExtremelyHigh));
    }
}
