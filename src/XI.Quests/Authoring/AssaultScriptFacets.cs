// XI.Quests -- quest rework C5 A1: the engine calls of the assault framework (scripts/globals/assault/container.lua's
// hook-side functions and loot.lua, ported in XI.QuestContent.Assaults.AssaultFramework) that the instance facets
// (IInstanceContext, IInstanceEngine, IInstanceRun, IBattlefieldPlayer) do not have. An assault's hook asks its call
// for it: q.Facet<IAssaultEngine>(). Each member is the one Lua call the framework makes, with its arguments in the
// Lua's order; the fake records every call that does something.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace XI.Quests.Authoring
{
    // InstanceAssault's entranceParams (container.lua:45-49): the Runic Portal's entry event (startEvent's arguments),
    // the confirm event and option (xi.instance.onEventFinish), the member event and option (the party's)
    public sealed class AssaultEntrance
    {
        public AssaultEntrance(int instanceId, IReadOnlyList<int> entryEvent, (int Csid, int Option) confirmEvent,
                               (int Csid, int Option) memberEvent)
        {
            InstanceId = instanceId;
            EntryEvent = entryEvent ?? throw new ArgumentNullException(nameof(entryEvent));
            ConfirmEvent = confirmEvent;
            MemberEvent = memberEvent;
        }

        public int InstanceId { get; }
        public IReadOnlyList<int> EntryEvent { get; }
        public (int Csid, int Option) ConfirmEvent { get; }
        public (int Csid, int Option) MemberEvent { get; }
    }

    public interface IAssaultEngine
    {
        // zones[zone].npc[key] (ID.npc.RUNE_OF_RELEASE); null for nil
        int? ZoneNpcId(int zone, string key);
        // GetNPCByID(id, instance); null for nil
        IBattlefieldNpc Npc(int id, IInstanceRun instance);
        // npc:setPos(x, y, z, rot)
        void SetPos(IBattlefieldNpc npc, double x, double y, double z, int rot);
        // npc:setStatus(status)
        void SetStatus(IBattlefieldNpc npc, int status);
        // npc:addListener('ON_TRIGGER', 'LOCKBOX_TRIGGER', xi.assault.onLockboxTrigger)
        void AddLockboxListener(IBattlefieldNpc npc);
        // DespawnMob(id, instance)
        void DespawnMob(int id, IInstanceRun instance);
        // player:addAssaultPoint(area, amount)
        void AddAssaultPoint(IBattlefieldPlayer player, int area, int amount);
        // player:getZoneID()
        int PlayerZoneId(IBattlefieldPlayer player);
        // player:messageSpecial(textId, nil, nil): a content with no releasePos (container.lua:141, 403)
        void MessageSpecialNil(IBattlefieldPlayer player, int textId);
        // player:getEventTarget(); null for nil
        IBattlefieldNpc EventTarget(IBattlefieldPlayer player);
        // player:messageText(player, textId, false)
        void MessageTextSelf(IBattlefieldPlayer player, int textId);
        // player:instanceEntry(npc, response)
        void InstanceEntry(IBattlefieldPlayer player, IBattlefieldNpc npc, int response);
        // xi.instance.onInstanceCreatedCallback(player, instance, entranceParams) (instance.lua:433), the table built
        // from the entrance: { instanceID, entryEvent, confirmEvent, memberEvent }
        void OnInstanceCreatedCallback(IBattlefieldPlayer player, IInstanceRun instance, AssaultEntrance entrance);
        // xi.assault.contents[assaultId].suggestedLevel: null when the content or the field is nil
        int? SuggestedLevel(int assaultId);
        // npc:getLocalVar(name), npc:setLocalVar(name, value)
        double NpcLocalVar(IBattlefieldNpc npc, string name);
        void SetNpcLocalVar(IBattlefieldNpc npc, string name, double value);
        // utils.selectFromLootGroups(player, groups): the itemId of each entry picked, in order (the script RNG)
        IReadOnlyList<int> SelectFromLootGroups(IBattlefieldPlayer player, IReadOnlyList<BattlefieldLootGroup> groups);
        // player:addItem({ id = item, appraisal = appraisal })
        void AddAppraisedItem(IBattlefieldPlayer player, int item, int appraisal);
        // member:messageName(textId, player, item)
        void MessageName(IBattlefieldPlayer member, int textId, IBattlefieldPlayer player, int item);
        // npc:entityAnimationPacket(xi.animationString[key])
        void EntityAnimationPacket(IBattlefieldNpc npc, string animationKey);
        // npc:setUntargetable(value)
        void SetUntargetable(IBattlefieldNpc npc, bool value);
        // npc:timer(ms, function(npcArg) npcArg:entityAnimationPacket(xi.animationString[key]) end)
        void TimerAnimation(IBattlefieldNpc npc, int ms, string animationKey);
        // npc:timer(ms, function(npcArg) npcArg:setStatus(status) end)
        void TimerStatus(IBattlefieldNpc npc, int ms, int status);
        // GetMobByID(id, instance); null for nil
        IBattlefieldMob Mob(int id, IInstanceRun instance);
        // mob:getMaster() ~= nil
        bool HasMaster(IBattlefieldMob mob);
        // math.randomInt(lower, upper): the script RNG's roll, in [lower, upper]
        int RandomInt(int lower, int upper);
        // npc:getInstance(), mob:getInstance(); null for nil
        IInstanceRun NpcInstance(IBattlefieldNpc npc);
        IInstanceRun MobInstance(IBattlefieldMob mob);
        // npc:messageText(speaker, textId)
        void MessageText(IBattlefieldNpc npc, IBattlefieldNpc speaker, int textId);
        // npc:independentAnimation(target, animationId, mode)
        void IndependentAnimation(IBattlefieldNpc npc, IBattlefieldNpc target, int animationId, int mode);
        // mob:isFacing(target)
        bool IsFacing(IBattlefieldMob mob, IBattlefieldMob target);
        // npc:timer(ms, function(npcArg) ... end) with one of the assault's timers (AssaultScript.Timers) as the body,
        // run later with that call's engine, npcArg and arg
        void Timer(IBattlefieldNpc npc, int ms, AssaultTimer timer, int arg = 0);
    }

    // a deferred body of an assault (npc:timer's function), declared once by the assault (AssaultScript.Timers), so the
    // bridge makes one C# function for an assault's timers per binding, not one per arming (LuaState keeps every
    // function it is given: ZoneHost.QuestCallbacks)
    public sealed class AssaultTimer
    {
        public AssaultTimer(string name, Action<IAssaultEngine, IBattlefieldNpc, int> body)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Body = body ?? throw new ArgumentNullException(nameof(body));
        }

        public string Name { get; }
        public Action<IAssaultEngine, IBattlefieldNpc, int> Body { get; }
    }

    // the assault engine over plain fields, for offline checks
    public sealed class AssaultEngineFake : IAssaultEngine
    {
        public readonly List<string> Calls = new List<string>();

        private void Rec(string member, params object[] args) =>
            Calls.Add($"{member}({string.Join(",", args.Select(Arg))})");

        private static string Arg(object a) => a switch
        {
            null => "nil",
            IBattlefieldNpc n => "npc" + n.Id.ToString(CultureInfo.InvariantCulture),
            IBattlefieldPlayer p => "player" + p.Id.ToString(CultureInfo.InvariantCulture),
            IInstanceRun r => "instance" + r.Id.ToString(CultureInfo.InvariantCulture),
            _ => Convert.ToString(a, CultureInfo.InvariantCulture),
        };

        // zones[zone].npc[key], by "<zone>/<key>"
        public readonly Dictionary<string, int> NpcIds = new Dictionary<string, int>();
        public int? ZoneNpcId(int zone, string key) => NpcIds.TryGetValue($"{zone}/{key}", out var v) ? v : null;

        // GetNPCByID: the NPCs by id (a missing one is nil)
        public readonly Dictionary<int, IBattlefieldNpc> Npcs = new Dictionary<int, IBattlefieldNpc>();
        public IBattlefieldNpc Npc(int id, IInstanceRun instance) => Npcs.TryGetValue(id, out var n) ? n : null;

        public void SetPos(IBattlefieldNpc npc, double x, double y, double z, int rot) =>
            Rec("SetPos", npc, x, y, z, rot);
        public void SetStatus(IBattlefieldNpc npc, int status) => Rec("SetStatus", npc, status);
        public void AddLockboxListener(IBattlefieldNpc npc) => Rec("AddLockboxListener", npc);
        public void DespawnMob(int id, IInstanceRun instance) => Rec("DespawnMob", id, instance);
        public void AddAssaultPoint(IBattlefieldPlayer player, int area, int amount) =>
            Rec("AddAssaultPoint", player, area, amount);

        // player:getZoneID(), by the player's id (a missing one is 0)
        public readonly Dictionary<int, int> PlayerZones = new Dictionary<int, int>();
        public int PlayerZoneId(IBattlefieldPlayer player) => PlayerZones.TryGetValue(player.Id, out var z) ? z : 0;
        public void MessageSpecialNil(IBattlefieldPlayer player, int textId) =>
            Rec("MessageSpecialNil", player, textId);

        public IBattlefieldNpc Target { get; set; }
        public IBattlefieldNpc EventTarget(IBattlefieldPlayer player) => Target;
        public void MessageTextSelf(IBattlefieldPlayer player, int textId) => Rec("MessageTextSelf", player, textId);
        public void InstanceEntry(IBattlefieldPlayer player, IBattlefieldNpc npc, int response) =>
            Rec("InstanceEntry", player, npc, response);

        public void OnInstanceCreatedCallback(IBattlefieldPlayer player, IInstanceRun instance,
                                              AssaultEntrance entrance) =>
            Rec("xi.instance.onInstanceCreatedCallback", player, instance,
                entrance == null ? "nil" : $"{entrance.MemberEvent.Csid}/{entrance.MemberEvent.Option}");

        // xi.assault.contents[id].suggestedLevel, by assault id (a missing one is nil)
        public readonly Dictionary<int, int> SuggestedLevels = new Dictionary<int, int>();
        public int? SuggestedLevel(int assaultId) => SuggestedLevels.TryGetValue(assaultId, out var v) ? v : null;

        // npc local vars, by "<npc id>/<name>"
        public readonly Dictionary<string, double> NpcVars = new Dictionary<string, double>();
        public double NpcLocalVar(IBattlefieldNpc npc, string name) =>
            NpcVars.TryGetValue($"{npc.Id}/{name}", out var v) ? v : 0;
        public void SetNpcLocalVar(IBattlefieldNpc npc, string name, double value)
        {
            Rec("SetNpcLocalVar", npc, name, value);
            NpcVars[$"{npc.Id}/{name}"] = value;
        }

        // utils.selectFromLootGroups: each group's roll (math.randomInt(1, the group's weight)) taken from Rolls
        // (1 when empty), the entry it lands on picked unless its itemId is 0, as the Lua does
        public readonly Queue<int> Rolls = new Queue<int>();
        public IReadOnlyList<int> SelectFromLootGroups(IBattlefieldPlayer player,
                                                       IReadOnlyList<BattlefieldLootGroup> groups)
        {
            var picked = new List<int>();
            foreach (var g in groups)
            {
                for (int i = 0; i < (g.Quantity ?? 1); i++)
                {
                    int roll = Rolls.Count > 0 ? Rolls.Dequeue() : 1, current = 0;
                    foreach (var e in g.Entries)
                    {
                        current += e.Weight;
                        if (current < roll) continue;
                        if (e.ItemId != 0) picked.Add(e.ItemId);
                        break;
                    }
                }
            }
            Rec("utils.selectFromLootGroups", player, string.Join("|", picked));
            return picked;
        }

        public void AddAppraisedItem(IBattlefieldPlayer player, int item, int appraisal) =>
            Rec("AddAppraisedItem", player, item, appraisal);
        public void MessageName(IBattlefieldPlayer member, int textId, IBattlefieldPlayer player, int item) =>
            Rec("MessageName", member, textId, player, item);
        public void EntityAnimationPacket(IBattlefieldNpc npc, string animationKey) =>
            Rec("EntityAnimationPacket", npc, animationKey);
        public void SetUntargetable(IBattlefieldNpc npc, bool value) => Rec("SetUntargetable", npc, value);
        public void TimerAnimation(IBattlefieldNpc npc, int ms, string animationKey) =>
            Rec("TimerAnimation", npc, ms, animationKey);
        public void TimerStatus(IBattlefieldNpc npc, int ms, int status) => Rec("TimerStatus", npc, ms, status);

        // the mobs of the run by id; the ids with a master; math.randomInt's rolls (Random, the lower bound when
        // empty, each call recorded); the instances of npcs and mobs (Instance when unset); the facing pairs
        public readonly Dictionary<int, IBattlefieldMob> Mobs = new Dictionary<int, IBattlefieldMob>();
        public IBattlefieldMob Mob(int id, IInstanceRun instance) => Mobs.TryGetValue(id, out var m) ? m : null;
        public readonly HashSet<int> Masters = new HashSet<int>();
        public bool HasMaster(IBattlefieldMob mob) => Masters.Contains(mob.Id);
        public readonly Queue<int> Random = new Queue<int>();
        public int RandomInt(int lower, int upper)
        {
            int roll = Random.Count > 0 ? Random.Dequeue() : lower;
            Rec("math.randomInt", lower, upper, roll);
            return roll;
        }
        public IInstanceRun Instance;
        public IInstanceRun NpcInstance(IBattlefieldNpc npc) => Instance;
        public IInstanceRun MobInstance(IBattlefieldMob mob) => Instance;
        public void MessageText(IBattlefieldNpc npc, IBattlefieldNpc speaker, int textId) =>
            Rec("MessageText", npc, speaker, textId);
        public void IndependentAnimation(IBattlefieldNpc npc, IBattlefieldNpc target, int animationId, int mode) =>
            Rec("IndependentAnimation", npc, target, animationId, mode);
        public readonly HashSet<(int, int)> Facing = new HashSet<(int, int)>();
        public bool IsFacing(IBattlefieldMob mob, IBattlefieldMob target) => Facing.Contains((mob.Id, target.Id));
        // the armed timers, in order (RunTimers runs them all, in that order)
        public readonly List<(IBattlefieldNpc Npc, int Ms, AssaultTimer Timer, int Arg)> Timers =
            new List<(IBattlefieldNpc, int, AssaultTimer, int)>();
        public void Timer(IBattlefieldNpc npc, int ms, AssaultTimer timer, int arg = 0)
        {
            Rec("Timer", npc, ms, timer.Name, arg);
            Timers.Add((npc, ms, timer, arg));
        }
        public void RunTimers()
        {
            foreach (var t in Timers.ToList()) t.Timer.Body(this, t.Npc, t.Arg);
        }
    }
}
