// XI.Verify.Quests -- quest rework C3 S6 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// SoA): Seekers of Adoulin 4-3-0 to 4-4-4 (fifteen missions) on C#, one fake check per arm no packet shows, as the
// Lua files had them: each mission's key, LegacyPath and reward; each section check on the current mission; each
// reply on the reads it branches on (its kind printed); each update and finish on its option, on complete's answer
// and on the vars and key items it reads; The Gates' unsent 1000; A New Force Arises' scale count on every
// combination of the three scales; The Lightsland's rewardItems[option] on every side, with the exp at its end
// (the Lua's nil EXP_RATE raise fixed). Every handler is looked up null-safe (S5Npc, S5Find): a mutant that moves
// one prints a [FAIL], never a throw.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC3SoaS6()
    {
        Console.WriteLine("\n== c3 S6: SoA 4-3-0 to 4-4-4 on C# ==");
        RunC3S6TheGates();
        RunC3S6Morimar();
        RunC3S6NewForce();
        RunC3S6SacredSapling();
        RunC3S6TreeGrafting();
        RunC3S6ShroudedCanopy();
        RunC3S6Leafallia();
        RunC3S6Rosulatia();
        RunC3S6Lightsland();
        RunC3S6LightOfDawn();
        RunC3S6Cries();
        RunC3S6Seeds();
        RunC3S6Tomatoes();
        RunC3S6GraveMistake();
        RunC3S6Convocation();
    }

    static readonly ushort S6West = QC.Zone.WesternAdoulin, S6East = QC.Zone.EasternAdoulin;
    static readonly ushort S6Kamihr = QC.Zone.KamihrDrifts, S6Mount = QC.Zone.MountKamihr;
    static readonly ushort S6Woh = QC.Zone.WohGates, S6Rakaznar = QC.Zone.OuterRakaznar;
    static readonly ushort S6Leaf = QC.Zone.Leafallia, S6Rala = QC.Zone.RalaWaterways;
    static readonly ushort S6Lib = QC.Zone.CelenniaMemorialLibrary;

    // the clean / key / LegacyPath / reward line of a mission (bayld/exp/key item/title/next log/next mission)
    static MissionScriptDefinition S6Header(string label, MissionScript m, string key, string path, string reward)
    {
        var d = m.Compile();
        var r = d.Reward;
        Check($"c3 S6 {label}: clean, its key and LegacyPath, the reward " +
              "(bayld/exp/key item/title/next log/next mission)",
              $"|{key}|{path}|{reward}",
              $"{string.Join(" | ", QuestScriptValidator.Validate(d))}|{m.Key}|{m.LegacyPath}|{r.Bayld}/{r.Exp}/" +
              $"{r.KeyItem}/{r.Title}/{r.NextLog}/{r.NextMission}");
        return d;
    }

    // a one-section mission: the section holds while current, not with the SoA mission id - 1 or id + 1 current
    static void S6CurrentOnly(string label, MissionScriptDefinition d, int id)
    {
        Check($"c3 S6 {label}: the section holds while current only (not with SoA mission id - 1 or id + 1 current)",
              "True False False", $"{S1Match(d, 0, S2F(id))} {S1Match(d, 0, S2F(id, id - 1))} " +
                                  $"{S1Match(d, 0, S2F(id, id + 1))}");
    }

    // a fake on the mission holding these key items
    static S5Fake S6K(int id, params int[] keyItems)
    {
        var f = S5F(id);
        foreach (int k in keyItems) f.KeyItems[k] = true;
        return f;
    }

    // a handler run on the fake: its calls, then "threw: <message>" when it raised (the calls before the raise kept)
    static string S6Run(QuestHandlerDecl h, QuestContextFake f)
    {
        if (h == null) return "no handler";
        try
        {
            h.Run(f);
            return string.Join(",", f.Calls);
        }
        catch (Exception e)
        {
            return string.Join(",", f.Calls) + ",threw: " + e.Message;
        }
    }

    static string S6Reply(QuestHandlerDecl h, QuestContextFake f) => h == null ? "no handler" : S1Reply(h, f);

    static string S6Levil(MissionScriptDefinition d, QuestContextFake f) =>
        S6Reply(S5Npc(d, S6West, QC.Npc.WesternAdoulin.Levil), f);

    static string S6Ploh(MissionScriptDefinition d, QuestContextFake f) =>
        S6Reply(S5Npc(d, S6East, QC.Npc.EasternAdoulin.PlohTrishbahk), f);

    // an update handler run as its event's update (csid set) with each option
    static string S6Updates(QuestHandlerDecl h, int id, int csid, params int[] options) =>
        h == null ? "no handler" : string.Join("|", options.Select(o =>
        {
            var f = S5F(id, o);
            f.Csid = csid;
            return S1Run(h, f);
        }));

    // a finish run on each option
    static string S6Options(QuestHandlerDecl h, int id, params int[] options) =>
        h == null ? "no handler" : string.Join("|", options.Select(o => S1Run(h, S5F(id, o))));

    static void RunC3S6TheGates()
    {
        int id = QC.Mission.Soa.TheGates, next = QC.Mission.Soa.Morimar, tuft = QC.KeyItem.TuftOfGoldenFur;
        var d = S6Header("thegates", new QC.Missions.Soa.TheGates(), QC.MissionKey.Soa.TheGates,
                         "scripts/missions/soa/4_3_0_The_Gates", $"///{QC.Title.UlbukanUnderstudy}/SoA/{next}");
        S6CurrentOnly("thegates", d, id);
        var track = S5Npc(d, S6Woh, QC.Npc.WohGates.LargeAnimalTrack);
        Check("c3 S6 thegates: Levil an event 165; the Large Animal Track without the Tuft of Golden Fur gives it " +
              "(npcUtil.giveKeyItem) and answers no action; with it nothing (no call)",
              $"Event(165)|NoAction()/Player.GiveKeyItem({tuft})|null/",
              $"{S6Levil(d, S5F(id))}|{(track == null ? "no handler" : S2Both(track, S5F(id)))}|" +
              $"{(track == null ? "no handler" : S2Both(track, S6K(id, tuft)))}");
        var zone = S5Find(d, S1Zone, S6Woh);
        Check("c3 S6 thegates: the Woh Gates zone-in an event 9 at Status 1 only (0, 2 nothing); 9's finish " +
              "completes, whatever complete answers (options 0 and 1)",
              "null|Event(9)|null|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(zone, S5V(id, "Status", s)))) + "|" +
              S5Finish(S5Find(d, S1Fin, S6Woh, 9), id) + "|" + S6Options(S5Find(d, S1Fin, S6Woh, 9), id, 1));
        Check("c3 S6 thegates: 1000's finish (Cirdas Caverns [U]) sets Status 1, then sets the char in Woh Gates " +
              "(options 0 and 1)",
              $"Mission.SetVar(Status,1),Player.SetPos(182.053,29.962,240.197,131,{S6Woh})|" +
              $"Mission.SetVar(Status,1),Player.SetPos(182.053,29.962,240.197,131,{S6Woh})",
              S6Options(S5Find(d, S1Fin, QC.Zone.CirdasCavernsU, 1000), id, 0, 1));
    }

    static void RunC3S6Morimar()
    {
        int id = QC.Mission.Soa.Morimar, next = QC.Mission.Soa.ANewForceArises;
        var d = S6Header("morimar", new QC.Missions.Soa.Morimar(), QC.MissionKey.Soa.Morimar,
                         "scripts/missions/soa/4_3_1_Morimar", $"//{QC.KeyItem.SajjakasProtectiveWard}//SoA/{next}");
        S6CurrentOnly("morimar", d, id);
        Check("c3 S6 morimar: Levil an event 165; the Alpine Trail a progressEvent 46",
              "Event(165)|ProgressEvent(46)",
              $"{S6Levil(d, S5F(id))}|{S6Reply(S5Npc(d, S6Kamihr, QC.Npc.KamihrDrifts.AlpineTrail), S5F(id))}");
        Check("c3 S6 morimar: 46's finish on 1 sets Status 1, then sets the char in Mount Kamihr; on 0 and 2 nothing",
              $"|Mission.SetVar(Status,1),Player.SetPos(306.42,-0.051,-24.974,199,{S6Mount})|",
              S6Options(S5Find(d, S1Fin, S6Kamihr, 46), id, 0, 1, 2));
        var mz = S5Find(d, S1Zone, S6Mount);
        Check("c3 S6 morimar: the Mount Kamihr zone-in an event 3 at Status 1 only (0, 2 nothing)",
              "null|Event(3)|null",
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(mz, S5V(id, "Status", s)))));
        Check("c3 S6 morimar: 3's update (csid 3) on option 1 sends updateEvent(0, 2848833, 1756, 0, 0, 1, 0, 0); on " +
              "0 and 2 nothing; run as csid 4 on option 1 (the csid part alone), nothing",
              "|Player.UpdateEvent(0,2848833,1756,0,0,1,0,0)||",
              S6Updates(S5Find(d, S1Upd, S6Mount, 3), id, 3, 0, 1, 2) + "|" +
              S6Updates(S5Find(d, S1Upd, S6Mount, 3), id, 4, 1));
        Check("c3 S6 morimar: 3's finish completes, then (complete true) sets the char in Kamihr Drifts; complete " +
              "false: nothing after it",
              $"Mission.Complete(),Player.SetPos(-8.495,0.454,487.467,12,{S6Kamihr})|Mission.Complete()",
              S5Finish(S5Find(d, S1Fin, S6Mount, 3), id));
    }

    static readonly int[] S6Scales =
    {
        QC.KeyItem.SunkissedScale, QC.KeyItem.MoontouchedScale, QC.KeyItem.StarblessedScale,
    };

    // every combination of the three scales (bit i of mask: scale i held), with the Option var
    static IEnumerable<(int Mask, S5Fake Fake)> S6ScaleSets(int id, int option)
    {
        for (int mask = 0; mask < 8; mask++)
        {
            var f = S5V(id, "Option", option);
            for (int i = 0; i < 3; i++) if ((mask & 1 << i) != 0) f.KeyItems[S6Scales[i]] = true;
            yield return (mask, f);
        }
    }

    static int S6Count(int mask) => (mask & 1) + (mask >> 1 & 1) + (mask >> 2 & 1);

    static void RunC3S6NewForce()
    {
        int id = QC.Mission.Soa.ANewForceArises, next = QC.Mission.Soa.TheSacredSapling;
        var d = S6Header("newforce", new QC.Missions.Soa.ANewForceArises(), QC.MissionKey.Soa.ANewForceArises,
                         "scripts/missions/soa/4_3_2_A_New_Force_Arises",
                         $"//{QC.KeyItem.WorldTreeSapling}//SoA/{next}");
        S6CurrentOnly("newforce", d, id);
        Check("c3 S6 newforce: Levil an event 165", "Event(165)", S6Levil(d, S5F(id)));
        var lib = S5Find(d, S1Zone, S6Lib);
        // each scale set (masks 0 to 7) with the Option var 0 (bit 0 clear), 1 (bit 0 set) and 2 (bit 1 only)
        string LibExpected(int option) => string.Join(",", Enumerable.Range(0, 8).Select(m =>
            S6Count(m) > 0 && S6Count(m) < 3 && (option & 1) == 0 ? "Event(6)" : "null"));
        Check("c3 S6 newforce: the library zone-in an event 6 when one or two scales are held (any of them) and " +
              "Option bit 0 is clear, else nothing (each scale set with Option 0, 1 and 2)",
              $"{LibExpected(0)}|{LibExpected(1)}|{LibExpected(2)}",
              string.Join("|", new[] { 0, 1, 2 }.Select(o =>
                  string.Join(",", S6ScaleSets(id, o).Select(s => S6Reply(lib, s.Fake))))));
        Check("c3 S6 newforce: 6's finish sets Option bit 0 (options 0 and 1)",
              "Mission.SetVarBit(Option,0)|Mission.SetVarBit(Option,0)",
              S6Options(S5Find(d, S1Fin, S6Lib, 6), id, 0, 1));
        var trail = S5Npc(d, S6Kamihr, QC.Npc.KamihrDrifts.AlpineTrail);
        string TrailExpected(int option) => string.Join(",", Enumerable.Range(0, 8).Select(m =>
            S6Count(m) > 0 && S6Count(m) < 3 && (option & 2) == 0 ? "ProgressEvent(55)" :
            S6Count(m) == 3 ? "ProgressEvent(56,267,80,6,3,0,1,5,0)" : "null"));
        Check("c3 S6 newforce: the Alpine Trail a progressEvent 55 when one or two scales are held and Option bit 1 " +
              "is clear, else 56 (267, 80, 6, 3, 0, 1, 5, 0) with all three, else nothing (each scale set with " +
              "Option 0, 2 and 1)",
              $"{TrailExpected(0)}|{TrailExpected(2)}|{TrailExpected(1)}",
              string.Join("|", new[] { 0, 2, 1 }.Select(o =>
                  string.Join(",", S6ScaleSets(id, o).Select(s => S6Reply(trail, s.Fake))))));
        foreach (int csid in new[] { 55, 56 })
        {
            Check($"c3 S6 newforce: {csid}'s finish on 1 sets the char in Mount Kamihr; on 0 and 2 nothing",
                  $"|Player.SetPos(306.42,-0.051,-24.974,199,{S6Mount})|",
                  S6Options(S5Find(d, S1Fin, S6Kamihr, csid), id, 0, 1, 2));
        }
        var mz = S5Find(d, S1Zone, S6Mount);
        Check("c3 S6 newforce: the Mount Kamihr zone-in an event 4 unless all three scales are held, then 5 (each " +
              "scale set, Status 0; and with Status 1 and no scale)",
              string.Join(",", Enumerable.Range(0, 8).Select(m => S6Count(m) == 3 ? "Event(5)" : "Event(4)")) +
              "|Event(4)",
              string.Join(",", S6ScaleSets(id, 0).Select(s => S6Reply(mz, s.Fake))) + "|" +
              S6Reply(mz, S5V(id, "Status", 1)));
        Check("c3 S6 newforce: 4's update on option 1 sends updateEvent(8, 23, 1756, 0, 0, 1, 0, 0), 5's " +
              "updateEvent(282, 2935914, 1756, 0, 0, 1, 0, 0); on 0 and 2 nothing",
              "|Player.UpdateEvent(8,23,1756,0,0,1,0,0)||" + "|Player.UpdateEvent(282,2935914,1756,0,0,1,0,0)|",
              S6Updates(S5Find(d, S1Upd, S6Mount, 4), id, 4, 0, 1, 2) + "|" +
              S6Updates(S5Find(d, S1Upd, S6Mount, 5), id, 5, 0, 1, 2));
        Check("c3 S6 newforce: 4's finish sets Option bit 1, then sets the char in Kamihr Drifts (options 0 and 1)",
              $"Mission.SetVarBit(Option,1),Player.SetPos(-8.495,0.454,487.467,12,{S6Kamihr})|" +
              $"Mission.SetVarBit(Option,1),Player.SetPos(-8.495,0.454,487.467,12,{S6Kamihr})",
              S6Options(S5Find(d, S1Fin, S6Mount, 4), id, 0, 1));
        string lost = string.Join(",", S6Scales.Select(k =>
            $"Player.DelKeyItem({k}),Text.Special({S6Mount}:LOST_KEYITEM,{k})"));
        Check("c3 S6 newforce: 5's finish takes each scale (Sunkissed, Moontouched, Starblessed) with LOST_KEYITEM, " +
              "completes, then sets the char in Kamihr Drifts; complete false: the same (the answer is not read)",
              $"{lost},Mission.Complete(),Player.SetPos(-8.495,0.454,487.467,12,{S6Kamihr})|" +
              $"{lost},Mission.Complete(),Player.SetPos(-8.495,0.454,487.467,12,{S6Kamihr})",
              S5Finish(S5Find(d, S1Fin, S6Mount, 5), id));
        var seals = new[]
        {
            (Npc: QC.Npc.OuterRakaznar._7mw, Csid: 51,
             Reply: "ProgressEvent(51,274,300,200,100,-307960,234,582330,8)"),
            (Npc: QC.Npc.OuterRakaznar.EffigyofSealing1, Csid: 52,
             Reply: "ProgressEvent(52,274,300,200,100,239663,663,250000,0)"),
            (Npc: QC.Npc.OuterRakaznar.EffigyofSealing2, Csid: 53,
             Reply: "ProgressEvent(53,274,300,200,100,289440,1681,568030,0)"),
        };
        for (int i = 0; i < 3; i++)
        {
            var (npc, csid, reply) = seals[i];
            int scale = S6Scales[i];
            var seal = S5Npc(d, S6Rakaznar, npc);
            int[] others = S6Scales.Where(k => k != scale).ToArray();
            Check($"c3 S6 newforce: {npc} {reply} without its scale ({scale}), even with the other two; with it " +
                  "nothing",
                  $"{reply}|{reply}|null",
                  $"{S6Reply(seal, S5F(id))}|{S6Reply(seal, S6K(id, others))}|{S6Reply(seal, S6K(id, scale))}");
            var fin = S5Find(d, S1Fin, S6Rakaznar, csid);
            string give = $"Player.GiveKeyItem({scale})";
            Check($"c3 S6 newforce: {csid}'s finish gives its scale, then HAVE_FOUND_SCALES with the count (no other " +
                  "scale: 1; one other: 2; both: 3 and SOOTHING_SIGH_FALLS)",
                  $"{give},Text.Special({S6Rakaznar}:HAVE_FOUND_SCALES,1)|" +
                  $"{give},Text.Special({S6Rakaznar}:HAVE_FOUND_SCALES,2)|" +
                  $"{give},Text.Special({S6Rakaznar}:HAVE_FOUND_SCALES,3)," +
                  $"Text.Special({S6Rakaznar}:SOOTHING_SIGH_FALLS)",
                  $"{S6Run(fin, S5F(id))}|{S6Run(fin, S6K(id, others[0]))}|{S6Run(fin, S6K(id, others))}");
        }
    }

    static void RunC3S6SacredSapling()
    {
        int id = QC.Mission.Soa.TheSacredSapling, next = QC.Mission.Soa.TreeGrafting;
        var d = S6Header("sacredsapling", new QC.Missions.Soa.TheSacredSapling(), QC.MissionKey.Soa.TheSacredSapling,
                         "scripts/missions/soa/4_3_3_The_Sacred_Sapling", $"////SoA/{next}");
        S6CurrentOnly("sacredsapling", d, id);
        Check("c3 S6 sacredsapling: Ploh Trishbahk a progressEvent 1528 (257, 0, 3, 0, 25163255, 6221159, 4095, 0); " +
              "Levil an event 165",
              "ProgressEvent(1528,257,0,3,0,25163255,6221159,4095,0)|Event(165)",
              $"{S6Ploh(d, S5F(id))}|{S6Levil(d, S5F(id))}");
        Check("c3 S6 sacredsapling: 1528's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S6East, 1528), id));
    }

    static void RunC3S6TreeGrafting()
    {
        int id = QC.Mission.Soa.TreeGrafting, next = QC.Mission.Soa.AShroudedCanopy;
        var d = S6Header("treegrafting", new QC.Missions.Soa.TreeGrafting(), QC.MissionKey.Soa.TreeGrafting,
                         "scripts/missions/soa/4_3_4_Tree_Grafting", $"////SoA/{next}");
        S6CurrentOnly("treegrafting", d, id);
        Check("c3 S6 treegrafting: Ploh Trishbahk a progressEvent 1530; Levil a progressEvent 160 (256, 0, 1, 1, 0, " +
              "0, 0, 4)",
              "ProgressEvent(1530)|ProgressEvent(160,256,0,1,1,0,0,0,4)",
              $"{S6Ploh(d, S5F(id))}|{S6Levil(d, S5F(id))}");
        Check("c3 S6 treegrafting: 160's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S6West, 160), id));
    }

    static void RunC3S6ShroudedCanopy()
    {
        int id = QC.Mission.Soa.AShroudedCanopy, next = QC.Mission.Soa.Leafallia;
        var d = S6Header("shroudedcanopy", new QC.Missions.Soa.AShroudedCanopy(), QC.MissionKey.Soa.AShroudedCanopy,
                         "scripts/missions/soa/4_3_5_A_Shrouded_Canopy", $"////SoA/{next}");
        S6CurrentOnly("shroudedcanopy", d, id);
        var zone = S5Find(d, S1Zone, S6Leaf);
        Check("c3 S6 shroudedcanopy: Levil a progressEvent 166; the Leafallia zone-in an event 2 (Status 0 and 1)",
              "ProgressEvent(166)|Event(2)|Event(2)",
              $"{S6Levil(d, S5F(id))}|{S6Reply(zone, S5F(id))}|{S6Reply(zone, S5V(id, "Status", 1))}");
        Check("c3 S6 shroudedcanopy: 2's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S6Leaf, 2), id));
    }

    static void RunC3S6Leafallia()
    {
        int id = QC.Mission.Soa.Leafallia, next = QC.Mission.Soa.RosulatiasPromise;
        var d = S6Header("leafallia", new QC.Missions.Soa.Leafallia(), QC.MissionKey.Soa.Leafallia,
                         "scripts/missions/soa/4_3_6_Leafallia", $"////SoA/{next}");
        S6CurrentOnly("leafallia", d, id);
        Check("c3 S6 leafallia: Levil a progressEvent 166; the Aged Stump a progressEvent 4 (281, 2955693, 1756, 0, " +
              "58029558, 583532, 4095, 131184)",
              "ProgressEvent(166)|ProgressEvent(4,281,2955693,1756,0,58029558,583532,4095,131184)",
              $"{S6Levil(d, S5F(id))}|{S6Reply(S5Npc(d, S6Leaf, QC.Npc.Leafallia.AgedStump), S5F(id))}");
        Check("c3 S6 leafallia: 4's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S6Leaf, 4), id));
    }

    static void RunC3S6Rosulatia()
    {
        int id = QC.Mission.Soa.RosulatiasPromise, next = QC.Mission.Soa.TheLightsland;
        int sapling = QC.KeyItem.WorldTreeSapling;
        var d = S6Header("rosulatia", new QC.Missions.Soa.RosulatiasPromise(), QC.MissionKey.Soa.RosulatiasPromise,
                         "scripts/missions/soa/4_3_7_Rosulatias_Promise", $"////SoA/{next}");
        S6CurrentOnly("rosulatia", d, id);
        Check("c3 S6 rosulatia: Levil a progressEvent 166; the Heroic Footprints a progressEvent 3 (0, 2957690, " +
              "1756, 0, 58029558, 583232, 4095, 131184)",
              "ProgressEvent(166)|ProgressEvent(3,0,2957690,1756,0,58029558,583232,4095,131184)",
              $"{S6Levil(d, S5F(id))}|" +
              $"{S6Reply(S5Npc(d, S6Leaf, QC.Npc.Leafallia.HeroicFootprints), S5F(id))}");
        Check("c3 S6 rosulatia: 3's update on option 1 sends updateEvent(3, 0, 1756, 0, 58029558, 583232, 4905, " +
              "131184); on 0 and 2 nothing",
              "|Player.UpdateEvent(3,0,1756,0,58029558,583232,4905,131184)|",
              S6Updates(S5Find(d, S1Upd, S6Leaf, 3), id, 3, 0, 1, 2));
        Check("c3 S6 rosulatia: 3's finish completes, then (complete true) takes the World Tree Sapling with " +
              "LOST_KEYITEM; complete false: nothing after it",
              $"Mission.Complete(),Player.DelKeyItem({sapling}),Text.Special({S6Leaf}:LOST_KEYITEM,{sapling})|" +
              "Mission.Complete()",
              S5Finish(S5Find(d, S1Fin, S6Leaf, 3), id));
    }

    static void RunC3S6Lightsland()
    {
        int id = QC.Mission.Soa.TheLightsland, next = QC.Mission.Soa.TheLightOfDawnComes;
        var d = S6Header("lightsland", new QC.Missions.Soa.TheLightsland(), QC.MissionKey.Soa.TheLightsland,
                         "scripts/missions/soa/4_3_8_The_Lightsland", $"////SoA/{next}");
        S6CurrentOnly("lightsland", d, id);
        const string first = "ProgressEvent(1529,257,16744959,-1024,0,0,1228,327,0)";
        const string again = "ProgressEvent(1531,257,23,2964,0,0,1999,1999,0)";
        Check("c3 S6 lightsland: Ploh Trishbahk a progressEvent 1529 (257, 16744959, MAX_UINT32 - 1023 as a signed " +
              "int, 0, 0, 1228, 327, 0) at Option 0, else 1531 (257, 23, 2964, 0, 0, 1999, 1999, 0) (Option 1 and 2)",
              $"{first}|{again}|{again}",
              string.Join("|", new[] { 0, 1, 2 }.Select(o => S6Ploh(d, S5V(id, "Option", o)))));
        Check("c3 S6 lightsland: Levil a progressEvent 166; the Heroic Footprints a progressEvent 5 (281, 0, 1756, " +
              "0, 58029558, 583232, 4095, 131184)",
              "ProgressEvent(166)|ProgressEvent(5,281,0,1756,0,58029558,583232,4095,131184)",
              $"{S6Levil(d, S5F(id))}|" +
              $"{S6Reply(S5Npc(d, S6Leaf, QC.Npc.Leafallia.HeroicFootprints), S5F(id))}");
        Check("c3 S6 lightsland: 1529's update on option 4 sends updateEvent(257, 0, 5, MAX_UINT32 - 1415568507, " +
              "MAX_UINT32 - 964509701 (signed), 201326591, 3, 4), on any other updateEvent(option) (0 to 3, 5)",
              "Player.UpdateEvent(0)|Player.UpdateEvent(1)|Player.UpdateEvent(2)|Player.UpdateEvent(3)|" +
              "Player.UpdateEvent(257,0,5,-1415568508,-964509702,201326591,3,4)|Player.UpdateEvent(5)",
              S6Updates(S5Find(d, S1Upd, S6East, 1529), id, 1529, 0, 1, 2, 3, 4, 5));
        Check("c3 S6 lightsland: 1531's update on option 4 sends updateEvent(257, 1, 2, 0, 0, 1999, 1999, 4), on any " +
              "other updateEvent(option) (0 to 3, 5)",
              "Player.UpdateEvent(0)|Player.UpdateEvent(1)|Player.UpdateEvent(2)|Player.UpdateEvent(3)|" +
              "Player.UpdateEvent(257,1,2,0,0,1999,1999,4)|Player.UpdateEvent(5)",
              S6Updates(S5Find(d, S1Upd, S6East, 1531), id, 1531, 0, 1, 2, 3, 4, 5));
        int[] items = { QC.Item.AdoulinsRefuge, QC.Item.YgnassResolve, QC.Item.ArcielasGrace };
        string Give(int option) => option >= 1 && option <= 3 ? $"Player.GiveItem({items[option - 1]})" :
            "Player.GiveItem(nil)";
        string Fin(int csid, int option, bool gives)
        {
            var f = S5F(id, option);
            f.GiveResult = gives;
            f.MainNumbers["EXP_RATE"] = 1.125;
            return S6Run(S5Find(d, S1Fin, S6East, csid), f);
        }
        const string exp = "Player.AddExp(563)"; // 500 * xi.settings.main.EXP_RATE 1.125, half away from zero
        string timer = $"Player.SetMissionVar(12,{next},Timer,8001)";
        // rewardItems[option]: options 1 to 3 the three items, 0 and 4 nil (npcUtil.giveItem of nil answers true)
        int[] opts = { 0, 1, 2, 3, 4 };
        Check("c3 S6 lightsland: 1529's finish gives rewardItems[option] (Adoulin's Refuge, Ygnas's Resolve, " +
              "Arciela's Grace for 1 to 3, nil else: giveItem answers true), and on true completes and sets The " +
              "Light of Dawn Comes' Timer to tomorrow (8001); then gives 500 exp at EXP_RATE (the Lua's nil " +
              "xi.settings.EXP_RATE raised there: fixed)",
              string.Join("|", opts.Select(o => $"{Give(o)},Mission.Complete(),{timer},{exp}")),
              string.Join("|", opts.Select(o => Fin(1529, o, true))));
        Check("c3 S6 lightsland: 1529's finish when the give fails (the bag full: options 1 to 3) sets Option 1, " +
              "then gives the exp all the same",
              string.Join("|", new[] { 1, 2, 3 }.Select(o => $"{Give(o)},Mission.SetVar(Option,1),{exp}")),
              string.Join("|", new[] { 1, 2, 3 }.Select(o => Fin(1529, o, false))));
        Check("c3 S6 lightsland: 1531's finish gives rewardItems[option] and on true completes and sets the Timer; " +
              "on false (options 1 to 3) nothing after the give; no exp",
              string.Join("|", opts.Select(o => $"{Give(o)},Mission.Complete(),{timer}")) + "|" +
              string.Join("|", new[] { 1, 2, 3 }.Select(Give)),
              string.Join("|", opts.Select(o => Fin(1531, o, true))) + "|" +
              string.Join("|", new[] { 1, 2, 3 }.Select(o => Fin(1531, o, false))));
    }

    static void RunC3S6LightOfDawn()
    {
        int id = QC.Mission.Soa.TheLightOfDawnComes, next = QC.Mission.Soa.CriesFromTheDeep;
        var d = S6Header("lightofdawn", new QC.Missions.Soa.TheLightOfDawnComes(),
                         QC.MissionKey.Soa.TheLightOfDawnComes, "scripts/missions/soa/4_3_9_The_Light_of_Dawn_Comes",
                         $"////SoA/{next}");
        S6CurrentOnly("lightofdawn", d, id);
        const string ready = "ProgressEvent(177,256,0,255,255,255,255,255,0)";
        Check("c3 S6 lightofdawn: Levil (day 8000) a progressEvent 177 (256, 0, 255, 255, 255, 255, 255, 0) with the " +
              "Timer 0, 7999 or 8000; an event 166 with 8001",
              $"{ready}|{ready}|{ready}|Event(166)",
              string.Join("|", new[] { 0, 7999, 8000, 8001 }.Select(t => S6Levil(d, S5V(id, "Timer", t)))));
        Check("c3 S6 lightofdawn: 177's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S6West, 177), id));
    }

    static void RunC3S6Cries()
    {
        int id = QC.Mission.Soa.CriesFromTheDeep, next = QC.Mission.Soa.SeedsOfDoubt;
        var d = S6Header("cries", new QC.Missions.Soa.CriesFromTheDeep(), QC.MissionKey.Soa.CriesFromTheDeep,
                         "scripts/missions/soa/4_4_0_Cries_from_the_Deep", $"////SoA/{next}");
        S6CurrentOnly("cries", d, id);
        var area = S5Find(d, S1Area, S6East, 1);
        const string cs = "ProgressEvent(1532,0,15827327,-704,579,89,207,1998,4)";
        Check("c3 S6 cries: Levil an event 180; trigger area 1 a progressEvent 1532 (0, 15827327, MAX_UINT32 - 703 " +
              "as a signed int, 579, 89, 207, 1998, 4) at Status 0 and 1",
              $"Event(180)|{cs}|{cs}",
              $"{S6Levil(d, S5F(id))}|{S6Reply(area, S5F(id))}|{S6Reply(area, S5V(id, "Status", 1))}");
        var zone = S5Find(d, S1Zone, S6East);
        Check("c3 S6 cries: the Eastern Adoulin zone-in an event 1550 at Status 1 only (0, 2 nothing)",
              "null|Event(1550)|null",
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(zone, S5V(id, "Status", s)))));
        Check("c3 S6 cries: 1532's finish sets Status 1, then sets the char in Eastern Adoulin (options 0 and 1)",
              $"Mission.SetVar(Status,1),Player.SetPos(91.751,-40,-63.998,127,{S6East})|" +
              $"Mission.SetVar(Status,1),Player.SetPos(91.751,-40,-63.998,127,{S6East})",
              S6Options(S5Find(d, S1Fin, S6East, 1532), id, 0, 1));
        Check("c3 S6 cries: 1550's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S6East, 1550), id));
    }

    static void RunC3S6Seeds()
    {
        int id = QC.Mission.Soa.SeedsOfDoubt, next = QC.Mission.Soa.TheTomatoesOfWrath;
        var d = S6Header("seeds", new QC.Missions.Soa.SeedsOfDoubt(), QC.MissionKey.Soa.SeedsOfDoubt,
                         "scripts/missions/soa/4_4_1_Seeds_of_Doubt", $"////SoA/{next}");
        S6CurrentOnly("seeds", d, id);
        Check("c3 S6 seeds: Levil an event 40 (256, 0, 1, 0, 0, 0, 4095, 4); Ploh Trishbahk a progressEvent 1540; " +
              "Chalvava a progressEvent 367 (258, 3033627, 1756, MAX_UINT32 - 6266 as a signed int, 20780, 121, " +
              "554049, 0)",
              "Event(40,256,0,1,0,0,0,4095,4)|ProgressEvent(1540)|" +
              "ProgressEvent(367,258,3033627,1756,-6267,20780,121,554049,0)",
              $"{S6Levil(d, S5F(id))}|{S6Ploh(d, S5F(id))}|" +
              $"{S6Reply(S5Npc(d, S6Rala, QC.Npc.RalaWaterways.Chalvava), S5F(id))}");
        Check("c3 S6 seeds: 367's finish completes, whatever complete answers",
              "Mission.Complete()|Mission.Complete()", S5Finish(S5Find(d, S1Fin, S6Rala, 367), id));
    }

    static void RunC3S6Tomatoes()
    {
        int id = QC.Mission.Soa.TheTomatoesOfWrath, next = QC.Mission.Soa.AGraveMistake;
        var d = S6Header("tomatoes", new QC.Missions.Soa.TheTomatoesOfWrath(), QC.MissionKey.Soa.TheTomatoesOfWrath,
                         "scripts/missions/soa/4_4_2_The_Tomatoes_of_Wrath", $"////SoA/{next}");
        S6CurrentOnly("tomatoes", d, id);
        const string ploh = "ProgressEvent(1533,257,935,127,0,4063,1999,1989,0)";
        Check("c3 S6 tomatoes: Levil an event 40 (256, 0, 255, 255, 255, 255, 255, 4); Ploh Trishbahk a " +
              "progressEvent 1533 (257, 935, 127, 0, 4063, 1999, 1989, 0) at Option 0 and 1",
              $"Event(40,256,0,255,255,255,255,255,4)|{ploh}|{ploh}",
              $"{S6Levil(d, S5F(id))}|{S6Ploh(d, S5F(id))}|{S6Ploh(d, S5V(id, "Option", 1))}");
        var chalvava = S5Npc(d, S6Rala, QC.Npc.RalaWaterways.Chalvava);
        Check("c3 S6 tomatoes: Chalvava a progressEvent 370 (258, 3033627, 1756, MAX_UINT32 - 6266 as a signed int, " +
              "20780, 121, 554049, 0) at Option 0 only (1, 2 nothing)",
              "ProgressEvent(370,258,3033627,1756,-6267,20780,121,554049,0)|null|null",
              string.Join("|", new[] { 0, 1, 2 }.Select(o => S6Reply(chalvava, S5V(id, "Option", o)))));
        Check("c3 S6 tomatoes: 370's finish sets Option 1 (options 0 and 1); 1533's finish completes, whatever " +
              "complete answers",
              "Mission.SetVar(Option,1)|Mission.SetVar(Option,1)|Mission.Complete()|Mission.Complete()",
              S6Options(S5Find(d, S1Fin, S6Rala, 370), id, 0, 1) + "|" +
              S5Finish(S5Find(d, S1Fin, S6East, 1533), id));
    }

    static void RunC3S6GraveMistake()
    {
        int id = QC.Mission.Soa.AGraveMistake, next = QC.Mission.Soa.AnEmergencyConvocation;
        int fuse = QC.KeyItem.BrokenFuse;
        var d = S6Header("gravemistake", new QC.Missions.Soa.AGraveMistake(), QC.MissionKey.Soa.AGraveMistake,
                         "scripts/missions/soa/4_4_3_A_Grave_Mistake", $"////SoA/{next}");
        S6CurrentOnly("gravemistake", d, id);
        Check("c3 S6 gravemistake: Levil an event 40 (256, 0, 0, 3, 1, 0, MAX_UINT32 as a signed int, 4)",
              "Event(40,256,0,0,3,1,0,-1,4)", S6Levil(d, S5F(id)));
        const string done = "ProgressEvent(1534,257,0,5,0,67108863,1081558,4095,0)";
        const string wait = "ProgressEvent(1541,257,16744959,-4096,0,4063,1999,1999,0)";
        Check("c3 S6 gravemistake: Ploh Trishbahk a progressEvent 1534 (257, 0, 5, 0, 67108863, 1081558, 4095, 0) at " +
              "Status 7 only, else 1541 (257, 16744959, MAX_UINT32 - 4095 as a signed int, 0, 4063, 1999, 1999, 0) " +
              "(Status 0, 3, 5, 6, 15)",
              $"{wait}|{wait}|{wait}|{wait}|{done}|{wait}",
              string.Join("|", new[] { 0, 3, 5, 6, 7, 15 }.Select(s => S6Ploh(d, S5V(id, "Status", s)))));
        Check("c3 S6 gravemistake: 1534's finish completes, then (complete true) takes the Broken Fuse with " +
              "LOST_KEYITEM and sets An Emergency Convocation's mustZone; complete false: nothing after it",
              $"Mission.Complete(),Player.DelKeyItem({fuse}),Text.Special({S6East}:LOST_KEYITEM,{fuse})," +
              $"Player.SetMissionMustZone(12,{next})|Mission.Complete()",
              S5Finish(S5Find(d, S1Fin, S6East, 1534), id));
        var sainene = S5Npc(d, S6Rala, QC.Npc.RalaWaterways.Sainene);
        Check("c3 S6 gravemistake: Sainene a progressEvent 372 while Status bit 0 is clear (Status 0, 6), else an " +
              "event 320 (Status 1, 7)",
              "ProgressEvent(372)|ProgressEvent(372)|Event(320)|Event(320)",
              string.Join("|", new[] { 0, 6, 1, 7 }.Select(s => S6Reply(sainene, S5V(id, "Status", s)))));
        var weir = S5Npc(d, S6Rala, QC.Npc.RalaWaterways.StoutWeir);
        Check("c3 S6 gravemistake: the Stout Weir a progressEvent 371 without the Broken Fuse, else an event 373",
              "ProgressEvent(371)|Event(373)", $"{S6Reply(weir, S5F(id))}|{S6Reply(weir, S6K(id, fuse))}");
        var overlook = S5Npc(d, S6Rala, QC.Npc.RalaWaterways.WaterwaysOverlook);
        string quick = $"MessageSpecial({S6Rala}:A_QUICK_GLANCE_REVEALS)";
        Check("c3 S6 gravemistake: the Waterways Overlook sets Status bit 1 while it is clear (Status 0, 5), then " +
              "answers the messageSpecial A_QUICK_GLANCE_REVEALS; with it set (Status 2, 7) the message only",
              $"{quick}/Mission.SetVarBit(Status,1)|{quick}/Mission.SetVarBit(Status,1)|{quick}/|{quick}/",
              string.Join("|", new[] { 0, 5, 2, 7 }.Select(s =>
                  overlook == null ? "no handler" : S2Both(overlook, S5V(id, "Status", s)))));
        Check("c3 S6 gravemistake: 371's finish sets Status bit 2, then gives the Broken Fuse; 372's sets bit 0 " +
              "(options 0 and 1)",
              $"Mission.SetVarBit(Status,2),Player.GiveKeyItem({fuse})|" +
              $"Mission.SetVarBit(Status,2),Player.GiveKeyItem({fuse})|" +
              "Mission.SetVarBit(Status,0)|Mission.SetVarBit(Status,0)",
              S6Options(S5Find(d, S1Fin, S6Rala, 371), id, 0, 1) + "|" +
              S6Options(S5Find(d, S1Fin, S6Rala, 372), id, 0, 1));
    }

    static void RunC3S6Convocation()
    {
        int id = QC.Mission.Soa.AnEmergencyConvocation, next = QC.Mission.Soa.BalamorTheDeathborneXol;
        var d = S6Header("convocation", new QC.Missions.Soa.AnEmergencyConvocation(),
                         QC.MissionKey.Soa.AnEmergencyConvocation,
                         "scripts/missions/soa/4_4_4_An_Emergency_Convocation", $"////SoA/{next}");
        S6CurrentOnly("convocation", d, id);
        var zoned = S5F(id);
        zoned.MissionMustZone = true;
        Check("c3 S6 convocation: Levil an event 40 (256, 0, 5, 975, 3551, 1487, 975, 4); Ploh Trishbahk a " +
              "progressEvent 1535 (0, 16744959, MAX_UINT32 - 1 as a signed int, 0, 4063, 1999, 1985, 0) without the " +
              "mustZone, 1542 (257, 0, 5, 0, 4061, 1999, 1999, 0) with it",
              "Event(40,256,0,5,975,3551,1487,975,4)|ProgressEvent(1535,0,16744959,-2,0,4063,1999,1985,0)|" +
              "ProgressEvent(1542,257,0,5,0,4061,1999,1999,0)",
              $"{S6Levil(d, S5F(id))}|{S6Ploh(d, S5F(id))}|{S6Ploh(d, zoned)}");
        var zone = S5Find(d, S1Zone, S6East);
        Check("c3 S6 convocation: the Eastern Adoulin zone-in an event 1551 at Status 1, 1552 at Status 2; at 0 and " +
              "3 nothing",
              "null|Event(1551)|Event(1552)|null",
              string.Join("|", new[] { 0, 1, 2, 3 }.Select(s => S6Reply(zone, S5V(id, "Status", s)))));
        Check("c3 S6 convocation: 1551's update on option 1 sends updateEvent(0, 0, 1, 975, 4063, 1999, 1999, 4); on " +
              "0 and 2 nothing",
              "|Player.UpdateEvent(0,0,1,975,4063,1999,1999,4)|",
              S6Updates(S5Find(d, S1Upd, S6East, 1551), id, 1551, 0, 1, 2));
        Check("c3 S6 convocation: 1535's finish sets Status 1 and 1551's Status 2, each then setting the char in " +
              "Eastern Adoulin (option 0; 1535 on 1 too)",
              $"Mission.SetVar(Status,1),Player.SetPos(91.751,-40,-63.998,127,{S6East})|" +
              $"Mission.SetVar(Status,1),Player.SetPos(91.751,-40,-63.998,127,{S6East})|" +
              $"Mission.SetVar(Status,2),Player.SetPos(91.751,-40,-63.998,127,{S6East})",
              S6Options(S5Find(d, S1Fin, S6East, 1535), id, 0, 1) + "|" +
              S6Options(S5Find(d, S1Fin, S6East, 1551), id, 0));
        Check("c3 S6 convocation: 1552's finish completes, then (complete true) sets Balamor the Deathborne Xol's " +
              "Timer to tomorrow (8001); complete false: nothing after it",
              $"Mission.Complete(),Player.SetMissionVar(12,{next},Timer,8001)|Mission.Complete()",
              S5Finish(S5Find(d, S1Fin, S6East, 1552), id));
    }
}
