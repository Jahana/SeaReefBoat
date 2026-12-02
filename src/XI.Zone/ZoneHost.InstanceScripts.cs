using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XI.Persistence;
using XI.Quests;
using XI.Quests.Authoring;
using XI.Script;

namespace XI.Zone
{
    // Quest rework C5 P1 (docs/superpowers/specs/2026-11-22-quest-rework-c5-design.md, "The bridge"): the instance
    // scripts written in C# (every InstanceScript of XI.QuestContent, and the verify suites' test ones) run in place of
    // their Lua files. Each register pass binds them (CSHARP_QUESTS, CSHARP_QUESTS_OFF, the validator, the
    // instance_list row); when LoadInstances caches the scripts, and again when each run is made (LoadInstance), a
    // bound script's proxy goes into its LegacyPath's cache slot (xi.zones.<zone>.instances.<name> or
    // xi.assaults.<zone>.<name>) in place of running the file, and InstanceData.Filename is pinned to that path whether
    // or not the file exists (else deleting an assault file would move the engine to the zones path and its event
    // fallback, ZoneHost.Events). The proxy is a table of the hooks the class overrides, each a closure calling the C#
    // hook with the call's arguments as facets. Every caller stays as it was: the eight hook calls (CallInstanceHook
    // by Filename), GetCachedInstanceScript (instance.lua's checkRegistryReqs / checkEntryReqs), the event fallback and
    // the trigger-area lookup. The same proxy table goes back for every run (D10), so the class holds no state of its
    // own (the validator refuses a mutable field: InstanceScriptValidator).
    public sealed partial class ZoneHost
    {
        // the InstanceScripts of XI.QuestContent, each instantiated once, in type-name order
        private List<DiscoveredInstance> instanceScripts_ = new List<DiscoveredInstance>();
        // the C# instance scripts the last register pass bound, by key
        private readonly Dictionary<string, BoundInstance> boundInstances_ =
            new Dictionary<string, BoundInstance>(StringComparer.Ordinal);
        // quest rework C5 I2 (review N5): the empty tables the last register pass put in package.loaded for a script it
        // did not bind whose file is gone, by LegacyPath
        private readonly Dictionary<string, LuaRef> unboundInstanceModules_ =
            new Dictionary<string, LuaRef>(StringComparer.Ordinal);

        private sealed class DiscoveredInstance : DiscoveredScript<InstanceScript>
        {
        }

        // the InstanceScripts of the containers (DiscoverContainers), in type-name order
        private static List<DiscoveredInstance> DiscoverInstanceScripts(List<DiscoveredContainer> containers) =>
            DiscoverScripts<DiscoveredInstance, InstanceScript>(containers);

        // the coverage labels of the C# instance script with the key (InstanceScript.CoverageLabels); null when no C#
        // instance script has it
        private IReadOnlyList<string> InstanceHandlerLabels(string key)
        {
            var tests = TestQuestScripts.OfType<InstanceScript>();
            foreach (var s in instanceScripts_.Select(d => d.Script).Where(s => s != null).Concat(tests))
                if (s.Key == key) return s.CoverageLabels();
            return null;
        }

        // the golden harness: whether the last register pass bound the C# instance script with the key (its proxy then
        // answers the engine; the Lua file does not)
        public bool InstanceScriptBound(string key) => boundInstances_.ContainsKey(key);

        // the keys of the bound C# instance scripts (the mutants mode's registration probe)
        internal IEnumerable<string> BoundInstanceKeys => boundInstances_.Keys;

        // the instance scripts of the register pass (CSharpQuests.register), after the battlefields, each bound as
        // RegisterInstanceScript says; one that throws is left to Lua and logged
        private int RegisterInstanceScripts(LuaState l, HashSet<string> keys, int top)
        {
            var before = boundInstances_.Values.Select(b => b.Script).ToList();
            foreach (var old in boundInstances_.Values) ReleaseInstance(l, old, top);
            boundInstances_.Clear();
            ReleaseUnboundInstanceModules(l);
            var all = (SkipDiscoveredQuests ? new List<DiscoveredInstance>() : instanceScripts_)
                .Concat(TestQuestScripts.OfType<InstanceScript>()
                    .Select(s => new DiscoveredInstance { TypeName = s.GetType().FullName, Script = s }));
            var ordered = all.OrderBy(d => d.Script?.Key ?? d.TypeName, StringComparer.Ordinal);
            int registered = RegisterEach(l, ordered, top, d => d.TypeName,
                (DiscoveredInstance d, ref string name, ref bool duplicate, out QuestScriptBinding bound) =>
                {
                    bound = null;
                    bool ok = RegisterInstanceScript(l, d, keys, ref name);
                    if (!ok && d.Script != null) ClaimUnboundInstanceModule(l, d.Script);
                    return ok;
                });
            RecacheLoadedInstances(before, top);
            return registered;
        }

        // a later pass (InteractionGlobal.reload, !reloadquest) after the instances loaded: each loaded row whose
        // script this pass bound, or the last pass bound, cached again as LoadInstances does (the proxy, or the Lua
        // file of one let go), so GetCachedInstanceScript answers the new binding before the next run is made
        private void RecacheLoadedInstances(List<InstanceScript> before, int top)
        {
            if (instanceData_ == null) return;
            bool Was(InstanceData d) => before.Any(s => s.InstanceId == d.Id && s.InstanceName == d.Name &&
                                                        s.ZoneFolder == d.ZoneName);
            foreach (var d in instanceData_.Values.Where(d => BoundInstanceOf(d) != null || Was(d)).ToList())
            {
                try
                {
                    CacheInstanceScript(d);
                }
                catch (Exception e)
                {
                    log_($"quests: instance {d.Id} not cached again: {e.Message}");
                }
                finally
                {
                    lua_?.SetTop(top);
                }
            }
        }

        // the last pass's proxy released and its cache slot emptied (a bound script's slot holds only its proxy), so a
        // script switched off (or refused now) loads its Lua file on the next run, as LoadInstance's cache does with an
        // empty slot
        private void ReleaseInstance(LuaState l, BoundInstance b, int top)
        {
            try
            {
                if (b.Proxy == null) return;
                var parts = InstanceSlotParts(b.Script.LegacyPath);
                l.GetGlobal("xi");
                for (int i = 0; i < parts.Count - 1 && l.IsTable(-1); i++)
                {
                    l.GetField(-1, parts[i]);
                    l.Remove(-2);
                }
                if (!l.IsTable(-1)) return;
                l.PushNil();
                l.SetField(-2, parts[^1]);
            }
            catch (Exception e)
            {
                log_($"quests: {b.Key}: its last proxy not released: {e.Message}");
            }
            finally
            {
                ReleaseInstanceModule(l, b);
                if (b.Proxy != null)
                {
                    l.Unref(b.Proxy);
                    b.Proxy = null;
                }
                l.SetTop(top);
                // quest rework C5 A1: an assault's content table out of xi.assault.contents (ZoneHost.AssaultScripts)
                ReleaseAssaultContent(l, b);
            }
        }

        // quest rework C5 I2: package.loaded[LegacyPath] set to the proxy when nothing is loaded there, so a script
        // that requires the instance's file (Nyzul Isle's Rune_of_Transfer.lua and Rune_of_Transfer_Start.lua require
        // nyzul_isle_investigation) still loads once the file is gone; the require returns the instance table, as the
        // file's own return. A Lua module's own value there (the file loaded while it was still in the tree) is kept
        private void ClaimInstanceModule(LuaState l, BoundInstance b)
        {
            int top = l.Top;
            try
            {
                l.GetGlobal("package");
                l.GetField(-1, "loaded");
                l.GetField(-1, b.Script.LegacyPath);
                bool free = l.IsNil(-1);
                l.Pop(1);
                if (!free) return;
                l.PushRef(b.Proxy);
                l.SetField(-2, b.Script.LegacyPath);
                b.ModuleClaimed = true;
            }
            catch (Exception e)
            {
                log_($"quests: {b.Key}: package.loaded not claimed: {e.Message}");
            }
            finally
            {
                l.SetTop(top);
            }
        }

        // quest rework C5 I2 (review N5): a script this pass did not bind (refused, switched off, CSHARP_QUESTS false)
        // whose Lua file is gone gets an empty table in package.loaded[LegacyPath] when nothing is loaded there, so a
        // script that requires the file (Nyzul Isle's two Runes of Transfer) still loads; no hook of an unbound
        // script ever runs, so the table holds none. As the P10 exports claim an unbound container's module
        private void ClaimUnboundInstanceModule(LuaState l, InstanceScript s)
        {
            if (unboundInstanceModules_.ContainsKey(s.LegacyPath) ||
                boundInstances_.Values.Any(b => b.Script.LegacyPath == s.LegacyPath)) return;
            bool hasLua = scripts_?.ScriptFileExists(InstanceFilename(s)) ?? File.Exists(InstanceFilename(s));
            if (hasLua) return;
            int top = l.Top;
            try
            {
                l.GetGlobal("package");
                l.GetField(-1, "loaded");
                l.GetField(-1, s.LegacyPath);
                bool free = l.IsNil(-1);
                l.Pop(1);
                if (!free) return;
                l.NewTable();
                l.PushValue(-1);
                unboundInstanceModules_[s.LegacyPath] = l.Ref();
                l.SetField(-2, s.LegacyPath);
            }
            catch (Exception e)
            {
                log_($"quests: {s.Key}: package.loaded not claimed for the unbound script: {e.Message}");
            }
            finally
            {
                l.SetTop(top);
            }
        }

        // the last pass's empty tables let go, each slot emptied while it still holds ours
        private void ReleaseUnboundInstanceModules(LuaState l)
        {
            foreach (var (path, r) in unboundInstanceModules_)
            {
                int top = l.Top;
                try
                {
                    l.GetGlobal("package");
                    l.GetField(-1, "loaded");
                    l.GetField(-1, path);
                    l.PushRef(r);
                    bool ours = l.Type(-1) == l.Type(-2) && l.ToPointer(-1) == l.ToPointer(-2);
                    l.Pop(2);
                    if (ours)
                    {
                        l.PushNil();
                        l.SetField(-2, path);
                    }
                }
                catch (Exception e)
                {
                    log_($"quests: {path}: package.loaded not let go: {e.Message}");
                }
                finally
                {
                    l.Unref(r);
                    l.SetTop(top);
                }
            }
            unboundInstanceModules_.Clear();
        }

        // the claim let go with its proxy (a later pass claims it again for the new one)
        private void ReleaseInstanceModule(LuaState l, BoundInstance b)
        {
            if (!b.ModuleClaimed || b.Proxy == null) return;
            b.ModuleClaimed = false;
            int top = l.Top;
            try
            {
                l.GetGlobal("package");
                l.GetField(-1, "loaded");
                l.GetField(-1, b.Script.LegacyPath);
                l.PushRef(b.Proxy);
                bool ours = l.Type(-1) == l.Type(-2) && l.ToPointer(-1) == l.ToPointer(-2);
                l.Pop(2);
                if (!ours) return;
                l.PushNil();
                l.SetField(-2, b.Script.LegacyPath);
            }
            catch (Exception e)
            {
                log_($"quests: {b.Key}: package.loaded not let go: {e.Message}");
            }
            finally
            {
                l.SetTop(top);
            }
        }

        // validates and builds one instance script; false when it is skipped or refused (logged), the Lua file then in
        // charge. As a battlefield's (RegisterBattlefieldScript): CSHARP_QUESTS off binds none; a key in
        // CSHARP_QUESTS_OFF leaves the Lua file in charge while it exists, and is logged and kept in C# when it is
        // gone; a script refused with no Lua file to fall back to is left out, logged with the no-fallback line and
        // counted in QuestLoadFailures. name: the script's key once known, for the caller's log line
        private bool RegisterInstanceScript(LuaState l, DiscoveredInstance d, HashSet<string> keys, ref string name)
        {
            if (d.Script == null)
            {
                if (CSharpQuestsEnabled) log_($"quests: {d.TypeName} not registered: {d.Error}");
                return false;
            }
            var s = d.Script;
            string key = s.Key;
            name = key;
            bool first = keys.Add(key);
            if (!CSharpQuestsEnabled) return false;
            bool hasLua = scripts_?.ScriptFileExists(InstanceFilename(s)) ?? File.Exists(InstanceFilename(s));
            bool Refuse(string reason, IList<string> each = null) =>
                RefuseContainer("instance", key, hasLua, reason, each);
            if (CSharpQuestsOff.Contains(key))
            {
                if (hasLua) return false;
                log_($"quests: {key} in CSHARP_QUESTS_OFF has no Lua file; it stays in C#");
            }
            if (!first) return Refuse($"another C# container ({d.TypeName}) has the key");
            var problems = InstanceScriptValidator.Validate(s).ToList();
            if (InstanceRowProblem(s) is { } row) problems.Add(row);
            if (problems.Count > 0) return Refuse(string.Join("; ", problems), each: problems);

            var b = new BoundInstance(key, s);
            b.MakeCallbackRef = cb => InstanceCallbackFunction(b, cb);
            int at = l.Top;
            try
            {
                BuildInstanceProxy(l, b);
                b.Proxy = l.Ref();
                boundInstances_[key] = b;
                ClaimInstanceModule(l, b);
                return true;
            }
            finally
            {
                l.SetTop(at);
            }
        }

        // the instance_list row of the script's id against its zone folder and name (what the engine builds the path
        // from); null when it matches, or with no database to ask
        private string InstanceRowProblem(InstanceScript s)
        {
            // quest rework C5 I2: a script with no row (InstanceId 0) has nothing to check; no run ever uses it
            if (s.InstanceId == 0) return null;
            var r = Exec("SELECT instance_name, zone_settings.name AS zone_name FROM instance_list " +
                         "INNER JOIN zone_settings " +
                         "ON instance_zone = zone_settings.zoneid WHERE instanceid = ?", BoundValue.Of(s.InstanceId));
            if (r == null) return null;
            if (!r.Next()) return $"no instance_list row {s.InstanceId}";
            string rowName = r.Get<string>("instance_name") ?? "", rowZone = r.Get<string>("zone_name") ?? "";
            return rowName == s.InstanceName && rowZone == s.ZoneFolder ? null
                : $"instance_list row {s.InstanceId} is {rowZone}/{rowName}, not {s.ZoneFolder}/{s.InstanceName}";
        }

        // the script's file as the engine names it (./scripts/....lua)
        private static string InstanceFilename(InstanceScript s) => "./" + s.LegacyPath + ".lua";

        // xi.<a>.<b>.<c> of scripts/a/b/c: the cache slot's path
        private static List<string> InstanceSlotParts(string legacyPath) =>
            legacyPath.Split('/').Skip(1).ToList();

        // the bound script of the row: its id, zone folder and name; null when none (the Lua file is then cached)
        private BoundInstance BoundInstanceOf(InstanceData d) =>
            boundInstances_.Values.FirstOrDefault(b => b.Script.InstanceId == d.Id && b.Script.InstanceName == d.Name &&
                                                       b.Script.ZoneFolder == d.ZoneName);

        // LoadInstances' and LoadInstance's cache of a bound script: the Filename pinned to its LegacyPath, its proxy
        // at that path's slot (always: the same table every time), then, once per proxy (its first placement), the Lua
        // modules' overrides of that script, every one applied again (isReload: review S2). The engine loads an
        // assault's file afresh for each run and wraps that fresh table once (LoadLuaObjectFromFile's overwrite, then
        // TryApply with it), and keeps a zones file's table, wrapped at its first load; the proxy is one table for
        // every run (D10), so it is wrapped once: a second wrap would make the override its own super (an assault's
        // super() recursing forever). A later register pass's new proxy is a first placement again, so the overrides
        // go back on it (with isReload false they would count as applied, and the new proxy would lose them)
        private void PlaceInstanceScript(BoundInstance b, InstanceData d)
        {
            d.Filename = InstanceFilename(b.Script);
            if (lua_ == null || b.Proxy == null) return;
            var parts = InstanceSlotParts(b.Script.LegacyPath);
            int top = lua_.Top;
            try
            {
                lua_.GetGlobal("xi");
                for (int i = 0; i < parts.Count - 1; i++)
                {
                    lua_.GetField(-1, parts[i]);
                    if (!lua_.IsTable(-1))
                    {
                        lua_.Pop(1);
                        lua_.NewTable();
                        lua_.PushValue(-1);
                        lua_.SetField(-3, parts[i]);
                    }
                    lua_.Remove(-2);
                }
                lua_.PushRef(b.Proxy);
                lua_.SetField(-2, parts[^1]);
            }
            finally
            {
                lua_.SetTop(top);
            }
            // quest rework C5 A1: an assault's content table at xi.assault.contents, as its register() put it
            // (ZoneHost.AssaultScripts)
            if (b.Script is XI.QuestContent.Assaults.AssaultScript assault) PlaceAssaultContent(b, assault);
            if (b.ModulesApplied) return;
            b.ModulesApplied = true;
            if (scripts_?.Modules != null && LuaModules.ScriptParts(d.Filename) is { } moduleParts)
                scripts_.Modules.TryApply(moduleParts, isReload: true);
        }

        // the proxy at the top of the stack: a table with a closure for each hook the class overrides
        private void BuildInstanceProxy(LuaState l, BoundInstance b)
        {
            l.NewTable();
            int proxy = l.Top;
            foreach (var (hook, field) in InstanceScript.Hooks)
            {
                if (!b.Script.Overrides(hook)) continue;
                l.PushFunction(InstanceHookClosure(b, hook, field));
                l.SetField(proxy, field);
            }
        }

        // one hook's closure: the call's arguments as the context (by the Lua field's signature), the hook's label
        // reached, then the hook. A throw is logged as a battlefield hook's is (BattlefieldClosure) and returns nothing
        private LuaFunction InstanceHookClosure(BoundInstance b, string hook, string field)
        {
            string label = InstanceScript.HookLabel(field);
            return l =>
            {
                int top = l.Top;
                int keep = 0;
                try
                {
                    var env = new BattlefieldCall(l, this, log_, null, b.Binding, field) { Instance = b };
                    var s = b.Script;
                    LiveInstanceContext Q(int player = 0, int instance = 0, int npc = 0, int area = 0) =>
                        new LiveInstanceContext(env, b, player, instance, npc, area);
                    switch (hook)
                    {
                        case nameof(InstanceScript.RegistryRequirements):
                        {
                            var q = Q(player: 1);
                            q.Reached(label);
                            l.Push(s.RegistryRequirements(q));
                            keep = 1;
                            break;
                        }
                        case nameof(InstanceScript.EntryRequirements):
                        {
                            var q = Q(player: 1);
                            q.Reached(label);
                            l.Push(s.EntryRequirements(q));
                            keep = 1;
                            break;
                        }
                        case nameof(InstanceScript.AfterInstanceRegister):
                            Run(Q(player: 1), q => s.AfterInstanceRegister(q));
                            break;
                        case nameof(InstanceScript.OnInstanceCreated):
                            Run(Q(instance: 1), q => s.OnInstanceCreated(q));
                            break;
                        case nameof(InstanceScript.OnInstanceCreatedCallback):
                            Run(Q(player: 1, instance: 2), q => s.OnInstanceCreatedCallback(q));
                            break;
                        case nameof(InstanceScript.OnInstanceTimeUpdate):
                            Run(Q(instance: 1), q => s.OnInstanceTimeUpdate(q, l.OptInt(2, 0)));
                            break;
                        case nameof(InstanceScript.OnInstanceFailure):
                            Run(Q(instance: 1), q => s.OnInstanceFailure(q));
                            break;
                        case nameof(InstanceScript.OnInstanceProgressUpdate):
                            Run(Q(instance: 1), q => s.OnInstanceProgressUpdate(q, l.OptInt(2, 0)));
                            break;
                        case nameof(InstanceScript.OnInstanceComplete):
                            Run(Q(instance: 1), q => s.OnInstanceComplete(q));
                            break;
                        case nameof(InstanceScript.OnEventUpdate):
                            Run(Q(player: 1, npc: 4), q => s.OnEventUpdate(q, l.OptInt(2, 0), l.OptInt(3, 0)));
                            break;
                        case nameof(InstanceScript.OnEventFinish):
                            Run(Q(player: 1, npc: 4), q => s.OnEventFinish(q, l.OptInt(2, 0), l.OptInt(3, 0)));
                            break;
                        case nameof(InstanceScript.OnTriggerAreaEnter):
                            Run(Q(player: 1, area: 2), q => s.OnTriggerAreaEnter(q));
                            break;
                        case nameof(InstanceScript.OnTriggerAreaLeave):
                            Run(Q(player: 1, area: 2), q => s.OnTriggerAreaLeave(q));
                            break;
                        default:
                            throw new InvalidOperationException($"no hook {hook}");
                    }
                    if (keep > 0) l.Insert(top + 1);
                    return keep;
                }
                catch (Exception e)
                {
                    // logged and counted as a battlefield hook's throw is (BattlefieldClosure), then raised as the Lua
                    // hook's error would be (review N3): instance.lua calls registryRequirements and
                    // entryRequirements directly, so a nil answer would read as a refusal where the Lua's error
                    // propagates; CallInstanceHook logs it as it logs a Lua hook's
                    string line = $"quests: {b.Key} {field}: {e.Message}";
                    log_(line);
                    HandlerThrew?.Invoke(line);
                    keep = 0;
                    throw new LuaException(line);
                }
                finally
                {
                    l.SetTop(top + keep);
                }

                void Run(LiveInstanceContext q, Action<LiveInstanceContext> body)
                {
                    q.Reached(label);
                    body(q);
                }
            };
        }

        // the coverage hook of a C# instance script's label
        internal void InstanceReached(string key, string label) => HandlerCalled?.Invoke(key, label);

        // quest rework C5 I1: an instance callback's C# function, which its closures (CSharpQuests.bfCallback) call
        // with (m, the engine's m arguments, the captures): a call of the instance script with no player (a mob's or
        // an NPC's timer arms it); the callback's label reached, then its body. An exception is logged as a battlefield
        // callback's is (BattlefieldCallbackFunction), and the engine's timers go on
        private LuaRef InstanceCallbackFunction(BoundInstance b, InstanceCallback cb)
        {
            string name = "callback " + cb.Name;
            lua_.PushFunction(l =>
            {
                int top = l.Top;
                try
                {
                    int m = l.IsNumber(1) ? (int)l.ToIntegral(1) : 0;
                    var env = new BattlefieldCall(l, this, log_, null, b.Binding, name) { Instance = b };
                    // no player: only a mob's timer (IBattlefieldMob.Timer) or an NPC's (IInstanceNpc.Timer, C5 I2)
                    // arms an instance callback
                    var q = new LiveInstanceContext(env, b, 0, 0, 0, 0);
                    q.Reached(cb.Label);
                    cb.Run(q, new LiveBattlefieldCallbackArgs(env, m, 2, m + 2, top - (m + 1)));
                    return 0;
                }
                catch (Exception e)
                {
                    string line = $"quests: {b.Key} {name}: {e.Message}";
                    log_(line);
                    HandlerThrew?.Invoke(line);
                    return 0;
                }
                finally
                {
                    l.SetTop(top);
                }
            });
            return lua_.Ref();
        }
    }

    // one bound instance script: its key, its class, the player context's binding (an empty core) and the proxy
    internal sealed class BoundInstance
    {
        public BoundInstance(string key, InstanceScript script)
        {
            Key = key;
            Script = script;
            Binding = new QuestScriptBinding(key, InstanceScript.Core, "instance", script.InstanceId);
        }

        public string Key { get; }
        public InstanceScript Script { get; }
        public QuestScriptBinding Binding { get; }
        // the proxy table (a registry reference)
        public LuaRef Proxy { get; set; }
        // whether the module overrides went on this proxy (its first placement: ZoneHost.PlaceInstanceScript)
        public bool ModulesApplied { get; set; }
        // an assault's content table (quest rework C5 A1, ZoneHost.AssaultScripts; a registry reference), null before
        // its first placement
        public LuaRef Content { get; set; }
        // the assault's timers' one function (AssaultScript.Timers; a registry reference), made with its content table
        public LuaRef TimerFunction { get; set; }
        // whether package.loaded[LegacyPath] holds this proxy (ZoneHost.ClaimInstanceModule)
        public bool ModuleClaimed { get; set; }
        // quest rework C5 I1: makes a callback's C# function (ZoneHost.InstanceCallbackFunction), each once, on its
        // first arming, kept for the life of this registration (as BoundBattlefield.CallbackRef: one per arming would
        // grow the LuaState with every timer)
        public Func<InstanceCallback, LuaRef> MakeCallbackRef { get; set; }
        private Dictionary<InstanceCallback, LuaRef> callbackRefs_;

        public LuaRef CallbackRef(InstanceCallback cb)
        {
            callbackRefs_ ??= new Dictionary<InstanceCallback, LuaRef>(ReferenceEqualityComparer.Instance);
            if (!callbackRefs_.TryGetValue(cb, out var r))
            {
                if (MakeCallbackRef == null)
                    throw new InvalidOperationException($"{Key}: callbacks cannot be armed here");
                callbackRefs_[cb] = r = MakeCallbackRef(cb);
            }
            return r;
        }
    }

    // a hook's call over the engine: the call's arguments as facets
    internal sealed class LiveInstanceContext : IInstanceContext
    {
        private readonly BattlefieldCall env_;
        private readonly BoundInstance bound_;
        private readonly int player_, instance_, npc_, area_;

        public LiveInstanceContext(BattlefieldCall env, BoundInstance bound, int player, int instance, int npc,
                                   int area)
        {
            env_ = env;
            bound_ = bound;
            player_ = player;
            instance_ = instance;
            npc_ = npc;
            area_ = area;
        }

        private bool Has(int at) => at != 0 && !env_.L.IsNil(at);

        public InstanceScript Script => bound_.Script;
        public IBattlefieldPlayer Player => Has(player_) ? player__ ??= env_.Player(player_) : null;
        private LiveQuestContext player__;
        public IInstanceRun Instance => Has(instance_) ? new LiveInstanceRun(env_, instance_) : null;
        public IBattlefieldNpc Npc => Has(npc_) ? new LiveBattlefieldNpc(env_, npc_) : null;
        public IInstanceTriggerArea TriggerArea => Has(area_) ? new LiveInstanceTriggerArea(env_, area_) : null;
        public IInstanceEngine Engine => engine_ ??= new LiveInstanceEngine(env_);
        private LiveInstanceEngine engine_;
        public IBattlefieldText Text => new InstanceTextAccessor(Engine);

        public void Reached(string label) => env_.Host?.InstanceReached(bound_.Key, label);

        // quest rework C5 A1: the host's facets (ZoneHost.InstanceFacet: the assault engine and tables)
        public T Facet<T>() where T : class =>
            ZoneHost.InstanceFacet(typeof(T), env_, player_, bound_) as T ??
            throw new InvalidOperationException($"no host facet {typeof(T).Name} for an instance hook");
    }

    // a CLuaInstance at a position
    internal sealed class LiveInstanceRun : IInstanceRun
    {
        private readonly BattlefieldCall env_;

        public LiveInstanceRun(BattlefieldCall env, int slot)
        {
            env_ = env;
            Slot = slot;
        }

        public int Slot { get; }

        private int I(string method, params object[] args) => env_.Method(Slot, method, 1, () => env_.ReadInt(), args);
        private bool B(string method) => env_.Method(Slot, method, 1, () => env_.L.ToBoolean(-1));
        private double N(string method, params object[] args) =>
            env_.Method(Slot, method, 1, () => env_.L.IsNumber(-1) ? env_.L.ToNumber(-1) : 0, args);
        private void D(string method, params object[] args) => env_.Method(Slot, method, 0, () => 0, args);
        private List<int> Array(string method) => env_.KeepArray(env_.KeepMethod(Slot, method));
        private IBattlefieldMob Entity(string method, params object[] args)
        {
            int at = env_.KeepMethod(Slot, method, args);
            return env_.L.IsNil(at) ? null : new LiveBattlefieldMob(env_, at);
        }

        public int Id => I("getID");
        public string Name => env_.Method(Slot, "getName", 1, () => env_.L.ToStringValue(-1));

        // instance:getZone():getID()
        public int ZoneId
        {
            get
            {
                int zone = env_.KeepMethod(Slot, "getZone");
                return env_.Method(zone, "getID", 1, () => env_.ReadInt());
            }
        }

        public int EntranceZoneId => I("getEntranceZoneID");
        public int LevelCap => I("getLevelCap");
        public void SetLevelCap(int cap) => D("setLevelCap", cap);
        public IReadOnlyList<IBattlefieldPlayer> Chars() =>
            Array("getChars").Select(s => (IBattlefieldPlayer)env_.Player(s)).ToList();
        public IReadOnlyList<IBattlefieldMob> Mobs() => Mob("getMobs");
        public IReadOnlyList<IBattlefieldNpc> Npcs() =>
            Array("getNpcs").Select(s => (IBattlefieldNpc)new LiveBattlefieldNpc(env_, s)).ToList();
        public IReadOnlyList<IBattlefieldMob> Pets() => Mob("getPets");
        public IReadOnlyList<IBattlefieldMob> Allies() => Mob("getAllies");
        private IReadOnlyList<IBattlefieldMob> Mob(string method) =>
            Array(method).Select(s => (IBattlefieldMob)new LiveBattlefieldMob(env_, s)).ToList();
        public int TimeLimit => I("getTimeLimit");
        public void SetTimeLimit(int seconds) => D("setTimeLimit", seconds);

        public (double X, double Y, double Z, int Rot) EntryPos() => env_.Method(Slot, "getEntryPos", 1, () =>
        {
            var l = env_.L;
            double Field(string key)
            {
                l.GetField(-1, key);
                double v = l.IsNumber(-1) ? l.ToNumber(-1) : 0;
                l.Pop(1);
                return v;
            }
            return (Field("x"), Field("y"), Field("z"), (int)Field("rot"));
        });

        public int LastTimeUpdate => I("getLastTimeUpdate");
        public void SetLastTimeUpdate(int seconds) => D("setLastTimeUpdate", seconds);
        public int Progress => I("getProgress");
        public void SetProgress(int progress) => D("setProgress", progress);
        public int Stage => I("getStage");
        public void SetStage(int stage) => D("setStage", stage);
        public int WipeTime => I("getWipeTime");
        public void SetWipeTime(int seconds) => D("setWipeTime", seconds);
        public void Fail() => D("fail");
        public bool Failed => B("failed");
        public void Complete() => D("complete");
        public bool Completed => B("completed");

        public IBattlefieldMob Entity(int targId, int? filter = null) =>
            filter is int f ? Entity("getEntity", targId, f) : Entity("getEntity", targId);

        public IBattlefieldMob InsertAlly(int groupId) => Entity("insertAlly", groupId);
        public double LocalVar(string name) => N("getLocalVar", name);
        public void SetLocalVar(string name, double value) => D("setLocalVar", name, value);
    }

    // a trigger area at a position
    internal sealed class LiveInstanceTriggerArea : IInstanceTriggerArea
    {
        private readonly BattlefieldCall env_;
        private readonly int slot_;

        public LiveInstanceTriggerArea(BattlefieldCall env, int slot)
        {
            env_ = env;
            slot_ = slot;
        }

        public int Id => env_.Method(slot_, "GetTriggerAreaID", 1, () => env_.ReadInt());
    }

    // the Lua globals of an instance hook's call
    internal sealed class LiveInstanceEngine : IInstanceEngine
    {
        private readonly BattlefieldCall env_;

        public LiveInstanceEngine(BattlefieldCall env) => env_ = env;

        private LuaState L => env_.L;

        public int? Text(int zone, string name) => ZoneHost.ZoneTextId(L, zone, name);
        public int? ZoneMobId(int zone, string key) => ZoneHost.ZoneEntryId(L, zone, "mob", key);

        private static LuaSlot RunSlot(IInstanceRun run) => new LuaSlot(run switch
        {
            null => 0,
            LiveInstanceRun r => r.Slot,
            _ => throw new InvalidOperationException("an instance of another bridge"),
        });

        public IBattlefieldMob SpawnMob(int id, IInstanceRun instance)
        {
            int at = env_.KeepCallPath("SpawnMob", id, RunSlot(instance));
            return L.IsNil(at) ? null : new LiveBattlefieldMob(env_, at);
        }

        public void OnInstanceCreatedCallback(IBattlefieldPlayer player, IInstanceRun instance) =>
            env_.CallPath("xi.instance.onInstanceCreatedCallback", 0, () => 0, LiveEntity.Slot(player),
                RunSlot(instance));

        public void UpdateInstanceTime(IInstanceRun instance, int elapsed, int zone)
        {
            // zones[zone].text, the table the Lua file's ID.text is
            int text = env_.Keep(() =>
            {
                L.GetGlobal("zones");
                L.RawGetI(-1, zone);
                L.Remove(-2);
                L.GetField(-1, "text");
                L.Remove(-2);
            });
            env_.CallPath("xi.instance.updateInstanceTime", 0, () => 0, RunSlot(instance), elapsed, new LuaSlot(text));
        }

        public IBattlefieldPlayer RandomEntry(IReadOnlyList<IBattlefieldPlayer> players)
        {
            int table = env_.Keep(() => L.NewTable());
            for (int i = 0; i < players.Count; i++)
            {
                env_.Push(LiveEntity.Slot(players[i]));
                L.RawSetI(table, i + 1);
            }
            int at = env_.KeepCallPath("utils.randomEntry", new LuaSlot(table));
            return L.IsNil(at) ? null : env_.Player(at);
        }

        public void StartAssist(IBattlefieldMob entity, int assistMode) =>
            env_.CallPath("xi.ally.startAssist", 0, () => 0, LiveEntity.Slot(entity), assistMode);

        public IInstanceRun InstanceOf(IBattlefieldPlayer player)
        {
            int at = env_.KeepMethod(LiveEntity.Slot(player).Index, "getInstance");
            return L.IsNil(at) ? null : new LiveInstanceRun(env_, at);
        }

        public void AddTempItem(IBattlefieldPlayer player, int item) =>
            env_.Method(LiveEntity.Slot(player).Index, "addTempItem", 0, () => 0, item);

        public int VanadielUniqueDay => env_.CallPath("VanadielUniqueDay", 1, () => env_.ReadInt());

        // quest rework C5 I1
        public int? ZoneNpcId(int zone, string key) => ZoneHost.ZoneEntryId(L, zone, "npc", key);

        public IBattlefieldMob MobById(int id, IInstanceRun instance)
        {
            int at = env_.KeepCallPath("GetMobByID", id, RunSlot(instance));
            return L.IsNil(at) ? null : new LiveBattlefieldMob(env_, at);
        }

        // the NPC facet is C5 I2's (IInstanceNpc : IBattlefieldNpc)
        public IInstanceNpc NpcById(int id, IInstanceRun instance)
        {
            int at = env_.KeepCallPath("GetNPCByID", id, RunSlot(instance));
            return L.IsNil(at) ? null : new LiveInstanceNpc(env_, at);
        }

        public void DespawnMob(int id, IInstanceRun instance) =>
            env_.CallPath("DespawnMob", 0, () => 0, id, RunSlot(instance));

        public uint GetSystemTime() => env_.CallPath("GetSystemTime", 1, () => (uint)L.ToIntegral(-1));
        public int VanadielDayOfTheWeek => env_.CallPath("VanadielDayOfTheWeek", 1, () => env_.ReadInt());
        public int RandomInt(int lower, int upper) =>
            env_.CallPath("math.randomInt", 1, () => env_.ReadInt(), lower, upper);

        public int RandomEntry(IReadOnlyList<int> values)
        {
            int table = env_.Keep(() => L.NewTable());
            for (int i = 0; i < values.Count; i++)
            {
                L.Push((double)values[i]);
                L.RawSetI(table, i + 1);
            }
            return env_.CallPath("utils.randomEntry", 1, () => env_.ReadInt(), new LuaSlot(table));
        }

        // zones[zone]<path> pushed (kept): each step indexes the value before it, which must be a table (a nil one
        // raises, as the Lua's index of nil does)
        private int KeepZonePath(int zone, IReadOnlyList<object> path)
        {
            return env_.Keep(() =>
            {
                L.GetGlobal("zones");
                L.Push((double)zone);
                L.GetTable(-2);
                L.Remove(-2);
                string at = $"zones[{zone}]";
                foreach (var p in path)
                {
                    if (!L.IsTable(-1)) throw new InvalidOperationException($"attempt to index {at} (a nil value)");
                    if (p is string s) L.GetField(-1, s);
                    else
                    {
                        L.Push((double)(int)p);
                        L.GetTable(-2);
                    }
                    L.Remove(-2);
                    at += p is string s2 ? "." + s2 : $"[{p}]";
                }
            });
        }

        public int? ZoneValue(int zone, params object[] path)
        {
            int at = KeepZonePath(zone, path);
            return L.IsNumber(at) ? (int)L.ToIntegral(at) : null;
        }

        public IReadOnlyList<int> ZonePairs(int zone, params object[] path)
        {
            int at = KeepZonePath(zone, path);
            if (!L.IsTable(at)) throw new InvalidOperationException("bad argument #1 to 'pairs' (table expected)");
            var values = new List<int>();
            L.PushNil();
            while (L.Next(at))
            {
                values.Add(L.IsNumber(-1) ? (int)L.ToIntegral(-1) : throw new InvalidOperationException(
                    $"pairs: a {L.Describe(-1)} where a number was looked for"));
                L.Pop(1);
            }
            return values;
        }

        public IReadOnlyList<double> ZoneArray(int zone, params object[] path) =>
            NumberArray(KeepZonePath(zone, path), "unpack");

        // the numbers of the array at the position: unpack's 1 to #t. A non-number entry raises: the Lua passes it on
        // to setPos, which raises (review N4)
        private List<double> NumberArray(int at, string what)
        {
            if (!L.IsTable(at)) throw new InvalidOperationException($"bad argument #1 to '{what}' (table expected)");
            var values = new List<double>();
            int n = L.ObjLen(at);
            for (int i = 1; i <= n; i++)
            {
                L.RawGetI(at, i);
                values.Add(L.IsNumber(-1) ? L.ToNumber(-1) : throw new InvalidOperationException(
                    $"{what}: a {L.Describe(-1)} where a number was looked for"));
                L.Pop(1);
            }
            return values;
        }

        public double? GlobalNumber(string path)
        {
            int at = env_.Keep(() => L.GetPath(path));
            return L.IsNumber(at) ? L.ToNumber(at) : null;
        }

        public int GlobalLength(string path)
        {
            int at = env_.Keep(() => L.GetPath(path));
            return L.IsTable(at) ? L.ObjLen(at) : throw new InvalidOperationException(
                $"attempt to get length of {path} (a {L.Describe(at)} value)");
        }

        public IReadOnlyList<double> GlobalEntry(string path, int index)
        {
            int at = env_.Keep(() =>
            {
                L.GetPath(path);
                if (!L.IsTable(-1)) throw new InvalidOperationException($"attempt to index {path} (a nil value)");
                L.Push((double)index);
                L.GetTable(-2);
                L.Remove(-2);
            });
            if (!L.IsTable(at)) throw new InvalidOperationException($"attempt to index {path}[{index}] (a nil value)");
            return NumberArray(at, "index");
        }

        // a call's argument as the bridge pushes it: a run or a facet its Lua value, an IDs value built, the rest as
        // it is
        private object Arg(object a) => a switch
        {
            IInstanceRun r => RunSlot(r),
            IBattlefieldEntity e => LiveEntity.Slot(e),
            InstanceIdValue v => new LuaSlot(env_.Keep(() => PushIdValue(v))),
            int i => (double)i,
            _ => a,
        };

        // an IDs value pushed: ID<path> as it is, utils.slice over it, or a table built in its entries' order
        // (positional ones counted for the array part, named ones for the hash, as the Lua constructor sizes them)
        private void PushIdValue(InstanceIdValue v)
        {
            switch (v)
            {
                case InstanceIdRef r:
                {
                    int at = KeepZonePath(r.Zone, r.Path);
                    if (r.Bounds is { } s)
                    {
                        L.GetPath("utils.slice");
                        L.PushValue(at);
                        L.Push((double)s.First);
                        L.Push((double)s.Last);
                        L.Call(3, 1);
                    }
                    else L.PushValue(at);
                    L.Remove(at);
                    break;
                }
                case InstanceIdTable t:
                {
                    int positional = t.Entries.Count(e => e.Key == null);
                    L.NewTable(positional, t.Entries.Count - positional);
                    int table = L.Top, i = 0;
                    foreach (var (key, value) in t.Entries)
                    {
                        PushIdValue(value);
                        if (key == null) L.RawSetI(table, ++i);
                        else L.SetField(table, key);
                    }
                    break;
                }
                default:
                    throw new InvalidOperationException("an IDs value of another kind");
            }
        }

        public void Call(string path, params object[] args) =>
            env_.CallPath(path, 0, () => 0, args.Select(Arg).ToArray());

        public bool CallTruth(string path, params object[] args) =>
            env_.CallPath(path, 1, () => L.ToBoolean(-1), args.Select(Arg).ToArray());

        private void PlayerMethod(IBattlefieldPlayer player, string method, params object[] args) =>
            env_.Method(LiveEntity.Slot(player).Index, method, 0, () => 0, args);

        public void MessageName(IBattlefieldPlayer player, int textId, IBattlefieldEntity entity, params int[] args) =>
            PlayerMethod(player, "messageName", new object[] { (double)textId, LiveEntity.Slot(entity) }
                .Concat(args.Select(a => (object)(double)a)).ToArray());

        public void SetInstance(IBattlefieldPlayer player, IInstanceRun instance) =>
            PlayerMethod(player, "setInstance", RunSlot(instance));

        public void Countdown(IBattlefieldPlayer player, int seconds) =>
            PlayerMethod(player, "countdown", (double)seconds);
        public void UnequipItem(IBattlefieldPlayer player, int slot) =>
            PlayerMethod(player, "unequipItem", (double)slot);

        // { cs_option = csOption }
        public void StartOptionalCutscene(IBattlefieldPlayer player, int csid, int csOption)
        {
            int table = env_.Keep(() =>
            {
                L.NewTable(0, 1);
                L.Push((double)csOption);
                L.SetField(-2, "cs_option");
            });
            PlayerMethod(player, "startOptionalCutscene", (double)csid, new LuaSlot(table));
        }

        public void Release(IBattlefieldPlayer player) => PlayerMethod(player, "release");
    }

    // an NPC of a run at a position (quest rework C5 I2)
    internal sealed class LiveInstanceNpc : IInstanceNpc
    {
        private readonly BattlefieldCall env_;

        public LiveInstanceNpc(BattlefieldCall env, int slot)
        {
            env_ = env;
            Slot = slot;
        }

        public int Slot { get; }

        private void D(string method, params object[] args) => env_.Method(Slot, method, 0, () => 0, args);

        public int Id => env_.Method(Slot, "getID", 1, () => env_.ReadInt());
        public string Name => env_.Method(Slot, "getName", 1, () => env_.L.ToStringValue(-1));
        public int TargId => env_.Method(Slot, "getTargID", 1, () => env_.ReadInt());
        public int Status => env_.Method(Slot, "getStatus", 1, () => env_.ReadInt());
        public void SetStatus(int status) => D("setStatus", (double)status);

        public void SetPos(double x, double y, double z, int? rot = null)
        {
            if (rot is int r) D("setPos", x, y, z, (double)r);
            else D("setPos", x, y, z);
        }

        public void SetAnimation(int animation) => D("setAnimation", (double)animation);
        public void SetAnimationSub(int value) => D("setAnimationSub", (double)value);
        public uint LocalVar(string name) =>
            env_.Method(Slot, "getLocalVar", 1, () => (uint)env_.L.ToIntegral(-1), name);
        public void SetLocalVar(string name, uint value) => D("setLocalVar", name, (double)value);
        public void SetUntargetable(bool value) => D("setUntargetable", value);

        // <npc>:timer(ms, <a closure over the callback's C# function and the captures>), I1's seam
        // (BattlefieldCall.ArmInstanceCallback: the script's own callback, 0 ms or more, capturable values): the
        // engine's own timer, which calls it with the NPC (the callback's a.Entity). Only an NPC's: a mob arms through
        // its own facet (IBattlefieldMob.Timer), and a char's is refused (the callback's call has no player)
        public void Timer(int ms, InstanceCallback callback, params object[] captures)
        {
            if (env_.L.ToObject(Slot) is not NpcEntity)
                throw new InvalidOperationException(
                    $"instance callback {callback?.Name}: an NPC's timer armed on another entity");
            env_.ArmInstanceCallback(Slot, "timer", callback, ms, captures, ms);
        }
    }
}
