// XI.Verify.Quests -- quest rework C3 S5 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// SoA): Seekers of Adoulin 4-1-0 to 4-2-4 (eleven missions) on C#, one fake check per arm no packet shows, as the
// Lua files had them: each mission's key, LegacyPath and reward; each section check on the current mission; each
// reply on the reads it branches on (its kind and modifiers printed); each update and finish on its option, on
// complete's answer and on the vars it reads; Melvien de Malecroix's draw on each of its five sides; Courier
// Catastrophe's trade on each set (the items it asks npcUtil.tradeMatches for) and its trigger outside the table.
// Every handler is looked up null-safe (S5Npc, S5Find): a mutant that moves one prints a [FAIL], never a throw.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC3SoaS5()
    {
        Console.WriteLine("\n== c3 S5: SoA 4-1-0 to 4-2-4 on C# ==");
        RunC3S5IntoTheFire();
        RunC3S5Melvien();
        RunC3S5Courier();
        RunC3S5Delivered();
        RunC3S5Ministerial();
        RunC3S5ADay();
        RunC3S5Lighting();
        RunC3S5Sajjaka();
        RunC3S5StudyingUp();
        RunC3S5Vow();
        RunC3S5Darrcuiln();
    }

    static readonly ushort S5West = QC.Zone.WesternAdoulin, S5Kamihr = QC.Zone.KamihrDrifts;
    static readonly ushort S5Mount = QC.Zone.MountKamihr, S5Woh = QC.Zone.WohGates;

    // a fake on one SoA mission at day 8000 that records the items each npcUtil.tradeMatches call asks for
    sealed class S5Fake : QuestContextFake
    {
        public readonly List<string> Matched = new List<string>();

        public override bool Matches(params (int Item, int Qty)[] items)
        {
            Matched.Add("{" + string.Join(";", items.Select(i => $"{i.Item}x{i.Qty}")) + "}");
            return TradeResult;
        }
    }

    static S5Fake S5F(int id, int option = 0)
    {
        var f = new S5Fake { ThisMission = (MissionLog.SoA, id), Option = option, UniqueDay = 8000 };
        f.CurrentMissions[S1Log] = id;
        f.MissionStatuses[S1Log] = 0;
        return f;
    }

    // a fake on the mission with one of its vars set
    static S5Fake S5V(int id, string name, int value, int option = 0)
    {
        var f = S5F(id, option);
        S2Var(f, id, name, value);
        return f;
    }

    // the section's handler of this kind on this NPC, or null (a [FAIL] when it moves, never a throw)
    static QuestHandlerDecl S5Npc(MissionScriptDefinition d, ushort zone, string npc,
                                  QuestHandlerKind kind = QuestHandlerKind.OnTrigger) =>
        d.States[0].Handlers.SingleOrDefault(h => h.Kind == kind && h.Zone == zone && h.Entity == npc);

    // the section's zone-wide handler of this kind, zone and csid (1 for a zone-in), or null
    static QuestHandlerDecl S5Find(MissionScriptDefinition d, QuestHandlerKind kind, ushort zone, int csid = 1) =>
        S4Find(d, kind, zone, csid);

    // the clean / key / LegacyPath / reward line of a mission (bayld/exp/key item/title/next log/next mission)
    static MissionScriptDefinition S5Header(string label, MissionScript m, string key, string path, string reward)
    {
        var d = m.Compile();
        var r = d.Reward;
        Check($"c3 S5 {label}: clean, its key and LegacyPath, the reward " +
              "(bayld/exp/key item/title/next log/next mission)",
              $"|{key}|{path}|{reward}",
              $"{string.Join(" | ", QuestScriptValidator.Validate(d))}|{m.Key}|{m.LegacyPath}|{r.Bayld}/{r.Exp}/" +
              $"{r.KeyItem}/{r.Title}/{r.NextLog}/{r.NextMission}");
        return d;
    }

    // a one-section mission: the section holds while current, not with the SoA mission id - 1 or id + 1 current
    static void S5CurrentOnly(string label, MissionScriptDefinition d, int id)
    {
        Check($"c3 S5 {label}: the section holds while current only (not with SoA mission id - 1 or id + 1 current)",
              "True False False", $"{S1Match(d, 0, S2F(id))} {S1Match(d, 0, S2F(id, id - 1))} " +
                                  $"{S1Match(d, 0, S2F(id, id + 1))}");
    }

    static string S5Levil(MissionScriptDefinition d, QuestContextFake f) =>
        S1Reply(S5Npc(d, S5West, QC.Npc.WesternAdoulin.Levil), f);

    static string S5Kipligg(MissionScriptDefinition d, QuestContextFake f) =>
        S1Reply(S5Npc(d, S5West, QC.Npc.WesternAdoulin.Kipligg), f);

    // a finish run on the fake with complete answering true, then false ("<true calls>|<false calls>"), on option
    static string S5Finish(QuestHandlerDecl fin, int id, int option = 0)
    {
        var no = S5F(id, option);
        no.CompleteResult = false;
        return $"{S1Run(fin, S5F(id, option))}|{S1Run(fin, no)}";
    }

    static readonly (int Item, int Qty)[] S5Sets =
    {
        (QC.Item.EftSkin, 5), (QC.Item.LockOfManticoreHair, 4), (QC.Item.BuffaloHorn, 1),
        (QC.Item.SquareOfManticoreLeather, 1), (QC.Item.SquareOfBuffaloLeather, 1),
    };

    static void RunC3S5IntoTheFire()
    {
        int id = QC.Mission.Soa.IntoTheFire, next = QC.Mission.Soa.MelvienDeMalecroix;
        var d = S5Header("intothefire", new QC.Missions.Soa.IntoTheFire(), QC.MissionKey.Soa.IntoTheFire,
                         "scripts/missions/soa/4_1_0_Into_the_Fire", $"////SoA/{next}");
        S5CurrentOnly("intothefire", d, id);
        Check("c3 S5 intothefire: Kipligg a progressEvent 155 (256, 932, 256); Levil an event 161",
              "ProgressEvent(155,256,932,256)|Event(161)", $"{S5Kipligg(d, S5F(id))}|{S5Levil(d, S5F(id))}");
        Check("c3 S5 intothefire: 155's finish completes, whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              $"{S5Finish(S5Find(d, S1Fin, S5West, 155), id)}|{S5Finish(S5Find(d, S1Fin, S5West, 155), id, 1)}");
    }

    static void RunC3S5Melvien()
    {
        int id = QC.Mission.Soa.MelvienDeMalecroix, next = QC.Mission.Soa.CourierCatastrophe;
        var d = S5Header("melvien", new QC.Missions.Soa.MelvienDeMalecroix(), QC.MissionKey.Soa.MelvienDeMalecroix,
                         "scripts/missions/soa/4_1_1_Melvien_de_Malecroix", $"////SoA/{next}");
        S5CurrentOnly("melvien", d, id);
        Check("c3 S5 melvien: Kipligg a progressEvent 162 (256, 1, 256); Levil an event 161",
              "ProgressEvent(162,256,1,256)|Event(161)", $"{S5Kipligg(d, S5F(id))}|{S5Levil(d, S5F(id))}");
        var storage = S5Npc(d, S5West, QC.Npc.WesternAdoulin.PortStorage);
        string Draw(int roll)
        {
            var f = S5F(id);
            f.Rolls.Enqueue(roll);
            return S2Both(storage, f);
        }
        string items = $"{QC.Item.EftSkin},{QC.Item.LockOfManticoreHair},{QC.Item.BuffaloHorn}," +
                       $"{QC.Item.SquareOfManticoreLeather},{QC.Item.SquareOfBuffaloLeather}";
        Check("c3 S5 melvien: the Port Storage draws randomInt(1, 5), writes it to Courier Catastrophe's Option var, " +
              "then a progressEvent 156 (the five items, the drawn set's item and count), each of the five draws",
              string.Join("|", Enumerable.Range(1, 5).Select(n =>
                  $"ProgressEvent(156,{items},{S5Sets[n - 1].Item},{S5Sets[n - 1].Qty})/Player.RandomInt(1,5)," +
                  $"Player.SetMissionVar(12,{next},Option,{n})")),
              string.Join("|", Enumerable.Range(1, 5).Select(Draw)));
        Check("c3 S5 melvien: 156's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S5West, 156), id));
    }

    static void RunC3S5Courier()
    {
        int id = QC.Mission.Soa.CourierCatastrophe, next = QC.Mission.Soa.DoneAndDelivered;
        var d = S5Header("courier", new QC.Missions.Soa.CourierCatastrophe(), QC.MissionKey.Soa.CourierCatastrophe,
                         "scripts/missions/soa/4_1_2_Courier_Catastrophe", $"////SoA/{next}");
        S5CurrentOnly("courier", d, id);
        Check("c3 S5 courier: Kipligg a progressEvent 162 (256); Levil an event 161",
              "ProgressEvent(162,256)|Event(161)", $"{S5Kipligg(d, S5F(id))}|{S5Levil(d, S5F(id))}");
        var trig = S5Npc(d, S5West, QC.Npc.WesternAdoulin.PortStorage);
        Check("c3 S5 courier: the Port Storage sends TASKED_WITH_PROCURING (0, the item, the count) of the set its " +
              "Option var names (1 to 5); with Option 0 or 6 it raises (missionItems[n] is nil)",
              string.Join("|", S5Sets.Select(s => $"MessageSpecial({S5West}:TASKED_WITH_PROCURING,0,{s.Item}," +
                                                    $"{s.Qty})")) +
              "|threw: attempt to index a nil value (missionItems[0])" +
              "|threw: attempt to index a nil value (missionItems[6])",
              string.Join("|", new[] { 1, 2, 3, 4, 5, 0, 6 }.Select(n => S1Reply(trig, S5V(id, "Option", n)))));
        var trade = S5Npc(d, S5West, QC.Npc.WesternAdoulin.PortStorage, QuestHandlerKind.OnTrade);
        string Trade(int option, bool matches)
        {
            var f = S5V(id, "Option", option);
            f.TradeResult = matches;
            string reply = S1Reply(trade, f);
            return reply + "/" + string.Join(",", f.Matched);
        }
        Check("c3 S5 courier: the Port Storage's trade asks tradeMatches for the set its Option var names (1 to 5) " +
              "and, when it matches, a progressEvent 167 (8, 0, 5, 0), else nothing; with Option 0 or 6 an empty list",
              string.Join("|", S5Sets.Select(s => $"ProgressEvent(167,8,0,5,0)/{{{s.Item}x{s.Qty}}}|" +
                                                    $"null/{{{s.Item}x{s.Qty}}}")) +
              "|ProgressEvent(167,8,0,5,0)/{}|null/{}|null/{}",
              string.Join("|", Enumerable.Range(1, 5).Select(n => $"{Trade(n, true)}|{Trade(n, false)}")) +
              $"|{Trade(0, true)}|{Trade(0, false)}|{Trade(6, false)}");
        Check("c3 S5 courier: 167's finish completes, then (complete true) takes the trade; complete false: nothing " +
              "after it",
              "Mission.Complete(),Trade.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S5West, 167), id));
    }

    static void RunC3S5Delivered()
    {
        int id = QC.Mission.Soa.DoneAndDelivered, next = QC.Mission.Soa.MinisterialWhispers;
        var d = S5Header("delivered", new QC.Missions.Soa.DoneAndDelivered(), QC.MissionKey.Soa.DoneAndDelivered,
                         "scripts/missions/soa/4_1_3_Done_and_Delivered", $"////SoA/{next}");
        S5CurrentOnly("delivered", d, id);
        Check("c3 S5 delivered: Levil an event 161; Kipligg a progressEvent 157 (256, 99, 3, 0)",
              "Event(161)|ProgressEvent(157,256,99,3,0)", $"{S5Levil(d, S5F(id))}|{S5Kipligg(d, S5F(id))}");
        Check("c3 S5 delivered: 157's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S5West, 157), id));
    }

    static void RunC3S5Ministerial()
    {
        int id = QC.Mission.Soa.MinisterialWhispers, next = QC.Mission.Soa.ADayInTheLifeOfAPioneer;
        var d = S5Header("ministerial", new QC.Missions.Soa.MinisterialWhispers(),
                         QC.MissionKey.Soa.MinisterialWhispers, "scripts/missions/soa/4_1_4_Ministerial_Whispers",
                         $"500////SoA/{next}");
        S5CurrentOnly("ministerial", d, id);
        Check("c3 S5 ministerial: Kipligg an event 163 at priority 101; Levil a progressEvent 158",
              "Event(163):setPriority(101)|ProgressEvent(158)", $"{S5Kipligg(d, S5F(id))}|{S5Levil(d, S5F(id))}");
        Check("c3 S5 ministerial: 158's finish completes, then (complete true) sets A Day in the Life of a " +
              "Pioneer's Timer to tomorrow (8001) and its mustZone; complete false: nothing after it",
              $"Mission.Complete(),Player.SetMissionVar(12,{next},Timer,8001),Player.SetMissionMustZone(12,{next})|" +
              "Mission.Complete()",
              S5Finish(S5Find(d, S1Fin, S5West, 158), id));
    }

    static void RunC3S5ADay()
    {
        int id = QC.Mission.Soa.ADayInTheLifeOfAPioneer, next = QC.Mission.Soa.LightingTheWay;
        var d = S5Header("aday", new QC.Missions.Soa.ADayInTheLifeOfAPioneer(),
                         QC.MissionKey.Soa.ADayInTheLifeOfAPioneer,
                         "scripts/missions/soa/4_1_5_A_Day_in_the_Life_of_a_Pioneer", $"////SoA/{next}");
        S5CurrentOnly("aday", d, id);
        string L(bool mustZone, int timer)
        {
            var f = S5V(id, "Timer", timer);
            f.MissionMustZone = mustZone;
            return S5Levil(d, f);
        }
        Check("c3 S5 aday: Levil (day 8000) a progressEvent 159 (0, 0, 292, 1) with no mustZone and the Timer 0, " +
              "7999 or 8000; an event 164 with the Timer 8001, or with the mustZone (Timer 0 and 8000)",
              "ProgressEvent(159,0,0,292,1)|ProgressEvent(159,0,0,292,1)|ProgressEvent(159,0,0,292,1)|Event(164)|" +
              "Event(164)|Event(164)",
              $"{L(false, 0)}|{L(false, 7999)}|{L(false, 8000)}|{L(false, 8001)}|{L(true, 0)}|{L(true, 8000)}");
        Check("c3 S5 aday: 159's finish completes, whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              $"{S5Finish(S5Find(d, S1Fin, S5West, 159), id)}|{S5Finish(S5Find(d, S1Fin, S5West, 159), id, 1)}");
    }

    // Lighting the Way and Studying Up: the same trip to Mount Kamihr with their own csids and update
    static void S5Trip(string label, MissionScriptDefinition d, int id, int trail, int mount, string update)
    {
        Check($"c3 S5 {label}: Levil an event 165; the Alpine Trail a progressEvent {trail}",
              $"Event(165)|ProgressEvent({trail})",
              $"{S5Levil(d, S5F(id))}|{S1Reply(S5Npc(d, S5Kamihr, QC.Npc.KamihrDrifts.AlpineTrail), S5F(id))}");
        var kz = S5Find(d, S1Zone, S5Kamihr);
        Check($"c3 S5 {label}: the Kamihr Drifts zone-in completes at Status 2 and plays nothing; at 0, 1 and 3 it " +
              "does nothing",
              "null/|null/|null/Mission.Complete()|null/",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => S2Both(kz, S5V(id, "Status", s)))));
        Check($"c3 S5 {label}: {trail}'s finish on 1 sets Status 1, then sets the char in Mount Kamihr; on 0 and 2 " +
              "nothing",
              $"|Mission.SetVar(Status,1),Player.SetPos(306.42,-0.051,-24.974,199,{S5Mount})|",
              S4Options(S5Find(d, S1Fin, S5Kamihr, trail), id, 0, 1, 2));
        var mz = S5Find(d, S1Zone, S5Mount);
        Check($"c3 S5 {label}: the Mount Kamihr zone-in an event {mount} at Status 1 only (0, 2 nothing); " +
              $"{mount}'s finish sets Status 2, then sets the char in Kamihr Drifts",
              $"null|Event({mount})|null|Mission.SetVar(Status,2),Player.SetPos(-8.495,0.454,487.467,12,{S5Kamihr})",
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S1Reply(mz, S5V(id, "Status", s)))) + "|" +
              S1Run(S5Find(d, S1Fin, S5Mount, mount), S5F(id)));
        Check($"c3 S5 {label}: {mount}'s update (csid {mount}) on option 1 sends updateEvent({update}); on 0 and 2 " +
              "nothing",
              $"|Player.UpdateEvent({update})|", S4Updates(S5Find(d, S1Upd, S5Mount, mount), id, mount, 0, 1, 2));
    }

    static void RunC3S5Lighting()
    {
        int id = QC.Mission.Soa.LightingTheWay, next = QC.Mission.Soa.Sajjaka;
        var d = S5Header("lighting", new QC.Missions.Soa.LightingTheWay(), QC.MissionKey.Soa.LightingTheWay,
                         "scripts/missions/soa/4_2_0_Lighting_the_Way", $"///{QC.Title.KnowerOfUntruths}/SoA/{next}");
        S5CurrentOnly("lighting", d, id);
        S5Trip("lighting", d, id, 44, 1, "0,23,1756,0,0,1,0,0");
        Check("c3 S5 lighting: 1's update tests its csid too: run as csid 2 on option 1, nothing", "",
              S4Updates(S5Find(d, S1Upd, S5Mount, 1), id, 2, 1));
    }

    static void RunC3S5Sajjaka()
    {
        int id = QC.Mission.Soa.Sajjaka, next = QC.Mission.Soa.StudyingUp;
        ushort lib = QC.Zone.CelenniaMemorialLibrary;
        var d = S5Header("sajjaka", new QC.Missions.Soa.Sajjaka(), QC.MissionKey.Soa.Sajjaka,
                         "scripts/missions/soa/4_2_1_Sajjaka", $"////SoA/{next}");
        S5CurrentOnly("sajjaka", d, id);
        Check("c3 S5 sajjaka: Levil an event 165; the Celennia Memorial Library zone-in an event 5 (Status 0 and 1)",
              "Event(165)|Event(5)|Event(5)",
              $"{S5Levil(d, S5F(id))}|{S1Reply(S5Find(d, S1Zone, lib), S5F(id))}|" +
              $"{S1Reply(S5Find(d, S1Zone, lib), S5V(id, "Status", 1))}");
        Check("c3 S5 sajjaka: 5's update on option 1 sends updateEvent(0, 2339983, 1756, 0, 0, 0, 0, 0), on 4 " +
              "updateEvent(3, 0, 1756, 0, 0, 0, 0, 0); on 0, 2, 3 and 5 nothing",
              "|Player.UpdateEvent(0,2339983,1756,0,0,0,0,0)|||Player.UpdateEvent(3,0,1756,0,0,0,0,0)|",
              S4Updates(S5Find(d, S1Upd, lib, 5), id, 5, 0, 1, 2, 3, 4, 5));
        Check("c3 S5 sajjaka: 5's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, lib, 5), id));
    }

    static void RunC3S5StudyingUp()
    {
        int id = QC.Mission.Soa.StudyingUp, next = QC.Mission.Soa.AVowOfTruth;
        var d = S5Header("studyingup", new QC.Missions.Soa.StudyingUp(), QC.MissionKey.Soa.StudyingUp,
                         "scripts/missions/soa/4_2_2_Studying_Up", $"////SoA/{next}");
        S5CurrentOnly("studyingup", d, id);
        S5Trip("studyingup", d, id, 45, 2, "10,0,1756,740,0,1,0,0");
    }

    static void RunC3S5Vow()
    {
        int id = QC.Mission.Soa.AVowOfTruth, next = QC.Mission.Soa.Darrcuiln;
        var d = S5Header("vow", new QC.Missions.Soa.AVowOfTruth(), QC.MissionKey.Soa.AVowOfTruth,
                         "scripts/missions/soa/4_2_3_A_Vow_of_Truth", $"////SoA/{next}");
        S5CurrentOnly("vow", d, id);
        Check("c3 S5 vow: Levil an event 165; the Woh Gates zone-in an event 7 (Status 0 and 1)",
              "Event(165)|Event(7)|Event(7)",
              $"{S5Levil(d, S5F(id))}|{S1Reply(S5Find(d, S1Zone, S5Woh), S5F(id))}|" +
              $"{S1Reply(S5Find(d, S1Zone, S5Woh), S5V(id, "Status", 1))}");
        Check("c3 S5 vow: 7's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S5Woh, 7), id));
    }

    static void RunC3S5Darrcuiln()
    {
        int id = QC.Mission.Soa.Darrcuiln, next = QC.Mission.Soa.TheGates;
        var d = S5Header("darrcuiln", new QC.Missions.Soa.Darrcuiln(), QC.MissionKey.Soa.Darrcuiln,
                         "scripts/missions/soa/4_2_4_Darrcuiln", $"//{QC.KeyItem.TuftOfGoldenFur}//SoA/{next}");
        S5CurrentOnly("darrcuiln", d, id);
        Check("c3 S5 darrcuiln: Levil an event 165; the Darkened Crevice a progressEvent 8",
              "Event(165)|ProgressEvent(8)",
              $"{S5Levil(d, S5F(id))}|{S1Reply(S5Npc(d, S5Woh, QC.Npc.WohGates.DarkenedCrevice), S5F(id))}");
        Check("c3 S5 darrcuiln: 8's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S5Woh, 8), id));
    }
}
