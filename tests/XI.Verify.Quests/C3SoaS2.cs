// XI.Verify.Quests -- quest rework C3 S2 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// SoA): Seekers of Adoulin 2-3 to 2-7-3 (thirteen missions) on C#, one fake check per arm no packet shows, as the Lua
// files had them: each mission's key, LegacyPath and reward; each section check on each of its operands; each reply
// on the reads it branches on (its kind printed); each finish on its option, on complete's answer and the reads it
// writes from; the imprimatur gate's amount; The Celennia Memorial Library's status read at position 21 and its 125
// finish (the waived handler); Behind the Sluices' five sections.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC3SoaS2()
    {
        Console.WriteLine("\n== c3 S2: SoA 2-3 to 2-7-3 on C# ==");
        RunC3S2Twin();
        RunC3S2Honor();
        RunC3S2Watergarden();
        RunC3S2Friction();
        RunC3S2Celennia();
        RunC3S2Toil();
        RunC3S2Ygnas();
        RunC3S2Calamity();
        RunC3S2Promise();
        RunC3S2Prey();
        RunC3S2Sluices();
        RunC3S2Leafkin();
        RunC3S2Yggdrasil();
    }

    // a fake whose imprimatur gate records the amount each call asks, and whose status read at a position answers
    // StatusAt (recording the position asked) when it is set, else the base fake's read
    sealed class S2Fake : QuestContextFake
    {
        public readonly List<int> GateAmounts = new List<int>();
        public readonly List<int> PositionsAsked = new List<int>();
        public int? StatusAt;

        public override bool SoaImprimaturGate(int gateAmount)
        {
            GateAmounts.Add(gateAmount);
            return SoaGateOpen;
        }

        public override int MissionStatus(int missionLog, int pos)
        {
            PositionsAsked.Add(pos);
            return StatusAt ?? base.MissionStatus(missionLog, pos);
        }
    }

    // a fake on one SoA mission at day 8000: the log's current mission (this one by default), its status, the option
    static S2Fake S2F(int id, int current = -1, int status = 0, int option = 0)
    {
        var f = new S2Fake { ThisMission = (MissionLog.SoA, id), Option = option, UniqueDay = 8000 };
        f.CurrentMissions[S1Log] = current < 0 ? id : current;
        f.MissionStatuses[S1Log] = status;
        return f;
    }

    // a reply handler's reply and the calls it made on the way ("<reply>/<calls>")
    static string S2Both(QuestHandlerDecl h, QuestContextFake f)
    {
        string reply = S1Reply(h, f);
        return reply + "/" + string.Join(",", f.Calls);
    }

    static readonly ushort Lib = QC.Zone.CelenniaMemorialLibrary;

    static void S2Var(QuestContextFake f, int id, string name, int value) =>
        f.MissionVars[$"{S1Log}/{id}/{name}"] = value;

    // the clean / key / LegacyPath / reward line of a mission (key item/next log/next mission)
    static MissionScriptDefinition S2Header(string label, MissionScript m, string key, string path, string reward)
    {
        var d = m.Compile();
        var r = d.Reward;
        Check($"c3 S2 {label}: clean, its key and LegacyPath, the reward (bayld/key item/title/next log/next mission)",
              $"|{key}|{path}|{reward}",
              $"{string.Join(" | ", QuestScriptValidator.Validate(d))}|{m.Key}|{m.LegacyPath}|{r.Bayld}/{r.KeyItem}/" +
              $"{r.Title}/{r.NextLog}/{r.NextMission}");
        return d;
    }

    // a one-section mission: the section holds while current, not while the next mission is current
    static void S2CurrentOnly(string label, MissionScriptDefinition d, int id, int next)
    {
        Check($"c3 S2 {label}: the section holds while current only (not with the next mission current)",
              "True False", $"{S1Match(d, 0, S2F(id))} {S1Match(d, 0, S2F(id, next))}");
    }

    static void RunC3S2Twin()
    {
        int id = QC.Mission.Soa.TheTwinWorldTrees, next = QC.Mission.Soa.HonorAndAudacity;
        var d = S2Header("twin", new QC.Missions.Soa.TheTwinWorldTrees(), QC.MissionKey.Soa.TheTwinWorldTrees,
                         "scripts/missions/soa/2_3_The_Twin_World_Trees", $"///SoA/{next}");
        S2CurrentOnly("twin", d, id, next);
        Check("c3 S2 twin: Levil's reply is an event 127", "Event(127)",
              S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil), S2F(id)));
        var area = S1Csid(d, 0, S1Area, QC.Zone.EasternAdoulin, 2);
        string A(int timer)
        {
            var f = S2F(id);
            S2Var(f, id, "Timer", timer);
            return S1Reply(area, f);
        }
        Check("c3 S2 twin: Eastern Adoulin's trigger area 2 (day 8000) plays a progressEvent 1503 with the Timer 0, " +
              "7999 or 8000; nothing with 8001",
              "ProgressEvent(1503)|ProgressEvent(1503)|ProgressEvent(1503)|null",
              $"{A(0)}|{A(7999)}|{A(8000)}|{A(8001)}");
        Check("c3 S2 twin: 1503's finish completes on options 0 and 1", "Mission.Complete()|Mission.Complete()",
              $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.EasternAdoulin, 1503), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.EasternAdoulin, 1503), S2F(id, option: 1))}");
    }

    static void RunC3S2Honor()
    {
        int id = QC.Mission.Soa.HonorAndAudacity, next = QC.Mission.Soa.TheWatergardenColiseum;
        var d = S2Header("honor", new QC.Missions.Soa.HonorAndAudacity(), QC.MissionKey.Soa.HonorAndAudacity,
                         "scripts/missions/soa/2_4_0_Honor_and_Audacity", $"///SoA/{next}");
        S2CurrentOnly("honor", d, id, next);
        Check("c3 S2 honor: Levil an event 127; the Rala Waterways zone-in an event 342 at status 0 and 2 (the " +
              "zone-in hands the csid alone to the engine)",
              "Event(127)|Event(342)|Event(342)",
              $"{S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil), S2F(id))}|" +
              $"{S1Reply(S1Csid(d, 0, S1Zone, QC.Zone.RalaWaterways), S2F(id))}|" +
              $"{S1Reply(S1Csid(d, 0, S1Zone, QC.Zone.RalaWaterways), S2F(id, status: 2))}");
        Check("c3 S2 honor: 342's finish completes", "Mission.Complete()",
              S1Run(S1Csid(d, 0, S1Fin, QC.Zone.RalaWaterways, 342), S2F(id)));
    }

    static void RunC3S2Watergarden()
    {
        int id = QC.Mission.Soa.TheWatergardenColiseum, next = QC.Mission.Soa.FrictionAndFissures;
        var d = S2Header("watergarden", new QC.Missions.Soa.TheWatergardenColiseum(),
                         QC.MissionKey.Soa.TheWatergardenColiseum,
                         "scripts/missions/soa/2_4_1_The_Watergarden_Coliseum",
                         $"///SoA/{next}");
        Check("c3 S2 watergarden: the section holds while current at status 0 only (not at 1, not with Friction and " +
              "Fissures current)",
              "True False False",
              $"{S1Match(d, 0, S2F(id))} {S1Match(d, 0, S2F(id, status: 1))} {S1Match(d, 0, S2F(id, next))}");
        Check("c3 S2 watergarden: Yeggha Dolashi plays a progressEvent 0", "ProgressEvent(0)",
              S1Reply(S1Npc(d, 0, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.YegghaDolashi), S2F(id)));
        var fin = S1Csid(d, 0, S1Fin, QC.Zone.RalaWaterways, 0);
        var no = S2F(id);
        no.CompleteResult = false;
        Check("c3 S2 watergarden: 0's finish completes, then (complete true) sets Friction and Fissures' Timer to " +
              "tomorrow (8001); complete false: nothing after it",
              $"Mission.Complete(),Player.SetMissionVar(12,{next},Timer,8001)|Mission.Complete()",
              $"{S1Run(fin, S2F(id))}|{S1Run(fin, no)}");
    }

    static void RunC3S2Friction()
    {
        int id = QC.Mission.Soa.FrictionAndFissures, next = QC.Mission.Soa.TheCelenniaMemorialLibrary;
        var d = S2Header("friction", new QC.Missions.Soa.FrictionAndFissures(), QC.MissionKey.Soa.FrictionAndFissures,
                         "scripts/missions/soa/2_5_0_Friction_and_Fissures", $"///SoA/{next}");
        S2CurrentOnly("friction", d, id, next);
        var levil = S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil);
        string L(int timer)
        {
            var f = S2F(id);
            S2Var(f, id, "Timer", timer);
            return S1Reply(levil, f);
        }
        Check("c3 S2 friction: Levil (day 8000) plays a progressEvent 123 with the Timer 0, 7999 or 8000; an event " +
              "127 with 8001",
              "ProgressEvent(123)|ProgressEvent(123)|ProgressEvent(123)|Event(127)",
              $"{L(0)}|{L(7999)}|{L(8000)}|{L(8001)}");
        Check("c3 S2 friction: 123's finish completes", "Mission.Complete()",
              S1Run(S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 123), S2F(id)));
    }

    static void RunC3S2Celennia()
    {
        int id = QC.Mission.Soa.TheCelenniaMemorialLibrary, next = QC.Mission.Soa.ForWhomDoWeToil;
        var d = S2Header("celennia", new QC.Missions.Soa.TheCelenniaMemorialLibrary(),
                         QC.MissionKey.Soa.TheCelenniaMemorialLibrary,
                         "scripts/missions/soa/2_5_1_The_Celennia_Memorial_Library", $"///SoA/{next}");
        S2CurrentOnly("celennia", d, id, next);
        var levil = S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil);
        string L(int? at, int status = 0)
        {
            var f = S2F(id, status: status);
            f.StatusAt = at;
            string r = S1Reply(levil, f);
            return $"{r} pos {string.Join(",", f.PositionsAsked)}";
        }
        Check("c3 S2 celennia: Levil reads the status at position 21 (the mission id); the base fake (as the engine) " +
              "answers 0 for it at status 0 and at 1: an event 124; a read answering 1 or 2 would play a " +
              "progressEvent 125, answering 0 an event 124",
              "Event(124) pos 21|Event(124) pos 21|ProgressEvent(125) pos 21|ProgressEvent(125) pos 21|" +
              "Event(124) pos 21",
              $"{L(null)}|{L(null, 1)}|{L(1)}|{L(2)}|{L(0)}");
        Check("c3 S2 celennia: 125's finish (the waived handler: no play sends 125) completes on options 0 and 1",
              "Mission.Complete()|Mission.Complete()",
              $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 125), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 125), S2F(id, option: 1))}");
        Check("c3 S2 celennia: Yefafa plays a progressEvent 1 (284), History a progressEvent 1003 (1)",
              "ProgressEvent(1,284)|ProgressEvent(1003,1)",
              $"{S1Reply(S1Npc(d, 0, Lib, QC.Npc.CelenniaMemorialLibrary.Yefafa), S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, Lib, QC.Npc.CelenniaMemorialLibrary.History), S2F(id))}");
        var upd = S1Csid(d, 0, S1Upd, QC.Zone.CelenniaMemorialLibrary, 1003);
        Check("c3 S2 celennia: 1003's update on option 1 sets status 1, then updates the event with 284; options 0 " +
              "and 2 nothing",
              "Player.SetMissionStatus(12,1),Player.UpdateEvent(284)||",
              $"{S1Run(upd, S2F(id, option: 1))}|{S1Run(upd, S2F(id, option: 0))}|{S1Run(upd, S2F(id, option: 2))}");
    }

    static void RunC3S2Toil()
    {
        int id = QC.Mission.Soa.ForWhomDoWeToil, next = QC.Mission.Soa.AimingForYgnas;
        var d = S2Header("toil", new QC.Missions.Soa.ForWhomDoWeToil(), QC.MissionKey.Soa.ForWhomDoWeToil,
                         "scripts/missions/soa/2_5_2_For_Whom_Do_We_Toil",
                         $"/{QC.KeyItem.NoteDetailingSeditiousPlans}//SoA/{next}");
        S2CurrentOnly("toil", d, id, next);
        Check("c3 S2 toil: Levil's reply is an event 126", "Event(126)",
              S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil), S2F(id)));
        var gate = S1Npc(d, 0, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.SluiceGate6);
        string G(int status, int fails = 0, int timer = 0, bool complete = true)
        {
            var f = S2F(id, status: status);
            S2Var(f, id, "failCount", fails);
            S2Var(f, id, "Timer", timer);
            f.CompleteResult = complete;
            return S2Both(gate, f);
        }
        Check("c3 S2 toil: Sluice Gate #6 (day 8000) at status 1 plays a progressEvent 343 with failCount 0 or 2 and " +
              "the Timer 0 or 8000; nothing with failCount 3, with the Timer 8001, at status 0 and at 3",
              "ProgressEvent(343)/|ProgressEvent(343)/|ProgressEvent(343)/|null/|null/|null/|null/",
              $"{G(1)}|{G(1, 2)}|{G(1, 0, 8000)}|{G(1, 3)}|{G(1, 0, 8001)}|{G(0)}|{G(3)}");
        Check("c3 S2 toil: at status 2 (any failCount or Timer) the gate completes the mission and answers no " +
              "action, whatever complete answers",
              "NoAction()/Mission.Complete()|NoAction()/Mission.Complete()|NoAction()/Mission.Complete()",
              $"{G(2)}|{G(2, 3, 8001)}|{G(2, complete: false)}");
        var zone = S1Csid(d, 0, S1Zone, QC.Zone.RalaWaterways);
        Check("c3 S2 toil: the Rala Waterways zone-in plays an event 356 at status 0 only (1 and 2: nothing)",
              "Event(356)|null|null",
              $"{S1Reply(zone, S2F(id))}|{S1Reply(zone, S2F(id, status: 1))}|{S1Reply(zone, S2F(id, status: 2))}");
        var f343 = S1Csid(d, 0, S1Fin, QC.Zone.RalaWaterways, 343);
        Check("c3 S2 toil: 343's finish: option 0 completes; 1 adds 1 to failCount; 2 and 3 set status 2",
              "Mission.Complete()|Mission.IncrementVar(failCount,1)|Player.SetMissionStatus(12,2)|" +
              "Player.SetMissionStatus(12,2)",
              $"{S1Run(f343, S2F(id, status: 1))}|{S1Run(f343, S2F(id, status: 1, option: 1))}|" +
              $"{S1Run(f343, S2F(id, status: 1, option: 2))}|{S1Run(f343, S2F(id, status: 1, option: 3))}");
        Check("c3 S2 toil: 356's finish sets status 1", "Player.SetMissionStatus(12,1)",
              S1Run(S1Csid(d, 0, S1Fin, QC.Zone.RalaWaterways, 356), S2F(id)));
        var weg = S1Npc(d, 0, QC.Zone.EasternAdoulin, QC.Npc.EasternAdoulin.Wegellion);
        string W(int status, int option)
        {
            var f = S2F(id, status: status);
            S2Var(f, id, "Option", option);
            return S1Reply(weg, f);
        }
        Check("c3 S2 toil: Wegellion plays a progressEvent 1504 (257, 9, 3) at status 1 or 2 with Option 0; nothing " +
              "at status 0, nor with Option 1",
              "ProgressEvent(1504,257,9,3)|ProgressEvent(1504,257,9,3)|null|null",
              $"{W(1, 0)}|{W(2, 0)}|{W(0, 0)}|{W(1, 1)}");
        Check("c3 S2 toil: 1504's finish sets Option 1", "Mission.SetVar(Option,1)",
              S1Run(S1Csid(d, 0, S1Fin, QC.Zone.EasternAdoulin, 1504), S2F(id, status: 1)));
        Check("c3 S2 toil: in the library Yefafa an event 1, History an event 1003 (1)",
              "Event(1)|Event(1003,1)",
              $"{S1Reply(S1Npc(d, 0, Lib, QC.Npc.CelenniaMemorialLibrary.Yefafa), S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, Lib, QC.Npc.CelenniaMemorialLibrary.History), S2F(id))}");
        var upd = S1Csid(d, 0, S1Upd, QC.Zone.CelenniaMemorialLibrary, 1003);
        string U(int option, int fails)
        {
            var f = S2F(id, status: 1, option: option);
            S2Var(f, id, "failCount", fails);
            return S1Run(upd, f);
        }
        Check("c3 S2 toil: 1003's update on option 1 at failCount 3 clears failCount, sets the Timer to tomorrow " +
              "(8001), then updates with 284; at failCount 2 or 4 the update alone; option 0 nothing",
              "Mission.SetVar(failCount,0),Mission.SetVar(Timer,8001),Player.UpdateEvent(284)|" +
              "Player.UpdateEvent(284)|Player.UpdateEvent(284)|",
              $"{U(1, 3)}|{U(1, 2)}|{U(1, 4)}|{U(0, 3)}");
    }

    static void RunC3S2Ygnas()
    {
        int id = QC.Mission.Soa.AimingForYgnas, next = QC.Mission.Soa.CalamityInTheKitchen;
        var d = S2Header("ygnas", new QC.Missions.Soa.AimingForYgnas(), QC.MissionKey.Soa.AimingForYgnas,
                         "scripts/missions/soa/2_6_0_Aiming_for_Ygnas", $"///SoA/{next}");
        S2CurrentOnly("ygnas", d, id, next);
        Check("c3 S2 ygnas: Levil an event 126; Ploh Trishbahk a progressEvent 1505 (257); 1505's finish completes",
              "Event(126)|ProgressEvent(1505,257)|Mission.Complete()",
              $"{S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil), S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, QC.Zone.EasternAdoulin, QC.Npc.EasternAdoulin.PlohTrishbahk), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.EasternAdoulin, 1505), S2F(id))}");
    }

    static void RunC3S2Calamity()
    {
        int id = QC.Mission.Soa.CalamityInTheKitchen, next = QC.Mission.Soa.ArcielasPromise;
        var d = S2Header("calamity", new QC.Missions.Soa.CalamityInTheKitchen(),
                         QC.MissionKey.Soa.CalamityInTheKitchen, "scripts/missions/soa/2_6_1_Calamity_in_the_Kitchen",
                         $"/{QC.KeyItem.BoxOfAdoulinianTomatoes}//SoA/{next}");
        S2CurrentOnly("calamity", d, id, next);
        var ch = S1Npc(d, 0, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.Chalvava);
        Check("c3 S2 calamity: Chalvava plays a progressEvent 344 (258) at status 0, 345 (258) at 1 and 2",
              "ProgressEvent(344,258)|ProgressEvent(345,258)|ProgressEvent(345,258)",
              $"{S1Reply(ch, S2F(id))}|{S1Reply(ch, S2F(id, status: 1))}|{S1Reply(ch, S2F(id, status: 2))}");
        var f344 = S1Csid(d, 0, S1Fin, QC.Zone.RalaWaterways, 344);
        var f345 = S1Csid(d, 0, S1Fin, QC.Zone.RalaWaterways, 345);
        Check("c3 S2 calamity: 344's finish completes on option 1, sets status 1 on 0 and 2; 345's completes on " +
              "option 1 only (0 and 2 nothing)",
              "Mission.Complete()|Player.SetMissionStatus(12,1)|Player.SetMissionStatus(12,1)|Mission.Complete()||",
              $"{S1Run(f344, S2F(id, option: 1))}|{S1Run(f344, S2F(id))}|{S1Run(f344, S2F(id, option: 2))}|" +
              $"{S1Run(f345, S2F(id, status: 1, option: 1))}|{S1Run(f345, S2F(id, status: 1))}|" +
              $"{S1Run(f345, S2F(id, status: 1, option: 2))}");
    }

    static void RunC3S2Promise()
    {
        int id = QC.Mission.Soa.ArcielasPromise, next = QC.Mission.Soa.PredatorAndPrey;
        var d = S2Header("promise", new QC.Missions.Soa.ArcielasPromise(), QC.MissionKey.Soa.ArcielasPromise,
                         "scripts/missions/soa/2_6_2_Arcielas_Promise", $"///SoA/{next}");
        S2CurrentOnly("promise", d, id, next);
        Check("c3 S2 promise: Chalvava an event 360 (258) once per zone; Ploh Trishbahk a progressEvent 1506 (257, " +
              "23, 2964); 1506's finish completes",
              "Event(360,258):oncePerZone()|ProgressEvent(1506,257,23,2964)|Mission.Complete()",
              $"{S1Reply(S1Npc(d, 0, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.Chalvava), S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, QC.Zone.EasternAdoulin, QC.Npc.EasternAdoulin.PlohTrishbahk), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.EasternAdoulin, 1506), S2F(id))}");
    }

    static void RunC3S2Prey()
    {
        int id = QC.Mission.Soa.PredatorAndPrey, next = QC.Mission.Soa.BehindTheSluices;
        var d = S2Header("prey", new QC.Missions.Soa.PredatorAndPrey(), QC.MissionKey.Soa.PredatorAndPrey,
                         "scripts/missions/soa/2_7_0_Predators_and_Prey", $"///SoA/{next}");
        S2CurrentOnly("prey", d, id, next);
        Check("c3 S2 prey: Levil an event 126; Sluice Gate #6 a progressEvent 352; 352's finish completes",
              "Event(126)|ProgressEvent(352)|Mission.Complete()",
              $"{S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil), S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.SluiceGate6), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.RalaWaterways, 352), S2F(id))}");
    }

    static void RunC3S2Sluices()
    {
        int id = QC.Mission.Soa.BehindTheSluices, next = QC.Mission.Soa.TheLeafkinMonarch;
        int crank = QC.KeyItem.WaterwayFacilityCrank;
        var d = S2Header("sluices", new QC.Missions.Soa.BehindTheSluices(), QC.MissionKey.Soa.BehindTheSluices,
                         "scripts/missions/soa/2_7_1_Behind_the_Sluices", $"///SoA/{next}");
        S2Fake C(bool key, int status = 0, int current = -1, bool done = false, int option = 0)
        {
            var f = S2F(id, current, status, option);
            f.KeyItems[crank] = key;
            if (done) f.CompletedMissions.Add($"{S1Log}/{id}");
            return f;
        }
        string M(int state, S2Fake f) => S1Match(d, state, f);
        Check("c3 S2 sluices: section 1 holds while current without the crank at status 0 only (not with it, not at " +
              "1, not with The Leafkin Monarch current)",
              "True False False False",
              $"{M(0, C(false))} {M(0, C(true))} {M(0, C(false, 1))} {M(0, C(false, current: next))}");
        Check("c3 S2 sluices: section 2 holds while current with the crank at status 0 only (not without it, not at " +
              "1, not with The Leafkin Monarch current)",
              "True False False False",
              $"{M(1, C(true))} {M(1, C(false))} {M(1, C(true, 1))} {M(1, C(true, current: next))}");
        Check("c3 S2 sluices: section 3 holds while current with the crank at status 0, 1 and 3 (not without it, not " +
              "with The Leafkin Monarch current)",
              "True True True False False",
              $"{M(2, C(true))} {M(2, C(true, 1))} {M(2, C(true, 3))} {M(2, C(false, 1))} " +
              $"{M(2, C(true, 1, next))}");
        Check("c3 S2 sluices: section 4 holds while current at status 3, with or without the crank (not at 2, not " +
              "with The Leafkin Monarch current at 3)",
              "True True False False",
              $"{M(3, C(false, 3))} {M(3, C(true, 3))} {M(3, C(false, 2))} {M(3, C(false, 3, next))}");
        Check("c3 S2 sluices: section 5 holds once the mission is completed (with The Leafkin Monarch current, or " +
              "with Behind the Sluices current again); not before",
              "True True False",
              $"{M(4, C(false, current: next, done: true))} {M(4, C(false, done: true))} {M(4, C(false))}");
        Check("c3 S2 sluices: section 1's Sluice Gate #6 shows PERHAPS_THE_WISEST (the crank) and its Storage " +
              "Container gives the crank (a key item action)",
              $"MessageSpecial(258:PERHAPS_THE_WISEST,{crank})|KeyItem({crank})",
              $"{S1Reply(S1Npc(d, 0, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.SluiceGate6), C(false))}|" +
              $"{S1Reply(S1Npc(d, 0, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.StorageContainer), C(false))}");
        var done = C(false, 0, next, true);
        Check("c3 S2 sluices: section 2's gate a progressEvent 359 (258, 102); section 3's a progressEvent 361; " +
              "section 5's an event 361 replacing the default",
              "ProgressEvent(359,258,102)|ProgressEvent(361)|Event(361):replaceDefault()",
              $"{S1Reply(S1Npc(d, 1, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.SluiceGate6), C(true))}|" +
              $"{S1Reply(S1Npc(d, 2, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.SluiceGate6), C(true))}|" +
              $"{S1Reply(S1Npc(d, 4, QC.Zone.RalaWaterways, QC.Npc.RalaWaterways.SluiceGate6), done)}");
        var f361 = S1Csid(d, 2, S1Fin, QC.Zone.RalaWaterways, 361);
        Check("c3 S2 sluices: 359's finish sets status 1; 361's sets status 2 on option 1 only (0 and 2 nothing)",
              "Player.SetMissionStatus(12,1)|Player.SetMissionStatus(12,2)||",
              $"{S1Run(S1Csid(d, 1, S1Fin, QC.Zone.RalaWaterways, 359), C(true))}|" +
              $"{S1Run(f361, C(true, 1, option: 1))}|{S1Run(f361, C(true, 1))}|{S1Run(f361, C(true, 1, option: 2))}");
        Check("c3 S2 sluices: section 4's Rala Waterways zone-in an event 353; 353's finish completes",
              "Event(353)|Mission.Complete()",
              $"{S1Reply(S1Csid(d, 3, S1Zone, QC.Zone.RalaWaterways), C(false, 3))}|" +
              $"{S1Run(S1Csid(d, 3, S1Fin, QC.Zone.RalaWaterways, 353), C(false, 3))}");
    }

    static void RunC3S2Leafkin()
    {
        int id = QC.Mission.Soa.TheLeafkinMonarch, next = QC.Mission.Soa.Yggdrasil;
        var d = S2Header("leafkin", new QC.Missions.Soa.TheLeafkinMonarch(), QC.MissionKey.Soa.TheLeafkinMonarch,
                         "scripts/missions/soa/2_7_2_The_Leafkin_Monarch", $"///SoA/{next}");
        S2CurrentOnly("leafkin", d, id, next);
        Check("c3 S2 leafkin: Eastern Adoulin's trigger area 1 plays a progressEvent 1507", "ProgressEvent(1507)",
              S1Reply(S1Csid(d, 0, S1Area, QC.Zone.EasternAdoulin, 1), S2F(id)));
        var fin = S1Csid(d, 0, S1Fin, QC.Zone.EasternAdoulin, 1507);
        var no = S2F(id);
        no.CompleteResult = false;
        Check("c3 S2 leafkin: 1507's finish completes, then (complete true) sets Yggdrasil's Timer to tomorrow " +
              "(8001); complete false: nothing after it",
              $"Mission.Complete(),Player.SetMissionVar(12,{next},Timer,8001)|Mission.Complete()",
              $"{S1Run(fin, S2F(id))}|{S1Run(fin, no)}");
    }

    static void RunC3S2Yggdrasil()
    {
        int id = QC.Mission.Soa.Yggdrasil, next = QC.Mission.Soa.ReturnOfTheExorcist;
        var d = S2Header("yggdrasil", new QC.Missions.Soa.Yggdrasil(), QC.MissionKey.Soa.Yggdrasil,
                         "scripts/missions/soa/2_7_3_Yggdrasil", $"///SoA/{next}");
        S2CurrentOnly("yggdrasil", d, id, next);
        var levil = S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil);
        string L(bool gate, int timer = 0, int status = 0)
        {
            var f = S2F(id, status: status);
            f.SoaGateOpen = gate;
            S2Var(f, id, "Timer", timer);
            return $"{S1Reply(levil, f)} gate {string.Join(",", f.GateAmounts)}";
        }
        Check("c3 S2 yggdrasil: Levil (day 8000) asks the imprimatur gate for 30; open with the Timer 0, 7999 or " +
              "8000: a progressEvent 129 (268, the status: 0 and 1); the Timer 8001, or the gate shut: an event 126 " +
              "(238)",
              "ProgressEvent(129,268,0) gate 30|ProgressEvent(129,268,0) gate 30|ProgressEvent(129,268,0) gate 30|" +
              "ProgressEvent(129,268,1) gate 30|Event(126,238) gate 30|Event(126,238) gate 30",
              $"{L(true)}|{L(true, 7999)}|{L(true, 8000)}|{L(true, 0, 1)}|{L(true, 8001)}|{L(false)}");
        var fin = S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 129);
        Check("c3 S2 yggdrasil: 129's finish completes on option 1, sets status 1 on 0 and 2",
              "Mission.Complete()|Player.SetMissionStatus(12,1)|Player.SetMissionStatus(12,1)",
              $"{S1Run(fin, S2F(id, option: 1))}|{S1Run(fin, S2F(id))}|{S1Run(fin, S2F(id, option: 2))}");
    }
}
