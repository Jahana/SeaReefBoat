// XI.Verify.Quests -- quest rework C3 R2: Rhapsodies of Vana'diel 1-16 to 2-11 (The Lost Avatar to Take Wing) on C#.
// Each mission's data against its Lua file's (as it stood at the recording), and the arms a trace cannot see: every
// reply's kind and modifiers (a reply at priority 1005, or one with no rival on its NPC, shows the same packet as its
// other kinds), each part of every multi-part condition alone, every threshold on both sides, the mission:complete
// arms no trace takes (its false answer on the item-less rewards), the npcUtil.giveItem answers the Mystic Retrievers
// read, the zone-in tables, Ever Forward's two sections and its ten zones, and the two facet members R2 added
// (xi.rhapsodies.charactersAvailable and xi.besieged.getAstralCandescence, read through the fake).
using System;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using R = XI.QuestContent.Missions.Rov;

internal static partial class Program
{
    internal static void RunC3RovR2()
    {
        Console.WriteLine("\n== c3 R2: RoV 1-16 to 2-11 on C# ==");
        RunC3R2Data();
        RunC3R2LostAvatar();
        RunC3R2Norg();
        RunC3R2SpiritsAwoken();
        RunC3R2Retrievers();
        RunC3R2NumberingDays();
        RunC3R2Whitegate();
        RunC3R2EverForward();
        RunC3R2Last();
    }

    static MissionScript[] C3R2All() => new MissionScript[]
    {
        new R.TheLostAvatar(), new R.VoltoOscuro(), new R.RingMyBell(), new R.SpiritsAwoken(), new R.CrashingWaves(),
        new R.CallToServe(), new R.NumberingDays(), new R.InescapableBinds(), new R.DesertWinds(), new R.EverForward(),
        new R.AphmausLight(), new R.Reunited(), new R.TakeWing(),
    };

    // an R2 mission's fake: the mission (its id) current or another one, the RoV status, the option
    static Fake C3R2Fake(int mission, int current, int status = 0, int option = 0)
    {
        var f = new Fake { ThisMission = (MissionLog.RoV, mission), Option = option };
        f.CurrentMissions[QC.MissionLog.Rov] = current;
        f.MissionStatuses[QC.MissionLog.Rov] = status;
        return f;
    }

    static void RunC3R2Data()
    {
        var all = C3R2All();
        Check("c3 R2: the thirteen missions' keys and Lua files",
              "mission.rov.the_lost_avatar scripts/missions/rov/1_16_The_Lost_Avatar|" +
              "mission.rov.volto_oscuro scripts/missions/rov/1_17_Volto_Oscuro|" +
              "mission.rov.ring_my_bell scripts/missions/rov/1_18_Ring_My_Bell|" +
              "mission.rov.spirits_awoken scripts/missions/rov/2_01_Spirits_Awoken|" +
              "mission.rov.crashing_waves scripts/missions/rov/2_02_Crashing_Waves|" +
              "mission.rov.call_to_serve scripts/missions/rov/2_03_Call_to_Serve|" +
              "mission.rov.numbering_days scripts/missions/rov/2_04_Numbering_Days|" +
              "mission.rov.inescapable_binds scripts/missions/rov/2_05_Inescapable_Binds|" +
              "mission.rov.desert_winds scripts/missions/rov/2_06_Desert_Winds|" +
              "mission.rov.ever_forward scripts/missions/rov/2_07_Ever_Forward|" +
              "mission.rov.aphmaus_light scripts/missions/rov/2_09_Aphmaus_Light|" +
              "mission.rov.reunited scripts/missions/rov/2_10_Reunited|" +
              "mission.rov.take_wing scripts/missions/rov/2_11_Take_Wing",
              string.Join("|", all.Select(m => $"{m.Key} {m.LegacyPath}")));
        Check("c3 R2: the missions validate clean", "",
              string.Join(" | ", all.SelectMany(m => QuestScriptValidator.Validate(m.Compile()))));
        // the Lua reward tables: nextMission each (VOLTO_OSCURO 40 ... PRIME_NUMBER 68; Inescapable Binds and Desert
        // Winds both EVER_FORWARD 56, Ever Forward and Aphmau's Light both REUNITED 64); keyItem RHAPSODY_IN_AZURE
        // (1-16); item CIPHER_OF_ZEIDS_ALTER_EGO_II (1-17), CIPHER_OF_NASHMEIRAS_ALTER_EGO_II (2-7, 2-9); nothing else
        Check("c3 R2: the rewards (item, key item, next mission of the RoV log), as the Lua tables have them",
              $",{QC.KeyItem.RhapsodyInAzure},40|{QC.Item.CipherOfZeidsAlterEgoIi},,42|,,44|,,46|,,48|,,50|,,52|" +
              $",,56|,,56|{QC.Item.CipherOfNashmeirasAlterEgoIi},,64|{QC.Item.CipherOfNashmeirasAlterEgoIi},,64|" +
              ",,66|,,68",
              string.Join("|", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.Item},{r.KeyItem},{(r.NextLog == MissionLog.RoV ? r.NextMission : -1)}")));
        Check("c3 R2: the rewards hold nothing else (gil, bayld, exp, title, rank, item and key item lists)",
              string.Join("|", all.Select(_ => "")),
              string.Join("|", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.Gil}{r.Bayld}{r.Exp}{r.Title}{r.Rank}{r.RankPoints}{r.Items?.Length}{r.KeyItems?.Length}")));
        Check("c3 R2: the ids: The Lost Avatar 36 to Prime Number 68; the key item 2886; the ciphers 10160 10167 " +
              "10168 10170",
              "36 40 42 44 46 48 50 52 54 56 62 64 66 68 2886 10160 10167 10168 10170",
              string.Join(" ", new[]
              {
                  QC.Mission.Rov.TheLostAvatar, QC.Mission.Rov.VoltoOscuro, QC.Mission.Rov.RingMyBell,
                  QC.Mission.Rov.SpiritsAwoken, QC.Mission.Rov.CrashingWaves, QC.Mission.Rov.CallToServe,
                  QC.Mission.Rov.NumberingDays, QC.Mission.Rov.InescapableBinds, QC.Mission.Rov.DesertWinds,
                  QC.Mission.Rov.EverForward, QC.Mission.Rov.AphmausLight, QC.Mission.Rov.Reunited,
                  QC.Mission.Rov.TakeWing, QC.Mission.Rov.PrimeNumber, QC.KeyItem.RhapsodyInAzure,
                  QC.Item.CipherOfZeidsAlterEgoIi, QC.Item.CipherOfTenzensAlterEgoIi, QC.Item.CipherOfPrishesAlterEgoIi,
                  QC.Item.CipherOfNashmeirasAlterEgoIi,
              }));
        Check("c3 R2: the CoP and ToAU ids the checks read: Distant Beliefs 228, A Vessel Without a Captain 318, The " +
              "Road Forks 325, Darkness Named 358, Flames in the Darkness 718, The Warriors Path 748, Dawn 840; " +
              "Royal Puppeteer 11, Passing Glory 17; the logs CoP 6, ToAU 4",
              "228 318 325 358 718 748 840 11 17 6 4",
              string.Join(" ", new[]
              {
                  QC.Mission.Cop.DistantBeliefs, QC.Mission.Cop.AVesselWithoutACaptain, QC.Mission.Cop.TheRoadForks,
                  QC.Mission.Cop.DarknessNamed, QC.Mission.Cop.FlamesInTheDarkness, QC.Mission.Cop.TheWarriorsPath,
                  QC.Mission.Cop.Dawn, QC.Mission.Toau.RoyalPuppeteer, QC.Mission.Toau.PassingGlory,
                  QC.MissionLog.Cop, QC.MissionLog.Toau,
              }));
        Check("c3 R2: the states' shapes (current, status, a guard) of each mission",
              "T//|T//|T//|T//|T//|T//|T//|T//when|T//|T//,T//when|T//|T//|T//",
              string.Join("|", all.Select(m => string.Join(",", m.Compile().States
                  .Select(s => s.MissionMatches.Single()).Select(s =>
                  $"{(s.IsCurrent == true ? "T" : s.IsCurrent == false ? "F" : "")}/{s.Status}/" +
                  $"{(s.When != null ? "when" : "")}")))));
        Check("c3 R2: each mission's handlers per state",
              "3|2|2|3|4|5|2|3|3|2,20|2|2|2",
              string.Join("|", all.Select(m => string.Join(",", m.Compile().States.Select(s => s.Handlers.Count)))));
        Check("c3 R2: no mission has a fixed reply (each reply reads the char)",
              "",
              string.Join(" ", all.SelectMany(m => m.Compile().States.SelectMany(s => s.Handlers))
                  .Where(h => h.Fixed != null).Select(h => $"{h.Zone}/{h.Entity}")));
    }

    // 1-16 The Lost Avatar: qm11 at each status, the pop's arguments, Siren's death, 213's finish
    static void RunC3R2LostAvatar()
    {
        int la = QC.Mission.Rov.TheLostAvatar, rov = QC.MissionLog.Rov;
        var d = new R.TheLostAvatar().Compile();
        string Qm(int status, bool pops)
        {
            var f = C3R2Fake(la, la, status);
            f.PopResult = pops;
            string reply = C2MReply(C2MHandler(d, 0, QuestHandlerKind.OnTrigger, QC.Zone.YuhtungaJungle,
                                               QC.Npc.YuhtungaJungle.qm11), f);
            return $"{string.Join(",", f.Calls)} {reply}";
        }
        Check("c3 R2 the lost avatar: qm11 at status 1: the progress event 213, no pop; at 0 (and at 2: only 1 " +
              "plays 213): the pop (Siren, one id, hide 0, the claim, look): SENSE_OF_FOREBODING; no pop: " +
              "NOW_IS_NOT_THE_TIME",
              " ProgressEvent(213)|" +
              "Player.PopFromQmSeries(SIREN,1,0,True,True) MessageSpecial(123:SENSE_OF_FOREBODING)|" +
              "Player.PopFromQmSeries(SIREN,1,0,True,True) MessageSpecial(123:NOW_IS_NOT_THE_TIME)|" +
              "Player.PopFromQmSeries(SIREN,1,0,True,True) MessageSpecial(123:SENSE_OF_FOREBODING)",
              $"{Qm(1, true)}|{Qm(0, true)}|{Qm(0, false)}|{Qm(2, true)}");
        var death = C2MHandler(d, 0, QuestHandlerKind.OnMobDeath, QC.Zone.YuhtungaJungle, QC.Npc.YuhtungaJungle.Siren);
        Check("c3 R2 the lost avatar: Siren's death sets RoV status 1 (and nothing else)",
              $"Player.SetMissionStatus({rov},1)", C2MRun(death, C3R2Fake(la, la)));
        Check("c3 R2 the lost avatar: 213's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, QC.Zone.YuhtungaJungle, id: 213),
                     C3R2Fake(la, la, 1, 3)));
    }

    // 1-17 Volto Oscuro and 1-18 Ring My Bell: Norg's _700
    static void RunC3R2Norg()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        var trig = QuestHandlerKind.OnTrigger;
        int cop = QC.MissionLog.Cop;

        int vo = QC.Mission.Rov.VoltoOscuro;
        var vd = new R.VoltoOscuro().Compile();
        string Door(int seen, int copMission, bool completes = true)
        {
            var f = C3R2Fake(vo, vo);
            f.MissionVars[$"{QC.MissionLog.Rov}/{vo}/hasSeenEvent"] = seen;
            f.CurrentMissions[cop] = copMission;
            f.CompleteResult = completes;
            string reply = C2MReply(C2MHandler(vd, 0, trig, QC.Zone.Norg, QC.Npc.Norg._700), f);
            return $"{string.Join(",", f.Calls)} {reply}";
        }
        Check("c3 R2 volto oscuro: _700 with no hasSeenEvent: 279 at priority 1005, option 7 metTenzen (CoP 317: 0, " +
              "318: 1, 850: 1, a fresh char's 101: 0); no completion",
              " Event(279,{[7]=0}):setPriority(1005)| Event(279,{[7]=1}):setPriority(1005)|" +
              " Event(279,{[7]=1}):setPriority(1005)| Event(279,{[7]=0}):setPriority(1005)",
              $"{Door(0, 317)}|{Door(0, 318)}|{Door(0, 850)}|{Door(0, 101)}");
        Check("c3 R2 volto oscuro: _700 with hasSeenEvent 1 (and 2: any value but 0): the completion, then noAction, " +
              "whether the completion succeeds or not",
              "Mission.Complete() NoAction()|Mission.Complete() NoAction()|Mission.Complete() NoAction()",
              $"{Door(1, 101)}|{Door(1, 101, false)}|{Door(2, 318)}");
        string VoFinish(bool completes)
        {
            var f = C3R2Fake(vo, vo, 0, 2);
            f.CompleteResult = completes;
            return C2MRun(C2MHandler(vd, 0, fin, QC.Zone.Norg, id: 279), f);
        }
        Check("c3 R2 volto oscuro: 279's finish completes; when that fails (no room for the cipher), hasSeenEvent 1",
              "Mission.Complete()|Mission.Complete(),Mission.SetVar(hasSeenEvent,1)",
              $"{VoFinish(true)}|{VoFinish(false)}");

        int rb = QC.Mission.Rov.RingMyBell;
        var rd = new R.RingMyBell().Compile();
        string Bell(bool available, int copMission)
        {
            var f = C3R2Fake(rb, rb);
            f.RhapsodiesAvailable = available;
            f.CurrentMissions[cop] = copMission;
            return C2MReply(C2MHandler(rd, 0, trig, QC.Zone.Norg, QC.Npc.Norg._700), f);
        }
        Check("c3 R2 ring my bell: _700, Tenzen available: 284 (metTenzen, metPrishe) at priority 1005 (CoP 227: " +
              "0,0; 228: 0,1; 317: 0,1; 318: 1,1; 839: 1,1; 840: 2,1; 850: 2,1)",
              "Event(284,0,0):setPriority(1005) Event(284,0,1):setPriority(1005) Event(284,0,1):setPriority(1005) " +
              "Event(284,1,1):setPriority(1005) Event(284,1,1):setPriority(1005) Event(284,2,1):setPriority(1005) " +
              "Event(284,2,1):setPriority(1005)",
              string.Join(" ", new[] { 227, 228, 317, 318, 839, 840, 850 }.Select(c => Bell(true, c))));
        Check("c3 R2 ring my bell: _700, not available: 283 at priority 1005, whatever CoP's mission",
              "Event(283):setPriority(1005) Event(283):setPriority(1005)",
              $"{Bell(false, 101)} {Bell(false, 850)}");
        Check("c3 R2 ring my bell: 284's finish completes, on any option; 283 has no finish",
              "Mission.Complete() 0",
              $"{C2MRun(C2MHandler(rd, 0, fin, QC.Zone.Norg, id: 284), C3R2Fake(rb, rb, 0, 4))} " +
              rd.States[0].Handlers.Count(h => h.Kind == fin && h.Id == 283));
    }

    // 2-1 Spirits Awoken: the zone-in's previous zone, the update's option and CoP threshold, the finish
    static void RunC3R2SpiritsAwoken()
    {
        int sa = QC.Mission.Rov.SpiritsAwoken, cop = QC.MissionLog.Cop;
        var d = new R.SpiritsAwoken().Compile();
        string ZoneIn(int prev)
        {
            var f = C3R2Fake(sa, sa);
            f.PrevZone = prev;
            var r = C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, QC.Zone.LowerDelkfuttsTower).Reply(f);
            return r == null ? "null" : $"{QuestContextFake.Describe(r)}/{QuestContextFake.DescribeZoneIn(r)}";
        }
        Check("c3 R2 spirits awoken: Lower Delkfutt's Tower's zone-in from Qufim Island (126): 51; from Middle " +
              "Delkfutt's Tower (157), Upper Jeuno (244) or the same zone (184): nothing",
              "Event(51)/51 null null null",
              $"{ZoneIn(QC.Zone.QufimIsland)} {ZoneIn(QC.Zone.MiddleDelkfuttsTower)} {ZoneIn(QC.Zone.UpperJeuno)} " +
              ZoneIn(QC.Zone.LowerDelkfuttsTower));
        string Update(int option, int copMission)
        {
            var f = C3R2Fake(sa, sa, 0, option);
            f.CurrentMissions[cop] = copMission;
            return C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventUpdate, QC.Zone.LowerDelkfuttsTower, id: 51), f);
        }
        Check("c3 R2 spirits awoken: 51's update on option 1: (0, completedVessel, 0, 0, 0, 0), CoP 324: 0, 325: 1; " +
              "on option 0 or 2: nothing",
              "Player.UpdateEvent(0,0,0,0,0,0)|Player.UpdateEvent(0,1,0,0,0,0)||",
              $"{Update(1, 324)}|{Update(1, 325)}|{Update(0, 325)}|{Update(2, 325)}");
        Check("c3 R2 spirits awoken: 51's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, QC.Zone.LowerDelkfuttsTower, id: 51),
                     C3R2Fake(sa, sa, 0, 3)));
    }

    // 2-2 Crashing Waves and 2-3 Call to Serve: each condition's parts, the CoP thresholds, the full-bag arm, the
    // Mystic Retrievers
    static void RunC3R2Retrievers()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        int cop = QC.MissionLog.Cop, rov = QC.MissionLog.Rov, vessel = QC.Mission.Cop.AVesselWithoutACaptain;
        int darkness = QC.Mission.Cop.DarknessNamed;

        int cw = QC.Mission.Rov.CrashingWaves;
        var cd = new R.CrashingWaves().Compile();
        Fake Cw(bool available, bool vesselDone, int retrieve, int status, int copMission)
        {
            var f = C3R2Fake(cw, cw);
            f.RhapsodiesAvailable = available;
            if (vesselDone) f.CompletedMissions.Add($"{cop}/{vessel}");
            f.MissionVars[$"{rov}/{cw}/Retrieve"] = retrieve;
            f.MissionVars[$"{rov}/{cw}/Status"] = status;
            f.CurrentMissions[cop] = copMission;
            return f;
        }
        string Area(Fake f) =>
            C2MReply(C2MHandler(cd, 0, QuestHandlerKind.OnTriggerAreaEnter, QC.Zone.RuludeGardens, id: 1), f);
        Check("c3 R2 crashing waves: area 1, all three parts: the progress event 10244 (hasProgressed, " +
              "hasProgressed, isCurrent, 0): CoP 357: 0,0,0; 358: 1,1,0; 359: 1,1,1",
              "ProgressEvent(10244,0,0,0,0) ProgressEvent(10244,1,1,0,0) ProgressEvent(10244,1,1,1,0)",
              $"{Area(Cw(true, true, 0, 0, 357))} {Area(Cw(true, true, 0, 0, 358))} {Area(Cw(true, true, 0, 0, 359))}");
        Check("c3 R2 crashing waves: area 1, one part false (Tenzen unavailable; A Vessel Without a Captain not " +
              "completed; Retrieve 1): at Status 0 the event 10245; at Status 1 nothing",
              "Event(10245) Event(10245) Event(10245) null null null",
              $"{Area(Cw(false, true, 0, 0, 359))} {Area(Cw(true, false, 0, 0, 359))} " +
              $"{Area(Cw(true, true, 1, 0, 359))} {Area(Cw(false, true, 0, 1, 359))} " +
              $"{Area(Cw(true, false, 0, 1, 359))} {Area(Cw(true, true, 1, 1, 359))}");
        Check("c3 R2 crashing waves: area 1, all three parts at Status 1: 10244 all the same (Status is not read)",
              "ProgressEvent(10244,1,1,1,0)", Area(Cw(true, true, 0, 1, 359)));
        Check("c3 R2 crashing waves: the vessel read is CoP's A Vessel Without a Captain (6/318)",
              "6/318", $"{cop}/{vessel}");
        string CwFinish(int freeSlots)
        {
            var f = Cw(true, true, 0, 0, 359);
            f.FreeSlots = freeSlots;
            f.Option = 3;
            return C2MRun(C2MHandler(cd, 0, fin, QC.Zone.RuludeGardens, id: 10244), f);
        }
        Check("c3 R2 crashing waves: 10244's finish, no free slot: MYSTIC_RETRIEVER with the cipher, Retrieve 1; one " +
              "slot: the cipher (npcUtil.giveItem), the completion",
              "Text.Special(243:MYSTIC_RETRIEVER,10167),Mission.SetVar(Retrieve,1)|" +
              "Player.GiveItem(10167),Mission.Complete()",
              $"{CwFinish(0)}|{CwFinish(1)}");
        Check("c3 R2 crashing waves: 10245's finish sets Status 1, on any option",
              "Mission.SetVar(Status,1)",
              C2MRun(C2MHandler(cd, 0, fin, QC.Zone.RuludeGardens, id: 10245), Cw(true, true, 0, 0, 359)));
        string CwRetriever(int retrieve, bool gives)
        {
            var f = Cw(true, true, retrieve, 1, 359);
            f.GiveResult = gives;
            string reply = C2MReply(C2MHandler(cd, 0, QuestHandlerKind.OnTrigger, QC.Zone.RuludeGardens,
                                               QC.Npc.RuludeGardens.MysticRetriever), f);
            return $"{string.Join(",", f.Calls)} {reply}";
        }
        Check("c3 R2 crashing waves: the Mystic Retriever at Retrieve 1: the cipher, then the completion when given; " +
              "no completion when not (a full bag); at Retrieve 0: nothing; no reply either way",
              "Player.GiveItem(10167),Mission.Complete() null|Player.GiveItem(10167) null| null",
              $"{CwRetriever(1, true)}|{CwRetriever(1, false)}|{CwRetriever(0, true)}");

        int cs = QC.Mission.Rov.CallToServe;
        var sd = new R.CallToServe().Compile();
        Fake Cs(bool available, int retrieve, int status, bool darknessDone = false, int option = 0)
        {
            var f = C3R2Fake(cs, cs, 0, option);
            f.RhapsodiesAvailable = available;
            f.MissionVars[$"{rov}/{cs}/Retrieve"] = retrieve;
            f.MissionVars[$"{rov}/{cs}/Status"] = status;
            if (darknessDone) f.CompletedMissions.Add($"{cop}/{darkness}");
            return f;
        }
        string ZoneIn(Fake f)
        {
            var r = C2MHandler(sd, 0, QuestHandlerKind.OnZoneIn, QC.Zone.PortJeuno).Reply(f);
            return r == null ? "null" : $"{QuestContextFake.Describe(r)}/{QuestContextFake.DescribeZoneIn(r)}";
        }
        Check("c3 R2 call to serve: Port Jeuno's zone-in: available, Retrieve 0: 399 (at Status 0 or 1); one part " +
              "false (unavailable; Retrieve 1): at Status 0 402, at Status 1 nothing",
              "Event(399)/399 Event(399)/399 Event(402)/402 Event(402)/402 null null",
              $"{ZoneIn(Cs(true, 0, 0))} {ZoneIn(Cs(true, 0, 1))} {ZoneIn(Cs(false, 0, 0))} {ZoneIn(Cs(true, 1, 0))} " +
              $"{ZoneIn(Cs(false, 0, 1))} {ZoneIn(Cs(true, 1, 1))}");
        string CsUpdate(int option, bool darknessDone) =>
            C2MRun(C2MHandler(sd, 0, QuestHandlerKind.OnEventUpdate, QC.Zone.PortJeuno, id: 399),
                   Cs(true, 0, 0, darknessDone, option));
        Check("c3 R2 call to serve: 399's update on option 1: (0, hasCompletedDarkness, 1, 1), Darkness Named " +
              "(6/358) completed: 2, not: 0; option 0 or 2: nothing",
              "Player.UpdateEvent(0,0,1,1)|Player.UpdateEvent(0,2,1,1)||",
              $"{CsUpdate(1, false)}|{CsUpdate(1, true)}|{CsUpdate(0, true)}|{CsUpdate(2, true)}");
        string CsFinish(int freeSlots)
        {
            var f = Cs(true, 0, 0, option: 3);
            f.FreeSlots = freeSlots;
            return C2MRun(C2MHandler(sd, 0, fin, QC.Zone.PortJeuno, id: 399), f);
        }
        Check("c3 R2 call to serve: 399's finish, no free slot: MYSTIC_RETRIEVER with the cipher, Retrieve 1; one " +
              "slot: the cipher (npcUtil.giveItem), the completion",
              "Text.Special(246:MYSTIC_RETRIEVER,10168),Mission.SetVar(Retrieve,1)|" +
              "Player.GiveItem(10168),Mission.Complete()",
              $"{CsFinish(0)}|{CsFinish(1)}");
        Check("c3 R2 call to serve: 402's finish sets Status 1, on any option",
              "Mission.SetVar(Status,1)",
              C2MRun(C2MHandler(sd, 0, fin, QC.Zone.PortJeuno, id: 402), Cs(true, 0, 0, option: 2)));
        string CsRetriever(int retrieve, bool gives)
        {
            var f = Cs(true, retrieve, 1);
            f.GiveResult = gives;
            string reply = C2MReply(C2MHandler(sd, 0, QuestHandlerKind.OnTrigger, QC.Zone.PortJeuno,
                                               QC.Npc.PortJeuno.MysticRetriever), f);
            return $"{string.Join(",", f.Calls)} {reply}";
        }
        Check("c3 R2 call to serve: the Mystic Retriever at Retrieve 1: the cipher, then the completion when given; " +
              "no completion when not; at Retrieve 0: nothing; no reply either way",
              "Player.GiveItem(10168),Mission.Complete() null|Player.GiveItem(10168) null| null",
              $"{CsRetriever(1, true)}|{CsRetriever(1, false)}|{CsRetriever(0, true)}");
    }

    // 2-4 Numbering Days: each part of promathiaMission alone
    static void RunC3R2NumberingDays()
    {
        int nd = QC.Mission.Rov.NumberingDays, cop = QC.MissionLog.Cop, darkness = QC.Mission.Cop.DarknessNamed;
        var d = new R.NumberingDays().Compile();
        string Door(bool darknessDone, int copMission)
        {
            var f = C3R2Fake(nd, nd);
            if (darknessDone) f.CompletedMissions.Add($"{cop}/{darkness}");
            f.CurrentMissions[cop] = copMission;
            return C2MReply(C2MHandler(d, 0, QuestHandlerKind.OnTrigger, QC.Zone.UpperJeuno,
                                       QC.Npc.UpperJeuno._6s1), f);
        }
        Check("c3 R2 numbering days: _6s1: the progress event 10221 (0, promathiaMission, 1, 0) at priority 1005: " +
              "Darkness Named not completed, CoP 717: 0; completed, 717: 1; not completed, 718: 1; completed, 718: 2",
              "ProgressEvent(10221,0,0,1,0):setPriority(1005) ProgressEvent(10221,0,1,1,0):setPriority(1005) " +
              "ProgressEvent(10221,0,1,1,0):setPriority(1005) ProgressEvent(10221,0,2,1,0):setPriority(1005)",
              $"{Door(false, 717)} {Door(true, 717)} {Door(false, 718)} {Door(true, 718)}");
        Check("c3 R2 numbering days: 10221's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, QC.Zone.UpperJeuno, id: 10221),
                     C3R2Fake(nd, nd, 0, 3)));
    }

    // 2-5 Inescapable Binds and 2-6 Desert Winds (Whitegate's zone-in), 2-9 Aphmau's Light, 2-10 Reunited, 2-11 Take
    // Wing
    static void RunC3R2Whitegate()
    {
        var fin = QuestHandlerKind.OnEventFinish;
        int cop = QC.MissionLog.Cop, toau = QC.MissionLog.Toau;
        int wp = QC.Mission.Cop.TheWarriorsPath, glory = QC.Mission.Toau.PassingGlory;

        int ib = QC.Mission.Rov.InescapableBinds;
        var bd = new R.InescapableBinds().Compile();
        bool Binds(int current, bool available, bool permit)
        {
            var f = C3R2Fake(ib, current);
            f.RhapsodiesAvailable = available;
            if (permit) f.KeyItems[QC.KeyItem.BoardingPermit] = true;
            return bd.States[0].IsMissionMatch(f);
        }
        Check("c3 R2 inescapable binds: the section holds current, available and the Boarding Permit (781) held; not " +
              "with any one of them false",
              "True False False False 781",
              $"{Binds(ib, true, true)} {Binds(QC.Mission.Rov.DesertWinds, true, true)} {Binds(ib, false, true)} " +
              $"{Binds(ib, true, false)} {QC.KeyItem.BoardingPermit}");
        int dw = QC.Mission.Rov.DesertWinds;
        var wd = new R.DesertWinds().Compile();
        Fake Unavailable(int current)
        {
            var f = C3R2Fake(dw, current);
            f.RhapsodiesAvailable = false;
            return f;
        }
        Check("c3 R2 desert winds: the section holds on current alone (unavailable, no permit: still); not with " +
              "Inescapable Binds current",
              "True False",
              $"{wd.States[0].IsMissionMatch(Unavailable(dw))} {wd.States[0].IsMissionMatch(C3R2Fake(dw, ib))}");
        foreach (var (name, d, id) in new[] { ("inescapable binds", bd, ib), ("desert winds", wd, dw) })
        {
            var zr = C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, QC.Zone.AhtUrhganWhitegate).Reply(C3R2Fake(id, id));
            Check($"c3 R2 {name}: Whitegate's zone-in: 165 with text table 0 (the Lua's {{ 165, 0 }})",
                  "Event(165,{text_table=0})/{165,0,0}",
                  $"{QuestContextFake.Describe(zr)}/{QuestContextFake.DescribeZoneIn(zr)}");
            string Update(int toauMission, bool gloryDone, bool pathDone, int option)
            {
                var f = C3R2Fake(id, id, 0, option);
                f.CurrentMissions[toau] = toauMission;
                if (gloryDone) f.CompletedMissions.Add($"{toau}/{glory}");
                if (pathDone) f.CompletedMissions.Add($"{cop}/{wp}");
                return C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventUpdate, QC.Zone.AhtUrhganWhitegate, id: 165), f);
            }
            Check($"c3 R2 {name}: 165's update on any option: (toauProgress, 0, copProgress, 0, 0, 0, 0, 0): ToAU " +
                  "10: 0; 11: 1; Passing Glory (4/17) completed alone: 1; both: 2; The Warriors Path (6/748) " +
                  "completed: copProgress 1",
                  "Player.UpdateEvent(0,0,0,0,0,0,0,0)|Player.UpdateEvent(1,0,0,0,0,0,0,0)|" +
                  "Player.UpdateEvent(1,0,0,0,0,0,0,0)|Player.UpdateEvent(2,0,0,0,0,0,0,0)|" +
                  "Player.UpdateEvent(0,0,1,0,0,0,0,0)|Player.UpdateEvent(2,0,1,0,0,0,0,0)",
                  $"{Update(10, false, false, 0)}|{Update(11, false, false, 1)}|{Update(10, true, false, 2)}|" +
                  $"{Update(11, true, false, 0)}|{Update(10, false, true, 0)}|{Update(19, true, true, 5)}");
            Check($"c3 R2 {name}: 165's finish completes, on any option",
                  "Mission.Complete()",
                  C2MRun(C2MHandler(d, 0, fin, QC.Zone.AhtUrhganWhitegate, id: 165), C3R2Fake(id, id, 0, 3)));
        }

        int al = QC.Mission.Rov.AphmausLight;
        var ad = new R.AphmausLight().Compile();
        string Gate(MissionScriptDefinition d, int mission, int toauMission)
        {
            var f = C3R2Fake(mission, mission);
            f.CurrentMissions[toau] = toauMission;
            return C2MReply(C2MHandler(d, 0, QuestHandlerKind.OnTrigger, QC.Zone.AhtUrhganWhitegate,
                                       QC.Npc.AhtUrhganWhitegate.ImperialWhitegate), f);
        }
        Check("c3 R2 aphmau's light: Imperial Whitegate: ToAU 10: UNABLE_TO_PROGRESS_ROV (Message priority); 11 and " +
              "45: the progress event 166 with text table 0",
              "MessageSpecial(50:UNABLE_TO_PROGRESS_ROV) ProgressEvent(166,{text_table=0}) " +
              "ProgressEvent(166,{text_table=0})",
              $"{Gate(ad, al, 10)} {Gate(ad, al, 11)} {Gate(ad, al, 45)}");
        string AlFinish(bool completes)
        {
            var f = C3R2Fake(al, al, 0, 2);
            f.CompleteResult = completes;
            return C2MRun(C2MHandler(ad, 0, fin, QC.Zone.AhtUrhganWhitegate, id: 166), f);
        }
        Check("c3 R2 aphmau's light: 166's finish completes, on any option, and nothing else on a failed completion",
              "Mission.Complete()|Mission.Complete()", $"{AlFinish(true)}|{AlFinish(false)}");
        Check("c3 R2 ever forward: Imperial Whitegate: the same two replies at ToAU 10, 11 and 45",
              "MessageSpecial(50:UNABLE_TO_PROGRESS_ROV) ProgressEvent(166,{text_table=0}) " +
              "ProgressEvent(166,{text_table=0})",
              $"{Gate(new R.EverForward().Compile(), QC.Mission.Rov.EverForward, 10)} " +
              $"{Gate(new R.EverForward().Compile(), QC.Mission.Rov.EverForward, 11)} " +
              Gate(new R.EverForward().Compile(), QC.Mission.Rov.EverForward, 45));

        int ru = QC.Mission.Rov.Reunited;
        var rd = new R.Reunited().Compile();
        string Nadeey(int candescence)
        {
            var f = C3R2Fake(ru, ru);
            f.AstralCandescenceValue = candescence;
            return C2MReply(C2MHandler(rd, 0, QuestHandlerKind.OnTrigger, QC.Zone.AhtUrhganWhitegate,
                                       QC.Npc.AhtUrhganWhitegate.Nadeey), f);
        }
        Check("c3 R2 reunited: Nadeey: the progress event 167, option 0 xi.besieged.getAstralCandescence() (the " +
              "fake's 1, then 0: the value is read), text table 0",
              "ProgressEvent(167,{[0]=1,text_table=0}) ProgressEvent(167,{[0]=0,text_table=0})",
              $"{Nadeey(1)} {Nadeey(0)}");
        Check("c3 R2 reunited: 167's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(rd, 0, fin, QC.Zone.AhtUrhganWhitegate, id: 167), C3R2Fake(ru, ru, 0, 3)));

        int tw = QC.Mission.Rov.TakeWing;
        var td = new R.TakeWing().Compile();
        string Area(bool pathDone)
        {
            var f = C3R2Fake(tw, tw);
            if (pathDone) f.CompletedMissions.Add($"{cop}/{wp}");
            return C2MReply(C2MHandler(td, 0, QuestHandlerKind.OnTriggerAreaEnter, QC.Zone.AhtUrhganWhitegate, id: 5),
                            f);
        }
        Check("c3 R2 take wing: area 5: the progress event 168, option 0 The Warriors Path completed (0, 1), text " +
              "table 0",
              "ProgressEvent(168,{[0]=0,text_table=0}) ProgressEvent(168,{[0]=1,text_table=0})",
              $"{Area(false)} {Area(true)}");
        Check("c3 R2 take wing: 168's finish completes, on any option",
              "Mission.Complete()",
              C2MRun(C2MHandler(td, 0, fin, QC.Zone.AhtUrhganWhitegate, id: 168), C3R2Fake(tw, tw, 0, 3)));
    }

    // 2-7 Ever Forward: the two sections, 166's finish both ways, the ten zones and their finishes
    static void RunC3R2EverForward()
    {
        int ef = QC.Mission.Rov.EverForward, rov = QC.MissionLog.Rov, toau = QC.MissionLog.Toau;
        var d = new R.EverForward().Compile();
        bool S(int state, int current, int toauMission)
        {
            var f = C3R2Fake(ef, current);
            f.CurrentMissions[toau] = toauMission;
            return d.States[state].IsMissionMatch(f);
        }
        Check("c3 R2 ever forward: section 1 holds current at any ToAU (10, 11); section 2 current with ToAU 11 or " +
              "later (11, 45), not at 10; neither with Aphmau's Light current",
              "True True False True True False False",
              $"{S(0, ef, 10)} {S(0, ef, 11)} {S(1, ef, 10)} {S(1, ef, 11)} {S(1, ef, 45)} " +
              $"{S(0, QC.Mission.Rov.AphmausLight, 11)} {S(1, QC.Mission.Rov.AphmausLight, 11)}");
        string Finish(bool completes)
        {
            var f = C3R2Fake(ef, ef, 0, 2);
            f.CompleteResult = completes;
            return C2MRun(C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, QC.Zone.AhtUrhganWhitegate, id: 166), f);
        }
        Check("c3 R2 ever forward: 166's finish: the completion, then on success player:completeMission of Aphmau's " +
              "Light (13/62) and player:addMission of Reunited (13/64); on a failed completion nothing more",
              $"Mission.Complete(),Player.CompleteMissionRaw({rov},62),Player.AddMission({rov},64)|Mission.Complete()",
              $"{Finish(true)}|{Finish(false)}");
        var zones = d.States[1].Handlers.Where(h => h.Kind == QuestHandlerKind.OnZoneIn).Select(h => h.Zone).ToArray();
        Check("c3 R2 ever forward: section 2's zone-ins are the Lua's nationZones, in its order (Bastok Markets to " +
              "Windurst Woods, by name)",
              "235 234 231 236 232 240 230 239 238 241",
              string.Join(" ", zones));
        Check("c3 R2 ever forward: the same ten as RoV 1-1's entry zones (a list of its own in the Lua and here)",
              string.Join(" ", new R.RhapsodiesOfVanadiel().Compile().States.SelectMany(s => s.Handlers)
                  .Where(h => h.Kind == QuestHandlerKind.OnZoneIn).Select(h => h.Zone).Distinct()),
              string.Join(" ", zones));
        Check("c3 R2 ever forward: each zone's reply 30039 (a plain event, the bridge returns 30039); each finish, " +
              "on any option: player:completeMission of Ever Forward (13/56), then addMission of Aphmau's Light " +
              "(13/62)",
              string.Join(" ", zones.Select(_ =>
                  $"Event(30039)/30039/Player.CompleteMissionRaw({rov},56),Player.AddMission({rov},62)")),
              string.Join(" ", zones.Select(z =>
              {
                  var f = C3R2Fake(ef, ef, 0, 1);
                  f.CurrentMissions[toau] = 11;
                  var r = C2MHandler(d, 1, QuestHandlerKind.OnZoneIn, z).Reply(f);
                  string run = C2MRun(C2MHandler(d, 1, QuestHandlerKind.OnEventFinish, z, id: 30039), f);
                  return $"{QuestContextFake.Describe(r)}/{QuestContextFake.DescribeZoneIn(r)}/{run}";
              })));
        Check("c3 R2 ever forward: section 1 holds Whitegate's two handlers only, section 2 the twenty",
              "50,50|20",
              $"{string.Join(",", d.States[0].Handlers.Select(h => h.Zone))}|{d.States[1].Handlers.Count}");
    }

    // the facet members R2 added, on the fake (the replays read them on the bridge)
    static void RunC3R2Last()
    {
        var f = new Fake();
        Check("c3 R2: the fake's xi.rhapsodies.charactersAvailable answers true and getAstralCandescence 1 unless set",
              "True 1", $"{f.RhapsodiesCharactersAvailable()} {f.AstralCandescence}");
    }
}
