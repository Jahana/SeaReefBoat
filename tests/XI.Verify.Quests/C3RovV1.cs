// XI.Verify.Quests -- quest rework C3 V1 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// RoV + TVR): The Voracious Resurgence 1-1 to 3-5 on C#. The fourteen missions have no handler, so no trace sees
// their data: each mission's constant, key, LegacyPath and reward, the reward's next mission against the Lua file's
// text (in the tree, else as git's history last had it) resolved through scripts/globals/missions.lua, the one section
// on the current mission alone (not the one before or after, any status or level), and the shared base's empty-reward
// arm (the Epilogue's, which V4 ports).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using T = XI.QuestContent.Missions.Tvr;

internal static partial class Program
{
    internal static void RunC3RovV1()
    {
        Console.WriteLine("\n== c3 V1: The Voracious Resurgence 1-1 to 3-5 on C# ==");
        RunC3V1Data();
        RunC3V1Lua();
        RunC3V1Sections();
        RunC3V1Base();
    }

    static MissionScript[] C3V1All() => new MissionScript[]
    {
        new T.TheVoraciousResurgence(), new T.TheGloomPhantomsApproach(), new T.TheBrygidCup(),
        new T.TheDestinyDestroyers(), new T.KupipisDilemma(), new T.TheCardiansDuty(), new T.ZhuuBuxusGambit(),
        new T.StarOnionFortune(), new T.TheDollWhisperer(), new T.DancingPrince(), new T.ClaidiesConcern(),
        new T.CurillaUnleashed(), new T.RunExcenmilleRun(), new T.OfKnightsAndOrcs(),
    };

    // a fake on one TVR mission: the TVR current, its status, the main level
    static Fake C3V1Fake(int id, int current, int status = 0, int level = 75)
    {
        var f = new Fake { ThisMission = (MissionLog.TVR, id), MainLevel = level };
        f.CurrentMissions[QC.MissionLog.Tvr] = current;
        f.MissionStatuses[QC.MissionLog.Tvr] = status;
        return f;
    }

    // the TVR ids of the generated ids, in V1's order (1-1 to 3-5), and Best Served Cold (4-1)
    static readonly int[] C3V1Ids =
    {
        QC.Mission.Tvr.TheVoraciousResurgence, QC.Mission.Tvr.TheGloomPhantomsApproach, QC.Mission.Tvr.TheBrygidCup,
        QC.Mission.Tvr.TheDestinyDestroyers, QC.Mission.Tvr.KupipisDilemma, QC.Mission.Tvr.TheCardiansDuty,
        QC.Mission.Tvr.ZhuuBuxusGambit, QC.Mission.Tvr.StarOnionFortune, QC.Mission.Tvr.TheDollWhisperer,
        QC.Mission.Tvr.DancingPrince, QC.Mission.Tvr.ClaidiesConcern, QC.Mission.Tvr.CurillaUnleashed,
        QC.Mission.Tvr.RunExcenmilleRun, QC.Mission.Tvr.OfKnightsAndOrcs, QC.Mission.Tvr.BestServedCold,
    };

    static void RunC3V1Data()
    {
        var all = C3V1All();
        string[] files =
        {
            "1_1_The_Voracious_Resurgence", "1_2_The_Gloom_Phantoms_Approach", "1_3_The_Brygid_Cup",
            "1_4_The_Destiny_Destroyers", "2_1_Kupipis_Dilemma", "2_2_The_Cardians_Duty", "2_3_Zhuu_Buxus_Gambit",
            "2_4_Star_Onion_Fortune", "2_5_The_Doll_Whisperer", "3_1_Dancing_Prince", "3_2_Claidies_Concern",
            "3_3_Curilla_Unleashed", "3_4_Run_Excenmille_Run", "3_5_Of_Knights_and_Orcs",
        };
        Check("c3 V1 tvr: 14 missions: clean, each LegacyPath its Lua file's require name",
              string.Join(",", files.Select(f => $"|scripts/missions/tvr/{f}")),
              string.Join(",", all.Select(m => $"{string.Join(" | ", QuestScriptValidator.Validate(m.Compile()))}|" +
                  $"{m.LegacyPath}")));
        Check("c3 V1 tvr: the mission constants (log TVR, each Lua file's constant) and keys",
              "THE_VORACIOUS_RESURGENCE,THE_GLOOM_PHANTOMS_APPROACH,THE_BRYGID_CUP,THE_DESTINY_DESTROYERS," +
              "KUPIPIS_DILEMMA,THE_CARDIANS_DUTY,ZHUU_BUXUS_GAMBIT,STAR_ONION_FORTUNE,THE_DOLL_WHISPERER," +
              "DANCING_PRINCE,CLAIDIES_CONCERN,CURILLA_UNLEASHED,RUN_EXCENMILLE_RUN,OF_KNIGHTS_AND_ORCS|TVR|" +
              string.Join(",", new[]
              {
                  QC.MissionKey.Tvr.TheVoraciousResurgence, QC.MissionKey.Tvr.TheGloomPhantomsApproach,
                  QC.MissionKey.Tvr.TheBrygidCup, QC.MissionKey.Tvr.TheDestinyDestroyers,
                  QC.MissionKey.Tvr.KupipisDilemma, QC.MissionKey.Tvr.TheCardiansDuty,
                  QC.MissionKey.Tvr.ZhuuBuxusGambit, QC.MissionKey.Tvr.StarOnionFortune,
                  QC.MissionKey.Tvr.TheDollWhisperer, QC.MissionKey.Tvr.DancingPrince,
                  QC.MissionKey.Tvr.ClaidiesConcern, QC.MissionKey.Tvr.CurillaUnleashed,
                  QC.MissionKey.Tvr.RunExcenmilleRun, QC.MissionKey.Tvr.OfKnightsAndOrcs,
              }),
              string.Join(",", all.Select(m => m.ConstName)) + "|" +
              string.Join(",", all.Select(m => m.Log.ToString()).Distinct()) + "|" +
              string.Join(",", all.Select(m => m.Key)));
        // each Lua file's mission.reward: nextMission = { TVR, <the next one> }; nothing else
        Check("c3 V1 tvr: the rewards: the next TVR mission (1 to 14, Best Served Cold after 3-5); no item, key " +
              "item, gil, bayld, exp, title or rank",
              "TVR 1,TVR 2,TVR 3,TVR 4,TVR 5,TVR 6,TVR 7,TVR 8,TVR 9,TVR 10,TVR 11,TVR 12,TVR 13,TVR 14|True",
              string.Join(",", all.Select(m => m.Compile().Reward).Select(r => $"{r.NextLog} {r.NextMission}")) +
              "|" + all.Select(m => m.Compile().Reward).All(r =>
                  r.Item == null && r.Items == null && r.KeyItem == null && r.KeyItems == null && r.Gil == null &&
                  r.Bayld == null && r.Exp == null && r.Title == null && r.Rank == null && r.RankPoints == null &&
                  r.ItemParams == null));
        Check("c3 V1 tvr: the generated ids of 1-1 to 3-5 and Best Served Cold; the TVR log 14",
              "0 1 2 3 4 5 6 7 8 9 10 11 12 13 14|14",
              string.Join(" ", C3V1Ids) + "|" + QC.MissionLog.Tvr);
    }

    // the Lua side, read apart from the C#: each Lua file's text (the tree's, else git's last), its one section's
    // check and its reward's next mission, resolved to an id through missions.lua's TVR table
    static void RunC3V1Lua()
    {
        var all = C3V1All();
        string root = QuestsLuaRoot();
        if (root == null)
        {
            Bad("c3 V1 tvr: no csharp folder above the binaries (scripts/globals/quests.lua)");
            return;
        }
        var texts = LuaQuestTexts(root, all.Select(m => m.LegacyPath + ".lua"), out string gitError);
        if (gitError != null)
        {
            Bad("c3 V1 tvr: " + gitError);
            return;
        }
        string missions = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "scripts", "globals",
            "missions.lua"));
        int a = missions.IndexOf("[xi.mission.area[xi.mission.log_id.TVR]] =", StringComparison.Ordinal);
        int e = a < 0 ? -1 : missions.IndexOf('}', a);
        var luaIds = a < 0 || e < 0
            ? new Dictionary<string, int>()
            : Regex.Matches(missions.Substring(a, e - a), @"^\s*([A-Z0-9_]+)\s*=\s*(\d+),", RegexOptions.Multiline)
                .ToDictionary(x => x.Groups[1].Value, x => int.Parse(x.Groups[2].Value));

        var rows = new List<string>();
        var problems = new List<string>();
        foreach (var m in all)
        {
            if (!texts.TryGetValue(m.LegacyPath + ".lua", out string t))
            {
                problems.Add($"{m.LegacyPath}: no text");
                continue;
            }
            var mine = Regex.Match(t, @"Mission:new\(xi\.mission\.log_id\.TVR, xi\.mission\.id\.tvr\.(\w+)\)");
            var next = Regex.Match(t,
                @"nextMission = \{ xi\.mission\.log_id\.TVR, xi\.mission\.id\.tvr\.(\w+) \}");
            int checks = Regex.Matches(t, @"check = function").Count;
            bool current = t.Contains("return currentMission == mission.missionId", StringComparison.Ordinal);
            bool handlers = Regex.IsMatch(t, @"\[xi\.zone\.|onZoneIn|onTrigger|onEvent|onTrade|onMob");
            if (!mine.Success || !next.Success || checks != 1 || !current || handlers)
                problems.Add($"{m.LegacyPath}: mine {mine.Success} next {next.Success} checks {checks} " +
                             $"current {current} handlers {handlers}");
            if (!mine.Success || !next.Success) continue;
            var r = m.Compile().Reward;
            int luaThis = luaIds.TryGetValue(mine.Groups[1].Value, out int x1) ? x1 : -1;
            int luaNext = luaIds.TryGetValue(next.Groups[1].Value, out int x2) ? x2 : -1;
            rows.Add($"{mine.Groups[1].Value}={luaThis}/{C3V1Ids[Array.IndexOf(all, m)]} " +
                     $"{next.Groups[1].Value}={luaNext}/{r.NextLog} {r.NextMission}");
        }
        Check("c3 V1 tvr: each Lua file (tree or git's history) makes this constant's Mission:new and holds one " +
              "section, the mission current, with no handler", "", string.Join(" ; ", problems));
        Check("c3 V1 tvr: each Lua file's constant and its reward's nextMission, resolved through missions.lua's " +
              "TVR table, against the generated id and the C# reward (TVR, the same id)",
              string.Join(",", Enumerable.Range(0, 14).Select(i =>
                  $"{all[i].ConstName}={i}/{i} {(i < 13 ? all[i + 1].ConstName : "BEST_SERVED_COLD")}={i + 1}/TVR " +
                  $"{i + 1}")),
              string.Join(",", rows));
    }

    static void RunC3V1Sections()
    {
        var all = C3V1All();
        const int none = 65535;
        Check("c3 V1 tvr: one section each, no handler; it holds with this mission current only (not the one " +
              "before (none before 1-1), not the one after)",
              string.Join(",", all.Select(_ => "1 0 True False False")),
              string.Join(",", all.Select((m, i) =>
              {
                  var d = m.Compile();
                  var s = d.States[0];
                  int id = C3V1Ids[i];
                  return $"{d.States.Count} {s.Handlers.Count} {s.IsMissionMatch(C3V1Fake(id, id))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id == 0 ? none : id - 1))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id + 1))}";
              })));
        Check("c3 V1 tvr: the section reads only the current mission (status 0 and 5, level 1 and 99)",
              string.Join(",", all.Select(_ => "True True True True")),
              string.Join(",", all.Select((m, i) =>
              {
                  var s = m.Compile().States[0];
                  int id = C3V1Ids[i];
                  return $"{s.IsMissionMatch(C3V1Fake(id, id))} {s.IsMissionMatch(C3V1Fake(id, id, status: 5))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id, level: 1))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id, level: 99))}";
              })));
    }

    // a TvrMission with the Lua's empty reward table (the Epilogue's form); the test's own, so no content lists it
    sealed class C3V1EmptyReward : T.TvrMission
    {
        public C3V1EmptyReward() : base("EPILOGUE", null) { }
        public override string LegacyPath => "scripts/missions/tvr/Epilogue";
    }

    static void RunC3V1Base()
    {
        string got;
        try
        {
            var d = new C3V1EmptyReward().Compile();
            var r = d.Reward;
            got = $"{r != null} {r?.NextLog} {r?.NextMission} {r?.Item}{r?.KeyItem}{r?.Gil}{r?.Bayld}{r?.Exp}" +
                  $"{r?.Title}{r?.Rank}{r?.RankPoints}{r?.Items?.Length}{r?.KeyItems?.Length}{r?.ItemParams != null}|{d.States.Count} " +
                  $"{d.States[0].Handlers.Count}";
        }
        catch (Exception ex)
        {
            got = "threw " + ex.GetType().Name;
        }
        Check("c3 V1 tvr: the base with no next mission (the Lua's empty reward table): an empty reward (no next " +
              "log, next mission 0, nothing else), one section with no handler",
              "True  0 False|1 0", got);
    }
}
