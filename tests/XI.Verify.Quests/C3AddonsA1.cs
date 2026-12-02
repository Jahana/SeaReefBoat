// XI.Verify.Quests -- quest rework C3 A1 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// Add-ons): A Crystalline Prophecy 1-12 and its fight, Qu'Bia Arena's Those Who Lurk in Shadows, on C#, one fake check
// per arm no packet shows, as the Lua files had them: each section check on its operands, each reply's kind, the
// update's two flags on each part of their tests, the rewards no handler gives (missions 2-12 have no handler), the
// battlefield's fields against the Lua file's text and its win on each part of its two tests.
using System;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using MA = XI.QuestContent.Mission.Acp;
using A = XI.QuestContent.Missions.Acp;

internal static partial class Program
{
    internal static void RunC3AddonsA1()
    {
        Console.WriteLine("\n== c3 A1: A Crystalline Prophecy 1-12 and Those Who Lurk in Shadows on C# ==");
        RunC3A1Missions();
        RunC3A1Prophecy();
        RunC3A1Battlefield();
    }

    // a fake on one ACP mission: the ACP current, the option, ENABLE_ACP, the main level, the Zilart current (null:
    // left unset, the fake's 0) and Windurst 9-2 completed
    static Fake A1Fake(int id, int current, int option = 0, int enable = 1, int level = 10, int? zilart = null,
                       bool moonReading = false)
    {
        var f = new Fake { ThisMission = (MissionLog.ACP, id), Option = option, MainLevel = level };
        f.CurrentMissions[QC.MissionLog.Acp] = current;
        f.MainSettings["ENABLE_ACP"] = enable;
        if (zilart != null) f.CurrentMissions[QC.MissionLog.Zilart] = zilart.Value;
        if (moonReading) f.CompletedMissions.Add($"{QC.MissionLog.Windurst}/{QC.Mission.Windurst.MoonReading}");
        return f;
    }

    static void RunC3A1Missions()
    {
        var all = new MissionScript[]
        {
            new A.ACrystallineProphecy(), new A.TheEchoAwakens(), new A.GathererOfLightI(), new A.GathererOfLightIi(),
            new A.ThoseWhoLurkInShadowsI(), new A.ThoseWhoLurkInShadowsIi(), new A.ThoseWhoLurkInShadowsIii(),
            new A.RememberMeInYourDreams(), new A.BornOfHerNightmares(), new A.BanishingTheEcho(),
            new A.OdeOfLifeBestowing(), new A.ACrystallineProphecyFin(),
        };
        string[] files =
        {
            "01_A_Crystalline_Prophecy", "02_The_Echo_Awakens", "03_Gatherer_Of_Light_I", "04_Gatherer_Of_Light_II",
            "05_Those_Who_Lurk_In_Shadows_I", "06_Those_Who_Lurk_In_Shadows_II", "07_Those_Who_Lurk_In_Shadows_III",
            "08_Remember_Me_In_Your_Dreams", "09_Born_Of_Her_Nightmares", "10_Banishing_The_Echo",
            "11_Ode_Of_Life_Bestowing", "12_A_Crystalline_Prophecy_Fin",
        };
        Check("c3 A1 acp: 12 missions: clean, each LegacyPath its Lua file's require name",
              string.Join(",", files.Select(f => $"|scripts/missions/acp/{f}")),
              string.Join(",", all.Select(m => $"{string.Join(" | ", QuestScriptValidator.Validate(m.Compile()))}|" +
                  $"{m.LegacyPath}")));
        Check("c3 A1 acp: the mission keys (log ACP, each Lua file's constant)",
              "A_CRYSTALLINE_PROPHECY,THE_ECHO_AWAKENS,GATHERER_OF_LIGHT_I,GATHERER_OF_LIGHT_II," +
              "THOSE_WHO_LURK_IN_SHADOWS_I,THOSE_WHO_LURK_IN_SHADOWS_II,THOSE_WHO_LURK_IN_SHADOWS_III," +
              "REMEMBER_ME_IN_YOUR_DREAMS,BORN_OF_HER_NIGHTMARES,BANISHING_THE_ECHO,ODE_OF_LIFE_BESTOWING," +
              "A_CRYSTALLINE_PROPHECY_FIN|ACP",
              string.Join(",", all.Select(m => m.ConstName)) + "|" +
              string.Join(",", all.Select(m => m.Log.ToString()).Distinct()));
        // each Lua file's mission.reward: nextMission = { ACP, <the next one> }, 12's an empty table; nothing else
        Check("c3 A1 acp: the rewards: the next ACP mission (1 to 11), an empty table (12); no item, key item, gil, " +
              "title or rank",
              "ACP 1,ACP 2,ACP 3,ACP 4,ACP 5,ACP 6,ACP 7,ACP 8,ACP 9,ACP 10,ACP 11, 0|True",
              string.Join(",", all.Select(m => m.Compile().Reward).Select(r => $"{r.NextLog} {r.NextMission}")) +
              "|" + all.Select(m => m.Compile().Reward).All(r =>
                  r.Item == null && r.Items == null && r.KeyItem == null && r.KeyItems == null && r.Gil == null &&
                  r.Bayld == null && r.Exp == null && r.Title == null && r.Rank == null && r.RankPoints == null));

        // 2 to 12: one section, the mission current, no handler
        var blank = all.Skip(1).ToArray();
        Check("c3 A1 acp 2-12: one section each, no handler; it holds with this mission current only (not the " +
              "one before, not the one after)",
              string.Join(",", blank.Select(_ => "1 0 True False False")),
              string.Join(",", blank.Select((m, i) =>
              {
                  var d = m.Compile();
                  int id = i + 1;
                  var s = d.States[0];
                  return $"{d.States.Count} {s.Handlers.Count} {s.IsMissionMatch(A1Fake(id, id))} " +
                         $"{s.IsMissionMatch(A1Fake(id, id - 1))} {s.IsMissionMatch(A1Fake(id, id + 1))}";
              })));
        Check("c3 A1 acp 2-12: the section reads only the current mission (any status, any level, ENABLE_ACP 0)",
              string.Join(",", blank.Select(_ => "True True True")),
              string.Join(",", blank.Select((m, i) =>
              {
                  var s = m.Compile().States[0];
                  int id = i + 1;
                  var st = A1Fake(id, id);
                  st.MissionStatuses[QC.MissionLog.Acp] = 5;
                  return $"{s.IsMissionMatch(st)} {s.IsMissionMatch(A1Fake(id, id, level: 1))} " +
                         $"{s.IsMissionMatch(A1Fake(id, id, enable: 0))}";
              })));
    }

    static void RunC3A1Prophecy()
    {
        var m = new A.ACrystallineProphecy();
        var d = m.Compile();
        int id = MA.ACrystallineProphecy;
        var s = d.States[0];
        Check("c3 A1 acp 1: its key; one section with three handlers, all in Lower Jeuno (the zone-in, 10094's " +
              "update and finish)",
              $"{QC.MissionKey.Acp.ACrystallineProphecy}|1 3 OnZoneIn:1,OnEventUpdate:10094,OnEventFinish:10094",
              $"{m.Key}|{d.States.Count} {s.Handlers.Count(h => h.Zone == QC.Zone.LowerJeuno)} " +
              string.Join(",", s.Handlers.Select(h => $"{h.Kind}:{h.Id}")));
        Check("c3 A1 acp 1: the section holds current with ENABLE_ACP 1 at level 10 and 99; fails with The Echo " +
              "Awakens current, ENABLE_ACP 0, ENABLE_ACP 2 (compared with the number 1), level 9",
              "True True False False False False",
              $"{s.IsMissionMatch(A1Fake(id, id))} {s.IsMissionMatch(A1Fake(id, id, level: 99))} " +
              $"{s.IsMissionMatch(A1Fake(id, MA.TheEchoAwakens))} {s.IsMissionMatch(A1Fake(id, id, enable: 0))} " +
              $"{s.IsMissionMatch(A1Fake(id, id, enable: 2))} {s.IsMissionMatch(A1Fake(id, id, level: 9))}");

        var lj = QC.Zone.LowerJeuno;
        Check("c3 A1 acp 1: the zone-in answers Event(10094) (the kind printed: the engine pushes any event kind " +
              "alike), whatever the Zilart and Windurst state",
              "Event(10094)|Event(10094)",
              $"{C3NReply(C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, lj), A1Fake(id, id))}|" +
              C3NReply(C2MHandler(d, 0, QuestHandlerKind.OnZoneIn, lj),
                  A1Fake(id, id, zilart: QC.Mission.Zilart.ReturnToDelkfuttsTower, moonReading: true)));

        var upd = C2MHandler(d, 0, QuestHandlerKind.OnEventUpdate, lj, id: 10094);
        string U(int option, int? zilart, bool moon = false) =>
            N6Run(upd, A1Fake(id, id, option: option, zilart: zilart, moonReading: moon));
        string P(int verena, int sibyl) => $"Player.UpdateEvent({verena},{sibyl},0,0,0,0,0,0)";
        var z = (QC.Mission.Zilart.TheChamberOfOracles, QC.Mission.Zilart.ReturnToDelkfuttsTower,
                 QC.Mission.Zilart.TheCelestialNexus, QC.Mission.Zilart.Awakening, QC.Mission.Zilart.None);
        Check("c3 A1 acp 1: 10094's update: option 0, 2 and 16: no update; option 1: Verena left out (1) for a " +
              "Zilart current from 16 (Return to Delkfutt's Tower) up to 29, not for 15 (no such mission; the first " +
              "part alone), 14, 0, 30 (Awakening; the second part alone), 31 and 65535 (none)",
              $"|||{P(1, 0)}|{P(1, 0)}|{P(1, 0)}|{P(0, 0)}|{P(0, 0)}|{P(0, 0)}|{P(0, 0)}|{P(0, 0)}|{P(0, 0)}",
              $"{U(0, z.Item2)}|{U(2, z.Item2)}|{U(16, z.Item2)}|{U(1, z.Item2)}|{U(1, z.Item3)}|{U(1, 29)}|" +
              $"{U(1, 15)}|{U(1, z.Item1)}|{U(1, 0)}|{U(1, z.Item4)}|{U(1, QC.Mission.Zilart.TheLastVerse)}|" +
              $"{U(1, z.Item5)}");
        Check("c3 A1 acp 1: 10094's update: the Sibyl left out (1) with Windurst 9-2 Moon Reading completed, alone " +
              "and beside Verena; not with Moon Reading current only",
              $"{P(0, 1)}|{P(1, 1)}|{P(0, 0)}",
              $"{U(1, null, true)}|{U(1, z.Item2, true)}|" +
              N6Run(upd, A1MoonCurrent(A1Fake(id, id, option: 1))));

        var fin = C2MHandler(d, 0, QuestHandlerKind.OnEventFinish, lj, id: 10094);
        Check("c3 A1 acp 1: 10094's finish completes the mission on any option (0, 1, 2), whatever its answer",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()",
              $"{N6Run(fin, A1Fake(id, id))}|{N6Run(fin, A1Fake(id, id, option: 1))}|" +
              N6Run(fin, A1Fake(id, id, option: 2)));
    }

    static Fake A1MoonCurrent(Fake f)
    {
        f.CurrentMissions[QC.MissionLog.Windurst] = QC.Mission.Windurst.MoonReading;
        return f;
    }

    // a player whose completeMission and addMission only record, so the win's second test can read this mission as
    // still current (the engine always moves it on first): the Lua's >= pinned on its own
    sealed class A1StickyPlayer : BattlefieldPlayerFake
    {
        public override void CompleteMissionRaw(int missionLog, int mission) =>
            Calls.Add($"Player.CompleteMissionRaw({missionLog},{mission})");

        public override void AddMission(int missionLog, int mission) =>
            Calls.Add($"Player.AddMission({missionLog},{mission})");
    }

    static void RunC3A1Battlefield()
    {
        var s = new QC.Battlefields.QuBiaArena.ThoseWhoLurkInShadows();
        var d = (BattlefieldMissionData)s.Data;
        int acp = QC.MissionLog.Acp, lurk = MA.ThoseWhoLurkInShadowsIii;
        Check("c3 A1 lurk bf: validates clean, its key and LegacyPath",
              $"|{QC.BattlefieldKey.ThoseWhoLurkInShadows}|scripts/battlefields/QuBia_Arena/those_who_lurk_in_shadows",
              $"{string.Join(" | ", BattlefieldScriptValidator.Validate(s))}|{s.Key}|{s.LegacyPath}");
        // the Lua file's BattlefieldMission:new fields, as its text has them
        Check("c3 A1 lurk bf: the Lua file's fields (zone, id, no exp loss, mission, trusts, 6, MAX_LEVEL, 30 " +
              "minutes, index 20, entry and exit NPCs, the ACP log and Those Who Lurk in Shadows III, the status " +
              "from the ACP log, whole, required 0, skip at 0, experimental)",
              $"206 532 False True True 6 MAX_LEVEL 0 1800 20 BC_Entrance Burning_Circle 9 {lurk} 9 null 0 null 0 " +
              "True",
              $"{d.ZoneId} {d.BattlefieldId} {d.CanLoseExp} {d.IsMission} {d.AllowTrusts} {d.MaxPlayers} " +
              $"{d.LevelCapSetting} {d.LevelCap} {d.TimeLimit} {d.Index} {string.Join(",", d.EntryNpcs)} " +
              $"{string.Join(",", d.ExitNpcs)} {(int?)d.MissionArea} {d.Mission} {(int?)d.MissionStatusArea} " +
              $"{d.MissionStatus?.ToString() ?? "null"} {d.RequiredMissionStatus} " +
              $"{d.SkipMissionStatus?.ToString() ?? "null"} {d.SkipStatus} {d.Experimental}");
        var k = d.RequiredKeyItems;
        Check("c3 A1 lurk bf: requiredKeyItems: the Mark of Seed (a plain key item), message LOST_KEYITEM, not " +
              "initiator only, not kept, no delete message",
              $"{QC.KeyItem.MarkOfSeed}:False 206:LOST_KEYITEM False False null null",
              $"{string.Join(",", k.Items.Select(x => $"{string.Join("+", x.Ids)}:{x.IsTable}"))} {k.Message} " +
              $"{k.OnlyInitiator} {k.Keep} {k.MessageArgs?.Length.ToString() ?? "null"} " +
              $"{k.DeleteMessage?.ToString() ?? "null"}");
        Check("c3 A1 lurk bf: Battlefield:new's defaults the file leaves (no area, title, xp, required items, " +
              "loss params, allowed areas, crates, loot, essential mobs, paths; subjob, wipe grace, timer; delay 5; " +
              "no debuff cleanup)",
              "0 0 0 True True True True True True True True True True True 5 False",
              $"{d.Area} {d.Title} {d.GrantXP} {d.RequiredItems == null} {d.LossEventParams == null} " +
              $"{d.AllowedAreas == null} {d.ArmouryCrates == null} {d.Loot.Count == 0} {d.EssentialMobs.Count == 0} " +
              $"{d.Paths.Count == 0} {d.AllowSubjob} {d.HasWipeGrace} {d.ShowTimer} {d.RequiredVar == null} " +
              $"{d.DelayToExit} {d.CleanupDebuffs}");
        var g = d.Groups.Single();
        Check("c3 A1 lurk bf: one group: SEED_ORC +0 to +3, +4 to +7, +8 to +11 (one list per area), not " +
              "superlinked, spawned and stationary left out, allDeath only",
              "0,1,2,3;4,5,6,7;8,9,10,11 True False null null True False False False",
              $"{N6Ids(g)} {g.AreaMobIds.All(a => a.All(x => x.Key == QC.Mob.QubiaArena.SEED_ORC))} " +
              $"{g.Superlink} {N6Spawned(g.Spawned)} {N6Spawned(g.Stationary)} {g.AllDeath != null} " +
              $"{g.Death != null} {g.RandomDeath != null} {g.Setup != null}");
        string Won() => N6Try(() =>
        {
            var v = new BattlefieldViewFake { Area = 2 };
            g.AllDeath(new BattlefieldContextFake(s) { Battlefield = v }, null);
            return string.Join(",", v.Calls);
        });
        Check("c3 A1 lurk bf: the group's allDeath: WON", "Battlefield.SetStatus(2)", Won());
        Check("c3 A1 lurk bf: overrides onEventFinishWin only; its coverage labels",
              "OnEventFinishWin|hook:OnEventFinishWin,group:1:allDeath,requiredKeyItems,exit:Burning_Circle",
              $"{string.Join(",", BattlefieldScript.HookNames.Where(s.Overrides))}|" +
              string.Join(",", s.CoverageLabels()));

        // onEventFinishWin on each part of its two tests
        const int midnight = 1800025200;
        string Win(int current, bool ivory, bool sticky = false, int csid = 32001, int option = 0) => N6Try(() =>
        {
            var p = sticky ? new A1StickyPlayer() : new BattlefieldPlayerFake();
            p.CharId = 7;
            p.NextJstMidnight = midnight;
            p.CurrentMissions[acp] = current;
            if (ivory) p.KeyItems[QC.KeyItem.IvoryKey] = true;
            s.OnEventFinishWin(new BattlefieldContextFake(s) { Player = p }, csid, option);
            return string.Join(",", p.Calls);
        });
        string done = $"Player.CompleteMissionRaw({acp},{lurk}),Player.AddMission({acp},{MA.RememberMeInYourDreams})";
        string key = $"Player.SetCharVar(LastIvoryKey,{midnight},0),Player.GiveKeyItem({QC.KeyItem.IvoryKey})";
        Check("c3 A1 lurk bf: onEventFinishWin: the mission current, no Ivory Key: completed, Remember Me in Your " +
              "Dreams added, then LastIvoryKey at the next JST midnight and the key; with the key: completed and " +
              "added only",
              $"{done},{key}|{done}",
              $"{Win(lurk, false)}|{Win(lurk, true)}");
        Check("c3 A1 lurk bf: onEventFinishWin: a later mission current (7, 11), no key: LastIvoryKey and the key " +
              "(the second test's current part alone); with the key: nothing (its key part alone); an earlier one " +
              "(5, 0), no key: nothing",
              $"{key}|{key}||||",
              $"{Win(MA.RememberMeInYourDreams, false)}|{Win(MA.ACrystallineProphecyFin, false)}|" +
              $"{Win(MA.RememberMeInYourDreams, true)}|{Win(MA.ThoseWhoLurkInShadowsIi, false)}|" +
              $"{Win(MA.ACrystallineProphecy, false)}|{Win(MA.ThoseWhoLurkInShadowsIi, true)}");
        Check("c3 A1 lurk bf: onEventFinishWin: the second test is >= this mission: a player whose current stays at " +
              "it after the first (completeMission and addMission recording only; the engine always moves it on) " +
              "gets the key",
              $"{done},{key}", Win(lurk, false, sticky: true));
        Check("c3 A1 lurk bf: onEventFinishWin reads no csid and no option",
              $"{done},{key}|{key}",
              $"{Win(lurk, false, csid: 32002, option: 4)}|" +
              $"{Win(MA.RememberMeInYourDreams, false, csid: 0, option: 9)}");
    }
}
