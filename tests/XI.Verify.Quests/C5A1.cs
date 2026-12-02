// XI.Verify.Quests -- quest rework C5, branch A1 (the assault framework and the six assaults): the AssaultScript's
// hooks (InstanceAssault's methods and register()'s instanceObject, container.lua) and AssaultFramework's functions
// (container.lua's hook-side ones, loot.lua) over fakes, both sides of each condition, and each assault's data against
// its Lua file's last text. The expected calls were read from the Lua text (scripts/globals/assault/container.lua,
// loot.lua, scripts/assaults/...), not from the port. What the flows do not see (the armband part of
// registryRequirements, a creation that failed, content npcs and wall NPCs, the fireflies, a content with no
// releasePos, the lockbox's early returns and its second timer, a cap below the suggested level) is pinned here.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;
using XI.QuestContent.Assaults;

internal static partial class Program
{
    static void RunC5A1()
    {
        Console.WriteLine("\n== c5 a1: the assault framework and the assaults over fakes ==");
        C5A1Guard("framework", RunC5A1Framework);
        C5A1Guard("lockbox", RunC5A1Lockbox);
        C5A1Guard("leujaoam cleansing", RunC5A1Leujaoam);
        RunC5A1More();
    }

    // a test assault over the given data (the framework's defaults)
    sealed class C5A1Assault : AssaultScript
    {
        public C5A1Assault(AssaultData data) : base(data) { }
    }

    const int C5A1Zone = 69, C5A1Rune = 17060015, C5A1Box = 17060014;

    // Leujaoam Cleansing's data with changes
    static AssaultData C5A1Data(Func<AssaultData, AssaultData> change = null)
    {
        var d = QC.Assaults.LeujaoamSanctum.LeujaoamCleansing.Content;
        return change == null ? d : change(d);
    }

    static AssaultData C5A1With(AssaultData d, int? suggested = null, (int X, int Z)? release = null,
                                bool noRelease = false, AssaultEntrance entrance = null, bool noEntrance = false,
                                IReadOnlyList<AssaultGroup> npcs = null, IReadOnlyList<string> walls = null,
                                bool noLoot = false, int? progress = null, bool noProgress = false) => new AssaultData
    {
        AssaultId = d.AssaultId, InstanceId = d.InstanceId, ZoneId = d.ZoneId, ZoneFolder = d.ZoneFolder,
        InstanceName = d.InstanceName, AssaultArea = d.AssaultArea, RequiredOrders = d.RequiredOrders,
        SuggestedLevel = suggested ?? d.SuggestedLevel, BasePoints = d.BasePoints,
        RequiredProgress = noProgress ? null : progress ?? d.RequiredProgress,
        RuneOfReleasePos = d.RuneOfReleasePos, AncientBoxPos = d.AncientBoxPos,
        ReleasePos = noRelease ? null : release ?? d.ReleasePos,
        Entrance = noEntrance ? null : entrance ?? d.Entrance, Mobs = d.Mobs, Npcs = npcs ?? d.Npcs,
        WallNpcs = walls ?? d.WallNpcs, AppraisalReward = noLoot ? null : d.AppraisalReward,
        BonusLoot = noLoot ? null : d.BonusLoot,
    };

    sealed class C5A1Call
    {
        public InstanceContextFake Q;
        public InstanceRunFake Run;
        public InstanceEngineFake Engine;
        public AssaultEngineFake Assault;
        public AssaultTablesFake Tables;
        public BattlefieldPlayerFake Player;
        public BattlefieldNpcFake Box;

        // the calls of the run, the engine, the assault engine and the player, in that order, or what it threw
        public string Do(Action<IInstanceContext> hook)
        {
            try
            {
                hook(Q);
            }
            catch (Exception e)
            {
                return "threw " + e.GetType().Name + ": " + e.Message;
            }
            var all = new List<string>();
            all.AddRange(Run.Calls);
            all.AddRange(Engine.Calls);
            all.AddRange(Assault.Calls);
            if (Player != null) all.AddRange(Player.Calls.Select(c => $"{Player.CharId}:{c}"));
            return string.Join(" | ", all);
        }
    }

    // a Leujaoam char (orders, the assault current, level 75; the armband when asked)
    static BattlefieldPlayerFake C5A1Player(int id = 1, bool orders = true, bool armband = true, int current = 1,
                                            int level = 75)
    {
        var p = new BattlefieldPlayerFake { CharId = id, MainLevel = level, CurrentAssaultId = current };
        if (orders) p.KeyItems[QC.KeyItem.LeujaoamAssaultOrders] = true;
        if (armband) p.KeyItems[QC.KeyItem.AssaultArmband] = true;
        return p;
    }

    static C5A1Call C5A1Ctx(AssaultData data = null, BattlefieldPlayerFake player = null, bool run = true,
                            bool completed = false, int cap = 0)
    {
        data ??= C5A1Data();
        var engine = new InstanceEngineFake();
        foreach (var t in new[]
                 {
                     ("ASSAULT_START_OFFSET", 7467), ("TIME_TO_COMPLETE", 7528), ("MISSION_FAILED", 7529),
                     ("RUNE_UNLOCKED_POS", 7530), ("ITEM_CANNOT_BE_OBTAINED", 6387), ("PLAYER_OBTAINS_ITEM", 7332),
                     ("CANNOT_ENTER", 7000),
                 })
            engine.Texts[$"{C5A1Zone}/{t.Item1}"] = t.Item2;
        engine.MobIds[$"{C5A1Zone}/LEUJAOAM_WORM"] = 17059841;
        var r = new InstanceRunFake { Id = data.InstanceId, ZoneId = C5A1Zone, TimeLimit = 1800, Completed = completed,
                                      LevelCap = cap };
        var assault = new AssaultEngineFake();
        assault.NpcIds[$"{C5A1Zone}/RUNE_OF_RELEASE"] = C5A1Rune;
        assault.NpcIds[$"{C5A1Zone}/ANCIENT_LOCKBOX"] = C5A1Box;
        var box = new BattlefieldNpcFake { Id = C5A1Box };
        assault.Npcs[C5A1Rune] = new BattlefieldNpcFake { Id = C5A1Rune };
        assault.Npcs[C5A1Box] = box;
        assault.SuggestedLevels[data.AssaultId] = data.SuggestedLevel;
        var tables = new AssaultTablesFake();
        tables.MissionAreas[1] = 0;
        var q = new InstanceContextFake(new C5A1Assault(data), engine) { Player = player, Instance = run ? r : null };
        q.Facets[typeof(IAssaultEngine)] = assault;
        q.Facets[typeof(IAssaultTables)] = tables;
        if (player != null)
        {
            if (run) engine.Instances[player.CharId] = r;
            assault.PlayerZones[player.CharId] = C5A1Zone;
        }
        return new C5A1Call
        {
            Q = q, Run = r, Engine = engine, Assault = assault, Tables = tables, Player = player, Box = box,
        };
    }

    static void RunC5A1Framework()
    {
        // checkRequirements: each part alone decides (container.lua:213-219), then the armband for registry
        string Req(BattlefieldPlayerFake p, Action<BattlefieldPlayerFake> change = null)
        {
            change?.Invoke(p);
            var c = C5A1Ctx(player: p);
            return $"{c.Q.Script.RegistryRequirements(c.Q)}/{c.Q.Script.EntryRequirements(c.Q)}";
        }
        Check("c5 a1: checkRequirements, each part alone: all met, no orders, another assault, assaultEntered, " +
              "AssaultFailed, level 49, level 50 (registry/entry)",
              "True/True False/False False/False False/False False/False False/False True/True",
              string.Join(" ", new[]
              {
                  Req(C5A1Player()), Req(C5A1Player(orders: false)), Req(C5A1Player(current: 2)),
                  Req(C5A1Player(), p => p.CharVars["assaultEntered"] = 1),
                  Req(C5A1Player(), p => p.CharVars["AssaultFailed"] = 1),
                  Req(C5A1Player(level: 49)), Req(C5A1Player(level: 50)),
              }));
        Check("c5 a1: registryRequirements also needs the Assault Armband (entryRequirements does not)",
              "False/True", Req(C5A1Player(armband: false)));

        // onInstanceCreatedCallback: the run made, then a creation that failed
        {
            var p = C5A1Player();
            p.PlayerLocalVars["AssaultCap"] = 70;
            var c = C5A1Ctx(player: p);
            Check("c5 a1: onInstanceCreatedCallback: the cap, AssaultCap 0, Assault_Armband 1, the armband taken, " +
                  "then xi.instance's callback with the entrance (its member event 147/0)",
                  "Instance.SetLevelCap(70) | xi.instance.onInstanceCreatedCallback(player1,instance6900,147/0) | " +
                  "1:Player.SetLocalVar(AssaultCap,0) | 1:Player.SetCharVar(Assault_Armband,1,0) | " +
                  $"1:Player.DelKeyItem({QC.KeyItem.AssaultArmband})",
                  c.Do(q => q.Script.OnInstanceCreatedCallback(q)));
        }
        {
            var c = C5A1Ctx(player: C5A1Player(), run: false);
            c.Assault.Target = new BattlefieldNpcFake { Id = 17101318 };
            Check("c5 a1: onInstanceCreatedCallback with no instance: CANNOT_ENTER (the player's zone) from the " +
                  "player, instanceEntry 3 at the event target, nothing else",
                  "MessageTextSelf(player1,7000) | InstanceEntry(player1,npc17101318,3)",
                  c.Do(q => q.Script.OnInstanceCreatedCallback(q)));
        }

        // onInstanceSetup
        {
            var c = C5A1Ctx();
            string spawns = string.Join(" | ", Enumerable.Range(17059841, 15).Select(i => $"SpawnMob({i},6900)"));
            Check("c5 a1: onInstanceCreated (onInstanceSetup): the rune and the lockbox placed, the 15 worms, the " +
                  "lockbox's listener",
                  $"{spawns} | SetPos(npc{C5A1Rune},476,8.479,40,49) | SetPos(npc{C5A1Box},476,8.479,39,49) | " +
                  $"AddLockboxListener(npc{C5A1Box})",
                  c.Do(q => q.Script.OnInstanceCreated(q)));
        }
        {
            var d = C5A1With(C5A1Data(), npcs: new[] { new AssaultGroup("GUARD", 1) },
                             walls: new[] { "_WALL1", "_GONE", "_WALL2" }, noLoot: true);
            var c = C5A1Ctx(d);
            c.Assault.NpcIds[$"{C5A1Zone}/GUARD"] = 100;
            c.Assault.NpcIds[$"{C5A1Zone}/_WALL1"] = 200;
            c.Assault.NpcIds[$"{C5A1Zone}/_WALL2"] = 300;
            var npcs = new[] { 100, 101, 200, 300 }.Select(i => new BattlefieldNpcFake { Id = i }).ToList();
            foreach (var n in npcs) c.Assault.Npcs[n.Id] = n;
            string r = c.Do(q => q.Script.OnInstanceCreated(q));
            Check("c5 a1: onInstanceSetup's npcs (xi.status.NORMAL as the animation) and wall NPCs (OPEN_DOOR, the " +
                  "ipairs stopping at the first nil id), no loot: no listener",
                  "0,0,8,", string.Join(",", npcs.Select(n => string.Join("/", n.Animations))) +
                            (r.Contains("AddLockboxListener") ? "listener" : ""));
        }

        // afterInstanceRegistration
        {
            var p = C5A1Player();
            var c = C5A1Ctx(player: p);
            c.Tables.Fireflies[0] = QC.Item.CageOfAzouphFireflies;
            Check("c5 a1: afterInstanceRegister: assaultEntered, 100 points of the mission's area, " +
                  "ASSAULT_START_OFFSET + id, the minutes, no fireflies (the entrance has an entry event)",
                  "AddAssaultPoint(player1,0,100) | 1:Player.SetCharVar(assaultEntered,1,0) | " +
                  "1:Player.MessageSpecial(7468,1) | 1:Player.MessageSpecial(7528,30)",
                  c.Do(q => q.Script.AfterInstanceRegister(q)));
        }
        {
            var p = C5A1Player();
            var c = C5A1Ctx(C5A1With(C5A1Data(), noEntrance: true), p);
            c.Tables.Fireflies[0] = QC.Item.CageOfAzouphFireflies;
            c.Tables.MissionAreas.Clear();
            Check("c5 a1: afterInstanceRegister with no mission area and no entrance: no points, the area's " +
                  "fireflies",
                  $"AddTempItem(1,{QC.Item.CageOfAzouphFireflies}) | 1:Player.SetCharVar(assaultEntered,1,0) | " +
                  "1:Player.MessageSpecial(7468,1) | 1:Player.MessageSpecial(7528,30)",
                  c.Do(q => q.Script.AfterInstanceRegister(q)));
        }
        {
            var c = C5A1Ctx(C5A1With(C5A1Data(), noEntrance: true), C5A1Player());
            Check("c5 a1: afterInstanceRegister, no entrance, an area with no firefly: no temporary item",
                  False(c.Do(q => q.Script.AfterInstanceRegister(q)).Contains("AddTempItem")), "True");
        }

        // progress, completion, failure
        string Progress(AssaultData d, int progress, bool completed)
        {
            var c = C5A1Ctx(d, completed: completed);
            string r = c.Do(q => q.Script.OnInstanceProgressUpdate(q, progress));
            return r.Length == 0 ? "-" : r;
        }
        Check("c5 a1: onInstanceProgressUpdate: 14, 15, 16, 15 completed, 99 with no requiredProgress",
              "- Instance.Complete() Instance.Complete() - -",
              $"{Progress(C5A1Data(), 14, false)} {Progress(C5A1Data(), 15, false)} " +
              $"{Progress(C5A1Data(), 16, false)} {Progress(C5A1Data(), 15, true)} " +
              $"{Progress(C5A1With(C5A1Data(), noProgress: true), 99, false)}");
        {
            var c = C5A1Ctx();
            var p1 = C5A1Player(1);
            var p2 = C5A1Player(2);
            c.Run.CharList.Add(p1);
            c.Run.CharList.Add(p2);
            string r = c.Do(q => q.Script.OnInstanceComplete(q));
            Check("c5 a1: onInstanceComplete: the rune and the lockbox shown, RUNE_UNLOCKED_POS (x, z) for each",
                  $"SetStatus(npc{C5A1Rune},0) | SetStatus(npc{C5A1Box},0) || Player.MessageSpecial(7530,8,8) || " +
                  "Player.MessageSpecial(7530,8,8)",
                  $"{r} || {string.Join(" | ", p1.Calls)} || {string.Join(" | ", p2.Calls)}");
        }
        {
            var c = C5A1Ctx(C5A1With(C5A1Data(), release: (7, 3)));
            var p1 = C5A1Player(1);
            c.Run.CharList.Add(p1);
            c.Do(q => q.Script.OnInstanceComplete(q));
            Check("c5 a1: onInstanceComplete's RUNE_UNLOCKED_POS takes releasePos x, then z",
                  "Player.MessageSpecial(7530,7,3)", string.Join(" | ", p1.Calls));
        }
        {
            var c = C5A1Ctx(C5A1With(C5A1Data(), noRelease: true));
            var p1 = C5A1Player(1);
            c.Run.CharList.Add(p1);
            Check("c5 a1: onInstanceComplete with no releasePos: messageSpecial(RUNE_UNLOCKED_POS, nil, nil)",
                  $"SetStatus(npc{C5A1Rune},0) | SetStatus(npc{C5A1Box},0) | MessageSpecialNil(player1,7530)",
                  c.Do(q => q.Script.OnInstanceComplete(q)));
        }
        {
            var c = C5A1Ctx();
            var p1 = C5A1Player(1);
            var p2 = C5A1Player(2);
            c.Run.CharList.Add(p1);
            c.Run.CharList.Add(p2);
            c.Run.MobList.Add(new BattlefieldMobFake { Id = 17059841 });
            c.Run.MobList.Add(new BattlefieldMobFake { Id = 17059845 });
            string r = c.Do(q => q.Script.OnInstanceFailure(q));
            Check("c5 a1: onInstanceFailure (onAssaultFail): each mob despawned, then for each char MISSION_FAILED " +
                  "(10, 10), assaultEntered 0, AssaultFailed 1, 102",
                  "DespawnMob(17059841,instance6900) | DespawnMob(17059845,instance6900) || " +
                  "Player.MessageSpecial(7529,10,10) | Player.SetCharVar(assaultEntered,0,0) | " +
                  "Player.SetCharVar(AssaultFailed,1,0) | Player.StartEvent(102) || same",
                  r + " || " + string.Join(" | ", p1.Calls) + " || " +
                  (p2.Calls.SequenceEqual(p1.Calls) ? "same" : string.Join(" | ", p2.Calls)));
        }
        {
            var c = C5A1Ctx(player: C5A1Player());
            Check("c5 a1: onEventUpdate and onEventFinish do nothing (container.lua:125-129)", "",
                  c.Do(q =>
                  {
                      q.Script.OnEventUpdate(q, 140, 4);
                      q.Script.OnEventFinish(q, 140, 4);
                  }));
        }
        {
            var c = C5A1Ctx();
            Check("c5 a1: onInstanceTimeUpdate is xi.instance.updateInstanceTime with the content zone's texts",
                  "xi.instance.updateInstanceTime(6900,61,69)", c.Do(q => q.Script.OnInstanceTimeUpdate(q, 61)));
        }

        // the framework's enum values, read from the Lua enum files
        Check("c5 a1: xi.status.NORMAL, DISAPPEAR and xi.animation.OPEN_DOOR",
              $"{C5LuaNumber("scripts/enum/status.codegen.lua", "NORMAL", 0)} " +
              $"{C5LuaNumber("scripts/enum/status.codegen.lua", "DISAPPEAR", 2)} " +
              $"{C5LuaNumber("scripts/enum/animation.codegen.lua", "OPEN_DOOR", 8)}",
              $"{AssaultFramework.StatusNormal} {AssaultFramework.StatusDisappear} " +
              $"{AssaultFramework.AnimationOpenDoor}");
        Check("c5 a1: the assault labels are register()'s eleven fields",
              "instance:registryRequirements,instance:entryRequirements,instance:afterInstanceRegister," +
              "instance:onInstanceCreated,instance:onInstanceCreatedCallback,instance:onInstanceTimeUpdate," +
              "instance:onInstanceFailure,instance:onInstanceProgressUpdate,instance:onInstanceComplete," +
              "instance:onEventUpdate,instance:onEventFinish",
              string.Join(",", new QC.Assaults.LeujaoamSanctum.LeujaoamCleansing().CoverageLabels()));
    }

    static string False(bool b) => b ? "False" : "True";

    static void RunC5A1Lockbox()
    {
        C5A1Call Box(int cap = 0, bool completed = true, bool run = true, int suggested = 50, int freeSlots = 30)
        {
            var p = C5A1Player();
            p.FreeSlots = freeSlots;
            var c = C5A1Ctx(C5A1With(C5A1Data(), suggested: suggested), p, run, completed, cap);
            c.Q.Npc = c.Box;
            c.Run.CharList.Add(p);
            return c;
        }
        {
            var c = Box();
            c.Assault.Rolls.Enqueue(7000);
            c.Assault.Rolls.Enqueue(1);
            c.Assault.Rolls.Enqueue(5001);
            c.Assault.Rolls.Enqueue(1000);
            Check("c5 a1: the lockbox, no cap: the unappraised item rolled (7000 of 7000/3000: the ring) and given " +
                  "with the assault's appraisal, PLAYER_OBTAINS_ITEM for each char, the 'open' animation, open 1, " +
                  "untargetable, the two timers (15 s 'kesu', 16 s DISAPPEAR), the bonus loot to the pool",
                  $"utils.selectFromLootGroups(player1,{QC.Item.UnappraisedRing}) | " +
                  $"SetNpcLocalVar(npc{C5A1Box},UnappraisedItem,{QC.Item.UnappraisedRing}) | " +
                  $"AddAppraisedItem(player1,{QC.Item.UnappraisedRing},1) | " +
                  $"MessageName(player1,7332,player1,{QC.Item.UnappraisedRing}) | " +
                  $"EntityAnimationPacket(npc{C5A1Box},OPEN_CRATE_GLOW) | SetNpcLocalVar(npc{C5A1Box},open,1) | " +
                  $"SetUntargetable(npc{C5A1Box},True) | TimerAnimation(npc{C5A1Box},15000,STATUS_DISAPPEAR) | " +
                  $"TimerStatus(npc{C5A1Box},16000,2) | " +
                  $"utils.selectFromLootGroups(player1,{QC.Item.Remedy}|{QC.Item.Remedy}|{QC.Item.HiPotionP3}) | " +
                  $"1:Player.AddTreasure({QC.Item.Remedy},{C5A1Box}) | 1:Player.AddTreasure({QC.Item.Remedy}," +
                  $"{C5A1Box}) | 1:Player.AddTreasure({QC.Item.HiPotionP3},{C5A1Box})",
                  c.Do(q => ((AssaultScript)q.Script).OnLockboxOpen(q)));
        }
        {
            var c = Box();
            c.Assault.Rolls.Enqueue(7001);
            c.Assault.Rolls.Enqueue(1);
            c.Assault.Rolls.Enqueue(1);
            c.Assault.Rolls.Enqueue(1001);
            string r = c.Do(q => ((AssaultScript)q.Script).OnLockboxOpen(q));
            Check("c5 a1: the lockbox's rolls: 7001 is the box, a NONE roll gives nothing",
                  $"{QC.Item.UnappraisedBox} {QC.Item.Remedy}|{QC.Item.HiPotionP3}",
                  Regex.Match(r, @"AddAppraisedItem\(player1,(\d+)").Groups[1].Value + " " +
                  Regex.Match(r, @"selectFromLootGroups\(player1,([0-9|]+)\) \| 1:").Groups[1].Value);
        }
        string Kinds(C5A1Call c)
        {
            string r = c.Do(q => ((AssaultScript)q.Script).OnLockboxOpen(q));
            return r.Length == 0 ? "nothing" : string.Join(",", r.Split(" | ").Select(x => x.Split('(')[0]));
        }
        {
            var c = Box();
            c.Assault.NpcVars[$"{C5A1Box}/open"] = 1;
            Check("c5 a1: the lockbox already open: nothing", "nothing", Kinds(c));
        }
        Check("c5 a1: the lockbox with no instance, then not completed: nothing", "nothing nothing",
              $"{Kinds(Box(run: false))} {Kinds(Box(completed: false))}");
        {
            var c = Box(cap: 60, suggested: 70);
            Check("c5 a1: the lockbox, cap 60 below the suggested 70: no unappraised item, the rest as ever",
                  "EntityAnimationPacket,SetNpcLocalVar,SetUntargetable,TimerAnimation,TimerStatus," +
                  "utils.selectFromLootGroups,1:Player.AddTreasure,1:Player.AddTreasure,1:Player.AddTreasure",
                  Kinds(c));
        }
        {
            var c = Box(cap: 70, suggested: 70);
            Check("c5 a1: the lockbox, cap 70 at the suggested 70: the item", "True",
                  Kinds(c).StartsWith("utils.selectFromLootGroups,SetNpcLocalVar,AddAppraisedItem").ToString());
        }
        {
            var c = Box();
            c.Assault.SuggestedLevels.Clear();
            var p = (BattlefieldPlayerFake)c.Q.Player;
            c.Run.LevelCap = 1;
            Check("c5 a1: canGetUnappraisedItem with no content: the suggested level reads 0 (cap 1 passes)", "True",
                  AssaultFramework.CanGetUnappraisedItem(c.Q, p.CurrentAssault).ToString());
        }
        {
            var c = Box();
            c.Assault.NpcVars[$"{C5A1Box}/UnappraisedItem"] = QC.Item.UnappraisedBox;
            string r = c.Do(q => ((AssaultScript)q.Script).OnLockboxOpen(q));
            Check("c5 a1: an unappraised item already picked: not rolled again, given",
                  $"True AddAppraisedItem(player1,{QC.Item.UnappraisedBox},1)",
                  $"{r.Split(" | ")[0].StartsWith("AddAppraisedItem")} " +
                  Regex.Match(r, @"AddAppraisedItem\([^)]*\)").Value);
        }
        {
            var c = Box(freeSlots: 0);
            c.Assault.Rolls.Enqueue(1);
            Check("c5 a1: the lockbox with no free slot: ITEM_CANNOT_BE_OBTAINED (the player's zone) and stop",
                  $"utils.selectFromLootGroups(player1,{QC.Item.UnappraisedRing}) | " +
                  $"SetNpcLocalVar(npc{C5A1Box},UnappraisedItem,{QC.Item.UnappraisedRing}) | " +
                  $"1:Player.MessageSpecial(6387,{QC.Item.UnappraisedRing})",
                  c.Do(q => ((AssaultScript)q.Script).OnLockboxOpen(q)));
        }
        {
            var c = Box(freeSlots: 1);
            c.Assault.Rolls.Enqueue(1);
            Check("c5 a1: one free slot is enough", "True",
                  c.Do(q => ((AssaultScript)q.Script).OnLockboxOpen(q)).Contains("AddAppraisedItem").ToString());
        }
        {
            var p = C5A1Player();
            var c = C5A1Ctx(C5A1With(C5A1Data(), noLoot: true), p, completed: true);
            c.Q.Npc = c.Box;
            Check("c5 a1: onLockboxOpen with no appraisalReward: nothing", "",
                  c.Do(q => ((AssaultScript)q.Script).OnLockboxOpen(q)));
        }
    }

    // the assault file's last text (the tree's, or git's once deleted); null (and a failed check) when not found
    static string C5A1LuaText(string file)
    {
        string root = QuestsLuaRoot();
        if (root == null || File.Exists(Path.Combine(root, "SNAPSHOT"))) return null;
        var texts = LuaQuestTexts(root, new[] { file }, out _);
        if (texts.TryGetValue(file, out var text)) return text;
        Bad($"c5 a1: no text of {file}");
        return null;
    }

    // the data as the Lua file writes it, in its fields' order, from the C# data (the check compares it with the same
    // fields read from the Lua text)
    static string C5A1DataLine(AssaultData d)
    {
        string N(double v) => v.ToString("0.000", CultureInfo.InvariantCulture);
        string Pos((double X, double Y, double Z, int Rot)? p) =>
            p is { } v ? $"{N(v.X)},{N(v.Y)},{N(v.Z)},{v.Rot}" : "nil";
        string Loot(IReadOnlyList<BattlefieldLootGroup> g) => g == null ? "nil" :
            string.Join(";", g.Select(x => string.Join(",", x.Entries.Select(e => $"{e.ItemId}:{e.Weight}"))));
        return $"rune={Pos(d.RuneOfReleasePos)} box={Pos(d.AncientBoxPos)} " +
               $"release={(d.ReleasePos is { } r ? $"{r.X},{r.Z}" : "nil")} suggested={d.SuggestedLevel} " +
               $"points={d.BasePoints?.ToString() ?? "nil"} progress={d.RequiredProgress?.ToString() ?? "nil"} " +
               $"entry={string.Join(",", d.Entrance.EntryEvent)} confirm={d.Entrance.ConfirmEvent.Csid}," +
               $"{d.Entrance.ConfirmEvent.Option} " +
               $"member={d.Entrance.MemberEvent.Csid},{d.Entrance.MemberEvent.Option} " +
               $"mobs={string.Join(";", d.Mobs.Select(m => $"{m.Key}+{m.Offset}"))} " +
               $"walls={string.Join(";", d.WallNpcs)} appraisal={Loot(d.AppraisalReward)} bonus={Loot(d.BonusLoot)}";
    }

    // the same fields read from the Lua text (items by their xi.item names through the generated Item constants)
    static string C5A1LuaDataLine(string text)
    {
        string N(string v) => double.Parse(v, CultureInfo.InvariantCulture).ToString("0.000",
            CultureInfo.InvariantCulture);
        string Pos(string field)
        {
            var m = Regex.Match(text, field + @"\s*=\s*\{\s*x\s*=\s*([-0-9.]+),\s*y\s*=\s*([-0-9.]+),\s*z\s*=\s*" +
                                      @"([-0-9.]+),\s*rot\s*=\s*([0-9]+)\s*\}");
            return m.Success ? $"{N(m.Groups[1].Value)},{N(m.Groups[2].Value)},{N(m.Groups[3].Value)}," +
                               $"{m.Groups[4].Value}" : "nil";
        }
        string One(string pattern) => Regex.Match(text, pattern) is { Success: true } m ? m.Groups[1].Value : "nil";
        string List(string field) =>
            Regex.Replace(One(field + @"\s*=\s*\{([^}]*)\}"), @"\s+", "");
        var release = Regex.Match(text, @"releasePos\s*=\s*\{\s*x\s*=\s*(\d+),\s*z\s*=\s*(\d+)\s*\}");
        string Item(string name)
        {
            string ident = string.Concat(name.ToLowerInvariant().Split('_')
                .Select(w => w.Length == 0 ? "" : char.ToUpperInvariant(w[0]) + w.Substring(1)));
            var f = typeof(QC.Item).GetField(ident);
            return f == null ? "?" + name : Convert.ToString(f.GetRawConstantValue(), CultureInfo.InvariantCulture);
        }
        string Loot(string field)
        {
            int at = text.IndexOf(field, StringComparison.Ordinal);
            if (at < 0) return "nil";
            // the field's table: from its first '{' to the matching '}'
            int start = text.IndexOf('{', at), depth = 0, end = start;
            for (; end < text.Length; end++)
            {
                if (text[end] == '{') depth++;
                else if (text[end] == '}' && --depth == 0) break;
            }
            string body = text.Substring(start + 1, end - start - 1);
            var groups = new List<string>();
            int d = 0, gs = -1;
            for (int i = 0; i < body.Length; i++)
            {
                if (body[i] == '{' && d++ == 0) gs = i;
                else if (body[i] == '}' && --d == 0)
                    groups.Add(string.Join(",", Regex.Matches(body.Substring(gs, i - gs),
                            @"itemId\s*=\s*xi\.item\.([A-Z0-9_]+),\s*weight\s*=\s*(\d+)")
                        .Select(m => $"{Item(m.Groups[1].Value)}:{m.Groups[2].Value}")));
            }
            return string.Join(";", groups);
        }
        string mobs = string.Join(";", Regex.Matches(text, @"baseID\s*=\s*ID\.mob\.([A-Z0-9_]+),\s*offset\s*=\s*(\d+)")
            .Select(m => $"{m.Groups[1].Value}+{m.Groups[2].Value}"));
        string walls = One(@"wallNPCs\s*=\s*\{([^}]*)\}");
        walls = walls == "nil" ? "" : string.Join(";", Regex.Matches(walls, @"ID\.npc\.([A-Za-z0-9_]+)")
            .Select(m => m.Groups[1].Value));
        return $"rune={Pos("runeOfReleasePos")} box={Pos("ancientBoxPos")} " +
               $"release={(release.Success ? $"{release.Groups[1].Value},{release.Groups[2].Value}" : "nil")} " +
               $"suggested={One(@"suggestedLevel\s*=\s*(\d+)")} points={One(@"basePoints\s*=\s*(\d+)")} " +
               $"progress={One(@"requiredProgress\s*=\s*(\d+)")} entry={List("entryEvent")} " +
               $"confirm={List("confirmEvent")} member={List("memberEvent")} mobs={mobs} walls={walls} " +
               $"appraisal={Loot("appraisalReward")} bonus={Loot("bonusLoot")}";
    }

    // xi.assault.<table>.<NAME> from scripts/enum/assault.lua: the table's block, then the name in it
    static int C5A1Enum(string table, string name, int snapshot)
    {
        string root = QuestsLuaRoot();
        if (root == null || File.Exists(Path.Combine(root, "SNAPSHOT"))) return snapshot;
        string text = File.ReadAllText(Path.Combine(root, "scripts/enum/assault.lua"));
        var block = Regex.Match(text, @"xi\.assault\." + table + @"\s*=\s*\{([^}]*)\}");
        var m = block.Success ? Regex.Match(block.Groups[1].Value, @"\b" + name + @"\s*=\s*(\d+)") : Match.Empty;
        if (m.Success) return int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        Bad($"c5 a1: xi.assault.{table}.{name} not found");
        return -1;
    }

    // one assault's data against its Lua file: the ids from enum/assault.lua and the zone, every field from the text
    static void C5A1CheckData(string name, AssaultData d, string file, string constant, string area, int zone,
                              int orders)
    {
        Check($"c5 a1: {name}: the mission, instance and area ids (scripts/enum/assault.lua)",
              $"{C5A1Enum("mission", constant, d.AssaultId)}/{C5A1Enum("instance", constant, d.InstanceId)}/" +
              $"{C5A1Enum("assaultArea", area, d.AssaultArea)}",
              $"{d.AssaultId}/{d.InstanceId}/{d.AssaultArea}");
        Check($"c5 a1: {name}: the zone, the orders and the entrance's instance", $"{zone}/{orders}/{d.InstanceId}",
              $"{d.ZoneId}/{d.RequiredOrders}/{d.Entrance.InstanceId}");
        string text = C5A1LuaText(file);
        if (text != null)
            Check($"c5 a1: {name}: the data against {file}", C5A1LuaDataLine(text), C5A1DataLine(d));
    }

    static void RunC5A1Leujaoam()
    {
        var s = new QC.Assaults.LeujaoamSanctum.LeujaoamCleansing();
        Check("c5 a1: leujaoam cleansing: the key, the LegacyPath and the validator",
              "instance.leujaoam_sanctum.leujaoam_cleansing scripts/assaults/Leujaoam_Sanctum/leujaoam_cleansing ",
              $"{s.Key} {s.LegacyPath} {string.Join(";", InstanceScriptValidator.Validate(s))}");
        C5A1CheckData("leujaoam cleansing", s.Data, "scripts/assaults/Leujaoam_Sanctum/leujaoam_cleansing.lua",
                      "LEUJAOAM_CLEANSING", "LEUJAOAM_SANCTUM", QC.Zone.LeujaoamSanctum,
                      QC.KeyItem.LeujaoamAssaultOrders);
    }
}
