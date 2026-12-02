using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using XI.Persistence;

// mutant-speed-2 (option 3 step 6, MutantsReach.cs): the coverage parts joined, the flows' records and the selection's
// plan (a flow skipped only where its record lacks the switch; a selection whose unmutated block left state between
// flows, or asked the switch outside its flows, replayed whole; no record, a stop), the checks of a reduced block's
// replayed flows, the REACH line, and the canary by clock
internal static partial class Program
{
    private static void SelfTestMutantsReach()
    {
        // two flows one after the other, against their parts joined in order: the same coverage, the last declared
        var seq = new Coverage();
        var parts = new List<CoverageDelta>();
        void Flow(Action<Coverage> act)
        {
            var mine = new Coverage();
            act(mine);
            act(seq);
            parts.Add(CoverageDelta.Take(mine));
        }
        Flow(c =>
        {
            c.Add("k", "1/A/onTrigger", "f1");
            c.Ran.Add("f1");
            c.Declared["k"] = new List<string> { "1/A/onTrigger", "1/B/onTrigger" };
        });
        Flow(c =>
        {
            c.Add("k", "1/A/onTrigger", "f2");
            c.Add("k", "1/B/onTrigger", "f2");
            c.Add("k", "1/B/onTrigger", null);
            c.Ran.Add("f2");
            c.Declared["k"] = new List<string> { "1/B/onTrigger" };
            c.NoHandlers.Add("m");
        });
        var joined = new Coverage();
        foreach (var p in parts) p.ApplyTo(joined);
        Check("  reach: the flows' coverage parts joined in order are the coverage the flows add one after another " +
              "(runs summed, traces joined, the last declared labels kept)",
              CoverageDelta.Take(seq).Text() + "|1/B/onTrigger|4",
              CoverageDelta.Take(joined).Text() + "|" + string.Join(",", joined.Declared["k"]) + "|" +
              joined.Calls["k"].Values.Sum(c => c.Count));

        CoverageDelta P(string flow, string label = null)
        {
            var c = new Coverage();
            c.Ran.Add(flow);
            if (label != null) c.Add("k", label, flow);
            return CoverageDelta.Take(c);
        }
        var fr = new FlowReach();
        var first = new[]
        {
            fr.Record("a", new[] { 2, 1 }, P("a")), fr.Record("b", new[] { 2 }, P("b", "1/A/onTrigger")),
            fr.Record("c", Array.Empty<int>(), P("c")), fr.Record("a", new[] { 1, 2 }, P("a")),
        };
        string Differs(string why) =>
            why == null ? "same" : why.Contains("asked the switches") ? "switches"
            : why.Contains("coverage") ? "coverage" : why;
        Check("  reach: a flow's first unmutated run is its record; a later one with the same switches and coverage " +
              "is the same, other switches or another coverage part differ",
              "same,same,same,same|switches|coverage",
              string.Join(",", first.Select(Differs)) + "|" + Differs(fr.Record("a", new[] { 1 }, P("a"))) + "|" +
              Differs(fr.Record("b", new[] { 2 }, P("b", "1/B/onTrigger"))));

        fr.RecordSelection("s", new[] { "a", "b", "c" }, null, Array.Empty<int>());
        fr.RecordSelection("u", new[] { "a", "b" }, "b failed unmutated", Array.Empty<int>());
        fr.RecordSelection("o", new[] { "a", "c" }, null, new[] { 1 });
        fr.RecordSelection("d", new[] { "a", "c" }, null, Array.Empty<int>());
        fr.RecordSelection("d", new[] { "c", "a" }, null, Array.Empty<int>());
        fr.RecordSelection("z", new[] { "a", "zz" }, null, Array.Empty<int>());
        fr.RecordSelection("w", new[] { "a", "b" }, null, Array.Empty<int>());
        fr.RecordSelection("w", new[] { "a", "b" }, "a failed unmutated", Array.Empty<int>());
        // a, b, c: each latest unmutated run started and ended in state F; e: in E (before a memo was made); f
        // changed the state (or failed)
        foreach (var x in new[] { "a", "b", "c" }) fr.Clean(x, "F");
        fr.Record("e", new[] { 2 }, P("e"));
        fr.Record("f", new[] { 2 }, P("f"));
        fr.Clean("e", "E");
        fr.Clean("f", null);
        fr.RecordSelection("se", new[] { "a", "e" }, null, Array.Empty<int>());
        fr.RecordSelection("sf", new[] { "f", "a" }, null, Array.Empty<int>());
        string Plan(string sel, int n, string now = "F")
        {
            string why = fr.Plan(sel, n, now, out var skipped, out _, out bool stop);
            return stop ? "STOP" : why != null ? "whole" : "skip " + string.Join(" ", skipped);
        }
        Check("  reach: a mutant's block skips the selection's flows whose records lack its switch (none: it runs " +
              "only the coverage gate); a selection whose unmutated block failed, asked the switch outside its " +
              "flows, replayed other flows, has a flow with no record, or a flow whose latest unmutated run did not " +
              "start and end in the state the mutants start in (it changed the state, or ran before a memo was " +
              "made) is replayed whole; one with no unmutated block stops",
              "skip b c|skip c|skip a b c|whole|whole|skip c|whole|whole|whole|whole|whole|whole|STOP",
              string.Join("|", Plan("s", 1), Plan("s", 2), Plan("s", 3), Plan("u", 1), Plan("o", 1), Plan("o", 2),
                          Plan("d", 2), Plan("z", 1), Plan("w", 1), Plan("se", 1), Plan("sf", 1), Plan("s", 1, "E"),
                          Plan("x", 1)));
        fr.Clean("e", "F");
        Check("  reach: ... a later unmutated run of e in F (after the memo) makes its selection reducible", "skip e",
              Plan("se", 1));

        string Run(int n, bool passed, params int[] reached) =>
            FlowReach.CheckRun("M1", "a", n, passed, reached) is { } why
                ? why.Contains("process-lifetime cache") ? "STOP hidden"
                : why.Contains("failed without asking") ? "STOP start" : why
                : "ok";
        Check("  reach: a replayed flow of a reduced block that passes must ask the switch (else a cache hides it), " +
              "one that fails must have asked it (else it did not start as unmutated)",
              "ok|STOP hidden|ok|STOP start",
              string.Join("|", Run(1, true, 1, 2), Run(1, true, 2), Run(1, false, 1), Run(1, false)));

        var flows = new[] { "a", "b", "c", "d" };
        var skip = new HashSet<string> { "b", "c" };
        Check("  reach: the state is fingerprinted after a replayed flow that a skipped one follows (not after the " +
              "last: the block's fingerprint)", "True,False,True,False",
              $"{FlowReach.GapAfter(flows, skip, 0)},{FlowReach.GapAfter(flows, skip, 3)}," +
              $"{FlowReach.GapAfter(flows, new HashSet<string> { "d" }, 2)},{FlowReach.GapAfter(flows, skip, 2)}");
        Check("  reach: the REACH line says what ran, or why all of it",
              "REACH M1 ran 2 of 4 flows; skipped: b,c|REACH M1 ran 4 of 4 flows; skipped none|REACH M1 full: x",
              FlowReach.Line("M1", flows, skip.OrderBy(x => x).ToList(), null) + "|" +
              FlowReach.Line("M1", flows, new List<string>(), null) + "|" + FlowReach.Line("M1", flows, null, "x"));

        // the canary by clock (count off): before a new mutant's first block once 30 minutes passed since the last
        // canary, counted from the first mutant; by count off and clock off: only at QUIT
        double now = 0;
        var byClock = new MutantLoop(0, new[] { 1, 2, 3, 4 }, 30, () => now);
        var said = new List<string>();
        void Step(string tag, int n, double at)
        {
            now = at;
            if (byClock.Begin(n))
            {
                said.Add("canary before " + tag);
                byClock.CanaryRan();
            }
            byClock.End(tag, n, false);
        }
        Step("BASE", 0, 0);
        Step("M1", 1, 100);
        Step("M2", 2, 1000);
        Step("M2/scope", 2, 2500);
        Step("M3", 3, 2600);
        Step("M4", 4, 3000);
        var never = new MutantLoop(0, new[] { 1, 2 });
        bool any = never.Begin(1);
        never.End("M1", 1, false);
        any |= never.Begin(2);
        Check("  reach: the canary by clock (30 min since the last, or the first mutant), only before a new mutant's " +
              "first block; count and clock off: none but at QUIT", "canary before M3|False,True",
              string.Join("|", said) + $"|{any},{never.CanaryAtQuit}");

        SelfTestReachTripwires();
    }

    // fix round I1: the leaves the static fingerprint cannot see into, the tripwire's and the warning's texts, today's
    // XI.QuestContent statics (none such: a new one fails here first), the wide statics, the charid tables summed
    private sealed class Holder
    {
        public int N = 1;
        public Lazy<int> L = new(() => 1);
    }

    private sealed class Stateless
    {
    }

    // re-review R1: the two shapes the field enumeration used to miss, a static auto-property and a static of a
    // generic type (and the compiler's lambda cache of a generic type, which stays out)
    private static class ReachShapes
    {
        public static class AutoProp
        {
            public static Dictionary<int, int> Placed { get; } = new();
            public static Lazy<int> Memo { get; } = new(() => 1);
            public static int Plain;
        }

        public static class Gen<T>
        {
            public static int Count;
            public const int Fixed = 1;
            public static Func<int> Lambda() => () => 1;
        }

        public sealed class GenInstance<T>
        {
            public int N;
        }
    }

    private static IEnumerable<Type> Nested(Type t) =>
        t.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic).SelectMany(n => Nested(n).Prepend(n));

    private static void SelfTestReachTripwires()
    {
        List<string> Unseen(object o)
        {
            var h = new ValueHasher { Opaque = new List<string>() };
            h.Value(o);
            return h.Opaque;
        }
        string Hash(object o, bool collect)
        {
            var h = new ValueHasher { Opaque = collect ? new List<string>() : null };
            h.Value(o);
            return h.Hash();
        }
        int captured = 3;
        Func<int> closure = () => captured;
        Func<int> plain = () => 1;
        var leaves = new (string What, object Value, bool Unseen)[]
        {
            ("Lazy", new Lazy<int>(() => 1), true), ("Random", new Random(1), true),
            ("StringBuilder", new StringBuilder("x"), true), ("a closure", closure, true),
            ("a database", new LoggingDatabase(), true),
            ("a list of Lazy", new List<object> { new Lazy<int>(() => 2) }, true),
            ("an XI object's Lazy field", new Holder(), true), ("a static lambda", plain, false),
            ("Regex", new Regex("a"), false), ("CultureInfo", CultureInfo.InvariantCulture, false),
            ("Encoding", Encoding.UTF8, false), ("StringComparer", StringComparer.Ordinal, false),
            ("a stateless object", new object(), false),
            ("Dictionary", new Dictionary<string, int> { ["a"] = 1 }, false),
            ("an XI object of fields", new Stateless(), false), ("a Type", typeof(int), false),
        };
        Check("  reach tripwire: the hasher names the leaves it hashes by type only (a Lazy, a Random, a " +
              "StringBuilder, a closure, a database, also inside a collection or an XI object); not a static lambda, " +
              "a regex, a culture, an encoding, a comparer, a stateless object, a collection, a type",
              string.Join(",", leaves.Select(l => $"{l.What}:{l.Unseen}")),
              string.Join(",", leaves.Select(l => $"{l.What}:{Unseen(l.Value).Count > 0}")));
        Check("  reach tripwire: collecting the unseen leaves does not change the hash", "True,True",
              $"{Hash(new Holder(), true) == Hash(new Holder(), false)},{Hash(closure, true) == Hash(closure, false)}");

        var opaque = new Dictionary<string, List<string>>(StringComparer.Ordinal)
        {
            ["XI.QuestContent.A.Cache"] = new() { "System.Lazy`1[[System.Int32]]" },
        };
        string stop = TripwireText(opaque), wideStop = WideTripwireText(opaque);
        Check("  reach tripwire: the STOP names each XI.QuestContent static and its leaf, and says what to do; so does " +
              "the STOP for a wide static not reviewed (re-review R2: no longer a WARNING), naming the review list",
              "True,True,True,True,True",
              $"{stop.StartsWith("reach tripwire: 1 ", StringComparison.Ordinal)}," +
              $"{stop.Contains("XI.QuestContent.A.Cache (System.Lazy")},{stop.Contains("without --reach")}," +
              $"{wideStop.StartsWith(TripwireHead, StringComparison.Ordinal) && wideStop.Contains("A.Cache")}," +
              $"{wideStop.Contains("WideUnseenReviewed")}");
        var reviewedKey = WideUnseenReviewed.Keys.First();
        var oneOpaque = new Dictionary<string, List<string>>(StringComparer.Ordinal) { ["X.Y.z_"] = new() { "R" } };
        var reviewedOnly = new Dictionary<string, List<string>>(StringComparer.Ordinal) { [reviewedKey] = new() { "R" } };
        var empty = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        Check("  reach tripwire (re-review R2): a wide leaf the hash cannot see stops unless reviewed; a XI.QuestContent " +
              "one always", "False,True,True,True",
              $"{ReachStop(empty, reviewedOnly) != null},{ReachStop(empty, oneOpaque)?.Contains("X.Y.z_") == true}," +
              $"{ReachStop(opaque, empty)?.Contains("XI.QuestContent.A.Cache") == true}," +
              $"{ReachStop(opaque, reviewedOnly)?.Contains("XI.QuestContent static") == true}");

        // re-review R1: a static auto-property is enumerated (its backing field) under reach, hashed by its contents
        // (a write is seen) and walked by the tripwire (a Lazy one is named); a generic type's static is caught
        string Names(IEnumerable<FieldInfo> fs) => string.Join(",", fs.Select(f => f.Name).OrderBy(n => n,
                                                                                      StringComparer.Ordinal));
        var autoType = typeof(ReachShapes.AutoProp);
        var placedField = HashedStatics(autoType, true).Single(f => f.Name.Contains("Placed"));
        var memoField = HashedStatics(autoType, true).Single(f => f.Name.Contains("Memo"));
        string before = Hash(placedField.GetValue(null), false);
        ReachShapes.AutoProp.Placed[1] = 2;
        string after = Hash(placedField.GetValue(null), false);
        ReachShapes.AutoProp.Placed.Clear();
        Check("  reach (re-review R1): a static auto-property's backing field is listed under reach (not without: " +
              "the default list as it was), a write into it changes its hash, and a Lazy one is named by the tripwire",
              "<Memo>k__BackingField,<Placed>k__BackingField,Plain|Plain|True|True",
              $"{Names(HashedStatics(autoType, true))}|{Names(HashedStatics(autoType, false))}|{before != after}|" +
              $"{Unseen(memoField.GetValue(null)).Count > 0}");
        var shapes = Nested(typeof(ReachShapes)).ToList();
        var generic = GenericStatics(shapes);
        string genText = GenericTripwireText(generic, true);
        Check("  reach (re-review R1): a static field of an open generic type is caught (the compiler's lambda cache " +
              "of a generic type, a constant and an instance field are not), and the tripwire's STOP names it",
              $"{typeof(ReachShapes.Gen<>).FullName}.Count|True|True",
              $"{string.Join(",", generic)}|{shapes.Any(t => t.Name.StartsWith('<') && t.ContainsGenericParameters)}|" +
              $"{genText.StartsWith(TripwireHead, StringComparison.Ordinal) && genText.Contains("Gen`1.Count")}");
        // second re-review I1: a file-local type (`file class`, named `<File>F<hex>__Name`) is source code, so its
        // statics are listed and an open generic one's caught; the compiler's `<>c` stays out
        var fileLocal = typeof(ReachFileLocalHolder);
        var fileLocalGen = typeof(ReachFileLocalGeneric<>);
        Check("  reach (second re-review I1): a file-local type's statics are listed and an open generic file-local " +
              "type's static is caught; the compiler's types stay out",
              "True|True|Count|True|False",
              $"{fileLocal.Name.StartsWith('<')}|{ListedType(fileLocal)}|{Names(HashedStatics(fileLocal, true))}|" +
              $"{GenericStatics(new[] { fileLocalGen }).Count(g => g.EndsWith(".N", StringComparison.Ordinal)) == 1}|" +
              $"{shapes.Where(t => t.Name.StartsWith("<>", StringComparison.Ordinal)).Any(ListedType)}");
        var wideGeneric = GenericStatics(WideAssemblies().SelectMany(a => a.GetTypes()));
        Check("  reach (re-review R1): today's content: no XI.QuestContent generic type declares a static; the wide " +
              "ones are exactly the reviewed (WideGenericReviewed)",
              "|" + string.Join(",", WideGenericReviewed.Keys.OrderBy(k => k, StringComparer.Ordinal)),
              string.Join(",", GenericStatics(typeof(XI.QuestContent.Zone).Assembly.GetTypes())) + "|" +
              string.Join(",", wideGeneric));

        // today's content: no XI.QuestContent static the fingerprint cannot see into (the premise reach rests on,
        // checked at startup by every reach run; a new Lazy, Random or closure static fails here first)
        var qcOpaque = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var wide = WideStatics();
        var wideOpaque = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        StaticFingerprint(out var parts, qcOpaque, wide, wideOpaque);
        Check("  reach tripwire: no XI.QuestContent static of today's content holds a leaf the fingerprint hashes by " +
              "type only", "",
              string.Join("; ", qcOpaque.Select(k => $"{k.Key} ({string.Join(", ", k.Value)})")));

        Check("  reach: the wide statics the fingerprint hashes by type only are exactly the reviewed ones (a new " +
              "one fails here and stops every reach run's startup until reviewed)",
              string.Join(",", WideUnseenReviewed.Keys.OrderBy(k => k, StringComparer.Ordinal)),
              string.Join(",", wideOpaque.Keys.OrderBy(k => k, StringComparer.Ordinal)));

        var assemblies = wide.Select(f => f.DeclaringType.Assembly.GetName().Name).Distinct().ToHashSet();
        var tx = typeof(MySqlDatabase).GetField("tx_", BindingFlags.Static | BindingFlags.NonPublic);
        Check("  reach: the wide statics cover XI.Zone, XI.Quests, XI.Script, XI.Common and XI.Persistence; not " +
              "XI.QuestContent, the harness, a [ThreadStatic] field, a named static, a WideAside one; each in the " +
              "fingerprint's parts", "True,True,True,True,True,False,False,False,False,False,True",
              string.Join(",", assemblies.Contains("XI.Zone"), assemblies.Contains("XI.Quests"),
                          assemblies.Contains("XI.Script"), assemblies.Contains("XI.Common"),
                          assemblies.Contains("XI.Persistence"), assemblies.Contains("XI.QuestContent"),
                          assemblies.Any(a => a.StartsWith("XI.Verify", StringComparison.Ordinal)),
                          tx != null && wide.Contains(tx),
                          wide.Any(f => f.DeclaringType == typeof(XI.Zone.GameOkPackets) && f.Name == "AttrOverride"),
                          wide.Any(f => WideAside.ContainsKey($"{f.DeclaringType.FullName}.{f.Name}")),
                          wide.All(f => parts.ContainsKey($"{f.DeclaringType.FullName}.{f.Name}"))));
        var frameworkCore = typeof(XI.Quests.Authoring.BattlefieldScript)
            .GetField("<FrameworkCore>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic);
        Check("  reach (re-review R1): the wide statics include a static auto-property (BattlefieldScript.FrameworkCore)",
              "True", $"{frameworkCore != null && wide.Contains(frameworkCore)}");

        // re-review R6: the mutants mode's startup and static fingerprint without a reach plan are as they were (no
        // wide statics, no walk, the default field list); with one, today's tree passes the startup's tripwire
        var (noWide, noStop) = ReachStartup(false);
        string plainStatic = PlanStatic(null, out var plainParts), direct = StaticFingerprint(out var directParts);
        var (reachWide, reachStop) = ReachStartup(true);
        string reachStatic;
        try { reachStatic = PlanStatic(reachWide, out _); }
        catch (Exception e) { reachStatic = "STOP " + e.Message; }
        Check("  reach (re-review R6): without a reach plan the startup makes no wide list and walks nothing, and the " +
              "static fingerprint is StaticFingerprint's (the same fields, no wide one); with one, today's tree passes " +
              "the startup's tripwire and a fingerprint",
              "True,True,True,True,True,True",
              string.Join(",", noWide == null && noStop == null, plainStatic == direct,
                          plainParts.Keys.SequenceEqual(directParts.Keys),
                          !plainParts.Keys.Any(k => reachWide.Any(f => $"{f.DeclaringType.FullName}.{f.Name}" == k)),
                          reachStop == null ? true : (object)reachStop,
                          reachStatic.StartsWith("STOP ", StringComparison.Ordinal) ? reachStatic : (object)true));

        Check("  reach: a reach plan's CHECKSUM TABLE sums the charid tables too (rows of ids no flow locks); " +
              "without reach only the others", "a,b,char_vars,chars|a,b",
              string.Join(",", SummedTables(new List<string> { "b", "a" }, new List<string> { "chars", "char_vars" },
                                            true)) + "|" +
              string.Join(",", SummedTables(new List<string> { "a", "b" }, new List<string> { "chars" }, false)));
    }
}

// second re-review I1: a file-local static holder and an open generic one, for the reach selftest's type filter
file static class ReachFileLocalHolder
{
    public static int Count;
}

file static class ReachFileLocalGeneric<T>
{
    public static int N;
}
