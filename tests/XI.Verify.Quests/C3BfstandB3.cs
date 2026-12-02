// XI.Verify.Quests -- quest rework C3, branch B3 (Standalone): the thirteen orb fights of Horlais Peak. The data of
// each against its Lua file's (the expected rows below were read from each file's text at the Lua commit by a script,
// gen_checks.py over b3lua.py, with the items resolved through scripts/enum/item.lua, not from the port: the port's
// items go through Ids/Item.g.cs), Battlefield:new's defaults for the fields no file sets, the groups (each allDeath
// against the framework's handleAllMonstersDefeated over the same fakes), the loot, the coverage labels, the worn arm
// of each and the four shadowed by the same orb's earlier fight. The helpers are B4's (C3BfstandB4.cs: B4Data,
// B4Groups, B4Trade, B4WornPair), which take any battlefield.
using System;
using System.Linq;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // the C# framework's onEntryTrade on the content alone in its zone: the orb worn (1 of its 1 use): ORB_IS_CRACKED
    // with the item, no menu (requiredItems:worn); not worn: the menu with the content's index bit
    static void RunC3B3Worn(BattlefieldScript s)
    {
        int item = s.Data.RequiredItems?.Items?.FirstOrDefault() ?? -1; // B4Trade's marker fails the check then
        Check($"c3 B3: {s.Key}: the C# framework's onEntryTrade alone in the zone: the orb worn: ORB_IS_CRACKED with " +
              "0, 0, 0, the item (one use: battlefield.lua's last arm), no menu (requiredItems:worn); not worn: the " +
              "menu (the content's index bit)",
              $"none requiredItems:worn Player.MessageSpecial(300,0,0,0,{item})|" +
              $"event(32000,0,0,0,{1 << s.Data.Index},0,0,0,0)",
              $"{B4Trade(s, 1)}|{B4Trade(s, 0)}");
    }

    static void RunC3BfstandB3()
    {
        Console.WriteLine("\n== c3 B3: Horlais Peak, the thirteen orb fights ==");
        var cases = new (BattlefieldScript S, string File, string Data, string Groups, string Loot, string Labels)[]
        {
            (new QC.Battlefields.HorlaisPeak.CarapaceCombatants(),
             "scripts/battlefields/Horlais_Peak/carapace_combatants",
             $"{QC.Zone.HorlaisPeak} CARAPACE_COMBATANTS 3 30 900 8 BC_Entrance Burning_Circle 1552 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Pilwiz,Bisan",
             "-",
             "65535:10000:3000 | 889:10000 | 0:5000,894:5000x2 | 15285:500,15271:500,15272:500,15276:500," +
             "15281:500,15282:500,15284:500,15273:500,15279:500,15275:500,15283:500,15278:500,15277:500,15280:500," +
             "15274:500,643:200,736:200,644:200,645:200,651:200,652:200,744:200,653:200,694:200,690:200,807:50," +
             "814:50,795:50,806:50,809:50,800:50,796:50,799:50,4132:100 | 14735:500,14734:500,14730:500,14736:500," +
             "13437:500,14731:500,14738:500,13435:500,14729:500,14733:500,14732:500,13439:500,13438:500,13436:500," +
             "14737:500,643:200,736:200,644:200,645:200,651:200,652:200,744:200,653:200,694:200,690:200,807:50," +
             "814:50,795:50,806:50,809:50,800:50,796:50,799:50,4132:100 | 17873:4500,4877:900,4878:900,4753:900," +
             "4751:450,4947:450,4868:450,5070:950,4116:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.ContaminatedColosseum(),
             "scripts/battlefields/Horlais_Peak/contaminated_colosseum",
             $"{QC.Zone.HorlaisPeak} CONTAMINATED_COLOSSEUM 6 0 1800 17 BC_Entrance Burning_Circle 1180 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Evil_Oscar",
             "-",
             "65535:10000:24000 | 837:10000 | 17827:2500,17451:2500,17793:2500,17589:2500 | 920:1000,1013:3000," +
             "13402:1000,19027:1000,19025:1000,19026:2000 | 655:2500,747:2500,13182:5000 | 15325:2500,14872:2500," +
             "15181:2500,15387:2500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500," +
             "830:500,1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | " +
             "1110:625,836:625,658:625,837:625,942:2000,844:3500,1132:2000",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.DismembermentBrigade(),
             "scripts/battlefields/Horlais_Peak/dismemberment_brigade",
             $"{QC.Zone.HorlaisPeak} DISMEMBERMENT_BRIGADE 6 60 1800 2 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED ARMSMASTER_DEKBUK+6," +
             $"ARMSMASTER_DEKBUK+13,ARMSMASTER_DEKBUK+20 -",
             "ids=ARMSMASTER_DEKBUK+ARMSMASTER_DEKBUK~1+ARMSMASTER_DEKBUK~2+ARMSMASTER_DEKBUK~3+" +
             "ARMSMASTER_DEKBUK~4+ARMSMASTER_DEKBUK~5/ARMSMASTER_DEKBUK~7+ARMSMASTER_DEKBUK~8+ARMSMASTER_DEKBUK~9+" +
             "ARMSMASTER_DEKBUK~10+ARMSMASTER_DEKBUK~11+ARMSMASTER_DEKBUK~12/ARMSMASTER_DEKBUK~14+" +
             "ARMSMASTER_DEKBUK~15+ARMSMASTER_DEKBUK~16+ARMSMASTER_DEKBUK~17+ARMSMASTER_DEKBUK~18+" +
             "ARMSMASTER_DEKBUK~19;superlink=true;superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated",
             "65535:10000:18000 | 16684:2500,17190:2500,17648:2500,17379:2500 | 791:400,801:400,810:400,784:400," +
             "802:400,797:400,803:400,805:400,775:400,770:400,772:400,774:400,769:400,773:400,776:400,771:400," +
             "702:400,701:400,700:400,654:400,745:400,653:400,652:400,902:400,887:400 | 13403:4000,13555:4000," +
             "13128:2000 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400,770:400," +
             "772:400,774:400,769:400,773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400,652:400," +
             "902:400,887:400,4173:400 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400,775:400," +
             "770:400,772:400,774:400,769:400,773:400,776:400,771:400,702:400,700:400,654:400,745:400,653:400," +
             "652:400,902:400,887:400,4175:400 | 791:400,801:400,810:400,784:400,802:400,797:400,803:400,805:400," +
             "775:400,770:400,772:400,774:400,769:400,773:400,776:400,771:400,701:400,702:400,700:400,654:400," +
             "745:400,653:400,652:400,902:400,887:400",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.DoubleDragonian(), "scripts/battlefields/Horlais_Peak/double_dragonian",
             $"{QC.Zone.HorlaisPeak} DOUBLE_DRAGONIAN 6 0 1800 15 BC_Entrance Burning_Circle 1175 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Dragonian_Berzerker," +
             $"Dragonian_Minstrel",
             "-",
             "65535:10000:24000 | 18378:2500,17699:2500,17509:2500,18005:2500 | 0:7000,4486:1500,4272:1500x2 | " +
             "0:6000,19026:1500,19024:1500,19025:1000 | 14764:5000,655:2500,747:2500 | 17700:2500,18006:2500," +
             "17842:2500,14762:2500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500," +
             "830:500,1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | " +
             "1110:625,836:625,658:625,837:625,942:2000,844:3500,1132:2000",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.DroppingLikeFlies(),
             "scripts/battlefields/Horlais_Peak/dropping_like_flies",
             $"{QC.Zone.HorlaisPeak} DROPPING_LIKE_FLIES 6 30 1800 10 BC_Entrance Burning_Circle 1552 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Huntfly,Houndfly",
             "-",
             "65535:10000:4000 | 846:10000 | 0:6500,12486:3500 | 0:2500,12400:2500,12395:2500,12390:2500 | 0:2500," +
             "13659:2500,13668:2500,13662:2500 | 0:8000,643:200,736:200,644:200,645:200,651:200,652:200,744:200," +
             "653:200,694:200,690:200 | 807:1250,814:1250,795:1250,806:1250,809:1250,800:1250,796:1250,799:1250 | " +
             "17863:5000,5070:2000,4868:1000,4947:1000,4751:1000 | 1601:10000 | 0:9000,1602:500,4257:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.EyeOfTheTiger(), "scripts/battlefields/Horlais_Peak/eye_of_the_tiger",
             $"{QC.Zone.HorlaisPeak} EYE_OF_THE_TIGER 3 50 900 13 BC_Entrance Burning_Circle 1177 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Gerjis",
             "-",
             "65535:10000:8000 | 884:10000x2 | 0:4000,5152:2000,4272:2000,4377:2000 | 0:7000,1012:3000 | " +
             "15148:620,15149:620,15150:620,15151:620,14842:620,14844:620,14845:620,14843:620,13677:620,13676:620," +
             "13678:620,13679:620,13169:620,13166:620,13168:620,13167:620x2 | 700:400,702:400,703:400,644:400," +
             "737:400,645:400,738:400,653:400,745:400,654:400,746:400,895:400,887:400,902:400,866:400,859:400," +
             "1116:400,1122:400,4814:400,4818:400,4621:400,4719:400,4896:400,4902:400,4172:200,4174:200",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.HornsOfWar(), "scripts/battlefields/Horlais_Peak/horns_of_war",
             $"{QC.Zone.HorlaisPeak} HORNS_OF_WAR 18 0 1800 11 BC_Entrance Burning_Circle 1553 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Chlevnik",
             "-",
             "65535:1000:32000 | 3341:10000 | 1441:2500,17939:1250,17823:1250,18173:1250,17694:1250,17464:1250," +
             "18351:1250 | 1442:2500,17789:1250,17838:1250,18088:1250,18211:1250,17578:1250,17695:1250 | 860:5500," +
             "883:4000,17108:500 | 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500," +
             "830:500,1132:500,887:500,902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | " +
             "1527:2500,883:3000,4199:1125,4201:1125,4205:1125,4203:1125 | 4209:1250,4207:1250,4211:1250," +
             "4213:1250,785:625,804:625,786:625,787:625,17840:2500 | 4135:2500,4119:2500,4173:2500,4175:2500 | " +
             "1110:625,836:625,658:625,837:625,942:2000,844:3500,1132:2000 | 722:1000,1446:2500,703:6000,831:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.HostileHerbivores(),
             "scripts/battlefields/Horlais_Peak/hostile_herbivores",
             $"{QC.Zone.HorlaisPeak} HOSTILE_HERBIVORES 6 50 1800 4 BC_Entrance Burning_Circle 1177 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Fighting_Sheep",
             "-",
             "13251:1000,13254:1000,13253:1000,13255:1000,13252:1000,13256:1000,13259:1000,13258:1000,13260:1000," +
             "13257:1000 | 13292:625,13287:625,13300:625,13298:625,13293:625,13289:625,13286:625,13294:625," +
             "13296:625,13299:625,13290:625,13295:625,13288:625,13291:625,13297:625,13447:625 | 0:5000,4172:2500," +
             "4174:2500 | 4818:500,4814:500,4621:500,4719:500,4902:500,700:500,702:500,703:500,1414:500,653:500," +
             "745:500,654:500,746:500,859:500,1116:500,1122:500,895:500,902:500,887:500,866:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.ShootingFish(), "scripts/battlefields/Horlais_Peak/shooting_fish",
             $"{QC.Zone.HorlaisPeak} SHOOTING_FISH 3 20 900 9 BC_Entrance Burning_Circle 1551 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Sniper_Pugil," +
             $"Archer_Pugil",
             "-",
             "65535:10000:1500 | 749:2000,775:250,774:250,776:250,772:250,771:250,770:250,769:250,773:250," +
             "17202:750,17462:750,18171:750,17271:750,17519:750,18209:750,17692:750,18045:750x2 | 4484:10000 | " +
             "0:5000,4484:2500,868:2500 | 4857:3500,4984:3500,4900:2500,4869:500 | 1601:10000 | 0:9500,1602:500",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.ShotsInTheDark(), "scripts/battlefields/Horlais_Peak/shots_in_the_dark",
             $"{QC.Zone.HorlaisPeak} SHOTS_IN_THE_DARK 3 60 900 14 BC_Entrance Burning_Circle 1130 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Orcish_Onager",
             "-",
             "65535:10000:15000 | 14661:5000,14664:5000 | 13687:6500,14870:3500 | 749:6000,748:3000,751:1000x4 | " +
             "769:400,771:400,770:400,772:400,773:400,774:400,776:400,775:400,791:400,801:400,810:400,784:400," +
             "802:400,797:400,803:400,805:400,700:400,702:400,652:400,653:400,745:400,654:400,4173:600,4175:600 | " +
             "4224:10000x3",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.TailsOfWoe(), "scripts/battlefields/Horlais_Peak/tails_of_woe",
             $"{QC.Zone.HorlaisPeak} TAILS_OF_WOE 6 40 1800 1 BC_Entrance Burning_Circle 1131 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED HELLTAIL_HARRY+8," +
             $"HELLTAIL_HARRY+17,HELLTAIL_HARRY+26 -",
             "ids=HELLTAIL_HARRY+HELLTAIL_HARRY~1+HELLTAIL_HARRY~2+HELLTAIL_HARRY~3+HELLTAIL_HARRY~4+" +
             "HELLTAIL_HARRY~5+HELLTAIL_HARRY~6+HELLTAIL_HARRY~7/HELLTAIL_HARRY~9+HELLTAIL_HARRY~10+" +
             "HELLTAIL_HARRY~11+HELLTAIL_HARRY~12+HELLTAIL_HARRY~13+HELLTAIL_HARRY~14+HELLTAIL_HARRY~15+" +
             "HELLTAIL_HARRY~16/HELLTAIL_HARRY~18+HELLTAIL_HARRY~19+HELLTAIL_HARRY~20+HELLTAIL_HARRY~21+" +
             "HELLTAIL_HARRY~22+HELLTAIL_HARRY~23+HELLTAIL_HARRY~24+HELLTAIL_HARRY~25;superlink=true;" +
             "superlinkGroup=-;spawned=-;allDeath=handleAllMonstersDefeated",
             "65535:10000:6000 | 13238:5000,748:250,749:250,775:250,770:250,772:250,774:250,769:250,773:250," +
             "776:250,771:250,811:250,793:250,790:250,808:250,792:250,788:250,815:250,798:250,699:250,4174:250 | " +
             "13554:5000,748:250,749:250,775:250,770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250," +
             "793:250,790:250,808:250,792:250,788:250,815:250,798:250,699:250,4172:250 | 13553:5000,748:250," +
             "749:250,775:250,770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250,793:250,790:250," +
             "808:250,792:250,788:250,815:250,798:250,701:250,699:250 | 13625:5000,748:250,749:250,775:250," +
             "770:250,772:250,774:250,769:250,773:250,776:250,771:250,811:250,793:250,790:250,808:250,792:250," +
             "788:250,815:250,798:250,701:250,699:250 | 4858:500,4717:3000,4947:1500,4896:1500,4874:500,4751:1500," +
             "4714:1500x2",
             "group:1:allDeath,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.TodaysHoroscope(), "scripts/battlefields/Horlais_Peak/todays_horoscope",
             $"{QC.Zone.HorlaisPeak} TODAYS_HOROSCOPE 6 0 1800 16 BC_Entrance Burning_Circle 1178 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Aries",
             "-",
             "65535:10000:24000 | 18097:2500,18217:2500,17944:2500,18053:2500 | 911:3000,910:3000,19027:1000," +
             "19025:1000,19024:2000 | 655:2500,747:2500,13693:5000 | 15295:2500,12407:2500,14871:2500,15294:2500 |" +
             " 645:500,737:500,644:500,738:500,702:500,700:500,703:500,942:500,823:500,830:500,1132:500,887:500," +
             "902:500,866:500,895:500,1465:500,4172:500,4173:500,4174:500,4175:500 | 1110:625,836:625,658:625," +
             "837:625,942:2000,844:3500,1132:2000",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
            (new QC.Battlefields.HorlaisPeak.UnderObservation(), "scripts/battlefields/Horlais_Peak/under_observation",
             $"{QC.Zone.HorlaisPeak} UNDER_OBSERVATION 3 40 900 12 BC_Entrance Burning_Circle 1131 " +
             $"{QC.Zone.HorlaisPeak}:A_CRACK_HAS_FORMED {QC.Zone.HorlaisPeak}:ORB_IS_CRACKED - Sobbing_Eyes," +
             $"Compound_Eyes",
             "-",
             "65535:10000:5000 | 0:9000,13056:1000 | 18086:1000,18046:1000,18210:1000,18350:1000,15286:4000," +
             "775:100,770:100,772:100,774:100,769:100,773:100,776:100,771:100,811:100,793:100,790:100,808:100," +
             "792:100,788:100,815:100,798:100,749:100,701:100,699:100,4174:100 | 17696:1000,17936:1000,17693:1000," +
             "17573:1000,15287:4000,775:100,770:100,772:100,774:100,769:100,773:100,776:100,771:100,811:100," +
             "793:100,790:100,808:100,792:100,788:100,815:100,798:100,749:100,701:100,699:100,4172:100 | " +
             "4858:3000,4717:2000,4947:2000,748:3000 | 4896:2000,4874:1000,4751:2000,4714:2000,793:3000 | " +
             "939:10000 | 914:10000",
             "essentialMobs:1,requiredItems:wear,requiredItems:worn,loot,exit:Burning_Circle"),
        };
        foreach (var (s, file, data, groups, loot, labels) in cases)
        {
            string key = s.Key;
            Check($"c3 B3: {key}: validates clean, its key and LegacyPath",
                  $"|battlefield.{s.ConstName.ToLowerInvariant()}|{file}",
                  string.Join("; ", BattlefieldScriptValidator.Validate(s)) + $"|{key}|{s.LegacyPath}");
            Check($"c3 B3: {key}: the data against {file}.lua's text", data, B4Data(s));
            var d = s.Data;
            // the files set only zoneId, battlefieldId, maxPlayers, levelCap, timeLimit, index, entryNpc, exitNpc,
            // requiredItems and armouryCrates (gen_checks.py refuses a file that sets more)
            Check($"c3 B3: {key}: the fields the file leaves out are Battlefield:new's defaults",
                  "0 0 0 False - True False True True True 5 False False - - - 0 0 0 0 0 0 False False False",
                  $"{d.Area} {d.Title} {d.GrantXP} {d.GrantXPLockout} {d.LevelCapSetting ?? "-"} {d.AllowSubjob} " +
                  $"{d.AllowTrusts} {d.HasWipeGrace} {d.CanLoseExp} {d.ShowTimer} {d.DelayToExit} {d.IsMission} " +
                  $"{d.CleanupDebuffs} {(d.RequiredKeyItems == null ? "-" : "set")} " +
                  $"{(d.LossEventParams == null ? "-" : "set")} {(d.AllowedAreas == null ? "-" : "set")} " +
                  $"{d.CsParam7 + d.CsParam8} {d.Paths.Count} {d.ProxyFields.Count} {d.OnEventUpdate.Count} " +
                  $"{d.OnEventFinish.Count} {d.Callbacks.Count} {d.RequiredItems?.Keep.ToString() ?? "-"} " +
                  $"{(d.RequiredItems == null ? "-" : (d.RequiredItems.WornMessageArgs != null).ToString())} " +
                  $"{d.Experimental}");
            RunC3B3Worn(s);
            Check($"c3 B3: {key}: the groups against the file's content.groups", groups, B4Groups(s));
            Check($"c3 B3: {key}: the loot against the file's content.loot (ids through scripts/enum/item.lua)", loot,
                  C2BLoot(d));
            Check($"c3 B3: {key}: overrides no hook; its coverage labels", "|" + labels,
                  $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
                  string.Join(",", s.CoverageLabels()));
        }

        // the four fights whose worn arm no trace reaches (their waivers): the same orb's earlier content in the
        // zone's order takes the cracked orb's trade (onEntryTrade stops at the first content requiring the items
        // with a worn message); this content's own arm is pinned by RunC3B3Worn above
        foreach (var (first, second) in new (BattlefieldScript, BattlefieldScript)[]
        {
            (new QC.Battlefields.HorlaisPeak.CarapaceCombatants(), new QC.Battlefields.HorlaisPeak.DroppingLikeFlies()),
            (new QC.Battlefields.HorlaisPeak.DismembermentBrigade(), new QC.Battlefields.HorlaisPeak.ShotsInTheDark()),
            (new QC.Battlefields.HorlaisPeak.EyeOfTheTiger(), new QC.Battlefields.HorlaisPeak.HostileHerbivores()),
            (new QC.Battlefields.HorlaisPeak.TailsOfWoe(), new QC.Battlefields.HorlaisPeak.UnderObservation()),
        })
            Check($"c3 B3: {second.Key}: its worn arm is shadowed: with {first.Key} before it in the zone's order " +
                  "(the same orb), the cracked orb's trade reaches the first's worn arm only",
                  $"none {first.Key}:requiredItems:worn {second.Key}:-", B4WornPair(first, second));
    }
}
