using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using XI.Quests.Authoring;

// mutant-speed-3 (wt/mutant-speed-3-sdd/design.md, section 1): data reach. A battlefield's data is an instance
// auto-property initializer (`public override BattlefieldData Data { get; } = new BattlefieldData { ... }`), which the
// compiler runs in the type's constructor, and every world constructs every container (ZoneHost.DiscoverContainers)
// and registers every battlefield (RegisterBattlefieldScripts): so a data mutant's switch is asked in every flow, and
// step 6's reach (MutantsReach.cs) replays every flow for it (B2: 88 of 88, B4: 91 of 91).
//
// The narrowed rule. A switch is deferred (Classify, at the process's start) when exactly one battlefield type T asks
// it in its constructor, and T built with the switch and without differs only in its data's deferred fields
// (DeferredFields: Loot, Groups, ArmouryCrates, Paths, EssentialMobs), whose reads at registration give the same
// results (the coverage labels, the validator, the mob keys the proxy resolves). In an unmutated flow's record the
// switch is then a constructor's ask (MutantSwitch.Ctor: a frame of T's constructor above the ask) and reaches the flow
// only when the flow used T: a closure of T ran other than the entry checks (EntryChecks: their framework defaults read
// no deferred field), or the flow's coverage part names T's key (an overridden hook, a group callback). Why a flow that
// did not use T cannot see the mutant: under the switch the world differs only in T's deferred data; registration
// reads it with the same results and copies it into T's own Lua proxy (loot, groups, armouryCrates, paths); after that
// it is read only by T's own code paths, each a closure of T (SetupBattlefield / OnBattlefieldInitialize: addGroups,
// paths; HandleAllMonstersDefeated: the crates; HandleOpenArmouryCrate / HandleLootRolls: the loot; T's group callbacks
// and overridden hooks). The premise is pinned by the selftest (SelfTestDataReach: the reads of the deferred members in
// BattlefieldFramework.cs and ZoneHost.BattlefieldScripts.cs lie in the reviewed methods, and no entry check's default
// names one), not only reviewed.
//
// Fix round (review 1, 2): the registration itself is checked at startup, not modelled. ProbeRegistration builds a
// world under each deferred switch and makes the switch whole when the register pass differs from the unmutated one
// (the bound battlefields, the refused containers) or the build throws. The comparison also makes it whole on a null
// where the proxy's build walks (NullSlots) and when it throws itself. The premise selftest also pins
// XI.QuestContent's readers, the proxy's fields named in XI.Zone and XI.Quests, and the Lua readers.
internal sealed class DataReach
{
    // the data fields whose every read after registration is one of the battlefield's own code paths
    internal static readonly string[] DeferredFields = { "Loot", "Groups", "ArmouryCrates", "Paths", "EssentialMobs" };

    // the closures of a battlefield that the zone's entry hooks run for every content of the zone (an orb's trade asks
    // each content's checkRequirements: xi.battlefield.getBattlefieldOptions), whose framework defaults read no deferred
    // field; an override reports `hook:<Name>` through BattlefieldFramework.Hook, which the coverage part holds
    internal static readonly HashSet<string> EntryChecks = new(StringComparer.Ordinal)
    {
        "checkRequirements", "entryRequirement", "checkSkipCutscene",
    };

    // deferred switch -> its battlefield's type and key
    public readonly Dictionary<int, (Type Type, string Key)> Deferred = new();
    // every switch some battlefield's constructor asked, with why it is not deferred (null: deferred)
    public readonly SortedDictionary<int, string> Asked = new();

    // the battlefield type whose constructor is running on this stack (a frame of a BattlefieldScript subclass's
    // instance constructor), or null. A frame the JIT inlined away can only make an ask an ordinary one
    internal static Type ConstructingBattlefield()
    {
        var st = new StackTrace(1, false);
        for (int i = 0; i < st.FrameCount; i++)
            if (st.GetFrame(i)?.GetMethod() is ConstructorInfo { IsStatic: false } c &&
                c.DeclaringType != typeof(BattlefieldScript) &&
                typeof(BattlefieldScript).IsAssignableFrom(c.DeclaringType))
                return c.DeclaringType;
        return null;
    }

    // the battlefield types of XI.QuestContent the zone constructs (DiscoverContainers: public, concrete, a
    // parameterless constructor), in name order
    internal static List<Type> BattlefieldTypes(Assembly qc) =>
        qc.GetTypes().Where(t => !t.IsAbstract && !t.ContainsGenericParameters &&
                                 typeof(BattlefieldScript).IsAssignableFrom(t) &&
                                 t.GetConstructor(Type.EmptyTypes) != null)
            .OrderBy(t => t.FullName, StringComparer.Ordinal).ToList();

    // the plan's switches each battlefield's constructor asks, then each one's verdict (see the type's text). sw: the
    // process's switch (Tracking off, no block running); built under switch n with sw.Now, back to none after
    internal static DataReach Classify(IEnumerable<Type> battlefields, IEnumerable<int> plan, MutantSwitch sw)
    {
        var known = plan.ToHashSet();
        var data = new DataReach();
        var byN = new Dictionary<int, List<Type>>();
        var unmutated = new Dictionary<Type, BattlefieldScript>();
        foreach (var t in battlefields)
        {
            var asked = new HashSet<int>();
            BattlefieldScript s;
            sw.Now = "0";
            sw.Block = asked;
            try
            {
                s = (BattlefieldScript)Activator.CreateInstance(t);
            }
            catch (Exception)
            {
                continue;
            }
            finally
            {
                sw.Block = null;
            }
            unmutated[t] = s;
            foreach (int n in asked.Where(known.Contains))
            {
                if (!byN.TryGetValue(n, out var types)) byN[n] = types = new List<Type>();
                types.Add(t);
            }
        }
        foreach (var (n, types) in byN.OrderBy(x => x.Key))
        {
            if (types.Count != 1)
            {
                data.Asked[n] = $"asked by {types.Count} battlefields' constructors";
                continue;
            }
            var t = types[0];
            string why;
            try
            {
                why = Compare(t, n, sw);
            }
            catch (Exception e)
            {
                // fix round (review 1): a comparison that throws on the mutated data (a null row the mob keys or the
                // validator walk) makes the switch whole, never a stop
                sw.Now = "0";
                why = $"the comparison threw ({(e.InnerException ?? e).GetType().Name})";
            }
            data.Asked[n] = why;
            if (why == null) data.Deferred[n] = (t, unmutated[t].Key);
        }
        return data;
    }

    // why switch n of T is not deferred (null: it is): T built twice, unmutated and under the switch, fresh
    internal static string Compare(Type t, int n, MutantSwitch sw)
    {
        BattlefieldScript s0, sn;
        sw.Now = "0";
        s0 = (BattlefieldScript)Activator.CreateInstance(t);
        sw.Now = n.ToString(CultureInfo.InvariantCulture);
        try
        {
            sn = (BattlefieldScript)Activator.CreateInstance(t);
        }
        catch (Exception e)
        {
            return $"its constructor throws under the switch ({(e.InnerException ?? e).GetType().Name})";
        }
        finally
        {
            sw.Now = "0";
        }
        return Differs(s0, sn);
    }

    // why two builds of one battlefield differ in more than their data's deferred fields (null: they do not)
    internal static string Differs(BattlefieldScript s0, BattlefieldScript sn)
    {
        var o0 = new List<string>();
        var on = new List<string>();
        string h0 = Kept(s0, o0), hn = Kept(sn, on);
        if (o0.Count > 0 || on.Count > 0)
            return "a field outside the deferred ones holds state the hash cannot see: " +
                   string.Join(", ", o0.Concat(on).Distinct().Take(3));
        if (h0 != hn) return "it changes more than the data's deferred fields";
        if (!s0.CoverageLabels().SequenceEqual(sn.CoverageLabels()))
            return "it changes the coverage labels (the gate's declared labels)";
        if (!BattlefieldScriptValidator.Validate(s0).SequenceEqual(BattlefieldScriptValidator.Validate(sn)))
            return "it changes what the validator says";
        if (BattlefieldScriptValidator.Validate(sn).Count > 0) return "the validator refuses it";
        if (!MobKeys(s0.Data).SetEquals(MobKeys(sn.Data))) return "it changes the mob keys the proxy resolves";
        // fix round (review 1): a null the unmutated data has not, where the proxy's build walks (a path's Points, a
        // crate, a group's mob or row, a loot group's entries): the build would throw and refuse the battlefield
        var nulls = NullSlots(sn.Data);
        nulls.ExceptWith(NullSlots(s0.Data));
        if (nulls.Count > 0)
            return "a null in its deferred data the unmutated data has not: " +
                   string.Join(", ", nulls.OrderBy(x => x, StringComparer.Ordinal).Take(3));
        return null;
    }

    // the reference-typed slots of a data's deferred fields that hold null (field paths, `[i]` for an element): the
    // objects of XI.Quests' types walked field by field, arrays and lists element by element; delegates, strings and
    // value types are leaves (a null nullable value is no null reference)
    internal static HashSet<string> NullSlots(BattlefieldData d)
    {
        var found = new HashSet<string>(StringComparer.Ordinal);
        if (d == null) return found;
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach (var f in Fields(d.GetType()).Where(f => DeferredFields.Contains(f.Name)))
            Walk(f.GetValue(d), f.FieldType, f.Name, 0);
        return found;

        void Walk(object o, Type declared, string path, int depth)
        {
            if (o == null)
            {
                if (!declared.IsValueType) found.Add(path);
                return;
            }
            var type = o.GetType();
            if (depth > 12 || type.IsPrimitive || type.IsEnum || o is string || o is Delegate || !seen.Add(o)) return;
            if (o is Array a)
            {
                var et = type.GetElementType();
                for (int i = 0; i < a.Length; i++) Walk(a.GetValue(i), et, $"{path}[{i}]", depth + 1);
                return;
            }
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var et = type.GetGenericArguments()[0];
                int i = 0;
                foreach (var e in (System.Collections.IEnumerable)o) Walk(e, et, $"{path}[{i++}]", depth + 1);
                return;
            }
            if (type.Namespace == null || !type.Namespace.StartsWith("XI.Quests", StringComparison.Ordinal)) return;
            foreach (var f in Fields(type)) Walk(f.GetValue(o), f.FieldType, $"{path}.{f.Name}", depth + 1);
        }
    }

    // fix round (review 1): the registration itself under each deferred switch. world(n) builds a world with switch n
    // (0: none) and returns what its register pass did (the bound battlefields, the refused containers); a switch
    // under which it differs from the unmutated world's (or the build throws) is whole: its battlefield was refused, or
    // handed to Lua, or another container changed with it, in every world, so the flows the narrowed reach would skip
    // are not as unmutated. Returns how many switches it made whole
    internal int ProbeRegistration(Func<int, string> world)
    {
        string unmutated = world(0);
        int made = 0;
        foreach (int n in Deferred.Keys.OrderBy(x => x).ToList())
        {
            string got;
            try
            {
                got = world(n);
            }
            catch (Exception e)
            {
                got = $"the world's build threw ({(e.InnerException ?? e).GetType().Name})";
            }
            if (got == unmutated) continue;
            Deferred.Remove(n);
            Asked[n] = "its battlefield does not register as unmutated under the switch: " + RegistrationDiff(unmutated, got);
            made++;
        }
        // R3 carry (mutant-speed-3 review): the loop's last build leaves a world made under a mutated switch live
        // until the first flow builds its own; build one more unmutated world so the mutant loop -- and any
        // fingerprint or static check taken before the first flow -- starts from an unmutated world, not the last
        // probe's. (world(0) also restores the switch to none, as every world() call's finally does.)
        world(0);
        return made;
    }

    // a registration's text: the bound battlefields' keys, then the refused containers, each sorted
    internal static string RegistrationText(IEnumerable<string> bound, IEnumerable<string> refused) =>
        "bound " + string.Join(",", bound.OrderBy(x => x, StringComparer.Ordinal)) + " | refused " +
        string.Join(",", refused.OrderBy(x => x, StringComparer.Ordinal));

    private static string RegistrationDiff(string a, string b)
    {
        if (!a.StartsWith("bound ", StringComparison.Ordinal) || !b.StartsWith("bound ", StringComparison.Ordinal))
            return b.Length > 160 ? b.Substring(0, 160) : b;
        static HashSet<string> Part(string t, int i) =>
            t.Split(" | ")[i].Split(' ', 2)[1].Split(',', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
        var lost = Part(a, 0).Except(Part(b, 0)).Take(3);
        var refused = Part(b, 1).Except(Part(a, 1)).Take(3);
        return $"no longer bound: {string.Join(" ", lost)}; newly refused: {string.Join(" ", refused)}";
    }

    // the hash of a battlefield's instance fields and its data's fields, its data's deferred fields aside; opaque gets
    // the leaves the hash cannot see
    internal static string Kept(BattlefieldScript s, List<string> opaque)
    {
        var data = s.Data;
        var h = new Program.ValueHasher { Opaque = opaque };
        foreach (var f in Fields(s.GetType()))
        {
            object v = f.GetValue(s);
            if (data != null && ReferenceEquals(v, data)) continue;
            h.Value(f.Name);
            h.Value(v);
        }
        if (data != null)
            foreach (var f in Fields(data.GetType()).Where(f => !DeferredFields.Contains(f.Name)))
            {
                h.Value(f.Name);
                h.Value(f.GetValue(data));
            }
        return h.Hash();
    }

    private static IEnumerable<FieldInfo> Fields(Type type)
    {
        for (var c = type; c != null && c != typeof(object); c = c.BaseType)
            foreach (var f in c.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic |
                                          BindingFlags.DeclaredOnly).OrderBy(f => f.Name, StringComparer.Ordinal))
                yield return f;
    }

    private static readonly MethodInfo MobRefs =
        typeof(XI.Zone.ZoneHost).GetMethod("BattlefieldMobRefs", BindingFlags.Static | BindingFlags.NonPublic) ??
        throw new InvalidOperationException("ZoneHost.BattlefieldMobRefs is gone (the data reach's mob keys)");

    // the mob keys the data names (ZoneHost.BattlefieldMobRefs: the groups' ids, the crates, the paths), which the
    // registration checks and the proxy resolves
    internal static HashSet<string> MobKeys(BattlefieldData d) =>
        ((IEnumerable<BattlefieldMobId>)MobRefs.Invoke(null, new object[] { d })).Select(m => m.Key)
        .ToHashSet(StringComparer.Ordinal);
}
