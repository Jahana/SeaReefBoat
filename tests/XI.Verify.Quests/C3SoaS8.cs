// XI.Verify.Quests -- quest rework C3 S8 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// SoA): Seekers of Adoulin 5-2-0 to 5-5-1 (eleven missions, the log's last) on C#, one fake check per arm no packet
// shows, as the Lua files had them: each mission's key, LegacyPath and reward; each section check on the current
// mission; each reply on the reads it branches on (its kind printed); each update and finish on its option, on
// complete's answer and on the vars, bits and key items it reads; each afterZoneIn on every part of its condition;
// the four finishes no script starts (Cirdas Caverns [U]'s and Yorcia Weald [U]'s 1000, Ra'Kaznar Turris' 32001 in
// Reckoning and Abomination) whole; The Light Within's rewardItems[option] on every side. Every handler is looked up
// null-safe (S5Npc, S5Find): a mutant that moves one prints a [FAIL], never a throw.
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC3SoaS8()
    {
        System.Console.WriteLine("\n== c3 S8: SoA 5-2-0 to 5-5-1 on C# ==");
        RunC3S8Yggdrasil();
        RunC3S8Returning();
        RunC3S8TurrisKey();
        RunC3S8Teodor();
        RunC3S8Guardian();
        RunC3S8Watery();
        RunC3S8Blood();
        RunC3S8Reckoning();
        RunC3S8Abomination();
        RunC3S8Undying();
        RunC3S8Within();
    }

    static readonly ushort S8Cirdas = QC.Zone.CirdasCaverns, S8CirdasU = QC.Zone.CirdasCavernsU;
    static readonly ushort S8Yorcia = QC.Zone.YorciaWeald, S8YorciaU = QC.Zone.YorciaWealdU;
    static readonly ushort S8Turris = QC.Zone.RakaznarTurris, S8Inner = QC.Zone.RakaznarInnerCourt;
    static readonly ushort S8Ceizak = QC.Zone.CeizakBattlegrounds, S8RalaU = QC.Zone.RalaWaterwaysU;
    static readonly QuestHandlerKind S8After = QuestHandlerKind.OnAfterZoneIn;

    // a fake on the mission at day 8000: its Status and Timer vars, the option, the key items held
    static S5Fake S8F(int id, int status = 0, int timer = 0, int option = 0, params int[] keyItems)
    {
        var f = S5F(id, option);
        S2Var(f, id, "Status", status);
        S2Var(f, id, "Timer", timer);
        foreach (int k in keyItems) f.KeyItems[k] = true;
        return f;
    }

    // a reply handler's reply and its calls ("<reply>/<calls>"), or "no handler"
    static string S8Both(QuestHandlerDecl h, QuestContextFake f) => h == null ? "no handler" : S2Both(h, f);

    // a finish run on each option, complete answering true then false ("<true>|<false>" per option, joined by "|")
    static string S8Finishes(QuestHandlerDecl fin, int id, params int[] options) =>
        fin == null ? "no handler" : string.Join("|", options.Select(o => S5Finish(fin, id, o)));

    static MissionScriptDefinition S8Header(string label, MissionScript m, string key, string path, string reward)
    {
        var d = m.Compile();
        var r = d.Reward;
        string kis = r.KeyItems == null ? "" : string.Join(";", r.KeyItems);
        Check($"c3 S8 {label}: clean, its key and LegacyPath, the reward " +
              "(bayld/exp/key item/key items/title/next log/next mission)",
              $"|{key}|{path}|{reward}",
              $"{string.Join(" | ", QuestScriptValidator.Validate(d))}|{m.Key}|{m.LegacyPath}|{r.Bayld}/{r.Exp}/" +
              $"{r.KeyItem}/{kis}/{r.Title}/{r.NextLog}/{r.NextMission}");
        return d;
    }

    static void S8CurrentOnly(string label, MissionScriptDefinition d, int id)
    {
        Check($"c3 S8 {label}: the section holds while current only (not with SoA mission id - 1 or id + 1 current)",
              "True False False", $"{S1Match(d, 0, S2F(id))} {S1Match(d, 0, S2F(id, id - 1))} " +
                                  $"{S1Match(d, 0, S2F(id, id + 1))}");
    }

    const string S8Levil5 = "Event(40,256,0,5,0,0,0,0,4)";

    static void RunC3S8Yggdrasil()
    {
        int id = QC.Mission.Soa.YggdrasilBeckons, next = QC.Mission.Soa.ReturningToTheTrees;
        int sky = QC.KeyItem.SkyBluePome, sun = QC.KeyItem.SunYellowPome;
        int ash = QC.KeyItem.AshrakksBloodSigil, dho = QC.KeyItem.DhokmaksBloodSigil;
        var d = S8Header("yggdrasil", new QC.Missions.Soa.YggdrasilBeckons(), QC.MissionKey.Soa.YggdrasilBeckons,
                         "scripts/missions/soa/5_2_0_Yggdrasil_Beckons", $"/////SoA/{next}");
        S8CurrentOnly("yggdrasil", d, id);
        Check("c3 S8 yggdrasil: Levil an event 40 (256, 0, 256)", "Event(40,256,0,256)", S6Levil(d, S5F(id)));
        var cflux = S5Npc(d, S8Cirdas, QC.Npc.CirdasCaverns.WaveringFlux);
        var yflux = S5Npc(d, S8Yorcia, QC.Npc.YorciaWeald.WaveringFlux);
        const string ev34 = "ProgressEvent(34,270,0,20,100,0,0,0,0)";
        const string ev3 = "ProgressEvent(3,263,0,200,100,379558,1978,544958,0)";
        Check("c3 S8 yggdrasil: Cirdas Caverns' Wavering Flux a progressEvent 34 while bit 2 of Status is unset (0, " +
              "3, 8, 11), else nothing (4, 7, 15)",
              $"{ev34}|{ev34}|{ev34}|{ev34}|null|null|null",
              string.Join("|", new[] { 0, 3, 8, 11, 4, 7, 15 }.Select(s => S6Reply(cflux, S8F(id, s)))));
        Check("c3 S8 yggdrasil: Yorcia Weald's Wavering Flux a progressEvent 3 while bit 0 of Status is unset (0, 2, " +
              "12), else nothing (1, 3, 15)",
              $"{ev3}|{ev3}|{ev3}|null|null|null",
              string.Join("|", new[] { 0, 2, 12, 1, 3, 15 }.Select(s => S6Reply(yflux, S8F(id, s)))));
        var cz = S5Find(d, S1Zone, S8Cirdas);
        Check("c3 S8 yggdrasil: the Cirdas Caverns zone-in an event 36 once bit 3 is set and Dhokmak's Blood Sigil " +
              "is lacking (8, 15; Ashrakk's held or not), else nothing (bit 3 unset: 0, 7; the sigil held: 8, 15)",
              "Event(36)|Event(36)|Event(36)|null|null|null|null",
              $"{S6Reply(cz, S8F(id, 8))}|{S6Reply(cz, S8F(id, 15))}|{S6Reply(cz, S8F(id, 8, keyItems: ash))}|" +
              $"{S6Reply(cz, S8F(id, 0))}|{S6Reply(cz, S8F(id, 7))}|{S6Reply(cz, S8F(id, 8, keyItems: dho))}|" +
              $"{S6Reply(cz, S8F(id, 15, keyItems: dho))}");
        var yz = S5Find(d, S1Zone, S8Yorcia);
        Check("c3 S8 yggdrasil: the Yorcia Weald zone-in an event 4 once bit 1 is set and Ashrakk's Blood Sigil is " +
              "lacking (2, 15; Dhokmak's held or not), else nothing (bit 1 unset: 0, 13; the sigil held: 2, 15)",
              "Event(4)|Event(4)|Event(4)|null|null|null|null",
              $"{S6Reply(yz, S8F(id, 2))}|{S6Reply(yz, S8F(id, 15))}|{S6Reply(yz, S8F(id, 2, keyItems: dho))}|" +
              $"{S6Reply(yz, S8F(id, 0))}|{S6Reply(yz, S8F(id, 13))}|{S6Reply(yz, S8F(id, 2, keyItems: ash))}|" +
              $"{S6Reply(yz, S8F(id, 15, keyItems: ash))}");
        Check("c3 S8 yggdrasil: 34's finish sets bit 2, 3's sets bit 0 (options 0 and 1)",
              "Mission.SetVarBit(Status,2)|Mission.SetVarBit(Status,2)||" +
              "Mission.SetVarBit(Status,0)|Mission.SetVarBit(Status,0)",
              S6Options(S5Find(d, S1Fin, S8Cirdas, 34), id, 0, 1) + "||" +
              S6Options(S5Find(d, S1Fin, S8Yorcia, 3), id, 0, 1));
        string Fin(ushort zone, int csid, int option, params int[] held) =>
            S6Run(S5Find(d, S1Fin, zone, csid), S8F(id, option: option, keyItems: held));
        Check("c3 S8 yggdrasil: 36's finish gives Dhokmak's Blood Sigil, then completes when Ashrakk's is held (else " +
              "not); 4's gives Ashrakk's, then completes when Dhokmak's is held (options 0 and 1)",
              $"Player.GiveKeyItem({dho}),Mission.Complete()|Player.GiveKeyItem({dho}),Mission.Complete()|" +
              $"Player.GiveKeyItem({dho})|Player.GiveKeyItem({dho})||" +
              $"Player.GiveKeyItem({ash}),Mission.Complete()|Player.GiveKeyItem({ash}),Mission.Complete()|" +
              $"Player.GiveKeyItem({ash})|Player.GiveKeyItem({ash})",
              $"{Fin(S8Cirdas, 36, 0, ash)}|{Fin(S8Cirdas, 36, 1, ash)}|{Fin(S8Cirdas, 36, 0)}|" +
              $"{Fin(S8Cirdas, 36, 1, sky, sun)}||{Fin(S8Yorcia, 4, 0, dho)}|{Fin(S8Yorcia, 4, 1, dho)}|" +
              $"{Fin(S8Yorcia, 4, 0)}|{Fin(S8Yorcia, 4, 1, sky, sun)}");
        Check("c3 S8 yggdrasil: the two 1000 finishes: Cirdas Caverns [U]'s sets bit 3, then sets the char in Cirdas " +
              "Caverns (300, 29.998, -79, rotation 64); Yorcia Weald [U]'s sets bit 1, then sets the char in Yorcia " +
              "Weald (34, 1.124, 372, rotation 0) (options 0 and 1)",
              $"Mission.SetVarBit(Status,3),Player.SetPos(300,29.998,-79,64,{S8Cirdas})|" +
              $"Mission.SetVarBit(Status,3),Player.SetPos(300,29.998,-79,64,{S8Cirdas})||" +
              $"Mission.SetVarBit(Status,1),Player.SetPos(34,1.124,372,0,{S8Yorcia})|" +
              $"Mission.SetVarBit(Status,1),Player.SetPos(34,1.124,372,0,{S8Yorcia})",
              S6Options(S5Find(d, S1Fin, S8CirdasU, 1000), id, 0, 1) + "||" +
              S6Options(S5Find(d, S1Fin, S8YorciaU, 1000), id, 0, 1));
        var stump = S5Npc(d, S6Leaf, QC.Npc.Leafallia.AgedStump);
        string Stump(params int[] held) => S8Both(stump, S8F(id, keyItems: held));
        Check("c3 S8 yggdrasil: the Aged Stump gives the Sky-Blue Pome unless it or Ashrakk's Blood Sigil is held, " +
              "then the Sun-Yellow Pome unless it or Dhokmak's is held, and answers noAction (none held; the sky " +
              "pome; Ashrakk's; the sun pome; Dhokmak's; the two sigils; all four)",
              $"NoAction()/Player.GiveKeyItem({sky}),Player.GiveKeyItem({sun})|" +
              $"NoAction()/Player.GiveKeyItem({sun})|NoAction()/Player.GiveKeyItem({sun})|" +
              $"NoAction()/Player.GiveKeyItem({sky})|NoAction()/Player.GiveKeyItem({sky})|NoAction()/|NoAction()/",
              $"{Stump()}|{Stump(sky)}|{Stump(ash)}|{Stump(sun)}|{Stump(dho)}|{Stump(ash, dho)}|" +
              $"{Stump(sky, sun, ash, dho)}");
    }

    static void RunC3S8Returning()
    {
        int id = QC.Mission.Soa.ReturningToTheTrees, next = QC.Mission.Soa.TheKeyToTheTurris;
        var d = S8Header("returning", new QC.Missions.Soa.ReturningToTheTrees(),
                         QC.MissionKey.Soa.ReturningToTheTrees, "scripts/missions/soa/5_2_1_Returning_to_the_Trees",
                         $"/////SoA/{next}");
        S8CurrentOnly("returning", d, id);
        Check("c3 S8 returning: Levil an event 40 (256, 0, 5, 0, 0, 0, 0, 4)", S8Levil5, S6Levil(d, S5F(id)));
        var lz = S5Find(d, S1Zone, S6Leaf);
        Check("c3 S8 returning: the Leafallia zone-in an event 11 on every zone-in (Status 0, 1)",
              "Event(11)|Event(11)", $"{S6Reply(lz, S8F(id))}|{S6Reply(lz, S8F(id, 1))}");
        Check("c3 S8 returning: 11's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S8Finishes(S5Find(d, S1Fin, S6Leaf, 11), id, 0, 1));
    }

    static void RunC3S8TurrisKey()
    {
        int id = QC.Mission.Soa.TheKeyToTheTurris, next = QC.Mission.Soa.TeodorsSummons;
        var d = S8Header("turriskey", new QC.Missions.Soa.TheKeyToTheTurris(), QC.MissionKey.Soa.TheKeyToTheTurris,
                         "scripts/missions/soa/5_2_2_The_Key_to_the_Turris", $"/////SoA/{next}");
        S8CurrentOnly("turriskey", d, id);
        Check("c3 S8 turriskey: Levil an event 40 (256, 0, 5, 0, 0, 0, 0, 4); the Ominous Postern a progressEvent 1 " +
              "(0, 3530831, 2964, 627, 277, 1, 0, 0)",
              $"{S8Levil5}|ProgressEvent(1,0,3530831,2964,627,277,1,0,0)",
              $"{S6Levil(d, S5F(id))}|" +
              $"{S6Reply(S5Npc(d, S8Turris, QC.Npc.RakaznarTurris.OminousPostern), S5F(id))}");
        Check("c3 S8 turriskey: 1's finish sets Status 1, then sets the char in Kamihr Drifts (-277.5, 19.999, 59.9, " +
              "rotation 0) (options 0 and 1)",
              $"Mission.SetVar(Status,1),Player.SetPos(-277.5,19.999,59.9,0,{S6Kamihr})|" +
              $"Mission.SetVar(Status,1),Player.SetPos(-277.5,19.999,59.9,0,{S6Kamihr})",
              S6Options(S5Find(d, S1Fin, S8Turris, 1), id, 0, 1));
        var kz = S5Find(d, S1Zone, S6Kamihr);
        Check("c3 S8 turriskey: the Kamihr Drifts zone-in an event 58 at Status 1 only (0, 2 nothing)",
              "null|Event(58)|null", string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(kz, S8F(id, s)))));
        Check("c3 S8 turriskey: 58's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S8Finishes(S5Find(d, S1Fin, S6Kamihr, 58), id, 0, 1));
    }

    static void RunC3S8Teodor()
    {
        int id = QC.Mission.Soa.TeodorsSummons, next = QC.Mission.Soa.TheSeventhGuardian;
        var d = S8Header("teodor", new QC.Missions.Soa.TeodorsSummons(), QC.MissionKey.Soa.TeodorsSummons,
                         "scripts/missions/soa/5_3_0_Teodors_Summons",
                         $"//{QC.KeyItem.AshRunicBoard}///SoA/{next}");
        S8CurrentOnly("teodor", d, id);
        Check("c3 S8 teodor: Levil an event 40 (256, 0, 5, 0, 0, 0, 0, 4); the Alpine Trail a progressEvent 61 (267, " +
              "0, 0, 0, 144546, MAX_UINT32 - 1728 as a signed int, 635049, 0)",
              $"{S8Levil5}|ProgressEvent(61,267,0,0,0,144546,-1729,635049,0)",
              $"{S6Levil(d, S5F(id))}|{S6Reply(S5Npc(d, S6Kamihr, QC.Npc.KamihrDrifts.AlpineTrail), S5F(id))}");
        Check("c3 S8 teodor: 61's finish on option 1 sets Status 1, then sets the char in Mount Kamihr (306.42, " +
              "-0.051, -24.974, rotation 199); on 0 and 2 nothing",
              $"|Mission.SetVar(Status,1),Player.SetPos(306.42,-0.051,-24.974,199,{S6Mount})|",
              S6Options(S5Find(d, S1Fin, S6Kamihr, 61), id, 0, 1, 2));
        var mz = S5Find(d, S1Zone, S6Mount);
        Check("c3 S8 teodor: the Mount Kamihr zone-in an event 7 at Status 1 only (0, 2 nothing)",
              "null|Event(7)|null", string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(mz, S8F(id, s)))));
        Check("c3 S8 teodor: 7's update on option 1 sends updateEvent(10, 23, 1756, 0, 0, 1, 0, 0); on 0 and 2 nothing",
              "|Player.UpdateEvent(10,23,1756,0,0,1,0,0)|", S6Updates(S5Find(d, S1Upd, S6Mount, 7), id, 7, 0, 1, 2));
        string pos = $"Player.SetPos(-8.495,0.454,487.467,12,{S6Kamihr})";
        Check("c3 S8 teodor: 7's finish completes, then sets the char in Kamihr Drifts (-8.495, 0.454, 487.467, " +
              "rotation 12) whatever complete answers (options 0 and 1)",
              $"Mission.Complete(),{pos}|Mission.Complete(),{pos}|Mission.Complete(),{pos}|Mission.Complete(),{pos}",
              S8Finishes(S5Find(d, S1Fin, S6Mount, 7), id, 0, 1));
    }

    static void RunC3S8Guardian()
    {
        int id = QC.Mission.Soa.TheSeventhGuardian, next = QC.Mission.Soa.WateryGrave;
        var d = S8Header("guardian", new QC.Missions.Soa.TheSeventhGuardian(), QC.MissionKey.Soa.TheSeventhGuardian,
                         "scripts/missions/soa/5_3_1_The_Seventh_Guardian", $"/////SoA/{next}");
        S8CurrentOnly("guardian", d, id);
        Check("c3 S8 guardian: Levil an event 40 (256, 0, 5, 0, 0, 0, 0, 4); Yeggha Dolashi a progressEvent 374 " +
              "(258, 3642015, 1756, 0, MAX_UINT32 - 133696 and MAX_UINT32 - 796 as signed ints, 433102, 8)",
              $"{S8Levil5}|ProgressEvent(374,258,3642015,1756,0,-133697,-797,433102,8)",
              $"{S6Levil(d, S5F(id))}|{S6Reply(S5Npc(d, S6Rala, QC.Npc.RalaWaterways.YegghaDolashi), S5F(id))}");
        Check("c3 S8 guardian: 374's update on option 1 sends updateEvent(1, 0, 1756, 0, MAX_UINT32 - 796, 433102, " +
              "8); on 0 and 2 nothing",
              "|Player.UpdateEvent(1,0,1756,0,-797,433102,8)|",
              S6Updates(S5Find(d, S1Upd, S6Rala, 374), id, 374, 0, 1, 2));
        Check("c3 S8 guardian: 374's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S8Finishes(S5Find(d, S1Fin, S6Rala, 374), id, 0, 1));
    }

    static void RunC3S8Watery()
    {
        int id = QC.Mission.Soa.WateryGrave, next = QC.Mission.Soa.BloodForBlood;
        int board = QC.KeyItem.AshRunicBoard, blank = QC.KeyItem.BlankAshRunicBoard;
        var d = S8Header("watery", new QC.Missions.Soa.WateryGrave(), QC.MissionKey.Soa.WateryGrave,
                         "scripts/missions/soa/5_3_2_Watery_Grave", $"/////SoA/{next}");
        S8CurrentOnly("watery", d, id);
        var rz = S5Find(d, S1Zone, S6Rala);
        Check("c3 S8 watery: the Rala Waterways zone-in an event 375 at Status 1 only (0, 2 nothing)",
              "null|Event(375)|null", string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(rz, S8F(id, s)))));
        var after = S5Find(d, S8After, S6Rala);
        string give = $"null/Player.DelKeyItem({blank}),Player.GiveKeyItem({board})";
        Check("c3 S8 watery: the Rala Waterways afterZoneIn takes the blank board and gives the Ash Runic Board " +
              "while the board is lacking, Status is 0 and the Timer is at most the day (0, 7999, 8000 at day " +
              "8000), else nothing (the board held; Status 1; Status 2; the Timer 8001)",
              $"{give}|{give}|{give}|null/|null/|null/|null/",
              $"{S8Both(after, S8F(id))}|{S8Both(after, S8F(id, timer: 7999))}|" +
              $"{S8Both(after, S8F(id, timer: 8000))}|{S8Both(after, S8F(id, keyItems: board))}|" +
              $"{S8Both(after, S8F(id, 1))}|{S8Both(after, S8F(id, 2))}|{S8Both(after, S8F(id, timer: 8001))}");
        string won = $"Mission.Complete(),Player.DelKeyItem({blank}),Text.Special({S6Rala}:KEYITEM_LOST,{blank})," +
                     $"Player.GiveKeyItem({QC.KeyItem.AgedUndyingNaakualCrest})," +
                     $"Player.GiveKeyItem({QC.KeyItem.TeodorsBloodSigil})," +
                     $"Text.Special({S6Rala}:THREE_BLOOD_SIGILS_PULSE)," +
                     $"Player.GiveKeyItem({QC.KeyItem.CrystallizedPsyche})";
        Check("c3 S8 watery: 375's finish completes and, complete true, takes the blank board (KEYITEM_LOST), gives " +
              "the crest and Teodor's sigil, sends THREE_BLOOD_SIGILS_PULSE and gives the psyche; complete false: " +
              "nothing after it (options 0 and 1)",
              $"{won}|Mission.Complete()|{won}|Mission.Complete()",
              S8Finishes(S5Find(d, S1Fin, S6Rala, 375), id, 0, 1));
        Check("c3 S8 watery: Rala Waterways [U]'s 1000 finish sets Status 1, then sets the char in Rala Waterways " +
              "(256, -5.768, 60, rotation 128) (options 0 and 1)",
              $"Mission.SetVar(Status,1),Player.SetPos(256,-5.768,60,128,{S6Rala})|" +
              $"Mission.SetVar(Status,1),Player.SetPos(256,-5.768,60,128,{S6Rala})",
              S6Options(S5Find(d, S1Fin, S8RalaU, 1000), id, 0, 1));
    }

    static void RunC3S8Blood()
    {
        int id = QC.Mission.Soa.BloodForBlood, next = QC.Mission.Soa.Reckoning;
        var d = S8Header("blood", new QC.Missions.Soa.BloodForBlood(), QC.MissionKey.Soa.BloodForBlood,
                         "scripts/missions/soa/5_3_3_Blood_for_Blood", $"/////SoA/{next}");
        S8CurrentOnly("blood", d, id);
        Check("c3 S8 blood: the Ominous Postern a progressEvent 2 (277, 3823678, 1756, 0, 277, 1, 0, 0)",
              "ProgressEvent(2,277,3823678,1756,0,277,1,0,0)",
              S6Reply(S5Npc(d, S8Turris, QC.Npc.RakaznarTurris.OminousPostern), S5F(id)));
        Check("c3 S8 blood: 2's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S8Finishes(S5Find(d, S1Fin, S8Turris, 2), id, 0, 1));
    }

    // Reckoning's and Abomination's 32001 finish (Status 1, the set-down in Ra'Kaznar Turris) and the Inner Court
    // afterZoneIn (the psyche given while lacking at Status 0)
    static void S8TurrisShared(string label, MissionScriptDefinition d, int id, int psyche)
    {
        Check($"c3 S8 {label}: 32001's finish (Ra'Kaznar Turris) sets Status 1, then sets the char in Ra'Kaznar " +
              "Turris (132.2, 39.75, 20, rotation 0) (options 0 and 1)",
              $"Mission.SetVar(Status,1),Player.SetPos(132.2,39.75,20,0,{S8Turris})|" +
              $"Mission.SetVar(Status,1),Player.SetPos(132.2,39.75,20,0,{S8Turris})",
              S6Options(S5Find(d, S1Fin, S8Turris, 32001), id, 0, 1));
        var after = S5Find(d, S8After, S8Inner);
        Check($"c3 S8 {label}: the Ra'Kaznar Inner Court afterZoneIn gives the psyche ({psyche}) while it is lacking " +
              "at Status 0, else nothing (held; Status 1; Status 2)",
              $"null/Player.GiveKeyItem({psyche})|null/|null/|null/",
              $"{S8Both(after, S8F(id))}|{S8Both(after, S8F(id, keyItems: psyche))}|" +
              $"{S8Both(after, S8F(id, 1))}|{S8Both(after, S8F(id, 2))}");
    }

    static void RunC3S8Reckoning()
    {
        int id = QC.Mission.Soa.Reckoning, next = QC.Mission.Soa.Abomination;
        var d = S8Header("reckoning", new QC.Missions.Soa.Reckoning(), QC.MissionKey.Soa.Reckoning,
                         "scripts/missions/soa/5_4_0_Reckoning",
                         $"//{QC.KeyItem.AwakenedCrystallizedPsyche}///SoA/{next}");
        S8CurrentOnly("reckoning", d, id);
        var tz = S5Find(d, S1Zone, S8Turris);
        Check("c3 S8 reckoning: the Ra'Kaznar Turris zone-in an event 3 at Status 1 only (0, 2 nothing)",
              "null|Event(3)|null", string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(tz, S8F(id, s)))));
        Check("c3 S8 reckoning: 3's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S8Finishes(S5Find(d, S1Fin, S8Turris, 3), id, 0, 1));
        S8TurrisShared("reckoning", d, id, QC.KeyItem.CrystallizedPsyche);
    }

    static void RunC3S8Abomination()
    {
        int id = QC.Mission.Soa.Abomination, next = QC.Mission.Soa.UndyingLight;
        var d = S8Header("abomination", new QC.Missions.Soa.Abomination(), QC.MissionKey.Soa.Abomination,
                         "scripts/missions/soa/5_4_1_Abomination", $"/////SoA/{next}");
        S8CurrentOnly("abomination", d, id);
        var tz = S5Find(d, S1Zone, S8Turris);
        Check("c3 S8 abomination: the Ra'Kaznar Turris zone-in an event 4 at Status 1 only (0, 2 nothing)",
              "null|Event(4)|null", string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(tz, S8F(id, s)))));
        Check("c3 S8 abomination: 4's finish sets Status 2, then sends the char to Ceizak Battlegrounds (273.43, " +
              "0.071, -233.61, rotation 168) (options 0 and 1)",
              $"Mission.SetVar(Status,2),Player.SetPos(273.43,0.071,-233.61,168,{S8Ceizak})|" +
              $"Mission.SetVar(Status,2),Player.SetPos(273.43,0.071,-233.61,168,{S8Ceizak})",
              S6Options(S5Find(d, S1Fin, S8Turris, 4), id, 0, 1));
        var cz = S5Find(d, S1Zone, S8Ceizak);
        Check("c3 S8 abomination: the Ceizak Battlegrounds zone-in an event 29 at Status 2 only (0, 1, 3 nothing)",
              "null|null|Event(29)|null",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => S6Reply(cz, S8F(id, s)))));
        Check("c3 S8 abomination: 29's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S8Finishes(S5Find(d, S1Fin, S8Ceizak, 29), id, 0, 1));
        S8TurrisShared("abomination", d, id, QC.KeyItem.AwakenedCrystallizedPsyche);
    }

    static void RunC3S8Undying()
    {
        int id = QC.Mission.Soa.UndyingLight, next = QC.Mission.Soa.TheLightWithin;
        var d = S8Header("undying", new QC.Missions.Soa.UndyingLight(), QC.MissionKey.Soa.UndyingLight,
                         "scripts/missions/soa/5_5_0_Undying_Light", $"/////SoA/{next}");
        S8CurrentOnly("undying", d, id);
        var wz = S5Find(d, S1Zone, S6West);
        string WZ(int prev, int status)
        {
            var f = S8F(id, status);
            f.PrevZone = prev;
            return S6Reply(wz, f);
        }
        Check("c3 S8 undying: the Western Adoulin zone-in an event 182 coming from Ceizak Battlegrounds at Status 0 " +
              "only (from Eastern Adoulin, Rala Waterways or nowhere at 0; from Ceizak at 1 and 2: nothing)",
              "Event(182)|null|null|null|null|null",
              $"{WZ(S8Ceizak, 0)}|{WZ(S6East, 0)}|{WZ(S6Rala, 0)}|{WZ(0, 0)}|{WZ(S8Ceizak, 1)}|{WZ(S8Ceizak, 2)}");
        Check("c3 S8 undying: 182's update on option 1 sends updateEvent(5, 0, MAX_UINT32 - 1, 975, 4063, 1487, " +
              "1999, 4), on 9 updateEvent(0, 0, 1, 0, 0, 0, 1107628388, 4); on 0, 2 and 10 nothing",
              "|Player.UpdateEvent(5,0,-2,975,4063,1487,1999,4)||Player.UpdateEvent(0,0,1,0,0,0,1107628388,4)|",
              S6Updates(S5Find(d, S1Upd, S6West, 182), id, 182, 0, 1, 2, 9, 10));
        Check("c3 S8 undying: 182's finish sets Status 1 (options 0 and 1)",
              "Mission.SetVar(Status,1)|Mission.SetVar(Status,1)",
              S6Options(S5Find(d, S1Fin, S6West, 182), id, 0, 1));
        const string ev1547 = "ProgressEvent(1547,0,23,2964,0,33554431,138785268,3967,0)";
        Check("c3 S8 undying: Ploh Trishbahk a progressEvent 1547 at Status 1 only (0, 2 nothing)",
              $"null|{ev1547}|null", string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Ploh(d, S8F(id, s)))));
        var ez = S5Find(d, S1Zone, S6East);
        Check("c3 S8 undying: the Eastern Adoulin zone-in an event 1549 at Status 2 only (0, 1, 3 nothing)",
              "null|null|Event(1549)|null",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => S6Reply(ez, S8F(id, s)))));
        Check("c3 S8 undying: 1547's finish sets Status 2, then sets the char in Eastern Adoulin (91.751, -40, " +
              "-63.998, rotation 127) (options 0 and 1)",
              $"Mission.SetVar(Status,2),Player.SetPos(91.751,-40,-63.998,127,{S6East})|" +
              $"Mission.SetVar(Status,2),Player.SetPos(91.751,-40,-63.998,127,{S6East})",
              S6Options(S5Find(d, S1Fin, S6East, 1547), id, 0, 1));
        int within = QC.Mission.Soa.TheLightWithin;
        string set = $"Mission.Complete(),Player.SetMissionVar({S1Log},{within},Timer,8001)," +
                     $"Player.SetMissionVar({S1Log},{within},Status,1)";
        Check("c3 S8 undying: 1549's finish completes and, complete true, sets The Light Within's Timer to the next " +
              "day (8001 at day 8000), then its Status to 1; complete false: nothing after it (options 0 and 1)",
              $"{set}|Mission.Complete()|{set}|Mission.Complete()",
              S8Finishes(S5Find(d, S1Fin, S6East, 1549), id, 0, 1));
    }

    static void RunC3S8Within()
    {
        int id = QC.Mission.Soa.TheLightWithin;
        int ribbon = QC.KeyItem.PristineHairRibbon;
        var d = S8Header("within", new QC.Missions.Soa.TheLightWithin(), QC.MissionKey.Soa.TheLightWithin,
                         "scripts/missions/soa/5_5_1_The_Light_Within", "//////0");
        S8CurrentOnly("within", d, id);
        var cz = S5Find(d, S1Zone, S8Ceizak);
        Check("c3 S8 within: the Ceizak Battlegrounds zone-in an event 30 at Status 1 once the Timer is at most the " +
              "day (0, 7999, 8000 at day 8000), else nothing (the Timer 8001; Status 0, 2, 3 with the Timer come)",
              "Event(30)|Event(30)|Event(30)|null|null|null|null",
              $"{S6Reply(cz, S8F(id, 1))}|{S6Reply(cz, S8F(id, 1, 7999))}|{S6Reply(cz, S8F(id, 1, 8000))}|" +
              $"{S6Reply(cz, S8F(id, 1, 8001))}|{S6Reply(cz, S8F(id, 0, 8000))}|{S6Reply(cz, S8F(id, 2, 8000))}|" +
              $"{S6Reply(cz, S8F(id, 3, 8000))}");
        Check("c3 S8 within: 30's update on option 2 sends updateEvent(10, 0, 100, 100, MAX_UINT32 - 68382, 80, " +
              "629273, 0), on 9 updateEvent(0, 300, 200, 100, 65955, 80, 629609, 0); on 0, 1, 3 and 10 nothing",
              "||Player.UpdateEvent(10,0,100,100,-68383,80,629273,0)||" +
              "Player.UpdateEvent(0,300,200,100,65955,80,629609,0)|",
              S6Updates(S5Find(d, S1Upd, S8Ceizak, 30), id, 30, 0, 1, 2, 3, 9, 10));
        string fin30 = $"Mission.SetVar(Status,2),Player.DelKeyItem({ribbon})," +
                       $"Text.Special({S8Ceizak}:KEYITEM_LOST,{ribbon})," +
                       $"Player.GiveKeyItem({QC.KeyItem.ArcielasSkirt})," +
                       $"Player.SetPos(5.54,0.42,-6.55,162,{S6Leaf})";
        Check("c3 S8 within: 30's finish sets Status 2, takes the ribbon, sends KEYITEM_LOST with it, gives " +
              "Arciela's Skirt and sets the char in Leafallia (5.54, 0.42, -6.55, rotation 162) (options 0 and 1)",
              $"{fin30}|{fin30}", S6Options(S5Find(d, S1Fin, S8Ceizak, 30), id, 0, 1));
        var lz = S5Find(d, S1Zone, S6Leaf);
        Check("c3 S8 within: the Leafallia zone-in an event 13 at Status 2 only (1, 3 nothing)",
              "null|Event(13)|null", string.Join("|", new[] { 1, 2, 3 }.Select(s => S6Reply(lz, S8F(id, s)))));
        Check("c3 S8 within: 13's update on option 0 sends updateEvent(281, 3899944, 1, 0, 6815078, 4654893, 4095, " +
              "393328); on 1 nothing",
              "Player.UpdateEvent(281,3899944,1,0,6815078,4654893,4095,393328)|",
              S6Updates(S5Find(d, S1Upd, S6Leaf, 13), id, 13, 0, 1));
        Check("c3 S8 within: 13's finish sets Status 3, then sets the char in Ceizak Battlegrounds (427.93, 0.555, " +
              "178.2, rotation 192) (options 0 and 1)",
              $"Mission.SetVar(Status,3),Player.SetPos(427.93,0.555,178.2,192,{S8Ceizak})|" +
              $"Mission.SetVar(Status,3),Player.SetPos(427.93,0.555,178.2,192,{S8Ceizak})",
              S6Options(S5Find(d, S1Fin, S6Leaf, 13), id, 0, 1));
        string ev(int repeat) => $"ProgressEvent(1555,257,23,2964,0,{repeat},7719,4095,0)";
        Check("c3 S8 within: Ploh Trishbahk a progressEvent 1555 with Status - 2 at Status 3 or 4, else nothing (0, " +
              "1, 2, 5)",
              $"{ev(1)}|{ev(2)}|null|null|null|null",
              string.Join("|", new[] { 3, 4, 0, 1, 2, 5 }.Select(s => S6Ploh(d, S8F(id, s)))));
        string upd(int o) => $"Player.UpdateEvent({o},0,2,4000,1,0,0,4)";
        Check("c3 S8 within: 1555's update on an option from 1 to 12 sends updateEvent(option, 0, 2, 4000, 1, 0, 0, " +
              "4), on 13 updateEvent(14, 6, 0, 0, 1, 0, 4480, 12190), on 19 updateEvent(19, 23, 2964, 2, 2, 200, " +
              "2537, 8449); on 0, 14, 18 and 20 nothing",
              $"|{upd(1)}|{upd(2)}|{upd(11)}|{upd(12)}|Player.UpdateEvent(14,6,0,0,1,0,4480,12190)|||" +
              "Player.UpdateEvent(19,23,2964,2,2,200,2537,8449)|",
              S6Updates(S5Find(d, S1Upd, S6East, 1555), id, 1555, 0, 1, 2, 11, 12, 13, 14, 18, 19, 20));
        int[] rings =
        {
            QC.Item.AdoulinRing, QC.Item.WoltarisRing, QC.Item.WeatherspoonRing, QC.Item.JannistonRing,
            QC.Item.RenayeRing, QC.Item.GorneyRing, QC.Item.HavertonRing, QC.Item.KarieyhRing, QC.Item.VocaneRing,
            QC.Item.ThurandautRing, QC.Item.ShneddickRing, QC.Item.OrvailRing,
        };
        string Give(int option) =>
            $"Player.GiveItemList({rings[option - 1]} {QC.Item.CouncilorsGarb} {QC.Item.CouncilorsCuffs})";
        var fin = S5Find(d, S1Fin, S6East, 1555);
        string Fin(int option, bool gives)
        {
            var f = S8F(id, 4, option: option);
            f.GiveResult = gives;
            return S6Run(fin, f);
        }
        var opts = Enumerable.Range(1, 12).ToArray();
        Check("c3 S8 within: 1555's finish on an option from 1 to 12 gives rewardItems[option] (the Adoulin to the " +
              "Orvail Ring, in the Lua's order), the Councilor's Garb and the Councilor's Cuffs in one giveItem of " +
              "bare ids, and on true sets Status 0",
              string.Join("|", opts.Select(o => $"{Give(o)},Mission.SetVar(Status,0)")),
              string.Join("|", opts.Select(o => Fin(o, true))));
        Check("c3 S8 within: 1555's finish when the give fails (options 1, 5, 12): nothing after it",
              $"{Give(1)}|{Give(5)}|{Give(12)}", $"{Fin(1, false)}|{Fin(5, false)}|{Fin(12, false)}");
        Check("c3 S8 within: 1555's finish on 19 sets Status 4; on 0, 13, 18 and 20 nothing",
              "Mission.SetVar(Status,4)||||",
              $"{Fin(19, true)}|{Fin(0, true)}|{Fin(13, true)}|{Fin(18, true)}|{Fin(20, true)}");
    }
}
