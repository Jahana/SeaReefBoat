// XI.Quests -- quest rework C5 P1: the fakes of an instance hook's call (IInstanceContext, IInstanceRun,
// IInstanceEngine, IInstanceTriggerArea), for the fake checks of XI.Verify.Quests. State in fields a test sets; every
// call that does something recorded in Calls (the run's and the engine's own lists; the players' and mobs' in theirs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace XI.Quests.Authoring
{
    public sealed class InstanceRunFake : IInstanceRun
    {
        public readonly List<string> Calls = new List<string>();

        private void Rec(string member, params object[] args) =>
            Calls.Add($"Instance.{member}({InstanceEngineFake.Args(args)})");

        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int ZoneId { get; set; }
        public int EntranceZoneId { get; set; }
        public int LevelCap { get; set; }
        public void SetLevelCap(int cap)
        {
            Rec("SetLevelCap", cap);
            LevelCap = cap;
        }

        public List<IBattlefieldPlayer> CharList { get; } = new List<IBattlefieldPlayer>();
        public List<IBattlefieldMob> MobList { get; } = new List<IBattlefieldMob>();
        public List<IBattlefieldNpc> NpcList { get; } = new List<IBattlefieldNpc>();
        public List<IBattlefieldMob> PetList { get; } = new List<IBattlefieldMob>();
        public List<IBattlefieldMob> AllyList { get; } = new List<IBattlefieldMob>();
        public IReadOnlyList<IBattlefieldPlayer> Chars() => CharList.ToList();
        public IReadOnlyList<IBattlefieldMob> Mobs() => MobList.ToList();
        public IReadOnlyList<IBattlefieldNpc> Npcs() => NpcList.ToList();
        public IReadOnlyList<IBattlefieldMob> Pets() => PetList.ToList();
        public IReadOnlyList<IBattlefieldMob> Allies() => AllyList.ToList();

        public int TimeLimit { get; set; }
        public void SetTimeLimit(int seconds)
        {
            Rec("SetTimeLimit", seconds);
            TimeLimit = seconds;
        }

        public (double X, double Y, double Z, int Rot) Entry { get; set; }
        public (double X, double Y, double Z, int Rot) EntryPos() => Entry;
        public int LastTimeUpdate { get; set; }
        public void SetLastTimeUpdate(int seconds)
        {
            Rec("SetLastTimeUpdate", seconds);
            LastTimeUpdate = seconds;
        }

        public int Progress { get; set; }
        // live setProgress also runs onInstanceProgressUpdate; a test that needs it calls the hook itself
        public void SetProgress(int progress)
        {
            Rec("SetProgress", progress);
            Progress = progress;
        }

        public int Stage { get; set; }
        public void SetStage(int stage)
        {
            Rec("SetStage", stage);
            Stage = stage;
        }

        public int WipeTime { get; set; }
        public void SetWipeTime(int seconds)
        {
            Rec("SetWipeTime", seconds);
            WipeTime = seconds;
        }

        public bool Failed { get; set; }
        public void Fail()
        {
            Rec("Fail");
            Failed = true;
        }

        public bool Completed { get; set; }
        public void Complete()
        {
            Rec("Complete");
            Completed = true;
        }

        public readonly Dictionary<int, IBattlefieldMob> Entities = new Dictionary<int, IBattlefieldMob>();
        public IBattlefieldMob Entity(int targId, int? filter = null)
        {
            Rec("Entity", targId, filter);
            return Entities.TryGetValue(targId, out var e) ? e : null;
        }

        public IBattlefieldMob InsertAlly(int groupId)
        {
            Rec("InsertAlly", groupId);
            return null;
        }

        public readonly Dictionary<string, double> LocalVars = new Dictionary<string, double>();
        public double LocalVar(string name) => LocalVars.TryGetValue(name, out var v) ? v : 0;
        public void SetLocalVar(string name, double value)
        {
            Rec("SetLocalVar", name, value);
            LocalVars[name] = value;
        }
    }

    public sealed class InstanceTriggerAreaFake : IInstanceTriggerArea
    {
        public int Id { get; set; }
    }

    public sealed class InstanceEngineFake : IInstanceEngine
    {
        public readonly List<string> Calls = new List<string>();

        private void Rec(string member, params object[] args) => Calls.Add($"{member}({Args(args)})");

        // a call's arguments as the record writes them: invariant, ',' between
        internal static string Args(object[] args) =>
            string.Join(",", args.Select(a => Convert.ToString(a, CultureInfo.InvariantCulture)));

        private static string Who(IBattlefieldEntity e) =>
            e == null ? "nil" : (BattlefieldMobFake.EntityId(e)?.ToString(CultureInfo.InvariantCulture) ?? "?");

        // zones[zone].text and zones[zone].mob, by "<zone>/<name>"
        public readonly Dictionary<string, int> Texts = new Dictionary<string, int>();
        public readonly Dictionary<string, int> MobIds = new Dictionary<string, int>();
        public int? Text(int zone, string name) => Texts.TryGetValue($"{zone}/{name}", out var v) ? v : null;
        public int? ZoneMobId(int zone, string key) => MobIds.TryGetValue($"{zone}/{key}", out var v) ? v : null;

        // player:getInstance(), by the player's id
        public readonly Dictionary<int, IInstanceRun> Instances = new Dictionary<int, IInstanceRun>();
        public IInstanceRun InstanceOf(IBattlefieldPlayer player) =>
            Instances.TryGetValue(player.Id, out var r) ? r : null;

        public void AddTempItem(IBattlefieldPlayer player, int item) => Rec("AddTempItem", Who(player), item);

        // SpawnMob(id, instance): the mob of Spawnable when there is one (recorded either way)
        public readonly Dictionary<int, IBattlefieldMob> Spawnable = new Dictionary<int, IBattlefieldMob>();
        public IBattlefieldMob SpawnMob(int id, IInstanceRun instance)
        {
            Rec("SpawnMob", id, instance == null ? "nil" : instance.Id.ToString(CultureInfo.InvariantCulture));
            return Spawnable.TryGetValue(id, out var m) ? m : null;
        }

        public void OnInstanceCreatedCallback(IBattlefieldPlayer player, IInstanceRun instance) =>
            Rec("xi.instance.onInstanceCreatedCallback", Who(player), instance?.Id);

        public void UpdateInstanceTime(IInstanceRun instance, int elapsed, int zone) =>
            Rec("xi.instance.updateInstanceTime", instance?.Id, elapsed, zone);

        // utils.randomEntry: the entry at Pick (0-based) of the list, or null for an empty list
        public int Pick { get; set; }
        public IBattlefieldPlayer RandomEntry(IReadOnlyList<IBattlefieldPlayer> players)
        {
            Rec("utils.randomEntry", players.Count);
            return players.Count == 0 ? null : players[Math.Min(Pick, players.Count - 1)];
        }

        public void StartAssist(IBattlefieldMob entity, int assistMode) =>
            Rec("xi.ally.startAssist", Who(entity), assistMode);

        public int VanadielUniqueDay { get; set; }

        // quest rework C5 I1: zones[zone].npc by "<zone>/<key>"; GetMobByID / GetNPCByID by id (recorded either way)
        public readonly Dictionary<string, int> NpcIds = new Dictionary<string, int>();
        public int? ZoneNpcId(int zone, string key) => NpcIds.TryGetValue($"{zone}/{key}", out var v) ? v : null;
        public readonly Dictionary<int, IBattlefieldMob> MobsById = new Dictionary<int, IBattlefieldMob>();
        public IBattlefieldMob MobById(int id, IInstanceRun instance)
        {
            Rec("GetMobByID", id, RunId(instance));
            return MobsById.TryGetValue(id, out var m) ? m : null;
        }
        // the NPC facet is C5 I2's (IInstanceNpc : IBattlefieldNpc; the fake InstanceNpcFake)
        public readonly Dictionary<int, IInstanceNpc> NpcsById = new Dictionary<int, IInstanceNpc>();
        public IInstanceNpc NpcById(int id, IInstanceRun instance)
        {
            Rec("GetNPCByID", id, RunId(instance));
            return NpcsById.TryGetValue(id, out var n) ? n : null;
        }
        public void DespawnMob(int id, IInstanceRun instance) => Rec("DespawnMob", id, RunId(instance));

        private static string RunId(IInstanceRun instance) =>
            instance == null ? "nil" : instance.Id.ToString(CultureInfo.InvariantCulture);

        // ---- quest rework C5 I2 ----

        public uint SystemTime { get; set; }
        public uint GetSystemTime() => SystemTime;
        public int VanadielDayOfTheWeek { get; set; }

        // math.randomInt: the next of Rolls (recorded), else lower
        public readonly Queue<int> Rolls = new Queue<int>();
        public int RandomInt(int lower, int upper)
        {
            int v = Rolls.Count > 0 ? Rolls.Dequeue() : lower;
            Rec("math.randomInt", lower, upper, v);
            return v;
        }

        // utils.randomEntry over numbers: the entry at Pick (0-based)
        public int RandomEntry(IReadOnlyList<int> values)
        {
            Rec("utils.randomEntry", "{" + string.Join(" ", values) + "}");
            return values[Math.Min(Pick, values.Count - 1)];
        }

        // zones[zone]<path>, by "<zone>/<part>/<part>..." (the parts as invariant text)
        public readonly Dictionary<string, int> ZoneValues = new Dictionary<string, int>();
        public readonly Dictionary<string, int[]> ZonePairLists = new Dictionary<string, int[]>();
        public readonly Dictionary<string, double[]> ZoneArrays = new Dictionary<string, double[]>();
        // the paths whose table holds a table where pairs' caller wants a number ({ MOBS_START = { ... } }): ZonePairs
        // raises, as the live one does
        public readonly HashSet<string> ZonePairTables = new HashSet<string>();
        public static string PathKey(int zone, object[] path) =>
            zone.ToString(CultureInfo.InvariantCulture) + "/" + Args(path).Replace(',', '/');
        public int? ZoneValue(int zone, params object[] path) =>
            ZoneValues.TryGetValue(PathKey(zone, path), out var v) ? v : null;
        public IReadOnlyList<int> ZonePairs(int zone, params object[] path) =>
            ZonePairTables.Contains(PathKey(zone, path))
                ? throw new InvalidOperationException("pairs: a table where a number was looked for")
                : ZonePairLists.TryGetValue(PathKey(zone, path), out var v) ? v
                : throw new InvalidOperationException($"pairs over nil: {PathKey(zone, path)}");
        public IReadOnlyList<double> ZoneArray(int zone, params object[] path) =>
            ZoneArrays.TryGetValue(PathKey(zone, path), out var v) ? v
                : throw new InvalidOperationException($"unpack of nil: {PathKey(zone, path)}");

        // Lua globals by path; <path>[index] by "<path>[<index>]"
        public readonly Dictionary<string, double> Globals = new Dictionary<string, double>();
        public readonly Dictionary<string, double[]> GlobalEntries = new Dictionary<string, double[]>();
        public readonly Dictionary<string, int> GlobalLengths = new Dictionary<string, int>();
        public double? GlobalNumber(string path) => Globals.TryGetValue(path, out var v) ? v : null;
        public int GlobalLength(string path) => GlobalLengths.TryGetValue(path, out var v) ? v : 0;
        public IReadOnlyList<double> GlobalEntry(string path, int index) =>
            GlobalEntries.TryGetValue($"{path}[{index}]", out var v) ? v
                : throw new InvalidOperationException($"attempt to index a nil value ({path}[{index}])");

        // a call's arguments as the record writes them: a run "instance", a player or mob by its id, an IDs value as
        // the Lua text it stands for
        private static string Arg(object a) => a switch
        {
            null => "nil",
            IInstanceRun => "instance",
            IBattlefieldEntity e => Who(e),
            bool b => b ? "true" : "false",
            _ => Convert.ToString(a, CultureInfo.InvariantCulture),
        };

        // Lua functions by path: Truths answers CallTruth (false when absent)
        public readonly Dictionary<string, bool> Truths = new Dictionary<string, bool>();
        public void Call(string path, params object[] args) =>
            Calls.Add($"{path}({string.Join(",", args.Select(Arg))})");
        public bool CallTruth(string path, params object[] args)
        {
            Call(path, args);
            return Truths.TryGetValue(path, out var t) && t;
        }

        public void MessageName(IBattlefieldPlayer player, int textId, IBattlefieldEntity entity, params int[] args) =>
            Rec("messageName", new object[] { Who(player), textId, Who(entity) }.Concat(args.Cast<object>()).ToArray());
        public void SetInstance(IBattlefieldPlayer player, IInstanceRun instance) =>
            Rec("setInstance", Who(player), instance == null ? "nil" : "instance");
        public void Countdown(IBattlefieldPlayer player, int seconds) => Rec("countdown", Who(player), seconds);
        public void UnequipItem(IBattlefieldPlayer player, int slot) => Rec("unequipItem", Who(player), slot);
        public void StartOptionalCutscene(IBattlefieldPlayer player, int csid, int csOption) =>
            Rec("startOptionalCutscene", Who(player), csid, csOption);
        public void Release(IBattlefieldPlayer player) => Rec("release", Who(player));
    }

    // an NPC of a run: state in fields, each call recorded in Calls ("Npc<id>.<member>(args)")
    public sealed class InstanceNpcFake : IInstanceNpc
    {
        public readonly List<string> Calls = new List<string>();

        private void Rec(string member, params object[] args) =>
            Calls.Add($"Npc{Id}.{member}({InstanceEngineFake.Args(args)})");

        public int Id { get; set; }
        public string Name { get; set; }
        public int TargId { get; set; }
        public int Status { get; set; }
        public void SetStatus(int status)
        {
            Rec("SetStatus", status);
            Status = status;
        }

        public void SetPos(double x, double y, double z, int? rot = null) => Rec("SetPos", x, y, z, rot);
        // the animations set, in order (as BattlefieldNpcFake's), and each call recorded
        public readonly List<int> Animations = new List<int>();
        public void SetAnimation(int animation)
        {
            Rec("SetAnimation", animation);
            Animations.Add(animation);
        }
        public void SetAnimationSub(int value) => Rec("SetAnimationSub", value);
        public readonly Dictionary<string, uint> LocalVars = new Dictionary<string, uint>();
        public uint LocalVar(string name) => LocalVars.TryGetValue(name, out var v) ? v : 0;
        public void SetLocalVar(string name, uint value)
        {
            Rec("SetLocalVar", name, value);
            LocalVars[name] = value;
        }

        public void SetUntargetable(bool value) => Rec("SetUntargetable", value);

        // an instance callback's arming, checked against Script as live (InstanceCallback.CheckArming: the script's
        // own callback, 0 ms or more, capturable values; no script: an arming throws) and kept in InstanceTimers for a
        // test to fire (InstanceCallbackArgsFake.Fire)
        public InstanceScript Script { get; set; }
        public readonly List<(int Ms, InstanceCallback Callback, object[] Captures)> InstanceTimers =
            new List<(int Ms, InstanceCallback Callback, object[] Captures)>();
        public void Timer(int ms, InstanceCallback callback, params object[] captures)
        {
            InstanceCallback.CheckArming(Script, callback, ms, captures);
            InstanceTimers.Add((ms, callback, captures ?? Array.Empty<object>()));
            Rec("Timer", ms, callback.Name);
        }
    }

    // quest rework C5 I1: an instance callback's firing over fakes: the entity it was armed on (a mob or a player
    // fake) and the arming's captures
    public sealed class InstanceCallbackArgsFake : IBattlefieldCallbackArgs
    {
        private readonly object entity_;
        private readonly object[] captures_;

        public InstanceCallbackArgsFake(object entity, params object[] captures)
        {
            entity_ = entity;
            captures_ = captures ?? Array.Empty<object>();
        }

        // the timer's firing on the mob of the arming, as the engine calls it: in a call of its own with q's script and
        // engine and no player, instance, NPC or area (as the bridge's LiveInstanceContext), its label reached in q
        public static void Fire(InstanceContextFake q, BattlefieldMobFake mob, int index = 0)
        {
            var (_, callback, captures) = mob.InstanceTimers[index];
            var call = new InstanceContextFake(q.Script, (InstanceEngineFake)q.Engine);
            q.Reached(callback.Label);
            callback.Run(call, new InstanceCallbackArgsFake(mob, captures));
            q.ReachedLabels.AddRange(call.ReachedLabels);
        }

        // quest rework C5 I2: the timer's firing on the NPC of the arming (Nyzul's entrance rune), as the mob's: Entity
        // is null (an NPC is no mob facet; a body reads its captures)
        public static void Fire(InstanceContextFake q, InstanceNpcFake npc, int index = 0)
        {
            var (_, callback, captures) = npc.InstanceTimers[index];
            var call = new InstanceContextFake(q.Script, (InstanceEngineFake)q.Engine);
            q.Reached(callback.Label);
            callback.Run(call, new InstanceCallbackArgsFake(null, captures));
            q.ReachedLabels.AddRange(call.ReachedLabels);
        }

        private static IBattlefieldMob AsEntity(object o) =>
            o as IBattlefieldMob ?? (o as BattlefieldPlayerFake)?.AsEntity;

        public IBattlefieldMob Entity => AsEntity(entity_);
        public int ArgCount => 1;
        public IBattlefieldMob EntityArg(int index) => index == 1 ? Entity : null;
        public int CaptureCount => captures_.Length;
        public IBattlefieldView CapturedBattlefield(int index) => (IBattlefieldView)captures_[index];
        public IBattlefieldMob CapturedEntity(int index) => AsEntity(captures_[index]);
        public int CapturedInt(int index) => CaptureConvert.ToInt(captures_[index]);
        public IInstanceRun CapturedInstance(int index) => (IInstanceRun)captures_[index];
    }

    public sealed class InstanceContextFake : IInstanceContext
    {
        public InstanceContextFake(InstanceScript script, InstanceEngineFake engine = null)
        {
            Script = script;
            Engine = engine ?? new InstanceEngineFake();
        }

        public InstanceScript Script { get; }
        public IBattlefieldPlayer Player { get; set; }
        public IInstanceRun Instance { get; set; }
        public IBattlefieldNpc Npc { get; set; }
        public IInstanceTriggerArea TriggerArea { get; set; }
        public IInstanceEngine Engine { get; }
        public IBattlefieldText Text => new InstanceTextAccessor(Engine);

        public readonly List<string> ReachedLabels = new List<string>();
        public void Reached(string label) => ReachedLabels.Add(label);

        // the host facets a test sets (quest rework C5 A1: an AssaultEngineFake, an AssaultTablesFake), by type
        public readonly Dictionary<Type, object> Facets = new Dictionary<Type, object>();
        public T Facet<T>() where T : class =>
            Facets.TryGetValue(typeof(T), out var f) ? (T)f
                : throw new InvalidOperationException($"no host facet {typeof(T).Name} in the fake");
    }
}
