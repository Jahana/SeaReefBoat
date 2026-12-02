// XI.Verify.Quests -- quest rework C3 R3: Rhapsodies of Vana'diel 2-12 to 2-25 (Prime Number to Wisdom of Our
// Forefathers) on C#. Each mission's data against its Lua file's (as it stood at the recording), and the arms a trace
// cannot see: every reply's kind and modifiers (a zone-in plays its id whatever the kind; a reply with no rival on its
// NPC shows the same packet as its other kinds), each part of every multi-part condition alone, every threshold on
// both sides (WotG Fate in Haze 25 and Fork in the Road 49), the mission:complete arms no trace takes (its false
// answer on the item-less rewards), the positions the finishes move the char to, Cauterize's six rows against the
// Lua's numbers, Keep On Giving's dish per Option (the Option past the table included), and the reads no packet shows
// (From the Ruins' boolean option, Somber Dreams' Cetus by name).
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using R = XI.QuestContent.Missions.Rov;

internal static partial class Program
{
    internal static void RunC3RovR3()
    {
        Console.WriteLine("\n== c3 R3: RoV 2-12 to 2-25 on C# ==");
        RunC3R3Data();
        RunC3R3PrimeNumber();
        RunC3R3FromTheRuins();
        RunC3R3Cauterize();
        RunC3R3GangedUpOn();
        RunC3R3Sacrifice();
        RunC3R3SomberDreams();
        RunC3R3Misareaux();
        RunC3R3Norg();
        RunC3R3Temple();
    }

    static MissionScript[] C3R3All() => new MissionScript[]
    {
        new R.PrimeNumber(), new R.FromTheRuins(), new R.Cauterize(), new R.UncertainDestinations(),
        new R.GangedUpOn(), new R.Sacrifice(), new R.SomberDreams(), new R.OfLightAndDarkness(),
        new R.TemporaryFarewells(), new R.BrushingUp(), new R.KeepOnGiving(), new R.PastImperfect(),
        new R.TheCursedTemple(), new R.WisdomOfOurForefathers(),
    };

    // an R3 mission's fake: the mission current, a var or two, the option
    static Fake C3R3Fake(int mission, int option = 0)
    {
        var f = new Fake { ThisMission = (MissionLog.RoV, mission), Option = option };
        f.CurrentMissions[QC.MissionLog.Rov] = mission;
        f.MissionStatuses[QC.MissionLog.Rov] = 0;
        return f;
    }

    static void C3R3Var(Fake f, int mission, string name, int value) =>
        f.MissionVars[$"{QC.MissionLog.Rov}/{mission}/{name}"] = value;

    // a reply with the calls made before it: "<calls> <reply>"
    static string C3R3Talk(QuestHandlerDecl h, Fake f)
    {
        string reply = C2MReply(h, f);
        return $"{string.Join(",", f.Calls)} {reply}";
    }

    // a zone-in reply: its kind and what the bridge returns to OnZoneIn, or "null"
    static string C3R3ZoneIn(QuestHandlerDecl h, Fake f)
    {
        var r = h.Reply(f);
        return r == null ? "null" : $"{QuestContextFake.Describe(r)}/{QuestContextFake.DescribeZoneIn(r)}";
    }

    static void RunC3R3Data()
    {
        var all = C3R3All();
        Check("c3 R3: the fourteen missions' keys and Lua files",
              "mission.rov.prime_number scripts/missions/rov/2_12_Prime_Number|" +
              "mission.rov.from_the_ruins scripts/missions/rov/2_13_From_the_Ruins|" +
              "mission.rov.cauterize scripts/missions/rov/2_14_Cauterize|" +
              "mission.rov.uncertain_destinations scripts/missions/rov/2_15_Uncertain_Destinations|" +
              "mission.rov.ganged_up_on scripts/missions/rov/2_16_Ganged_Up_On|" +
              "mission.rov.sacrifice scripts/missions/rov/2_17_Sacrifice|" +
              "mission.rov.somber_dreams scripts/missions/rov/2_18_Somber_Dreams|" +
              "mission.rov.of_light_and_darkness scripts/missions/rov/2_19_Of_Light_and_Darkness|" +
              "mission.rov.temporary_farewells scripts/missions/rov/2_20_Temporary_Farewells|" +
              "mission.rov.brushing_up scripts/missions/rov/2_21_Brushing_Up|" +
              "mission.rov.keep_on_giving scripts/missions/rov/2_22_Keep_On_Giving|" +
              "mission.rov.past_imperfect scripts/missions/rov/2_23_Past_Imperfect|" +
              "mission.rov.the_cursed_temple scripts/missions/rov/2_24_The_Cursed_Temple|" +
              "mission.rov.wisdom_of_our_forefathers scripts/missions/rov/2_25_Wisdom_of_Our_Forefathers",
              string.Join("|", all.Select(m => $"{m.Key} {m.LegacyPath}")));
        Check("c3 R3: the missions validate clean", "",
              string.Join(" | ", all.SelectMany(m => QuestScriptValidator.Validate(m.Compile()))));
        // the Lua reward tables: nextMission FROM_THE_RUINS 70 ... WHERE_DIVINITIES_COLLIDE 104, none for Cauterize;
        // keyItem RHAPSODY_IN_CRIMSON (2-13), LIGHTSWORM (2-14); item CIPHER_OF_LILISETTES_ALTER_EGO_II (2-16)
        Check("c3 R3: the rewards (item, key item, next mission of the RoV log), as the Lua tables have them",
              $",,70|,{QC.KeyItem.RhapsodyInCrimson},72|,{QC.KeyItem.Lightsworm},-1|,,80|" +
              $"{QC.Item.CipherOfLilisettesAlterEgoIi},,83|,,86|,,92|,,94|,,96|,,98|,,100|,,102|,,103|,,104",
              string.Join("|", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.Item},{r.KeyItem},{(r.NextLog == MissionLog.RoV ? r.NextMission : -1)}")));
        Check("c3 R3: the rewards hold nothing else (gil, bayld, exp, title, rank, item and key item lists)",
              string.Join("|", all.Select(_ => "")),
              string.Join("|", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.Gil}{r.Bayld}{r.Exp}{r.Title}{r.Rank}{r.RankPoints}{r.Items?.Length}{r.KeyItems?.Length}")));
        Check("c3 R3: the ids: Prime Number 68 to Where Divinities Collide 104; the key items 2887 2843; the cipher " +
              "10171; the dishes 5547 5727 4466; the Abyssal Purveyor title 976",
              "68 70 72 78 80 83 86 92 94 96 98 100 102 103 104 2887 2843 10171 5547 5727 4466 976",
              string.Join(" ", new[]
              {
                  QC.Mission.Rov.PrimeNumber, QC.Mission.Rov.FromTheRuins, QC.Mission.Rov.Cauterize,
                  QC.Mission.Rov.UncertainDestinations, QC.Mission.Rov.GangedUpOn, QC.Mission.Rov.Sacrifice,
                  QC.Mission.Rov.SomberDreams, QC.Mission.Rov.OfLightAndDarkness, QC.Mission.Rov.TemporaryFarewells,
                  QC.Mission.Rov.BrushingUp, QC.Mission.Rov.KeepOnGiving, QC.Mission.Rov.PastImperfect,
                  QC.Mission.Rov.TheCursedTemple, QC.Mission.Rov.WisdomOfOurForefathers,
                  QC.Mission.Rov.WhereDivinitiesCollide, QC.KeyItem.RhapsodyInCrimson, QC.KeyItem.Lightsworm,
                  QC.Item.CipherOfLilisettesAlterEgoIi, QC.Item.BeefStewpot, QC.Item.ServingOfZaruSoba,
                  QC.Item.SpicyCracker, QC.Title.AbyssalPurveyor,
              }));
        Check("c3 R3: the other logs' ids the checks read: WotG The Will of the World 24, Fate in Haze 25, Fork in " +
              "the Road 49, Maiden of the Dusk 50; Zilart The Temple of Uggalepih 8, The Celestial Nexus 28; the " +
              "logs WotG 5, Zilart 3, RoV 13; the Crystal War quests A Forbidden Reunion 75, Champion of the Dawn 73",
              "24 25 49 50 8 28 5 3 13 75 73",
              string.Join(" ", new[]
              {
                  QC.Mission.Wotg.TheWillOfTheWorld, QC.Mission.Wotg.FateInHaze, QC.Mission.Wotg.ForkInTheRoad,
                  QC.Mission.Wotg.MaidenOfTheDusk, QC.Mission.Zilart.TheTempleOfUggalepih,
                  QC.Mission.Zilart.TheCelestialNexus, QC.MissionLog.Wotg, QC.MissionLog.Zilart, QC.MissionLog.Rov,
                  QC.QuestId.CrystalWar.AForbiddenReunion, QC.QuestId.CrystalWar.ChampionOfTheDawn,
              }));
        Check("c3 R3: the states' shapes (current, status, a guard) of each mission",
              "T//,//when|T//|T//|T//|T//|T//|T//|T//|T//|T//|T//|T//|T//|T//",
              string.Join("|", all.Select(m => string.Join(",", m.Compile().States
                  .Select(s => s.MissionMatches.Single()).Select(s =>
                  $"{(s.IsCurrent == true ? "T" : s.IsCurrent == false ? "F" : "")}/{s.Status}/" +
                  $"{(s.When != null ? "when" : "")}")))));
        Check("c3 R3: each mission's handlers per state",
              "2,2|2|12|0|5|6|8|2|2|2|3|2|4|2",
              string.Join("|", all.Select(m => string.Join(",", m.Compile().States.Select(s => s.Handlers.Count)))));
        Check("c3 R3: the fixed replies (the actions the Lua builds once, as the file loads), each with its kind",
              "Norg/_700 ProgressEvent(285)|MisareauxCoast/qm_rov2_20 ProgressEvent(15,25,23,2964)|" +
              "MisareauxCoast/qm_rov2_20 ProgressEvent(16,25)|" +
              "TempleOfUggalepih/_4fx ProgressEvent(94,0,1,1,-600,318489,-1238,437038,0)",
              string.Join("|", all.SelectMany(m => m.Compile().States.SelectMany(s => s.Handlers))
                  .Where(h => h.Fixed != null)
                  .Select(h => $"{C3R3ZoneName(h.Zone)}/{h.Entity} {QuestContextFake.Describe(h.Fixed)}")));
    }

    static string C3R3ZoneName(ushort zone) =>
        zone == QC.Zone.Norg ? "Norg" : zone == QC.Zone.MisareauxCoast ? "MisareauxCoast"
        : zone == QC.Zone.TempleOfUggalepih ? "TempleOfUggalepih" : zone.ToString();

    // 2-12 Prime Number: the zone-ins, 124's finish on both completion answers, section 2's guard part by part
    static void RunC3R3PrimeNumber()
    {
        int pn = QC.Mission.Rov.PrimeNumber, rov = QC.MissionLog.Rov;
        var d = new R.PrimeNumber().Compile();
        Check("c3 R3 prime number: Alzadaal Undersea Ruins' zone-in: 124 (an event; the bridge plays the id)",
              "Event(124)/124",
              C3R3ZoneIn(C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, QC.Zone.AlzadaalUnderseaRuins), C3R3Fake(pn)));
        string Finish(bool completes)
        {
            var f = C3R3Fake(pn, 3);
            f.CompleteResult = completes;
            return C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, QC.Zone.AlzadaalUnderseaRuins, id: 124), f);
        }
        Check("c3 R3 prime number: 124's finish completes, then Option 1 only when the completion succeeds " +
              "(any option)",
              "Mission.Complete(),Mission.SetVar(Option,1)|Mission.Complete()", $"{Finish(true)}|{Finish(false)}");
        var guard = d.States[1].MissionMatches.Single().When;
        string Guard(bool completed, int option)
        {
            var f = C3R3Fake(pn);
            f.CurrentMissions[rov] = QC.Mission.Rov.FromTheRuins;
            if (completed) f.CompletedMissions.Add($"{rov}/{pn}");
            C3R3Var(f, pn, "Option", option);
            return guard(f) ? "T" : "F";
        }
        Check("c3 R3 prime number: section 2 holds with Prime Number (13/68) completed and Option 1 only (completed " +
              "with Option 0 or 2: no; not completed with Option 1: no)",
              "T F F F F", $"{Guard(true, 1)} {Guard(true, 0)} {Guard(true, 2)} {Guard(false, 1)} {Guard(false, 0)}");
        Check("c3 R3 prime number: The Shrouded Maw's zone-in: 12; 12's finish sets Option 0 (any option)",
              "Event(12)/12 Mission.SetVar(Option,0)",
              $"{C3R3ZoneIn(C2MHandler(d, 1, QuestHandlerKind.OnZoneIn, QC.Zone.TheShroudedMaw), C3R3Fake(pn))} " +
              C2MRun(C2MHandler(d, 1, QuestHandlerKind.OnEventFinish, QC.Zone.TheShroudedMaw, id: 12),
                     C3R3Fake(pn, 4)));
    }

    // 2-13 From the Ruins: the gate's 169 whatever WotG's The Will of the World, the finish
    static void RunC3R3FromTheRuins()
    {
        int fr = QC.Mission.Rov.FromTheRuins;
        var d = new R.FromTheRuins().Compile();
        string Gate(bool willDone)
        {
            var f = C3R3Fake(fr);
            if (willDone) f.CompletedMissions.Add($"{QC.MissionLog.Wotg}/{QC.Mission.Wotg.TheWillOfTheWorld}");
            return C2MReply(C2MHandler(d, 0, QuestHandlerKind.OnTrigger, QC.Zone.AhtUrhganWhitegate,
                                       QC.Npc.AhtUrhganWhitegate.ImperialWhitegate), f);
        }
        Check("c3 R3 from the ruins: Imperial Whitegate: the progress event 169, options 0 and 1 both 0 (the Lua's " +
              "boolean option is not a number: ParseEvent sends 0) and text table 0, WotG 24 completed or not",
              "ProgressEvent(169,{[0]=0,[1]=0,text_table=0}) ProgressEvent(169,{[0]=0,[1]=0,text_table=0})",
              $"{Gate(false)} {Gate(true)}");
        Check("c3 R3 from the ruins: 169's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, QC.Zone.AhtUrhganWhitegate, id: 169),
                     C3R3Fake(fr, 2)));
    }

    // 2-14 Cauterize: each zone's maw against the Lua's rows, both sides of Fork in the Road, the unavailable
    // message with the zone's own text, each finish
    static void RunC3R3Cauterize()
    {
        int ca = QC.Mission.Rov.Cauterize, rov = QC.MissionLog.Rov;
        var d = new R.Cauterize().Compile();
        // the Lua's eventIdByZone, MAX_UINT32 - n written as the int32 the packet's uint32 holds (4294967295 - n)
        var rows = new (ushort Zone, string Npc, int Csid, string Args)[]
        {
            (QC.Zone.BatalliaDowns, QC.Npc.BatalliaDowns.qmmaw, 20, "{0},0,-2,436377,183,624793,21299"),
            (QC.Zone.RolanberryFields, QC.Npc.RolanberryFields.qmmaw, 18, "{0},0,-2,-687433,-1174,32387,0"),
            (QC.Zone.SauromugueChampaign, QC.Npc.SauromugueChampaign.qmmaw, 19,
             "{0},0,-2,-2050,-1325423233,1,3871"),
            (QC.Zone.BatalliaDownsS, QC.Npc.BatalliaDownsS.qmmaw, 23, "{0},0,-2,1996485631,2147483519,3,0"),
            (QC.Zone.RolanberryFieldsS, QC.Npc.RolanberryFieldsS.qmmaw, 19, "{0},0,-2,0,1,0,7"),
            (QC.Zone.SauromugueChampaignS, QC.Npc.SauromugueChampaignS.qmmaw, 31, "{0},0,-2,0,4653057,0,1"),
        };
        // the expected progress event: the csid, the row's first argument 0, then the second and the rest
        static string Ev(int csid, string args, int second) =>
            $" ProgressEvent({csid},0,{string.Format(args, second)})";
        foreach (var (zone, npc, csid, args) in rows)
        {
            string Maw(bool available, int wotg)
            {
                var f = C3R3Fake(ca);
                f.Zone = zone;
                f.RhapsodiesAvailable = available;
                f.CurrentMissions[QC.MissionLog.Wotg] = wotg;
                return C3R3Talk(C2MHandler(d, 0, QuestHandlerKind.OnTrigger, zone, npc), f);
            }
            Check($"c3 R3 cauterize: zone {zone}'s maw, Cait Sith available: the progress event {csid} with the " +
                  "Lua row's eight arguments, the second 0 at WotG 48 and 1 at 49 and 53; not available: the zone's " +
                  "UNABLE_TO_PROGRESS (0, 2) at Message priority",
                  $"{Ev(csid, args, 0)}|{Ev(csid, args, 1)}|{Ev(csid, args, 1)}|" +
                  $" MessageSpecial({zone}:UNABLE_TO_PROGRESS,0,2)",
                  $"{Maw(true, 48)}|{Maw(true, 49)}|{Maw(true, 53)}|{Maw(false, 49)}");
            Check($"c3 R3 cauterize: zone {zone}'s {csid} finish: the completion, Uncertain Destinations (78) added " +
                  "and completed, Ganged Up On (80) added (any option)",
                  $"Mission.Complete(),Player.AddMission({rov},78),Player.CompleteMissionRaw({rov},78)," +
                  $"Player.AddMission({rov},80)",
                  C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, zone, id: csid), C3R3Fake(ca, 5)));
        }
    }

    // 2-16 Ganged Up On: the zone-in's parts, 183's update on both sides of Fate in Haze, both finishes' arms, the
    // Mystic Retriever at each Status and bag
    static void RunC3R3GangedUpOn()
    {
        int gu = QC.Mission.Rov.GangedUpOn, wotg = QC.MissionLog.Wotg;
        ushort ss = QC.Zone.SouthernSanDoriaS;
        var d = new R.GangedUpOn().Compile();
        Fake Gu(bool available, int status, int option, int freeSlots = 30, int eventOption = 0, int wotgMission = 26)
        {
            var f = C3R3Fake(gu, eventOption);
            f.RhapsodiesAvailable = available;
            f.FreeSlots = freeSlots;
            f.CurrentMissions[wotg] = wotgMission;
            C3R3Var(f, gu, "Status", status);
            C3R3Var(f, gu, "Option", option);
            return f;
        }
        var zi = C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, ss);
        Check("c3 R3 ganged up on: Southern San d'Oria [S]'s zone-in: available at Status 0: 183 (Option 0 or 1); " +
              "unavailable at Status 0, or available at Status 1 or 2: 185 at Option 0, nothing at Option 1",
              "Event(183)/183 Event(183)/183 Event(185)/185 Event(185)/185 Event(185)/185 null null null",
              string.Join(" ", new[]
              {
                  Gu(true, 0, 0), Gu(true, 0, 1), Gu(false, 0, 0), Gu(true, 1, 0), Gu(true, 2, 0), Gu(false, 0, 1),
                  Gu(true, 1, 1), Gu(true, 2, 1),
              }.Select(f => C3R3ZoneIn(zi, f))));
        string Update(int option, int wotgMission) =>
            C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventUpdate, ss, id: 183),
                   Gu(true, 0, 0, eventOption: option, wotgMission: wotgMission));
        Check("c3 R3 ganged up on: 183's update on option 1: (0, 0, 0, 0) at WotG 24, (1, 1, 0, 0) at 25 and 26; on " +
              "option 0 or 2: nothing",
              "Player.UpdateEvent(0,0,0,0)|Player.UpdateEvent(1,1,0,0)|Player.UpdateEvent(1,1,0,0)||",
              $"{Update(1, 24)}|{Update(1, 25)}|{Update(1, 26)}|{Update(0, 26)}|{Update(2, 26)}");
        string Finish183(int freeSlots) =>
            C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, ss, id: 183), Gu(true, 0, 0, freeSlots, 3));
        Check("c3 R3 ganged up on: 183's finish, a free slot: BONDS_STRENGTHENED (3), the completion; none: " +
              "CANNOT_OBTAIN_MYSTIC (messageName, the cipher), Status 1 (any option)",
              $"Text.Special({ss}:BONDS_STRENGTHENED,3),Mission.Complete()|" +
              $"Text.MessageName({ss}:CANNOT_OBTAIN_MYSTIC,10171),Mission.SetVar(Status,1)",
              $"{Finish183(1)}|{Finish183(0)}");
        Check("c3 R3 ganged up on: 185's finish sets Option 1 (any option)",
              "Mission.SetVar(Option,1)",
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, ss, id: 185), Gu(true, 1, 0, 30, 2)));
        string Retriever(int status, int freeSlots) =>
            C3R3Talk(C2MHandler(d, 0, QuestHandlerKind.OnTrigger, ss, QC.Npc.SouthernSanDoriaS.MysticRetriever),
                     Gu(true, status, 1, freeSlots));
        Check("c3 R3 ganged up on: the Mystic Retriever at Status 1, a free slot: BONDS_STRENGTHENED (3), the " +
              "completion, noAction; none: ITEM_CANNOT_BE_OBTAINED (messageName, the cipher), noAction; at Status 0 " +
              "or 2: nothing, no reply",
              $"Text.Special({ss}:BONDS_STRENGTHENED,3),Mission.Complete() NoAction()|" +
              $"Text.MessageName({ss}:ITEM_CANNOT_BE_OBTAINED,10171) NoAction()| null| null",
              $"{Retriever(1, 1)}|{Retriever(1, 0)}|{Retriever(0, 1)}|{Retriever(2, 1)}");
        string Completed(bool result)
        {
            var f = Gu(true, 1, 1, 1);
            f.CompleteResult = result;
            return C3R3Talk(C2MHandler(d, 0, QuestHandlerKind.OnTrigger, ss, QC.Npc.SouthernSanDoriaS.MysticRetriever),
                            f);
        }
        Check("c3 R3 ganged up on: the Mystic Retriever ignores mission:complete's answer: noAction either way",
              $"Text.Special({ss}:BONDS_STRENGTHENED,3),Mission.Complete() NoAction()",
              Completed(false));
    }

    // 2-17 Sacrifice: the zone-in's parts and its Fate in Haze side, the door's chain arm by arm, both finishes (the
    // position), Grauberg [S]'s zone-in
    static void RunC3R3Sacrifice()
    {
        int sa = QC.Mission.Rov.Sacrifice;
        ushort woe = QC.Zone.WalkOfEchoes, gr = QC.Zone.GraubergS;
        var d = new R.Sacrifice().Compile();
        Fake Sa(int status, bool available = true, int wotgMission = 18, QuestStatus reunion = QuestStatus.Available,
                QuestStatus dawn = QuestStatus.Available, int option = 0)
        {
            var f = C3R3Fake(sa, option);
            f.RhapsodiesAvailable = available;
            f.CurrentMissions[QC.MissionLog.Wotg] = wotgMission;
            f.QuestStatuses[$"{QuestLog.CrystalWar}/A_FORBIDDEN_REUNION"] = reunion;
            f.QuestStatuses[$"{QuestLog.CrystalWar}/CHAMPION_OF_THE_DAWN"] = dawn;
            C3R3Var(f, sa, "Status", status);
            return f;
        }
        var zi = C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, woe);
        Check("c3 R3 sacrifice: the Walk of Echoes' zone-in, available: 26 at WotG 18 and 24, and at Status 2; " +
              "nothing at 25; unavailable at 18: nothing",
              "Event(26)/26 Event(26)/26 Event(26)/26 null null",
              $"{C3R3ZoneIn(zi, Sa(0))} {C3R3ZoneIn(zi, Sa(0, wotgMission: 24))} {C3R3ZoneIn(zi, Sa(2))} " +
              $"{C3R3ZoneIn(zi, Sa(0, wotgMission: 25))} {C3R3ZoneIn(zi, Sa(0, false))}");
        var door = C2MHandler(d, 0, QuestHandlerKind.OnTrigger, woe, QC.Npc.WalkOfEchoes._521);
        var acc = QuestStatus.Accepted;
        var done = QuestStatus.Completed;
        Check("c3 R3 sacrifice: _521 at Status 0 or 1: unavailable: CANNOT_PROGRESS_MISSION (0, 2), no reply; A " +
              "Forbidden Reunion accepted (Champion of the Dawn too): CANNOT_PROGRESS_QUEST (0, 1); Champion of the " +
              "Dawn accepted alone: CANNOT_PROGRESS_QUEST (0, 0); neither (completed): 27; at Status 2: nothing",
              $"Text.Special({woe}:CANNOT_PROGRESS_MISSION,0,2) null|" +
              $"Text.Special({woe}:CANNOT_PROGRESS_QUEST,0,1) null|" +
              $"Text.Special({woe}:CANNOT_PROGRESS_QUEST,0,1) null|" +
              $"Text.Special({woe}:CANNOT_PROGRESS_QUEST,0,0) null|" +
              " ProgressEvent(27,0,0,0,3000,0,0,0,0)| ProgressEvent(27,0,0,0,3000,0,0,0,0)| null| null",
              string.Join("|", new[]
              {
                  Sa(1, false, reunion: acc), Sa(1, reunion: acc), Sa(0, reunion: acc, dawn: acc), Sa(1, dawn: acc),
                  Sa(0, reunion: done, dawn: done), Sa(1), Sa(2), Sa(2, false),
              }.Select(f => C3R3Talk(door, f))));
        Check("c3 R3 sacrifice: 26's finish sets Status 1; 27's sets Status 2 and moves the char to Grauberg [S] " +
              "(-123.494, -8.006, 599.561, rotation 126) (any option)",
              $"Mission.SetVar(Status,1)|Mission.SetVar(Status,2),Player.SetPos(-123.494,-8.006,599.561,126,{gr})",
              $"{C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, woe, id: 26), Sa(0, option: 2))}|" +
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, woe, id: 27), Sa(1, option: 2)));
        var gzi = C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, gr);
        Check("c3 R3 sacrifice: Grauberg [S]'s zone-in at Status 2: 47; at 1 or 3: nothing; 47's finish completes",
              "Event(47)/47 null null Mission.Complete()",
              $"{C3R3ZoneIn(gzi, Sa(2))} {C3R3ZoneIn(gzi, Sa(1))} {C3R3ZoneIn(gzi, Sa(3))} " +
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, gr, id: 47), Sa(2, option: 4)));
    }

    // 2-18 Somber Dreams: qm_cetus and qm_conflux at each Status, Cetus by name, the death, both finishes (the
    // position), the Walk of Echoes' zone-in part by part, 28's update and finish
    static void RunC3R3SomberDreams()
    {
        int sd = QC.Mission.Rov.SomberDreams, wotg = QC.MissionLog.Wotg;
        ushort gr = QC.Zone.GraubergS, woe = QC.Zone.WalkOfEchoes;
        const int cetus = 17142452;
        var d = new R.SomberDreams().Compile();
        Fake Sd(int status, int option = 0, bool cetusUp = false, bool available = true, int prev = 89)
        {
            var f = C3R3Fake(sd, option);
            f.MobIdsByName["Cetus"] = cetus;
            if (cetusUp) f.SpawnedMobIds.Add(cetus);
            f.RhapsodiesAvailable = available;
            f.PrevZone = prev;
            C3R3Var(f, sd, "Status", status);
            return f;
        }
        var qm = C2MHandler(d, 0, QuestHandlerKind.OnTrigger, gr, QC.Npc.GraubergS.qmcetus);
        Check("c3 R3 somber dreams: qm_cetus at Status 0, Cetus (by name) not up: spawned with the claim, " +
              "SENSE_OF_FOREBODING at Message priority; up: nothing; at 1: the progress event 48; at 2: nothing",
              $"Player.SpawnMobById({cetus},True) MessageSpecial({gr}:SENSE_OF_FOREBODING)| null| ProgressEvent(48)|" +
              " null",
              $"{C3R3Talk(qm, Sd(0))}|{C3R3Talk(qm, Sd(0, cetusUp: true))}|" +
              $"{C3R3Talk(qm, Sd(1))}|{C3R3Talk(qm, Sd(2))}");
        var cx = C2MHandler(d, 0, QuestHandlerKind.OnTrigger, gr, QC.Npc.GraubergS.qmconflux);
        Check("c3 R3 somber dreams: qm_conflux at Status 2: the progress event 49 (89, 23, 2964, 0, 0, 6881300, 0, " +
              "0); at 1 or 3: nothing",
              "ProgressEvent(49,89,23,2964,0,0,6881300,0,0) null null",
              $"{C2MReply(cx, Sd(2))} {C2MReply(cx, Sd(1))} {C2MReply(cx, Sd(3))}");
        Check("c3 R3 somber dreams: Cetus's death: Status 1, the Abyssal Purveyor title (976)",
              "Mission.SetVar(Status,1),Player.SetTitle(976)",
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnMobDeath, gr, QC.Npc.GraubergS.Cetus), Sd(0)));
        Check("c3 R3 somber dreams: 48's finish sets Status 2 (any option); 49's on option 99 moves the char to the " +
              "Walk of Echoes (-700.042, 0.4, -441.301, rotation 192), on 98 or 0 nothing",
              $"Mission.SetVar(Status,2)|Player.SetPos(-700.042,0.4,-441.301,192,{woe})||",
              $"{C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, gr, id: 48), Sd(1, 5))}|" +
              $"{C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, gr, id: 49), Sd(2, 99))}|" +
              $"{C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, gr, id: 49), Sd(2, 98))}|" +
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, gr, id: 49), Sd(2, 0)));
        var zi = C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, woe);
        Check("c3 R3 somber dreams: the Walk of Echoes' zone-in from Grauberg [S] (89) at Status 2, available: 28; " +
              "from Batallia Downs [S] (84) or the Walk of Echoes (182), at Status 1 or 3, or unavailable: nothing",
              "Event(28)/28 null null null null null",
              string.Join(" ", new[]
              {
                  Sd(2), Sd(2, prev: 84), Sd(2, prev: 182), Sd(1), Sd(3), Sd(2, available: false),
              }.Select(f => C3R3ZoneIn(zi, f))));
        string Update(int option, bool maiden)
        {
            var f = Sd(2, option);
            if (maiden) f.CompletedMissions.Add($"{wotg}/{QC.Mission.Wotg.MaidenOfTheDusk}");
            return C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventUpdate, woe, id: 28), f);
        }
        Check("c3 R3 somber dreams: 28's update on option 1: 3 with Maiden of the Dusk (5/50) completed, else 0; on " +
              "option 0 or 2: nothing",
              "Player.UpdateEvent(3)|Player.UpdateEvent(0)||",
              $"{Update(1, true)}|{Update(1, false)}|{Update(0, true)}|{Update(2, true)}");
        string Finish28(int option) =>
            C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, woe, id: 28), Sd(2, option));
        Check("c3 R3 somber dreams: 28's finish on option 1 completes; on 0 or 2 nothing",
              "Mission.Complete()||", $"{Finish28(1)}|{Finish28(0)}|{Finish28(2)}");
    }

    // 2-20 Temporary Farewells, 2-21 Brushing Up, 2-22 Keep On Giving: qm_rov2_20
    static void RunC3R3Misareaux()
    {
        ushort mc = QC.Zone.MisareauxCoast;
        int rov = QC.MissionLog.Rov, kog = QC.Mission.Rov.KeepOnGiving;
        var fin = QuestHandlerKind.OnEventFinish;
        Check("c3 R3 temporary farewells: 15's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(new R.TemporaryFarewells().Compile(), 0, fin, mc, id: 15),
                     C3R3Fake(QC.Mission.Rov.TemporaryFarewells, 2)));
        var bu = new R.BrushingUp().Compile();
        string Brush(int option, bool completes = true)
        {
            var f = C3R3Fake(QC.Mission.Rov.BrushingUp, option);
            f.CompleteResult = completes;
            return C2MRun(C2MHandler(bu, 0, fin, mc, id: 16), f);
        }
        Check("c3 R3 brushing up: 16's finish on option 0: nothing; on 1, 3 and 5: the completion, then Keep On " +
              "Giving's (13/98) Option var as the option less 1 (0, 2, 4), also when the completion fails",
              $"|Mission.Complete(),Player.SetMissionVar({rov},{kog},Option,0)|" +
              $"Mission.Complete(),Player.SetMissionVar({rov},{kog},Option,2)|" +
              $"Mission.Complete(),Player.SetMissionVar({rov},{kog},Option,4)|" +
              $"Mission.Complete(),Player.SetMissionVar({rov},{kog},Option,0)",
              $"{Brush(0)}|{Brush(1)}|{Brush(3)}|{Brush(5)}|{Brush(1, false)}");

        var kd = new R.KeepOnGiving().Compile();
        var trade = C2MHandler(kd, 0, QuestHandlerKind.OnTrade, mc, QC.Npc.MisareauxCoast.qmrov220);
        string Trade(int option, bool matches, bool nexus = false)
        {
            var f = new C3R3TradeFake { ThisMission = (MissionLog.RoV, kog), TradeResult = matches };
            f.CurrentMissions[rov] = kog;
            f.MissionVars[$"{rov}/{kog}/Option"] = option;
            if (nexus) f.CompletedMissions.Add($"{QC.MissionLog.Zilart}/{QC.Mission.Zilart.TheCelestialNexus}");
            var r = trade.Reply(f);
            return $"[{f.Asked}] {(r == null ? "null" : QuestContextFake.Describe(r))}";
        }
        Check("c3 R3 keep on giving: the trade asks tradeMatches for the Option's dish (0: 5547 x1, 1: 5727 x1, 2: " +
              "4466 x30, 3: nothing, the Lua's { nil }); a match: the progress event 17 (1, 23), (3, 23) with The " +
              "Celestial Nexus (3/28) completed; no match: no reply",
              $"[{QC.Item.BeefStewpot}x1] ProgressEvent(17,1,23)|" +
              $"[{QC.Item.ServingOfZaruSoba}x1] ProgressEvent(17,3,23)|" +
              $"[{QC.Item.SpicyCracker}x30] ProgressEvent(17,1,23)|[] null|[{QC.Item.BeefStewpot}x1] null",
              $"{Trade(0, true)}|{Trade(1, true, true)}|{Trade(2, true)}|{Trade(3, false)}|{Trade(0, false)}");
        string Talk(int option)
        {
            var f = C3R3Fake(kog);
            C3R3Var(f, kog, "Option", option);
            return C2MReply(C2MHandler(kd, 0, QuestHandlerKind.OnTrigger, mc, QC.Npc.MisareauxCoast.qmrov220), f);
        }
        Check("c3 R3 keep on giving: a talk: the progress event 19 (Option): 0, 1, 2",
              "ProgressEvent(19,0) ProgressEvent(19,1) ProgressEvent(19,2)", $"{Talk(0)} {Talk(1)} {Talk(2)}");
        string Finish17(bool completes)
        {
            var f = C3R3Fake(kog, 3);
            f.CompleteResult = completes;
            return C2MRun(C2MHandler(kd, 0, fin, mc, id: 17), f);
        }
        Check("c3 R3 keep on giving: 17's finish completes, then takes the trade only when the completion succeeds",
              "Mission.Complete(),Trade.Complete()|Mission.Complete()", $"{Finish17(true)}|{Finish17(false)}");
    }

    // the trade fake of Keep On Giving's check: it keeps the list tradeMatches was asked
    sealed class C3R3TradeFake : QuestContextFake
    {
        public string Asked = "";

        public override bool Matches(params (int Item, int Qty)[] items)
        {
            Asked = string.Join(",", items.Select(i => $"{i.Item}x{i.Qty}"));
            return TradeResult;
        }
    }

    // 2-19 Of Light and Darkness and 2-23 Past Imperfect: Norg's _700
    static void RunC3R3Norg()
    {
        int zil = QC.MissionLog.Zilart, temple = QC.Mission.Zilart.TheTempleOfUggalepih;
        Check("c3 R3 of light and darkness: 285's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(new R.OfLightAndDarkness().Compile(), 0, QuestHandlerKind.OnEventFinish, QC.Zone.Norg,
                                id: 285), C3R3Fake(QC.Mission.Rov.OfLightAndDarkness, 2)));
        int pi = QC.Mission.Rov.PastImperfect;
        var d = new R.PastImperfect().Compile();
        string Door(bool available, int zilartCurrent, bool templeDone)
        {
            var f = C3R3Fake(pi);
            f.RhapsodiesAvailable = available;
            f.CurrentMissions[zil] = zilartCurrent;
            if (templeDone) f.CompletedMissions.Add($"{zil}/{temple}");
            return C3R3Talk(C2MHandler(d, 0, QuestHandlerKind.OnTrigger, QC.Zone.Norg, QC.Npc.Norg._700), f);
        }
        Check("c3 R3 past imperfect: _700, Tenzen available: 286 (1) with The Temple of Uggalepih (3/8) current " +
              "(completed too), (2) with it completed and another current, (0) with neither (Zilart 7 current); " +
              "unavailable: UNABLE_TO_PROGRESS_MISSION (1), no reply",
              " ProgressEvent(286,1)| ProgressEvent(286,1)| ProgressEvent(286,2)| ProgressEvent(286,0)|" +
              $"Text.Special({QC.Zone.Norg}:UNABLE_TO_PROGRESS_MISSION,1) null",
              $"{Door(true, temple, false)}|{Door(true, temple, true)}|{Door(true, 9, true)}|{Door(true, 7, false)}|" +
              Door(false, temple, true));
        Check("c3 R3 past imperfect: 286's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, QC.Zone.Norg, id: 286), C3R3Fake(pi, 3)));
    }

    // 2-24 The Cursed Temple and 2-25 Wisdom of Our Forefathers: the Temple of Uggalepih
    static void RunC3R3Temple()
    {
        int rov = QC.MissionLog.Rov, zil = QC.MissionLog.Zilart, temple = QC.Mission.Zilart.TheTempleOfUggalepih;
        ushort tu = QC.Zone.TempleOfUggalepih;
        int ct = QC.Mission.Rov.TheCursedTemple;
        var d = new R.TheCursedTemple().Compile();
        Fake Ct(bool templeDone, int status, int option = 0)
        {
            var f = C3R3Fake(ct, option);
            if (templeDone) f.CompletedMissions.Add($"{zil}/{temple}");
            C3R3Var(f, ct, "Status", status);
            return f;
        }
        var door = C2MHandler(d, 0, QuestHandlerKind.OnTrigger, tu, QC.Npc.TempleOfUggalepih._4fx);
        Check("c3 R3 the cursed temple: _4fx with The Temple of Uggalepih (3/8) completed: the progress event 94 (1, " +
              "3, 340159, MAX_UINT32 - 10, 323822, MAX_UINT32 - 1813, 640938, 0); not: " +
              "UNABLE_TO_PROGRESS_MISSION (4), no reply",
              $" ProgressEvent(94,1,3,340159,-11,323822,-1814,640938,0)|" +
              $"Text.Special({tu}:UNABLE_TO_PROGRESS_MISSION,4) null",
              $"{C3R3Talk(door, Ct(true, 1))}|{C3R3Talk(door, Ct(false, 0))}");
        var zi = C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, tu);
        Check("c3 R3 the cursed temple: the zone-in with the Zilart mission completed at Status 0: 93; at Status 1, " +
              "or not completed at Status 0: nothing",
              "Event(93)/93 null null",
              $"{C3R3ZoneIn(zi, Ct(true, 0))} {C3R3ZoneIn(zi, Ct(true, 1))} {C3R3ZoneIn(zi, Ct(false, 0))}");
        Check("c3 R3 the cursed temple: 93's finish sets Status 1; 94's completes, adds and completes Wisdom of Our " +
              "Forefathers (103), adds Where Divinities Collide (104) (any option)",
              $"Mission.SetVar(Status,1)|Mission.Complete(),Player.AddMission({rov},103)," +
              $"Player.CompleteMissionRaw({rov},103),Player.AddMission({rov},104)",
              $"{C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, tu, id: 93), Ct(true, 0, 2))}|" +
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, tu, id: 94), Ct(true, 1, 2)));
        Check("c3 R3 wisdom of our forefathers: 94's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(new R.WisdomOfOurForefathers().Compile(), 0, QuestHandlerKind.OnEventFinish, tu,
                                id: 94), C3R3Fake(QC.Mission.Rov.WisdomOfOurForefathers, 2)));
    }
}
