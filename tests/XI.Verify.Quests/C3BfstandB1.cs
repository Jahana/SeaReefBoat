// XI.Verify.Quests -- quest rework C3, branch B1 (Standalone): the fifteen Shattering Stars battlefields, the Maat
// fights of Balga's Dais, the Chamber of Oracles, Horlais Peak, Qu'Bia Arena and Waughroon Shrine
// (ShatteringStarsBattlefield). The data of each against its Lua file's (the expected rows below were read from each
// file's text at the Lua commit by a script, luadata_b1.py, not from the port), entryRequirement's parts each alone,
// the groups (the first's allDeath, which no trace reaches: every Maat is unkillable and wins by his own mob script),
// the C# framework's worn testimony arm (requiredItems:worn, which no trace reached where the zone's first content
// was a Lua one: Waughroon Shrine's, 3, 2, 1..., until B4 moved it to C#, and Qu'Bia Arena's, An Awful Autopsy, until
// B5), and the framework's onBattlefieldEnter under a Lua module's override
// (PR1: testimony_single_use), which no class overrides.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // a battlefield's data in the Lua file's terms: zone, id, maxPlayers, levelCap, allowSubjob, cleanupDebuffs,
    // timeLimit (s), index, entryNpc, exitNpc, the testimony and its wear and worn texts, then entryRequirement's
    // job, its least level, the quest log and quest it reads and the var, then each group's mobs:spawned:allDeath
    static string B1Data(BattlefieldScript s)
    {
        var d = s.Data;
        var r = d.RequiredItems;
        string groups = string.Join(" ", d.Groups.Select((g, i) =>
            $"{string.Join("/", g.AreaMobIds.Select(a => string.Join("+", a.Select(m => m.ToString()))))}:" +
            $"{(g.Spawned == null ? "-" : g.Spawned.ToString())}:" +
            $"{(g.AllDeath == null ? "-" : C3Q3aWon(s, i) == "Battlefield.SetStatus(2)" ? "won" : "?")}"));
        return $"{d.ZoneId} {d.BattlefieldId} {d.MaxPlayers} {d.LevelCapSetting} {d.AllowSubjob} {d.CleanupDebuffs} " +
               $"{d.TimeLimit} {d.Index} {string.Join(",", d.EntryNpcs)} {string.Join(",", d.ExitNpcs)} " +
               $"{string.Join(",", r.Items)} {r.WearMessage?.Zone}:{r.WearMessage?.Name} " +
               $"{r.WornMessage?.Zone}:{r.WornMessage?.Name} {B1Probe(s)} {groups}";
    }

    // entryRequirement over a fake player
    static bool B1Entry(BattlefieldScript s, int job, int level, QuestStatus? status, string var, int value,
                        bool isRegistrant = true)
    {
        var (q, p) = C3Q1Ctx(s, "x");
        p.MainJob = job;
        p.MainLevel = level;
        if (status != null) p.QuestStatuses[$"{QuestLog.Jeuno}/SHATTERING_STARS"] = status.Value;
        if (var != null) p.CharVars[var] = value;
        return s.EntryRequirement(q, isRegistrant);
    }

    // what entryRequirement reads, found by trying: the one job (1 to 22) it lets in at 99 with the quest completed,
    // the least level (1 to 99) it lets in, then JEUNO SHATTERING_STARS when completed lets in and available does
    // not, then the var when accepted lets in with it at 1 and not at 0
    static string B1Probe(BattlefieldScript s)
    {
        const string Var = "Quest[3][132]tradedTestimony";
        var jobs = Enumerable.Range(1, 22).Where(j => B1Entry(s, j, 99, QuestStatus.Completed, null, 0)).ToList();
        string job = jobs.Count == 1 ? jobs[0].ToString() : "jobs " + string.Join("/", jobs);
        int j0 = jobs.Count == 1 ? jobs[0] : 0;
        var levels = Enumerable.Range(1, 99).Where(l => B1Entry(s, j0, l, QuestStatus.Completed, null, 0)).ToList();
        string level = levels.Count > 0 && levels.Count == 100 - levels[0] ? levels[0].ToString() : "levels?";
        bool quest = B1Entry(s, j0, 99, QuestStatus.Completed, null, 0) &&
                     !B1Entry(s, j0, 99, QuestStatus.Available, Var, 1);
        bool var = B1Entry(s, j0, 99, QuestStatus.Accepted, Var, 1) &&
                   !B1Entry(s, j0, 99, QuestStatus.Accepted, Var, 0);
        return $"{job} {level} {(quest ? "JEUNO SHATTERING_STARS" : "quest?")} {(var ? Var : "var?")}";
    }

    static void RunC3BfstandB1()
    {
        Console.WriteLine("\n== c3 B1: Shattering Stars, the fifteen Maat fights ==");
        var cases = new (BattlefieldScript S, string File, string Lua)[]
        {
            (new QC.Battlefields.BalgasDais.ShatteringStarsMnk(),
             "scripts/battlefields/Balgas_Dais/shattering_stars_mnk",
             $"{QC.Zone.BalgasDais} {QC.Battlefield.ShatteringStarsMnk} 1 MAX_LEVEL False True 600 5 BC_Entrance " +
             $"Burning_Circle {QC.Item.MonksTestimony} {QC.Zone.BalgasDais}:TESTIMONY_WEARS " +
             $"{QC.Zone.BalgasDais}:TESTIMONY_IS_TORN {QC.Job.Mnk} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT/MAAT+1/MAAT+2:-:won"),
            (new QC.Battlefields.BalgasDais.ShatteringStarsWhm(),
             "scripts/battlefields/Balgas_Dais/shattering_stars_whm",
             $"{QC.Zone.BalgasDais} {QC.Battlefield.ShatteringStarsWhm} 1 MAX_LEVEL False True 600 6 BC_Entrance " +
             $"Burning_Circle {QC.Item.WhiteMagesTestimony} {QC.Zone.BalgasDais}:TESTIMONY_WEARS " +
             $"{QC.Zone.BalgasDais}:TESTIMONY_IS_TORN {QC.Job.Whm} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+3/MAAT+4/MAAT+5:-:won"),
            (new QC.Battlefields.BalgasDais.ShatteringStarsSmn(),
             "scripts/battlefields/Balgas_Dais/shattering_stars_smn",
             $"{QC.Zone.BalgasDais} {QC.Battlefield.ShatteringStarsSmn} 1 MAX_LEVEL False True 600 7 BC_Entrance " +
             $"Burning_Circle {QC.Item.SummonersTestimony} {QC.Zone.BalgasDais}:TESTIMONY_WEARS " +
             $"{QC.Zone.BalgasDais}:TESTIMONY_IS_TORN {QC.Job.Smn} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+6/MAAT+8/MAAT+10:-:won MAAT+7/MAAT+9/MAAT+11:False:-"),
            (new QC.Battlefields.ChamberOfOracles.ShatteringStarsSam(),
             "scripts/battlefields/Chamber_of_Oracles/shattering_stars_sam",
             $"{QC.Zone.ChamberOfOracles} {QC.Battlefield.ShatteringStarsSam} 1 MAX_LEVEL False True 600 2 " +
             $"SC_Entrance Shimmering_Circle {QC.Item.SamuraisTestimony} {QC.Zone.ChamberOfOracles}:TESTIMONY_WEARS " +
             $"{QC.Zone.ChamberOfOracles}:TESTIMONY_IS_TORN {QC.Job.Sam} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT/MAAT+1/MAAT+2:-:won"),
            (new QC.Battlefields.ChamberOfOracles.ShatteringStarsNin(),
             "scripts/battlefields/Chamber_of_Oracles/shattering_stars_nin",
             $"{QC.Zone.ChamberOfOracles} {QC.Battlefield.ShatteringStarsNin} 1 MAX_LEVEL False True 600 3 " +
             $"SC_Entrance Shimmering_Circle {QC.Item.NinjasTestimony} {QC.Zone.ChamberOfOracles}:TESTIMONY_WEARS " +
             $"{QC.Zone.ChamberOfOracles}:TESTIMONY_IS_TORN {QC.Job.Nin} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+3/MAAT+4/MAAT+5:-:won"),
            (new QC.Battlefields.ChamberOfOracles.ShatteringStarsDrg(),
             "scripts/battlefields/Chamber_of_Oracles/shattering_stars_drg",
             $"{QC.Zone.ChamberOfOracles} {QC.Battlefield.ShatteringStarsDrg} 1 MAX_LEVEL False True 600 4 " +
             $"SC_Entrance Shimmering_Circle {QC.Item.DragoonsTestimony} {QC.Zone.ChamberOfOracles}:TESTIMONY_WEARS " +
             $"{QC.Zone.ChamberOfOracles}:TESTIMONY_IS_TORN {QC.Job.Drg} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+6/MAAT+8/MAAT+10:-:won MAAT+7/MAAT+9/MAAT+11:False:-"),
            (new QC.Battlefields.HorlaisPeak.ShatteringStarsWar(),
             "scripts/battlefields/Horlais_Peak/shattering_stars_war",
             $"{QC.Zone.HorlaisPeak} {QC.Battlefield.ShatteringStarsWar} 1 MAX_LEVEL False True 600 5 BC_Entrance " +
             $"Burning_Circle {QC.Item.WarriorsTestimony} {QC.Zone.HorlaisPeak}:TESTIMONY_WEARS " +
             $"{QC.Zone.HorlaisPeak}:TESTIMONY_IS_TORN {QC.Job.War} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT/MAAT+1/MAAT+2:-:won"),
            (new QC.Battlefields.HorlaisPeak.ShatteringStarsBlm(),
             "scripts/battlefields/Horlais_Peak/shattering_stars_blm",
             $"{QC.Zone.HorlaisPeak} {QC.Battlefield.ShatteringStarsBlm} 1 MAX_LEVEL False True 600 6 BC_Entrance " +
             $"Burning_Circle {QC.Item.BlackMagesTestimony} {QC.Zone.HorlaisPeak}:TESTIMONY_WEARS " +
             $"{QC.Zone.HorlaisPeak}:TESTIMONY_IS_TORN {QC.Job.Blm} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+3/MAAT+4/MAAT+5:-:won"),
            (new QC.Battlefields.HorlaisPeak.ShatteringStarsRng(),
             "scripts/battlefields/Horlais_Peak/shattering_stars_rng",
             $"{QC.Zone.HorlaisPeak} {QC.Battlefield.ShatteringStarsRng} 1 MAX_LEVEL False True 600 7 BC_Entrance " +
             $"Burning_Circle {QC.Item.RangersTestimony} {QC.Zone.HorlaisPeak}:TESTIMONY_WEARS " +
             $"{QC.Zone.HorlaisPeak}:TESTIMONY_IS_TORN {QC.Job.Rng} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+6/MAAT+7/MAAT+8:-:won"),
            (new QC.Battlefields.QuBiaArena.ShatteringStarsPld(),
             "scripts/battlefields/QuBia_Arena/shattering_stars_pld",
             $"{QC.Zone.QubiaArena} {QC.Battlefield.ShatteringStarsPld} 1 MAX_LEVEL False True 600 5 BC_Entrance " +
             $"Burning_Circle {QC.Item.PaladinsTestimony} {QC.Zone.QubiaArena}:TESTIMONY_WEARS " +
             $"{QC.Zone.QubiaArena}:TESTIMONY_IS_TORN {QC.Job.Pld} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT/MAAT+1/MAAT+2:-:won"),
            (new QC.Battlefields.QuBiaArena.ShatteringStarsDrk(),
             "scripts/battlefields/QuBia_Arena/shattering_stars_drk",
             $"{QC.Zone.QubiaArena} {QC.Battlefield.ShatteringStarsDrk} 1 MAX_LEVEL False True 600 6 BC_Entrance " +
             $"Burning_Circle {QC.Item.DarkKnightsTestimony} {QC.Zone.QubiaArena}:TESTIMONY_WEARS " +
             $"{QC.Zone.QubiaArena}:TESTIMONY_IS_TORN {QC.Job.Drk} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+3/MAAT+4/MAAT+5:-:won"),
            (new QC.Battlefields.QuBiaArena.ShatteringStarsBrd(),
             "scripts/battlefields/QuBia_Arena/shattering_stars_brd",
             $"{QC.Zone.QubiaArena} {QC.Battlefield.ShatteringStarsBrd} 1 MAX_LEVEL False True 600 7 BC_Entrance " +
             $"Burning_Circle {QC.Item.BardsTestimony} {QC.Zone.QubiaArena}:TESTIMONY_WEARS " +
             $"{QC.Zone.QubiaArena}:TESTIMONY_IS_TORN {QC.Job.Brd} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+6/MAAT+7/MAAT+8:-:won"),
            (new QC.Battlefields.WaughroonShrine.ShatteringStarsRdm(),
             "scripts/battlefields/Waughroon_Shrine/shattering_stars_rdm",
             $"{QC.Zone.WaughroonShrine} {QC.Battlefield.ShatteringStarsRdm} 1 MAX_LEVEL False True 600 6 " +
             $"BC_Entrance Burning_Circle {QC.Item.RedMagesTestimony} {QC.Zone.WaughroonShrine}:TESTIMONY_WEARS " +
             $"{QC.Zone.WaughroonShrine}:TESTIMONY_IS_TORN {QC.Job.Rdm} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT/MAAT+1/MAAT+2:-:won"),
            (new QC.Battlefields.WaughroonShrine.ShatteringStarsThf(),
             "scripts/battlefields/Waughroon_Shrine/shattering_stars_thf",
             $"{QC.Zone.WaughroonShrine} {QC.Battlefield.ShatteringStarsThf} 1 MAX_LEVEL False True 600 7 " +
             $"BC_Entrance Burning_Circle {QC.Item.ThiefsTestimony} {QC.Zone.WaughroonShrine}:TESTIMONY_WEARS " +
             $"{QC.Zone.WaughroonShrine}:TESTIMONY_IS_TORN {QC.Job.Thf} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+3/MAAT+4/MAAT+5:-:won"),
            (new QC.Battlefields.WaughroonShrine.ShatteringStarsBst(),
             "scripts/battlefields/Waughroon_Shrine/shattering_stars_bst",
             $"{QC.Zone.WaughroonShrine} {QC.Battlefield.ShatteringStarsBst} 1 MAX_LEVEL False True 600 8 " +
             $"BC_Entrance Burning_Circle {QC.Item.BeastmastersTestimony} {QC.Zone.WaughroonShrine}:TESTIMONY_WEARS " +
             $"{QC.Zone.WaughroonShrine}:TESTIMONY_IS_TORN {QC.Job.Bst} 66 JEUNO SHATTERING_STARS " +
             $"Quest[3][132]tradedTestimony MAAT+6/MAAT+8/MAAT+10:-:won MAAT+7/MAAT+9/MAAT+11:False:-"),
        };
        var all = cases.Select(c => c.S).ToArray();
        Check("c3 B1: the fifteen battlefields validate clean, with their constants and LegacyPath files",
              "|" + string.Join(",", cases.Select(c => $"battlefield.{c.File.Substring(c.File.LastIndexOf('/') + 1)} " +
                                                       c.File)),
              string.Join(" | ", all.SelectMany(BattlefieldScriptValidator.Validate)) + "|" +
              string.Join(",", all.Select(s => $"{s.Key} {s.LegacyPath}")));
        foreach (var c in cases)
            Check($"c3 B1: {c.S.Key}: the data and entryRequirement's reads against {c.File}.lua", c.Lua, B1Data(c.S));

        // every :new field the files leave out is the framework's default; each overrides entryRequirement only
        Check("c3 B1: the fields the files leave out are Battlefield:new's defaults, and each class overrides " +
              "entryRequirement only (no onBattlefieldEnter: the testimony module's seam is the framework's)",
              string.Join("|", all.Select(_ => "True 0 0 0 False False True True 5 True False - 0 0 0 0 0 0 0 0 " +
                                               "False False False EntryRequirement")),
              string.Join("|", all.Select(s =>
              {
                  var d = s.Data;
                  return $"{d.CanLoseExp} {d.Area} {d.Title} {d.GrantXP} {d.GrantXPLockout} {d.AllowTrusts} " +
                         $"{d.HasWipeGrace} {d.ShowTimer} {d.DelayToExit} {d.LevelCap == 0} {d.IsMission} " +
                         $"{(d.AllowedAreas == null ? "-" : "set")} {d.EssentialMobs.Count} {d.Loot.Count} " +
                         $"{d.Paths.Count} {d.ProxyFields.Count} {d.OnEventUpdate.Count} {d.OnEventFinish.Count} " +
                         $"{d.Callbacks.Count} {d.CsParam7 + d.CsParam8} {d.Experimental} " +
                         $"{d.RequiredKeyItems != null || d.RequiredItems.Keep} " +
                         $"{d.RequiredItems.WornMessageArgs != null} " +
                         C3Q1Hooks(s);
              })));
        Check("c3 B1: the groups set nothing but their area ids, the first its allDeath, the second spawned = false " +
              "(no mobs by name, flat ids, superlink, stationary, death, randomDeath or setup)",
              string.Join("|", all.Select(_ => "True")),
              string.Join("|", all.Select(s => s.Data.Groups.Select((g, i) =>
                  g.Mobs == null && g.MobIds == null && !g.Superlink && g.SuperlinkGroup == null && !g.IsParty &&
                  g.Stationary == null && g.Death == null && g.RandomDeath == null && g.Setup == null &&
                  (i == 0 ? g.AllDeath != null && g.Spawned == null : g.AllDeath == null && g.Spawned == false))
                  .All(x => x).ToString())));

        foreach (var s in all) RunC3B1Entry(s);
        foreach (var s in all) RunC3B1Worn(s);
        foreach (var s in all) RunC3B1Testimony(s);
    }

    // entryRequirement's parts, each alone deciding: the job, the level (66 and 65), completed (whatever the var),
    // accepted with the var at 1 (and not at 0), available with the var at 1 not; a party member alike
    static void RunC3B1Entry(BattlefieldScript s)
    {
        const string Var = "Quest[3][132]tradedTestimony";
        int job = s.Data.RequiredItems.Items[0] - QC.Item.WarriorsTestimony + 1;
        int other = job == QC.Job.War ? QC.Job.Mnk : QC.Job.War;
        string got = string.Join(" ", new[]
        {
            B1Entry(s, job, 66, QuestStatus.Completed, Var, 0),
            B1Entry(s, job, 66, QuestStatus.Accepted, Var, 1),
            B1Entry(s, job, 66, QuestStatus.Accepted, Var, 0),
            B1Entry(s, job, 66, QuestStatus.Available, Var, 1),
            B1Entry(s, job, 65, QuestStatus.Completed, Var, 1),
            B1Entry(s, other, 66, QuestStatus.Completed, Var, 1),
            B1Entry(s, job, 66, QuestStatus.Accepted, Var, 2),
            B1Entry(s, job, 75, QuestStatus.Accepted, Var, 1, false),
            B1Entry(s, job, 65, QuestStatus.Accepted, Var, 1, false),
        });
        Check($"c3 B1: {s.Key}: entryRequirement: its job at 66 completed (var 0) or accepted with the var 1; not " +
              "accepted with the var 0, not available with the var 1, not at 65, not another job, not the var 2; a " +
              "party member (not the registrant) alike",
              "True True False False False False False True False", got);
    }

    // the C# framework's onEntryTrade (battlefield.lua:643) on the content alone in its zone: the testimony traded
    // by a registrant who meets every requirement, worn 3 of its 3 uses: TESTIMONY_IS_TORN with the item, no menu,
    // the content's requiredItems:worn; worn 2: the menu. The five zones' traces reach it as well (Waughroon
    // Shrine's since B4 moved its first content, 3, 2, 1..., to C#, Qu'Bia Arena's since B5 moved its, An Awful
    // Autopsy); until then this alone pinned the arm there
    static void RunC3B1Worn(BattlefieldScript s)
    {
        int item = s.Data.RequiredItems.Items[0];
        int job = item - QC.Item.WarriorsTestimony + 1;
        string Trade(int worn)
        {
            var (q, p) = C3Q1Ctx(s, s.Data.EntryNpcs[0]);
            p.MainJob = job;
            p.MainLevel = 75;
            p.QuestStatuses[$"{QuestLog.Jeuno}/SHATTERING_STARS"] = QuestStatus.Accepted;
            p.CharVars["Quest[3][132]tradedTestimony"] = 1;
            var trade = new BattlefieldPlayerFake();
            trade.TradeItems[item] = 1;
            q.Trade = trade;
            var e = (BattlefieldEngineFake)q.Engine;
            e.Texts[$"{s.Data.ZoneId}:TESTIMONY_IS_TORN"] = 300;
            // the bridge resolves the content's wornMessage name in its zone's text table
            var content = new BattlefieldContentFake(s) { WornMessage = e.Text(s.Data.ZoneId, "TESTIMONY_IS_TORN") };
            e.ByZone[s.Data.ZoneId] = new List<IBattlefieldContent> { content };
            e.Uses[item] = 3;
            p.WornUsesByItem[item] = worn;
            var action = BattlefieldFramework.OnEntryTrade(q);
            var said = p.Calls.Where(c => c.StartsWith("Player.MessageSpecial", StringComparison.Ordinal));
            // the reply's kind: the action's own text (none: no reply)
            return $"{(action == null ? "none" : action.ToString())} {string.Join(",", content.ReachedLabels)} " +
                   string.Join(",", said);
        }
        Check($"c3 B1: {s.Key}: the C# framework's onEntryTrade: the testimony worn 3 of 3: TESTIMONY_IS_TORN with " +
              "the item, no menu (requiredItems:worn); worn 2 of 3: the menu (the content's index bit)",
              $"none requiredItems:worn Player.MessageSpecial(300,{item})|" +
              $"event(32000,0,0,0,{1 << s.Data.Index},0,0,0,0)  ",
              $"{Trade(3)}|{Trade(2)}");
    }

    // the framework's onBattlefieldEnter under a Lua module's override of Battlefield.onBattlefieldEnter: the override
    // first, its super the framework's own method, which runs once; with no override the framework alone (PR1). The
    // testimony's wear texts are the zone's
    static void RunC3B1Testimony(BattlefieldScript s)
    {
        int item = s.Data.RequiredItems.Items[0];
        string Enter(bool module)
        {
            var bf = new BattlefieldViewFake
            {
                Id = s.Data.BattlefieldId, ZoneId = s.Data.ZoneId, InitiatorValue = (7, "Me"),
            };
            var p = new BattlefieldPlayerFake { CharId = 7, ZoneId = s.Data.ZoneId };
            p.Items.Add(item);
            var q = new BattlefieldContextFake(s) { Player = p, Battlefield = bf };
            var e = (BattlefieldEngineFake)q.Engine;
            foreach (var name in new[] { "TESTIMONY_WEARS", "ENTERING_THE_BATTLEFIELD_FOR", "MEMBERS_OF_YOUR_PARTY",
                                         "TIME_LIMIT_FOR_THIS_BATTLE_IS" })
                e.Texts[$"{s.Data.ZoneId}:{name}"] = 100 + e.Texts.Count;
            e.Uses[item] = 3;
            var supers = new List<string>();
            if (module)
                // testimony_single_use.lua's loop: wear to totalUses - 1, then super
                e.ModuleOverrides["onBattlefieldEnter"] = (cq, super) =>
                {
                    for (int i = p.WornUses(item) + 1; i <= 2; i++) p.IncrementItemWear(item);
                    supers.Add(cq == q ? "same" : "other");
                    super(cq);
                };
            s.OnBattlefieldEnter(q);
            return string.Join(",", e.Calls) + "|" + string.Join(",", supers) + "|" + string.Join(",", p.Calls);
        }
        string tail = $"Player.MessageSpecial(101,0,{s.Data.Index}),Player.MessageSpecial(102,0,0,0,1)," +
                      "Player.MessageSpecial(103,0,0,0,10)";
        Check($"c3 B1: {s.Key}: the framework's onBattlefieldEnter with no module override: one wear, 3 shown, " +
              "2 left, then the entry texts (index, one member, 10 minutes)",
              $"||Player.SetLocalVar(battlefieldID,{s.Data.BattlefieldId}),Player.IncrementItemWear({item})," +
              $"Player.MessageSpecial(100,{item},3,2),{tail}",
              Enter(false));
        Check($"c3 B1: {s.Key}: under a module override (testimony_single_use's): the override first (two wears), " +
              "its super the framework's own method on the call's context, once: the third wear, 1 shown, 0 left",
              $"ModuleOverride(onBattlefieldEnter)|same|Player.IncrementItemWear({item})," +
              $"Player.IncrementItemWear({item}),Player.SetLocalVar(battlefieldID,{s.Data.BattlefieldId})," +
              $"Player.IncrementItemWear({item}),Player.MessageSpecial(100,{item},1,0),{tail}",
              Enter(true));
    }
}
