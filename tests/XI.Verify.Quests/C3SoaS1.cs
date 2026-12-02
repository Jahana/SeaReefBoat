// XI.Verify.Quests -- quest rework C3 S1 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// SoA): Seekers of Adoulin 1-1 to 2-2-2 (fourteen missions) on C#, one fake check per arm no packet shows, as the Lua
// files had them: each mission's key, LegacyPath and reward; each section check on each of its operands; each reply
// on the reads it branches on (its kind printed); each finish on its option, on complete's answer and the reads it
// writes from; the imprimatur gate's amount; the facet member Player.QuestVar (xi.quest.getVar).
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC3SoaS1()
    {
        Console.WriteLine("\n== c3 S1: SoA 1-1 to 2-2-2 on C# ==");
        RunC3S1Rumors();
        RunC3S1Geomagnetron();
        RunC3S1Onward();
        RunC3S1Heartwings();
        RunC3S1Pioneer();
        RunC3S1Life();
        RunC3S1Meeting();
        RunC3S1Arciela();
        RunC3S1Budding();
        RunC3S1Chapter2();
        RunC3S1Facet();
    }

    // a fake whose imprimatur gate records the amount each call asks (the base fake answers SoaGateOpen alone)
    sealed class S1Fake : QuestContextFake
    {
        public readonly List<int> GateAmounts = new List<int>();

        public override bool SoaImprimaturGate(int gateAmount)
        {
            GateAmounts.Add(gateAmount);
            return SoaGateOpen;
        }
    }

    static readonly int S1Log = QC.MissionLog.Soa;
    static readonly QuestHandlerKind S1Fin = QuestHandlerKind.OnEventFinish;
    static readonly QuestHandlerKind S1Upd = QuestHandlerKind.OnEventUpdate;
    static readonly QuestHandlerKind S1Trig = QuestHandlerKind.OnTrigger;
    static readonly QuestHandlerKind S1Zone = QuestHandlerKind.OnZoneIn;
    static readonly QuestHandlerKind S1Area = QuestHandlerKind.OnTriggerAreaEnter;

    // a fake on one SoA mission: the log's current mission (this one by default), its status, the event's option
    static S1Fake S1F(int id, int current = -1, int status = 0, int option = 0)
    {
        var f = new S1Fake { ThisMission = (MissionLog.SoA, id), Option = option };
        f.CurrentMissions[S1Log] = current < 0 ? id : current;
        f.MissionStatuses[S1Log] = status;
        return f;
    }

    // a handler's reply on the fake, its kind printed ("null" for none), or "threw: ..."
    static string S1Reply(QuestHandlerDecl h, QuestContextFake f)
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

    // a handler run on the fake: its calls, or "threw: ..."
    static string S1Run(QuestHandlerDecl h, QuestContextFake f)
    {
        try
        {
            h.Run(f);
            return string.Join(",", f.Calls);
        }
        catch (Exception e)
        {
            return "threw: " + e.Message;
        }
    }

    static QuestHandlerDecl S1Npc(MissionScriptDefinition d, int state, ushort zone, string npc) =>
        C2MHandler(d, state, S1Trig, zone, entity: npc);

    static QuestHandlerDecl S1Csid(MissionScriptDefinition d, int state, QuestHandlerKind kind, ushort zone,
                                   int csid = 1) => C2MHandler(d, state, kind, zone, id: csid);

    // the clean / key / LegacyPath / reward line of a mission (bayld/key item/title/next log/next mission)
    static MissionScriptDefinition S1Header(string label, MissionScript m, string key, string path, string reward)
    {
        var d = m.Compile();
        var r = d.Reward;
        Check($"c3 S1 {label}: clean, its key and LegacyPath, the reward (bayld/key item/title/next log/next mission)",
              $"|{key}|{path}|{reward}",
              $"{string.Join(" | ", QuestScriptValidator.Validate(d))}|{m.Key}|{m.LegacyPath}|{r.Bayld}/{r.KeyItem}/" +
              $"{r.Title}/{r.NextLog}/{r.NextMission}");
        return d;
    }

    static string S1Match(MissionScriptDefinition d, int state, QuestContextFake f) =>
        d.States[state].IsMissionMatch(f).ToString();

    static void RunC3S1Rumors()
    {
        int id = QC.Mission.Soa.RumorsFromTheWest;
        var d = S1Header("rumors", new QC.Missions.Soa.RumorsFromTheWest(), QC.MissionKey.Soa.RumorsFromTheWest,
                         "scripts/missions/soa/1_1_Rumors_from_the_West", $"///SoA/{QC.Mission.Soa.TheGeomagnetron}");
        S1Fake C(int current = 0, int ncc = 1, int notSeen = 0, int enable = 1)
        {
            var f = S1F(id, current);
            f.MainSettings["NEW_CHARACTER_CUTSCENE"] = ncc;
            f.MainSettings["ENABLE_SOA"] = enable;
            f.CharVars["HQuest[newCharacterCS]notSeen"] = notSeen;
            return f;
        }
        Check("c3 S1 rumors: the section holds while current with ENABLE_SOA 1 (notSeen 0, or NEW_CHARACTER_CUTSCENE " +
              "0 with notSeen 1, or notSeen 2); fails with NEW_CHARACTER_CUTSCENE 1 and notSeen 1, ENABLE_SOA 0 or " +
              "2, and The Geomagnetron current",
              "True True True False False False False",
              $"{S1Match(d, 0, C())} {S1Match(d, 0, C(ncc: 0, notSeen: 1))} {S1Match(d, 0, C(notSeen: 2))} " +
              $"{S1Match(d, 0, C(notSeen: 1))} {S1Match(d, 0, C(enable: 0))} {S1Match(d, 0, C(enable: 2))} " +
              $"{S1Match(d, 0, C(current: QC.Mission.Soa.TheGeomagnetron))}");
        Check("c3 S1 rumors: Darcia's reply is a progressEvent 10117 (0, 8 + 32)", "ProgressEvent(10117,0,40)",
              S1Reply(S1Npc(d, 0, QC.Zone.LowerJeuno, QC.Npc.LowerJeuno.Darcia), S1F(id)));
        var upd = S1Csid(d, 0, S1Upd, QC.Zone.LowerJeuno, 10117);
        string Up(int gil)
        {
            var f = S1F(id);
            f.GilHeld = gil;
            return S1Run(upd, f);
        }
        Check("c3 S1 rumors: 10117's update answers 0 with 999999 gil, 1 with 1000000 and 1000001",
              "Player.UpdateEvent(0)|Player.UpdateEvent(1)|Player.UpdateEvent(1)",
              $"{Up(999999)}|{Up(1000000)}|{Up(1000001)}");
        var fin = S1Csid(d, 0, S1Fin, QC.Zone.LowerJeuno, 10117);
        string Fin(int option, bool complete = true)
        {
            var f = S1F(id, option: option);
            f.CompleteResult = complete;
            return S1Run(fin, f);
        }
        string pay = "Mission.Complete(),Player.DelGil(1000000),Player.GiveKeyItem(2156)," +
                     $"Player.CompleteMissionRaw(12,{QC.Mission.Soa.TheGeomagnetron})," +
                     $"Player.AddMission(12,{QC.Mission.Soa.OnwardToAdoulin})";
        Check("c3 S1 rumors: 10117's finish: option 1 completes, then the Geomagnetron (only when complete answers " +
              "true); option 2 completes, takes 1000000 gil, the permit, The Geomagnetron completed raw, Onward to " +
              "Adoulin added (complete's answer ignored); options 0 and 3 nothing",
              $"Mission.Complete(),Player.GiveKeyItem(2155)|Mission.Complete()|{pay}|{pay}||",
              $"{Fin(1)}|{Fin(1, false)}|{Fin(2)}|{Fin(2, false)}|{Fin(0)}|{Fin(3)}");
        foreach (var (zone, bit, csid, label) in new[]
                 {
                     (QC.Zone.NorthernSanDoria, 0, 878, "Northern San d'Oria's"),
                     (QC.Zone.BastokMarkets, 1, 22, "Bastok Markets'"),
                     (QC.Zone.WindurstWoods, 2, 839, "Windurst Woods'"),
                 })
        {
            var zin = S1Csid(d, 0, S1Zone, zone);
            int mine = 1 << bit, others = 7 & ~mine;
            string Z(int status, bool mogHouse = false)
            {
                var f = S1F(id, status: status);
                f.InAMogHouse = mogHouse;
                return S1Reply(zin, f);
            }
            Check($"c3 S1 rumors: {label} zone-in plays an event {csid} while bit {bit} is clear (status 0, " +
                  $"{others}) outside a Mog House; nothing with the bit set ({mine}, 7) or in a Mog House",
                  $"Event({csid})|Event({csid})|null|null|null",
                  $"{Z(0)}|{Z(others)}|{Z(mine)}|{Z(7)}|{Z(0, true)}");
            var zf = S1Csid(d, 0, S1Fin, zone, csid);
            Check($"c3 S1 rumors: {label} {csid} finish sets bit {bit}, the others kept (status 0 and {others})",
                  $"Player.SetMissionStatus(12,{mine})|Player.SetMissionStatus(12,7)",
                  $"{S1Run(zf, S1F(id))}|{S1Run(zf, S1F(id, status: others))}");
        }
    }

    static void RunC3S1Geomagnetron()
    {
        int id = QC.Mission.Soa.TheGeomagnetron;
        var d = S1Header("geomagnetron", new QC.Missions.Soa.TheGeomagnetron(), QC.MissionKey.Soa.TheGeomagnetron,
                         "scripts/missions/soa/1_2_The_Geomagnetron", $"///SoA/{QC.Mission.Soa.OnwardToAdoulin}");
        S1Fake C(int soa, int current = -1)
        {
            var f = S1F(id, current);
            f.CharVars["SOA"] = soa;
            return f;
        }
        Check("c3 S1 geomagnetron: section 1 holds while current with SOA 0 only (not 1, not with Rumors from the " +
              "West current); section 2 with SOA 1 only (not 0, 2, nor with Onward to Adoulin current)",
              "True False False|True False False False",
              $"{S1Match(d, 0, C(0))} {S1Match(d, 0, C(1))} {S1Match(d, 0, C(0, 0))}|{S1Match(d, 1, C(1))} " +
              $"{S1Match(d, 1, C(0))} {S1Match(d, 1, C(2))} {S1Match(d, 1, C(1, QC.Mission.Soa.OnwardToAdoulin))}");
        Check("c3 S1 geomagnetron: Darcia's replies: section 1 a progressEvent 10117 (1, 32), section 2 a " +
              "progressEvent 10118",
              "ProgressEvent(10117,1,32)|ProgressEvent(10118)",
              $"{S1Reply(S1Npc(d, 0, QC.Zone.LowerJeuno, QC.Npc.LowerJeuno.Darcia), C(0))}|" +
              $"{S1Reply(S1Npc(d, 1, QC.Zone.LowerJeuno, QC.Npc.LowerJeuno.Darcia), C(1))}");
        var upd = S1Csid(d, 0, S1Upd, QC.Zone.LowerJeuno, 10117);
        string Up(int gil)
        {
            var f = C(0);
            f.GilHeld = gil;
            return S1Run(upd, f);
        }
        Check("c3 S1 geomagnetron: 10117's update prints and answers 0 with 999999 gil, 1 with 1000000",
              "Player.LuaPrint(0),Player.UpdateEvent(0)|Player.LuaPrint(1),Player.UpdateEvent(1)",
              $"{Up(999999)}|{Up(1000000)}");
        var fin = S1Csid(d, 0, S1Fin, QC.Zone.LowerJeuno, 10117);
        string Fin(int option, bool complete = true)
        {
            var f = S1F(id, option: option);
            f.CompleteResult = complete;
            return S1Run(fin, f);
        }
        string pay = "Mission.Complete(),Player.DelGil(1000000),Player.GiveKeyItem(2156)";
        Check("c3 S1 geomagnetron: 10117's finish: option 2 completes, takes 1000000 gil and gives the permit (also " +
              "when complete answers false); options 0, 1 and 3 nothing",
              $"{pay}|{pay}|||",
              $"{Fin(2)}|{Fin(2, false)}|{Fin(0)}|{Fin(1)}|{Fin(3)}");
        Check("c3 S1 geomagnetron: 10118's finish completes, takes the Geomagnetron and gives it again, gives the " +
              "permit, sets SOA 0 (in that order)",
              "Mission.Complete(),Player.DelKeyItem(2155),Player.GiveKeyItem(2155),Player.GiveKeyItem(2156)," +
              "Player.SetCharVar(SOA,0,0)",
              S1Run(S1Csid(d, 1, S1Fin, QC.Zone.LowerJeuno, 10118), C(1)));
    }

    static void RunC3S1Onward()
    {
        int id = QC.Mission.Soa.OnwardToAdoulin;
        var d = S1Header("onward", new QC.Missions.Soa.OnwardToAdoulin(), QC.MissionKey.Soa.OnwardToAdoulin,
                         "scripts/missions/soa/1_3_Onward_to_Adoulin",
                         $"///SoA/{QC.Mission.Soa.HeartwingsAndTheKindhearted}");
        Check("c3 S1 onward: section 1 holds while current at status 0 only (not 1, nor with Heartwings current); " +
              "section 2 at status 1 only (not 0, 2, nor with Heartwings current)",
              "True False False|True False False False",
              $"{S1Match(d, 0, S1F(id))} {S1Match(d, 0, S1F(id, status: 1))} " +
              $"{S1Match(d, 0, S1F(id, QC.Mission.Soa.HeartwingsAndTheKindhearted))}|" +
              $"{S1Match(d, 1, S1F(id, status: 1))} {S1Match(d, 1, S1F(id))} {S1Match(d, 1, S1F(id, status: 2))} " +
              $"{S1Match(d, 1, S1F(id, QC.Mission.Soa.HeartwingsAndTheKindhearted, 1))}");
        Check("c3 S1 onward: the Waypoint's reply is a progressEvent 10120; Ceizak Battlegrounds' zone-in an event 3",
              "ProgressEvent(10120)|Event(3)",
              $"{S1Reply(S1Npc(d, 0, QC.Zone.LowerJeuno, QC.Npc.LowerJeuno.Waypoint), S1F(id))}|" +
              $"{S1Reply(S1Csid(d, 1, S1Zone, QC.Zone.CeizakBattlegrounds), S1F(id, status: 1))}");
        var fin = S1Csid(d, 0, S1Fin, QC.Zone.LowerJeuno, 10120);
        Check("c3 S1 onward: 10120's finish on option 1 sets status 1 and sends the char to Ceizak Battlegrounds " +
              "(169.638, 0.491, -27.128, rot 207, zone 261); options 0 and 2 nothing",
              "Player.SetMissionStatus(12,1),Player.SetPos(169.638,0.491,-27.128,207,261)||",
              $"{S1Run(fin, S1F(id, option: 1))}|{S1Run(fin, S1F(id, option: 0))}|{S1Run(fin, S1F(id, option: 2))}");
        Check("c3 S1 onward: 3's finish completes", "Mission.Complete()",
              S1Run(S1Csid(d, 1, S1Fin, QC.Zone.CeizakBattlegrounds, 3), S1F(id, status: 1)));
    }

    static void RunC3S1Heartwings()
    {
        int id = QC.Mission.Soa.HeartwingsAndTheKindhearted;
        var d = S1Header("heartwings", new QC.Missions.Soa.HeartwingsAndTheKindhearted(),
                         QC.MissionKey.Soa.HeartwingsAndTheKindhearted,
                         "scripts/missions/soa/1_4_Heartwings_and_the_Kindhearted",
                         $"///SoA/{QC.Mission.Soa.PioneerRegistration}");
        Check("c3 S1 heartwings: the section holds while current (any status) only; Western Adoulin's zone-in is an " +
              "event 2; 2's finish completes",
              "True True False|Event(2)|Mission.Complete()",
              $"{S1Match(d, 0, S1F(id))} {S1Match(d, 0, S1F(id, status: 3))} " +
              $"{S1Match(d, 0, S1F(id, QC.Mission.Soa.PioneerRegistration))}|" +
              $"{S1Reply(S1Csid(d, 0, S1Zone, QC.Zone.WesternAdoulin), S1F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 2), S1F(id))}");
    }

    static void RunC3S1Pioneer()
    {
        int id = QC.Mission.Soa.PioneerRegistration;
        var d = S1Header("pioneer", new QC.Missions.Soa.PioneerRegistration(), QC.MissionKey.Soa.PioneerRegistration,
                         "scripts/missions/soa/1_5_Pioneer_Registration",
                         $"1000/{QC.KeyItem.MapOfAdoulin}//SoA/{QC.Mission.Soa.LifeOnTheFrontier}");
        S1Fake C(int current, bool done)
        {
            var f = S1F(id, current);
            if (done) f.CompletedMissions.Add($"{S1Log}/{id}");
            return f;
        }
        int life = QC.Mission.Soa.LifeOnTheFrontier;
        Check("c3 S1 pioneer: section 1 holds while current only; section 2 once completed, whatever is current " +
              "(Life on the Frontier, Rumors from the West, this one), and not before",
              "True False|True True True False",
              $"{S1Match(d, 0, C(id, false))} {S1Match(d, 0, C(life, false))}|{S1Match(d, 1, C(life, true))} " +
              $"{S1Match(d, 1, C(0, true))} {S1Match(d, 1, C(id, true))} {S1Match(d, 1, C(life, false))}");
        Check("c3 S1 pioneer: Brenton's reply is a progressEvent 3", "ProgressEvent(3)",
              S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Brenton), C(id, false)));
        var fin3 = S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 3);
        var nofin = C(id, false);
        nofin.CompleteResult = false;
        Check("c3 S1 pioneer: 3's finish completes, then adds the Pioneer's Badge (player:addKeyItem) only when " +
              "complete answers true",
              $"Mission.Complete(),Player.AddKeyItem({QC.KeyItem.PioneersBadge})|Mission.Complete()",
              $"{S1Run(fin3, C(id, false))}|{S1Run(fin3, nofin)}");
        var npcs = new (string Npc, string Reply)[]
        {
            (QC.Npc.WesternAdoulin.Berstrogus, "Event(587):replaceDefault()"),
            (QC.Npc.WesternAdoulin.Chanteillie, "Event(588):replaceDefault()"),
            (QC.Npc.WesternAdoulin.Clemmar, "Event(570):replaceDefault()"),
            (QC.Npc.WesternAdoulin.Dangueubert, "Event(546,0,1):replaceDefault()"),
            (QC.Npc.WesternAdoulin.Nikkhail, "Event(584):replaceDefault()"),
            (QC.Npc.WesternAdoulin.Nylene, "Event(562):replaceDefault()"),
            (QC.Npc.WesternAdoulin.QuamJitahr, "Event(573):replaceDefault()"),
            (QC.Npc.WesternAdoulin.RisingSolstice, "Event(580):replaceDefault()"),
            (QC.Npc.WesternAdoulin.Ruth, "Event(590):replaceDefault()"),
            (QC.Npc.WesternAdoulin.Shipilolo, "Event(535):replaceDefault()"),
        };
        Check("c3 S1 pioneer: section 2's ten replies, each an event replacing the NPC's default",
              string.Join("|", npcs.Select(n => $"{n.Npc}={n.Reply}")),
              string.Join("|", npcs.Select(n =>
                  $"{n.Npc}={S1Reply(S1Npc(d, 1, QC.Zone.WesternAdoulin, n.Npc), C(life, true))}")));
        var fin546 = S1Csid(d, 1, S1Fin, QC.Zone.WesternAdoulin, 546);
        string F546(int option)
        {
            var f = C(life, true);
            f.Option = option;
            return S1Run(fin546, f);
        }
        Check("c3 S1 pioneer: 546's finish on option 1 sends the char to the Mog Garden (0, 0, 0, rot 0, zone 280); " +
              "options 0 and 2 nothing",
              "Player.SetPos(0,0,0,0,280)||", $"{F546(1)}|{F546(0)}|{F546(2)}");
    }

    static void RunC3S1Life()
    {
        int id = QC.Mission.Soa.LifeOnTheFrontier;
        var d = S1Header("life", new QC.Missions.Soa.LifeOnTheFrontier(), QC.MissionKey.Soa.LifeOnTheFrontier,
                         "scripts/missions/soa/1_6_Life_on_the_Frontier",
                         $"///SoA/{QC.Mission.Soa.MeetingOfTheMinds}");
        S1Fake C(bool gate, int current = -1)
        {
            var f = S1F(id, current);
            f.SoaGateOpen = gate;
            return f;
        }
        var open = C(true);
        string m1 = S1Match(d, 0, open);
        Check("c3 S1 life: the section holds while current with the imprimatur gate open, asking it for 10; fails " +
              "with the gate shut, and with Meeting of the Minds current",
              "True 10|False|False",
              $"{m1} {string.Join(",", open.GateAmounts)}|{S1Match(d, 0, C(false))}|" +
              $"{S1Match(d, 0, C(true, QC.Mission.Soa.MeetingOfTheMinds))}");
        Check("c3 S1 life: Brenton's reply is a progressEvent 4", "ProgressEvent(4)",
              S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Brenton), C(true)));
        var fin = S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 4);
        var no = C(true);
        no.CompleteResult = false;
        Check("c3 S1 life: 4's finish completes, then gives the Dinner Invitation only when complete answers true",
              $"Mission.Complete(),Player.GiveKeyItem({QC.KeyItem.DinnerInvitation})|Mission.Complete()",
              $"{S1Run(fin, C(true))}|{S1Run(fin, no)}");
    }

    static void RunC3S1Meeting()
    {
        int id = QC.Mission.Soa.MeetingOfTheMinds;
        var d = S1Header("meeting", new QC.Missions.Soa.MeetingOfTheMinds(), QC.MissionKey.Soa.MeetingOfTheMinds,
                         "scripts/missions/soa/1_7_Meeting_of_the_Minds",
                         $"///SoA/{QC.Mission.Soa.ArcielaAppearsAgain}");
        Check("c3 S1 meeting: the section holds while current only", "True False",
              $"{S1Match(d, 0, S1F(id))} {S1Match(d, 0, S1F(id, QC.Mission.Soa.ArcielaAppearsAgain))}");
        var trig = S1Npc(d, 0, QC.Zone.EasternAdoulin, QC.Npc.EasternAdoulin.PlohTrishbahk);
        string At(int hour)
        {
            var f = S1F(id);
            f.Hour = hour;
            return S1Reply(trig, f);
        }
        Check("c3 S1 meeting: Ploh Trishbahk plays a progressEvent 1500 at the hours 15 to 22, a progressEvent 1501 " +
              "at 0, 14 and 23",
              "ProgressEvent(1501)|ProgressEvent(1501)|ProgressEvent(1500)|ProgressEvent(1500)|ProgressEvent(1500)|" +
              "ProgressEvent(1501)",
              $"{At(0)}|{At(14)}|{At(15)}|{At(18)}|{At(22)}|{At(23)}");
        Check("c3 S1 meeting: 1500's finish takes the Dinner Invitation, then completes",
              $"Player.DelKeyItem({QC.KeyItem.DinnerInvitation}),Mission.Complete()",
              S1Run(S1Csid(d, 0, S1Fin, QC.Zone.EasternAdoulin, 1500), S1F(id)));
    }

    static void RunC3S1Arciela()
    {
        int id = QC.Mission.Soa.ArcielaAppearsAgain;
        var d = S1Header("arciela", new QC.Missions.Soa.ArcielaAppearsAgain(), QC.MissionKey.Soa.ArcielaAppearsAgain,
                         "scripts/missions/soa/1_8_Arciela_Appears_Again",
                         $"///SoA/{QC.Mission.Soa.BuddingProspects}");
        S1Fake C(bool gate = true, int current = -1, int status = 0, int option = 0)
        {
            var f = S1F(id, current, status, option);
            f.SoaGateOpen = gate;
            return f;
        }
        var open = C();
        string m1 = S1Match(d, 0, open);
        Check("c3 S1 arciela: the section holds while current with the imprimatur gate open, asking it for 20; fails " +
              "with the gate shut, and with Budding Prospects current",
              "True 20|False|False",
              $"{m1} {string.Join(",", open.GateAmounts)}|{S1Match(d, 0, C(false))}|" +
              $"{S1Match(d, 0, C(current: QC.Mission.Soa.BuddingProspects))}");
        var trig = S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil);
        Check("c3 S1 arciela: Levil plays a progressEvent 6 at status 0, a progressEvent 7 at 1 and 2",
              "ProgressEvent(6)|ProgressEvent(7)|ProgressEvent(7)",
              $"{S1Reply(trig, C())}|{S1Reply(trig, C(status: 1))}|{S1Reply(trig, C(status: 2))}");
        var f6 = S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 6);
        Check("c3 S1 arciela: 6's finish: option 1 completes twice (the Lua's second complete after its if/else); " +
              "options 0 and 2 set status 1, then complete",
              "Mission.Complete(),Mission.Complete()|Player.SetMissionStatus(12,1),Mission.Complete()|" +
              "Player.SetMissionStatus(12,1),Mission.Complete()",
              $"{S1Run(f6, C(option: 1))}|{S1Run(f6, C(option: 0))}|{S1Run(f6, C(option: 2))}");
        var f7 = S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 7);
        Check("c3 S1 arciela: 7's finish completes on option 1 only (0 and 2 nothing)",
              "Mission.Complete()||",
              $"{S1Run(f7, C(status: 1, option: 1))}|{S1Run(f7, C(status: 1, option: 0))}|" +
              $"{S1Run(f7, C(status: 1, option: 2))}");
    }

    static void RunC3S1Budding()
    {
        int id = QC.Mission.Soa.BuddingProspects;
        var d = S1Header("budding", new QC.Missions.Soa.BuddingProspects(), QC.MissionKey.Soa.BuddingProspects,
                         "scripts/missions/soa/2_1_0_Budding_Prospects",
                         $"///SoA/{QC.Mission.Soa.TheLightShiningInYourEyes}");
        Check("c3 S1 budding: the section holds while current only; Levil's reply is an event 102",
              "True False|Event(102)",
              $"{S1Match(d, 0, S1F(id))} {S1Match(d, 0, S1F(id, QC.Mission.Soa.TheLightShiningInYourEyes))}|" +
              $"{S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil), S1F(id))}");
        var masad = S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Masad);
        string M(bool completed, int timer, int prog)
        {
            var f = S1F(id);
            f.UniqueDay = 8000;
            if (completed) f.CompletedQuests.Add($"{QuestLog.Adoulin}/FLAVORS_OF_OUR_LIVES");
            f.MissionVars[$"{S1Log}/{id}/Timer"] = timer;
            f.QuestVars[$"{QuestLog.Adoulin}/FLAVORS_OF_OUR_LIVES/Prog"] = prog;
            return S1Reply(masad, f);
        }
        Check("c3 S1 budding: Masad (day 8000) plays a progressEvent 8 with Flavors of Our Lives completed (Timer 0, " +
              "Prog 0), or with the Timer 7999 or 8000 and Prog 2 or 3; nothing with the Timer 0 or 8001, or Prog 1",
              "ProgressEvent(8)|ProgressEvent(8)|ProgressEvent(8)|ProgressEvent(8)|null|null|null",
              $"{M(true, 0, 0)}|{M(false, 7999, 2)}|{M(false, 8000, 2)}|{M(false, 8000, 3)}|{M(false, 0, 2)}|" +
              $"{M(false, 8001, 2)}|{M(false, 8000, 1)}");
        Check("c3 S1 budding: 8's finish completes", "Mission.Complete()",
              S1Run(S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 8), S1F(id)));
    }

    static void RunC3S1Chapter2()
    {
        {
            int id = QC.Mission.Soa.TheLightShiningInYourEyes;
            var d = S1Header("light", new QC.Missions.Soa.TheLightShiningInYourEyes(),
                             QC.MissionKey.Soa.TheLightShiningInYourEyes,
                             "scripts/missions/soa/2_1_1_The_Light_Shining_in_Your_Eyes",
                             $"///SoA/{QC.Mission.Soa.TheHeirloom}");
            Check("c3 S1 light: the section holds while current only; Levil a progressEvent 9; 9's finish completes",
                  "True False|ProgressEvent(9)|Mission.Complete()",
                  $"{S1Match(d, 0, S1F(id))} {S1Match(d, 0, S1F(id, QC.Mission.Soa.TheHeirloom))}|" +
                  $"{S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil), S1F(id))}|" +
                  $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.WesternAdoulin, 9), S1F(id))}");
        }
        {
            int id = QC.Mission.Soa.TheHeirloom;
            var d = S1Header("heirloom", new QC.Missions.Soa.TheHeirloom(), QC.MissionKey.Soa.TheHeirloom,
                             "scripts/missions/soa/2_1_2_The_Heirloom", $"///SoA/{QC.Mission.Soa.AnAimlessJourney}");
            Check("c3 S1 heirloom: the section holds while current only; Levil an event 103; Eastern Adoulin's " +
                  "trigger area 1 a progressEvent 1502; 1502's finish completes",
                  "True False|Event(103)|ProgressEvent(1502)|Mission.Complete()",
                  $"{S1Match(d, 0, S1F(id))} {S1Match(d, 0, S1F(id, QC.Mission.Soa.AnAimlessJourney))}|" +
                  $"{S1Reply(S1Npc(d, 0, QC.Zone.WesternAdoulin, QC.Npc.WesternAdoulin.Levil), S1F(id))}|" +
                  $"{S1Reply(S1Csid(d, 0, S1Area, QC.Zone.EasternAdoulin, 1), S1F(id))}|" +
                  $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.EasternAdoulin, 1502), S1F(id))}");
        }
        {
            int id = QC.Mission.Soa.AnAimlessJourney;
            var d = S1Header("aimless", new QC.Missions.Soa.AnAimlessJourney(), QC.MissionKey.Soa.AnAimlessJourney,
                             "scripts/missions/soa/2_2_0_An_Aimless_Journey", $"///SoA/{QC.Mission.Soa.Ortharsyne}");
            Check("c3 S1 aimless: the section holds while current only; Cirdas Caverns' trigger area 1 a " +
                  "progressEvent 12; 12's finish completes",
                  "True False|ProgressEvent(12)|Mission.Complete()",
                  $"{S1Match(d, 0, S1F(id))} {S1Match(d, 0, S1F(id, QC.Mission.Soa.Ortharsyne))}|" +
                  $"{S1Reply(S1Csid(d, 0, S1Area, QC.Zone.CirdasCaverns, 1), S1F(id))}|" +
                  $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.CirdasCaverns, 12), S1F(id))}");
        }
        {
            int id = QC.Mission.Soa.Ortharsyne;
            var d = S1Header("ortharsyne", new QC.Missions.Soa.Ortharsyne(), QC.MissionKey.Soa.Ortharsyne,
                             "scripts/missions/soa/2_2_1_Ortharsyne",
                             $"///SoA/{QC.Mission.Soa.InThePresenceOfRoyalty}");
            Check("c3 S1 ortharsyne: the section holds while current only; Yorcia Weald's zone-in an event 1; 1's " +
                  "finish completes",
                  "True False|Event(1)|Mission.Complete()",
                  $"{S1Match(d, 0, S1F(id))} {S1Match(d, 0, S1F(id, QC.Mission.Soa.InThePresenceOfRoyalty))}|" +
                  $"{S1Reply(S1Csid(d, 0, S1Zone, QC.Zone.YorciaWeald), S1F(id))}|" +
                  $"{S1Run(S1Csid(d, 0, S1Fin, QC.Zone.YorciaWeald, 1), S1F(id))}");
        }
        {
            int id = QC.Mission.Soa.InThePresenceOfRoyalty;
            var d = S1Header("royalty", new QC.Missions.Soa.InThePresenceOfRoyalty(),
                             QC.MissionKey.Soa.InThePresenceOfRoyalty,
                             "scripts/missions/soa/2_2_2_In_the_Presence_of_Royalty",
                             $"/{QC.KeyItem.RosulatiasPome}/{QC.Title.QueensConfidante}/SoA/" +
                             $"{QC.Mission.Soa.TheTwinWorldTrees}");
            S1Fake C(bool tear, int current = -1)
            {
                var f = S1F(id, current);
                f.KeyItems[QC.KeyItem.YorciasTear] = tear;
                f.UniqueDay = 8000;
                return f;
            }
            int next = QC.Mission.Soa.TheTwinWorldTrees;
            Check("c3 S1 royalty: section 1 holds while current without Yorcia's Tear only; section 2 while current " +
                  "with it only",
                  "True False False|True False False",
                  $"{S1Match(d, 0, C(false))} {S1Match(d, 0, C(true))} {S1Match(d, 0, C(false, next))}|" +
                  $"{S1Match(d, 1, C(true))} {S1Match(d, 1, C(false))} {S1Match(d, 1, C(true, next))}");
            Check("c3 S1 royalty: the Ergon Locus ??? gives Yorcia's Tear (a key item action); Pellucid Afflusion " +
                  "plays a progressEvent 2 (263)",
                  $"KeyItem({QC.KeyItem.YorciasTear})|ProgressEvent(2,263)",
                  $"{S1Reply(S1Npc(d, 0, QC.Zone.YorciaWeald, QC.Npc.YorciaWeald.ErgonLocusqm), C(false))}|" +
                  $"{S1Reply(S1Npc(d, 1, QC.Zone.YorciaWeald, QC.Npc.YorciaWeald.PellucidAfflusion), C(true))}");
            Check("c3 S1 royalty: 2's finish completes, then sets The Twin World Trees' Timer to tomorrow (day 8000: " +
                  "8001)",
                  $"Mission.Complete(),Player.SetMissionVar(12,{next},Timer,8001)",
                  S1Run(S1Csid(d, 1, S1Fin, QC.Zone.YorciaWeald, 2), C(true)));
        }
    }

    // Player.QuestVar on the fake: a quest's var by its log, constant and name, 0 when not set
    static void RunC3S1Facet()
    {
        var f = new S1Fake();
        f.QuestVars[$"{QuestLog.Adoulin}/FLAVORS_OF_OUR_LIVES/Prog"] = 2;
        Check("c3 S1 facet: Player.QuestVar reads the fake's QuestVars by log, constant and name (0 when not set)",
              "2|0|0",
              $"{f.QuestVar(QuestLog.Adoulin, "FLAVORS_OF_OUR_LIVES", "Prog")}|" +
              $"{f.QuestVar(QuestLog.Adoulin, "FLAVORS_OF_OUR_LIVES", "Timer")}|" +
              $"{f.QuestVar(QuestLog.Jeuno, "FLAVORS_OF_OUR_LIVES", "Prog")}");
    }
}
