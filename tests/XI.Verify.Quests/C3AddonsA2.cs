// XI.Verify.Quests -- quest rework C3 A2 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// Add-ons): A Moogle Kupo d'Etat 1-10 and its fight, the Chamber of Oracles' Roar! A Cat Burglar Bares Her Fangs, on
// C#, one fake check per arm no packet shows, as the Lua files had them: each section check on its operands, each
// reply's kind, the Mog House tables against xi.moghouse.moghouseZones, the Cardian fight's orb count and mods, the
// marker sets against the Lua table, the rewards and the battlefield's fields against the Lua file's text.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using MA = XI.QuestContent.Mission.Amk;
using A = XI.QuestContent.Missions.Amk;
using KI = XI.QuestContent.KeyItem;

internal static partial class Program
{
    internal static void RunC3AddonsA2()
    {
        Console.WriteLine("\n== c3 A2: A Moogle Kupo d'Etat 1-10 and Cat Burglar Bares Fangs on C# ==");
        RunC3A2Headers();
        RunC3A2MogHouse();
        RunC3A2Jeuno();
        RunC3A2Errand();
        RunC3A2Grotto();
        RunC3A2Rescue();
        RunC3A2Battlefield();
    }

    const int A2Log = QC.MissionLog.Amk;

    // a fake on one AMK mission: the AMK current, its status, the option
    static Fake A2Fake(int id, int current, int status = 0, int option = 0)
    {
        var f = new Fake { ThisMission = (MissionLog.AMK, id), Option = option };
        f.CurrentMissions[A2Log] = current;
        f.MissionStatuses[A2Log] = status;
        return f;
    }

    // a fake whose trade match records the items it asks for and answers Result
    sealed class A2TradeProbe : QuestContextFake
    {
        public readonly List<string> Matched = new List<string>();
        public bool Result;

        public override bool Matches(params (int Item, int Qty)[] items)
        {
            Matched.Add(string.Join(",", items.Select(i => $"{i.Item}x{i.Qty}")));
            return Result;
        }
    }

    // a handler's reply on any fake, "null" for none, "threw: ..." for a throw
    static string A2Reply(QuestHandlerDecl h, QuestContextFake f)
    {
        try
        {
            var r = h.Fixed ?? h.Reply(f);
            return r == null ? "null" : QuestContextFake.Describe(r);
        }
        catch (Exception e)
        {
            return "threw: " + e.Message;
        }
    }

    // the handlers of a state of one kind: zone:entity (an NPC's) or zone:#id (a zone-wide one's)
    static string A2Where(MissionScriptDefinition d, int state, QuestHandlerKind kind) =>
        string.Join(",", d.States[state].Handlers.Where(h => h.Kind == kind)
            .Select(h => h.Entity != null ? $"{h.Zone}:{h.Entity}" : $"{h.Zone}:#{h.Id}"));

    static string A2Match(MissionScriptDefinition d, int state, Fake f) => N6Try(() =>
        d.States[state].IsMissionMatch(f).ToString());

    static void RunC3A2Headers()
    {
        var all = new MissionScript[]
        {
            new A.AMoogleKupoDetat(), new A.DrenchedItBeganWithARaindrop(), new A.HastenInAJamInJeuno(),
            new A.WelcomeToMyDecrepitDomicile(), new A.CursesAHorrificallyHarrowingHex(),
            new A.AnErrandTheProfessorsPrice(), new A.ShockArrantAbuseOfAuthority(),
            new A.LenderBewareReadTheFinePrint(),
            new A.RescueAMooglesLaborOfLove(), new A.RoarACatBurglarBaresHerFangs(),
        };
        string[] files =
        {
            "01_A_Moogle_Kupo_dEtat", "02_Drenched_It_Began_with_a_Raindrop", "03_Hasten_In_a_Jam_in_Jeuno",
            "04_Welcome_To_My_Decrepit_Domicile", "05_Curses_A_Horrifically_Harrowing_Hex",
            "06_An_Errand_The_Professors_Price", "07_Shock_Arrant_Abuse_of_Authority",
            "08_Lender_Beware_Read_the_Fine_Print", "09_Rescue_A_Moogles_Labor_of_Love",
            "10_Roar_A_Cat_Burglar_Bares_Her_Fangs",
        };
        Check("c3 A2 amk: 10 missions: clean, each LegacyPath its Lua file's require name",
              string.Join(",", files.Select(f => $"|scripts/missions/amk/{f}")),
              string.Join(",", all.Select(m => $"{string.Join(" | ", QuestScriptValidator.Validate(m.Compile()))}|" +
                  $"{m.LegacyPath}")));
        Check("c3 A2 amk: the mission keys (log AMK, each Lua file's constant)",
              "A_MOOGLE_KUPO_DETAT,DRENCHED_IT_BEGAN_WITH_A_RAINDROP,HASTEN_IN_A_JAM_IN_JEUNO," +
              "WELCOME_TO_MY_DECREPIT_DOMICILE,CURSES_A_HORRIFICALLY_HARROWING_HEX,AN_ERRAND_THE_PROFESSORS_PRICE," +
              "SHOCK_ARRANT_ABUSE_OF_AUTHORITY,LENDER_BEWARE_READ_THE_FINE_PRINT,RESCUE_A_MOOGLES_LABOR_OF_LOVE," +
              "ROAR_A_CAT_BURGLAR_BARES_HER_FANGS|AMK",
              $"{string.Join(",", all.Select(m => m.Compile().ConstName))}|" +
              string.Join(",", all.Select(m => m.Compile().Log).Distinct()));
        // each reward is { nextMission = { xi.mission.log_id.AMK, <the next> } } and nothing else
        Check("c3 A2 amk: each reward: the next AMK mission (2 to 11); no item, key item, gil, bayld, exp, title, " +
              "rank points, rank, items, key items or item params",
              string.Join(",", Enumerable.Range(1, 10).Select(i => $"AMK/{i}/0")),
              string.Join(",", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.NextLog}/{r.NextMission}/" + new object[]
                  {
                      r.Item, r.KeyItem, r.Gil, r.Bayld, r.Exp, r.Title, r.RankPoints, r.Rank, r.Items, r.KeyItems,
                      r.ItemParams,
                  }.Count(x => x != null))));
        Check("c3 A2 amk: the mission ids (0 to 9)",
              "0,1,2,3,4,5,6,7,8,9",
              string.Join(",", MA.AMoogleKupoDetat, MA.DrenchedItBeganWithARaindrop, MA.HastenInAJamInJeuno,
                  MA.WelcomeToMyDecrepitDomicile, MA.CursesAHorrificallyHarrowingHex, MA.AnErrandTheProfessorsPrice,
                  MA.ShockArrantAbuseOfAuthority, MA.LenderBewareReadTheFinePrint, MA.RescueAMooglesLaborOfLove,
                  MA.RoarACatBurglarBaresHerFangs));
    }

    // xi.moghouse.moghouseZones, in the Lua table's order
    static readonly ushort[] A2MogZones =
    {
        QC.Zone.AlZahbi, QC.Zone.AhtUrhganWhitegate, QC.Zone.SouthernSanDoriaS, QC.Zone.BastokMarketsS,
        QC.Zone.WindurstWatersS, QC.Zone.SouthernSanDoria, QC.Zone.NorthernSanDoria, QC.Zone.PortSanDoria,
        QC.Zone.BastokMines, QC.Zone.BastokMarkets, QC.Zone.PortBastok, QC.Zone.WindurstWaters,
        QC.Zone.WindurstWalls, QC.Zone.PortWindurst, QC.Zone.WindurstWoods, QC.Zone.RuludeGardens,
        QC.Zone.UpperJeuno, QC.Zone.LowerJeuno, QC.Zone.PortJeuno, QC.Zone.WesternAdoulin, QC.Zone.EasternAdoulin,
    };

    static void RunC3A2MogHouse()
    {
        // 1: A Moogle Kupo d'Etat
        var d1 = new A.AMoogleKupoDetat().Compile();
        int m1 = MA.AMoogleKupoDetat;
        Check("c3 A2 amk 1: one section, current, the Moogle's trigger and 30023's finish in each of the 21 Mog " +
              "House " +
              "zones of xi.moghouse.moghouseZones, in its order",
              $"1|True|{string.Join(",", A2MogZones.Select(z => $"{z}:Moogle"))}|" +
              string.Join(",", A2MogZones.Select(z => $"{z}:#30023")),
              $"{d1.States.Count}|{d1.States[0].MissionMatches.Single().IsCurrent}|" +
              $"{A2Where(d1, 0, QuestHandlerKind.OnTrigger)}|{A2Where(d1, 0, QuestHandlerKind.OnEventFinish)}");
        Fake F1(int current = 0, bool home = true, int level = 10, int notSeen = 0, int? enable = 1,
                bool? enableBool = null)
        {
            var f = A2Fake(m1, current);
            f.InMogHouseHome = home;
            f.MainLevel = level;
            f.CharVars["HQuest[moghouseExpo]notSeen"] = notSeen;
            if (enable != null) f.MainSettings["ENABLE_AMK"] = enable.Value;
            if (enableBool != null) f.MainBools["ENABLE_AMK"] = enableBool.Value;
            return f;
        }
        Check("c3 A2 amk 1: the section: current, ENABLE_AMK the number 1, in a home-nation Mog House, main level 10 " +
              "or more (11 too; 9 not), notSeen 0; each part alone fails it (ENABLE_AMK 2, 0, unset or the boolean " +
              "true; abroad; level 9; notSeen 1; another mission current)",
              "True|True|False|False|False|False|False|False|False|False|False",
              string.Join("|", A2Match(d1, 0, F1()), A2Match(d1, 0, F1(level: 11)), A2Match(d1, 0, F1(enable: 2)),
                  A2Match(d1, 0, F1(enable: 0)), A2Match(d1, 0, F1(enable: null)),
                  A2Match(d1, 0, F1(enable: null, enableBool: true)), A2Match(d1, 0, F1(home: false)),
                  A2Match(d1, 0, F1(level: 9)), A2Match(d1, 0, F1(notSeen: 1)),
                  A2Match(d1, 0, F1(notSeen: -1)), A2Match(d1, 0, F1(current: 1))));
        Check("c3 A2 amk 1: each Moogle's trigger: progressEvent 30023",
              string.Join(",", A2MogZones.Select(_ => "ProgressEvent(30023)")),
              string.Join(",", d1.States[0].Handlers.Where(h => h.Kind == QuestHandlerKind.OnTrigger)
                  .Select(h => A2Reply(h, F1()))));
        string Fin1(QuestHandlerDecl h, int option, bool ok)
        {
            var f = F1();
            f.Option = option;
            f.CompleteResult = ok;
            return N6Run(h, f);
        }
        Check("c3 A2 amk 1: each 30023 finish completes the mission on any option (0, 1), whatever its answer",
              string.Join(",", A2MogZones.Select(_ => "Mission.Complete()/Mission.Complete()/Mission.Complete()")),
              string.Join(",", d1.States[0].Handlers.Where(h => h.Kind == QuestHandlerKind.OnEventFinish)
                  .Select(h => $"{Fin1(h, 0, true)}/{Fin1(h, 1, true)}/{Fin1(h, 0, false)}")));

        // 2: Drenched! It Began with a Raindrop
        var d2 = new A.DrenchedItBeganWithARaindrop().Compile();
        int m2 = MA.DrenchedItBeganWithARaindrop;
        Check("c3 A2 amk 2: one section, current, the Moogle's trade and 30024's finish in each of the 21 Mog House " +
              "zones, in moghouseZones' order; no trigger",
              $"1|True|{string.Join(",", A2MogZones.Select(z => $"{z}:Moogle"))}|" +
              $"{string.Join(",", A2MogZones.Select(z => $"{z}:#30024"))}|",
              $"{d2.States.Count}|{d2.States[0].MissionMatches.Single().IsCurrent}|" +
              $"{A2Where(d2, 0, QuestHandlerKind.OnTrade)}|{A2Where(d2, 0, QuestHandlerKind.OnEventFinish)}|" +
              A2Where(d2, 0, QuestHandlerKind.OnTrigger));
        Fake F2(int current, bool home)
        {
            var f = A2Fake(m2, current);
            f.InMogHouseHome = home;
            return f;
        }
        Check("c3 A2 amk 2: the section: current and in a home-nation Mog House; abroad or another current fails; " +
              "no level, setting or var read (level 1, ENABLE_AMK unset)",
              "True|False|False",
              $"{A2Match(d2, 0, F2(m2, true))}|{A2Match(d2, 0, F2(m2, false))}|{A2Match(d2, 0, F2(m2 + 1, true))}");
        string Trade2(QuestHandlerDecl h, bool result)
        {
            var p = new A2TradeProbe { Result = result, ThisMission = (MissionLog.AMK, m2) };
            p.CurrentMissions[A2Log] = m2;
            return $"{A2Reply(h, p)}[{string.Join(";", p.Matched)}]";
        }
        string items = $"{QC.Item.OrcishPlateArmor}x1,{QC.Item.QuadavBackscale}x1,{QC.Item.YagudoCaulk}x1";
        Check("c3 A2 amk 2: each Moogle's trade: exactly one Orcish Plate Armor, one Quadav Backscale and one Yagudo " +
              "Caulk (npcUtil.tradeMatches): progressEvent 30024; another trade: nothing",
              string.Join(",", A2MogZones.Select(_ => $"ProgressEvent(30024)[{items}]/null[{items}]")),
              string.Join(",", d2.States[0].Handlers.Where(h => h.Kind == QuestHandlerKind.OnTrade)
                  .Select(h => $"{Trade2(h, true)}/{Trade2(h, false)}")));
        string Fin2(QuestHandlerDecl h, int option, bool ok)
        {
            var f = F2(m2, true);
            f.Option = option;
            f.CompleteResult = ok;
            return N6Run(h, f);
        }
        Check("c3 A2 amk 2: each 30024 finish completes the mission, then takes the trade when the completion " +
              "succeeded (on any option); a failed completion leaves the items",
              string.Join(",", A2MogZones.Select(_ =>
                  "Mission.Complete(),Trade.Complete()/Mission.Complete(),Trade.Complete()/Mission.Complete()")),
              string.Join(",", d2.States[0].Handlers.Where(h => h.Kind == QuestHandlerKind.OnEventFinish)
                  .Select(h => $"{Fin2(h, 0, true)}/{Fin2(h, 2, true)}/{Fin2(h, 0, false)}")));
    }

    static void RunC3A2Jeuno()
    {
        var trig = QuestHandlerKind.OnTrigger;
        var fin = QuestHandlerKind.OnEventFinish;
        ushort uj = QC.Zone.UpperJeuno, ww = QC.Zone.WindurstWalls;
        string door = QC.Npc.UpperJeuno.InconspicuousDoor, shantotto = QC.Npc.WindurstWalls.Shantotto;

        // 3: Hasten! In a Jam in Jeuno?
        var d3 = new A.HastenInAJamInJeuno().Compile();
        int m3 = MA.HastenInAJamInJeuno;
        Check("c3 A2 amk 3: one section, current, any status (5 too), no other check: the door's 10178 " +
              "(progressEvent) and its finish; another mission current fails",
              $"1|True|True|False|{uj}:{door}|{uj}:#10178|ProgressEvent(10178)",
              $"{d3.States.Count}|{A2Match(d3, 0, A2Fake(m3, m3))}|{A2Match(d3, 0, A2Fake(m3, m3, 5))}|" +
              $"{A2Match(d3, 0, A2Fake(m3, m3 + 1))}|{A2Where(d3, 0, trig)}|{A2Where(d3, 0, fin)}|" +
              A2Reply(C2MHandler(d3, 0, trig, uj, door), A2Fake(m3, m3)));
        Check("c3 A2 amk 3: 10178's finish completes the mission on any option, whatever its answer",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()",
              $"{N6Run(C2MHandler(d3, 0, fin, uj, id: 10178), A2Fake(m3, m3))}|" +
              $"{N6Run(C2MHandler(d3, 0, fin, uj, id: 10178), A2Fake(m3, m3, option: 1))}|" +
              N6Run(C2MHandler(d3, 0, fin, uj, id: 10178), A2Comp(A2Fake(m3, m3), false)));

        // 4: Welcome! To My Decrepit Domicile
        var d4 = new A.WelcomeToMyDecrepitDomicile().Compile();
        int m4 = MA.WelcomeToMyDecrepitDomicile;
        int[] kis = { KI.SturdyMetalStrip, KI.PieceOfRuggedTreeBark, KI.SavoryLambRoast };
        Check("c3 A2 amk 4: three sections, current, status 0, 1, 2; each matches its status only and only while " +
              "current",
              "3|True,False,False|False,True,False|False,False,True|False,False,False",
              $"{d4.States.Count}|" + string.Join("|", Enumerable.Range(0, 4).Select(st => string.Join(",",
                  Enumerable.Range(0, 3).Select(i => A2Match(d4, i, A2Fake(m4, st < 3 ? m4 : m4 + 1, st < 3 ? st : 0)))
              ))));
        Check("c3 A2 amk 4: the door per section: its key item: 10179, 10180, 10181; without: the reminders 10186, " +
              "10187, 10188 (all progressEvent); another section's key item does not count",
              "ProgressEvent(10179)/ProgressEvent(10186)/ProgressEvent(10186)|" +
              "ProgressEvent(10180)/ProgressEvent(10187)/ProgressEvent(10187)|" +
              "ProgressEvent(10181)/ProgressEvent(10188)/ProgressEvent(10188)",
              string.Join("|", Enumerable.Range(0, 3).Select(i =>
              {
                  var h = C2MHandler(d4, i, trig, uj, door);
                  return $"{A2Reply(h, N6Keys(A2Fake(m4, m4, i), kis[i]))}/{A2Reply(h, A2Fake(m4, m4, i))}/" +
                         A2Reply(h, N6Keys(A2Fake(m4, m4, i), kis.Where(k => k != kis[i]).ToArray()));
              })));
        Check("c3 A2 amk 4: the finishes: 10179 takes the strip and sets status 1; 10180 takes the bark and sets " +
              "status 2 (on any option); 10181 completes and takes the roast; a failed completion keeps the roast",
              $"Player.DelKeyItem({kis[0]}),Player.SetMissionStatus({A2Log},1)|" +
              $"Player.DelKeyItem({kis[1]}),Player.SetMissionStatus({A2Log},2)|" +
              $"Mission.Complete(),Player.DelKeyItem({kis[2]})|Mission.Complete()|" +
              $"Player.DelKeyItem({kis[0]}),Player.SetMissionStatus({A2Log},1)",
              $"{N6Run(C2MHandler(d4, 0, fin, uj, id: 10179), A2Fake(m4, m4, 0))}|" +
              $"{N6Run(C2MHandler(d4, 1, fin, uj, id: 10180), A2Fake(m4, m4, 1, 3))}|" +
              $"{N6Run(C2MHandler(d4, 2, fin, uj, id: 10181), A2Fake(m4, m4, 2))}|" +
              $"{N6Run(C2MHandler(d4, 2, fin, uj, id: 10181), A2Comp(A2Fake(m4, m4, 2), false))}|" +
              N6Run(C2MHandler(d4, 0, fin, uj, id: 10179), A2Fake(m4, m4, 0, 2)));
        Check("c3 A2 amk 4: one finish per section, on its own csid",
              $"{uj}:#10179|{uj}:#10180|{uj}:#10181",
              $"{A2Where(d4, 0, fin)}|{A2Where(d4, 1, fin)}|{A2Where(d4, 2, fin)}");

        // 5: Curses! A Horrifically Harrowing Hex
        var d5 = new A.CursesAHorrificallyHarrowingHex().Compile();
        int m5 = MA.CursesAHorrificallyHarrowingHex;
        Check("c3 A2 amk 5: one section, current, any status: Shantotto's 506 (progressEvent) and its finish",
              $"1|True|True|False|{ww}:{shantotto}|{ww}:#506|ProgressEvent(506)",
              $"{d5.States.Count}|{A2Match(d5, 0, A2Fake(m5, m5))}|{A2Match(d5, 0, A2Fake(m5, m5, 3))}|" +
              $"{A2Match(d5, 0, A2Fake(m5, m5 - 1))}|{A2Where(d5, 0, trig)}|{A2Where(d5, 0, fin)}|" +
              A2Reply(C2MHandler(d5, 0, trig, ww, shantotto), A2Fake(m5, m5)));
        Check("c3 A2 amk 5: 506's finish completes the mission on any option, whatever its answer",
              "Mission.Complete()|Mission.Complete()",
              $"{N6Run(C2MHandler(d5, 0, fin, ww, id: 506), A2Fake(m5, m5, option: 4))}|" +
              N6Run(C2MHandler(d5, 0, fin, ww, id: 506), A2Comp(A2Fake(m5, m5), false)));

        // 7: Shock! Arrant Abuse of Authority
        var d7 = new A.ShockArrantAbuseOfAuthority().Compile();
        int m7 = MA.ShockArrantAbuseOfAuthority, chest = KI.MoldyWormEatenChest;
        Fake F7(int current, bool hasChest, int status = 0)
        {
            var f = A2Fake(m7, current, status);
            if (hasChest) f.KeyItems[chest] = true;
            f.AmkDigZone = 104;
            f.AmkDigSiteEventIds[104] = 2;
            f.AmkDigSiteEventIds[2] = 9;
            return f;
        }
        Check("c3 A2 amk 7: two sections, current, any status: without the chest, with it; each fails on the other " +
              "and while another mission is current",
              "2|True,False|False,True|True,False|False,False",
              $"{d7.States.Count}|{A2Match(d7, 0, F7(m7, false))},{A2Match(d7, 1, F7(m7, false))}|" +
              $"{A2Match(d7, 0, F7(m7, true))},{A2Match(d7, 1, F7(m7, true))}|" +
              $"{A2Match(d7, 0, F7(m7, false, 2))},{A2Match(d7, 1, F7(m7, false, 2))}|" +
              $"{A2Match(d7, 0, F7(m7 + 1, false))},{A2Match(d7, 1, F7(m7 + 1, true))}");
        string Door7(int state, Fake f)
        {
            var r = A2Reply(C2MHandler(d7, state, trig, uj, door), f);
            return $"{r}[{string.Join(",", f.Calls)}]";
        }
        Check("c3 A2 amk 7: the door without the chest: 10189 (progressEvent) with the digging zone's eventID " +
              "(getDiggingZone, then digSites[zone].eventID, not the zone itself); with it: 10183; no finish for 10189",
              "ProgressEvent(10189,2)[Player.AmkDiggingZone()]|ProgressEvent(10183)[]|" +
              $"|{uj}:#10183",
              $"{Door7(0, F7(m7, false))}|{Door7(1, F7(m7, true))}|{A2Where(d7, 0, fin)}|{A2Where(d7, 1, fin)}");
        Check("c3 A2 amk 7: 10183's finish completes the mission and takes the chest (on any option); a failed " +
              "completion keeps it",
              $"Mission.Complete(),Player.DelKeyItem({chest})|Mission.Complete(),Player.DelKeyItem({chest})|" +
              "Mission.Complete()",
              $"{N6Run(C2MHandler(d7, 1, fin, uj, id: 10183), F7(m7, true))}|" +
              $"{N6Run(C2MHandler(d7, 1, fin, uj, id: 10183), A2Opt(F7(m7, true), 1))}|" +
              N6Run(C2MHandler(d7, 1, fin, uj, id: 10183), A2Comp(F7(m7, true), false)));
    }

    static Fake A2Comp(Fake f, bool ok)
    {
        f.CompleteResult = ok;
        return f;
    }

    static Fake A2Opt(Fake f, int option)
    {
        f.Option = option;
        return f;
    }

    static void RunC3A2Errand()
    {
        var trig = QuestHandlerKind.OnTrigger;
        var fin = QuestHandlerKind.OnEventFinish;
        ushort uj = QC.Zone.UpperJeuno, ww = QC.Zone.WindurstWalls, ohr = QC.Zone.OuterHorutotoRuins;
        string door = QC.Npc.UpperJeuno.InconspicuousDoor, shantotto = QC.Npc.WindurstWalls.Shantotto,
               qm1 = QC.Npc.OuterHorutotoRuins.qm1;
        var d = new A.AnErrandTheProfessorsPrice().Compile();
        int m6 = MA.AnErrandTheProfessorsPrice;
        int[] orbs = { KI.OrbOfSwords, KI.OrbOfCups, KI.OrbOfBatons, KI.OrbOfCoins };
        int fruit = KI.RipeStarfruit;
        Fake F(int current, int status = 0, int option = 0, bool starfruit = false, bool zone = false, int gil = 0,
               params int[] keys)
        {
            var f = N6Keys(A2Fake(m6, current, status, option), keys);
            if (starfruit) f.KeyItems[fruit] = true;
            f.ZoningFlag = zone;
            f.GilHeld = gil;
            f.MobIds["CUSTOM_CARDIAN_OFFSET"] = 17232100;
            f.AmkDigZone = 104;
            f.AmkDigSiteEventIds[104] = 2;
            f.AmkDigSiteEventIds[2] = 9;
            return f;
        }

        Check("c3 A2 amk 6: three sections: any current, status 0 (go get the starfruit); any current, status 0 " +
              "(got it); current, status 1",
              "3|null/0|null/0|True/1",
              $"{d.States.Count}|" + string.Join("|", d.States.Select(s =>
              {
                  var m = s.MissionMatches.Single();
                  return $"{m.IsCurrent?.ToString() ?? "null"}/{m.Status?.ToString() ?? "null"}";
              })));
        Check("c3 A2 amk 6: section 1: the AMK current at this mission or later (6, 7, 10; not 5), status 0 (not 1), " +
              "no starfruit; the zoning flag not read",
              "True|True|True|False|False|False|True",
              string.Join("|", A2Match(d, 0, F(m6)), A2Match(d, 0, F(m6 + 1)),
                  A2Match(d, 0, F(MA.RoarACatBurglarBaresHerFangs)),
                  A2Match(d, 0, F(m6 - 1)), A2Match(d, 0, F(m6, 1)), A2Match(d, 0, F(m6, starfruit: true)),
                  A2Match(d, 0, F(m6, zone: true))));
        Check("c3 A2 amk 6: section 2: at this mission or later (6, 7; not 5), status 0 (not 1), the starfruit (not " +
              "without), the zoning flag off (not on)",
              "True|True|False|False|False|False",
              string.Join("|", A2Match(d, 1, F(m6, starfruit: true)), A2Match(d, 1, F(m6 + 1, starfruit: true)),
                  A2Match(d, 1, F(m6 - 1, starfruit: true)), A2Match(d, 1, F(m6, 1, starfruit: true)),
                  A2Match(d, 1, F(m6)), A2Match(d, 1, F(m6, starfruit: true, zone: true))));
        Check("c3 A2 amk 6: section 3: current (not 7), status 1 (not 0, 2), with or without the starfruit",
              "True|True|False|False|False",
              string.Join("|", A2Match(d, 2, F(m6, 1)), A2Match(d, 2, F(m6, 1, starfruit: true)),
                  A2Match(d, 2, F(m6 + 1, 1)), A2Match(d, 2, F(m6, 0)), A2Match(d, 2, F(m6, 2))));
        Check("c3 A2 amk 6: the handlers: section 1 Shantotto and qm1, 100's finish; section 2 Shantotto and qm1, " +
              "507's finish; section 3 Shantotto and the door, 10182's finish",
              $"{ww}:{shantotto},{ohr}:{qm1}|{ohr}:#100|{ww}:{shantotto},{ohr}:{qm1}|{ww}:#507|" +
              $"{ww}:{shantotto},{uj}:{door}|{uj}:#10182",
              string.Join("|", A2Where(d, 0, trig), A2Where(d, 0, fin), A2Where(d, 1, trig), A2Where(d, 1, fin),
                  A2Where(d, 2, trig), A2Where(d, 2, fin)));

        // section 1
        Check("c3 A2 amk 6: section 1's Shantotto: 508 (progressEvent)", "ProgressEvent(508)",
              A2Reply(C2MHandler(d, 0, trig, ww, shantotto), F(m6)));
        var q1 = C2MHandler(d, 0, trig, ohr, qm1);
        string ifHad = $"MessageSpecial({ohr}:IF_HAD_ORBS,{string.Join(",", orbs)})";
        Check("c3 A2 amk 6: section 1's qm1: any one orb (each alone, all four): 100 (progressEvent); none: " +
              "IF_HAD_ORBS with the four orbs (swords, cups, batons, coins); other key items do not count",
              $"ProgressEvent(100)|ProgressEvent(100)|ProgressEvent(100)|ProgressEvent(100)|ProgressEvent(100)|" +
              $"{ifHad}|{ifHad}",
              string.Join("|", orbs.Select(o => A2Reply(q1, F(m6, keys: o))).Concat(new[]
              {
                  A2Reply(q1, F(m6, keys: orbs)), A2Reply(q1, F(m6)), A2Reply(q1, F(m6, keys: KI.PeachCoralKey)),
              })));

        var f100 = C2MHandler(d, 0, fin, ohr, id: 100);
        // the fight on the fake: the orbs taken, the confrontation's ids, the mods each id got
        string Fight(int option, params int[] held)
        {
            var f = F(m6, option: option, keys: held);
            var r = N6Run(f100, f);
            if (r.StartsWith("threw")) return r;
            var calls = f.Calls;
            var del = calls.Where(c => c.StartsWith("Player.DelKeyItem")).Select(c => c.Substring(18).TrimEnd(')'));
            var conf = calls.Where(c => c.StartsWith("Player.ConfrontationStart")).ToList();
            var mods = calls.Where(c => c.StartsWith("Player.MobSetModsById")).ToList();
            var modIds = mods.Select(c => c.Substring(22, c.IndexOf(',') - 22));
            var modSets = mods.Select(c => c.Substring(c.IndexOf(',') + 1).TrimEnd(')')).Distinct();
            string order = string.Join("", calls.Select(c => c.StartsWith("Player.DelKeyItem") ? "D"
                : c.StartsWith("Player.ConfrontationStart") ? "C" : c.StartsWith("Player.MobSetModsById") ? "M" : "?")
                .Aggregate(new List<string>(), (l, x) => { if (l.Count == 0 || l[^1] != x) l.Add(x); return l; }));
            return $"del {string.Join(" ", del)}; {string.Join(";", conf)}; ids {string.Join(" ", modIds)}; " +
                   $"mods {string.Join(";", modSets)}; {order}";
        }
        string Ids(int n) => string.Join(" ", Enumerable.Range(17232100, n));
        string Conf(int n) => $"Player.ConfrontationStart({Ids(n)},onWin,35)";
        Check("c3 A2 amk 6: 100's finish: option 0 (and 2): nothing",
              "|", $"{N6Run(f100, F(m6, keys: orbs))}|{N6Run(f100, F(m6, option: 2, keys: orbs))}");
        Check("c3 A2 amk 6: 100's finish option 1, one orb each alone: it is taken, 15 Cardians from " +
              "CUSTOM_CARDIAN_OFFSET (confrontation, onWin, distance 35), each its orb's mod immune (0) and the " +
              "other three vulnerable (-10000): swords SLASH_SDT, cups IMPACT_SDT, batons PIERCE_SDT, coins " +
              "UDMGMAGIC; the orbs taken first, the confrontation, then the mods",
              $"del {orbs[0]}; {Conf(15)}; ids {Ids(15)}; mods SLASH_SDT=0 IMPACT_SDT=-10000 PIERCE_SDT=-10000 " +
              $"UDMGMAGIC=-10000; DCM|" +
              $"del {orbs[1]}; {Conf(15)}; ids {Ids(15)}; mods SLASH_SDT=-10000 IMPACT_SDT=0 PIERCE_SDT=-10000 " +
              $"UDMGMAGIC=-10000; DCM|" +
              $"del {orbs[2]}; {Conf(15)}; ids {Ids(15)}; mods SLASH_SDT=-10000 IMPACT_SDT=-10000 PIERCE_SDT=0 " +
              $"UDMGMAGIC=-10000; DCM|" +
              $"del {orbs[3]}; {Conf(15)}; ids {Ids(15)}; mods SLASH_SDT=-10000 IMPACT_SDT=-10000 " +
              $"PIERCE_SDT=-10000 UDMGMAGIC=0; DCM",
              string.Join("|", orbs.Select(o => Fight(1, o))));
        Check("c3 A2 amk 6: 100's finish option 1: two orbs: 15 Cardians; three: 10; all four: 5 (each held orb " +
              "taken and immune)",
              $"del {orbs[0]} {orbs[3]}; {Conf(15)}; ids {Ids(15)}; mods SLASH_SDT=0 IMPACT_SDT=-10000 " +
              $"PIERCE_SDT=-10000 UDMGMAGIC=0; DCM|" +
              $"del {orbs[1]} {orbs[2]} {orbs[3]}; {Conf(10)}; ids {Ids(10)}; mods SLASH_SDT=-10000 IMPACT_SDT=0 " +
              $"PIERCE_SDT=0 UDMGMAGIC=0; DCM|" +
              $"del {string.Join(" ", orbs)}; {Conf(5)}; ids {Ids(5)}; mods SLASH_SDT=0 IMPACT_SDT=0 PIERCE_SDT=0 " +
              $"UDMGMAGIC=0; DCM",
              $"{Fight(1, orbs[0], orbs[3])}|{Fight(1, orbs[1], orbs[2], orbs[3])}|{Fight(1, orbs)}");
        Check("c3 A2 amk 6: 100's finish option 1 with no orb (the trigger never offers it): 15 Cardians, all four " +
              "vulnerable, nothing taken",
              $"del ; {Conf(15)}; ids {Ids(15)}; mods SLASH_SDT=-10000 IMPACT_SDT=-10000 PIERCE_SDT=-10000 " +
              "UDMGMAGIC=-10000; CM",
              Fight(1));
        var onWin = d.Core.Callbacks.Single();
        var winFake = F(m6);
        onWin.Run(winFake);
        var fightFake = F(m6, option: 1, keys: orbs[0]);
        N6Run(f100, fightFake);
        Check("c3 A2 amk 6: the one callback, onWin: INITIATING_TRANSMISSION from the CUSTOM_CARDIAN_OFFSET mob of " +
              "Outer Horutoto Ruins, then the starfruit and the Peach Coral Key; the fight passes it",
              $"onWin|Player.MessageTextFromMob({ohr},CUSTOM_CARDIAN_OFFSET,INITIATING_TRANSMISSION)," +
              $"Player.GiveKeyItem({fruit}),Player.GiveKeyItem({KI.PeachCoralKey})|True",
              $"{onWin.Name}|{string.Join(",", winFake.Calls)}|{ReferenceEquals(fightFake.ConfrontationOnWin, onWin)}");

        // section 2
        var s507 = C2MHandler(d, 1, trig, ww, shantotto);
        Check("c3 A2 amk 6: section 2's Shantotto: 507 (progressEvent) with 0, the gil, and 0 at 5000 gil or more " +
              "(5000, 9999), 1 below (4999, 0)",
              "ProgressEvent(507,0,5000,0)|ProgressEvent(507,0,9999,0)|ProgressEvent(507,0,4999,1)|" +
              "ProgressEvent(507,0,0,1)",
              string.Join("|", new[] { 5000, 9999, 4999, 0 }
                  .Select(g => A2Reply(s507, F(m6, starfruit: true, gil: g)))));
        var f507 = C2MHandler(d, 1, fin, ww, id: 507);
        Check("c3 A2 amk 6: 507's finish: option 0 (don't pay): the zoning flag set; option 1 (pay): 5000 gil, the " +
              "starfruit and status 1 (with 4999 gil too: the finish does not test, the engine's delGil does); " +
              "option 2: nothing",
              $"Player.SetNeedToZone(True)|Player.DelGil(5000),Player.DelKeyItem({fruit})," +
              $"Player.SetMissionStatus({A2Log},1)|Player.DelGil(5000),Player.DelKeyItem({fruit})," +
              $"Player.SetMissionStatus({A2Log},1)|",
              string.Join("|", N6Run(f507, F(m6, starfruit: true, gil: 6000)),
                  N6Run(f507, F(m6, option: 1, starfruit: true, gil: 6000)),
                  N6Run(f507, F(m6, option: 1, starfruit: true, gil: 4999)),
                  N6Run(f507, F(m6, option: 2, starfruit: true, gil: 6000))));
        Check("c3 A2 amk 6: section 2's qm1: CANNOT_ENTER_BATTLEFIELD with the starfruit, at priority 1000 (with or " +
              "without orbs)",
              $"MessageSpecial({ohr}:CANNOT_ENTER_BATTLEFIELD,{fruit}):setPriority(1000)|" +
              $"MessageSpecial({ohr}:CANNOT_ENTER_BATTLEFIELD,{fruit}):setPriority(1000)",
              $"{A2Reply(C2MHandler(d, 1, trig, ohr, qm1), F(m6, starfruit: true))}|" +
              A2Reply(C2MHandler(d, 1, trig, ohr, qm1), F(m6, starfruit: true, keys: orbs)));

        // section 3
        Check("c3 A2 amk 6: section 3's Shantotto: 509 (progressEvent); the door: 10182 (progressEvent) with the " +
              "digging zone's eventID (not the zone)",
              "ProgressEvent(509)|ProgressEvent(10182,2)",
              $"{A2Reply(C2MHandler(d, 2, trig, ww, shantotto), F(m6, 1))}|" +
              A2Reply(C2MHandler(d, 2, trig, uj, door), F(m6, 1)));
        Check("c3 A2 amk 6: 10182's finish completes the mission on any option, whatever its answer",
              "Mission.Complete()|Mission.Complete()",
              $"{N6Run(C2MHandler(d, 2, fin, uj, id: 10182), F(m6, 1, 1))}|" +
              N6Run(C2MHandler(d, 2, fin, uj, id: 10182), A2Comp(F(m6, 1), false)));
    }

    static void RunC3A2Grotto()
    {
        var trig = QuestHandlerKind.OnTrigger;
        var fin = QuestHandlerKind.OnEventFinish;
        ushort ssg = QC.Zone.SeaSerpentGrotto, uj = QC.Zone.UpperJeuno;
        string sconce = QC.Npc.SeaSerpentGrotto.ShadySconce, basin = QC.Npc.SeaSerpentGrotto.WaterfallBasin,
               door = QC.Npc.UpperJeuno.InconspicuousDoor;
        foreach (var (m, id, label) in new (MissionScript, int, string)[]
        {
            (new A.LenderBewareReadTheFinePrint(), MA.LenderBewareReadTheFinePrint, "amk 8"),
            (new A.RoarACatBurglarBaresHerFangs(), MA.RoarACatBurglarBaresHerFangs, "amk 10"),
        })
        {
            var d = m.Compile();
            Check($"c3 A2 {label}: three sections, current, status 0, 1, 2; each matches its status only and only " +
                  "while current",
                  "3|True,False,False|False,True,False|False,False,True|False,False,False",
                  $"{d.States.Count}|" + string.Join("|", Enumerable.Range(0, 4).Select(st => string.Join(",",
                      Enumerable.Range(0, 3).Select(i =>
                          A2Match(d, i, A2Fake(id, st < 3 ? id : id - 1, st < 3 ? st : 0)))))));
            Check($"c3 A2 {label}: the handlers: the sconce and 19's finish; the sconce, the basin and 20's finish; " +
                  "the door and 10184's finish",
                  $"{ssg}:{sconce}|{ssg}:#19|{ssg}:{sconce},{ssg}:{basin}|{ssg}:#20|{uj}:{door}|{uj}:#10184",
                  string.Join("|", A2Where(d, 0, trig), A2Where(d, 0, fin), A2Where(d, 1, trig), A2Where(d, 1, fin),
                      A2Where(d, 2, trig), A2Where(d, 2, fin)));
            Check($"c3 A2 {label}: the replies: status 0's sconce 19 (progressEvent, 176); status 1's sconce 22 (a " +
                  "plain event), its basin 20 (progressEvent); status 2's door 10184 (progressEvent)",
                  "ProgressEvent(19,176)|Event(22)|ProgressEvent(20)|ProgressEvent(10184)",
                  string.Join("|", A2Reply(C2MHandler(d, 0, trig, ssg, sconce), A2Fake(id, id, 0)),
                      A2Reply(C2MHandler(d, 1, trig, ssg, sconce), A2Fake(id, id, 1)),
                      A2Reply(C2MHandler(d, 1, trig, ssg, basin), A2Fake(id, id, 1)),
                      A2Reply(C2MHandler(d, 2, trig, uj, door), A2Fake(id, id, 2))));
            var f19 = C2MHandler(d, 0, fin, ssg, id: 19);
            var f20 = C2MHandler(d, 1, fin, ssg, id: 20);
            var f10184 = C2MHandler(d, 2, fin, uj, id: 10184);
            Check($"c3 A2 {label}: 19's finish: option 1 sets status 1; 0 and 2 nothing; 20's finish sets status 2 " +
                  "on any option; 10184's completes on any option, whatever its answer",
                  $"Player.SetMissionStatus({A2Log},1)|||Player.SetMissionStatus({A2Log},2)|" +
                  $"Player.SetMissionStatus({A2Log},2)|Mission.Complete()|Mission.Complete()",
                  string.Join("|", N6Run(f19, A2Fake(id, id, 0, 1)), N6Run(f19, A2Fake(id, id, 0, 0)),
                      N6Run(f19, A2Fake(id, id, 0, 2)), N6Run(f20, A2Fake(id, id, 1, 0)),
                      N6Run(f20, A2Fake(id, id, 1, 3)), N6Run(f10184, A2Fake(id, id, 2, 1)),
                      N6Run(f10184, A2Comp(A2Fake(id, id, 2), false))));
        }
    }

    // the Lua file's markerSets, as its text has them
    static readonly int[][] A2MarkerSets =
    {
        new[] { 1, 2, 5, 7, 8, 11, 14, 19, 20 },
        new[] { 3, 4, 6, 9, 11, 13, 16, 17, 18 },
        new[] { 2, 6, 7, 8, 10, 12, 15, 19, 20 },
        new[] { 1, 3, 4, 5, 8, 9, 10, 17, 18 },
        new[] { 2, 4, 7, 11, 12, 13, 15, 16, 20 },
        new[] { 1, 3, 5, 6, 8, 9, 14, 18, 19 },
        new[] { 2, 5, 7, 10, 11, 12, 15, 16, 17 },
        new[] { 1, 3, 4, 6, 8, 13, 14, 17, 20 },
        new[] { 2, 4, 7, 9, 10, 11, 16, 18, 19 },
        new[] { 3, 5, 6, 12, 13, 14, 15, 18, 20 },
    };

    static void RunC3A2Rescue()
    {
        var trig = QuestHandlerKind.OnTrigger;
        var fin = QuestHandlerKind.OnEventFinish;
        ushort qc = QC.Zone.QuicksandCaves, coo = QC.Zone.ChamberOfOracles;
        string geo = QC.Npc.QuicksandCaves.GoblinGeologist, qm = QC.Npc.QuicksandCaves.qmamk,
               circle = QC.Npc.ChamberOfOracles.ShimmeringCircle;
        var d = new A.RescueAMooglesLaborOfLove().Compile();
        int m9 = MA.RescueAMooglesLaborOfLove, talisman = KI.NavaratnaTalisman, map = KI.MapOfTheQuicksandCaves;
        int[] stones = Enumerable.Range(KI.StoneOfSurya, 9).ToArray();
        const string progress = "Mission[10][8]progress", markerSet = "Mission[10][8]markerSet";
        Fake F(int current, int prog = 0, int set = 0, bool hasMap = false, bool hasTalisman = false,
               int option = 0, int status = 0, params int[] keys)
        {
            var f = N6Keys(A2Fake(m9, current, status, option), keys);
            f.CharVars[progress] = prog;
            f.CharVars[markerSet] = set;
            if (hasMap) f.KeyItems[map] = true;
            if (hasTalisman) f.KeyItems[talisman] = true;
            f.NpcIdLists["QM_AMK"] = Enumerable.Range(17629700, 20).ToArray();
            return f;
        }

        Check("c3 A2 amk 9: the Lua's stones are nine consecutive key items, Surya to Ketu",
              $"{KI.StoneOfSurya},{KI.StoneOfChandra},{KI.StoneOfMangala},{KI.StoneOfBudha},{KI.StoneOfBrihaspati}," +
              $"{KI.StoneOfShukra},{KI.StoneOfShani},{KI.StoneOfRahu},{KI.StoneOfKetu}",
              string.Join(",", stones));
        Check("c3 A2 amk 9: four sections: current; any; any; current; no status read",
              "4|True/null|null/null|null/null|True/null",
              $"{d.States.Count}|" + string.Join("|", d.States.Select(s =>
              {
                  var m = s.MissionMatches.Single();
                  return $"{m.IsCurrent?.ToString() ?? "null"}/{m.Status?.ToString() ?? "null"}";
              })));
        Check("c3 A2 amk 9: section 1: current (not 10), progress 0 (not 1), any status (3)",
              "True|False|False|True",
              string.Join("|", A2Match(d, 0, F(m9)), A2Match(d, 0, F(m9 + 1)), A2Match(d, 0, F(m9, 1)),
                  A2Match(d, 0, F(m9, status: 3))));
        int[] eight = stones.Take(8).ToArray();
        Check("c3 A2 amk 9: section 2: at this mission or later (9, 10; not 8), progress 1 (not 0, 2), not all nine " +
              "stones (none, eight, each one missing alone), no talisman",
              "True|True|False|False|False|True|True|False|False|" +
              string.Join(",", stones.Select(_ => "True")),
              string.Join("|", A2Match(d, 1, F(m9, 1)), A2Match(d, 1, F(m9 + 1, 1)), A2Match(d, 1, F(m9 - 1, 1)),
                  A2Match(d, 1, F(m9, 0)), A2Match(d, 1, F(m9, 2)), A2Match(d, 1, F(m9, 1, keys: eight)),
                  A2Match(d, 1, F(m9, 1, status: 5)), A2Match(d, 1, F(m9, 1, keys: stones)),
                  A2Match(d, 1, F(m9, 1, hasTalisman: true))) + "|" +
              string.Join(",", stones.Select(s => A2Match(d, 1, F(m9, 1, keys: stones.Where(x => x != s).ToArray())))));
        Check("c3 A2 amk 9: section 3: at this mission or later (9, 10; not 8), all nine stones (each one missing " +
              "fails), no talisman; the progress not read (0, 1)",
              "True|True|False|False|True|" + string.Join(",", stones.Select(_ => "False")),
              string.Join("|", A2Match(d, 2, F(m9, 1, keys: stones)), A2Match(d, 2, F(m9 + 1, 0, keys: stones)),
                  A2Match(d, 2, F(m9 - 1, 1, keys: stones)), A2Match(d, 2, F(m9, 1, hasTalisman: true, keys: stones)),
                  A2Match(d, 2, F(m9, 0, keys: stones))) + "|" +
              string.Join(",", stones.Select(s => A2Match(d, 2, F(m9, 1, keys: stones.Where(x => x != s).ToArray())))));
        Check("c3 A2 amk 9: section 4: current (not 10, not 8) and the talisman (not without); progress and stones " +
              "not read",
              "True|False|False|False|True",
              string.Join("|", A2Match(d, 3, F(m9, hasTalisman: true)), A2Match(d, 3, F(m9 + 1, hasTalisman: true)),
                  A2Match(d, 3, F(m9 - 1, hasTalisman: true)), A2Match(d, 3, F(m9)),
                  A2Match(d, 3, F(m9, 1, hasTalisman: true, keys: stones))));
        Check("c3 A2 amk 9: the handlers: section 1 the geologist, 100's finish; section 2 the geologist and " +
              "qm_amk, no finish; section 3 the geologist, 100's finish; section 4 the geologist and the " +
              "Shimmering_Circle, 5's finish",
              $"{qc}:{geo}|{qc}:#100|{qc}:{geo},{qc}:{qm}||{qc}:{geo}|{qc}:#100|{qc}:{geo},{coo}:{circle}|{coo}:#5",
              string.Join("|", A2Where(d, 0, trig), A2Where(d, 0, fin), A2Where(d, 1, trig), A2Where(d, 1, fin),
                  A2Where(d, 2, trig), A2Where(d, 2, fin), A2Where(d, 3, trig), A2Where(d, 3, fin)));

        // the geologist's replies and getMarkerSet
        string Geo(int state, Fake f)
        {
            f.Rolls.Enqueue(7);
            var r = A2Reply(C2MHandler(d, state, trig, qc, geo), f);
            return $"{r}[{string.Join(",", f.Calls)}]";
        }
        string roll = $"Player.RandomInt(1,10),Player.SetCharVar({markerSet},7,0)";
        Check("c3 A2 amk 9: section 1's geologist: 100 (progressEvent) with 0, the map (1/0), the set: a saved set " +
              "as it is (no roll), none saved rolled 1 to 10 and saved",
              $"ProgressEvent(100,0,1,3)[]|ProgressEvent(100,0,0,7)[{roll}]",
              $"{Geo(0, F(m9, set: 3, hasMap: true))}|{Geo(0, F(m9))}");
        Check("c3 A2 amk 9: section 2's geologist: 100 (progressEvent) with 2, the map, the set (saved, or rolled " +
              "and saved)",
              $"ProgressEvent(100,2,0,4)[]|ProgressEvent(100,2,1,7)[{roll}]",
              $"{Geo(1, F(m9, 1, 4))}|{Geo(1, F(m9, 1, hasMap: true))}");
        Check("c3 A2 amk 9: section 3's geologist: 100 (progressEvent) with 1, the map, 0; no set read or rolled",
              "ProgressEvent(100,1,1,0)[]|ProgressEvent(100,1,0,0)[]",
              $"{Geo(2, F(m9, 1, 5, hasMap: true, keys: stones))}|{Geo(2, F(m9, 1, keys: stones))}");
        var f4 = F(m9, hasTalisman: true);
        Check("c3 A2 amk 9: section 4's geologist: GRANT_YOU_EASY_ENTRANCE with the talisman, sent by the handler; " +
              "no action returned",
              $"null|Text.Special({qc}:GRANT_YOU_EASY_ENTRANCE,{talisman})",
              $"{A2Reply(C2MHandler(d, 3, trig, qc, geo), f4)}|{string.Join(",", f4.Calls)}");
        Check("c3 A2 amk 9: section 4's Shimmering_Circle: 5 (progressEvent)", "ProgressEvent(5)",
              A2Reply(C2MHandler(d, 3, trig, coo, circle), F(m9, hasTalisman: true)));

        // qm_amk
        var qh = C2MHandler(d, 1, trig, qc, qm);
        string Qm(int set, int index, params int[] keys)
        {
            var f = F(m9, 1, set, keys: keys);
            f.Npc = new QuestNpcFake(17629700 + index - 1);
            return A2Reply(qh, f);
        }
        // the expected stone per qm index of each set, from the Lua table: the n-th marker of the set the n-th stone
        string Expected(int set) => string.Join(",", Enumerable.Range(1, 20).Select(i =>
        {
            int n = Array.IndexOf(A2MarkerSets[set - 1], i);
            return n < 0 ? "null" : $"KeyItem({stones[n]})";
        }));
        Check("c3 A2 amk 9: qm_amk per set (1 to 10) and per QM_AMK index (1 to 20): the n-th of the set gives the " +
              "n-th stone (a keyItem action), any other answers nothing",
              string.Join("|", Enumerable.Range(1, 10).Select(Expected)),
              string.Join("|", Enumerable.Range(1, 10).Select(s =>
                  string.Join(",", Enumerable.Range(1, 20).Select(i => Qm(s, i))))));
        Check("c3 A2 amk 9: qm_amk with no set saved: NOTHING_OUT_OF_ORDINARY (the zone's text, not the default's " +
              "release) on a qm of any set; a stone already held: nothing; the others held do not matter",
              $"MessageSpecial({qc}:NOTHING_OUT_OF_ORDINARY)|MessageSpecial({qc}:NOTHING_OUT_OF_ORDINARY)|null|" +
              $"KeyItem({stones[1]})",
              $"{Qm(0, 1)}|{Qm(0, 3)}|{Qm(1, 1, stones[0])}|{Qm(1, 2, stones[0], stones[2])}");

        // the finishes
        Check("c3 A2 amk 9: section 1's 100 finish: progress 1 (on any option)",
              $"Player.SetCharVar({progress},1,0)|Player.SetCharVar({progress},1,0)",
              $"{N6Run(C2MHandler(d, 0, fin, qc, id: 100), F(m9))}|" +
              N6Run(C2MHandler(d, 0, fin, qc, id: 100), F(m9, option: 2)));
        Check("c3 A2 amk 9: section 3's 100 finish: the nine stones taken (Surya to Ketu), the set cleared, the " +
              "talisman given (on any option)",
              string.Join(",", stones.Select(s => $"Player.DelKeyItem({s})")) +
              $",Player.SetCharVar({markerSet},0,0),Player.GiveKeyItem({talisman})",
              N6Run(C2MHandler(d, 2, fin, qc, id: 100), F(m9, 1, 5, option: 1, keys: stones)));
        Check("c3 A2 amk 9: 5's finish completes the mission on any option, whatever its answer",
              "Mission.Complete()|Mission.Complete()",
              $"{N6Run(C2MHandler(d, 3, fin, coo, id: 5), F(m9, hasTalisman: true, option: 1))}|" +
              N6Run(C2MHandler(d, 3, fin, coo, id: 5), A2Comp(F(m9, hasTalisman: true), false)));
    }

    static void RunC3A2Battlefield()
    {
        var s = new QC.Battlefields.ChamberOfOracles.CatBurglarBaresFangs();
        var d = (BattlefieldMissionData)s.Data;
        int amk = QC.MissionLog.Amk, roar = MA.RoarACatBurglarBaresHerFangs;
        Check("c3 A2 roar bf: validates clean, its key and LegacyPath",
              $"|{QC.BattlefieldKey.CatBurglarBaresFangs}|scripts/battlefields/Chamber_of_Oracles/" +
              "cat_burglar_bares_fangs",
              $"{string.Join(" | ", BattlefieldScriptValidator.Validate(s))}|{s.Key}|{s.LegacyPath}");
        // the Lua file's BattlefieldMission:new fields, as its text has them
        Check("c3 A2 roar bf: the Lua file's fields (zone, id, no exp loss, mission, trusts, 6, MAX_LEVEL, 30 " +
              "minutes, index 8, entry SC_Entrance, exit Shimmering_Circle, the AMK log and Roar!, the status " +
              "from the AMK log, whole, required 0, no skip, experimental, allowed areas 1 only)",
              $"{QC.Zone.ChamberOfOracles} {QC.Battlefield.CatBurglarBaresFangs} False True True 6 MAX_LEVEL 0 " +
              "1800 8 " +
              $"SC_Entrance Shimmering_Circle {amk} {roar} {amk} null 0 null 0 True 1",
              $"{d.ZoneId} {d.BattlefieldId} {d.CanLoseExp} {d.IsMission} {d.AllowTrusts} {d.MaxPlayers} " +
              $"{d.LevelCapSetting} {d.LevelCap} {d.TimeLimit} {d.Index} {string.Join(",", d.EntryNpcs)} " +
              $"{string.Join(",", d.ExitNpcs)} {(int?)d.MissionArea} {d.Mission} {(int?)d.MissionStatusArea} " +
              $"{d.MissionStatus?.ToString() ?? "null"} {d.RequiredMissionStatus} " +
              $"{d.SkipMissionStatus?.ToString() ?? "null"} {d.SkipStatus} {d.Experimental} " +
              $"{string.Join(",", d.AllowedAreas)}");
        var k = d.RequiredKeyItems;
        Check("c3 A2 roar bf: requiredKeyItems: the Navaratna Talisman (a plain key item), no message, initiator " +
              "only, not kept, no delete message",
              $"{KI.NavaratnaTalisman}:False null True False null null",
              $"{string.Join(",", k.Items.Select(x => $"{string.Join("+", x.Ids)}:{x.IsTable}"))} " +
              $"{k.Message?.ToString() ?? "null"} {k.OnlyInitiator} {k.Keep} " +
              $"{k.MessageArgs?.Length.ToString() ?? "null"} {k.DeleteMessage?.ToString() ?? "null"}");
        Check("c3 A2 roar bf: Battlefield:new's defaults the file leaves (no area, title, xp, required items, " +
              "loss params, crates, loot, essential mobs, paths; subjob, wipe grace, timer; delay 5; no debuff " +
              "cleanup)",
              "0 0 0 True True True True True True True True True True 5 False",
              $"{d.Area} {d.Title} {d.GrantXP} {d.RequiredItems == null} {d.LossEventParams == null} " +
              $"{d.ArmouryCrates == null} {d.Loot.Count == 0} {d.EssentialMobs.Count == 0} " +
              $"{d.Paths.Count == 0} {d.AllowSubjob} {d.HasWipeGrace} {d.ShowTimer} {d.RequiredVar == null} " +
              $"{d.DelayToExit} {d.CleanupDebuffs}");
        string G(BattlefieldGroup g) =>
            $"{N6Ids(g)} {g.AreaMobIds.All(a => a.All(x => x.Key == QC.Mob.ChamberOfOracles.NANAA_MIHGO))} " +
            $"{g.Superlink} {g.SuperlinkGroup?.ToString() ?? "null"} {N6Spawned(g.Spawned)} " +
            $"{N6Spawned(g.Stationary)} {g.AllDeath != null} {g.Death != null} {g.RandomDeath != null} " +
            $"{g.Setup != null}";
        Check("c3 A2 roar bf: three groups, all NANAA_MIHGO + offset (stride 6 per area), superlink group 1: " +
              "Nanaa Mihgo +0/+6/+12 with allDeath; +3-5/+9-11/+15-17; +1,2/+7,8/+13,14 not spawned",
              "0;6;12 True False 1 null null True False False False|" +
              "3,4,5;9,10,11;15,16,17 True False 1 null null False False False False|" +
              "1,2;7,8;13,14 True False 1 False null False False False False",
              string.Join("|", d.Groups.Select(G)));
        string Won() => N6Try(() =>
        {
            var v = new BattlefieldViewFake { Area = 1 };
            d.Groups[0].AllDeath(new BattlefieldContextFake(s) { Battlefield = v }, null);
            return string.Join(",", v.Calls);
        });
        Check("c3 A2 roar bf: Nanaa Mihgo's allDeath: WON", "Battlefield.SetStatus(2)", Won());
        Check("c3 A2 roar bf: overrides no hook (the win is BattlefieldMission's); its coverage labels",
              "|group:1:allDeath,requiredKeyItems,exit:Shimmering_Circle",
              $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
              string.Join(",", s.CoverageLabels()));
    }
}
