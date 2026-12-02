// XI.Verify.Quests -- quest rework C3 A4 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// Add-ons): A Shantotto Ascension 4 with its six Cloister fights, and ASA 9-15, on C#, one fake check per arm no
// packet shows, as the Lua files had them: each section check on its operands, each entrance's arms part by part,
// Trodden Snow's counterseal count, 45's gil table and clean-up, the six dead NPC-level finishes absent, the rewards,
// the battlefields' fields against the Lua files' text, and the framework's time-up on each fight (Gales' IDs.lua has
// no TIME_IN_THE_BATTLEFIELD_IS_UP).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using MS = XI.QuestContent.Mission.Asa;
using AS = XI.QuestContent.Missions.Asa;
using KI = XI.QuestContent.KeyItem;
using BF = XI.QuestContent.Battlefield;

internal static partial class Program
{
    internal static void RunC3AddonsA4()
    {
        Console.WriteLine("\n== c3 A4: ASA 4, its six Cloister fights and ASA 9-15 on C# ==");
        RunC3A4Headers();
        RunC3A4Sections();
        RunC3A4Entrances();
        RunC3A4Snow();
        RunC3A4Battlefields();
        RunC3A4TimeUp();
    }

    const int A4Asa = QC.MissionLog.Asa;

    // a fake on an ASA mission: its id and the ASA current
    static Fake A4Fake(int id, int current)
    {
        var f = new Fake { ThisMission = (MissionLog.ASA, id) };
        f.CurrentMissions[A4Asa] = current;
        return f;
    }

    // a state's handler as C2MHandler finds it, or null when the state is missing or no handler or more than one
    // matches, so a mutant that moves the handler fails its check ("threw: ...") instead of stopping the run
    static QuestHandlerDecl A4Handler(MissionScriptDefinition d, int state, QuestHandlerKind kind, ushort zone,
                                      string entity = null, int id = 1)
    {
        if (state >= d.States.Count) return null;
        var all = d.States[state].Handlers.Where(h =>
            h.Kind == kind && h.Zone == zone && h.Entity == entity && (entity != null || h.Id == id)).ToList();
        return all.Count == 1 ? all[0] : null;
    }

    // each cloister: zone, entrance, seal, the mission var, the fight, the zone's POWER_STYMIES (from the Lua file)
    static readonly (ushort Zone, string Npc, int Seal, string Var, int Bf, string Stymies)[] A4Cloisters =
    {
        (QC.Zone.CloisterOfFlames, "FP_Entrance", KI.DominasScarletSeal, "Ifrit",
         BF.SugarCoatedDirectiveCloisterOfFlames, $"{QC.Zone.CloisterOfFlames}:POWER_STYMIES"),
        (QC.Zone.CloisterOfFrost, "IP_Entrance", KI.DominasAzureSeal, "Shiva",
         BF.SugarCoatedDirectiveCloisterOfFrost, $"{QC.Zone.CloisterOfFrost}:POWER_STYMIES"),
        (QC.Zone.CloisterOfGales, "WP_Entrance", KI.DominasEmeraldSeal, "Garuda",
         BF.SugarCoatedDirectiveCloisterOfGales, $"{QC.Zone.CloisterOfGales}:POWER_STYMIES"),
        (QC.Zone.CloisterOfStorms, "LP_Entrance", KI.DominasVioletSeal, "Ramuh",
         BF.SugarCoatedDirectiveCloisterOfStorms, $"{QC.Zone.CloisterOfStorms}:POWER_STYMIES"),
        (QC.Zone.CloisterOfTides, "WP_Entrance", KI.DominasCeruleanSeal, "Leviathan",
         BF.SugarCoatedDirectiveCloisterOfTides, $"{QC.Zone.CloisterOfTides}:POWER_STYMIES"),
        (QC.Zone.CloisterOfTremors, "EP_Entrance", KI.DominasAmberSeal, "Titan",
         BF.SugarCoatedDirectiveCloisterOfTremors, $"{QC.Zone.CloisterOfTremors}:POWER_STYMIES"),
    };

    // the six counterseals, as 04_Sugar-Coated_Directive.lua's counterseals table lists them
    static readonly int[] A4Counterseals =
    {
        KI.AmberCounterseal, KI.AzureCounterseal, KI.CeruleanCounterseal, KI.EmeraldCounterseal,
        KI.ScarletCounterseal, KI.VioletCounterseal,
    };

    static void RunC3A4Headers()
    {
        var all = new MissionScript[]
        {
            new AS.SugarCoatedDirective(), new AS.FountainOfTrouble(), new AS.BattaruRoyale(),
            new AS.RomancingTheClone(), new AS.SistersInArms(), new AS.ProjectShantottofication(),
            new AS.AnUneasyPeace(), new AS.AShantottoAscensionFin(),
        };
        string[] files =
        {
            "04_Sugar-Coated_Directive", "09_Fountain_Of_Trouble", "10_Battaru_Royale", "11_Romancing_The_Clone",
            "12_Sisters_In_Arms", "13_Project_Shantottofication", "14_An_Uneasy_Peace",
            "15_A_Shantotto_Ascension_Fin",
        };
        Check("c3 A4: 8 missions: clean, each LegacyPath its Lua file's require name",
              string.Join(",", files.Select(f => $"|scripts/missions/asa/{f}")),
              string.Join(",", all.Select(m => $"{string.Join(" | ", QuestScriptValidator.Validate(m.Compile()))}|" +
                  $"{m.LegacyPath}")));
        Check("c3 A4: the mission keys (each Lua file's constant) and logs",
              "SUGAR_COATED_DIRECTIVE/ASA,FOUNTAIN_OF_TROUBLE/ASA,BATTARU_ROYALE/ASA,ROMANCING_THE_CLONE/ASA," +
              "SISTERS_IN_ARMS/ASA,PROJECT_SHANTOTTOFICATION/ASA,AN_UNEASY_PEACE/ASA,A_SHANTOTTO_ASCENSION_FIN/ASA",
              string.Join(",", all.Select(m => $"{m.Compile().ConstName}/{m.Compile().Log}")));
        Check("c3 A4: the mission ids (ASA 3, 8-14)",
              "3,8,9,10,11,12,13,14",
              string.Join(",", MS.SugarCoatedDirective, MS.FountainOfTrouble, MS.BattaruRoyale,
                  MS.RomancingTheClone, MS.SistersInArms, MS.ProjectShantottofication, MS.AnUneasyPeace,
                  MS.AShantottoAscensionFin));
        // the rewards: the next mission (ASA 15's an empty table), nothing else
        Check("c3 A4: the rewards: ASA 4 Enemy of the Empire I; ASA 9-14 the next ASA mission; ASA 15 none (an " +
              "empty table); nothing else",
              "ASA/4/0|ASA/9/0|ASA/10/0|ASA/11/0|ASA/12/0|ASA/13/0|ASA/14/0|/0/0",
              string.Join("|", all.Select(m => m.Compile().Reward).Select(r =>
                  $"{r.NextLog}/{r.NextMission}/" + new object[]
                  {
                      r.Item, r.KeyItem, r.Gil, r.Bayld, r.Exp, r.Title, r.RankPoints, r.Rank, r.Items, r.KeyItems,
                      r.ItemParams,
                  }.Count(x => x != null))));
        // ASA 9-15: one section, the mission current, no handler
        Check("c3 A4 asa 9-15: one section each, the mission current (not the one before or after), no handler",
              string.Join(",", Enumerable.Repeat("1|True|False|False|0", 7)),
              string.Join(",", all.Skip(1).Select((m, i) =>
              {
                  var d = m.Compile();
                  int id = MS.FountainOfTrouble + i;
                  return $"{d.States.Count}|{A2Match(d, 0, A4Fake(id, id))}|{A2Match(d, 0, A4Fake(id, id - 1))}|" +
                         $"{A2Match(d, 0, A4Fake(id, id + 1))}|{d.States[0].Handlers.Count}";
              })));
    }

    static void RunC3A4Sections()
    {
        var d = new AS.SugarCoatedDirective().Compile();
        int m = MS.SugarCoatedDirective;
        ushort qi = QC.Zone.QufimIsland;
        string entrances = string.Join(",", A4Cloisters.Select(c => $"{c.Zone}:{c.Npc}"));
        Check("c3 A4 asa 4: two sections; section 1 the mission current (not ASA 3 or 5), section 2 a later mission " +
              "(ASA 5 and 15; not ASA 3 or 4)",
              "2|True|False|False|False|False|True|True",
              $"{d.States.Count}|{A2Match(d, 0, A4Fake(m, m))}|{A2Match(d, 0, A4Fake(m, m - 1))}|" +
              $"{A2Match(d, 0, A4Fake(m, m + 1))}|{A2Match(d, 1, A4Fake(m, m - 1))}|" +
              $"{A2Match(d, 1, A4Fake(m, m))}|{A2Match(d, 1, A4Fake(m, m + 1))}|" +
              A2Match(d, 1, A4Fake(m, MS.AShantottoAscensionFin)));
        Check("c3 A4 asa 4: section 1's handlers: the six entrances' and Trodden Snow's triggers, 45's finish, no " +
              "trade (no 2 finish: the Lua's NPC-level finishes are never dispatched); section 2: the six entrances' " +
              "triggers only",
              $"{entrances},{qi}:Trodden_Snow|{qi}:#45|8|0|{entrances}||6",
              $"{A2Where(d, 0, QuestHandlerKind.OnTrigger)}|{A2Where(d, 0, QuestHandlerKind.OnEventFinish)}|" +
              $"{d.States[0].Handlers.Count}|{d.States[0].Handlers.Count(h => h.Kind == QuestHandlerKind.OnTrade)}|" +
              $"{A2Where(d, 1, QuestHandlerKind.OnTrigger)}|{A2Where(d, 1, QuestHandlerKind.OnEventFinish)}|" +
              d.States[1].Handlers.Count);
    }

    static void RunC3A4Entrances()
    {
        var d = new AS.SugarCoatedDirective().Compile();
        int m = MS.SugarCoatedDirective;
        for (int state = 0; state < 2; state++)
        {
            foreach (var c in A4Cloisters)
            {
                var h = A4Handler(d, state, QuestHandlerKind.OnTrigger, c.Zone, c.Npc);
                // a fake: the seal held or not, the mission var, battlefieldWin
                Fake F(bool seal, int var, int win)
                {
                    var f = A4Fake(m, state == 0 ? m : m + 1);
                    if (seal) f.KeyItems[c.Seal] = true;
                    if (var != 0) f.MissionVars[$"{A4Asa}/{m}/{c.Var}"] = var;
                    if (win != 0) f.PlayerLocalVars["battlefieldWin"] = win;
                    return f;
                }
                int other = A4Cloisters.First(o => o.Bf != c.Bf).Bf;
                Check($"c3 A4 asa 4 section {state + 1} {c.Zone}:{c.Npc}: the seal at var 0: {c.Var} set to 1, " +
                      "POWER_STYMIES (the seal); the seal at var 0 with the win: the same; no seal at var 0: " +
                      "nothing; " +
                      "the seal at var 1 with this fight's win: 2; with another fight's win or none: nothing; at " +
                      "var 2 with this fight's win: 2 too; no seal with the win: nothing",
                      $"MessageSpecial({c.Stymies},{c.Seal})[Mission.SetVar({c.Var},1)]|" +
                      $"MessageSpecial({c.Stymies},{c.Seal})[Mission.SetVar({c.Var},1)]|null[]|" +
                      "ProgressEvent(2)[]|null[]|null[]|ProgressEvent(2)[]|null[]",
                      $"{A3Both(h, F(true, 0, 0))}|{A3Both(h, F(true, 0, c.Bf))}|{A3Both(h, F(false, 0, 0))}|" +
                      $"{A3Both(h, F(true, 1, c.Bf))}|{A3Both(h, F(true, 1, other))}|{A3Both(h, F(true, 1, 0))}|" +
                      $"{A3Both(h, F(true, 2, c.Bf))}|{A3Both(h, F(false, 1, c.Bf))}");
            }
        }
    }

    static void RunC3A4Snow()
    {
        var d = new AS.SugarCoatedDirective().Compile();
        int m = MS.SugarCoatedDirective;
        ushort qi = QC.Zone.QufimIsland;
        var snow = A4Handler(d, 0, QuestHandlerKind.OnTrigger, qi, QC.Npc.QufimIsland.TroddenSnow);
        var fin = A4Handler(d, 0, QuestHandlerKind.OnEventFinish, qi, id: 45);
        Fake F(params int[] seals)
        {
            var f = A4Fake(m, m);
            foreach (int k in seals) f.KeyItems[k] = true;
            return f;
        }
        // 0 to 6 of the counterseals (the first n of the Lua's table)
        Check("c3 A4 asa 4: Trodden Snow with 0 to 6 counterseals: nothing below 3, 45 from 3",
              "null|null|null|ProgressEvent(45)|ProgressEvent(45)|ProgressEvent(45)|ProgressEvent(45)",
              string.Join("|", Enumerable.Range(0, 7).Select(n => A2Reply(snow, F(A4Counterseals.Take(n).ToArray())))));
        // each counterseal counts: three of them by a window over the table, and the six Domina's seals count for none
        Check("c3 A4 asa 4: Trodden Snow: each counterseal counts (each window of three); the six Domina's seals and " +
              "two counterseals: nothing",
              "ProgressEvent(45)|ProgressEvent(45)|ProgressEvent(45)|ProgressEvent(45)|null",
              string.Join("|", Enumerable.Range(0, 4).Select(i => A2Reply(snow, F(A4Counterseals.Skip(i).Take(3)
                  .ToArray())))) + "|" +
              A2Reply(snow, F(A4Cloisters.Select(c => c.Seal).Concat(A4Counterseals.Take(2)).ToArray())));
        string clean = string.Join(",", new[]
        {
            KI.DominasScarletSeal, KI.DominasCeruleanSeal, KI.DominasEmeraldSeal, KI.DominasAmberSeal,
            KI.DominasVioletSeal, KI.DominasAzureSeal, KI.ScarletCounterseal, KI.CeruleanCounterseal,
            KI.EmeraldCounterseal, KI.AmberCounterseal, KI.VioletCounterseal, KI.AzureCounterseal,
        }.Select(k => $"Player.DelKeyItem({k})"));
        string[] gil = { "", "", "", "Player.GiveCurrency(gil,3000),", "Player.GiveCurrency(gil,10000),",
                         "Player.GiveCurrency(gil,30000),", "Player.GiveCurrency(gil,50000)," };
        Check("c3 A4 asa 4: 45's finish with 0 to 6 counterseals: the gil of the count (3000, 10000, 30000, 50000 " +
              "for 3 to 6; none below), then the six seals and six counterseals taken in the Lua's order, then the " +
              "mission completed",
              string.Join("|", gil.Select(g => $"{g}{clean},Mission.Complete()")),
              string.Join("|", Enumerable.Range(0, 7).Select(n => N6Run(fin, F(A4Counterseals.Take(n).ToArray())))));
        Check("c3 A4 asa 4: 45's finish counts each counterseal (each window of three: 3000)",
              string.Join("|", Enumerable.Repeat($"Player.GiveCurrency(gil,3000),{clean},Mission.Complete()", 4)),
              string.Join("|", Enumerable.Range(0, 4).Select(i => N6Run(fin, F(A4Counterseals.Skip(i).Take(3)
                  .ToArray())))));
    }

    static void RunC3A4Battlefields()
    {
        // each file's fields, from scripts/battlefields/Cloister_of_*/sugar-coated_directive.lua
        var files = new (BattlefieldScript Bf, string Const, string Folder, ushort Zone, int Id, int Index,
                         string Entry, string Exit, int Seal, string Var, string Prime)[]
        {
            (new QC.Battlefields.CloisterOfFlames.SugarCoatedDirective(),
             "SUGAR_COATED_DIRECTIVE_CLOISTER_OF_FLAMES", "Cloister_of_Flames", 207, 547, 3, "FP_Entrance",
             "Fire_Protocrystal", KI.DominasScarletSeal, "Mission[11][3]Ifrit", "IFRIT_PRIME_ASA"),
            (new QC.Battlefields.CloisterOfFrost.SugarCoatedDirective(),
             "SUGAR_COATED_DIRECTIVE_CLOISTER_OF_FROST", "Cloister_of_Frost", 203, 484, 4, "IP_Entrance",
             "Ice_Protocrystal", KI.DominasAzureSeal, "Mission[11][3]Shiva", "SHIVA_PRIME_ASA"),
            (new QC.Battlefields.CloisterOfGales.SugarCoatedDirective(),
             "SUGAR_COATED_DIRECTIVE_CLOISTER_OF_GALES", "Cloister_of_Gales", 201, 420, 4, "WP_Entrance",
             "Wind_Protocrystal", KI.DominasEmeraldSeal, "Mission[11][3]Garuda", "GARUDA_PRIME_ASA"),
            (new QC.Battlefields.CloisterOfStorms.SugarCoatedDirective(),
             "SUGAR_COATED_DIRECTIVE_CLOISTER_OF_STORMS", "Cloister_of_Storms", 202, 452, 4, "LP_Entrance",
             "Lightning_Protocrystal", KI.DominasVioletSeal, "Mission[11][3]Ramuh", "RAMUH_PRIME_ASA"),
            (new QC.Battlefields.CloisterOfTides.SugarCoatedDirective(),
             "SUGAR_COATED_DIRECTIVE_CLOISTER_OF_TIDES", "Cloister_of_Tides", 211, 611, 3, "WP_Entrance",
             "Water_Protocrystal", KI.DominasCeruleanSeal, "Mission[11][3]Leviathan", "LEVIATHAN_PRIME_ASA"),
            (new QC.Battlefields.CloisterOfTremors.SugarCoatedDirective(),
             "SUGAR_COATED_DIRECTIVE_CLOISTER_OF_TREMORS", "Cloister_of_Tremors", 209, 580, 4, "EP_Entrance",
             "Earth_Protocrystal", KI.DominasAmberSeal, "Mission[11][3]Titan", "TITAN_PRIME_ASA"),
        };
        foreach (var f in files)
        {
            var data = (BattlefieldMissionData)f.Bf.Data;
            Check($"c3 A4 {f.Folder} bf: the Lua file's fields: zone {f.Zone}, battlefield {f.Id}, no experience " +
                  $"lost, a mission, trusts, six, MAX_LEVEL, 30 minutes, index {f.Index}, every area, {f.Entry} in, " +
                  $"{f.Exit} out, the seal for every entrant and kept, ASA's Sugar-Coated Directive by {f.Var} at 1 " +
                  "(no status), 400 experience; nothing else",
                  $"{f.Const}|scripts/battlefields/{f.Folder}/sugar-coated_directive|{f.Zone}|{f.Id}|False|True|True|" +
                  $"6|MAX_LEVEL|0|1800|{f.Index}||{f.Entry}|{f.Exit}|{f.Seal}|False|True|||False|ASA|3||||||" +
                  $"{f.Var}|1|400|False|0|0|True|False|True|5|||False|0|0|0|0|0|0|0|0|0",
                  string.Join("|", f.Bf.ConstName, f.Bf.LegacyPath, data.ZoneId, data.BattlefieldId, data.CanLoseExp,
                      data.IsMission, data.AllowTrusts, data.MaxPlayers, data.LevelCapSetting, data.LevelCap,
                      data.TimeLimit, data.Index, data.AllowedAreas == null ? "" : string.Join(",", data.AllowedAreas),
                      string.Join(",", data.EntryNpcs), string.Join(",", data.ExitNpcs),
                      string.Join(",", data.RequiredKeyItems.Items.SelectMany(k => k.Ids)),
                      data.RequiredKeyItems.Items.Any(k => k.IsTable), data.RequiredKeyItems.Keep,
                      data.RequiredKeyItems.Message, data.RequiredKeyItems.DeleteMessage,
                      data.RequiredKeyItems.OnlyInitiator, data.MissionArea, data.Mission, data.MissionStatusArea,
                      data.MissionStatus, data.RequiredMissionStatus, data.SkipMissionStatus, data.RequiredItems,
                      data.RequiredVar, data.RequiredValue, data.GrantXP, data.GrantXPLockout, data.Area, data.Title,
                      data.AllowSubjob, data.CleanupDebuffs, data.ShowTimer, data.DelayToExit,
                      data.LossEventParams == null ? "" : "set", data.ArmouryCrates == null ? "" : "set",
                      data.Experimental, data.CsParam7, data.CsParam8, data.EssentialMobs.Count, data.Loot.Count,
                      data.Paths.Count, data.ProxyFields.Count, data.OnEventUpdate.Count, data.OnEventFinish.Count,
                      data.Callbacks.Count));
            var g = data.Groups.Single();
            Check($"c3 A4 {f.Folder} bf: one group: {f.Prime} +0, +1, +2 by area, whose allDeath wins; no other field",
                  $"{f.Prime}+0;{f.Prime}+1;{f.Prime}+2|True||||False|False|||False|False|False|0",
                  string.Join(";", g.AreaMobIds.Select(a => string.Join(" ", a.Select(x => $"{x.Key}+{x.Offset}")))) +
                  $"|{g.AllDeath != null}|{g.Mobs?.Length}|{g.MobIds?.Length}|{g.SuperlinkGroup}|{g.Superlink}|" +
                  $"{g.IsParty}|{g.Spawned}|{g.Stationary}|{g.Setup != null}|{g.RandomDeath != null}|" +
                  $"{g.Death != null}|{g.EssentialIndex}");
            string Won() => N6Try(() =>
            {
                var v = new BattlefieldViewFake { Area = 2 };
                g.AllDeath(new BattlefieldContextFake(f.Bf) { Battlefield = v }, null);
                return string.Join(",", v.Calls);
            });
            Check($"c3 A4 {f.Folder} bf: the group's allDeath: WON", "Battlefield.SetStatus(2)", Won());
            Check($"c3 A4 {f.Folder} bf: no hook overridden; its coverage labels",
                  $"|group:1:allDeath,requiredKeyItems,exit:{f.Exit}",
                  $"{string.Join(",", BattlefieldScript.HookNames.Where(f.Bf.Overrides))}|" +
                  string.Join(",", f.Bf.CoverageLabels()));
        }
    }

    // the framework's time-up (battlefield.lua:1022, BattlefieldFramework.OnBattlefieldTick) on each cloister's fight,
    // the fake engine's texts those of the zone's IDs.lua table (QC.Text): five play TIME_IN_THE_BATTLEFIELD_IS_UP,
    // set LOST and clean up; the Cloister of Gales' table has no such text, so the time-up throws before LOST (as
    // battlefield.lua:1039 raises), on every tick, and the fight never ends by time (kept bug 3)
    static void RunC3A4TimeUp()
    {
        var fights = new (string Name, BattlefieldScript Bf, ushort Zone, Type Texts)[]
        {
            ("Flames", new QC.Battlefields.CloisterOfFlames.SugarCoatedDirective(), QC.Zone.CloisterOfFlames,
             typeof(QC.Text.CloisterOfFlames)),
            ("Frost", new QC.Battlefields.CloisterOfFrost.SugarCoatedDirective(), QC.Zone.CloisterOfFrost,
             typeof(QC.Text.CloisterOfFrost)),
            ("Gales", new QC.Battlefields.CloisterOfGales.SugarCoatedDirective(), QC.Zone.CloisterOfGales,
             typeof(QC.Text.CloisterOfGales)),
            ("Storms", new QC.Battlefields.CloisterOfStorms.SugarCoatedDirective(), QC.Zone.CloisterOfStorms,
             typeof(QC.Text.CloisterOfStorms)),
            ("Tides", new QC.Battlefields.CloisterOfTides.SugarCoatedDirective(), QC.Zone.CloisterOfTides,
             typeof(QC.Text.CloisterOfTides)),
            ("Tremors", new QC.Battlefields.CloisterOfTremors.SugarCoatedDirective(), QC.Zone.CloisterOfTremors,
             typeof(QC.Text.CloisterOfTremors)),
        };
        // one tick with no time left: whether it ran or threw, the battlefield's calls, the player's
        string TimeUp(BattlefieldScript s, ushort zone, Type texts)
        {
            var bf = new BattlefieldViewFake { ZoneId = zone };
            var player = new BattlefieldPlayerFake { ZoneId = zone };
            string run;
            try
            {
                var e = new BattlefieldEngineFake { TimeRemaining = false };
                foreach (var field in texts.GetFields(BindingFlags.Public | BindingFlags.Static))
                    if (field.GetValue(null) is ZoneText t)
                        e.Texts[$"{t.Zone}:{t.Name}"] = t.Name == "TIME_IN_THE_BATTLEFIELD_IS_UP" ? 7237 : 1;
                bf.PlayerList.Add(player);
                new BattlefieldContextFake(s) { Battlefield = bf, Engine = e }.Framework.OnBattlefieldTick(1);
                run = "ran";
            }
            catch (Exception ex)
            {
                run = "threw: " + ex.Message;
            }
            return $"{run}|{string.Join(",", bf.Calls)}|{string.Join(",", player.Calls)}";
        }
        const string Ends = "ran|Battlefield.SetStatus(3),Battlefield.Cleanup(True)|Player.MessageSpecial(7237)";
        Check("c3 A4 bf: time up, the zone's own texts: Flames, Frost, Storms, Tides and Tremors the message, LOST " +
              "and the clean-up; Gales (no TIME_IN_THE_BATTLEFIELD_IS_UP in its IDs.lua) throws before LOST: no " +
              "message, no status, never ended by time",
              string.Join(";", fights.Select(x => x.Name == "Gales"
                  ? $"Gales:threw: zone {x.Zone} has no text TIME_IN_THE_BATTLEFIELD_IS_UP||"
                  : $"{x.Name}:{Ends}")),
              string.Join(";", fights.Select(x => $"{x.Name}:{TimeUp(x.Bf, x.Zone, x.Texts)}")));
    }
}
