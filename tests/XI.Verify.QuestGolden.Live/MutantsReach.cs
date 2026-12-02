using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

// mutant-speed-2 (option 3 step 6, docs/superpowers/specs/2026-11-10-golden-mutant-process-design.md section 1.5): a
// mutant's replay runs only the flows whose unmutated run asked its switch. A plan with "reach": true makes every
// unmutated block (the base, a warm-up) replay a flow at a time and record, per flow, the switches it asked (its own
// set), its part of the handler coverage and whether it left the fingerprinted state as it found it; and per
// selection, the switches asked outside its flows (the block's setup, the coverage gate). A canary replays flows the
// same way and compares each with its record. A mutant's block sent as `RUN <tag> <switch> <selector> reach` then
// skips each flow of the selection whose record lacks the switch.
//
// Why a skipped flow cannot observe the mutant. The schema build's only difference between switch n and switch none is
// the value of the switch n test (the projection proof), and a flow's replay is a function of its start state (every
// clock and RNG pinned per world, the same process). A flow started in the state its unmutated run started in runs as
// that run did up to its first test of switch n; one whose unmutated run never tested it runs exactly as that run, and
// passes. The start state: per world, everything is new (Harness.NewWorld); across flows, the chars' rows are cleaned
// before and after each flow, the world tables are restored, the coverage is written and never read before the gate
// (the skipped flow's part is its record's), and the C# module list, made per flow here (it is made under the switch).
// What is left is the fingerprinted state (the statics, every table, the locked ids' rows: below). So a selection is
// reduced only when every flow passed in its unmutated block, the switch was not asked outside its flows, and each of
// its flows' latest unmutated run started and ended in the state every mutant's block starts in (the fingerprint after
// the last unmutated block; a memo made on first use changes it once, in the first block); in the mutant's block each
// replayed flow that a skipped one follows must leave the fingerprint as the block found it, every replayed flow that
// passed must still ask the switch, and one that failed must have asked it. Then, flow by flow in the selection's
// order, every flow runs as it would in the whole replay (by induction on the order): the skipped ones as unmutated and
// passing, the replayed ones as here. The first failure, and so the verdict and its line, are the whole replay's; when
// none fails, the coverage gate gets the parts of every flow in the selection's order: the input the whole replay gives
// it.
//
// The same flow's record must be the same in every unmutated block (its switches and its coverage part); a difference
// in the base stops the run (a flow's path would depend on what ran before it), in a canary it fails the canary.
//
// What the fingerprint must see, and how a reach plan makes that checked rather than reviewed (fix round I1). Nothing
// at run time replays a skipped flow under the mutant, so a mutant's effect that reaches a later skipped flow through
// state the fingerprint misses is a false survivor no check catches. So a reach plan:
//   - checksums the charid tables whole too (CHECKSUM TABLE), not only the locked ids' row count: a row a flow writes
//     for an id the union does not lock is seen (the locked ids' rows are 0 at every point compared: Cleanup);
//   - fingerprints the statics of every other XI assembly the harness references (WideStatics: XI.Zone, XI.Quests,
//     XI.Script, XI.Common, ...), not only the named ones; static auto-properties' backing fields included, in
//     XI.QuestContent too (re-review R1);
//   - at startup walks every static's graph once (ReachTripwire): a XI.QuestContent static holding a leaf the hash can
//     only take by its type (a Lazy, a Random, a StringBuilder, a closure's captures, a database: ValueHasher.Opaque)
//     STOPs the run before READY, and so does one met at any later fingerprint; so does such a leaf in a wide static
//     not reviewed (WideUnseenReviewed; re-review R2: a STOP, at startup and at every fingerprint), and a static field
//     of an open generic type (its closed instantiations' statics are never listed: re-review R1; wide ones reviewed
//     in WideGenericReviewed);
//   - its canary also runs the coverage gate and the party check over the canary selection's recorded parts (the
//     plan's canary selection: in a multi-scope run, the first scope's selection only, as the merged canary was).
// Left open, and said in the module's text: process state outside every static and table (a thread, a native
// library's own state), the database's state outside CHECKSUM TABLE (AUTO_INCREMENT counters: a mutant's extra row,
// deleted by Cleanup, still shifts the next id a skipped flow would get; server and session variables), and statics
// of assemblies the harness does not reference. No flow is known to depend on an id's value.

// one flow's part of a run's coverage (Program.Replay writes coverage_, and nothing reads it before the gate): the keys
// whose declared labels it set (each its last value), its handler runs, the flows and the keys with no handlers
internal sealed class CoverageDelta
{
    public readonly Coverage Part = new();

    // a copy of the coverage as it is now
    public static CoverageDelta Take(Coverage c)
    {
        var d = new CoverageDelta();
        Apply(c, d.Part);
        return d;
    }

    // added to the run's coverage as Program.Replay adds it: declared labels set (the last one stays), runs counted,
    // traces, flows and no-handler keys joined
    public void ApplyTo(Coverage acc) => Apply(Part, acc);

    private static void Apply(Coverage from, Coverage to)
    {
        foreach (var (key, labels) in from.Declared) to.Declared[key] = labels.ToList();
        foreach (var (key, byLabel) in from.Calls)
        {
            if (!to.Calls.TryGetValue(key, out var mine))
                to.Calls[key] = mine = new Dictionary<string, LabelCalls>(StringComparer.Ordinal);
            foreach (var (label, c) in byLabel)
            {
                if (!mine.TryGetValue(label, out var m)) mine[label] = m = new LabelCalls();
                m.Count += c.Count;
                m.Traces.UnionWith(c.Traces);
            }
        }
        to.Ran.UnionWith(from.Ran);
        to.NoHandlers.UnionWith(from.NoHandlers);
    }

    // the part as one text, to compare two runs of a flow
    public string Text()
    {
        var sb = new StringBuilder();
        foreach (var k in Part.Declared.Keys.OrderBy(k => k, StringComparer.Ordinal))
            sb.Append("d ").Append(k).Append(':').Append(string.Join(",", Part.Declared[k])).Append('\n');
        foreach (var k in Part.Calls.Keys.OrderBy(k => k, StringComparer.Ordinal))
            foreach (var l in Part.Calls[k].Keys.OrderBy(l => l, StringComparer.Ordinal))
                sb.Append("c ").Append(k).Append(' ').Append(l).Append(' ').Append(Part.Calls[k][l].Count).Append(' ')
                    .Append(string.Join(",", Part.Calls[k][l].Traces)).Append('\n');
        foreach (var r in Part.Ran) sb.Append("r ").Append(r).Append('\n');
        foreach (var k in Part.NoHandlers) sb.Append("n ").Append(k).Append('\n');
        return sb.ToString();
    }
}

// mutant-speed-3 (data reach, MutantsDataReach.cs): what one flow's run asked. Asked: the switches it asked (an
// unmutated run: but the data candidates its battlefields' constructors asked); Ctor: those, each with the battlefield
// type whose constructor asked it (typeof(object): two types); Used: the C# battlefields whose closures ran in it (the
// entry checks aside: DataReach.EntryChecks)
internal sealed class FlowAsks
{
    public readonly HashSet<int> Asked = new();
    public readonly Dictionary<int, Type> Ctor = new();
    public readonly HashSet<string> Used = new(StringComparer.Ordinal);

    public static FlowAsks Of(IEnumerable<int> asked)
    {
        var a = new FlowAsks();
        a.Asked.UnionWith(asked);
        return a;
    }

    // every switch it asked, a constructor's or not
    public IEnumerable<int> All => Asked.Concat(Ctor.Keys);

    // the record's text: the switches, the constructors' (n@Type) and the battlefields used
    public string Text() =>
        FlowReach.ReachText(Asked) +
        (Ctor.Count == 0 ? "" : " | ctor " + string.Join(" ", Ctor.OrderBy(c => c.Key)
            .Select(c => $"{c.Key.ToString(CultureInfo.InvariantCulture)}@{c.Value.FullName}"))) +
        (Used.Count == 0 ? "" : " | used " + string.Join(" ", Used.OrderBy(u => u, StringComparer.Ordinal)));
}

// the unmutated records of a reach plan and the decisions made from them (pure, pinned by the selftest)
internal sealed class FlowReach
{
    private sealed record FlowRun(string Reach, string Delta, CoverageDelta Part, HashSet<int> Set, FlowAsks Asks);

    // mutant-speed-3: the deferred data mutants (DataReach): switch -> its battlefield's type and key (none: every
    // switch by its asks alone, as before)
    public Dictionary<int, (Type Type, string Key)> Deferred = new();

    // whether the flow's record reaches switch n: an ordinary ask; or a constructor's ask that is no deferred
    // mutant's, or is one whose battlefield the flow used (a closure of it ran, or its coverage part names its key)
    private bool Reaches(FlowRun r, int n)
    {
        if (r.Set.Contains(n)) return true;
        if (!r.Asks.Ctor.TryGetValue(n, out var t)) return false;
        if (!Deferred.TryGetValue(n, out var d) || d.Type != t) return true;
        return r.Asks.Used.Contains(d.Key) || r.Part.Part.Calls.ContainsKey(d.Key);
    }

    private sealed class Sel
    {
        public List<string> Flows;
        public string Unclean;
        public readonly HashSet<int> Outside = new();
    }

    private readonly Dictionary<string, FlowRun> flows_ = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Sel> sels_ = new(StringComparer.Ordinal);
    // per flow, its latest unmutated run's: the fingerprint it started and ended in (null: it changed it, or failed)
    private readonly Dictionary<string, string> cleanAt_ = new(StringComparer.Ordinal);

    public static string ReachText(IEnumerable<int> reached) =>
        string.Join(" ", reached.OrderBy(x => x).Select(x => x.ToString(CultureInfo.InvariantCulture)));

    // an unmutated run of a flow: the first is its record; a later one must be the same (null), else how it differs
    public string Record(string flow, ICollection<int> reached, CoverageDelta part) =>
        Record(flow, FlowAsks.Of(reached), part);

    // mutant-speed-3: the same with the constructors' asks and the battlefields used, which are part of the record
    public string Record(string flow, FlowAsks asks, CoverageDelta part)
    {
        string r = asks.Text(), d = part.Text();
        if (!flows_.TryGetValue(flow, out var was))
        {
            flows_[flow] = new FlowRun(r, d, part, asks.Asked.ToHashSet(), asks);
            return null;
        }
        if (was.Reach != r) return $"{flow} asked the switches [{r}], and [{was.Reach}] in its earlier unmutated run";
        if (was.Delta != d) return $"{flow}'s handler coverage differs from its earlier unmutated run's";
        return null;
    }

    // a flow's latest unmutated run: it passed and left the state as it found it, fingerprint fp (null: it did not).
    // A memo made on first use (in the first block) changes the state once; the flows run after it start and end in
    // the state the mutants then start from
    public void Clean(string flow, string fp) => cleanAt_[flow] = fp;

    // the flow's recorded coverage part (a skipped flow's)
    public CoverageDelta Part(string flow) => flows_[flow].Part;

    // the same, null when the flow has no record (the canary's gate)
    public CoverageDelta TryPart(string flow) => flows_.TryGetValue(flow, out var r) ? r.Part : null;

    // an unmutated block of the selection (its flows in order): unclean (null: every flow ran and passed) and the
    // switches asked outside its flows; the first block's flows, every block's uncleanness and outside switches kept
    public void RecordSelection(string sel, IReadOnlyList<string> flows, string unclean, IEnumerable<int> outside)
    {
        if (!sels_.TryGetValue(sel, out var s)) sels_[sel] = s = new Sel { Flows = flows.ToList() };
        if (!s.Flows.SequenceEqual(flows)) s.Unclean ??= "its unmutated blocks replayed different flows";
        s.Unclean ??= unclean;
        s.Outside.UnionWith(outside);
    }

    // mutant n's block of the selection, the state's fingerprint now (every mutant's block starts in it: the strict
    // fingerprints): null and the flows it skips (the selection's flows whose record lacks n), or why it replays them
    // all; stop: no unmutated block replayed the selection (no record to go by)
    public string Plan(string sel, int n, string now, out List<string> skipped, out List<string> flows, out bool stop)
    {
        skipped = null;
        flows = null;
        stop = false;
        if (!sels_.TryGetValue(sel, out var s))
        {
            stop = true;
            return "no unmutated block replayed its selection, so its flows' reach has nothing to go by";
        }
        flows = s.Flows;
        if (s.Unclean != null) return s.Unclean;
        if (s.Outside.Contains(n))
            return "its switch is asked outside the flows (the block's setup or the coverage gate)";
        if (s.Flows.FirstOrDefault(f => !flows_.ContainsKey(f)) is { } none) return $"{none} has no unmutated record";
        if (s.Flows.FirstOrDefault(f => !cleanAt_.TryGetValue(f, out var at) || at != now) is { } dirty)
            return $"{dirty}'s latest unmutated run did not start and end in the state the mutants start in";
        skipped = s.Flows.Where(f => !Reaches(flows_[f], n)).ToList();
        return null;
    }

    // a flow a mutant's reduced block replayed: null, or the STOP's text. Its unmutated run asked the switch; a pass
    // that does not ask it means the block's state hides the site (a process-lifetime cache), a failure that does not
    // means the flow did not start where its unmutated run did
    public static string CheckRun(string tag, string flow, int n, bool passed, ICollection<int> reached)
    {
        if (reached.Contains(n)) return null;
        return passed
            ? $"{tag}: {flow} asked its switch unmutated but not in its own block (a process-lifetime cache)"
            : $"{tag}: {flow} failed without asking its switch (it did not start as its unmutated run did)";
    }

    // after the replayed flow at i (it passed): whether the state is fingerprinted, that is, whether a skipped flow
    // follows it (which starts where it leaves the state); the last replayed flow's state is the block's fingerprint's
    public static bool GapAfter(IReadOnlyList<string> flows, ISet<string> skipped, int i) =>
        i + 1 < flows.Count && skipped.Contains(flows[i + 1]);

    // the REACH line of a mutant's block (after its BEGIN): what ran, or why all of it
    public static string Line(string tag, IReadOnlyList<string> flows, IReadOnlyCollection<string> skipped, string full)
    {
        if (full != null) return $"REACH {tag} full: {full}";
        return $"REACH {tag} ran {flows.Count - skipped.Count} of {flows.Count} flows; skipped" +
               (skipped.Count == 0 ? " none" : ": " + string.Join(",", skipped));
    }
}

internal static partial class Program
{
    private static void ClearCoverage()
    {
        coverage_.Declared.Clear();
        coverage_.Calls.Clear();
        coverage_.Ran.Clear();
        coverage_.NoHandlers.Clear();
    }

    // RunBlock a flow at a time (a reach plan): each replayed flow with its own switch record and coverage part, then
    // each(flow, its place, its switches, its part, passed), which may stop the run. A skipped flow is not replayed,
    // its part is its record's. The C# module list is made again for each flow and for the gate, so that the switches
    // its modules' constructors ask are that flow's (or the gate's, outside the flows). When no flow failed, the
    // coverage gate over every flow's part joined in the selection's order. The switches asked outside the flows go to
    // outside. (threw outside the flows: printed as RunBlock prints it; the flows replayed; the selection's flows, null
    // when it did not select)
    // mutant-speed-3: record (an unmutated block): each flow's asks split as FlowAsks says (the data candidates'
    // constructor asks, the battlefields used); otherwise every ask goes to Asked
    private static (bool Threw, List<Flow> Ran, List<Flow> Chosen) RunBlockFlows(
        List<Flow> all, string sel, PacketStore store, ISet<string> skipped, HashSet<int> outside,
        Func<string, CoverageDelta> skippedPart, Action<Flow, int, FlowAsks, CoverageDelta, bool> each,
        bool record = false)
    {
        var ran = new List<Flow>();
        List<Flow> chosen = null;
        switch_.Block = outside;
        try
        {
            chosen = Select(all, sel);
            if (chosen == null) return (false, ran, null);
            if (chosen.FirstOrDefault(f => f.Stub) is { } stub)
                throw new InvalidOperationException($"{stub.Name}: picked, but the plan's union left it unparsed");
            if (!FitsRange(chosen)) return (false, ran, chosen);
            var ids = chosen.SelectMany(f => CharsFor(all.IndexOf(f), f.Chars.Count)).ToList();
            Console.WriteLine(NoGateLine);
            CleanupPartyCheck(ids);
            string stoppedAt = _fail > 0 ? GateStopLabel(true) : null;
            var parts = new List<CoverageDelta> { CoverageDelta.Take(coverage_) };
            for (int i = 0; i < chosen.Count; i++)
            {
                var f = chosen[i];
                if (stoppedAt != null) break;
                if (skipped.Contains(f.Name))
                {
                    parts.Add(skippedPart(f.Name));
                    continue;
                }
                int failedBefore = _fail;
                ClearCoverage();
                csharpModules_ = null;
                var mine = new FlowAsks();
                switch_.Block = mine.Asked;
                if (record)
                {
                    switch_.Ctor = mine.Ctor;
                    battlefieldUsed_ = mine.Used;
                }
                // (one that throws ran too: the canary takes it)
                ran.Add(f);
                try
                {
                    Replay(f, all.IndexOf(f), store);
                }
                finally
                {
                    switch_.Block = outside;
                    switch_.Ctor = null;
                    battlefieldUsed_ = null;
                }
                var part = CoverageDelta.Take(coverage_);
                parts.Add(part);
                bool passed = _fail == failedBefore;
                each(f, i, mine, part, passed);
                if (!passed) stoppedAt = f.Name;
            }
            ClearCoverage();
            foreach (var p in parts) p.ApplyTo(coverage_);
            if (stoppedAt != null)
                Console.WriteLine(FailFastSummary(stoppedAt, ran.Select(f => f.Name).ToList(),
                                                  chosen.Select(f => f.Name).ToList()));
            else
            {
                csharpModules_ = null;
                CoverageGate(coverage_, all, null, null);
            }
            return (false, ran, chosen);
        }
        catch (StopRun)
        {
            throw;
        }
        catch (Exception ex)
        {
            _fail++;
            Console.WriteLine($"FAIL exception: {ex}");
            return (true, ran, chosen);
        }
        finally
        {
            switch_.Block = null;
            if (world_ != null) world_.Chars = null;
        }
    }

    // the flows of a reach canary, a flow at a time, unmutated: each must pass, ask the switches and add the coverage
    // its record has, and leave the fingerprint as the canary found it (fp: the state's fingerprint now); then (fix
    // round M5) the party check and the coverage gate over the canary selection's flows, each part its record's, as
    // the merged canary's RunBlock ran them. Returns why it failed, or null
    private static string CanaryFlows(List<Flow> all, List<Flow> flows, PacketStore store, FlowReach reach,
                                      Func<string> fp, string start, string canarySel)
    {
        string why = null;
        try
        {
            foreach (var f in flows)
            {
                int failedBefore = _fail;
                ClearCoverage();
                csharpModules_ = null;
                var mine = new FlowAsks();
                switch_.Block = mine.Asked;
                switch_.Ctor = mine.Ctor;
                battlefieldUsed_ = mine.Used;
                Replay(f, all.IndexOf(f), store);
                switch_.Block = null;
                switch_.Ctor = null;
                battlefieldUsed_ = null;
                if (_fail != failedBefore) why ??= $"{f.Name} failed";
                else if (reach.Record(f.Name, mine, CoverageDelta.Take(coverage_)) is { } differs) why ??= differs;
                else if (fp() != start) why ??= $"{f.Name} changed the fingerprint";
            }
            if (why == null) why = CanaryGate(all, reach, canarySel);
        }
        catch (StopRun)
        {
            throw;
        }
        catch (Exception ex)
        {
            _fail++;
            Console.WriteLine($"FAIL exception: {ex}");
            why ??= "an exception";
        }
        finally
        {
            switch_.Block = null;
            switch_.Ctor = null;
            battlefieldUsed_ = null;
            if (world_ != null) world_.Chars = null;
            ClearCoverage();
        }
        return why;
    }

    // the canary's gate: the party check on the canary selection's ids, then the coverage gate over its flows' recorded
    // parts joined in order (a flow with no record: the gate is not run, said so). Null, or why it failed
    private static string CanaryGate(List<Flow> all, FlowReach reach, string canarySel)
    {
        var chosen = Select(all, canarySel);
        if (chosen == null || !FitsRange(chosen)) return "the canary selection is no selection";
        int failedBefore = _fail;
        CleanupPartyCheck(chosen.SelectMany(f => CharsFor(all.IndexOf(f), f.Chars.Count)).ToList());
        if (_fail != failedBefore) return "the party cleanup check failed";
        if (chosen.FirstOrDefault(f => reach.TryPart(f.Name) == null) is { } none)
        {
            Console.WriteLine($"CANARY GATE skipped: {none.Name} has no unmutated record");
            return null;
        }
        ClearCoverage();
        foreach (var f in chosen) reach.TryPart(f.Name).ApplyTo(coverage_);
        csharpModules_ = null;
        switch_.Block = new HashSet<int>();
        try
        {
            CoverageGate(coverage_, all, null, null);
        }
        finally
        {
            switch_.Block = null;
        }
        return _fail != failedBefore ? "the coverage gate over the canary selection's records failed" : null;
    }

    // the mutants mode's startup checks: not a reach plan, nothing (no wide statics, no walk: the default and plain
    // --one-process as they were); a reach plan, the wide statics and the tripwire's STOP text (null: the run goes)
    internal static (List<System.Reflection.FieldInfo> Wide, string Stop) ReachStartup(bool reach)
    {
        if (!reach) return (null, null);
        var wide = WideStatics();
        return (wide, ReachTripwire(wide));
    }

    // fix round I1, re-review R1/R2: the startup's walk of every static (a reach plan); the STOP's text, or null when
    // the run goes on. It stops on: a static field of an open generic XI.QuestContent type (one per closed
    // instantiation, never listed, so never hashed), or of a wide one not reviewed (WideGenericReviewed); then on what
    // ReachStop finds
    internal static string ReachTripwire(IReadOnlyList<System.Reflection.FieldInfo> wide)
    {
        var qcGeneric = GenericStatics(typeof(XI.QuestContent.Zone).Assembly.GetTypes());
        if (qcGeneric.Count > 0) return GenericTripwireText(qcGeneric, true);
        var wideGeneric = GenericStatics(WideAssemblies().SelectMany(a => a.GetTypes()))
            .Where(g => !WideGenericReviewed.ContainsKey(g)).ToList();
        if (wideGeneric.Count > 0) return GenericTripwireText(wideGeneric, false);
        var opaque = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var wideOpaque = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        StaticFingerprint(out _, opaque, wide, wideOpaque);
        return ReachStop(opaque, wideOpaque);
    }

    // at the startup and at every later fingerprint (a field set after the startup): a XI.QuestContent static holding
    // a leaf its hash cannot see into, then such a leaf in a wide static not reviewed (WideUnseenReviewed; re-review
    // R2: a STOP, no longer a WARNING); the STOP's text, or null
    internal static string ReachStop(Dictionary<string, List<string>> opaque,
                                     Dictionary<string, List<string>> wideOpaque)
    {
        if (opaque.Count > 0) return TripwireText(opaque);
        var unreviewed = wideOpaque.Where(k => !WideUnseenReviewed.ContainsKey(k.Key))
            .ToDictionary(k => k.Key, k => k.Value, StringComparer.Ordinal);
        return unreviewed.Count > 0 ? WideTripwireText(unreviewed) : null;
    }

    // the static fingerprint as the mutants mode takes it: wide null (not a reach plan), StaticFingerprint as it was;
    // else with the wide statics, and a leaf the hash cannot see into stops the run (ReachStop)
    internal static string PlanStatic(IReadOnlyList<System.Reflection.FieldInfo> wide,
                                      out Dictionary<string, string> parts)
    {
        if (wide == null) return StaticFingerprint(out parts);
        var opaque = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var wideOpaque = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        string s = StaticFingerprint(out parts, opaque, wide, wideOpaque);
        if (ReachStop(opaque, wideOpaque) is { } stop) throw new StopRun(stop);
        return s;
    }

    private static string Listed(Dictionary<string, List<string>> opaque, int n) =>
        string.Join("; ", opaque.OrderBy(k => k.Key, StringComparer.Ordinal).Take(n)
            .Select(k => $"{k.Key} ({string.Join(", ", k.Value.Take(3))})")) +
        (opaque.Count > n ? $"; and {opaque.Count - n} more" : "");

    internal const string TripwireHead = "reach tripwire: ";

    internal static string TripwireText(Dictionary<string, List<string>> opaque) =>
        TripwireHead + $"{opaque.Count} XI.QuestContent static(s) hold state the fingerprint hashes by its type " +
        "only, so a skipped flow could read what a mutant left there unseen: " + Listed(opaque, 6) +
        ". Run these mutants without --reach, or make the static hashable";

    internal static string WideTripwireText(Dictionary<string, List<string>> wideOpaque) =>
        TripwireHead + $"{wideOpaque.Count} static(s) outside XI.QuestContent hold state the fingerprint hashes by " +
        "its type only, so a mutant that writes there through the API it calls could reach a skipped flow unseen: " +
        Listed(wideOpaque, 8) + ". Run these mutants without --reach, or make the static hashable, or review it " +
        "(MutantsMode.cs WideUnseenReviewed, with why no code changes it after it is made)";

    internal static string GenericTripwireText(List<string> statics, bool questContent) =>
        TripwireHead + $"{statics.Count} static field(s) of open generic " +
        (questContent ? "XI.QuestContent" : "XI (outside XI.QuestContent)") + " type(s): one per closed " +
        "instantiation, which the fingerprint cannot list, so a skipped flow could read what a mutant left there " +
        "unseen: " + string.Join("; ", statics.Take(6)) + (statics.Count > 6 ? $"; and {statics.Count - 6} more" : "") +
        ". Run these mutants without --reach, or move the state to a non-generic type" +
        (questContent ? "" : " (or review it: MutantsMode.cs WideGenericReviewed)");
}
