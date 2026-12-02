// XI.Quests -- quest rework C5 I1: an instance script's deferred callbacks, the C3 PR2 shape (BattlefieldCallback) for
// the instance kind. A Lua instance hands the engine a closure (the_black_coffin.lua's mob:timer(5000, function(m)
// ... end), which may close over the hook's instance); a C# instance declares the function once, in a static readonly
// field its Callbacks list names, and arms it from a hook on the entity's facet (mob.Timer(5000, unhide)), handing
// over the values the Lua closure keeps as captures (a number, an entity, the instance). The bridge gives the engine a
// Lua closure over the callback's C# function and those values through the entity's own timer binding, so the
// deadline, the order and the clearing on a despawn are the engine's, as for the Lua closure. When it fires the
// callback gets a call of its own (IInstanceContext: no player and no instance: q.Player and q.Instance are null; the
// entity is a.Entity, the instance a capture) with the engine's arguments and the captures, each a facet of that
// call. A mob (IBattlefieldMob.Timer) or an NPC (IInstanceNpc.Timer: quest rework C5 I2, Nyzul's entrance rune) arms
// one; a char's timer is refused (the live facet and the fake throw).
using System;

namespace XI.Quests.Authoring
{
    // the callback's body: q a call of the instance script, a the engine's arguments and the captured values
    public delegate void InstanceCallbackBody(IInstanceContext q, IBattlefieldCallbackArgs a);

    // one callback of an instance script: its name (unique in the script, [A-Za-z][A-Za-z0-9_]*: its coverage label
    // callback:<name>, the logs) and its body. It returns nothing: the engine reads nothing back from a timer
    public sealed class InstanceCallback
    {
        public InstanceCallback(string name, InstanceCallbackBody run)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Run = run ?? throw new ArgumentNullException(nameof(run));
        }

        public string Name { get; }
        public InstanceCallbackBody Run { get; }

        // the coverage label (InstanceScript.CoverageLabels): reached when it fires
        public string Label => BattlefieldCallback.LabelPrefix + Name;

        public override string ToString() => Name;

        // an arming's checks, the bridge's and the fake's alike: a callback of the script's Callbacks (one of another
        // script's would fire with this one's context), a delay of 0 ms or more, and captures the body can read back
        public static void CheckArming(InstanceScript script, InstanceCallback callback, int ms, object[] captures)
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            if (script == null)
                throw new InvalidOperationException($"callback {callback.Name}: no instance script to arm it");
            bool own = false;
            foreach (var c in script.Callbacks)
                if (ReferenceEquals(c, callback)) own = true;
            if (!own) throw new InvalidOperationException($"callback {callback.Name} is not {script.Key}'s");
            if (ms < 0) throw new ArgumentOutOfRangeException(nameof(ms), ms, "a timer's delay is 0 ms or more");
            foreach (var c in captures ?? Array.Empty<object>())
                if (!BattlefieldCallback.IsCapturable(c))
                    throw new ArgumentException($"callback {callback.Name}: a {c.GetType().Name} cannot be captured",
                                                nameof(captures));
        }
    }
}
