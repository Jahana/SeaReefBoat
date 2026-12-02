// XI.Quests -- quest rework C5 P1 (docs/superpowers/specs/2026-11-22-quest-rework-c5-design.md, "The instance kind"):
// an instance script is a C# class, the fourth kind on the shared container core. Its hooks are the fields of the Lua
// instanceObject table the engine caches at the script's path (scripts/zones/<zone>/instances/<name>.lua, or
// scripts/assaults/<zone>/<name>.lua) and calls by name (ZoneHost.Instances: CallInstanceHook,
// GetCachedInstanceScript, the event and trigger-area lookups). A hook the class does not override is a nil field, as
// a Lua script that leaves it out. The bridge (ZoneHost.InstanceScripts) turns the class into that table. Nothing here
// touches the engine.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace XI.Quests.Authoring
{
    // one call of an instance hook: its arguments and the engine
    public interface IInstanceContext
    {
        // the instance script whose hook runs
        InstanceScript Script { get; }
        // the player argument (registryRequirements, entryRequirements, afterInstanceRegister,
        // onInstanceCreatedCallback, the event and trigger-area hooks); null in a run's own hook
        IBattlefieldPlayer Player { get; }
        // the instance argument (CLuaInstance); null when the call has none (registryRequirements, entryRequirements,
        // afterInstanceRegister: player:getInstance() reads it)
        IInstanceRun Instance { get; }
        // the npc argument of an event hook; null when the call has none
        IBattlefieldNpc Npc { get; }
        // the trigger area argument of a trigger-area hook; null when the call has none
        IInstanceTriggerArea TriggerArea { get; }
        IInstanceEngine Engine { get; }
        // the zone's texts by their generated names (XI.QuestContent.Text.<Zone>.<NAME>)
        IBattlefieldText Text { get; }
        // the coverage hook: a label of the instance reached (InstanceScript.CoverageLabels)
        void Reached(string label);
        // a facet of the host beyond the context, by its interface (quest rework C5 A1: IAssaultEngine, and
        // IAssaultTables for the assault data tables); a host that has none of that type throws. Valid only during
        // the call, like the other facets
        T Facet<T>() where T : class;
    }

    // the CLuaInstance bindings (ZoneHost.Instances' RegisterInstanceBindings, lua_instance.cpp), one to one
    public interface IInstanceRun
    {
        // instance:getID(), instance:getName(), instance:getZone():getID(), instance:getEntranceZoneID()
        int Id { get; }
        string Name { get; }
        int ZoneId { get; }
        int EntranceZoneId { get; }
        // instance:getLevelCap(), instance:setLevelCap(cap)
        int LevelCap { get; }
        void SetLevelCap(int cap);
        // instance:getChars(), getMobs(), getNpcs(), getPets(), getAllies(), in the tables' order (a mob, pet or ally
        // facet answers the mob bindings; the Lua object is the same for every entity)
        IReadOnlyList<IBattlefieldPlayer> Chars();
        IReadOnlyList<IBattlefieldMob> Mobs();
        IReadOnlyList<IBattlefieldNpc> Npcs();
        IReadOnlyList<IBattlefieldMob> Pets();
        IReadOnlyList<IBattlefieldMob> Allies();
        // instance:getTimeLimit(), setTimeLimit(seconds)
        int TimeLimit { get; }
        void SetTimeLimit(int seconds);
        // instance:getEntryPos(): the table { x, y, z, rot }
        (double X, double Y, double Z, int Rot) EntryPos();
        // instance:getLastTimeUpdate(), setLastTimeUpdate(seconds)
        int LastTimeUpdate { get; }
        void SetLastTimeUpdate(int seconds);
        // instance:getProgress(), setProgress(progress) (setProgress runs onInstanceProgressUpdate)
        int Progress { get; }
        void SetProgress(int progress);
        // instance:getStage(), setStage(stage)
        int Stage { get; }
        void SetStage(int stage);
        // instance:getWipeTime(), setWipeTime(seconds)
        int WipeTime { get; }
        void SetWipeTime(int seconds);
        // instance:fail(), failed(), complete(), completed()
        void Fail();
        bool Failed { get; }
        void Complete();
        bool Completed { get; }
        // instance:getEntity(targid, filter): a null filter is left out (every type); null for nil
        IBattlefieldMob Entity(int targId, int? filter = null);
        // instance:insertAlly(groupId): the ally; null for nil
        IBattlefieldMob InsertAlly(int groupId);
        // instance:getLocalVar(name), setLocalVar(name, value): a uint64 the engine pushes as a number
        double LocalVar(string name);
        void SetLocalVar(string name, double value);
    }

    // a trigger area object (CTriggerArea)
    public interface IInstanceTriggerArea
    {
        // triggerArea:GetTriggerAreaID()
        int Id { get; }
    }

    // the Lua globals the instance scripts call
    public interface IInstanceEngine
    {
        // zones[zone].text[name]; null for nil
        int? Text(int zone, string name);
        // player:getInstance(); null for nil
        IInstanceRun InstanceOf(IBattlefieldPlayer player);
        // player:addTempItem(item)
        void AddTempItem(IBattlefieldPlayer player, int item);
        // zones[zone].mob[key]: the first id of a zone's IDs entry (ID.mob.ARCIELA_BTS); null for nil
        int? ZoneMobId(int zone, string key);
        // SpawnMob(id, instance): the mob of the run spawned; null for nil
        IBattlefieldMob SpawnMob(int id, IInstanceRun instance);
        // xi.instance.onInstanceCreatedCallback(player, instance) (the Lua default, instance.lua:433)
        void OnInstanceCreatedCallback(IBattlefieldPlayer player, IInstanceRun instance);
        // xi.instance.updateInstanceTime(instance, elapsed, zones[zone].text) (instance.lua:557)
        void UpdateInstanceTime(IInstanceRun instance, int elapsed, int zone);
        // utils.randomEntry(players) over the players as a Lua array: the one the script RNG picks; null for nil
        IBattlefieldPlayer RandomEntry(IReadOnlyList<IBattlefieldPlayer> players);
        // xi.ally.startAssist(entity, assistMode) (allyassist.lua:8)
        void StartAssist(IBattlefieldMob entity, int assistMode);
        // VanadielUniqueDay()
        int VanadielUniqueDay { get; }
        // quest rework C5 I1: zones[zone].npc[key] (ID.npc.DOOR_OFFSET); null for nil
        int? ZoneNpcId(int zone, string key);
        // GetMobByID(id, instance), GetNPCByID(id, instance): the entity of the run; null for nil (the NPC facet the
        // C5 I2 one, IInstanceNpc : IBattlefieldNpc)
        IBattlefieldMob MobById(int id, IInstanceRun instance);
        IInstanceNpc NpcById(int id, IInstanceRun instance);
        // DespawnMob(id, instance)
        void DespawnMob(int id, IInstanceRun instance);

        // ---- quest rework C5 I2 (Nyzul Isle, Ambuscade, Salvage and the assaults no player reaches) ----

        // GetSystemTime(): a uint32 timestamp
        uint GetSystemTime();
        // VanadielDayOfTheWeek()
        int VanadielDayOfTheWeek { get; }
        // math.randomInt(lower, upper): the script RNG, so a port draws what the Lua drew
        int RandomInt(int lower, int upper);
        // utils.randomEntry(values) over the numbers as a Lua array: the one the script RNG picks
        int RandomEntry(IReadOnlyList<int> values);
        // zones[zone] indexed by path (ID.mob[2][1].mobs_start: "mob", 2, 1, "mobs_start"; an int key is a number key,
        // a string one a field): the number there; null for nil or another kind. Indexing a nil on the way raises, as
        // the Lua's does
        int? ZoneValue(int zone, params object[] path);
        // pairs(zones[zone]<path>): its values, each a number, in the order next gives them (the Lua's own table)
        IReadOnlyList<int> ZonePairs(int zone, params object[] path);
        // unpack(zones[zone]<path>): the numbers of the array there
        IReadOnlyList<double> ZoneArray(int zone, params object[] path);
        // a Lua global by path (xi.nyzul.objective.FREE_FLOOR): the number there; null for nil or another kind
        double? GlobalNumber(string path);
        // #<path> (#xi.nyzul.FloorLayout)
        int GlobalLength(string path);
        // <path>[index], an array of numbers (xi.nyzul.FloorLayout[3]: { x, y, z }); a nil entry raises, as the Lua's
        // index of it does
        IReadOnlyList<double> GlobalEntry(string path, int index);
        // the Lua function at path called with args (a run, a player or entity facet, a number, a string, a bool or a
        // value of the zone's IDs, InstanceIdValue), its results dropped (xi.salvage.onFailure(instance))
        void Call(string path, params object[] args);
        // the same, its first result as Lua truth (xi.nyzul.handleProgress(instance, progress))
        bool CallTruth(string path, params object[] args);
        // player:messageName(textId, entity, args...)
        void MessageName(IBattlefieldPlayer player, int textId, IBattlefieldEntity entity, params int[] args);
        // player:setInstance(instance)
        void SetInstance(IBattlefieldPlayer player, IInstanceRun instance);
        // player:countdown(seconds)
        void Countdown(IBattlefieldPlayer player, int seconds);
        // player:unequipItem(slot)
        void UnequipItem(IBattlefieldPlayer player, int slot);
        // player:startOptionalCutscene(csid, { cs_option = csOption })
        void StartOptionalCutscene(IBattlefieldPlayer player, int csid, int csOption);
        // player:release()
        void Release(IBattlefieldPlayer player);
    }

    // an NPC of a run (GetNPCByID(id, instance)), the bindings the instance scripts call over the battlefield NPC
    // facet's (getID, getName, getTargID, setAnimation)
    public interface IInstanceNpc : IBattlefieldNpc
    {
        // npc:getStatus(), npc:setStatus(xi.status)
        int Status { get; }
        void SetStatus(int status);
        // npc:setPos(x, y, z, rot): a null rot is left out
        void SetPos(double x, double y, double z, int? rot = null);
        // npc:setAnimationSub(value)
        void SetAnimationSub(int value);
        // npc:getLocalVar(name), npc:setLocalVar(name, value): a uint32 in the engine
        uint LocalVar(string name);
        void SetLocalVar(string name, uint value);
        // npc:setUntargetable(bool)
        void SetUntargetable(bool value);
        // npc:timer(ms, fn): fn a closure over one of the script's Callbacks (InstanceCallback, I1's seam) and the
        // captures (InstanceCallback.CheckArming: the script's own callback, 0 ms or more, capturable values). An NPC
        // arms it as a mob does (the engine's own timer binding); live, the callback's a.Entity is a mob facet over
        // the NPC (the fake passes null), so a callback reads its run from its captures, not from a.Entity
        void Timer(int ms, InstanceCallback callback, params object[] captures);
    }

    // a value a script reads from its zone's IDs table (zones[zone]) and hands to a Lua function, as the Lua does with
    // its file's tables (the Salvage scripts' mobTable, the doors of xi.salvage.unsealDoors): the bridge builds the Lua
    // value at the call (the Lua built it when its file loaded; utils.slice and the IDs table are the same then and
    // now)
    public abstract class InstanceIdValue
    {
        // ID<path>: the value at the path as it is (a number, or a table of GetTableOfIDs)
        public static InstanceIdValue Id(int zone, params object[] path) => new InstanceIdRef(zone, path, null);
        // utils.slice(ID<path>, first, last)
        public static InstanceIdValue Slice(int zone, int first, int last, params object[] path) =>
            new InstanceIdRef(zone, path, (first, last));
        // a table constructor's entries, in their order: a null key is a positional entry, else a named one
        public static InstanceIdValue Table(params (string Key, InstanceIdValue Value)[] entries) =>
            new InstanceIdTable(entries);
        // a table of positional entries only
        public static InstanceIdValue List(params InstanceIdValue[] values) =>
            new InstanceIdTable(values.Select(v => ((string)null, v)).ToArray());
    }

    public sealed class InstanceIdRef : InstanceIdValue
    {
        public InstanceIdRef(int zone, object[] path, (int First, int Last)? slice)
        {
            if (path == null || path.Length == 0)
                throw new ArgumentException("an IDs value needs a path", nameof(path));
            foreach (var p in path)
                if (p is not (int or string))
                    throw new ArgumentException($"an IDs path part is a number or a name, not {p}", nameof(path));
            Zone = zone;
            Path = path;
            Bounds = slice;
        }

        public int Zone { get; }
        public IReadOnlyList<object> Path { get; }
        // utils.slice's first and last, when the value is a slice
        public (int First, int Last)? Bounds { get; }

        // ID.mob.TROLL_SMELTER[8], utils.slice(ID.mob.BLACK_PUDDING, 8, 14)
        public override string ToString()
        {
            string p = "ID" + string.Concat(Path.Select(x => x is string s ? "." + s : $"[{x}]"));
            return Bounds is { } s2 ? $"utils.slice({p}, {s2.First}, {s2.Last})" : p;
        }
    }

    public sealed class InstanceIdTable : InstanceIdValue
    {
        public InstanceIdTable(IReadOnlyList<(string Key, InstanceIdValue Value)> entries) =>
            Entries = entries ?? throw new ArgumentNullException(nameof(entries));

        public IReadOnlyList<(string Key, InstanceIdValue Value)> Entries { get; }

        public override string ToString() =>
            "{ " + string.Join(", ", Entries.Select(e => e.Key == null ? $"{e.Value}" : $"{e.Key} = {e.Value}")) + " }";
    }

    // q.Text over the context's engine: zones[text.Zone].text[text.Name] (the zone of the generated text: a script's
    // ID table is its instanced zone's, zones[xi.zone.<ZONE>]); a text the zone's IDs table lacks throws
    public sealed class InstanceTextAccessor : IBattlefieldText
    {
        private readonly IInstanceEngine engine_;

        public InstanceTextAccessor(IInstanceEngine engine) => engine_ = engine;

        public int Id(ZoneText text) => engine_.Text(text.Zone, text.Name) ??
            throw new InvalidOperationException($"zone {text.Zone} has no text {text.Name}");
    }

    public abstract class InstanceScript : ContainerScript
    {
        // zoneFolder: the zone_settings name the engine builds the path from (Rala_Waterways_U); instanceName: the
        // instance_list row's instance_name (behind_the_sluices); assault: the script lives under scripts/assaults
        protected InstanceScript(int instanceId, string zoneFolder, string instanceName, bool assault = false)
            : this(zoneFolder, instanceName, assault, instanceId)
        {
            if (instanceId <= 0) throw new ArgumentException("an instance needs its id", nameof(instanceId));
        }

        // quest rework C5 I2: a script with no instance_list row (its row a comment in sql/instance_list.sql:
        // wamoura_farm_raid, two of the doomvoids): InstanceId 0. The engine loads no file of it, so the bridge binds
        // it with no row to check and no run ever uses it
        protected InstanceScript(string zoneFolder, string instanceName) : this(zoneFolder, instanceName, false, 0)
        {
        }

        private InstanceScript(string zoneFolder, string instanceName, bool assault, int instanceId)
        {
            if (string.IsNullOrEmpty(zoneFolder))
                throw new ArgumentException("an instance needs its zone", nameof(zoneFolder));
            if (string.IsNullOrEmpty(instanceName))
                throw new ArgumentException("an instance needs its name", nameof(instanceName));
            InstanceId = instanceId;
            ZoneFolder = zoneFolder;
            InstanceName = instanceName;
            IsAssault = assault;
        }

        // the instance_list id (0: no row), zone folder and instance name
        public int InstanceId { get; }
        public string ZoneFolder { get; }
        public string InstanceName { get; }
        // whether the engine finds the script under scripts/assaults (ZoneHost.LoadInstances' first path)
        public bool IsAssault { get; }

        public override ContainerKind Kind => ContainerKind.Instance;
        // the (empty) handler core the bridge's player context is built over; an instance has no states
        public static QuestScriptDefinition Core { get; } =
            new QuestScriptBuilder().ToDefinition(QuestScript.HiddenLog, "INSTANCE_SCRIPT");
        // instance.<zone folder>.<instance name>, in lower case
        public override string Key => ContainerKeys.Instance(ZoneFolder, InstanceName);
        // the file the engine resolves (without .lua): the bridge pins InstanceData.Filename to it whether or not the
        // file is there, so deleting it never moves the engine to the other path
        public override string LegacyPath => IsAssault
            ? $"scripts/assaults/{ZoneFolder}/{InstanceName}"
            : $"scripts/zones/{ZoneFolder}/instances/{InstanceName}";

        // ---- the hooks: each a field of the Lua instanceObject, set only when the class overrides it ----

        // instanceObject.registryRequirements(player): whether the party leader may register
        public virtual bool RegistryRequirements(IInstanceContext q) => false;
        // instanceObject.entryRequirements(player): whether a party member may join
        public virtual bool EntryRequirements(IInstanceContext q) => false;
        // instanceObject.afterInstanceRegister(player): 400 ms after a char's first entry
        public virtual void AfterInstanceRegister(IInstanceContext q) { }
        // instanceObject.onInstanceCreated(instance)
        public virtual void OnInstanceCreated(IInstanceContext q) { }
        // instanceObject.onInstanceCreatedCallback(player, instance): for the requester
        public virtual void OnInstanceCreatedCallback(IInstanceContext q) { }
        // instanceObject.onInstanceTimeUpdate(instance, elapsed): each second
        public virtual void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) { }
        // instanceObject.onInstanceFailure(instance)
        public virtual void OnInstanceFailure(IInstanceContext q) { }
        // instanceObject.onInstanceProgressUpdate(instance, progress)
        public virtual void OnInstanceProgressUpdate(IInstanceContext q, int progress) { }
        // instanceObject.onInstanceComplete(instance)
        public virtual void OnInstanceComplete(IInstanceContext q) { }
        // instanceObject.onEventUpdate(player, csid, option, npc) and onEventFinish (the event fallback reads them
        // from the zones path only: ZoneHost.Events)
        public virtual void OnEventUpdate(IInstanceContext q, int csid, int option) { }
        public virtual void OnEventFinish(IInstanceContext q, int csid, int option) { }
        // instanceObject.onTriggerAreaEnter(player, triggerArea), onTriggerAreaLeave (the zones path only:
        // ZoneHost.ZoneLua)
        public virtual void OnTriggerAreaEnter(IInstanceContext q) { }
        public virtual void OnTriggerAreaLeave(IInstanceContext q) { }

        // quest rework C5 I1: the deferred callbacks the hooks arm (InstanceCallback), each a static readonly field of
        // the class: the list the bridge and the fakes check an arming against. None by default
        public virtual IReadOnlyList<InstanceCallback> Callbacks => Array.Empty<InstanceCallback>();

        // ---- the hooks' Lua names and coverage ----

        // each hook's Lua field, in the order the bridge sets them
        public static readonly IReadOnlyList<(string Hook, string Field)> Hooks = new[]
        {
            (nameof(RegistryRequirements), "registryRequirements"),
            (nameof(EntryRequirements), "entryRequirements"),
            (nameof(AfterInstanceRegister), "afterInstanceRegister"),
            (nameof(OnInstanceCreated), "onInstanceCreated"),
            (nameof(OnInstanceCreatedCallback), "onInstanceCreatedCallback"),
            (nameof(OnInstanceTimeUpdate), "onInstanceTimeUpdate"),
            (nameof(OnInstanceFailure), "onInstanceFailure"),
            (nameof(OnInstanceProgressUpdate), "onInstanceProgressUpdate"),
            (nameof(OnInstanceComplete), "onInstanceComplete"),
            (nameof(OnEventUpdate), "onEventUpdate"),
            (nameof(OnEventFinish), "onEventFinish"),
            (nameof(OnTriggerAreaEnter), "onTriggerAreaEnter"),
            (nameof(OnTriggerAreaLeave), "onTriggerAreaLeave"),
        };

        private HashSet<string> overridden_;

        // whether the class overrides the hook (a class of XI.QuestContent or of a test, not of XI.Quests)
        public bool Overrides(string hook)
        {
            overridden_ ??= new HashSet<string>(
                Hooks.Select(h => h.Hook).Where(n => GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Any(m => m.Name == n && m.GetBaseDefinition().DeclaringType == typeof(InstanceScript) &&
                              m.DeclaringType != null && m.DeclaringType != typeof(InstanceScript))),
                StringComparer.Ordinal);
            return overridden_.Contains(hook);
        }

        // the coverage gate's labels: instance:<Lua field> for each hook the class overrides, in Hooks' order (a form
        // of its own, so a flow may waive a whole hook no statement reaches: a battlefield's hook:<Name> it may not),
        // then callback:<name> for each callback (quest rework C5 I1), in Callbacks' order
        public IReadOnlyList<string> CoverageLabels() =>
            Hooks.Where(h => Overrides(h.Hook)).Select(h => HookLabel(h.Field))
                .Concat(Callbacks.Select(c => c.Label)).ToList();

        public static string HookLabel(string field) => "instance:" + field;
    }

    // the registration's checks of an instance script that need no Lua (the bridge adds the engine's: the
    // instance_list row)
    public static class InstanceScriptValidator
    {
        public static IReadOnlyList<string> Validate(InstanceScript s)
        {
            var problems = new List<string>();
            if (!ContainerKeys.IsInstance(s.Key)) problems.Add($"key {s.Key} is not an instance key");
            // quest rework C5 I1: each callback named once, in the label form
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var c in s.Callbacks)
                if (c == null) problems.Add("a null callback");
                else if (!BattlefieldCallback.NamePattern.IsMatch(c.Name)) problems.Add($"callback name {c.Name}");
                else if (!names.Add(c.Name)) problems.Add($"callback {c.Name} twice");
            // the engine re-caches the script for every run (ZoneHost.Instances' LoadInstance) and the bridge puts the
            // same table back: a field of the class would carry one run's state into the next, so the per-run state
            // lives in the run's local vars, as in Lua (the C5 plan's Constraints)
            for (var t = s.GetType(); t != null && t != typeof(InstanceScript); t = t.BaseType)
                foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public |
                                              BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    if (!f.IsInitOnly && !f.IsLiteral)
                        problems.Add($"mutable field {t.Name}.{f.Name}: a run's state goes in its local vars");
                    else if (f.IsInitOnly && MutableType(f.FieldType))
                        problems.Add($"readonly field {t.Name}.{f.Name} of a mutable type " +
                                     $"({f.FieldType.Name}): a run's state goes in its local vars");
            return problems;
        }

        // a type whose contents change behind a readonly field (C5 P1 review N1): an array, a StringBuilder, or a
        // collection (ICollection, ICollection<T>, IDictionary<K,V>, ISet<T>) that is not one of
        // System.Collections.Immutable's. A readonly field of an interface type is judged by its declared type: an
        // IReadOnlyList<T> passes (its writer is the class's own code, which holds no other reference)
        internal static bool MutableType(Type type)
        {
            if (type.IsArray || type == typeof(System.Text.StringBuilder)) return true;
            if (type.Namespace == "System.Collections.Immutable") return false;
            if (typeof(System.Collections.ICollection).IsAssignableFrom(type)) return true;
            var generic = new[] { typeof(ICollection<>), typeof(IDictionary<,>), typeof(ISet<>) };
            return (type.IsInterface ? type.GetInterfaces().Append(type) : type.GetInterfaces())
                .Any(i => i.IsGenericType && generic.Contains(i.GetGenericTypeDefinition()));
        }
    }
}
