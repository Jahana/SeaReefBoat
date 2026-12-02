// XI.Verify.Quests -- quest rework C3 V3 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// RoV + TVR): The Voracious Resurgence 7-1 to 9-4 on C#. The eleven missions have no handler, so no trace sees their
// data: each mission's constant, key, LegacyPath and reward, the reward's next mission against the Lua file's text (in
// the tree, else as git's history last had it) resolved through scripts/globals/missions.lua, the one section on the
// current mission alone (not the one before or after, any status or level), and V2's 6-3 reward naming 7-1. The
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
    internal static void RunC3RovV3()
    {
        Console.WriteLine("\n== c3 V3: The Voracious Resurgence 7-1 to 9-4 on C# ==");
        RunC3V3Data();
        RunC3V3Lua();
        RunC3V3Sections();
    }

    static MissionScript[] C3V3All() => new MissionScript[]
    {
        new T.RaebrimmsRebirth(), new T.UranMafranOfTheMaelstrom(), new T.KoruMorusHypothesis(),
        new T.AltenniaBurnsBright(), new T.MaatOnTheRampage(), new T.NotJustAPrettyFace(), new T.DelkfuttTheGreat(),
        new T.OshashasViolation(), new T.PhantasmicHeroes(), new T.SkokkrUndrbornsTemptation(),
        new T.ThePrimeWeapons(),
    };

    // the TVR ids of the generated ids, in V3's order (7-1 to 9-4), and To Movalpolos (10-1)
    static readonly int[] C3V3Ids =
    {
        QC.Mission.Tvr.RaebrimmsRebirth, QC.Mission.Tvr.UranMafranOfTheMaelstrom, QC.Mission.Tvr.KoruMorusHypothesis,
        QC.Mission.Tvr.AltenniaBurnsBright, QC.Mission.Tvr.MaatOnTheRampage, QC.Mission.Tvr.NotJustAPrettyFace,
        QC.Mission.Tvr.DelkfuttTheGreat, QC.Mission.Tvr.OshashasViolation, QC.Mission.Tvr.PhantasmicHeroes,
        QC.Mission.Tvr.SkokkrUndrbornsTemptation, QC.Mission.Tvr.ThePrimeWeapons, QC.Mission.Tvr.ToMovalpolos,
    };

    static void RunC3V3Data()
    {
        var all = C3V3All();
        string[] files =
        {
            "7_1_Raebrimms_Rebirth", "7_2_Uran_Mafran_of_the_Maelstrom", "7_3_Koru_Morus_Hypothesis",
            "7_4_Altennia_Burns_Bright", "8_1_Maat_on_the_Rampage", "8_2_Not_Just_a_Pretty_Face",
            "8_3_Delkfutt_the_Great", "9_1_Oshasha_Violation", "9_2_Phantasmic_Heroes",
            "9_3_Skokkr_Undrborns_Temptation", "9_4_The_Prime_Weapons",
        };
        Check("c3 V3 tvr: 11 missions: clean, each LegacyPath its Lua file's require name",
              string.Join(",", files.Select(f => $"|scripts/missions/tvr/{f}")),
              string.Join(",", all.Select(m => $"{string.Join(" | ", QuestScriptValidator.Validate(m.Compile()))}|" +
                  $"{m.LegacyPath}")));
        Check("c3 V3 tvr: the mission constants (log TVR, each Lua file's constant) and keys",
              "RAEBRIMMS_REBIRTH,URAN_MAFRAN_OF_THE_MAELSTROM,KORU_MORUS_HYPOTHESIS,ALTENNIA_BURNS_BRIGHT," +
              "MAAT_ON_THE_RAMPAGE,NOT_JUST_A_PRETTY_FACE,DELKFUTT_THE_GREAT,OSHASHAS_VIOLATION,PHANTASMIC_HEROES," +
              "SKOKKR_UNDRBORNS_TEMPTATION,THE_PRIME_WEAPONS|TVR|" +
              string.Join(",", new[]
              {
                  QC.MissionKey.Tvr.RaebrimmsRebirth, QC.MissionKey.Tvr.UranMafranOfTheMaelstrom,
                  QC.MissionKey.Tvr.KoruMorusHypothesis, QC.MissionKey.Tvr.AltenniaBurnsBright,
                  QC.MissionKey.Tvr.MaatOnTheRampage, QC.MissionKey.Tvr.NotJustAPrettyFace,
                  QC.MissionKey.Tvr.DelkfuttTheGreat, QC.MissionKey.Tvr.OshashasViolation,
                  QC.MissionKey.Tvr.PhantasmicHeroes, QC.MissionKey.Tvr.SkokkrUndrbornsTemptation,
                  QC.MissionKey.Tvr.ThePrimeWeapons,
              }),
              string.Join(",", all.Select(m => m.ConstName)) + "|" +
              string.Join(",", all.Select(m => m.Log.ToString()).Distinct()) + "|" +
              string.Join(",", all.Select(m => m.Key)));
        // each Lua file's mission.reward: nextMission = { TVR, <the next one> }; nothing else
        Check("c3 V3 tvr: the rewards: the next TVR mission (27 to 37, To Movalpolos after 9-4); no item, " +
              "key item, gil, bayld, exp, title, rank or item params",
              "TVR 27,TVR 28,TVR 29,TVR 30,TVR 31,TVR 32,TVR 33,TVR 34,TVR 35,TVR 36,TVR 37|True",
              string.Join(",", all.Select(m => m.Compile().Reward).Select(r => $"{r.NextLog} {r.NextMission}")) +
              "|" + all.Select(m => m.Compile().Reward).All(r =>
                  r.Item == null && r.Items == null && r.KeyItem == null && r.KeyItems == null && r.Gil == null &&
                  r.Bayld == null && r.Exp == null && r.Title == null && r.Rank == null && r.RankPoints == null &&
                  r.ItemParams == null));
        Check("c3 V3 tvr: the generated ids of 7-1 to 9-4 and To Movalpolos; the TVR log 14",
              "26 27 28 29 30 31 32 33 34 35 36 37|14",
              string.Join(" ", C3V3Ids) + "|" + QC.MissionLog.Tvr);
        // V2's last mission hands on to V3's first: 6-3's reward is TVR 26, Raebrimm's Rebirth's id, and that id's
        // mission is this branch's RaebrimmsRebirth class
        var link = new T.DanceOfTheTengu().Compile().Reward;
        Check("c3 V3 tvr: 6-3 Dance of the Tengu's reward names 7-1 Raebrimm's Rebirth (TVR 26, this branch's class)",
              "TVR 26|RAEBRIMMS_REBIRTH",
              $"{link.NextLog} {link.NextMission}|" +
              string.Join(",", all.Where((m, i) => C3V3Ids[i] == link.NextMission).Select(m => m.ConstName)));
    }

    // the Lua side, read apart from the C#: each Lua file's text (the tree's, else git's last), its one section's
    // check and its reward's next mission, resolved to an id through missions.lua's TVR table
    static void RunC3V3Lua()
    {
        var all = C3V3All();
        string root = QuestsLuaRoot();
        if (root == null)
        {
            Bad("c3 V3 tvr: no csharp folder above the binaries (scripts/globals/quests.lua)");
            return;
        }
        var texts = LuaQuestTexts(root, all.Select(m => m.LegacyPath + ".lua"), out string gitError);
        if (gitError != null)
        {
            Bad("c3 V3 tvr: " + gitError);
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
            rows.Add($"{mine.Groups[1].Value}={luaThis}/{C3V3Ids[Array.IndexOf(all, m)]} " +
                     $"{next.Groups[1].Value}={luaNext}/{r.NextLog} {r.NextMission}");
        }
        Check("c3 V3 tvr: each Lua file (tree or git's history) makes this constant's Mission:new and holds one " +
              "section, the mission current, with no handler", "", string.Join(" ; ", problems));
        Check("c3 V3 tvr: each Lua file's constant and its reward's nextMission, resolved through missions.lua's " +
              "TVR table, against the generated id and the C# reward (TVR, the same id)",
              string.Join(",", Enumerable.Range(0, 11).Select(i =>
                  $"{all[i].ConstName}={i + 26}/{i + 26} " +
                  $"{(i < 10 ? all[i + 1].ConstName : "TO_MOVALPOLOS")}={i + 27}/TVR {i + 27}")),
              string.Join(",", rows));
    }

    static void RunC3V3Sections()
    {
        var all = C3V3All();
        Check("c3 V3 tvr: one section each, no handler; it holds with this mission current only (not the one " +
              "before, not the one after)",
              string.Join(",", all.Select(_ => "1 0 True False False")),
              string.Join(",", all.Select((m, i) =>
              {
                  var d = m.Compile();
                  var s = d.States[0];
                  int id = C3V3Ids[i];
                  return $"{d.States.Count} {s.Handlers.Count} {s.IsMissionMatch(C3V1Fake(id, id))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id - 1))} {s.IsMissionMatch(C3V1Fake(id, id + 1))}";
              })));
        Check("c3 V3 tvr: the section reads only the current mission (status 0 and 5, level 1 and 99)",
              string.Join(",", all.Select(_ => "True True True True")),
              string.Join(",", all.Select((m, i) =>
              {
                  var s = m.Compile().States[0];
                  int id = C3V3Ids[i];
                  return $"{s.IsMissionMatch(C3V1Fake(id, id))} {s.IsMissionMatch(C3V1Fake(id, id, status: 5))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id, level: 1))} " +
                         $"{s.IsMissionMatch(C3V1Fake(id, id, level: 99))}";
              })));
    }
}
