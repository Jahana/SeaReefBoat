using System;
using System.Collections.Generic;
using XI.QuestContent.Assaults;
using XI.Quests.Authoring;
using XI.Script;

namespace XI.Zone
{
    // Quest rework C5 A1: the C# assaults (XI.QuestContent.Assaults.AssaultScript) beside their instance proxies. A Lua
    // assault's file runs InstanceAssault:register() when the engine caches it, which puts the content table at
    // xi.assault.contents[assaultID] and appends it to xi.assault.contentsByZone[zoneID] (container.lua:152-154); the
    // framework functions that stay Lua (onRunicTrigger, onAssaultUpdate, onEventFinish, runeReleaseFinish,
    // onLockboxTrigger, canGetUnappraisedItem) read that table. So when the bridge places a bound assault's proxy
    // (PlaceInstanceScript), it puts the assault's content table there too: the fields those functions read
    // (assaultID, instanceID, zoneID, assaultArea, requiredOrders, suggestedLevel, basePoints, requiredProgress,
    // entranceParams) and onLockboxOpen, a closure calling the C# AssaultScript.OnLockboxOpen. The table is made once
    // per binding (D10: each content registers once) and taken out again when the binding is let go
    // (ReleaseInstance). The assaults' hooks reach the engine through IAssaultEngine (LiveAssaultEngine below) and the
    // data tables through IAssaultTables (ZoneHost.AssaultOrders), each the instance context's Facet.
    public sealed partial class ZoneHost
    {
        // an instance hook's host facet (LiveInstanceContext.Facet): the assault engine (with the binding, for its
        // timers), the assault tables (the player for HasOrders at the slot given); null for a type the host has none
        // of
        internal static object InstanceFacet(Type type, BattlefieldCall env, int player, BoundInstance bound) =>
            type == typeof(IAssaultEngine) ? new LiveAssaultEngine(env, bound)
            : type == typeof(IAssaultTables) ? AssaultTablesAt(env.L, player)
            : null;

        // the assault's content table at xi.assault.contents[assaultID] and once in xi.assault.contentsByZone[zoneID]
        private void PlaceAssaultContent(BoundInstance b, AssaultScript a)
        {
            var l = lua_;
            int top = l.Top;
            try
            {
                if (b.Content == null)
                {
                    BuildAssaultContent(l, b, a);
                    b.Content = l.Ref();
                    if (a.Timers.Count > 0)
                    {
                        l.PushFunction(AssaultTimerFunction(b, a));
                        b.TimerFunction = l.Ref();
                    }
                }
                var d = a.Data;
                int assault = AssaultTable(l);
                // contents[assaultID] = content
                int contents = SubTable(l, assault, "contents");
                l.Push((double)d.AssaultId);
                l.PushRef(b.Content);
                l.SetTable(contents);
                // contentsByZone[zoneID] = contentsByZone[zoneID] or {}, then the content appended unless it is there
                int byZone = SubTable(l, assault, "contentsByZone");
                l.Push((double)d.ZoneId);
                l.GetTable(byZone);
                if (!l.IsTable(-1))
                {
                    l.Pop(1);
                    l.NewTable();
                    l.Push((double)d.ZoneId);
                    l.PushValue(-2);
                    l.SetTable(byZone);
                }
                int list = l.Top;
                int n = l.ObjLen(list);
                for (int i = 1; i <= n; i++)
                {
                    l.RawGetI(list, i);
                    l.PushRef(b.Content);
                    bool same = SameTable(l);
                    l.Pop(2);
                    if (same) return;
                }
                l.PushRef(b.Content);
                l.RawSetI(list, n + 1);
            }
            finally
            {
                l.SetTop(top);
            }
        }

        // the binding let go: its content table taken out of xi.assault.contents and contentsByZone (where it is the
        // one there), and its reference dropped
        private static void ReleaseAssaultContent(LuaState l, BoundInstance b)
        {
            if (b.Content == null || b.Script is not AssaultScript a) return;
            int top = l.Top;
            try
            {
                l.GetPath("xi.assault");
                if (!l.IsTable(-1)) return;
                int assault = l.Top;
                l.GetField(assault, "contents");
                if (l.IsTable(-1))
                {
                    int contents = l.Top;
                    l.Push((double)a.Data.AssaultId);
                    l.GetTable(contents);
                    l.PushRef(b.Content);
                    bool same = SameTable(l);
                    l.Pop(2);
                    if (same)
                    {
                        l.Push((double)a.Data.AssaultId);
                        l.PushNil();
                        l.SetTable(contents);
                    }
                }
                l.SetTop(assault);
                l.GetField(assault, "contentsByZone");
                if (!l.IsTable(-1)) return;
                l.Push((double)a.Data.ZoneId);
                l.GetTable(-2);
                if (!l.IsTable(-1)) return;
                int list = l.Top;
                // table.remove of each place it holds the content, from the end
                for (int i = l.ObjLen(list); i >= 1; i--)
                {
                    l.RawGetI(list, i);
                    l.PushRef(b.Content);
                    bool same = SameTable(l);
                    l.Pop(2);
                    if (!same) continue;
                    int n = l.ObjLen(list);
                    for (int j = i; j < n; j++)
                    {
                        l.RawGetI(list, j + 1);
                        l.RawSetI(list, j);
                    }
                    l.PushNil();
                    l.RawSetI(list, n);
                }
            }
            finally
            {
                l.SetTop(top);
                l.Unref(b.Content);
                b.Content = null;
                if (b.TimerFunction != null)
                {
                    l.Unref(b.TimerFunction);
                    b.TimerFunction = null;
                }
            }
        }

        // whether the two values on top are the same table (by its identity, lua_topointer)
        private static bool SameTable(LuaState l) =>
            l.IsTable(-1) && l.IsTable(-2) && l.ToPointer(-1) == l.ToPointer(-2);

        // xi.assault (made when missing), pushed: its position
        private static int AssaultTable(LuaState l)
        {
            l.GetGlobal("xi");
            if (!l.IsTable(-1))
            {
                l.Pop(1);
                l.NewTable();
                l.PushValue(-1);
                l.SetGlobal("xi");
            }
            int xi = l.Top;
            return SubTable(l, xi, "assault");
        }

        // t[name] = t[name] or {}, pushed: its position
        private static int SubTable(LuaState l, int t, string name)
        {
            l.GetField(t, name);
            if (!l.IsTable(-1))
            {
                l.Pop(1);
                l.NewTable();
                l.PushValue(-1);
                l.SetField(t, name);
            }
            return l.Top;
        }

        // the content table, pushed: the fields the Lua framework functions read, and onLockboxOpen
        private void BuildAssaultContent(LuaState l, BoundInstance b, AssaultScript a)
        {
            var d = a.Data;
            l.NewTable();
            int t = l.Top;
            void Number(string field, double value)
            {
                l.Push(value);
                l.SetField(t, field);
            }
            Number("assaultID", d.AssaultId);
            Number("instanceID", d.InstanceId);
            Number("zoneID", d.ZoneId);
            Number("assaultArea", d.AssaultArea);
            Number("requiredOrders", d.RequiredOrders);
            Number("suggestedLevel", d.SuggestedLevel);
            if (d.BasePoints is int points) Number("basePoints", points);
            if (d.RequiredProgress is int progress) Number("requiredProgress", progress);
            PushEntrance(l, d.Entrance);
            l.SetField(t, "entranceParams");
            l.PushFunction(LockboxOpenClosure(b, a));
            l.SetField(t, "onLockboxOpen");
            foreach (string field in a.ContentFunctions)
            {
                l.PushFunction(ContentFunctionClosure(b, a, field));
                l.SetField(t, field);
            }
        }

        // entranceParams { instanceID, entryEvent = { ... }, confirmEvent = { csid, option }, memberEvent = { ... } }
        // pushed (an empty table for none)
        internal static void PushEntrance(LuaState l, AssaultEntrance e)
        {
            l.NewTable();
            if (e == null) return;
            int t = l.Top;
            l.Push((double)e.InstanceId);
            l.SetField(t, "instanceID");
            l.NewTable();
            for (int i = 0; i < e.EntryEvent.Count; i++)
            {
                l.Push((double)e.EntryEvent[i]);
                l.RawSetI(-2, i + 1);
            }
            l.SetField(t, "entryEvent");
            void Pair(string field, (int Csid, int Option) p)
            {
                l.NewTable();
                l.Push((double)p.Csid);
                l.RawSetI(-2, 1);
                l.Push((double)p.Option);
                l.RawSetI(-2, 2);
                l.SetField(t, field);
            }
            Pair("confirmEvent", e.ConfirmEvent);
            Pair("memberEvent", e.MemberEvent);
        }

        // content:onLockboxOpen(player, npc) (xi.assault.onLockboxTrigger's call): the C# OnLockboxOpen with the player
        // at 2 and the npc at 3. A throw is logged and raised as an instance hook's is (InstanceHookClosure)
        private LuaFunction LockboxOpenClosure(BoundInstance b, AssaultScript a) => l =>
        {
            int top = l.Top;
            try
            {
                var env = new BattlefieldCall(l, this, log_, null, b.Binding, "onLockboxOpen");
                a.OnLockboxOpen(new LiveInstanceContext(env, b, 2, 0, 3, 0));
                return 0;
            }
            catch (Exception e)
            {
                string line = $"quests: {b.Key} onLockboxOpen: {e.Message}";
                log_(line);
                HandlerThrew?.Invoke(line);
                throw new LuaException(line);
            }
            finally
            {
                l.SetTop(top);
            }
        };

        // content.<field>(...), one of the content's own functions (AssaultScript.ContentFunctions): onHatchTrigger
        // (player, npc), the player at 1 and the npc at 2; findGate(mob), the mob at 1, returning the gate or nil. A
        // throw is logged and raised as onLockboxOpen's is
        private LuaFunction ContentFunctionClosure(BoundInstance b, AssaultScript a, string field) => l =>
        {
            int top = l.Top;
            int results = 0;
            try
            {
                var env = new BattlefieldCall(l, this, log_, null, b.Binding, field);
                switch (field)
                {
                    case "onHatchTrigger":
                        a.OnHatchTrigger(new LiveInstanceContext(env, b, 1, 0, 2, 0));
                        break;
                    case "findGate":
                        var gate = a.FindGate(new LiveInstanceContext(env, b, 0, 0, 0, 0),
                                              new LiveBattlefieldMob(env, 1));
                        env.Push(LiveEntity.Slot(gate));
                        l.Insert(top + 1);
                        results = 1;
                        break;
                    default:
                        throw new InvalidOperationException($"no content function {field}");
                }
                return results;
            }
            catch (Exception e)
            {
                results = 0;
                string line = $"quests: {b.Key} {field}: {e.Message}";
                log_(line);
                HandlerThrew?.Invoke(line);
                throw new LuaException(line);
            }
            finally
            {
                l.SetTop(top + results);
            }
        };

        // the function of the assault's timers (AssaultScript.Timers), which each arming's Lua closure calls with
        // (npcArg, the timer's index, its arg): the timer's body with a fresh engine over this call and npcArg. A throw
        // is logged and raised as onLockboxOpen's is
        private LuaFunction AssaultTimerFunction(BoundInstance b, AssaultScript a) => l =>
        {
            int top = l.Top;
            string name = "timer";
            try
            {
                var timer = a.Timers[(int)l.ToIntegral(2)];
                name = "timer " + timer.Name;
                var env = new BattlefieldCall(l, this, log_, null, b.Binding, name);
                timer.Body(new LiveAssaultEngine(env, b), new LiveBattlefieldNpc(env, 1), (int)l.ToIntegral(3));
                return 0;
            }
            catch (Exception e)
            {
                string line = $"quests: {b.Key} {name}: {e.Message}";
                log_(line);
                HandlerThrew?.Invoke(line);
                throw new LuaException(line);
            }
            finally
            {
                l.SetTop(top);
            }
        };
    }

    // the assault framework's engine calls over one hook's call
    internal sealed class LiveAssaultEngine : IAssaultEngine
    {
        private readonly BattlefieldCall env_;
        private readonly BoundInstance bound_;

        public LiveAssaultEngine(BattlefieldCall env, BoundInstance bound)
        {
            env_ = env;
            bound_ = bound;
        }

        private LuaState L => env_.L;

        private static int P(IBattlefieldPlayer player) => LiveEntity.Slot(player).Index;

        private static LuaSlot NpcSlot(IBattlefieldNpc npc) => new LuaSlot(npc switch
        {
            null => 0,
            LiveBattlefieldNpc n => n.Slot,
            _ => throw new InvalidOperationException("an npc of another bridge"),
        });

        private static LuaSlot RunSlot(IInstanceRun run) => new LuaSlot(run switch
        {
            null => 0,
            LiveInstanceRun r => r.Slot,
            _ => throw new InvalidOperationException("an instance of another bridge"),
        });

        private void Npc(IBattlefieldNpc npc, string method, params object[] args) =>
            env_.Method(NpcSlot(npc).Index, method, 0, () => 0, args);

        private void Player(IBattlefieldPlayer player, string method, params object[] args) =>
            env_.Method(P(player), method, 0, () => 0, args);

        public int? ZoneNpcId(int zone, string key) => ZoneHost.ZoneEntryId(L, zone, "npc", key);

        public IBattlefieldNpc Npc(int id, IInstanceRun instance)
        {
            int at = env_.KeepCallPath("GetNPCByID", id, RunSlot(instance));
            return L.IsNil(at) ? null : new LiveBattlefieldNpc(env_, at);
        }

        public void SetPos(IBattlefieldNpc npc, double x, double y, double z, int rot) =>
            Npc(npc, "setPos", x, y, z, rot);

        public void SetStatus(IBattlefieldNpc npc, int status) => Npc(npc, "setStatus", status);

        public void AddLockboxListener(IBattlefieldNpc npc)
        {
            int fn = env_.Keep(() => L.GetPath("xi.assault.onLockboxTrigger"));
            Npc(npc, "addListener", "ON_TRIGGER", "LOCKBOX_TRIGGER", new LuaSlot(fn));
        }

        public void DespawnMob(int id, IInstanceRun instance) =>
            env_.CallPath("DespawnMob", 0, () => 0, id, RunSlot(instance));

        public void AddAssaultPoint(IBattlefieldPlayer player, int area, int amount) =>
            Player(player, "addAssaultPoint", area, amount);

        public int PlayerZoneId(IBattlefieldPlayer player) =>
            env_.Method(P(player), "getZoneID", 1, () => env_.ReadInt());

        public void MessageSpecialNil(IBattlefieldPlayer player, int textId) =>
            Player(player, "messageSpecial", textId, new LuaSlot(0), new LuaSlot(0));

        public IBattlefieldNpc EventTarget(IBattlefieldPlayer player)
        {
            int at = env_.KeepMethod(P(player), "getEventTarget");
            return L.IsNil(at) ? null : new LiveBattlefieldNpc(env_, at);
        }

        public void MessageTextSelf(IBattlefieldPlayer player, int textId) =>
            Player(player, "messageText", new LuaSlot(P(player)), textId, false);

        public void InstanceEntry(IBattlefieldPlayer player, IBattlefieldNpc npc, int response) =>
            Player(player, "instanceEntry", NpcSlot(npc), response);

        public void OnInstanceCreatedCallback(IBattlefieldPlayer player, IInstanceRun instance,
                                              AssaultEntrance entrance)
        {
            int t = env_.Keep(() => ZoneHost.PushEntrance(L, entrance));
            env_.CallPath("xi.instance.onInstanceCreatedCallback", 0, () => 0, new LuaSlot(P(player)),
                RunSlot(instance), new LuaSlot(t));
        }

        public int? SuggestedLevel(int assaultId)
        {
            int top = L.Top;
            try
            {
                L.GetPath("xi.assault.contents");
                if (!L.IsTable(-1)) throw new InvalidOperationException("attempt to index a nil value (contents)");
                L.Push((double)assaultId);
                L.GetTable(-2);
                if (!L.IsTable(-1)) return null;
                L.GetField(-1, "suggestedLevel");
                return L.IsNumber(-1) ? (int)L.ToIntegral(-1) : null;
            }
            finally
            {
                L.SetTop(top);
            }
        }

        public double NpcLocalVar(IBattlefieldNpc npc, string name) =>
            env_.Method(NpcSlot(npc).Index, "getLocalVar", 1, () => L.IsNumber(-1) ? L.ToNumber(-1) : 0, name);

        public void SetNpcLocalVar(IBattlefieldNpc npc, string name, double value) =>
            Npc(npc, "setLocalVar", name, value);

        public IReadOnlyList<int> SelectFromLootGroups(IBattlefieldPlayer player,
                                                       IReadOnlyList<BattlefieldLootGroup> groups)
        {
            int table = env_.Keep(() => ZoneHost.PushLootGroups(L, groups));
            int top = L.Top;
            try
            {
                int at = env_.KeepCallPath("utils.selectFromLootGroups", new LuaSlot(P(player)), new LuaSlot(table));
                var items = new List<int>();
                if (!L.IsTable(at)) return items;
                int n = L.ObjLen(at);
                for (int i = 1; i <= n; i++)
                {
                    L.RawGetI(at, i);
                    L.GetField(-1, "itemId");
                    items.Add(env_.ReadInt());
                    L.Pop(2);
                }
                return items;
            }
            finally
            {
                L.SetTop(top);
            }
        }

        public void AddAppraisedItem(IBattlefieldPlayer player, int item, int appraisal)
        {
            int t = env_.Keep(() =>
            {
                L.NewTable();
                L.Push((double)item);
                L.SetField(-2, "id");
                L.Push((double)appraisal);
                L.SetField(-2, "appraisal");
            });
            Player(player, "addItem", new LuaSlot(t));
        }

        public void MessageName(IBattlefieldPlayer member, int textId, IBattlefieldPlayer player, int item) =>
            Player(member, "messageName", textId, new LuaSlot(P(player)), item);

        // xi.animationString[key], kept: its position
        private int AnimationString(string key) => env_.Keep(() =>
        {
            L.GetPath("xi.animationString");
            L.GetField(-1, key);
            L.Remove(-2);
        });

        public void EntityAnimationPacket(IBattlefieldNpc npc, string animationKey) =>
            Npc(npc, "entityAnimationPacket", new LuaSlot(AnimationString(animationKey)));

        public void SetUntargetable(IBattlefieldNpc npc, bool value) => Npc(npc, "setUntargetable", value);

        public void TimerAnimation(IBattlefieldNpc npc, int ms, string animationKey) =>
            Timer(npc, ms, "entityAnimationPacket", new LuaSlot(AnimationString(animationKey)));

        public void TimerStatus(IBattlefieldNpc npc, int ms, int status) => Timer(npc, ms, "setStatus", status);

        public IBattlefieldMob Mob(int id, IInstanceRun instance)
        {
            int at = env_.KeepCallPath("GetMobByID", id, RunSlot(instance));
            return L.IsNil(at) ? null : new LiveBattlefieldMob(env_, at);
        }

        public bool HasMaster(IBattlefieldMob mob) =>
            env_.Method(LiveEntity.Slot(mob).Index, "getMaster", 1, () => !L.IsNil(-1));

        public int RandomInt(int lower, int upper) =>
            env_.CallPath("math.randomInt", 1, () => env_.ReadInt(), lower, upper);

        public IInstanceRun NpcInstance(IBattlefieldNpc npc)
        {
            int at = env_.KeepMethod(NpcSlot(npc).Index, "getInstance");
            return L.IsNil(at) ? null : new LiveInstanceRun(env_, at);
        }

        public IInstanceRun MobInstance(IBattlefieldMob mob)
        {
            int at = env_.KeepMethod(LiveEntity.Slot(mob).Index, "getInstance");
            return L.IsNil(at) ? null : new LiveInstanceRun(env_, at);
        }

        public void MessageText(IBattlefieldNpc npc, IBattlefieldNpc speaker, int textId) =>
            Npc(npc, "messageText", NpcSlot(speaker), textId);

        public void IndependentAnimation(IBattlefieldNpc npc, IBattlefieldNpc target, int animationId, int mode) =>
            Npc(npc, "independentAnimation", NpcSlot(target), animationId, mode);

        public bool IsFacing(IBattlefieldMob mob, IBattlefieldMob target) =>
            env_.Method(LiveEntity.Slot(mob).Index, "isFacing", 1, () => L.ToBoolean(-1), LiveEntity.Slot(target));

        // npc:timer(ms, <a closure calling the binding's timer function with (npcArg, the timer's index, arg)>), the
        // closure plain Lua (CSharpQuests.assaultArm, made on its first use)
        public void Timer(IBattlefieldNpc npc, int ms, AssaultTimer timer, int arg = 0)
        {
            var a = (AssaultScript)bound_.Script;
            int index = -1;
            for (int i = 0; i < a.Timers.Count; i++)
            {
                if (ReferenceEquals(a.Timers[i], timer)) index = i;
            }
            if (index < 0 || bound_.TimerFunction == null)
                throw new InvalidOperationException($"{timer.Name} is not one of {bound_.Key}'s timers");
            Shim("assaultArm",
                "CSharpQuests.assaultArm = function(npc, ms, raw, index, arg)\n" +
                "    npc:timer(ms, function(npcArg)\n" +
                "        raw(npcArg, index, arg)\n" +
                "    end)\n" +
                "end");
            int fn = env_.Keep(() => L.PushRef(bound_.TimerFunction));
            env_.CallPath("CSharpQuests.assaultArm", 0, () => 0, NpcSlot(npc), ms, new LuaSlot(fn), index, arg);
        }

        // CSharpQuests.<name>, made from its Lua text when missing
        private void Shim(string name, string text)
        {
            int top = L.Top;
            try
            {
                L.GetPath("CSharpQuests." + name);
                bool made = L.IsFunction(-1);
                L.SetTop(top);
                if (!made) L.DoString("CSharpQuests = CSharpQuests or {}\n" + text, "=CSharpQuests");
            }
            finally
            {
                L.SetTop(top);
            }
        }

        // npc:timer(ms, function(npcArg) npcArg:<method>(value) end): a Lua closure the engine keeps as it keeps the
        // Lua file's (CSharpQuests.assaultTimer, made on its first use)
        private void Timer(IBattlefieldNpc npc, int ms, string method, object value)
        {
            int top = L.Top;
            try
            {
                L.GetPath("CSharpQuests.assaultTimer");
                bool made = L.IsFunction(-1);
                L.SetTop(top);
                if (!made)
                    L.DoString(
                        "CSharpQuests = CSharpQuests or {}\n" +
                        "CSharpQuests.assaultTimer = function(npc, ms, method, value)\n" +
                        "    npc:timer(ms, function(npcArg)\n" +
                        "        npcArg[method](npcArg, value)\n" +
                        "    end)\n" +
                        "end", "=CSharpQuests");
            }
            finally
            {
                L.SetTop(top);
            }
            env_.CallPath("CSharpQuests.assaultTimer", 0, () => 0, NpcSlot(npc), ms, method, value);
        }
    }
}
