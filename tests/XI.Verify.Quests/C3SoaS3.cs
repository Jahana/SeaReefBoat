// XI.Verify.Quests -- quest rework C3 S3 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// SoA): Seekers of Adoulin 3-1-0 to 3-3-5 (fourteen missions) on C#, one fake check per arm no packet shows, as the
// Lua files had them: each mission's key, LegacyPath and reward; each section check on the current mission; each
// reply on the reads it branches on (its kind and modifiers printed); each finish on its option, on complete's answer
// and the reads it writes from; A Curse from the Past's four NPC conditions on each of their parts; The Smallest of
// Favors' zone-in on the previous zone and the Timer apart.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC3SoaS3()
    {
        Console.WriteLine("\n== c3 S3: SoA 3-1-0 to 3-3-5 on C# ==");
        RunC3S3Exorcist();
        RunC3S3Merciless();
        RunC3S3Curse();
        RunC3S3Purgation();
        RunC3S3Key();
        RunC3S3Dilemma();
        RunC3S3DarkClouds();
        RunC3S3Favors();
        RunC3S3Spirits();
        RunC3S3Entities();
        RunC3S3Calling();
        RunC3S3Nyline();
        RunC3S3Shared();
        RunC3S3ClearSkies();
    }

    static readonly ushort S3West = QC.Zone.WesternAdoulin, S3East = QC.Zone.EasternAdoulin;

    // the clean / key / LegacyPath / reward line of a mission (bayld/exp/key item/title/next log/next mission)
    static MissionScriptDefinition S3Header(string label, MissionScript m, string key, string path, string reward)
    {
        var d = m.Compile();
        var r = d.Reward;
        Check($"c3 S3 {label}: clean, its key and LegacyPath, the reward " +
              "(bayld/exp/key item/title/next log/next mission)",
              $"|{key}|{path}|{reward}",
              $"{string.Join(" | ", QuestScriptValidator.Validate(d))}|{m.Key}|{m.LegacyPath}|{r.Bayld}/{r.Exp}/" +
              $"{r.KeyItem}/{r.Title}/{r.NextLog}/{r.NextMission}");
        return d;
    }

    // a one-section mission: the section holds while current, not with the SoA mission id - 1 or id + 1 current
    static void S3CurrentOnly(string label, MissionScriptDefinition d, int id)
    {
        Check($"c3 S3 {label}: the section holds while current only (not with SoA mission id - 1 or id + 1 current)",
              "True False False", $"{S1Match(d, 0, S2F(id))} {S1Match(d, 0, S2F(id, id - 1))} " +
                                  $"{S1Match(d, 0, S2F(id, id + 1))}");
    }

    static string S3Levil(MissionScriptDefinition d, QuestContextFake f) =>
        S1Reply(S1Npc(d, 0, S3West, QC.Npc.WesternAdoulin.Levil), f);

    // a finish run on the fake with complete answering true, then false ("<true calls>|<false calls>")
    static string S3Finish(QuestHandlerDecl fin, int id)
    {
        var no = S2F(id);
        no.CompleteResult = false;
        return $"{S1Run(fin, S2F(id))}|{S1Run(fin, no)}";
    }

    static void RunC3S3Exorcist()
    {
        int id = QC.Mission.Soa.ReturnOfTheExorcist, next = QC.Mission.Soa.TheMercilessOne;
        var d = S3Header("exorcist", new QC.Missions.Soa.ReturnOfTheExorcist(), QC.MissionKey.Soa.ReturnOfTheExorcist,
                         "scripts/missions/soa/3_1_0_Return_of_the_Exorcist", $"////SoA/{next}");
        S3CurrentOnly("exorcist", d, id);
        Check("c3 S3 exorcist: Levil an event 138; Western Adoulin's trigger area 1 a progressEvent 130 (256, 23, " +
              "2964); 130's finish completes on options 0 and 1",
              "Event(138)|ProgressEvent(130,256,23,2964)|Mission.Complete()|Mission.Complete()",
              $"{S3Levil(d, S2F(id))}|{S1Reply(S1Csid(d, 0, S1Area, S3West, 1), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, S3West, 130), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, S3West, 130), S2F(id, option: 1))}");
    }

    static void RunC3S3Merciless()
    {
        int id = QC.Mission.Soa.TheMercilessOne, next = QC.Mission.Soa.ACurseFromThePast;
        var d = S3Header("merciless", new QC.Missions.Soa.TheMercilessOne(), QC.MissionKey.Soa.TheMercilessOne,
                         "scripts/missions/soa/3_1_1_The_Merciless_One", $"////SoA/{next}");
        S3CurrentOnly("merciless", d, id);
        Check("c3 S3 merciless: Levil an event 138; Eastern Adoulin's trigger area 1 a progressEvent 1509; 1509's " +
              "finish completes",
              "Event(138)|ProgressEvent(1509)|Mission.Complete()",
              $"{S3Levil(d, S2F(id))}|{S1Reply(S1Csid(d, 0, S1Area, S3East, 1), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, S3East, 1509), S2F(id))}");
    }

    static void RunC3S3Curse()
    {
        int id = QC.Mission.Soa.ACurseFromThePast, next = QC.Mission.Soa.ThePurgation;
        int flame = QC.KeyItem.EternalFlame, vial = QC.KeyItem.VialOfUntaintedHolyWater;
        int stone = QC.KeyItem.PieceOfAStoneWall;
        var d = S3Header("curse", new QC.Missions.Soa.ACurseFromThePast(), QC.MissionKey.Soa.ACurseFromThePast,
                         "scripts/missions/soa/3_1_2_A_Curse_from_the_Past",
                         $"//{QC.KeyItem.WeatherVaneWings}//SoA/{next}");
        S3CurrentOnly("curse", d, id);
        S2Fake C(int status = 0, int option = 0, params int[] keys)
        {
            var f = S2F(id, status: status);
            S2Var(f, id, "Option", option);
            foreach (int k in keys) f.KeyItems[k] = true;
            return f;
        }
        string N(string npc, S2Fake f) =>
            S2Both(S1Npc(d, 0, npc == QC.Npc.WesternAdoulin.FontisXanira || npc == QC.Npc.WesternAdoulin.SunriseBeacon
                ? S3West : S3East, npc), f);
        Check("c3 S3 curse: Behsa Alehgo an important event 1523 with the Eternal Flame (at status 0 and 2), nothing " +
              "without it",
              "Event(1523):importantEvent()/|Event(1523):importantEvent()/|null/",
              $"{N(QC.Npc.EasternAdoulin.BehsaAlehgo, C(0, 0, flame))}|" +
              $"{N(QC.Npc.EasternAdoulin.BehsaAlehgo, C(2, 0, flame))}|{N(QC.Npc.EasternAdoulin.BehsaAlehgo, C())}");
        Check("c3 S3 curse: Erminold a progressEvent 1525 at status 2; nothing at 0, 1 and 3",
              "ProgressEvent(1525)/|null/|null/|null/",
              $"{N(QC.Npc.EasternAdoulin.Erminold, C(2))}|{N(QC.Npc.EasternAdoulin.Erminold, C(0))}|" +
              $"{N(QC.Npc.EasternAdoulin.Erminold, C(1))}|{N(QC.Npc.EasternAdoulin.Erminold, C(3))}");
        Check("c3 S3 curse: Ploh Trishbahk below status 2 a progressEvent 1519 with Option 0, an event 1520 once per " +
              "zone with Option 1 (status 0 and 1); from status 2 an important event 1524 (Option 0 and 1, status 3)",
              "ProgressEvent(1519)/|ProgressEvent(1519)/|Event(1520):oncePerZone()/|Event(1520):oncePerZone()/|" +
              "Event(1524):importantEvent()/|Event(1524):importantEvent()/|Event(1524):importantEvent()/",
              $"{N(QC.Npc.EasternAdoulin.PlohTrishbahk, C(0, 0))}|{N(QC.Npc.EasternAdoulin.PlohTrishbahk, C(1, 0))}|" +
              $"{N(QC.Npc.EasternAdoulin.PlohTrishbahk, C(0, 1))}|{N(QC.Npc.EasternAdoulin.PlohTrishbahk, C(1, 1))}|" +
              $"{N(QC.Npc.EasternAdoulin.PlohTrishbahk, C(2, 0))}|{N(QC.Npc.EasternAdoulin.PlohTrishbahk, C(2, 1))}|" +
              $"{N(QC.Npc.EasternAdoulin.PlohTrishbahk, C(3, 1))}");
        Check("c3 S3 curse: Rigobertine a progressEvent 1521 without the Eternal Flame (status 0 and 2), an event " +
              "1522 once per zone with it",
              "ProgressEvent(1521)/|ProgressEvent(1521)/|Event(1522):oncePerZone()/",
              $"{N(QC.Npc.EasternAdoulin.Rigobertine, C())}|{N(QC.Npc.EasternAdoulin.Rigobertine, C(2))}|" +
              $"{N(QC.Npc.EasternAdoulin.Rigobertine, C(1, 0, flame))}");
        Check("c3 S3 curse: 1519's finish sets Option 1; 1521's gives the Eternal Flame (npcUtil.giveKeyItem), then " +
              "sets status 1; 1525's completes",
              $"Mission.SetVar(Option,1)|Player.GiveKeyItem({flame}),Player.SetMissionStatus(12,1)|Mission.Complete()",
              $"{S1Run(S1Csid(d, 0, S1Fin, S3East, 1519), C())}|{S1Run(S1Csid(d, 0, S1Fin, S3East, 1521), C())}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, S3East, 1525), C(2))}");
        string fx = QC.Npc.WesternAdoulin.FontisXanira, sb = QC.Npc.WesternAdoulin.SunriseBeacon;
        Check("c3 S3 curse: Fontis Xanira at status 1 without the vial gives the vial (a key item action), and with " +
              "the stone first sets status 2; with the vial (status 1), or at status 0 or 2 without it: nothing",
              $"KeyItem({vial})/|KeyItem({vial})/Player.SetMissionStatus(12,2)|null/|null/|null/",
              $"{N(fx, C(1))}|{N(fx, C(1, 0, stone))}|{N(fx, C(1, 0, vial))}|{N(fx, C(0))}|{N(fx, C(2, 0, stone))}");
        Check("c3 S3 curse: Sunrise Beacon at status 1 without the stone gives the stone (a key item action), and " +
              "with the vial first sets status 2; with the stone (status 1), or at status 0 or 2 without it: nothing",
              $"KeyItem({stone})/|KeyItem({stone})/Player.SetMissionStatus(12,2)|null/|null/|null/",
              $"{N(sb, C(1))}|{N(sb, C(1, 0, vial))}|{N(sb, C(1, 0, stone))}|{N(sb, C(0))}|{N(sb, C(2, 0, vial))}");
        Check("c3 S3 curse: Levil an event 138", "Event(138)", S3Levil(d, C()));
    }

    static void RunC3S3Purgation()
    {
        int id = QC.Mission.Soa.ThePurgation, next = QC.Mission.Soa.TheKey;
        var d = S3Header("purgation", new QC.Missions.Soa.ThePurgation(), QC.MissionKey.Soa.ThePurgation,
                         "scripts/missions/soa/3_1_3_The_Purgation", $"////SoA/{next}");
        S3CurrentOnly("purgation", d, id);
        Check("c3 S3 purgation: Levil an event 138; Erminold an event 1526 that replaces the default; Eastern " +
              "Adoulin's trigger area 1 a progressEvent 1510",
              "Event(138)|Event(1526):replaceDefault()|ProgressEvent(1510)",
              $"{S3Levil(d, S2F(id))}|{S1Reply(S1Npc(d, 0, S3East, QC.Npc.EasternAdoulin.Erminold), S2F(id))}|" +
              $"{S1Reply(S1Csid(d, 0, S1Area, S3East, 1), S2F(id))}");
        Check("c3 S3 purgation: 1510's finish completes, then (complete true) sets The Key's Timer to tomorrow " +
              "(8001) and takes the flame, the vial, the stone and the wings in that order; complete false: nothing " +
              "after it",
              $"Mission.Complete(),Player.SetMissionVar(12,{next},Timer,8001),Player.DelKeyItem(" +
              $"{QC.KeyItem.EternalFlame}),Player.DelKeyItem({QC.KeyItem.VialOfUntaintedHolyWater})," +
              $"Player.DelKeyItem({QC.KeyItem.PieceOfAStoneWall}),Player.DelKeyItem({QC.KeyItem.WeatherVaneWings})|" +
              "Mission.Complete()",
              S3Finish(S1Csid(d, 0, S1Fin, S3East, 1510), id));
    }

    // a Levil whose reply waits on the mission's Timer (day 8000): the Timer 0, 7999, 8000 and 8001
    static string S3Timer(MissionScriptDefinition d, int id)
    {
        string L(int timer)
        {
            var f = S2F(id);
            S2Var(f, id, "Timer", timer);
            return S3Levil(d, f);
        }
        return $"{L(0)}|{L(7999)}|{L(8000)}|{L(8001)}";
    }

    static void RunC3S3Key()
    {
        int id = QC.Mission.Soa.TheKey, next = QC.Mission.Soa.ThePrincesssDilemma;
        var d = S3Header("key", new QC.Missions.Soa.TheKey(), QC.MissionKey.Soa.TheKey,
                         "scripts/missions/soa/3_1_4_The_Key", $"////SoA/{next}");
        S3CurrentOnly("key", d, id);
        Check("c3 S3 key: Levil (day 8000) a progressEvent 131 with the Timer 0, 7999 or 8000; an event 138 with 8001",
              "ProgressEvent(131)|ProgressEvent(131)|ProgressEvent(131)|Event(138)", S3Timer(d, id));
        Check("c3 S3 key: 131's finish completes", "Mission.Complete()",
              S1Run(S1Csid(d, 0, S1Fin, S3West, 131), S2F(id)));
    }

    static void RunC3S3Dilemma()
    {
        int id = QC.Mission.Soa.ThePrincesssDilemma, next = QC.Mission.Soa.DarkCloudsAhead;
        ushort lib = QC.Zone.CelenniaMemorialLibrary;
        var d = S3Header("dilemma", new QC.Missions.Soa.ThePrincesssDilemma(), QC.MissionKey.Soa.ThePrincesssDilemma,
                         "scripts/missions/soa/3_2_0_The_Princesss_Dilemma", $"////SoA/{next}");
        S3CurrentOnly("dilemma", d, id);
        Check("c3 S3 dilemma: Levil an event 140; the Celennia Memorial Library zone-in an event 2 at status 0 and 1",
              "Event(140)|Event(2)|Event(2)",
              $"{S3Levil(d, S2F(id))}|{S1Reply(S1Csid(d, 0, S1Zone, lib), S2F(id))}|" +
              $"{S1Reply(S1Csid(d, 0, S1Zone, lib), S2F(id, status: 1))}");
        var upd = S1Csid(d, 0, S1Upd, lib, 2);
        Check("c3 S3 dilemma: 2's update on options 0 to 5",
              "|Player.UpdateEvent(0,0,1756)|Player.UpdateEvent(3,0,1756)|Player.UpdateEvent(5,1,1756)|" +
              "Player.UpdateEvent(0,511900,1756)|",
              string.Join("|", Enumerable.Range(0, 6).Select(o => S1Run(upd, S2F(id, option: o)))));
        var fin = S1Csid(d, 0, S1Fin, lib, 2);
        Check("c3 S3 dilemma: 2's finish completes on option 2 only (0, 1, 3 nothing)",
              "||Mission.Complete()|",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(o => S1Run(fin, S2F(id, option: o)))));
    }

    static void RunC3S3DarkClouds()
    {
        int id = QC.Mission.Soa.DarkCloudsAhead, next = QC.Mission.Soa.TheSmallestOfFavors;
        var d = S3Header("darkclouds", new QC.Missions.Soa.DarkCloudsAhead(), QC.MissionKey.Soa.DarkCloudsAhead,
                         "scripts/missions/soa/3_2_1_Dark_Clouds_Ahead", $"////SoA/{next}");
        S3CurrentOnly("darkclouds", d, id);
        Check("c3 S3 darkclouds: Levil a progressEvent 132", "ProgressEvent(132)", S3Levil(d, S2F(id)));
        Check("c3 S3 darkclouds: 132's finish completes, then (complete true) sets The Smallest of Favors' Timer to " +
              "tomorrow (8001); complete false: nothing after it",
              $"Mission.Complete(),Player.SetMissionVar(12,{next},Timer,8001)|Mission.Complete()",
              S3Finish(S1Csid(d, 0, S1Fin, S3West, 132), id));
    }

    static void RunC3S3Favors()
    {
        int id = QC.Mission.Soa.TheSmallestOfFavors, next = QC.Mission.Soa.SummonedBySpirits;
        ushort cz = QC.Zone.CeizakBattlegrounds;
        var d = S3Header("favors", new QC.Missions.Soa.TheSmallestOfFavors(), QC.MissionKey.Soa.TheSmallestOfFavors,
                         "scripts/missions/soa/3_2_2_The_Smallest_of_Favors", $"////SoA/{next}");
        S3CurrentOnly("favors", d, id);
        var zi = S1Csid(d, 0, S1Zone, cz);
        string Z(int prev, int timer)
        {
            var f = S2F(id);
            f.PrevZone = prev;
            S2Var(f, id, "Timer", timer);
            return S1Reply(zi, f);
        }
        Check("c3 S3 favors: Levil an event 141", "Event(141)", S3Levil(d, S2F(id)));
        Check("c3 S3 favors: the Ceizak zone-in (day 8000) an event 20 from Western Adoulin with the Timer 0, 7999 " +
              "or 8000; nothing with 8001; nothing from Eastern Adoulin or Ceizak itself with the Timer 8000",
              "Event(20)|Event(20)|Event(20)|null|null|null",
              $"{Z(S3West, 0)}|{Z(S3West, 7999)}|{Z(S3West, 8000)}|{Z(S3West, 8001)}|{Z(S3East, 8000)}|" +
              $"{Z(cz, 8000)}");
        Check("c3 S3 favors: 20's finish completes", "Mission.Complete()",
              S1Run(S1Csid(d, 0, S1Fin, cz, 20), S2F(id)));
    }

    static void RunC3S3Spirits()
    {
        int id = QC.Mission.Soa.SummonedBySpirits, next = QC.Mission.Soa.EvilEntities;
        ushort lib = QC.Zone.CelenniaMemorialLibrary;
        var d = S3Header("spirits", new QC.Missions.Soa.SummonedBySpirits(), QC.MissionKey.Soa.SummonedBySpirits,
                         "scripts/missions/soa/3_3_0_Summoned_by_Spirits", $"////SoA/{next}");
        S3CurrentOnly("spirits", d, id);
        Check("c3 S3 spirits: Levil an event 141; the Celennia Memorial Library zone-in an event 3; 3's finish " +
              "completes",
              "Event(141)|Event(3)|Mission.Complete()",
              $"{S3Levil(d, S2F(id))}|{S1Reply(S1Csid(d, 0, S1Zone, lib), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, lib, 3), S2F(id))}");
    }

    static void RunC3S3Entities()
    {
        int id = QC.Mission.Soa.EvilEntities, next = QC.Mission.Soa.AdoulinCalling;
        ushort cz = QC.Zone.CeizakBattlegrounds;
        var d = S3Header("entities", new QC.Missions.Soa.EvilEntities(), QC.MissionKey.Soa.EvilEntities,
                         "scripts/missions/soa/3_3_1_Evil_Entities", $"////SoA/{next}");
        S3CurrentOnly("entities", d, id);
        Check("c3 S3 entities: Levil an event 141; Elmric a progressEvent 23; 23's finish completes",
              "Event(141)|ProgressEvent(23)|Mission.Complete()",
              $"{S3Levil(d, S2F(id))}|{S1Reply(S1Npc(d, 0, cz, QC.Npc.CeizakBattlegrounds.Elmric), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, cz, 23), S2F(id))}");
    }

    static void RunC3S3Calling()
    {
        int id = QC.Mission.Soa.AdoulinCalling, next = QC.Mission.Soa.TheDisappearanceOfNyline;
        var d = S3Header("calling", new QC.Missions.Soa.AdoulinCalling(), QC.MissionKey.Soa.AdoulinCalling,
                         "scripts/missions/soa/3_3_2_Adoulin_Calling", $"////SoA/{next}");
        S3CurrentOnly("calling", d, id);
        Check("c3 S3 calling: Elmric an event 24; Levil an event 141; the Boarding House door a progressEvent 1511; " +
              "1511's finish completes",
              "Event(24)|Event(141)|ProgressEvent(1511)|Mission.Complete()",
              $"{S1Reply(S1Npc(d, 0, QC.Zone.CeizakBattlegrounds, QC.Npc.CeizakBattlegrounds.Elmric), S2F(id))}|" +
              $"{S3Levil(d, S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, S3East, QC.Npc.EasternAdoulin.DoorBoardingHouse), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, S3East, 1511), S2F(id))}");
    }

    static void RunC3S3Nyline()
    {
        int id = QC.Mission.Soa.TheDisappearanceOfNyline, next = QC.Mission.Soa.SharedConsciousness;
        ushort fh = QC.Zone.ForetDeHennetiel;
        var d = S3Header("nyline", new QC.Missions.Soa.TheDisappearanceOfNyline(),
                         QC.MissionKey.Soa.TheDisappearanceOfNyline,
                         "scripts/missions/soa/3_3_3_The_Disappearance_of_Nyline", $"////SoA/{next}");
        S3CurrentOnly("nyline", d, id);
        var door = S1Npc(d, 0, S3East, QC.Npc.EasternAdoulin.DoorBoardingHouse);
        string D(int option)
        {
            var f = S2F(id);
            S2Var(f, id, "Option", option);
            return S1Reply(door, f);
        }
        Check("c3 S3 nyline: Levil an event 141; the Boarding House door an event 1512 with Option 0, nothing with 1 " +
              "or 2",
              "Event(141)|Event(1512)|null|null", $"{S3Levil(d, S2F(id))}|{D(0)}|{D(1)}|{D(2)}");
        var opt1 = S2F(id);
        S2Var(opt1, id, "Option", 1);
        Check("c3 S3 nyline: 1512's finish sets Option 1; Foret de Hennetiel's trigger area 1 a progressEvent 517 " +
              "(Option 0 and 1); 517's finish completes",
              "Mission.SetVar(Option,1)|ProgressEvent(517)|ProgressEvent(517)|Mission.Complete()",
              $"{S1Run(S1Csid(d, 0, S1Fin, S3East, 1512), S2F(id))}|{S1Reply(S1Csid(d, 0, S1Area, fh, 1), S2F(id))}|" +
              $"{S1Reply(S1Csid(d, 0, S1Area, fh, 1), opt1)}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, fh, 517), S2F(id))}");
    }

    static void RunC3S3Shared()
    {
        int id = QC.Mission.Soa.SharedConsciousness, next = QC.Mission.Soa.ClearSkies;
        var d = S3Header("shared", new QC.Missions.Soa.SharedConsciousness(), QC.MissionKey.Soa.SharedConsciousness,
                         "scripts/missions/soa/3_3_4_Shared_Consciousness",
                         $"1000/1000//{QC.Title.SunshineCadet}/SoA/{next}");
        S3CurrentOnly("shared", d, id);
        Check("c3 S3 shared: Levil an event 141; the Boarding House door a progressEvent 1513",
              "Event(141)|ProgressEvent(1513)",
              $"{S3Levil(d, S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, S3East, QC.Npc.EasternAdoulin.DoorBoardingHouse), S2F(id))}");
        Check("c3 S3 shared: 1513's finish completes, then (complete true) sets Clear Skies' Timer to tomorrow " +
              "(8001); complete false: nothing after it",
              $"Mission.Complete(),Player.SetMissionVar(12,{next},Timer,8001)|Mission.Complete()",
              S3Finish(S1Csid(d, 0, S1Fin, S3East, 1513), id));
    }

    static void RunC3S3ClearSkies()
    {
        int id = QC.Mission.Soa.ClearSkies, next = QC.Mission.Soa.TheManInBlack;
        var d = S3Header("clearskies", new QC.Missions.Soa.ClearSkies(), QC.MissionKey.Soa.ClearSkies,
                         "scripts/missions/soa/3_3_5_Clear_Skies", $"100////SoA/{next}");
        S3CurrentOnly("clearskies", d, id);
        Check("c3 S3 clearskies: Levil (day 8000) a progressEvent 133 with the Timer 0, 7999 or 8000; an event 141 " +
              "with 8001",
              "ProgressEvent(133)|ProgressEvent(133)|ProgressEvent(133)|Event(141)", S3Timer(d, id));
        Check("c3 S3 clearskies: 133's finish completes", "Mission.Complete()",
              S1Run(S1Csid(d, 0, S1Fin, S3West, 133), S2F(id)));
    }
}
