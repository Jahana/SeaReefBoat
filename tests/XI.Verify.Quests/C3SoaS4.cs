// XI.Verify.Quests -- quest rework C3 S4 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// SoA): Seekers of Adoulin 3-4-0 to 3-6-5 (fifteen missions) on C#, one fake check per arm no packet shows, as the
// Lua files had them: each mission's key, LegacyPath and reward; each section check on the current mission; each
// reply on the reads it branches on (its kind and modifiers printed); each update and finish on its option, on
// complete's answer and on the vars it reads; the dice game's two Lua calls with their arguments; Stonewalled's
// finish of 1000, which no play reaches (the flow's uncovered: line).
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC3SoaS4()
    {
        Console.WriteLine("\n== c3 S4: SoA 3-4-0 to 3-6-5 on C# ==");
        RunC3S4ManInBlack();
        RunC3S4ToTheVictor();
        RunC3S4Gentleman();
        RunC3S4Treasures();
        RunC3S4Heirloom();
        RunC3S4Beauty();
        RunC3S4Wildcat();
        RunC3S4Search();
        RunC3S4Leads();
        RunC3S4Drifting();
        RunC3S4Kumhau();
        RunC3S4SoulSiphon();
        RunC3S4Stonewalled();
        RunC3S4Salvation();
        RunC3S4Glimmer();
    }

    static readonly ushort S4West = QC.Zone.WesternAdoulin, S4East = QC.Zone.EasternAdoulin;
    static readonly ushort S4Kamihr = QC.Zone.KamihrDrifts, S4Cirdas = QC.Zone.CirdasCaverns;

    // the clean / key / LegacyPath / reward line of a mission (bayld/exp/key item/title/next log/next mission)
    static MissionScriptDefinition S4Header(string label, MissionScript m, string key, string path, string reward)
    {
        var d = m.Compile();
        var r = d.Reward;
        Check($"c3 S4 {label}: clean, its key and LegacyPath, the reward " +
              "(bayld/exp/key item/title/next log/next mission)",
              $"|{key}|{path}|{reward}",
              $"{string.Join(" | ", QuestScriptValidator.Validate(d))}|{m.Key}|{m.LegacyPath}|{r.Bayld}/{r.Exp}/" +
              $"{r.KeyItem}/{r.Title}/{r.NextLog}/{r.NextMission}");
        return d;
    }

    // a one-section mission: the section holds while current, not with the SoA mission id - 1 or id + 1 current
    static void S4CurrentOnly(string label, MissionScriptDefinition d, int id)
    {
        Check($"c3 S4 {label}: the section holds while current only (not with SoA mission id - 1 or id + 1 current)",
              "True False False", $"{S1Match(d, 0, S2F(id))} {S1Match(d, 0, S2F(id, id - 1))} " +
                                  $"{S1Match(d, 0, S2F(id, id + 1))}");
    }

    // a fake on the mission with one of its vars set
    static S2Fake S4V(int id, string name, int value, int option = 0)
    {
        var f = S2F(id, option: option);
        S2Var(f, id, name, value);
        return f;
    }

    static string S4Levil(MissionScriptDefinition d, QuestContextFake f) =>
        S1Reply(S1Npc(d, 0, S4West, QC.Npc.WesternAdoulin.Levil), f);

    // a handler run on the fake with each option ("<calls>|<calls>|..."); "no handler" when h is null
    static string S4Options(QuestHandlerDecl h, int id, params int[] options) =>
        h == null ? "no handler" : string.Join("|", options.Select(o => S1Run(h, S2F(id, option: o))));

    // the section's handler of this kind, zone and csid, or null: a check on a handler no play reaches then prints
    // a [FAIL] when the handler moves, where S1Csid would throw
    static QuestHandlerDecl S4Find(MissionScriptDefinition d, QuestHandlerKind kind, ushort zone, int csid) =>
        d.States[0].Handlers.SingleOrDefault(h => h.Kind == kind && h.Zone == zone && h.Entity == null &&
                                                  h.Id == csid);

    // an update handler run on the fake as the event's update (its csid set) with each option
    static string S4Updates(QuestHandlerDecl h, int id, int csid, params int[] options) =>
        string.Join("|", options.Select(o =>
        {
            var f = S2F(id, option: o);
            f.Csid = csid;
            return S1Run(h, f);
        }));

    // Masad's reply and calls without the Card Jailer Teodor (the mission's Status var at status), and with it
    static string S4Masad(MissionScriptDefinition d, int id, int status, bool card)
    {
        var f = S4V(id, "Status", status);
        if (card) f.KeyItems[QC.KeyItem.CardJailerTeodor] = true;
        return S2Both(S1Npc(d, 0, S4West, QC.Npc.WesternAdoulin.Masad), f);
    }

    const string S4Reset = "Player.SoaInitGameRound(),Player.SetLocalVar(sessionScore,0)";

    static void RunC3S4ManInBlack()
    {
        int id = QC.Mission.Soa.TheManInBlack, next = QC.Mission.Soa.ToTheVictor;
        var d = S4Header("maninblack", new QC.Missions.Soa.TheManInBlack(), QC.MissionKey.Soa.TheManInBlack,
                         "scripts/missions/soa/3_4_0_The_Man_in_Black", $"////SoA/{next}");
        S4CurrentOnly("maninblack", d, id);
        var vars = S4V(id, "Status", 2);
        S2Var(vars, next, "Status", 2);
        Check("c3 S4 maninblack: Levil an event 142; Masad without the Card Jailer Teodor resets the game " +
              "(initGameRound, then sessionScore 0) and plays an event 134 (0), whatever its own or To the Victor's " +
              "Status var holds; with the card a progressEvent 153 and no reset",
              $"Event(142)|Event(134,0)/{S4Reset}|Event(134,0)/{S4Reset}|ProgressEvent(153)/",
              $"{S4Levil(d, S2F(id))}|{S4Masad(d, id, 0, false)}|" +
              $"{S2Both(S1Npc(d, 0, S4West, QC.Npc.WesternAdoulin.Masad), vars)}|{S4Masad(d, id, 0, true)}");
        Check("c3 S4 maninblack: 134's update hands its csid and option to xi.soa.helpers.updateMinigameEvent " +
              "(options 0, 1, 2, 3 and 4)",
              "Player.SoaUpdateMinigameEvent(134,0)|Player.SoaUpdateMinigameEvent(134,1)|" +
              "Player.SoaUpdateMinigameEvent(134,2)|Player.SoaUpdateMinigameEvent(134,3)|" +
              "Player.SoaUpdateMinigameEvent(134,4)",
              S4Updates(S1Csid(d, 0, S1Upd, S4West, 134), id, 134, 0, 1, 2, 3, 4));
        var fin = S1Csid(d, 0, S1Fin, S4West, 134);
        Check("c3 S4 maninblack: 134's finish on 0 starts 153; on 1, 2 and 3 sets To the Victor's Status var to the " +
              "option, then completes",
              $"Player.StartEvent(153)|Player.SetMissionVar(12,{next},Status,1),Mission.Complete()|" +
              $"Player.SetMissionVar(12,{next},Status,2),Mission.Complete()|" +
              $"Player.SetMissionVar(12,{next},Status,3),Mission.Complete()",
              S4Options(fin, id, 0, 1, 2, 3));
        Check("c3 S4 maninblack: 153's finish completes, then completes To the Victor raw and adds An Extraordinary " +
              "Gentleman, whatever complete answers",
              $"Mission.Complete(),Player.CompleteMissionRaw(12,{next}),Player.AddMission(12," +
              $"{QC.Mission.Soa.AnExtraordinaryGentleman})|Mission.Complete(),Player.CompleteMissionRaw(12,{next})," +
              $"Player.AddMission(12,{QC.Mission.Soa.AnExtraordinaryGentleman})",
              S3Finish(S1Csid(d, 0, S1Fin, S4West, 153), id));
    }

    static void RunC3S4ToTheVictor()
    {
        int id = QC.Mission.Soa.ToTheVictor, next = QC.Mission.Soa.AnExtraordinaryGentleman;
        var d = S4Header("tothevictor", new QC.Missions.Soa.ToTheVictor(), QC.MissionKey.Soa.ToTheVictor,
                         "scripts/missions/soa/3_4_1_To_the_Victor", $"///{QC.Title.BoomyAndBusty}/SoA/{next}");
        S4CurrentOnly("tothevictor", d, id);
        Check("c3 S4 tothevictor: Levil an event 142; Masad without the Card Jailer Teodor resets the game " +
              "(initGameRound, then sessionScore 0) and plays an event 134 with the Status var (0, 1, 2); with the " +
              "card a progressEvent 153 and no reset",
              $"Event(142)|Event(134,0)/{S4Reset}|Event(134,1)/{S4Reset}|Event(134,2)/{S4Reset}|" +
              "ProgressEvent(153)/",
              $"{S4Levil(d, S2F(id))}|{S4Masad(d, id, 0, false)}|{S4Masad(d, id, 1, false)}|" +
              $"{S4Masad(d, id, 2, false)}|{S4Masad(d, id, 1, true)}");
        Check("c3 S4 tothevictor: 134's update hands its csid and option to xi.soa.helpers.updateMinigameEvent " +
              "(options 0, 1, 2, 3 and 4)",
              "Player.SoaUpdateMinigameEvent(134,0)|Player.SoaUpdateMinigameEvent(134,1)|" +
              "Player.SoaUpdateMinigameEvent(134,2)|Player.SoaUpdateMinigameEvent(134,3)|" +
              "Player.SoaUpdateMinigameEvent(134,4)",
              S4Updates(S1Csid(d, 0, S1Upd, S4West, 134), id, 134, 0, 1, 2, 3, 4));
        Check("c3 S4 tothevictor: 134's finish on 0 starts 153, on 2 sets the Status var to 2, on 1 and 3 nothing",
              "Player.StartEvent(153)||Mission.SetVar(Status,2)|",
              S4Options(S1Csid(d, 0, S1Fin, S4West, 134), id, 0, 1, 2, 3));
        Check("c3 S4 tothevictor: 153's finish completes (options 0 and 1)", "Mission.Complete()|Mission.Complete()",
              S4Options(S1Csid(d, 0, S1Fin, S4West, 153), id, 0, 1));
    }

    static void RunC3S4Gentleman()
    {
        int id = QC.Mission.Soa.AnExtraordinaryGentleman, next = QC.Mission.Soa.TheOrdersTreasures;
        var d = S4Header("gentleman", new QC.Missions.Soa.AnExtraordinaryGentleman(),
                         QC.MissionKey.Soa.AnExtraordinaryGentleman,
                         "scripts/missions/soa/3_4_2_An_Extraordinary_Gentleman", $"////SoA/{next}");
        S4CurrentOnly("gentleman", d, id);
        Check("c3 S4 gentleman: Levil a progressEvent 135 (256); 135's finish completes (options 0 and 1)",
              "ProgressEvent(135,256)|Mission.Complete()|Mission.Complete()",
              $"{S4Levil(d, S2F(id))}|{S4Options(S1Csid(d, 0, S1Fin, S4West, 135), id, 0, 1)}");
    }

    static void RunC3S4Treasures()
    {
        int id = QC.Mission.Soa.TheOrdersTreasures, next = QC.Mission.Soa.AugustsHeirloom;
        ushort lib = QC.Zone.CelenniaMemorialLibrary;
        var d = S4Header("treasures", new QC.Missions.Soa.TheOrdersTreasures(), QC.MissionKey.Soa.TheOrdersTreasures,
                         "scripts/missions/soa/3_4_3_The_Orders_Treasures", $"////SoA/{next}");
        S4CurrentOnly("treasures", d, id);
        Check("c3 S4 treasures: Levil an event 143; the Celennia Memorial Library zone-in an event 4 (as the bridge " +
              "returns it: 4); 4's finish completes (options 0 and 1)",
              "Event(143)|Event(4)|4|Mission.Complete()|Mission.Complete()",
              $"{S4Levil(d, S2F(id))}|{S1Reply(S1Csid(d, 0, S1Zone, lib), S2F(id))}|" +
              $"{QuestContextFake.DescribeZoneIn(S1Csid(d, 0, S1Zone, lib).Reply(S2F(id)))}|" +
              $"{S4Options(S1Csid(d, 0, S1Fin, lib, 4), id, 0, 1)}");
    }

    static void RunC3S4Heirloom()
    {
        int id = QC.Mission.Soa.AugustsHeirloom, next = QC.Mission.Soa.BeautyAndTheBeast;
        var d = S4Header("heirloom", new QC.Missions.Soa.AugustsHeirloom(), QC.MissionKey.Soa.AugustsHeirloom,
                         "scripts/missions/soa/3_4_4_Augusts_Heirloom", $"////SoA/{next}");
        S4CurrentOnly("heirloom", d, id);
        Check("c3 S4 heirloom: Ploh Trishbahk a progressEvent 1514; Levil an event 143; 1514's finish completes " +
              "(options 0 and 1)",
              "ProgressEvent(1514)|Event(143)|Mission.Complete()|Mission.Complete()",
              $"{S1Reply(S1Npc(d, 0, S4East, QC.Npc.EasternAdoulin.PlohTrishbahk), S2F(id))}|" +
              $"{S4Levil(d, S2F(id))}|{S4Options(S1Csid(d, 0, S1Fin, S4East, 1514), id, 0, 1)}");
    }

    static void RunC3S4Beauty()
    {
        int id = QC.Mission.Soa.BeautyAndTheBeast, next = QC.Mission.Soa.WildcatWithAGoldPelt;
        ushort cz = QC.Zone.CeizakBattlegrounds;
        var d = S4Header("beauty", new QC.Missions.Soa.BeautyAndTheBeast(), QC.MissionKey.Soa.BeautyAndTheBeast,
                         "scripts/missions/soa/3_5_0_Beauty_and_the_Beast",
                         $"//{QC.KeyItem.PristineHairRibbon}//SoA/{next}");
        S4CurrentOnly("beauty", d, id);
        Check("c3 S4 beauty: the Signs of a Struggle a progressEvent 21; Ploh Trishbahk an event 5063 made " +
              "important once; Levil an event 143; 21's finish completes (options 0 and 1)",
              "ProgressEvent(21)|Event(5063):importantOnce()|Event(143)|Mission.Complete()|Mission.Complete()",
              $"{S1Reply(S1Npc(d, 0, cz, QC.Npc.CeizakBattlegrounds.SignsofaStruggle), S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, S4East, QC.Npc.EasternAdoulin.PlohTrishbahk), S2F(id))}|" +
              $"{S4Levil(d, S2F(id))}|{S4Options(S1Csid(d, 0, S1Fin, cz, 21), id, 0, 1)}");
    }

    static void RunC3S4Wildcat()
    {
        int id = QC.Mission.Soa.WildcatWithAGoldPelt, next = QC.Mission.Soa.InSearchOfArciela;
        var d = S4Header("wildcat", new QC.Missions.Soa.WildcatWithAGoldPelt(), QC.MissionKey.Soa.WildcatWithAGoldPelt,
                         "scripts/missions/soa/3_5_1_Wildcat_with_a_Gold_Pelt", $"////SoA/{next}");
        S4CurrentOnly("wildcat", d, id);
        Check("c3 S4 wildcat: Eastern Adoulin's trigger area 1 a progressEvent 1515; Levil an event 143; 1515's " +
              "finish completes (options 0 and 1)",
              "ProgressEvent(1515)|Event(143)|Mission.Complete()|Mission.Complete()",
              $"{S1Reply(S1Csid(d, 0, S1Area, S4East, 1), S2F(id))}|{S4Levil(d, S2F(id))}|" +
              $"{S4Options(S1Csid(d, 0, S1Fin, S4East, 1515), id, 0, 1)}");
    }

    static void RunC3S4Search()
    {
        int id = QC.Mission.Soa.InSearchOfArciela, next = QC.Mission.Soa.LookingForLeads;
        var d = S4Header("search", new QC.Missions.Soa.InSearchOfArciela(), QC.MissionKey.Soa.InSearchOfArciela,
                         "scripts/missions/soa/3_5_2_In_Search_of_Arciela", $"////SoA/{next}");
        S4CurrentOnly("search", d, id);
        Check("c3 S4 search: Ploh Trishbahk a progressEvent 1516 made important once; Levil a progressEvent 137; " +
              "137's finish completes (options 0 and 1)",
              "ProgressEvent(1516):importantOnce()|ProgressEvent(137)|Mission.Complete()|Mission.Complete()",
              $"{S1Reply(S1Npc(d, 0, S4East, QC.Npc.EasternAdoulin.PlohTrishbahk), S2F(id))}|" +
              $"{S4Levil(d, S2F(id))}|{S4Options(S1Csid(d, 0, S1Fin, S4West, 137), id, 0, 1)}");
    }

    static void RunC3S4Leads()
    {
        int id = QC.Mission.Soa.LookingForLeads, next = QC.Mission.Soa.DriftingNorthwest;
        var d = S4Header("leads", new QC.Missions.Soa.LookingForLeads(), QC.MissionKey.Soa.LookingForLeads,
                         "scripts/missions/soa/3_5_3_Looking_for_Leads", $"//{QC.KeyItem.Tintinnabulum}//SoA/{next}");
        S4CurrentOnly("leads", d, id);
        Check("c3 S4 leads: Levil an event 144; Eastern Adoulin's trigger area 3 a progressEvent 1517 (area 1 has " +
              "no handler); 1517's finish completes (options 0 and 1)",
              "Event(144)|ProgressEvent(1517)|True|Mission.Complete()|Mission.Complete()",
              $"{S4Levil(d, S2F(id))}|{S1Reply(S1Csid(d, 0, S1Area, S4East, 3), S2F(id))}|" +
              $"{S4Find(d, S1Area, S4East, 1) == null}|{S4Options(S1Csid(d, 0, S1Fin, S4East, 1517), id, 0, 1)}");
    }

    static void RunC3S4Drifting()
    {
        int id = QC.Mission.Soa.DriftingNorthwest, next = QC.Mission.Soa.KumhauTheFlashfrostNaakual;
        int ki = QC.KeyItem.Tintinnabulum;
        var d = S4Header("drifting", new QC.Missions.Soa.DriftingNorthwest(), QC.MissionKey.Soa.DriftingNorthwest,
                         "scripts/missions/soa/3_6_0_Drifting_Northwest", $"////SoA/{next}");
        S4CurrentOnly("drifting", d, id);
        Check("c3 S4 drifting: Levil an event 144; the Kamihr Drifts zone-in an event 29 (as the bridge returns it: " +
              "29)",
              "Event(144)|Event(29)|29",
              $"{S4Levil(d, S2F(id))}|{S1Reply(S1Csid(d, 0, S1Zone, S4Kamihr), S2F(id))}|" +
              $"{QuestContextFake.DescribeZoneIn(S1Csid(d, 0, S1Zone, S4Kamihr).Reply(S2F(id)))}");
        Check("c3 S4 drifting: 29's finish completes, then (complete true) takes the Tintinnabulum and sends Kamihr " +
              "Drifts' LOST_KEYITEM with it; complete false: nothing after it",
              $"Mission.Complete(),Player.DelKeyItem({ki}),Text.Special({S4Kamihr}:LOST_KEYITEM,{ki})|" +
              "Mission.Complete()",
              S3Finish(S1Csid(d, 0, S1Fin, S4Kamihr, 29), id));
    }

    static void RunC3S4Kumhau()
    {
        int id = QC.Mission.Soa.KumhauTheFlashfrostNaakual, next = QC.Mission.Soa.SoulSiphon;
        ushort cz = QC.Zone.CeizakBattlegrounds;
        var d = S4Header("kumhau", new QC.Missions.Soa.KumhauTheFlashfrostNaakual(),
                         QC.MissionKey.Soa.KumhauTheFlashfrostNaakual,
                         "scripts/missions/soa/3_6_1_Kumhau_the_Flashfrost_Naakual",
                         $"//{QC.KeyItem.AureateBallOfFur}//SoA/{next}");
        S4CurrentOnly("kumhau", d, id);
        Check("c3 S4 kumhau: Levil a progressEvent 145 with Option 0, an event 152 with Option 1 and 2; 145's finish " +
              "sets Option 1",
              "ProgressEvent(145)|Event(152)|Event(152)|Mission.SetVar(Option,1)",
              $"{S4Levil(d, S4V(id, "Option", 0))}|{S4Levil(d, S4V(id, "Option", 1))}|" +
              $"{S4Levil(d, S4V(id, "Option", 2))}|{S1Run(S1Csid(d, 0, S1Fin, S4West, 145), S2F(id))}");
        var kz = S1Csid(d, 0, S1Zone, S4Kamihr);
        var cz2 = S1Csid(d, 0, S1Zone, cz);
        Check("c3 S4 kumhau: the Crawling Cave a progressEvent 30; the Kamihr Drifts zone-in an event 31 at Status 2 " +
              "only (0, 1, 3 nothing); the Ceizak Battlegrounds zone-in an event 27 at Status 1 only (0, 2 nothing)",
              "ProgressEvent(30)|null|null|Event(31)|null|null|Event(27)|null",
              $"{S1Reply(S1Npc(d, 0, S4Kamihr, QC.Npc.KamihrDrifts.CrawlingCave), S2F(id))}|" +
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => S1Reply(kz, S4V(id, "Status", s)))) + "|" +
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S1Reply(cz2, S4V(id, "Status", s)))));
        Check("c3 S4 kumhau: 30's finish sets Status 1, then sets the char in Ceizak Battlegrounds; 31's completes; " +
              "27's sets Status 2, then sets the char in Kamihr Drifts",
              $"Mission.SetVar(Status,1),Player.SetPos(429.938,0.412,176.818,128,{cz})|Mission.Complete()|" +
              $"Mission.SetVar(Status,2),Player.SetPos(-344.003,40.676,-381.14,12,{S4Kamihr})",
              $"{S1Run(S1Csid(d, 0, S1Fin, S4Kamihr, 30), S2F(id))}|" +
              $"{S1Run(S1Csid(d, 0, S1Fin, S4Kamihr, 31), S2F(id))}|{S1Run(S1Csid(d, 0, S1Fin, cz, 27), S2F(id))}");
        Check("c3 S4 kumhau: 27's update on option 1 sends updateEvent(109, 0, 100, 100, MAX_UINT32 - 72772 as a " +
              "signed int, 80, 1203, 196654); on 0 and 2 nothing",
              "|Player.UpdateEvent(109,0,100,100,-72773,80,1203,196654)|",
              S4Options(S1Csid(d, 0, S1Upd, cz, 27), id, 0, 1, 2));
    }

    static void RunC3S4SoulSiphon()
    {
        int id = QC.Mission.Soa.SoulSiphon, next = QC.Mission.Soa.Stonewalled;
        var d = S4Header("soulsiphon", new QC.Missions.Soa.SoulSiphon(), QC.MissionKey.Soa.SoulSiphon,
                         "scripts/missions/soa/3_6_2_Soul_Siphon", $"////SoA/{next}");
        S4CurrentOnly("soulsiphon", d, id);
        Check("c3 S4 soulsiphon: Levil an event 152; the Hollowed Pathway a progressEvent 32",
              "Event(152)|ProgressEvent(32)",
              $"{S4Levil(d, S2F(id))}|" +
              $"{S1Reply(S1Npc(d, 0, S4Kamihr, QC.Npc.KamihrDrifts.HollowedPathway), S2F(id))}");
        var kz = S1Csid(d, 0, S1Zone, S4Kamihr);
        Check("c3 S4 soulsiphon: the Kamihr Drifts zone-in completes at Status 2 and plays nothing; at 0, 1 and 3 it " +
              "does nothing",
              "null/|null/|null/Mission.Complete()|null/",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => S2Both(kz, S4V(id, "Status", s)))));
        Check("c3 S4 soulsiphon: 32's finish on 0 sets Status 1, then sets the char in Cirdas Caverns; on 1 and 2 " +
              "nothing",
              $"Mission.SetVar(Status,1),Player.SetPos(495.312,29.905,379.563,112,{S4Cirdas})||",
              S4Options(S1Csid(d, 0, S1Fin, S4Kamihr, 32), id, 0, 1, 2));
        var cc = S1Csid(d, 0, S1Zone, S4Cirdas);
        Check("c3 S4 soulsiphon: the Cirdas Caverns zone-in an event 29 at Status 1 only (0, 2 nothing); 29's finish " +
              "sets Status 2, then sets the char in Kamihr Drifts",
              $"null|Event(29)|null|Mission.SetVar(Status,2),Player.SetPos(-210.208,40.218,-447.346,243,{S4Kamihr})",
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S1Reply(cc, S4V(id, "Status", s)))) + "|" +
              S1Run(S1Csid(d, 0, S1Fin, S4Cirdas, 29), S2F(id)));
    }

    static void RunC3S4Stonewalled()
    {
        int id = QC.Mission.Soa.Stonewalled, next = QC.Mission.Soa.Salvation;
        int ball = QC.KeyItem.AureateBallOfFur;
        var d = S4Header("stonewalled", new QC.Missions.Soa.Stonewalled(), QC.MissionKey.Soa.Stonewalled,
                         "scripts/missions/soa/3_6_3_Stonewalled", $"//{QC.KeyItem.SoulSiphon}//SoA/{next}");
        S4CurrentOnly("stonewalled", d, id);
        var cave = S1Npc(d, 0, S4Kamihr, QC.Npc.KamihrDrifts.CrawlingCave);
        var held = S2F(id);
        held.KeyItems[ball] = true;
        Check("c3 S4 stonewalled: Levil an event 152; the Crawling Cave without the Aureate Ball of Fur gives it " +
              "(npcUtil.giveKeyItem) and answers no action; with it nothing (no call)",
              $"Event(152)|NoAction()/Player.GiveKeyItem({ball})|null/",
              $"{S4Levil(d, S2F(id))}|{S2Both(cave, S2F(id))}|{S2Both(cave, held)}");
        Check("c3 S4 stonewalled: 1000's finish (Cirdas Caverns [U]) sets Status 1, then sets the char in Cirdas " +
              "Caverns (options 0 and 1)",
              $"Mission.SetVar(Status,1),Player.SetPos(-100.727,29.696,216.184,64,{S4Cirdas})|" +
              $"Mission.SetVar(Status,1),Player.SetPos(-100.727,29.696,216.184,64,{S4Cirdas})",
              S4Options(S4Find(d, S1Fin, QC.Zone.CirdasCavernsU, 1000), id, 0, 1));
        var cc = S1Csid(d, 0, S1Zone, S4Cirdas);
        Check("c3 S4 stonewalled: the Cirdas Caverns zone-in an event 30 at Status 1 only (0, 2 nothing); 30's " +
              "update on option 1 sends updateEvent(200, 0, 200, 100, MAX_UINT32 - 365347 as a signed int, 1957, " +
              "44223, 0), on 0 and 2 nothing",
              "null|Event(30)|null||Player.UpdateEvent(200,0,200,100,-365348,1957,44223,0)|",
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S1Reply(cc, S4V(id, "Status", s)))) + "|" +
              S4Options(S1Csid(d, 0, S1Upd, S4Cirdas, 30), id, 0, 1, 2));
        Check("c3 S4 stonewalled: 30's finish completes, then (complete true) sets the char in Kamihr Drifts; " +
              "complete false: nothing after it",
              $"Mission.Complete(),Player.SetPos(-210.208,40.218,-447.346,243,{S4Kamihr})|Mission.Complete()",
              S3Finish(S1Csid(d, 0, S1Fin, S4Cirdas, 30), id));
    }

    static void RunC3S4Salvation()
    {
        int id = QC.Mission.Soa.Salvation, next = QC.Mission.Soa.GlimmerOfPortent;
        int siphon = QC.KeyItem.SoulSiphon;
        var d = S4Header("salvation", new QC.Missions.Soa.Salvation(), QC.MissionKey.Soa.Salvation,
                         "scripts/missions/soa/3_6_4_Salvation", $"////SoA/{next}");
        S4CurrentOnly("salvation", d, id);
        Check("c3 S4 salvation: Levil an event 152; the Crawling Cave a progressEvent 33",
              "Event(152)|ProgressEvent(33)",
              $"{S4Levil(d, S2F(id))}|{S1Reply(S1Npc(d, 0, S4Kamihr, QC.Npc.KamihrDrifts.CrawlingCave), S2F(id))}");
        Check("c3 S4 salvation: 33's update on options 0 to 4",
              "|Player.UpdateEvent(1,0,0,0)|Player.UpdateEvent(4,1,0,0)|Player.UpdateEvent(3,0,0,0)|",
              S4Options(S1Csid(d, 0, S1Upd, S4Kamihr, 33), id, 0, 1, 2, 3, 4));
        Check("c3 S4 salvation: 33's finish on 3 takes the Soul Siphon, sends LOST_KEYITEM with it, sets Glimmer of " +
              "Portent's Timer to tomorrow (8001), then completes; on 0, 1, 2 and 4 nothing",
              $"||||Player.DelKeyItem({siphon}),Text.Special({S4Kamihr}:LOST_KEYITEM,{siphon})," +
              $"Player.SetMissionVar(12,{next},Timer,8001),Mission.Complete()|",
              S4Options(S1Csid(d, 0, S1Fin, S4Kamihr, 33), id, 0, 1, 2, 4, 3) + "|" +
              S1Run(S1Csid(d, 0, S1Fin, S4Kamihr, 33), S2F(id, option: 5)));
    }

    static void RunC3S4Glimmer()
    {
        int id = QC.Mission.Soa.GlimmerOfPortent, next = QC.Mission.Soa.IntoTheFire;
        var d = S4Header("glimmer", new QC.Missions.Soa.GlimmerOfPortent(), QC.MissionKey.Soa.GlimmerOfPortent,
                         "scripts/missions/soa/3_6_5_Glimmer_of_Portent", $"////SoA/{next}");
        S4CurrentOnly("glimmer", d, id);
        string L(int timer) => S4Levil(d, S4V(id, "Timer", timer));
        Check("c3 S4 glimmer: Levil (day 8000) a progressEvent 154 (256, 0, 255, 0) with the Timer 0, 7999 or 8000; " +
              "an event 152 with 8001",
              "ProgressEvent(154,256,0,255,0)|ProgressEvent(154,256,0,255,0)|ProgressEvent(154,256,0,255,0)|" +
              "Event(152)",
              $"{L(0)}|{L(7999)}|{L(8000)}|{L(8001)}");
        Check("c3 S4 glimmer: 154's finish completes on option 1 only (0 and 2 nothing)", "|Mission.Complete()|",
              S4Options(S1Csid(d, 0, S1Fin, S4West, 154), id, 0, 1, 2));
    }
}
