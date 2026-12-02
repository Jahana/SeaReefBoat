// XI.Verify.Quests -- quest rework C3 V4 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// RoV + TVR): The Voracious Resurgence 10-1 to the Epilogue on C#, the log's last files. The ten missions have no
// handler, so no trace sees their data: each mission's constant, key, LegacyPath and reward (the Epilogue's empty, as
// the Lua's `mission.reward = {}`), the reward's next mission against the Lua file's text (git's history, the folder
// being gone) resolved through scripts/globals/missions.lua, the one section on the current mission alone (not the one
// before or after, any status or level), and V3's 9-4 reward naming 10-1. With the folder gone, the whole log: one
// TvrMission class per id of missions.lua's TVR table, each handing on to the id after it, the Epilogue to none, and
// no file left in scripts/missions/tvr (the tree's or git's).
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
    internal static void RunC3RovV4()
    {
        Console.WriteLine("\n== c3 V4: The Voracious Resurgence 10-1 to the Epilogue on C# ==");
        RunC3V4Data();
        RunC3V4Lua();
        RunC3V4Sections();
        RunC3V4Log();
    }

    static MissionScript[] C3V4All() => new MissionScript[]
    {
        new T.ToMovalpolos(), new T.MaghBihuOnTheProwl(), new T.Dazbogs101(), new T.KipdrixTheFaithful(),
        new T.DukeAllocessDecision(), new T.OdinsEye(), new T.MoglesseOblige(), new T.TheVoraciousBeast(),
        new T.YourDecision(), new T.Epilogue(),
    };

    // the TVR ids of the generated ids, in V4's order (10-1 to the Epilogue)
    static readonly int[] C3V4Ids =
    {
        QC.Mission.Tvr.ToMovalpolos, QC.Mission.Tvr.MaghBihuOnTheProwl, QC.Mission.Tvr.Dazbogs101,
        QC.Mission.Tvr.KipdrixTheFaithful, QC.Mission.Tvr.DukeAllocessDecision, QC.Mission.Tvr.OdinsEye,
        QC.Mission.Tvr.MoglesseOblige, QC.Mission.Tvr.TheVoraciousBeast, QC.Mission.Tvr.YourDecision,
        QC.Mission.Tvr.Epilogue,
    };

    // a reward's every field but the next mission, as one string: empty when none is set
    static string C3V4RewardRest(MissionReward r) =>
        $"{r.Item}{r.Items?.Length}{r.KeyItem}{r.KeyItems?.Length}{r.Gil}{r.Bayld}{r.Exp}{r.Title}{r.Rank}" +
        $"{r.RankPoints}{(r.ItemParams == null ? "" : "params")}";

    static void RunC3V4Data()
    {
        var all = C3V4All();
        string[] files =
        {
            "10_1_To_Movalpolos", "10_2_Magh_Bihu_on_the_Prowl", "10_3_101_Dazbogs", "10_4_Kipdrix_the_Faithful",
            "10_5_Duke_Allocess_Decision", "10_6_Odins_Eye", "11_1_Moglesse_Oblige", "11_2_The_Voracious_Beast",
            "11_3_Your_Decision", "Epilogue",
        };
        Check("c3 V4 tvr: 10 missions: clean, each LegacyPath its Lua file's require name",
              string.Join(",", files.Select(f => $"|scripts/missions/tvr/{f}")),
              string.Join(",", all.Select(m => $"{string.Join(" | ", QuestScriptValidator.Validate(m.Compile()))}|" +
                  $"{m.LegacyPath}")));
        Check("c3 V4 tvr: the mission constants (log TVR, each Lua file's constant) and keys",
              "TO_MOVALPOLOS,MAGH_BIHU_ON_THE_PROWL,DAZBOGS_101,KIPDRIX_THE_FAITHFUL,DUKE_ALLOCESS_DECISION," +
              "ODINS_EYE,MOGLESSE_OBLIGE,THE_VORACIOUS_BEAST,YOUR_DECISION,EPILOGUE|TVR|" +
              string.Join(",", new[]
              {
                  QC.MissionKey.Tvr.ToMovalpolos, QC.MissionKey.Tvr.MaghBihuOnTheProwl, QC.MissionKey.Tvr.Dazbogs101,
                  QC.MissionKey.Tvr.KipdrixTheFaithful, QC.MissionKey.Tvr.DukeAllocessDecision,
                  QC.MissionKey.Tvr.OdinsEye, QC.MissionKey.Tvr.MoglesseOblige, QC.MissionKey.Tvr.TheVoraciousBeast,
                  QC.MissionKey.Tvr.YourDecision, QC.MissionKey.Tvr.Epilogue,
              }),
              string.Join(",", all.Select(m => m.ConstName)) + "|" +
              string.Join(",", all.Select(m => m.Log.ToString()).Distinct()) + "|" +
              string.Join(",", all.Select(m => m.Key)));
        // each Lua file's mission.reward: nextMission = { TVR, <the next one> } and nothing else; the Epilogue's an
        // empty table (no next log, next mission 0)
        Check("c3 V4 tvr: the rewards: the next TVR mission (38 to 46, the Epilogue after 11-3), the Epilogue's " +
              "empty (no next log, next mission 0); no item, key item, gil, bayld, exp, title, rank or item params",
              "TVR 38,TVR 39,TVR 40,TVR 41,TVR 42,TVR 43,TVR 44,TVR 45,TVR 46, 0|True|True",
              string.Join(",", all.Select(m => m.Compile().Reward).Select(r => $"{r.NextLog} {r.NextMission}")) +
              "|" + all.All(m => m.Compile().Reward != null) +
              "|" + all.Select(m => m.Compile().Reward).All(r => C3V4RewardRest(r) == ""));
        Check("c3 V4 tvr: the generated ids of 10-1 to the Epilogue; the TVR log 14",
              "37 38 39 40 41 42 43 44 45 46|14",
              string.Join(" ", C3V4Ids) + "|" + QC.MissionLog.Tvr);
        // V3's last mission hands on to V4's first: 9-4's reward is TVR 37, To Movalpolos' id, and that id's mission
        // is this branch's ToMovalpolos class
        var link = new T.ThePrimeWeapons().Compile().Reward;
        Check("c3 V4 tvr: 9-4 The Prime Weapons' reward names 10-1 To Movalpolos (TVR 37, this branch's class)",
              "TVR 37|TO_MOVALPOLOS",
              $"{link.NextLog} {link.NextMission}|" +
              string.Join(",", all.Where((m, i) => C3V4Ids[i] == link.NextMission).Select(m => m.ConstName)));
    }

    // missions.lua's TVR table: CONST -> id (empty when the table is not found)
    static Dictionary<string, int> C3V4LuaTvrIds(string root)
    {
        string missions = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "scripts", "globals",
            "missions.lua"));
        int a = missions.IndexOf("[xi.mission.area[xi.mission.log_id.TVR]] =", StringComparison.Ordinal);
        int e = a < 0 ? -1 : missions.IndexOf('}', a);
        return a < 0 || e < 0
            ? new Dictionary<string, int>()
            : Regex.Matches(missions.Substring(a, e - a), @"^\s*([A-Z0-9_]+)\s*=\s*(\d+),", RegexOptions.Multiline)
                .ToDictionary(x => x.Groups[1].Value, x => int.Parse(x.Groups[2].Value));
    }

    // the Lua side, read apart from the C#: each Lua file's text (git's last: the folder is gone), its one section's
    // check and its reward (the next mission resolved to an id through missions.lua's TVR table; the Epilogue's the
    // empty table)
    static void RunC3V4Lua()
    {
        var all = C3V4All();
        string root = QuestsLuaRoot();
        if (root == null)
        {
            Bad("c3 V4 tvr: no csharp folder above the binaries (scripts/globals/quests.lua)");
            return;
        }
        var texts = LuaQuestTexts(root, all.Select(m => m.LegacyPath + ".lua"), out string gitError);
        if (gitError != null)
        {
            Bad("c3 V4 tvr: " + gitError);
            return;
        }
        var luaIds = C3V4LuaTvrIds(root);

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
            bool empty = t.Contains("mission.reward = {}", StringComparison.Ordinal);
            int nexts = Regex.Matches(t, @"nextMission").Count;
            int checks = Regex.Matches(t, @"check = function").Count;
            bool current = t.Contains("return currentMission == mission.missionId", StringComparison.Ordinal);
            bool handlers = Regex.IsMatch(t, @"\[xi\.zone\.|onZoneIn|onTrigger|onEvent|onTrade|onMob");
            // a reward is either one nextMission or the empty table, never both
            bool reward = next.Success ? !empty && nexts == 1 : empty && nexts == 0;
            if (!mine.Success || !reward || checks != 1 || !current || handlers)
                problems.Add($"{m.LegacyPath}: mine {mine.Success} next {next.Success} empty {empty} checks " +
                             $"{checks} current {current} handlers {handlers}");
            if (!mine.Success) continue;
            var r = m.Compile().Reward;
            int luaThis = luaIds.TryGetValue(mine.Groups[1].Value, out int x1) ? x1 : -1;
            string luaNext = next.Success
                ? $"{next.Groups[1].Value}={(luaIds.TryGetValue(next.Groups[1].Value, out int x2) ? x2 : -1)}"
                : empty ? "{}" : "?";
            rows.Add($"{mine.Groups[1].Value}={luaThis}/{C3V4Ids[Array.IndexOf(all, m)]} " +
                     $"{luaNext}/{r.NextLog} {r.NextMission}");
        }
        Check("c3 V4 tvr: each Lua file (git's history) makes this constant's Mission:new and holds one section, " +
              "the mission current, with no handler, and one nextMission or (the Epilogue) the empty reward table",
              "", string.Join(" ; ", problems));
        Check("c3 V4 tvr: each Lua file's constant and its reward's nextMission, resolved through missions.lua's " +
              "TVR table, against the generated id and the C# reward (TVR, the same id; the Epilogue's {}: none, 0)",
              string.Join(",", Enumerable.Range(0, 10).Select(i =>
                  $"{all[i].ConstName}={i + 37}/{i + 37} " +
                  (i < 9 ? $"{all[i + 1].ConstName}={i + 38}/TVR {i + 38}" : "{}/ 0"))),
              string.Join(",", rows));
    }

    static void RunC3V4Sections()
    {
        var all = C3V4All();
        Check("c3 V4 tvr: one section each, no handler; it holds with this mission current only (not the one " +
              "before, not the one after)",
              string.Join(",", all.Select(_ => "1 0 True False False")),
              string.Join(",", all.Select((m, i) =>
              {
                  var d = m.Compile();
                  var s = d.States[0];
                  int id = C3V4Ids[i];
                  return $"{d.States.Count} {s.Handlers.Count} {s.IsMissionMatch(C3V1Fake(id, id))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id - 1))} {s.IsMissionMatch(C3V1Fake(id, id + 1))}";
              })));
        Check("c3 V4 tvr: the section reads only the current mission (status 0 and 5, level 1 and 99)",
              string.Join(",", all.Select(_ => "True True True True")),
              string.Join(",", all.Select((m, i) =>
              {
                  var s = m.Compile().States[0];
                  int id = C3V4Ids[i];
                  return $"{s.IsMissionMatch(C3V1Fake(id, id))} {s.IsMissionMatch(C3V1Fake(id, id, status: 5))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id, level: 1))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id, level: 99))}";
              })));
    }

    // the whole log, now that its folder is gone: XI.QuestContent's TvrMission classes against missions.lua's TVR
    // table, the reward chain, and scripts/missions/tvr empty in the tree and in git
    static void RunC3V4Log()
    {
        string root = QuestsLuaRoot();
        if (root == null)
        {
            Bad("c3 V4 tvr: no csharp folder above the binaries (scripts/globals/quests.lua)");
            return;
        }
        var luaIds = C3V4LuaTvrIds(root);
        var classes = typeof(QC.Zone).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(T.TvrMission).IsAssignableFrom(t))
            .Select(t => (MissionScript)Activator.CreateInstance(t))
            .OrderBy(m => luaIds.TryGetValue(m.ConstName, out int id) ? id : -1)
            .ToList();
        var ids = classes.Select(m => luaIds.TryGetValue(m.ConstName, out int id) ? id : -1).ToList();
        Check("c3 V4 tvr: XI.QuestContent's TvrMission classes: one per id of missions.lua's TVR table (47, 0 to " +
              "46), all of log TVR, every key once",
              $"47|47|{string.Join(" ", Enumerable.Range(0, 47))}|TVR|47",
              $"{luaIds.Count}|{classes.Count}|{string.Join(" ", ids)}|" +
              string.Join(",", classes.Select(m => m.Log.ToString()).Distinct()) + "|" +
              classes.Select(m => m.Key).Distinct().Count());
        // each class hands on to the id after it, the last (the Epilogue) to none
        Check("c3 V4 tvr: the reward chain over the log: each TVR mission's next is the id after it (TVR 1 to 46), " +
              "the Epilogue's none, and no reward sets anything else",
              string.Join(",", Enumerable.Range(0, 47).Select(i => i < 46 ? $"TVR {i + 1}" : " 0")) + "|True",
              string.Join(",", classes.Select(m => m.Compile().Reward).Select(r => $"{r.NextLog} {r.NextMission}")) +
              "|" + classes.Select(m => m.Compile().Reward).All(r => C3V4RewardRest(r) == ""));
        string tracked = GitTrackedFiles(root, "scripts/missions/tvr", out bool ok);
        bool folder = System.IO.Directory.Exists(System.IO.Path.Combine(root, "scripts", "missions", "tvr"));
        Check("c3 V4 tvr: scripts/missions/tvr is gone: no folder in the tree, no file git tracks there",
              "False|True|", $"{folder}|{ok}|{tracked}");
    }
}
