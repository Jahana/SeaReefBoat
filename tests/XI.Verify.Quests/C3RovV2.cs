// XI.Verify.Quests -- quest rework C3 V2 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// RoV + TVR): The Voracious Resurgence 4-1 to 6-3 on C#. The twelve missions have no handler, so no trace sees their
// data: each mission's constant, key, LegacyPath and reward, the reward's next mission against the Lua file's text (in
// the tree, else as git's history last had it) resolved through scripts/globals/missions.lua, the one section on the
// current mission alone (not the one before or after, any status or level), and V1's 3-5 reward naming 4-1. The
// shared base's empty-reward arm is V1's check (C3RovV1.cs).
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
    internal static void RunC3RovV2()
    {
        Console.WriteLine("\n== c3 V2: The Voracious Resurgence 4-1 to 6-3 on C# ==");
        RunC3V2Data();
        RunC3V2Lua();
        RunC3V2Sections();
    }

    static MissionScript[] C3V2All() => new MissionScript[]
    {
        new T.BestServedCold(), new T.CorneliasCallToAction(), new T.NajaTheAmbitious(), new T.RaubahnTheBlue(),
        new T.GhatsadsQuandary(), new T.TheRevelation(), new T.TateeyasWorries(), new T.TheSeagullPhratrie(),
        new T.TheSeaSage(), new T.SkyMoonIncantrix(), new T.NiisLastStand(), new T.DanceOfTheTengu(),
    };

    // the TVR ids of the generated ids, in V2's order (4-1 to 6-3), and Raebrimm's Rebirth (7-1)
    static readonly int[] C3V2Ids =
    {
        QC.Mission.Tvr.BestServedCold, QC.Mission.Tvr.CorneliasCallToAction, QC.Mission.Tvr.NajaTheAmbitious,
        QC.Mission.Tvr.RaubahnTheBlue, QC.Mission.Tvr.GhatsadsQuandary, QC.Mission.Tvr.TheRevelation,
        QC.Mission.Tvr.TateeyasWorries, QC.Mission.Tvr.TheSeagullPhratrie, QC.Mission.Tvr.TheSeaSage,
        QC.Mission.Tvr.SkyMoonIncantrix, QC.Mission.Tvr.NiisLastStand, QC.Mission.Tvr.DanceOfTheTengu,
        QC.Mission.Tvr.RaebrimmsRebirth,
    };

    static void RunC3V2Data()
    {
        var all = C3V2All();
        string[] files =
        {
            "4_1_Best_Served_Cold", "4_2_Cornelias_Call_to_Action", "4_3_Naja_the_Ambitious", "4_4_Raubahn_the_Blue",
            "5_1_Ghatsads_Quandary", "5_2_The_Revelation", "5_3_Tateeyas_Worries", "5_4_The_Seagull_Phratrie",
            "5_5_The_Sea_Sage", "6_1_Sky_Moon_Incantrix", "6_2_Niis_Last_Stand", "6_3_Dance_of_the_Tengu",
        };
        Check("c3 V2 tvr: 12 missions: clean, each LegacyPath its Lua file's require name",
              string.Join(",", files.Select(f => $"|scripts/missions/tvr/{f}")),
              string.Join(",", all.Select(m => $"{string.Join(" | ", QuestScriptValidator.Validate(m.Compile()))}|" +
                  $"{m.LegacyPath}")));
        Check("c3 V2 tvr: the mission constants (log TVR, each Lua file's constant) and keys",
              "BEST_SERVED_COLD,CORNELIAS_CALL_TO_ACTION,NAJA_THE_AMBITIOUS,RAUBAHN_THE_BLUE,GHATSADS_QUANDARY," +
              "THE_REVELATION,TATEEYAS_WORRIES,THE_SEAGULL_PHRATRIE,THE_SEA_SAGE,SKY_MOON_INCANTRIX,NIIS_LAST_STAND," +
              "DANCE_OF_THE_TENGU|TVR|" +
              string.Join(",", new[]
              {
                  QC.MissionKey.Tvr.BestServedCold, QC.MissionKey.Tvr.CorneliasCallToAction,
                  QC.MissionKey.Tvr.NajaTheAmbitious, QC.MissionKey.Tvr.RaubahnTheBlue,
                  QC.MissionKey.Tvr.GhatsadsQuandary, QC.MissionKey.Tvr.TheRevelation,
                  QC.MissionKey.Tvr.TateeyasWorries, QC.MissionKey.Tvr.TheSeagullPhratrie,
                  QC.MissionKey.Tvr.TheSeaSage, QC.MissionKey.Tvr.SkyMoonIncantrix,
                  QC.MissionKey.Tvr.NiisLastStand, QC.MissionKey.Tvr.DanceOfTheTengu,
              }),
              string.Join(",", all.Select(m => m.ConstName)) + "|" +
              string.Join(",", all.Select(m => m.Log.ToString()).Distinct()) + "|" +
              string.Join(",", all.Select(m => m.Key)));
        // each Lua file's mission.reward: nextMission = { TVR, <the next one> }; nothing else
        Check("c3 V2 tvr: the rewards: the next TVR mission (15 to 26, Raebrimm's Rebirth after 6-3); no item, " +
              "key item, gil, bayld, exp, title, rank or item params",
              "TVR 15,TVR 16,TVR 17,TVR 18,TVR 19,TVR 20,TVR 21,TVR 22,TVR 23,TVR 24,TVR 25,TVR 26|True",
              string.Join(",", all.Select(m => m.Compile().Reward).Select(r => $"{r.NextLog} {r.NextMission}")) +
              "|" + all.Select(m => m.Compile().Reward).All(r =>
                  r.Item == null && r.Items == null && r.KeyItem == null && r.KeyItems == null && r.Gil == null &&
                  r.Bayld == null && r.Exp == null && r.Title == null && r.Rank == null && r.RankPoints == null &&
                  r.ItemParams == null));
        Check("c3 V2 tvr: the generated ids of 4-1 to 6-3 and Raebrimm's Rebirth; the TVR log 14",
              "14 15 16 17 18 19 20 21 22 23 24 25 26|14",
              string.Join(" ", C3V2Ids) + "|" + QC.MissionLog.Tvr);
        // V1's last mission hands on to V2's first: 3-5's reward is TVR 14, Best Served Cold's id, and that id's
        // mission is this branch's BestServedCold class
        var link = new T.OfKnightsAndOrcs().Compile().Reward;
        Check("c3 V2 tvr: 3-5 Of Knights and Orcs' reward names 4-1 Best Served Cold (TVR 14, this branch's class)",
              "TVR 14|BEST_SERVED_COLD",
              $"{link.NextLog} {link.NextMission}|" +
              string.Join(",", all.Where((m, i) => C3V2Ids[i] == link.NextMission).Select(m => m.ConstName)));
    }

    // the Lua side, read apart from the C#: each Lua file's text (the tree's, else git's last), its one section's
    // check and its reward's next mission, resolved to an id through missions.lua's TVR table
    static void RunC3V2Lua()
    {
        var all = C3V2All();
        string root = QuestsLuaRoot();
        if (root == null)
        {
            Bad("c3 V2 tvr: no csharp folder above the binaries (scripts/globals/quests.lua)");
            return;
        }
        var texts = LuaQuestTexts(root, all.Select(m => m.LegacyPath + ".lua"), out string gitError);
        if (gitError != null)
        {
            Bad("c3 V2 tvr: " + gitError);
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
            rows.Add($"{mine.Groups[1].Value}={luaThis}/{C3V2Ids[Array.IndexOf(all, m)]} " +
                     $"{next.Groups[1].Value}={luaNext}/{r.NextLog} {r.NextMission}");
        }
        Check("c3 V2 tvr: each Lua file (tree or git's history) makes this constant's Mission:new and holds one " +
              "section, the mission current, with no handler", "", string.Join(" ; ", problems));
        Check("c3 V2 tvr: each Lua file's constant and its reward's nextMission, resolved through missions.lua's " +
              "TVR table, against the generated id and the C# reward (TVR, the same id)",
              string.Join(",", Enumerable.Range(0, 12).Select(i =>
                  $"{all[i].ConstName}={i + 14}/{i + 14} " +
                  $"{(i < 11 ? all[i + 1].ConstName : "RAEBRIMMS_REBIRTH")}={i + 15}/TVR {i + 15}")),
              string.Join(",", rows));
    }

    static void RunC3V2Sections()
    {
        var all = C3V2All();
        Check("c3 V2 tvr: one section each, no handler; it holds with this mission current only (not the one " +
              "before, not the one after)",
              string.Join(",", all.Select(_ => "1 0 True False False")),
              string.Join(",", all.Select((m, i) =>
              {
                  var d = m.Compile();
                  var s = d.States[0];
                  int id = C3V2Ids[i];
                  return $"{d.States.Count} {s.Handlers.Count} {s.IsMissionMatch(C3V1Fake(id, id))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id - 1))} {s.IsMissionMatch(C3V1Fake(id, id + 1))}";
              })));
        Check("c3 V2 tvr: the section reads only the current mission (status 0 and 5, level 1 and 99)",
              string.Join(",", all.Select(_ => "True True True True")),
              string.Join(",", all.Select((m, i) =>
              {
                  var s = m.Compile().States[0];
                  int id = C3V2Ids[i];
                  return $"{s.IsMissionMatch(C3V1Fake(id, id))} {s.IsMissionMatch(C3V1Fake(id, id, status: 5))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id, level: 1))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id, level: 99))}";
              })));
    }
}
