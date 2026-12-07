// XI.Verify.Quests -- quest rework C3 A3 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// Add-ons): A Moogle Kupo d'Etat 11-14 and the Throne Room's Smash! A Malevolent Menace, A Shantotto Ascension 1-3 and
// 5-8, on C#, one fake check per arm no packet shows, as the Lua files had them: each section check on its operands,
// each reply's kind and arguments, AMK 13's puzzles (the pip sets against helpers.lua, the trivia rolls, the stooges,
// the cohorts), the handlers no statement reaches (AMK 13's 507, ASA 2's 71, ASA 3's 44, ASA 5's trade past its
// tradeMatches and 241), the rewards and the battlefield's fields against the Lua files' text.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using MK = XI.QuestContent.Mission.Amk;
using MS = XI.QuestContent.Mission.Asa;
using AK = XI.QuestContent.Missions.Amk;
using AS = XI.QuestContent.Missions.Asa;
using KI = XI.QuestContent.KeyItem;
using IT = XI.QuestContent.Item;

internal static partial class Program
{
    internal static void RunC3AddonsA3()
    {
        Console.WriteLine("\n== c3 A3: AMK 11-14, Smash! A Malevolent Menace and ASA 1-3, 5-8 on C# ==");
        RunC3A3Headers();
        RunC3A3Jeuno();
        RunC3A3Challenge();
        RunC3A3Puzzles();
        RunC3A3Ascension();
        RunC3A3Curdles();
        RunC3A3Empire();
        RunC3A3Battlefield();
    }

    const int A3Amk = QC.MissionLog.Amk, A3Asa = QC.MissionLog.Asa;
    const QuestHandlerKind A3Trig = QuestHandlerKind.OnTrigger, A3Trade = QuestHandlerKind.OnTrade,
        A3Fin = QuestHandlerKind.OnEventFinish, A3Upd = QuestHandlerKind.OnEventUpdate,
        A3In = QuestHandlerKind.OnZoneIn;

    // a fake on one mission of the log (AMK or ASA): the log's current, the option, the csid
    static Fake A3Fake(bool asa, int id, int current, int option = 0, int csid = 0)
    {
        var f = new Fake
        {
            ThisMission = (asa ? MissionLog.ASA : MissionLog.AMK, id), Option = option, Csid = csid,
        };
        f.CurrentMissions[asa ? A3Asa : A3Amk] = current;
        return f;
    }

    // AMK 13's fake: current 12 by default, progress, key items
    static Fake A3C(int progress = 0, int current = MK.AChallengeYouCouldBeAWinner, int option = 0,
                    params int[] keyItems)
    {
        var f = A3Fake(false, MK.AChallengeYouCouldBeAWinner, current, option);
        if (progress != 0) f.MissionVars[$"{A3Amk}/{MK.AChallengeYouCouldBeAWinner}/progress"] = progress;
        foreach (int k in keyItems) f.KeyItems[k] = true;
        return f;
    }

    static Fake A3Npc(Fake f, int id, double x = 0, double y = 0, double z = 0)
    {
        f.Npc = new QuestNpcFake(id, f.Calls) { XPos = x, YPos = y, ZPos = z };
        return f;
    }

    // a handler's reply and the calls it made: "<reply>[<calls>]"
    static string A3Both(QuestHandlerDecl h, Fake f) => $"{A2Reply(h, f)}[{string.Join(",", f.Calls)}]";

    static string A3Match(MissionScriptDefinition d, int state, Fake f) => A2Match(d, state, f);

    static void RunC3A3Headers()
    {
        var all = new MissionScript[]
        {
            new AK.ReliefATriumphantReturn(), new AK.JoySummonedToAFabulousFete(),
            new AK.AChallengeYouCouldBeAWinner(), new AK.SmashAMalevolentMenace(),
            new AS.AShantottoAscension(), new AS.BurgeoningDread(), new AS.ThatWhichCurdlesBlood(),
            new AS.EnemyOfTheEmpireI(), new AS.EnemyOfTheEmpireIi(), new AS.SugarCoatedSubterfuge(),
            new AS.ShantottoInChains(),
        };
        string[] files =
        {
            "amk/11_Relief_A_Triumphant_Return", "amk/12_Joy_Summoned_to_a_Fabulous_Fete",
            "amk/13_A_Challenge_You_Could_Be_a_Winner", "amk/14_Smash_A_Malevolent_Menace",
            "asa/01_A_Shantotto_Ascension", "asa/02_Burgeoning_Dread", "asa/03_That_Which_Curdles_Blood",
            "asa/05_Enemy_Of_The_Empire_I", "asa/06_Enemy_Of_The_Empire_II", "asa/07_Sugar-Coated_Subterfuge",
            "asa/08_Shantotto_In_Chains",
        };
        Check("c3 A3: 11 missions: clean, each LegacyPath its Lua file's require name",
              string.Join(",", files.Select(f => $"|scripts/missions/{f}")),
              string.Join(",", all.Select(m => $"{string.Join(" | ", QuestScriptValidator.Validate(m.Compile()))}|" +
                  $"{m.LegacyPath}")));
        Check("c3 A3: the mission keys (each Lua file's constant) and logs",
              "RELIEF_A_TRIUMPHANT_RETURN/AMK,JOY_SUMMONED_TO_A_FABULOUS_FETE/AMK," +
              "A_CHALLENGE_YOU_COULD_BE_A_WINNER/AMK,SMASH_A_MALEVOLENT_MENACE/AMK,A_SHANTOTTO_ASCENSION/ASA," +
              "BURGEONING_DREAD/ASA,THAT_WHICH_CURDLES_BLOOD/ASA,ENEMY_OF_THE_EMPIRE_I/ASA," +
              "ENEMY_OF_THE_EMPIRE_II/ASA,SUGAR_COATED_SUBTERFUGE/ASA,SHANTOTTO_IN_CHAINS/ASA",
              string.Join(",", all.Select(m => $"{m.Compile().ConstName}/{m.Compile().Log}")));
        Check("c3 A3: the mission ids (AMK 10-13; ASA 0-2, 4-7)",
              "10,11,12,13|0,1,2,4,5,6,7",
              string.Join(",", MK.ReliefATriumphantReturn, MK.JoySummonedToAFabulousFete,
                  MK.AChallengeYouCouldBeAWinner, MK.SmashAMalevolentMenace) + "|" +
              string.Join(",", MS.AShantottoAscension, MS.BurgeoningDread, MS.ThatWhichCurdlesBlood,
                  MS.EnemyOfTheEmpireI, MS.EnemyOfTheEmpireIi, MS.SugarCoatedSubterfuge, MS.ShantottoInChains));
        // the rewards: the next mission (AMK 14's an empty table), ASA 3's six seals, ASA 5's Black Book
        Check("c3 A3: the rewards: AMK 11-13 the next AMK mission, AMK 14 none (an empty table); ASA 1, 2, 6-8 the " +
              "next ASA mission; ASA 3 the six Domina's seals and ASA 4; ASA 5 the Black Book and ASA 6; nothing else",
              "AMK/11/0/|AMK/12/0/|AMK/13/0/|/0/0/|ASA/1/0/|ASA/2/0/|" +
              $"ASA/3/1/{KI.DominasScarletSeal} {KI.DominasCeruleanSeal} {KI.DominasEmeraldSeal} " +
              $"{KI.DominasAmberSeal} {KI.DominasVioletSeal} {KI.DominasAzureSeal}|ASA/5/1/{KI.BlackBook}|" +
              "ASA/6/0/|ASA/7/0/|ASA/8/0/",
              string.Join("|", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.NextLog}/{r.NextMission}/" + new object[]
                  {
                      r.Item, r.KeyItem, r.Gil, r.Bayld, r.Exp, r.Title, r.RankPoints, r.Rank, r.Items, r.KeyItems,
                      r.ItemParams,
                  }.Count(x => x != null) + "/" +
                  (r.KeyItems != null ? string.Join(" ", r.KeyItems) : r.KeyItem?.ToString()))));
        // ASA 6-8: one section, the mission current, no handler
        Check("c3 A3 asa 6-8: one section each, the mission current, no handler",
              "1|True|0|False,1|True|0|False,1|True|0|False",
              string.Join(",", new MissionScript[]
              {
                  new AS.EnemyOfTheEmpireIi(), new AS.SugarCoatedSubterfuge(), new AS.ShantottoInChains(),
              }.Select((m, i) =>
              {
                  var d = m.Compile();
                  int id = MS.EnemyOfTheEmpireIi + i;
                  return $"{d.States.Count}|{A3Match(d, 0, A3Fake(true, id, id))}|{d.States[0].Handlers.Count}|" +
                         A3Match(d, 0, A3Fake(true, id, id + 1));
              })));
    }

    static void RunC3A3Jeuno()
    {
        ushort uj = QC.Zone.UpperJeuno, czb = QC.Zone.CastleZvahlBaileys;
        string door = QC.Npc.UpperJeuno.InconspicuousDoor;
        // AMK 11 and 14: the Inconspicuous Door
        foreach (var (m, id) in new (MissionScript, int)[]
                 {
                     (new AK.ReliefATriumphantReturn(), MK.ReliefATriumphantReturn),
                     (new AK.SmashAMalevolentMenace(), MK.SmashAMalevolentMenace),
                 })
        {
            var d = m.Compile();
            Check($"c3 A3 amk {id + 1}: one section, current only (another current fails): the door's 10185 " +
                  "(progressEvent) and its finish, nothing else",
                  $"1|True|False|False|{uj}:{door}|{uj}:#10185|2|ProgressEvent(10185)",
                  $"{d.States.Count}|{A3Match(d, 0, A3Fake(false, id, id))}|" +
                  $"{A3Match(d, 0, A3Fake(false, id, id - 1))}|{A3Match(d, 0, A3Fake(false, id, id + 1))}|" +
                  $"{A2Where(d, 0, A3Trig)}|{A2Where(d, 0, A3Fin)}|{d.States[0].Handlers.Count}|" +
                  A2Reply(C2MHandler(d, 0, A3Trig, uj, door), A3Fake(false, id, id)));
            Check($"c3 A3 amk {id + 1}: 10185's finish completes the mission on any option, whatever its answer",
                  "Mission.Complete()|Mission.Complete()|Mission.Complete()",
                  $"{N6Run(C2MHandler(d, 0, A3Fin, uj, id: 10185), A3Fake(false, id, id))}|" +
                  $"{N6Run(C2MHandler(d, 0, A3Fin, uj, id: 10185), A3Fake(false, id, id, 3))}|" +
                  N6Run(C2MHandler(d, 0, A3Fin, uj, id: 10185), A2Comp(A3Fake(false, id, id), false)));
        }

        // AMK 12: Castle Zvahl Baileys' zone-in
        var d12 = new AK.JoySummonedToAFabulousFete().Compile();
        int m12 = MK.JoySummonedToAFabulousFete;
        Fake F12(int prev)
        {
            var f = A3Fake(false, m12, m12);
            f.PrevZone = prev;
            return f;
        }
        Check("c3 A3 amk 12: one section, current only: the zone-in of Castle Zvahl Baileys 88 from any previous " +
              "zone " +
              "(Xarcabard, Castle Zvahl Keep, none); 88's finish completes on any option, whatever its answer",
              "1|True|False|88|88|88|Mission.Complete()|Mission.Complete()|Mission.Complete()|2",
              $"{d12.States.Count}|{A3Match(d12, 0, F12(0))}|{A3Match(d12, 0, A3Fake(false, m12, m12 + 1))}|" +
              string.Join("|", new[] { QC.Zone.Xarcabard, QC.Zone.CastleZvahlKeep, (ushort)0 }.Select(z =>
                  QuestContextFake.DescribeZoneIn(C2MHandler(d12, 0, A3In, czb).Reply(F12(z))))) + "|" +
              $"{N6Run(C2MHandler(d12, 0, A3Fin, czb, id: 88), F12(0))}|" +
              $"{N6Run(C2MHandler(d12, 0, A3Fin, czb, id: 88), A2Opt(F12(0), 2))}|" +
              $"{N6Run(C2MHandler(d12, 0, A3Fin, czb, id: 88), A2Comp(F12(0), false))}|" +
              d12.States[0].Handlers.Count);
    }

    static void RunC3A3Challenge()
    {
        var d = new AK.AChallengeYouCouldBeAWinner().Compile();
        int m = MK.AChallengeYouCouldBeAWinner;
        ushort czb = QC.Zone.CastleZvahlBaileys, bg = QC.Zone.BeaucedineGlacier, czk = QC.Zone.CastleZvahlKeep,
            tr = QC.Zone.ThroneRoom;
        string pillar = QC.Npc.CastleZvahlBaileys.ShadowyPillar, flame = QC.Npc.CastleZvahlBaileys.FlameofFate,
            ever = QC.Npc.BeaucedineGlacier.LonelyEvergreen, gren = QC.Npc.BeaucedineGlacier.GoblinGrenadier;
        int gauntlet = KI.GauntletChallengeKupon, mog = KI.PocketMogbomb, trivia = KI.TriviaChallengeKupon,
            festival = KI.FestivalSouvenirKupon, mega = KI.MegaBonanzaKupon, map = KI.MapOfTheNorthlandsArea;
        Fake Z(Fake f)
        {
            f.ZoningFlag = true;
            return f;
        }

        Check("c3 A3 amk 13: eight sections (1, 2-a, 2-b, 2-c, 3, 4, 5, 6)", "8", d.States.Count.ToString());
        // section 1: this mission or later, no Gauntlet Kupon
        Check("c3 A3 amk 13 part 1: AMK 13 or later (12, 13 match; 11 not), without the Gauntlet Kupon",
              "True|True|False|False",
              $"{A3Match(d, 0, A3C())}|{A3Match(d, 0, A3C(current: m + 1))}|{A3Match(d, 0, A3C(current: m - 1))}|" +
              A3Match(d, 0, A3C(keyItems: gauntlet)));
        Check("c3 A3 amk 13 part 1: the Shadowy Pillar 100 (3); 100's finish sets progress 1 from 0 only (on any " +
              "option)",
              "ProgressEvent(100,3)|Mission.SetVar(progress,1)|Mission.SetVar(progress,1)||",
              $"{A2Reply(C2MHandler(d, 0, A3Trig, czb, pillar), A3C())}|" +
              $"{N6Run(C2MHandler(d, 0, A3Fin, czb, id: 100), A3C())}|" +
              $"{N6Run(C2MHandler(d, 0, A3Fin, czb, id: 100), A3C(option: 2))}|" +
              $"{N6Run(C2MHandler(d, 0, A3Fin, czb, id: 100), A3C(1))}|" +
              N6Run(C2MHandler(d, 0, A3Fin, czb, id: 100), A3C(2)));
        // section 2-a
        Check("c3 A3 amk 13 part 2-a: AMK 13 or later, progress 1 or a later mission, no Mogbomb, no Trivia Kupon, " +
              "no need to zone; each part alone fails it",
              "True|True|False|False|False|False|False|False",
              string.Join("|", A3Match(d, 1, A3C(1)), A3Match(d, 1, A3C(0, m + 1)), A3Match(d, 1, A3C(0)),
                  A3Match(d, 1, A3C(1, m - 1)), A3Match(d, 1, A3C(1, keyItems: mog)),
                  A3Match(d, 1, A3C(1, keyItems: trivia)), A3Match(d, 1, Z(A3C(1))), A3Match(d, 1, A3C(2))));
        Check("c3 A3 amk 13 part 2-a: the Lonely Evergreen 504; 504's finish: progress 1 from 0, and option 1 the " +
              "need to zone (option 0 and 2 not)",
              "ProgressEvent(504)|Mission.SetVar(progress,1),Player.SetNeedToZone(True)|" +
              "Mission.SetVar(progress,1)|Player.SetNeedToZone(True)|",
              $"{A2Reply(C2MHandler(d, 1, A3Trig, bg, ever), A3C(1))}|" +
              $"{N6Run(C2MHandler(d, 1, A3Fin, bg, id: 504), A3C(0, m + 1, 1))}|" +
              $"{N6Run(C2MHandler(d, 1, A3Fin, bg, id: 504), A3C(0, m + 1, 0))}|" +
              $"{N6Run(C2MHandler(d, 1, A3Fin, bg, id: 504), A3C(1, option: 1))}|" +
              N6Run(C2MHandler(d, 1, A3Fin, bg, id: 504), A3C(1, option: 2)));
        // section 2-b
        Check("c3 A3 amk 13 part 2-b: AMK 13 or later, progress 1, no Mogbomb, no Trivia Kupon, the need to zone; " +
              "each part alone fails it",
              "True|True|False|False|False|False|False",
              string.Join("|", A3Match(d, 2, Z(A3C(1))), A3Match(d, 2, Z(A3C(1, m + 1))),
                  A3Match(d, 2, Z(A3C(1, m - 1))), A3Match(d, 2, Z(A3C(2))),
                  A3Match(d, 2, Z(A3C(1, keyItems: mog))), A3Match(d, 2, Z(A3C(1, keyItems: trivia))),
                  A3Match(d, 2, A3C(1))));
        Fake G(int pipSet = 0, int hints = 0, int weekday = 0, bool hasMap = true)
        {
            var f = Z(A3C(1));
            if (hasMap) f.KeyItems[map] = true;
            if (pipSet != 0) f.MissionLocalVars["[p1]pipSet"] = pipSet;
            if (hints != 0) f.MissionLocalVars["[p1]hintsUsed"] = hints;
            f.VanaWeekday = weekday;
            return f;
        }
        var grenB = C2MHandler(d, 2, A3Trig, bg, gren);
        Check("c3 A3 amk 13 part 2-b: the Evergreen 503; the Grenadier without the map 509 (an event), with it and " +
              "no " +
              "pip set 508 (the map), with pip set 8 (answer 7) and one hint on weekday 7: the day hint (7, 0: " +
              "tomorrow wraps at 8) then 507 (3, 7, the map, the Mogbomb, the map); weekday 2 hint (2, 3), pip set 1 " +
              "answer 0, no hints 507 (2, 0, ...)",
              $"ProgressEvent(503)|Event(509)[]|ProgressEvent(508,{map})[]|" +
              $"ProgressEvent(507,3,7,{map},{mog},{map})[Text.SpecialOrNil(111:GRENADIER_DAY_HINT,7,0)]|" +
              $"ProgressEvent(507,2,0,{map},{mog},{map})[Text.SpecialOrNil(111:GRENADIER_DAY_HINT,2,3)]",
              $"{A2Reply(C2MHandler(d, 2, A3Trig, bg, ever), Z(A3C(1)))}|{A3Both(grenB, G(hasMap: false))}|" +
              $"{A3Both(grenB, G())}|{A3Both(grenB, G(8, 1, 7))}|{A3Both(grenB, G(1, 0, 2))}");
        Check("c3 A3 amk 13 part 2-b: GRENADIER_DAY_HINT missing (as in Beaucedine Glacier's IDs.lua): the " +
              "Grenadier raises before its reply",
              "threw: bad argument #2 (number expected, got nil)",
              A2Reply(grenB, ((Func<Fake>)(() =>
              {
                  var f = G(8);
                  f.MissingTexts.Add("GRENADIER_DAY_HINT");
                  return f;
              }))()));
        Check("c3 A3 amk 13 part 2-b: 507's update (never played: waived) zeroes the six map markers",
              "Player.UpdateEvent(0,0,0,0,0,0)",
              N6Run(C2MHandler(d, 2, A3Upd, bg, id: 507), G(8)));
        string Fin507(int option, int hints = 1) =>
            N6Run(C2MHandler(d, 2, A3Fin, bg, id: 507), A2Opt(G(8, hints), option));
        Check("c3 A3 amk 13 part 2-b: 507's finish (never played: waived): options 1 and 2 count a hint; 3 resets " +
              "the pip set, the hints and the need to zone; 0, 4 and 8 nothing; 5 the Mogbomb and 300 s of Flee " +
              "(power 10000), 6 180 s, 7 no Flee",
              "Mission.SetLocalVar([p1]hintsUsed,2)|Mission.SetLocalVar([p1]hintsUsed,3)|" +
              "Mission.SetLocalVar([p1]pipSet,0),Mission.SetLocalVar([p1]hintsUsed,0),Player.SetNeedToZone(False)|" +
              "|||" +
              $"Player.SetNeedToZone(False),Player.GiveKeyItem({mog})," +
              "Player.AddStatusEffectForDuration(32,10000,300)|" +
              $"Player.SetNeedToZone(False),Player.GiveKeyItem({mog})," +
              "Player.AddStatusEffectForDuration(32,10000,180)|" +
              $"Player.SetNeedToZone(False),Player.GiveKeyItem({mog})",
              string.Join("|", Fin507(1), Fin507(2, 2), Fin507(3), Fin507(0), Fin507(4), Fin507(8), Fin507(5),
                  Fin507(6), Fin507(7)));
        Check("c3 A3 amk 13 part 2-b: 508's finish rolls the pip set 1..10 and keeps it (any option)",
              "Player.RandomInt(1,10),Mission.SetLocalVar([p1]pipSet,4)",
              N6Run(C2MHandler(d, 2, A3Fin, bg, id: 508), ((Func<Fake>)(() =>
              {
                  var f = G();
                  f.Rolls.Enqueue(4);
                  return f;
              }))()));
        // section 2-c
        Check("c3 A3 amk 13 part 2-c: AMK 13 or later, progress 1, the Mogbomb (the need to zone and the Trivia " +
              "Kupon not read); each part alone fails it",
              "True|True|True|False|False|False",
              string.Join("|", A3Match(d, 3, A3C(1, keyItems: mog)), A3Match(d, 3, Z(A3C(1, m + 1, keyItems: mog))),
                  A3Match(d, 3, A3C(1, keyItems: new[] { mog, trivia })), A3Match(d, 3, A3C(1, m - 1, keyItems: mog)),
                  A3Match(d, 3, A3C(2, keyItems: mog)), A3Match(d, 3, A3C(1))));
        Check("c3 A3 amk 13 part 2-c: the Evergreen 502 (the Mogbomb, the Trivia Kupon); the Grenadier the " +
              "take-prize text (the Mogbomb) and no reply; missing (as in IDs.lua) it raises; 502's finish takes the " +
              "Mogbomb, gives the Trivia Kupon, progress 2 (any option)",
              $"ProgressEvent(502,{mog},{trivia})|null[Text.SpecialOrNil(111:GRENADIER_TAKE_PRIZE,{mog})]|" +
              "threw: bad argument #2 (number expected, got nil)|" +
              $"Player.DelKeyItem({mog}),Player.GiveKeyItem({trivia}),Mission.SetVar(progress,2)",
              $"{A2Reply(C2MHandler(d, 3, A3Trig, bg, ever), A3C(1, keyItems: mog))}|" +
              $"{A3Both(C2MHandler(d, 3, A3Trig, bg, gren), A3C(1, keyItems: mog))}|" +
              A2Reply(C2MHandler(d, 3, A3Trig, bg, gren), ((Func<Fake>)(() =>
              {
                  var f = A3C(1, keyItems: mog);
                  f.MissingTexts.Add("GRENADIER_TAKE_PRIZE");
                  return f;
              }))()) + "|" +
              N6Run(C2MHandler(d, 3, A3Fin, bg, id: 502), A3C(1, option: 3, keyItems: mog)));
        // section 3
        Check("c3 A3 amk 13 part 3: AMK 13 or later, progress 2, the Trivia Kupon; each part alone fails it; the " +
              "Evergreen 501 (the Trivia Kupon); the three Option NPCs, 200's update and finish in Xarcabard",
              $"True|True|False|False|False|ProgressEvent(501,{trivia})|" +
              $"{QC.Zone.Xarcabard}:Option_One,{QC.Zone.Xarcabard}:Option_Two,{QC.Zone.Xarcabard}:Option_Three|" +
              $"{QC.Zone.Xarcabard}:#200|{QC.Zone.Xarcabard}:#200",
              string.Join("|", A3Match(d, 4, A3C(2, keyItems: trivia)), A3Match(d, 4, A3C(2, m + 1, keyItems: trivia)),
                  A3Match(d, 4, A3C(2, m - 1, keyItems: trivia)), A3Match(d, 4, A3C(3, keyItems: trivia)),
                  A3Match(d, 4, A3C(2)),
                  A2Reply(C2MHandler(d, 4, A3Trig, bg, ever), A3C(2, keyItems: trivia)),
                  string.Join(",", d.States[4].Handlers.Where(h => h.Kind == A3Trig && h.Zone == QC.Zone.Xarcabard)
                      .Select(h => $"{h.Zone}:{h.Entity}")),
                  A2Where(d, 4, A3Upd), A2Where(d, 4, A3Fin)));
        // section 4
        Fake P4(int timeLimit = 0, bool zoning = false, int option = 0, int now = 1000)
        {
            var f = A3C(3, option: option, keyItems: gauntlet);
            f.ZoningFlag = zoning;
            f.Now = now;
            if (timeLimit != 0) f.MissionLocalVars["[p3]timeLimit"] = timeLimit;
            return f;
        }
        Check("c3 A3 amk 13 part 4: AMK 13 or later, progress 3, the Gauntlet Kupon; each part alone fails it; the " +
              "three Option NPCs and no 200 handler",
              $"True|True|False|False|False|{QC.Zone.Xarcabard}:Option_One,{QC.Zone.Xarcabard}:Option_Two," +
              $"{QC.Zone.Xarcabard}:Option_Three|{czb}:#100,{czb}:#101",
              string.Join("|", A3Match(d, 5, P4()), A3Match(d, 5, A3C(3, m + 1, keyItems: gauntlet)),
                  A3Match(d, 5, A3C(3, m - 1, keyItems: gauntlet)), A3Match(d, 5, A3C(4, keyItems: gauntlet)),
                  A3Match(d, 5, A3C(3)),
                  string.Join(",", d.States[5].Handlers.Where(h => h.Kind == A3Trig && h.Zone == QC.Zone.Xarcabard)
                      .Select(h => $"{h.Zone}:{h.Entity}")),
                  A2Where(d, 5, A3Fin)));
        var flame4 = C2MHandler(d, 5, A3Trig, czb, flame);
        Check("c3 A3 amk 13 part 4: the Shadowy Pillar 100 (1) without the need to zone, else 100 (2); the Flame of " +
              "Fate removes Level Restriction first, then 101 (4) without the need to zone, 101 (1) past the limit, " +
              "101 (2) at or within it",
              "ProgressEvent(100,1)|ProgressEvent(100,2)|ProgressEvent(101,4)[Player.DelStatusEffect(143)]|" +
              "ProgressEvent(101,1)[Player.DelStatusEffect(143)]|ProgressEvent(101,2)[Player.DelStatusEffect(143)]|" +
              "ProgressEvent(101,2)[Player.DelStatusEffect(143)]",
              $"{A2Reply(C2MHandler(d, 5, A3Trig, czb, pillar), P4())}|" +
              $"{A2Reply(C2MHandler(d, 5, A3Trig, czb, pillar), P4(zoning: true))}|" +
              $"{A3Both(flame4, P4(999))}|{A3Both(flame4, P4(999, true))}|{A3Both(flame4, P4(1000, true))}|" +
              A3Both(flame4, P4(1001, true)));
        string Fin100(int option, int roll = 4, double mult = 1.5)
        {
            var f = P4(option: option);
            f.Rolls.Enqueue(roll);
            f.MainNumbers["SNEAK_INVIS_DURATION_MULTIPLIER"] = mult;
            return N6Run(C2MHandler(d, 5, A3Fin, czb, id: 100), f);
        }
        string Buffs(int dur) => string.Join(",", new[] { 69, 70, 71 }.Select(e =>
            $"Player.AddStatusEffectForDuration({e},1,{dur},tick=10)"));
        Check("c3 A3 amk 13 part 4: 100's finish: option 1 starts the run (the need to zone, the limit now + 480, " +
              "Level Restriction at power 1, then Invisible, Deodorize and Sneak, tick 10, for floor(3-7 minutes x " +
              "SNEAK_INVIS_DURATION_MULTIPLIER): 4 x 60 x 1.5 = 360, 3 x 60 x 1.25 = 225, 7 x 60 x 0.33 = 138.6 " +
              "-> 138); option 2 the three again (the roll and multiplier read); options 0 and 3 nothing",
              "Player.SetNeedToZone(True),Mission.SetLocalVar([p3]timeLimit,1480)," +
              $"Player.AddStatusEffectWithPower(143,1),Player.RandomInt(3,7),{Buffs(360)}|" +
              $"Player.RandomInt(3,7),{Buffs(225)}|Player.RandomInt(3,7),{Buffs(138)}||",
              string.Join("|", Fin100(1), Fin100(2, 3, 1.25), Fin100(2, 7, 0.33), Fin100(0), Fin100(3)));
        string Fin101(int option, int timeLimit)
        {
            var f = P4(timeLimit, option: option);
            f.MaxHP = 1200;
            f.MaxMP = 340;
            return N6Run(C2MHandler(d, 5, A3Fin, czb, id: 101), f);
        }
        Check("c3 A3 amk 13 part 4: 101's finish: option 1 the Festival Kupon, the Gauntlet Kupon taken, progress 4; " +
              "then, any option, a time limit above 0 restores MP then HP to their maxima and clears it",
              $"Player.GiveKeyItem({festival}),Player.DelKeyItem({gauntlet}),Mission.SetVar(progress,4)," +
              "Player.SetMP(340),Player.SetHP(1200),Mission.SetLocalVar([p3]timeLimit,0)|" +
              $"Player.GiveKeyItem({festival}),Player.DelKeyItem({gauntlet}),Mission.SetVar(progress,4)|" +
              "Player.SetMP(340),Player.SetHP(1200),Mission.SetLocalVar([p3]timeLimit,0)||" +
              "Player.SetMP(340),Player.SetHP(1200),Mission.SetLocalVar([p3]timeLimit,0)",
              string.Join("|", Fin101(1, 5), Fin101(1, 0), Fin101(0, 5), Fin101(2, 0), Fin101(2, 1)));
        // section 5
        Fake P5(int cohort = 0, int option = 0, int npc = 0)
        {
            var f = A3C(4, option: option, keyItems: festival);
            if (cohort != 0) f.MissionVars[$"{A3Amk}/{m}/cohortIdx"] = cohort;
            f.NpcIdLists["CRAGGY_PILLAR"] = new[] { 501, 502, 503, 504 };
            return A3Npc(f, npc);
        }
        Check("c3 A3 amk 13 part 5: AMK 13 or later, progress 4, the Festival Kupon; each part alone fails it; the " +
              "Flame of Fate 101 (3)",
              "True|True|False|False|False|ProgressEvent(101,3)",
              string.Join("|", A3Match(d, 6, P5()), A3Match(d, 6, A3C(4, m + 1, keyItems: festival)),
                  A3Match(d, 6, A3C(4, m - 1, keyItems: festival)), A3Match(d, 6, A3C(5, keyItems: festival)),
                  A3Match(d, 6, A3C(4)), A2Reply(C2MHandler(d, 6, A3Trig, czb, flame), P5())));
        var omin = C2MHandler(d, 6, A3Trig, czk, QC.Npc.CastleZvahlKeep.OminousPillar);
        Check("c3 A3 amk 13 part 5: the Ominous Pillar with no cohort rolls 1..4, keeps it on itself, 100 (1, roll - " +
              "1); with cohort 3 100 (2, 2), nothing kept",
              "ProgressEvent(100,1,2)[Player.RandomInt(1,4),Npc.SetLocalVar(cohortIdx,3)]|ProgressEvent(100,2,2)[]",
              $"{A3Both(omin, ((Func<Fake>)(() => { var f = P5(); f.Rolls.Enqueue(3); return f; }))())}|" +
              A3Both(omin, P5(3)));
        var crag = C2MHandler(d, 6, A3Trig, czk, QC.Npc.CastleZvahlKeep.CraggyPillar);
        Check("c3 A3 amk 13 part 5: the Craggy Pillars by CRAGGY_PILLAR's order: 101 (cohort 1, place 0), 102 (3, " +
              "1), 103 (2, 2), 104 (0, 3); right (1) when the pillar's cohort is the cohort - 1, else wrong (2); no " +
              "cohort: NOTHING_OUT_OF_ORDINARY; another NPC raises",
              "ProgressEvent(101,1,1,1,0,1)|ProgressEvent(102,2,3,1,1,1)|ProgressEvent(103,2,2,1,2,1)|" +
              "ProgressEvent(104,2,0,1,3,1)|ProgressEvent(104,1,0,1,3,0)|ProgressEvent(102,1,3,1,1,3)|" +
              $"MessageSpecial({czk}:NOTHING_OUT_OF_ORDINARY)|threw: attempt to index a nil value (cohorts[600])",
              string.Join("|", A2Reply(crag, P5(2, npc: 501)), A2Reply(crag, P5(2, npc: 502)),
                  A2Reply(crag, P5(2, npc: 503)), A2Reply(crag, P5(2, npc: 504)), A2Reply(crag, P5(1, npc: 504)),
                  A2Reply(crag, P5(4, npc: 502)), A2Reply(crag, P5(0, npc: 501)), A2Reply(crag, P5(2, npc: 600))));
        string Keep100(int option)
        {
            var f = P5(option: option, npc: 700);
            f.Npc.LocalVars["cohortIdx"] = 3;
            return N6Run(C2MHandler(d, 6, A3Fin, czk, id: 100), f);
        }
        Check("c3 A3 amk 13 part 5: the Keep's 100 finish keeps the NPC's cohort on any option but 0",
              "|Mission.SetVar(cohortIdx,3)|Mission.SetVar(cohortIdx,3)",
              $"{Keep100(0)}|{Keep100(1)}|{Keep100(5)}");
        Check("c3 A3 amk 13 part 5: 101-104's finish (puzzle four): option 1 clears the cohort, gives the Mega " +
              "Bonanza Kupon, takes the Festival Kupon, progress 5; options 0 and 2 nothing",
              string.Join("|", Enumerable.Range(101, 4).Select(_ =>
                  $"Mission.SetVar(cohortIdx,0),Player.GiveKeyItem({mega}),Player.DelKeyItem({festival})," +
                  "Mission.SetVar(progress,5)//")),
              string.Join("|", Enumerable.Range(101, 4).Select(cs =>
                  $"{N6Run(C2MHandler(d, 6, A3Fin, czk, id: cs), P5(2, 1))}/" +
                  $"{N6Run(C2MHandler(d, 6, A3Fin, czk, id: cs), P5(2, 0))}/" +
                  N6Run(C2MHandler(d, 6, A3Fin, czk, id: cs), P5(2, 2)))));
        // section 6
        Check("c3 A3 amk 13 part 6: AMK 13 current (a later mission fails), progress 5, the Mega Bonanza Kupon; " +
              "each part alone fails it; _4l1 4 (165); 4's finish completes on any option, whatever its answer",
              "True|False|False|False|False|ProgressEvent(4,165)|Mission.Complete()|Mission.Complete()|" +
              "Mission.Complete()",
              string.Join("|", A3Match(d, 7, A3C(5, keyItems: mega)), A3Match(d, 7, A3C(5, m + 1, keyItems: mega)),
                  A3Match(d, 7, A3C(5, m - 1, keyItems: mega)), A3Match(d, 7, A3C(4, keyItems: mega)),
                  A3Match(d, 7, A3C(5)), A2Reply(C2MHandler(d, 7, A3Trig, tr, QC.Npc.ThroneRoom._4l1),
                      A3C(5, keyItems: mega)),
                  N6Run(C2MHandler(d, 7, A3Fin, tr, id: 4), A3C(5, keyItems: mega)),
                  N6Run(C2MHandler(d, 7, A3Fin, tr, id: 4), A3C(5, option: 1, keyItems: mega)),
                  N6Run(C2MHandler(d, 7, A3Fin, tr, id: 4), A2Comp(A3C(5, keyItems: mega), false))));
    }

    // helpers.lua's pipSets, [answer] = { NW, W, SW, NE, E, SE } (its [1]..[6])
    static readonly int[][] A3PipSets =
    {
        new[] { 4, 5, 4, 3, 2, 3 }, new[] { 1, 1, 1, 3, 4, 3 }, new[] { 0, 5, 4, 7, 6, 3 },
        new[] { 2, 5, 2, 3, 4, 3 }, new[] { 6, 5, 1, 3, 4, 3 }, new[] { 1, 2, 5, 0, 3, 4 },
        new[] { 1, 2, 3, 0, 3, 4 }, new[] { 4, 1, 1, 3, 4, 3 }, new[] { 4, 5, 4, 3, 4, 3 },
        new[] { 4, 5, 1, 3, 4, 3 },
    };

    static void RunC3A3Puzzles()
    {
        var d = new AK.AChallengeYouCouldBeAWinner().Compile();
        int m = MK.AChallengeYouCouldBeAWinner;
        ushort bg = QC.Zone.BeaucedineGlacier, xa = QC.Zone.Xarcabard;
        int map = KI.MapOfTheNorthlandsArea, gauntlet = KI.GauntletChallengeKupon, trivia = KI.TriviaChallengeKupon;
        string[] pips =
        {
            QC.Npc.BeaucedineGlacier.NorthwesternPip, QC.Npc.BeaucedineGlacier.WesternPip,
            QC.Npc.BeaucedineGlacier.SouthwesternPip, QC.Npc.BeaucedineGlacier.NortheasternPip,
            QC.Npc.BeaucedineGlacier.EasternPip, QC.Npc.BeaucedineGlacier.SoutheasternPip,
        };
        Fake Pip(int pipSet, double x = 0, double y = 0, double z = 0)
        {
            var f = A3C(1);
            f.ZoningFlag = true;
            if (pipSet != 0) f.MissionLocalVars["[p1]pipSet"] = pipSet;
            return A3Npc(f, 900, x, y, z);
        }
        // puzzle one: each pip set (1..10, the answer + 1) and each pip: 509 + the pip's offset, the element
        Check("c3 A3 amk 13 puzzle one: each pip (offset 1-6: NW, W, SW, NE, E, SE) of each pip set (1-10: answers " +
              "0-9) plays 509 + its offset with the position (0, 0, 0 here), the set's element and the map",
              string.Join("|", Enumerable.Range(0, 10).Select(a => string.Join(",", Enumerable.Range(0, 6).Select(o =>
                  $"ProgressEvent({510 + o},0,0,0,{A3PipSets[a][o]},{map})")))),
              string.Join("|", Enumerable.Range(0, 10).Select(a => string.Join(",", Enumerable.Range(0, 6).Select(o =>
                  A2Reply(C2MHandler(d, 2, A3Trig, bg, pips[o]), Pip(a + 1)))))));
        Check("c3 A3 amk 13 puzzle one: the position x, z, y, each times 1000 and rounded half away from zero " +
              "(llround: x 2.0625 -> 2063 (2062.5), y -1.0625 -> -1063 (-1062.5), z 3.4564 -> 3456); no pip set (0) " +
              "raises at pipSets[-1]",
              $"ProgressEvent(510,2063,3456,-1063,4,{map})|threw: attempt to index a nil value (pipSets[-1])",
              $"{A2Reply(C2MHandler(d, 2, A3Trig, bg, pips[0]), Pip(1, 2.0625, -1.0625, 3.4564))}|" +
              A2Reply(C2MHandler(d, 2, A3Trig, bg, pips[0]), Pip(0)));

        // puzzle two
        string[] options = { QC.Npc.Xarcabard.OptionOne, QC.Npc.Xarcabard.OptionTwo, QC.Npc.Xarcabard.OptionThree };
        Fake T(int npc, int p2 = 0, int option = 0, int csid = 200, bool won = false, int charProgress = 2)
        {
            var f = A3C(charProgress, option: option, keyItems: trivia);
            f.Csid = csid;
            if (won) f.KeyItems[gauntlet] = true;
            f.CharVars["Mission[10][12]progress"] = charProgress;
            f.NpcIds["OPTION_ONE"] = 801;
            f.NpcIds["OPTION_TWO"] = 802;
            f.NpcIds["OPTION_THREE"] = 803;
            f.Now = 5000;
            if (p2 != 0) f.MissionLocalVars["[p2]progress"] = p2;
            return A3Npc(f, npc);
        }
        var trig1 = C2MHandler(d, 4, A3Trig, xa, options[0]);
        Check("c3 A3 amk 13 puzzle two: the start (progress 0): progress 1, three questions drawn from the keys in " +
              "the Lua's pairs order, each a RandomInt over the ones left (rolls 7, 1, 8 over 3,1,4,0,9,2,5,8,7,6: " +
              "5, 3, 6), then 200 (1, question 5, 0, 0, stooge 1, the limit 0, the time)",
              "ProgressEvent(200,1,5,0,0,1,0,5000)[Mission.SetLocalVar([p2]progress,1),Player.AmkTriviaQuestionIds()," +
              "Player.RandomInt(1,10),Mission.SetLocalVar([p2]question1,5),Player.RandomInt(1,9)," +
              "Mission.SetLocalVar([p2]question2,3),Player.RandomInt(1,8),Mission.SetLocalVar([p2]question3,6)]",
              A3Both(trig1, ((Func<Fake>)(() =>
              {
                  var f = T(801);
                  f.AmkTriviaIds.Clear();
                  f.AmkTriviaIds.AddRange(new[] { 3, 1, 4, 0, 9, 2, 5, 8, 7, 6 });
                  f.Rolls.Enqueue(7);
                  f.Rolls.Enqueue(1);
                  f.Rolls.Enqueue(8);
                  return f;
              }))()));
        Fake T2(int npc, int previous, int p2 = 2, bool won = false, int charProgress = 2)
        {
            var f = T(npc, p2, won: won, charProgress: charProgress);
            f.MissionLocalVars["[p2]question2"] = 7;
            f.MissionLocalVars["[p2]question10"] = 9;
            f.MissionLocalVars["[p2]correctStooge"] = 3;
            f.MissionLocalVars["[p2]previousStooge"] = previous;
            f.MissionLocalVars["[p2]timeLimit"] = 4321;
            return f;
        }
        Check("c3 A3 amk 13 puzzle two: under way (progress 2): 200 (2, question 2, the right stooge, the previous " +
              "one, this stooge's number, the limit, the time), the stooge numbers Option One 1, Two 2, Three 3; the " +
              "previous stooge again: nothing; the Gauntlet Kupon held or the progress var 3: progress 10 (question " +
              "10's var); another NPC raises",
              "ProgressEvent(200,2,7,3,1,2,4321,5000)|ProgressEvent(200,2,7,3,2,3,4321,5000)|" +
              "ProgressEvent(200,2,7,3,3,1,4321,5000)|null|null|ProgressEvent(200,10,9,3,1,2,4321,5000)|" +
              "ProgressEvent(200,10,9,3,1,3,4321,5000)|threw: attempt to index a nil value (stooges[804])",
              string.Join("|", A2Reply(C2MHandler(d, 4, A3Trig, xa, options[1]), T2(802, 1)),
                  A2Reply(C2MHandler(d, 4, A3Trig, xa, options[2]), T2(803, 2)),
                  A2Reply(trig1, T2(801, 3)), A2Reply(trig1, T2(801, 1)),
                  A2Reply(C2MHandler(d, 4, A3Trig, xa, options[2]), T2(803, 3)),
                  A2Reply(C2MHandler(d, 5, A3Trig, xa, options[1]), T2(802, 1, won: true, charProgress: 3)),
                  A2Reply(C2MHandler(d, 4, A3Trig, xa, options[2]), T2(803, 1, charProgress: 3)),
                  A2Reply(trig1, T2(804, 1))));
        Check("c3 A3 amk 13 puzzle two: the Gauntlet Kupon alone (a GM's, the progress var 2) also jumps to " +
              "progress 10",
              "ProgressEvent(200,10,9,3,1,2,4321,5000)",
              A2Reply(C2MHandler(d, 4, A3Trig, xa, options[1]), T2(802, 1, won: true, charProgress: 2)));
        var upd = C2MHandler(d, 4, A3Upd, xa, id: 200);
        string Upd(int npc, int option, int roll)
        {
            var f = T(npc, 2, option);
            f.MissionLocalVars["[p2]question2"] = 4;
            f.AmkTrivia[4] = new[] { 120, 60 };
            f.Rolls.Enqueue(roll);
            return N6Run(upd, f);
        }
        string Kept(int correct, int stooge) =>
            $"Mission.SetLocalVar([p2]correctStooge,{correct}),Mission.SetLocalVar([p2]timeLimit,5180)," +
            $"Mission.SetLocalVar([p2]previousStooge,{stooge})";
        Check("c3 A3 amk 13 puzzle two: 200's update on options 1-3: the question's answers, then the roll 1..2: 1 " +
              "the right answer first and the stooge's answerOne right, 2 the wrong one first and answerTwo right; " +
              "kept: the right stooge (option + 1), the limit now + 180, this stooge; sent: the answers in that " +
              "order, answerOne, answerTwo, the question, the limit, the time (Option One 1/2, Two 0/2, Three 0/1)",
              $"Player.AmkTriviaAnswers(4),Player.RandomInt(1,2),{Kept(2, 1)}," +
              "Player.UpdateEvent(120,1,60,2,4,5180,5000)|" +
              $"Player.AmkTriviaAnswers(4),Player.RandomInt(1,2),{Kept(3, 1)}," +
              "Player.UpdateEvent(60,1,120,2,4,5180,5000)|" +
              $"Player.AmkTriviaAnswers(4),Player.RandomInt(1,2),{Kept(1, 2)}," +
              "Player.UpdateEvent(120,0,60,2,4,5180,5000)|" +
              $"Player.AmkTriviaAnswers(4),Player.RandomInt(1,2),{Kept(3, 2)}," +
              "Player.UpdateEvent(60,0,120,2,4,5180,5000)|" +
              $"Player.AmkTriviaAnswers(4),Player.RandomInt(1,2),{Kept(2, 3)}," +
              "Player.UpdateEvent(60,0,120,1,4,5180,5000)",
              string.Join("|", Upd(801, 1, 1), Upd(801, 2, 2), Upd(802, 3, 1), Upd(802, 1, 2), Upd(803, 2, 2)));
        Check("c3 A3 amk 13 puzzle two: 200's update on option 11 rolls 1..2: 1 INCORRECT_NO_GIFTS, 2 " +
              "EXACTLY_WRONG; options 0, 4 and 12 nothing",
              "Player.RandomInt(1,2),Text.Special(112:INCORRECT_NO_GIFTS)|" +
              "Player.RandomInt(1,2),Text.Special(112:EXACTLY_WRONG)|||",
              string.Join("|", Upd(801, 11, 1), Upd(801, 11, 2), Upd(801, 0, 1), Upd(801, 4, 1), Upd(801, 12, 1)));
        var fin = C2MHandler(d, 4, A3Fin, xa, id: 200);
        string Reset() => string.Join(",", new[]
        {
            "progress", "timeLimit", "question1", "question2", "question3", "correctStooge", "previousStooge",
        }.Select(n => $"Mission.SetLocalVar([p2]{n},0)"));
        Check("c3 A3 amk 13 puzzle two: 200's finish: option 0 resets the puzzle's vars; 1 the next question; 2 at " +
              "progress 4 wins (the vars reset, the Gauntlet Kupon, the Trivia Kupon taken, progress 3), at " +
              "progress 3 nothing; 3 nothing; another csid nothing",
              $"{Reset()}|Mission.SetLocalVar([p2]progress,3)|{Reset()},Player.GiveKeyItem({gauntlet})," +
              $"Player.DelKeyItem({trivia}),Mission.SetVar(progress,3)||||",
              string.Join("|", N6Run(fin, T(801, 2, 0)), N6Run(fin, T(801, 2, 1)), N6Run(fin, T(801, 4, 2)),
                  N6Run(fin, T(801, 3, 2)), N6Run(fin, T(801, 2, 3)), N6Run(fin, T(801, 2, 1, 201)),
                  N6Run(fin, T(801, 4, 2, 201))));
        Check("c3 A3 amk 13 puzzle two: 200's finish at progress 4 on option 3 (only option 2 wins): nothing",
              "", N6Run(fin, T(801, 4, 3)));
    }

    static void RunC3A3Ascension()
    {
        // ASA 1
        var d1 = new AS.AShantottoAscension().Compile();
        int m1 = MS.AShantottoAscension;
        ushort ww = QC.Zone.WindurstWalls;
        Fake F1(int current = 0, int level = 10, int? enable = 1, bool? enableBool = null, int prev = 0)
        {
            var f = A3Fake(true, m1, current);
            f.MainLevel = level;
            if (enable != null) f.MainSettings["ENABLE_ASA"] = enable.Value;
            if (enableBool != null) f.MainBools["ENABLE_ASA"] = enableBool.Value;
            f.PrevZone = prev;
            return f;
        }
        Check("c3 A3 asa 1: one section: current, ENABLE_ASA the number 1, main level 10 or more (11 too); each " +
              "part alone fails it (another current; ENABLE_ASA 2, 0, unset, the boolean true; level 9)",
              "1|True|True|False|False|False|False|False|False",
              $"{d1.States.Count}|" + string.Join("|", A3Match(d1, 0, F1()), A3Match(d1, 0, F1(level: 11)),
                  A3Match(d1, 0, F1(1)), A3Match(d1, 0, F1(enable: 2)), A3Match(d1, 0, F1(enable: 0)),
                  A3Match(d1, 0, F1(enable: null)), A3Match(d1, 0, F1(enable: null, enableBool: true)),
                  A3Match(d1, 0, F1(level: 9))));
        var in1 = C2MHandler(d1, 0, A3In, ww);
        Check("c3 A3 asa 1: the zone-in of Windurst Walls: 510 from Windurst Waters or Windurst Woods; nothing from " +
              "Port Windurst or Windurst Walls; 510's finish starts 514 (player:startEvent), 514's completes, on any " +
              "option, whatever its answer",
              "510|510|null|null|Player.StartEvent(514)|Player.StartEvent(514)|Mission.Complete()|Mission.Complete()|" +
              "Mission.Complete()",
              string.Join("|", new[] { QC.Zone.WindurstWaters, QC.Zone.WindurstWoods, QC.Zone.PortWindurst, ww }
                  .Select(z => in1.Reply(F1(prev: z)) is { } r ? QuestContextFake.DescribeZoneIn(r) : "null")) + "|" +
              string.Join("|", N6Run(C2MHandler(d1, 0, A3Fin, ww, id: 510), F1()),
                  N6Run(C2MHandler(d1, 0, A3Fin, ww, id: 510), A2Opt(F1(), 1)),
                  N6Run(C2MHandler(d1, 0, A3Fin, ww, id: 514), F1()),
                  N6Run(C2MHandler(d1, 0, A3Fin, ww, id: 514), A2Opt(F1(), 2)),
                  N6Run(C2MHandler(d1, 0, A3Fin, ww, id: 514), A2Comp(F1(), false))));

        // ASA 2
        var d2 = new AS.BurgeoningDread().Compile();
        int m2 = MS.BurgeoningDread;
        ushort es = QC.Zone.EastSarutabaruta, ws = QC.Zone.WestSarutabaruta;
        Fake F2(int prev = 0, bool mounted = false, int roll = 0, int option = 0)
        {
            var f = A3Fake(true, m2, m2, option);
            f.PrevZone = prev;
            if (mounted) f.StatusEffects.Add(252);
            f.Rolls.Enqueue(roll);
            return f;
        }
        string In2(ushort zone, Fake f) =>
            C2MHandler(d2, 0, A3In, zone).Reply(f) is { } r ? QuestContextFake.DescribeZoneIn(r) : "null";
        Check("c3 A3 asa 2: one section, current only; East Sarutabaruta's zone-in from Windurst Woods, not mounted, " +
              "returns the event action 71 itself (no cutscene id); mounted, or from Windurst Waters: nothing; West " +
              "Sarutabaruta's: 62 from Windurst Waters, 63 from Port Windurst, nothing from Windurst Woods",
              "1|True|False|action Event(71)|null|null|62|63|null",
              $"{d2.States.Count}|{A3Match(d2, 0, F2())}|{A3Match(d2, 0, A3Fake(true, m2, m2 + 1))}|" +
              string.Join("|", In2(es, F2(QC.Zone.WindurstWoods)), In2(es, F2(QC.Zone.WindurstWoods, true)),
                  In2(es, F2(QC.Zone.WindurstWaters)), In2(ws, F2(QC.Zone.WindurstWaters)),
                  In2(ws, F2(QC.Zone.PortWindurst)), In2(ws, F2(QC.Zone.WindurstWoods))));
        Check("c3 A3: each zone-in reply's kind (its priority in the lookup): AMK 12's 88, ASA 1's 510, ASA 2's 62 " +
              "and 63 are mission:event, not progressEvent",
              "Event(88)|Event(510)|Event(62)|Event(63)",
              string.Join("|",
                  A2Reply(C2MHandler(new AK.JoySummonedToAFabulousFete().Compile(), 0, A3In,
                          QC.Zone.CastleZvahlBaileys),
                      A3Fake(false, MK.JoySummonedToAFabulousFete, MK.JoySummonedToAFabulousFete)),
                  A2Reply(C2MHandler(new AS.AShantottoAscension().Compile(), 0, A3In, QC.Zone.WindurstWalls),
                      F1(prev: QC.Zone.WindurstWaters)),
                  A2Reply(C2MHandler(d2, 0, A3In, ws), F2(QC.Zone.WindurstWaters)),
                  A2Reply(C2MHandler(d2, 0, A3In, ws), F2(QC.Zone.PortWindurst))));
        string Kit(int roll) =>
            $"Player.RandomInt(0,3),Player.UpdateEvent({2779 + roll})," +
            $"Player.SetMissionVar({A3Asa},{MS.ThatWhichCurdlesBlood},Option,{2779 + roll})";
        Check("c3 A3 asa 2: 71's (never played: waived), 62's and 63's update roll the kit 2779 + 0..3, send it and " +
              "keep it in That Which Curdles Blood's Option var, on any option",
              $"{Kit(0)}|{Kit(3)}|{Kit(1)}|{Kit(2)}",
              string.Join("|", N6Run(C2MHandler(d2, 0, A3Upd, es, id: 71), F2(roll: 0)),
                  N6Run(C2MHandler(d2, 0, A3Upd, es, id: 71), F2(roll: 3, option: 2)),
                  N6Run(C2MHandler(d2, 0, A3Upd, ws, id: 62), F2(roll: 1)),
                  N6Run(C2MHandler(d2, 0, A3Upd, ws, id: 63), F2(roll: 2, option: 1))));
        Check("c3 A3 asa 2: 71's (never played: waived), 62's and 63's finish complete the mission on any option, " +
              "whatever its answer",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              string.Join("|", N6Run(C2MHandler(d2, 0, A3Fin, es, id: 71), F2()),
                  N6Run(C2MHandler(d2, 0, A3Fin, ws, id: 62), A2Opt(F2(), 1)),
                  N6Run(C2MHandler(d2, 0, A3Fin, ws, id: 63), F2()),
                  N6Run(C2MHandler(d2, 0, A3Fin, ws, id: 63), A2Comp(F2(), false))));
        Check("c3 A3: AsZoneInAction: an event only, once; the zone-in describes it as the action; any other " +
              "handler's bridge refuses it (PushReply), the zone-in validator passes it",
              "threw|threw|action ProgressEvent(5,1)|True|",
              $"{N6Try(() => QuestReply.MessageSpecial("X").AsZoneInAction().ToString()).Split(':')[0]}|" +
              $"{N6Try(() => QuestReply.Event(71).AsZoneInAction().AsZoneInAction().ToString()).Split(':')[0]}|" +
              $"{QuestContextFake.DescribeZoneIn(QuestReply.ProgressEvent(5, 1).AsZoneInAction())}|" +
              $"{QuestReply.Event(71).AsZoneInAction().ZoneInAction}|" +
              QuestScriptValidator.ZoneInReplyProblem(QuestReply.Event(71).Option(0, 3).AsZoneInAction()));
        string Marks(QuestReply r) => $"{r.TakesTrade}:{r.EarlyFinishOption}";
        Check("RD1 M2 / M3: TakingTrade and FinishingAtStart: events only, once, not both; FinishingAtStart takes the " +
              "trade with its option (0 or more); the copies (an option, the zone-in action) keep both",
              "threw|threw|threw|threw|threw|True:-1|True:0|True:1|True:1|True:2|False:-1",
              $"{N6Try(() => QuestReply.MessageSpecial("X").TakingTrade().ToString()).Split(':')[0]}|" +
              $"{N6Try(() => QuestReply.MessageSpecial("X").FinishingAtStart().ToString()).Split(':')[0]}|" +
              $"{N6Try(() => QuestReply.Event(71).TakingTrade().TakingTrade().ToString()).Split(':')[0]}|" +
              $"{N6Try(() => QuestReply.Event(71).TakingTrade().FinishingAtStart().ToString()).Split(':')[0]}|" +
              $"{N6Try(() => QuestReply.Event(71).FinishingAtStart(-1).ToString()).Split(':')[0]}|" +
              $"{Marks(QuestReply.Event(71).TakingTrade())}|" +
              $"{Marks(QuestReply.Event(71).FinishingAtStart())}|" +
              $"{Marks(QuestReply.Event(479, 0, 1).FinishingAtStart(1))}|" +
              $"{Marks(QuestReply.Event(71).FinishingAtStart(1).Option(0, 3))}|" +
              $"{Marks(QuestReply.Event(71).FinishingAtStart(2).AsZoneInAction())}|" +
              Marks(QuestReply.Event(71)));
    }

    static void RunC3A3Curdles()
    {
        var d = new AS.ThatWhichCurdlesBlood().Compile();
        int m = MS.ThatWhichCurdlesBlood;
        ushort pw = QC.Zone.PortWindurst, qi = QC.Zone.QufimIsland, ssd = QC.Zone.SouthernSanDoria;
        Fake F(int kit, int option = 0)
        {
            var f = A3Fake(true, m, m, option);
            if (kit != 0) f.MissionVars[$"{A3Asa}/{m}/Option"] = kit;
            return f;
        }
        Check("c3 A3 asa 3: one section, current only; Kuroido-Moido, Faulpie, Abd-al-Raziq, Trodden Snow and 44's " +
              "finish",
              $"1|True|False|{pw}:Kuroido-Moido,{QC.Zone.SouthernSanDoria}:Faulpie," +
              $"{QC.Zone.BastokMines}:Abd-al-Raziq|" +
              $"{qi}:Trodden_Snow|{qi}:#44",
              $"{d.States.Count}|{A3Match(d, 0, F(0))}|{A3Match(d, 0, A3Fake(true, m, m + 1))}|" +
              $"{A2Where(d, 0, A3Trig)}|{A2Where(d, 0, A3Trade)}|{A2Where(d, 0, A3Fin)}");
        var kur = C2MHandler(d, 0, A3Trig, pw, QC.Npc.PortWindurst.KuroidoMoido);
        Check("c3 A3 asa 3: Kuroido-Moido: each of the four kits 858 (the kit, Bast Parchment, 0, Inferior Cocoon, " +
              "the kit's potion, Earth Crystal); kit 0, 2778 or 2783: nothing",
              string.Join("|", new[]
              {
                  (IT.EnfeeblementKitOfPoison, IT.FlaskOfPoisonPotion),
                  (IT.EnfeeblementKitOfBlindness, IT.FlaskOfBlindingPotion),
                  (IT.EnfeeblementKitOfSleep, IT.FlaskOfSleepingPotion),
                  (IT.EnfeeblementKitOfSilence, IT.FlaskOfSilencingPotion),
              }.Select(k => $"ProgressEvent(858,{k.Item1},{IT.SheetOfBastParchment},0,{IT.InferiorCocoon}," +
                            $"{k.Item2},{IT.EarthCrystal})")) + "|null|null|null",
              string.Join("|", new[] { 2779, 2780, 2781, 2782, 0, 2778, 2783 }.Select(k => A2Reply(kur, F(k)))));
        Check("c3 A3 asa 3: Faulpie 944 and Abd-al-Raziq 590 with the kit, any kit (0 too)",
              $"ProgressEvent(944,2781,{IT.SheetOfFineParchment},{IT.SheetOfParchment},{IT.SheetOfParchment}," +
              $"{IT.PumiceStone},{IT.DarkCrystal})|ProgressEvent(944,0,{IT.SheetOfFineParchment}," +
              $"{IT.SheetOfParchment},{IT.SheetOfParchment},{IT.PumiceStone},{IT.DarkCrystal})|" +
              $"ProgressEvent(590,2782,{IT.JarOfEnchantedInk},{IT.JarOfBlackInk},{IT.DarkCrystal}," +
              $"{IT.VialOfMagickedBlood},{IT.DarkCrystal})",
              $"{A2Reply(C2MHandler(d, 0, A3Trig, ssd, QC.Npc.SouthernSanDoria.Faulpie), F(2781))}|" +
              $"{A2Reply(C2MHandler(d, 0, A3Trig, ssd, QC.Npc.SouthernSanDoria.Faulpie), F(0))}|" +
              A2Reply(C2MHandler(d, 0, A3Trig, QC.Zone.BastokMines, QC.Npc.BastokMines.AbdalRaziq), F(2782)));
        var snow = C2MHandler(d, 0, A3Trade, qi, QC.Npc.QufimIsland.TroddenSnow);
        Fake S(int kit, bool? match)
        {
            var f = F(kit);
            f.FlatMatchResult = match;
            return f;
        }
        Check("c3 A3 asa 3: Trodden Snow's trade asks tradeMatches for the flat { kit, 1 }, which raises (the Lua " +
              "bug: every live trade); a match (FlatMatchResult) would play 44, no match nothing",
              $"threw: attempt to index local 'entry' (a number value)[Trade.MatchesFlat(2780 1)]|" +
              "ProgressEvent(44)[Trade.MatchesFlat(2781 1)]|null[Trade.MatchesFlat(2781 1)]",
              $"{A3Both(snow, S(2780, null))}|{A3Both(snow, S(2781, true))}|{A3Both(snow, S(2781, false))}");
        Check("c3 A3 asa 3: 44's finish (never played: waived): the mission completed, then the trade taken; a " +
              "failed completion keeps it (any option)",
              "Mission.Complete(),Trade.Complete()|Mission.Complete()|Mission.Complete(),Trade.Complete()",
              $"{N6Run(C2MHandler(d, 0, A3Fin, qi, id: 44), F(2780))}|" +
              $"{N6Run(C2MHandler(d, 0, A3Fin, qi, id: 44), A2Comp(F(2780), false))}|" +
              N6Run(C2MHandler(d, 0, A3Fin, qi, id: 44), F(2780, 3)));
    }

    // ASA 5's mobList names and signatures (05_Enemy_Of_The_Empire_I.lua), 1-based there
    static readonly string[] A3MobNames =
    {
        "Bigclaw", "Brook Sahagin", "Riparian Sahagin", "Rivulet Sahagin", "Royal Leech", "Undead Bats",
        "Grotto Pugil", "Sea Bonze", "Blubber Eyes", "Bog Sahagin", "Marsh Sahagin", "Rock Crab", "Razorjaw Pugil",
        "Sahagin Parasite", "Swamp Sahagin", "Devil Manta", "Dire Bat", "Lagoon Sahagin", "Delta Sahagin",
        "Coastal Sahagin", "Mousse", "Robber Crab", "Shore Sahagin",
    };

    static void RunC3A3Empire()
    {
        var d = new AS.EnemyOfTheEmpireI().Compile();
        int m = MS.EnemyOfTheEmpireI;
        ushort ng = QC.Zone.Norg;
        string andrause = QC.Npc.Norg.Andrause;
        Fake F(int one = 0, int two = 0, int three = 0, int plates = 0, int option = 0, int gil = 0, int buy = 0,
               int current = MS.EnemyOfTheEmpireI)
        {
            var f = A3Fake(true, m, current, option);
            void V(string n, int v)
            {
                if (v != 0) f.MissionVars[$"{A3Asa}/{m}/{n}"] = v;
            }
            V("MobOne", one);
            V("MobTwo", two);
            V("MobThree", three);
            V("Plates", plates);
            V("AndrauseBuy", buy);
            f.GilHeld = gil;
            f.Now = 2000;
            f.NextJstMidnight = 9000;
            return f;
        }
        Check("c3 A3 asa 5: one section: ASA 5 or later (6 too; 4 not)",
              "1|True|True|False",
              $"{d.States.Count}|{A3Match(d, 0, F())}|{A3Match(d, 0, F(current: m + 1))}|" +
              A3Match(d, 0, F(current: m - 1)));
        var trade = C2MHandler(d, 0, A3Trade, ng, andrause);
        Fake Tr(string signature, bool? match = true, bool empty = false, int one = 2, int two = 20, int three = 4,
                int plates = 0)
        {
            var f = F(one, two, three, plates);
            f.FlatMatchResult = match;
            if (empty) f.EmptyTradeSlots.Add(0);
            if (signature != null) f.TradeExDataStrings[(0, "signature")] = signature;
            return f;
        }
        Check("c3 A3 asa 5: Andrause's trade: no mobs chosen nothing (no tradeMatches); else tradeMatches of the " +
              "flat { SOUL_PLATE, 1 } raises (the Lua bug: every live trade with mobs chosen)",
              $"null[]|threw: attempt to index local 'entry' (a number value)[Trade.MatchesFlat({IT.SoulPlate} 1)]",
              $"{A3Both(trade, Tr("Bigclaw", one: 0))}|{A3Both(trade, Tr("Bigclaw", null))}");
        Check("c3 A3 asa 5: the trade past its tradeMatches (FlatMatchResult; no live trade gets there): no match or " +
              "no item in slot 0 nothing; a listed mob's plate counts it (Found, Plates + 1, 99 on MobOne, MobTwo or " +
              "MobThree when it is one, the first that is) and 241; a listed mob not asked for 241 with no 99; an " +
              "unlisted or missing signature 242",
              "null|null|" +
              "ProgressEvent(241)[Mission.SetVar(Found,2),Mission.SetVar(Plates,1),Mission.SetVar(MobOne,99)]|" +
              "ProgressEvent(241)[Mission.SetVar(Found,20),Mission.SetVar(Plates,2),Mission.SetVar(MobTwo,99)]|" +
              "ProgressEvent(241)[Mission.SetVar(Found,4),Mission.SetVar(Plates,1),Mission.SetVar(MobThree,99)]|" +
              "ProgressEvent(241)[Mission.SetVar(Found,23),Mission.SetVar(Plates,1)]|" +
              "ProgressEvent(241)[Mission.SetVar(Found,1),Mission.SetVar(Plates,1)]|" +
              "ProgressEvent(241)[Mission.SetVar(Found,4),Mission.SetVar(Plates,1),Mission.SetVar(MobOne,99)]|" +
              "ProgressEvent(242)[]|ProgressEvent(242)[]",
              string.Join("|", A2Reply(trade, Tr("Bigclaw", false)), A2Reply(trade, Tr("Bigclaw", empty: true)),
                  Strip(A3Both(trade, Tr("BrookSahagin")), m),
                  Strip(A3Both(trade, Tr("CoastalSahagin", plates: 1)), m),
                  Strip(A3Both(trade, Tr("RivuletSahagin")), m), Strip(A3Both(trade, Tr("ShoreSahagin")), m),
                  Strip(A3Both(trade, Tr("Bigclaw")), m), Strip(A3Both(trade, Tr("RivuletSahagin", one: 4)), m),
                  Strip(A3Both(trade, Tr("Brook Sahagin")), m), Strip(A3Both(trade, Tr(null)), m)));
        var trig = C2MHandler(d, 0, A3Trig, ng, andrause);
        Check("c3 A3 asa 5: Andrause's trigger: the Black Book 240 (an event; any mobs); no mobs chosen three " +
              "picked (utils.uniqueRandomTable(1, 23, 3)), kept, 237; else 238 with 3, 2, 1 for 0, 1, 2 plates; 3 " +
              "plates nothing",
              "Event(240)[]|ProgressEvent(237)[Player.UniqueRandomTable(1,23,3),Mission.SetVar(MobOne,7)," +
              "Mission.SetVar(MobTwo,13),Mission.SetVar(MobThree,21)]|ProgressEvent(238,3)[]|" +
              "ProgressEvent(238,2)[]|ProgressEvent(238,1)[]|null[]",
              string.Join("|", A3Both(trig, ((Func<Fake>)(() =>
                  {
                      var f = F(5);
                      f.KeyItems[KI.BlackBook] = true;
                      return f;
                  }))()),
                  A3Both(trig, ((Func<Fake>)(() =>
                  {
                      var f = F();
                      f.UniqueRandomTables.Enqueue(new[] { 7, 13, 21 });
                      return f;
                  }))()),
                  A3Both(trig, F(5)), A3Both(trig, F(5, plates: 1)), A3Both(trig, F(5, plates: 2)),
                  A3Both(trig, F(5, plates: 3))));
        string N(int i) => $"'{A3MobNames[i - 1]}'";
        var u237 = C2MHandler(d, 0, A3Upd, ng, id: 237);
        Check("c3 A3 asa 5: 237's update: option 4 the Soultrapper, the Blank Soul Plate and 2477; 1 the three " +
              "names, '', 49284, 524420 and six 0s; 6 0, the two items, the gil; 5 AndrauseBuy 1; 0 and 2 nothing",
              $"Player.UpdateEvent({IT.Soultrapper},{IT.BlankSoulPlate},2477)|" +
              $"Player.UpdateEventString({N(2)},{N(20)},{N(4)},'',49284,524420,0,0,0,0,0,0)|" +
              $"Player.UpdateEvent(0,{IT.Soultrapper},{IT.BlankSoulPlate},1500)|Mission.SetVar(AndrauseBuy,1)||",
              string.Join("|", new[] { 4, 1, 6, 5, 0, 2 }.Select(o =>
                  N6Run(u237, F(2, 20, 4, option: o, gil: 1500)))));
        Check("c3 A3 asa 5: every mobList row, 1-23: its name (237's option 1 with the row as MobOne) and its " +
              "signature (the trade past tradeMatches: Found the row, no mob var 99)",
              string.Join("|", Enumerable.Range(1, 23).Select(i =>
                  $"Player.UpdateEventString('{A3MobNames[i - 1]}',{N(2)},{N(2)},'',49284,524420,0,0,0,0,0,0)/" +
                  $"ProgressEvent(241)[Mission.SetVar(Found,{i}),Mission.SetVar(Plates,1)]")),
              string.Join("|", Enumerable.Range(1, 23).Select(i =>
                  N6Run(u237, F(i, 2, 2, option: 1)) + "/" +
                  Strip(A3Both(trade, Tr(A3MobNames[i - 1].Replace(" ", ""), one: 99, two: 99, three: 99)), m))));
        var u238 = C2MHandler(d, 0, A3Upd, ng, id: 238);
        string U238(int one, int two, int three, int plates, int option = 6, int soulplate = 0)
        {
            var f = F(one, two, three, plates, option, 1500);
            if (soulplate != 0) f.MissionVars[$"{A3Asa}/{m}/Soulplate"] = soulplate;
            return N6Run(u238, f);
        }
        string Ready = $"Player.UpdateEvent(0,{IT.Soultrapper},{IT.BlankSoulPlate},1500)";
        Check("c3 A3 asa 5: 238's update on option 6: the names still wanted (0 plates: the three; 1: the two not at " +
              "99, by which is 99; 2: the one left, by the pair at 99; none of them at 99: no names), then the items " +
              "and gil when the pick-up time (Soulplate) is before now; at or after now no item update",
              $"Player.UpdateEventString({N(3)},{N(5)},{N(7)}),{Ready}|" +
              $"Player.UpdateEventString({N(5)},{N(7)}),{Ready}|Player.UpdateEventString({N(3)},{N(7)}),{Ready}|" +
              $"Player.UpdateEventString({N(3)},{N(5)}),{Ready}|{Ready}|" +
              $"Player.UpdateEventString({N(7)}),{Ready}|Player.UpdateEventString({N(3)}),{Ready}|" +
              $"Player.UpdateEventString({N(5)}),{Ready}|{Ready}|" +
              $"Player.UpdateEventString({N(3)},{N(5)},{N(7)})|Player.UpdateEventString({N(3)},{N(5)},{N(7)})|" +
              $"Player.UpdateEventString({N(3)},{N(5)},{N(7)}),{Ready}",
              string.Join("|", U238(3, 5, 7, 0), U238(99, 5, 7, 1), U238(3, 99, 7, 1), U238(3, 5, 99, 1),
                  U238(3, 5, 7, 1), U238(99, 99, 7, 2), U238(3, 99, 99, 2), U238(99, 5, 99, 2), U238(3, 5, 7, 3),
                  U238(3, 5, 7, 0, soulplate: 2000), U238(3, 5, 7, 0, soulplate: 2001),
                  U238(3, 5, 7, 0, soulplate: 1999)));
        Check("c3 A3 asa 5: 238's update with two plates and one mob var only at 99 (each in turn): no names, the " +
              "items and gil only (each name branch needs its pair at 99)",
              $"{Ready}|{Ready}|{Ready}",
              string.Join("|", U238(99, 5, 7, 2), U238(3, 99, 7, 2), U238(3, 5, 99, 2)));
        Check("c3 A3 asa 5: 238's update: option 4 the two items; 5 AndrauseBuy 1; 0 and 3 nothing; mob var 0 with " +
              "no plates raises at mobList[0] (option 6)",
              $"Player.UpdateEvent({IT.Soultrapper},{IT.BlankSoulPlate})|Mission.SetVar(AndrauseBuy,1)|||" +
              "threw: attempt to index a nil value (mobList[0])",
              string.Join("|", U238(3, 5, 7, 0, 4), U238(3, 5, 7, 0, 5), U238(3, 5, 7, 0, 0), U238(3, 5, 7, 0, 3),
                  U238(0, 5, 7, 0)));
        var u241 = C2MHandler(d, 0, A3Upd, ng, id: 241);
        string U241(int one, int two, int three, int plates, int found = 9)
        {
            var f = F(one, two, three, plates);
            f.MissionVars[$"{A3Asa}/{m}/Found"] = found;
            return N6Run(u241, f);
        }
        Check("c3 A3 asa 5: 241's update (never played: waived): 1 plate: updateEvent(0, 3) and the found mob with " +
              "the two still wanted; 2: (0, 2), the found mob and the one left; 3: (0, 1) and the found mob; no 99 " +
              "or 0 or 4 plates: nothing",
              $"Player.UpdateEvent(0,3),Player.UpdateEventString({N(9)},{N(5)},{N(7)})|" +
              $"Player.UpdateEvent(0,3),Player.UpdateEventString({N(9)},{N(3)},{N(7)})|" +
              $"Player.UpdateEvent(0,3),Player.UpdateEventString({N(9)},{N(3)},{N(5)})||" +
              $"Player.UpdateEvent(0,2),Player.UpdateEventString({N(9)},{N(7)})|" +
              $"Player.UpdateEvent(0,2),Player.UpdateEventString({N(9)},{N(3)})|" +
              $"Player.UpdateEvent(0,2),Player.UpdateEventString({N(9)},{N(5)})||" +
              $"Player.UpdateEvent(0,1),Player.UpdateEventString({N(9)})||",
              string.Join("|", U241(99, 5, 7, 1), U241(3, 99, 7, 1), U241(3, 5, 99, 1), U241(3, 5, 7, 1),
                  U241(99, 99, 7, 2), U241(3, 99, 99, 2), U241(99, 5, 99, 2), U241(3, 5, 7, 2), U241(3, 5, 7, 3),
                  U241(3, 5, 7, 0), U241(3, 5, 7, 4)));
        Check("c3 A3 asa 5: 241's update with two plates and one mob var only at 99 (each in turn): nothing",
              "||", string.Join("|", U241(99, 5, 7, 2), U241(3, 99, 7, 2), U241(3, 5, 99, 2)));
        string Fin(int cs, int gil, int buy, bool held = false)
        {
            var f = F(2, 20, 4, gil: gil, buy: buy);
            if (held) f.Items.Add(IT.Soultrapper);
            return N6Run(C2MHandler(d, 0, A3Fin, ng, id: cs), f);
        }
        string Bought = "Mission.SetVar(AndrauseBuy,0),Mission.SetVar(Soulplate,9000)";
        Check("c3 A3 asa 5: 237's finish: bought with more than 800 gil: 800 taken, the Soultrapper given when not " +
              "held, then npcUtil.giveItem of the flat { SOULTRAPPER, 12 }, AndrauseBuy 0, the pick-up time " +
              "(JstMidnight); bought with less than 800: AndrauseBuy 0; exactly 800 or not bought: nothing",
              $"Player.DelGil(800),Player.GiveItem({IT.Soultrapper}),Player.GiveItemList({IT.Soultrapper} 12)," +
              $"{Bought}|Player.DelGil(800),Player.GiveItemList({IT.Soultrapper} 12),{Bought}|" +
              "Mission.SetVar(AndrauseBuy,0)||",
              string.Join("|", Fin(237, 801, 1), Fin(237, 5000, 1, true), Fin(237, 799, 1), Fin(237, 800, 1),
                  Fin(237, 5000, 0)));
        Check("c3 A3 asa 5: 238's finish: the same with player:addItem: the Soultrapper (ITEM_OBTAINED) when not " +
              "held, twelve Blank Soul Plates (YOU_OBTAIN, the item and 12)",
              $"Player.DelGil(800),Player.AddItem({IT.Soultrapper},1),Text.Special(252:ITEM_OBTAINED," +
              $"{IT.Soultrapper}),Player.AddItem({IT.BlankSoulPlate},12),Text.Special(252:YOU_OBTAIN," +
              $"{IT.BlankSoulPlate},12),{Bought}|Player.DelGil(800),Player.AddItem({IT.BlankSoulPlate},12)," +
              $"Text.Special(252:YOU_OBTAIN,{IT.BlankSoulPlate},12),{Bought}|Mission.SetVar(AndrauseBuy,0)||",
              string.Join("|", Fin(238, 801, 1), Fin(238, 5000, 1, true), Fin(238, 0, 1), Fin(238, 800, 1),
                  Fin(238, 5000, 0)));
        Check("c3 A3 asa 5: 237's and 238's finish not bought (AndrauseBuy 0) with less than 800 gil: nothing",
              "|", $"{Fin(237, 799, 0)}|{Fin(238, 799, 0)}");
        Check("c3 A3 asa 5: 241's finish (never played: waived): the trade taken, then with three plates the " +
              "mission completed (two: not)",
              "Trade.Complete(),Mission.Complete()|Trade.Complete()|Trade.Complete()",
              string.Join("|", N6Run(C2MHandler(d, 0, A3Fin, ng, id: 241), F(99, 99, 99, 3)),
                  N6Run(C2MHandler(d, 0, A3Fin, ng, id: 241), F(99, 99, 7, 2)),
                  N6Run(C2MHandler(d, 0, A3Fin, ng, id: 241), F(99, 99, 99, 4))));
    }

    // the calls without the trade probe's own records (MatchesFlat, the fake's ItemExData reads record nothing)
    static string Strip(string both, int m) =>
        both.Replace($"Trade.MatchesFlat({IT.SoulPlate} 1),", "").Replace($"Trade.MatchesFlat({IT.SoulPlate} 1)", "");

    static void RunC3A3Battlefield()
    {
        var bf = new QC.Battlefields.ThroneRoom.SmashAMalevolentMenace();
        var data = (BattlefieldMissionData)bf.Data;
        Check("c3 A3 smash bf: the Lua file's fields: zone 165, battlefield 164, no experience lost, a mission, " +
              "trusts, six, MAX_LEVEL, 30 minutes, index 4, area 1 only, _4l1 in, _4l2/_4l3/_4l4 out, the Mega " +
              "Bonanza Kupon for the initiator only, AMK's Smash! A Malevolent Menace at AMK status 0, experimental",
              $"SMASH_A_MALEVOLENT_MENACE|scripts/battlefields/Throne_Room/smash_a_malevolent_menace|165|164|False|" +
              $"True|True|6|MAX_LEVEL|1800|4|1|_4l1|_4l2,_4l3,_4l4|{KI.MegaBonanzaKupon}|True|AMK|13|AMK|0|True",
              string.Join("|", bf.ConstName, bf.LegacyPath, data.ZoneId, data.BattlefieldId, data.CanLoseExp,
                  data.IsMission, data.AllowTrusts, data.MaxPlayers, data.LevelCapSetting, data.TimeLimit,
                  data.Index, string.Join(",", data.AllowedAreas), string.Join(",", data.EntryNpcs),
                  string.Join(",", data.ExitNpcs), string.Join(",", data.RequiredKeyItems.Items.SelectMany(k => k.Ids)),
                  data.RequiredKeyItems.OnlyInitiator, data.MissionArea, data.Mission, data.MissionStatusArea,
                  data.RequiredMissionStatus, data.Experimental));
        Check("c3 A3 smash bf: two groups in superlink group 1: Riko Kupenreich (+0, +10, +20 by area) whose " +
              "allDeath wins (spawned: left at its default); +1..+9 by area (stride 10), not spawned",
              "2|1,1|RIKO_KUPENREICH+0;RIKO_KUPENREICH+10;RIKO_KUPENREICH+20|True||" +
              string.Join(";", new[] { 0, 10, 20 }.Select(a => string.Join(" ",
                  Enumerable.Range(1, 9).Select(i => $"RIKO_KUPENREICH+{a + i}")))) + "|False",
              $"{data.Groups.Count}|{string.Join(",", data.Groups.Select(g => g.SuperlinkGroup))}|" +
              string.Join(";", data.Groups[0].AreaMobIds.Select(a => string.Join(" ",
                  a.Select(x => $"{x.Key}+{x.Offset}")))) +
              $"|{data.Groups[0].AllDeath != null}|{data.Groups[0].Spawned}|" +
              string.Join(";", data.Groups[1].AreaMobIds.Select(a => string.Join(" ",
                  a.Select(x => $"{x.Key}+{x.Offset}")))) + $"|{data.Groups[1].Spawned}");
    }
}
