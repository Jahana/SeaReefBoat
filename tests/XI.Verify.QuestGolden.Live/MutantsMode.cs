using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using XI.Map;
using XI.Persistence;

// mutant-design (option 3, docs/superpowers/specs/2026-11-10-golden-mutant-process-design.md, sections 2 and 4): the
// mutants of a run in one long-lived process, the schema build's (MutantSchema) switches set per mutant.
//
//   mutants <plan.json> --db <lane>
//
// Refused (MutantsError, before any database or build) with all, any option but --db and --port (--jobs, --shard,
// --counts, --fail-fast, --no-gate, --out, ...), a second positional, and the default database (in any case): a lane
// only. The plan: {"union": "<selector>", "canary": "<selector>", "mutants": {"<id>": <switch>, ...},
// "variants": [<switch>, ...], "canary_every": 10, "heap_ceiling_mb": 2048}. The process, once:
//   - sets the switch (MutantSwitch in AppContext, MutantSchema.SwitchKey) to none and records every switch asked
//     while it runs every XI.QuestContent class constructor and the setup below; `STATICINIT <switch> ...` lists
//     them: a value made then holds the base's for every mutant (the runner sends those mutants to option 1);
//   - one setup, LoadSelected over the union, the item stack gate over it, one lock of the union's char ids, one
//     PacketStore, the memo caches primed; the schema's static variants (SchemaVariants) must be the plan's; then
//     `READY`.
// Then a command a line on stdin:
//   RUN <tag> <switch> <selector>   the counters reset (ResetRun), the static variants' caches cleared; for a mutant,
//                                   its static variants made under its switch (as a fresh process's class
//                                   constructor makes them: one that throws prints `VARIANT-THREW <tag> <why>` and a
//                                   strict FINGERPRINT, no block, and the runner sends the mutant to option 1); the
//                                   switch set (0: none) and the selector replayed exactly as
//                                   `replay <selector> --fail-fast --no-gate` replays it, between
//                                   `MUTANT <tag> BEGIN a=<switch>` and `MUTANT <tag> END <its summary line>`; the
//                                   switch back to none; then `FINGERPRINT <tag> ...`: the static state (every
//                                   XI.QuestContent static, the named XI.Zone / XI.Common ones, the harness's process
//                                   caches but the char loader, which caches database rows), the database (CHECKSUM
//                                   TABLE over every table with no charid column but the private world tables) and
//                                   the locked ids' rows (0 after Cleanup), the heap under the ceiling. After a
//                                   mutant's block (and a canary) both fingerprints must be as after the block before,
//                                   else `STOP <why>` and exit 2; after an unmutated block (the base, a warm-up: only
//                                   before the first mutant) they are the new base (a static made lazily on a path that
//                                   block reached first: `FINGERPRINT-BASE <tag> ...` says so). The switches a block
//                                   asks are recorded: a mutant's block in which every flow passed must ask its own
//                                   switch exactly when the unmutated blocks of its selection did (MutantLoop.Reach),
//                                   else STOP;
//   QUIT                            the canary if a mutant ran since the last one, then `BYE`, exit 0.
// The first block must be unmutated, and no unmutated block may follow a mutant's (MutantLoop.Refuse). The canary
// (`CANARY BEGIN after <tags>` ... `CANARY END <summary> pass|FAIL`): the plan's canary selector unmutated, before the
// first block of every canary_every-th mutant after the last canary (so a mutant's blocks, its scope alone too, sit
// between two canaries), after a block whose run threw outside its flows, and at QUIT; a failure is
// `STOP the canary failed: rerun <the tags since the last good canary> with option 1`, exit 2.
// mutant-speed-2 (MutantsReach.cs): "canary_minutes": <T> also runs the canary before a new mutant's first block once T
// minutes passed since the last one; canary_every 0: none by count. "reach": true: every unmutated block replays a flow
// at a time and records each flow's switches, coverage part and state (`REACH <tag> base: ...`); every mutant's block
// is then sent as `RUN <tag> <switch> <selector> reach` and replays only the flows whose records ask its switch, after
// `REACH <tag> ran <k> of <n> flows; skipped: <flows>` (or `REACH <tag> full: <why>`, the whole selection, as above);
// and the canary replays the flows the mutants' blocks replayed since the last one (`CANARY FLOWS <k> of <n>: ...`),
// each compared with its record, then the party check and the coverage gate over the canary selection's records. A
// reach plan also checksums the charid tables, fingerprints every XI assembly's statics (auto-properties too) and STOPs
// on a static it can only hash by type (wide ones unless reviewed) or a static of an open generic type (MutantsReach.cs:
// fix round I1, re-review R1/R2).
internal sealed class MutantSwitch
{
    // the switch number set now ("0": none); the schema's switches ask Equals("<n>")
    public volatile string Now = "0";
    // the startup's record (STATICINIT)
    public volatile bool Tracking;
    public readonly SortedSet<int> Reached = new();
    // the block's record (null: none)
    public volatile HashSet<int> Block;
    // mutant-speed-3 (data reach, MutantsDataReach.cs): in an unmutated flow's record, a data candidate's ask made
    // while a battlefield's constructor runs goes here (with that battlefield's type) instead of Block; null: off
    public volatile Dictionary<int, Type> Ctor;
    // the plan's deferred data mutants (set once, before READY; null: none)
    public HashSet<int> DataCandidates;

    public override bool Equals(object obj)
    {
        if (obj is not string s) return false;
        bool tracking = Tracking;
        var block = Block;
        if ((tracking || block != null) && int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int n))
        {
            if (tracking) lock (Reached) Reached.Add(n);
            if (block != null)
            {
                var ctor = Ctor;
                var t = ctor != null && DataCandidates != null && DataCandidates.Contains(n)
                    ? DataReach.ConstructingBattlefield()
                    : null;
                if (t != null)
                    lock (ctor) ctor[n] = ctor.TryGetValue(n, out var was) && was != t ? typeof(object) : t;
                else lock (block) block.Add(n);
            }
        }
        return s == Now;
    }

    public override int GetHashCode() => 0;
}

// the mutants mode's decisions, pure so the selftest pins them (review M5): which block is refused, when the canary
// runs, which fingerprints are strict, and whether a mutant's block asked its own switch as the base did (review I2)
internal sealed class MutantLoop
{
    private readonly int every_;
    private readonly HashSet<int> known_;
    private int mutants_, last_;
    private bool anyBlock_;
    private readonly Dictionary<string, HashSet<int>> baseReached_ = new(StringComparer.Ordinal);
    // mutant-speed-2: a canary also once `minutes` passed since the last one (or since the first mutant), by clock
    // (seconds); 0: by count only. every 0: no canary by count
    private readonly double minutes_;
    private readonly Func<double> clock_;
    private double lastCanaryAt_;

    // the mutants' tags (each block's) since the last canary
    public readonly List<string> SinceCanary = new();

    public MutantLoop(int every, IEnumerable<int> known, double minutes = 0, Func<double> clock = null)
    {
        (every_, known_, minutes_) = (every, known.ToHashSet(), minutes);
        clock_ = clock ?? (() => Environment.TickCount64 / 1000.0);
    }

    // why a block is refused (null: it runs): a switch no mutant of the plan has; a mutant first (the fingerprints'
    // base is an unmutated block); an unmutated block after a mutant's (review M4: its fingerprint would quietly take
    // a mutant's leak as the new base)
    public string Refuse(string tag, int n)
    {
        if (n != 0 && !known_.Contains(n)) return $"{tag}: switch {n} is no mutant of the plan";
        if (n != 0 && !anyBlock_) return $"{tag}: the first block must be unmutated (the fingerprints' base)";
        if (n == 0 && mutants_ > 0)
            return $"{tag}: an unmutated block after a mutant's (its fingerprint would be a new base)";
        return null;
    }

    // a block (not refused) starts: whether the canary runs first. Before a new mutant's first block once every
    // canary_every mutants ran, so all of a mutant's blocks, its scope alone too, run between two canaries
    public bool Begin(int n)
    {
        anyBlock_ = true;
        if (n == 0 || n == last_) return false;
        if (mutants_ == 0) lastCanaryAt_ = clock_();
        bool canary = mutants_ > 0 && SinceCanary.Count > 0 &&
                      (every_ > 0 && mutants_ % every_ == 0 ||
                       minutes_ > 0 && clock_() - lastCanaryAt_ >= minutes_ * 60);
        mutants_++;
        last_ = n;
        return canary;
    }

    // the fingerprint after a block is strict (a change stops) after a mutant's; after an unmutated one (only before
    // the first mutant: Refuse) it is the new base. A canary's is strict
    public static bool Strict(int n) => n != 0;

    // a block ended: a mutant's tag joins those since the canary; whether the canary runs now (the block threw
    // outside its flows)
    public bool End(string tag, int n, bool threw)
    {
        if (n != 0) SinceCanary.Add(tag);
        return threw && SinceCanary.Count > 0;
    }

    public void CanaryRan()
    {
        SinceCanary.Clear();
        lastCanaryAt_ = clock_();
    }

    public bool CanaryAtQuit => SinceCanary.Count > 0;

    // review I2: the switches a block asked (reached). An unmutated block's (the base's, a canary's) join its
    // selection's. A mutant's block in which every flow passed must ask its own switch exactly when an unmutated
    // block of the same selection did: the replay is deterministic and a mutant runs as the base up to its switch,
    // so a difference comes from state an earlier block left, such as a process-lifetime cache the base filled that
    // hides the site from every later mutant (the harness's module list did: review I1). Null, or the STOP's text
    public string Reach(string tag, int n, string sel, bool passed, ICollection<int> reached)
    {
        if (n == 0)
        {
            if (!baseReached_.TryGetValue(sel, out var set)) baseReached_[sel] = set = new HashSet<int>();
            set.UnionWith(reached);
            return null;
        }
        if (!passed) return null;
        if (!baseReached_.TryGetValue(sel, out var seen))
            return $"{tag}: no unmutated block replayed its selection, so its switch's reach has nothing to match";
        bool inBase = seen.Contains(n), inBlock = reached.Contains(n);
        if (inBase && !inBlock)
            return $"{tag}: its switch was reached in the base but not in its own block (a process-lifetime cache)";
        if (!inBase && inBlock)
            return $"{tag}: its switch was reached in its own block but in no unmutated block of its selection " +
                   "(state an earlier block left)";
        return null;
    }
}

// review I3: the schema's static variants (MutantSchema.StaticVariant: the cache __c<n>_F and the maker __i<n>_F of
// each XI.QuestContent type), found by reflection. Each block clears every cache, and a mutant's block makes its own
// variants first, under its switch, as a fresh process's class constructor makes the field: once per block (never a
// value another block made), and a maker that throws sends the mutant to option 1, where it poisons its whole type
internal sealed class SchemaVariants
{
    private static readonly Regex Maker = new($"^{MutantSchema.VariantMakerPrefix}([0-9]+)_(.+)$");
    private const BindingFlags Flags = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    private readonly List<FieldInfo> caches_ = new();
    private readonly SortedDictionary<int, List<(FieldInfo Cache, MethodInfo Maker)>> byN_ = new();

    public SchemaVariants(Assembly a)
    {
        foreach (var t in a.GetTypes().Where(t => !t.ContainsGenericParameters).OrderBy(t => t.FullName))
        {
            caches_.AddRange(t.GetFields(Flags).Where(f => Program.SchemaVariant.IsMatch(f.Name)));
            foreach (var m in t.GetMethods(Flags).OrderBy(m => m.Name, StringComparer.Ordinal))
            {
                var g = Maker.Match(m.Name);
                if (!g.Success || m.GetParameters().Length != 0) continue;
                int n = int.Parse(g.Groups[1].Value, CultureInfo.InvariantCulture);
                var cache = t.GetField($"{MutantSchema.VariantCachePrefix}{n}_{g.Groups[2].Value}", Flags) ??
                            throw new InvalidOperationException($"{t.FullName}.{m.Name}: a variant with no cache");
                if (!byN_.TryGetValue(n, out var list)) byN_[n] = list = new();
                list.Add((cache, m));
            }
        }
    }

    // the mutants with a static variant
    public IReadOnlyCollection<int> Numbers => byN_.Keys;

    public void Clear()
    {
        foreach (var f in caches_) f.SetValue(null, null);
    }

    // mutant n's variants made (its switch set by the caller): null, or which one threw and why
    public string Make(int n)
    {
        if (!byN_.TryGetValue(n, out var list)) return null;
        foreach (var (cache, maker) in list)
        {
            try
            {
                cache.SetValue(null, maker.Invoke(null, null));
            }
            catch (TargetInvocationException e)
            {
                var inner = e.InnerException ?? e;
                string field = maker.Name.Substring(maker.Name.IndexOf('_', 3) + 1);
                return $"{maker.DeclaringType.FullName}.{field}: {inner.GetType().Name}: " +
                       inner.Message.Replace('\n', ' ').Replace('\r', ' ');
            }
        }
        return null;
    }
}

internal static partial class Program
{
    // schema <mutants.json> --out <dir> (MutantSchema.Mode)
    private static int SchemaArgs(List<string> args, string outDir)
    {
        if (args.Count != 2 || outDir == null)
        {
            Console.WriteLine("schema <mutants.json> --out <dir>");
            return 1;
        }
        return MutantSchema.Mode(Root, Path.GetFullPath(args[1]), outDir);
    }

    internal const string MutantsUsage = "mutants <plan.json> --db <lane>";

    // why the mutants mode is refused with these arguments (null: it goes): one plan file, --db <a lane> and --port
    internal static string MutantsError(IReadOnlyList<string> argv)
    {
        var rest = new List<string>();
        string db = null;
        for (int i = 0; i < argv.Count; i++)
        {
            if ((argv[i] == "--db" || argv[i] == "--port") && i + 1 < argv.Count)
            {
                if (argv[i] == "--db") db = argv[i + 1];
                i++;
                continue;
            }
            rest.Add(argv[i]);
        }
        if (rest.Count == 0 || rest[0] != "mutants") return $"{MutantsUsage}: the mode first";
        var extra = rest.Skip(2).ToList();
        if (extra.Count > 0)
            return $"{MutantsUsage}: no other option or mode (--jobs, --shard, --counts, --fail-fast, " +
                   $"--no-gate, ...), not {string.Join(" ", extra)}";
        if (rest.Count < 2) return $"{MutantsUsage}: a plan file";
        if (rest[1] == "all" || rest[1].StartsWith("--", StringComparison.Ordinal))
            return $"{MutantsUsage}: a plan file, not {rest[1]} (replay all runs alone)";
        // review M2: in any case (MySQL on Windows folds table and database names: XIDB is xidb)
        if (db == null || string.Equals(db, DefaultDb, StringComparison.OrdinalIgnoreCase))
            return $"{MutantsUsage}: on a lane (--db <lane>), never the default {DefaultDb}";
        return null;
    }

    // the counters a run keeps, back to a fresh process's before each block; and the C# module list (review I1: its
    // modules' constructors are mutant sites, so each block makes its own, as a fresh process does)
    internal static void ResetRun()
    {
        _pass = _fail = 0;
        coverage_.Declared.Clear();
        coverage_.Calls.Clear();
        coverage_.Ran.Clear();
        coverage_.NoHandlers.Clear();
        coverage_.Pass = coverage_.Fail = 0;
        replaying_ = null;
        PrimeHour = true;
        ResendAttack = true;
        twins_ = null;
        synthetic_ = null;
        csharpModules_ = null;
        stepWarnings_.Clear();
        wornWaiverChecked_.Clear();
    }

    private static readonly Regex MutantCommand = new(@"^RUN ([A-Za-z0-9_.:/#-]+) (0|[1-9][0-9]*) (\S+)( reach)?$");

    // a command line: (tag, switch, selector, reach: the flows its switch's unmutated runs reached only) of RUN, null
    // tag for QUIT, or why it is no command
    internal static string ParseMutantCommand(string line, out string tag, out int n, out string sel, out bool reach)
    {
        tag = sel = null;
        n = 0;
        reach = false;
        if (line == "QUIT") return null;
        var m = MutantCommand.Match(line ?? "");
        if (!m.Success)
            return "not a command: " +
                   (line == null ? "(end of input)" : line.Length > 80 ? line.Substring(0, 80) + "..." : line);
        tag = m.Groups[1].Value;
        sel = m.Groups[3].Value;
        reach = m.Groups[4].Success;
        return int.TryParse(m.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out n)
            ? null
            : "a switch number out of range";
    }

    internal static string BlockBegin(string tag, int n) => $"MUTANT {tag} BEGIN a={n}";
    internal static string BlockEnd(string tag, string summary) => $"MUTANT {tag} END {summary}";
    internal static string VariantThrew(string tag, string why) => $"VARIANT-THREW {tag} {why}";

    private sealed class StopRun : Exception
    {
        public StopRun(string why) : base(why) { }
    }

    private static MutantSwitch switch_;
    // mutant-speed-3 (data reach): each world's ZoneHost.BattlefieldClosureRan (a reach plan's; null otherwise), and the
    // set the running flow's record collects the battlefields used into (null: none recording)
    private static Action<string, string> battlefieldClosureRan_;
    private static HashSet<string> battlefieldUsed_;

    private static int Mutants(string[] argv, List<string> args, Stopwatch clock)
    {
        if (MutantsError(argv) is { } refused)
        {
            Console.WriteLine($"{refused}: {string.Join(" ", argv)}");
            return 1;
        }
        if (Environment.GetEnvironmentVariable(MutantSchema.SwitchEnv) != null)
        {
            Console.WriteLine($"mutants: {MutantSchema.SwitchEnv} is set; the process sets its switch itself");
            return 1;
        }
        // mutant-speed-3: an exception no code catches (a thread's, at the exit too) printed with its stack, so the
        // runner's log keeps it (R3 and B4 exited 0xE0434352 after BYE with nothing said)
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Console.WriteLine($"UNHANDLED {(e.ExceptionObject as Exception)?.ToString().Replace("\n", " | ")}");
        using var planDoc = JsonDocument.Parse(File.ReadAllText(args[1]));
        var plan = planDoc.RootElement;
        string union = plan.GetProperty("union").GetString(), canary = plan.GetProperty("canary").GetString();
        var known = plan.GetProperty("mutants").EnumerateObject().ToDictionary(p => p.Value.GetInt32(), p => p.Name);
        var planVariants = plan.GetProperty("variants").EnumerateArray().Select(v => v.GetInt32()).ToHashSet();
        int canaryEvery = plan.TryGetProperty("canary_every", out var ce) ? ce.GetInt32() : 10;
        long ceiling = plan.TryGetProperty("heap_ceiling_mb", out var hc) ? hc.GetInt64() : 2048;
        // mutant-speed-2 (MutantsReach.cs): the flows' reach recorded and used, the canary by clock too
        var reach = plan.TryGetProperty("reach", out var rp) && rp.GetBoolean() ? new FlowReach() : null;
        double canaryMinutes = plan.TryGetProperty("canary_minutes", out var cm) ? cm.GetDouble() : 0;

        // the switch, then every class constructor of XI.QuestContent with the switch recording (before any of its
        // code), and the setup with it still recording
        switch_ = new MutantSwitch { Tracking = true };
        AppContext.SetData(MutantSchema.SwitchKey, switch_);
        var qc = typeof(XI.QuestContent.Zone).Assembly;
        foreach (var t in qc.GetTypes().Where(t => !t.ContainsGenericParameters))
        {
            try { RuntimeHelpers.RunClassConstructor(t.TypeHandle); }
            catch (TypeInitializationException e)
            {
                Console.WriteLine($"STATICINIT-THREW {t.FullName}: {e.InnerException?.Message}");
            }
        }
        var variants = new SchemaVariants(qc);

        var settings = new NetworkSettings
        {
            SqlHost = "127.0.0.1", SqlPort = dbPort_, SqlLogin = "root", SqlPassword = "root", SqlDatabase = dbName_,
        };
        StateConnectionString = settings.BuildConnectionString();
        using var database = new MySqlDatabase(settings);
        try
        {
            var probe = database.Execute("SELECT 1", Array.Empty<BoundValue>());
            if (probe == null || !probe.Next()) { Console.WriteLine($"DB {dbName_} not reachable"); return 3; }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DB {dbName_} not reachable ({ex.GetType().Name}: {ex.Message})");
            return 3;
        }
        Console.WriteLine($"lane {dbName_}");
        int code = 0;
        try
        {
            Setup(database);
            var all = LoadSelected(FlowPaths(), union, path => Flow.Load(path, NpcInZoneData, ItemIsWeapon, ItemExists),
                                   Flow.LoadStub);
            if (all == null || !ItemStackGate(all))
                throw new StopRun("the union does not load (a parse or the item stacks)");
            var chosen = Select(all, union);
            if (chosen == null || !FitsRange(chosen)) throw new StopRun("the union is no selection");
            if (chosen.FirstOrDefault(f => f.Stub) is { } stub)
                throw new StopRun($"{stub.Name}: picked, but left unparsed");
            var ids = chosen.SelectMany(f => CharsFor(all.IndexOf(f), f.Chars.Count)).Distinct().OrderBy(i => i)
                .ToList();
            if (!LockChars(settings, ids)) throw new StopRun("the union's char ids are in use");
            OpenWorldTables($"c{ids.Min()}");
            handlerCalled_ = (key, label) => coverage_.Add(key, label, replaying_);
            var store = PacketStore.Load(GoldenDir);
            PrimeMemos();
            switch_.Tracking = false;
            Console.WriteLine("STATICINIT" + string.Concat(switch_.Reached.Select(n => " " + n)));
            if (!variants.Numbers.ToHashSet().SetEquals(planVariants))
                throw new StopRun($"the schema's static variants ({string.Join(" ", variants.Numbers)}) are not the " +
                                  $"plan's ({string.Join(" ", planVariants.OrderBy(n => n))})");
            var charTables = CharIdTables();
            // fix round I1: a reach plan checksums the charid tables too (the rows of the ids no flow of the union
            // locks: a flow that writes one would leave it for a later skipped flow), and fingerprints the other XI
            // assemblies' statics (wide)
            var tables = SummedTables(FingerprintTables(), charTables, reach != null);
            var (wide, tripped) = ReachStartup(reach != null);
            if (tripped != null) throw new StopRun(tripped);
            // mutant-speed-3 (MutantsDataReach.cs): a reach plan's battlefield data mutants, each deferred (its flows
            // the ones that use its battlefield) or not; the statics must be as they were after the builds
            if (reach != null)
            {
                // fix round (review 1): the registration probe's world (a world built, its register pass read; the
                // coverage hook off): one unmutated world first, so a static the first world makes is in the
                // fingerprint before the comparison
                string ProbeWorld(int n)
                {
                    var hook = handlerCalled_;
                    handlerCalled_ = null;
                    switch_.Now = n.ToString(CultureInfo.InvariantCulture);
                    try
                    {
                        NewWorld(null);
                        return DataReach.RegistrationText(zone.BoundBattlefieldKeys, zone.QuestLoadFailures);
                    }
                    finally
                    {
                        switch_.Now = "0";
                        handlerCalled_ = hook;
                    }
                }
                var probeClock = System.Diagnostics.Stopwatch.StartNew();
                ProbeWorld(0);
                string before = PlanStatic(wide, out var beforeParts);
                var data = DataReach.Classify(DataReach.BattlefieldTypes(qc), known.Keys, switch_);
                int probed = data.Deferred.Count;
                int unregistered = probed > 0 ? data.ProbeRegistration(ProbeWorld) : 0;
                Console.WriteLine($"mutants: data reach: the registration probed under {probed} deferred switches, " +
                                  $"{unregistered} made whole ({probeClock.Elapsed.TotalSeconds:F0} s)");
                if (PlanStatic(wide, out var afterParts) != before)
                    throw new StopRun("the data reach's builds of the battlefields changed the static fingerprint: " +
                                      string.Join(", ", afterParts.Where(p => !beforeParts.TryGetValue(p.Key, out var h)
                                                                              || h != p.Value)
                                                      .Select(p => p.Key).Take(8)));
                foreach (var (n, why) in data.Asked)
                    Console.WriteLine($"DATAREACH {known[n]} {n} " + (why == null
                        ? $"deferred {data.Deferred[n].Key} ({data.Deferred[n].Type.FullName})"
                        : $"whole: {why}"));
                reach.Deferred = data.Deferred;
                switch_.DataCandidates = data.Deferred.Keys.ToHashSet();
                // fix round (review 7): the battlefields used are recorded only when a switch is deferred (no lane
                // with none gets a new part in its records, nor a canary STOP from it)
                if (data.Deferred.Count > 0)
                    battlefieldClosureRan_ = (key, name) =>
                    {
                        var used = battlefieldUsed_;
                        if (used != null && !DataReach.EntryChecks.Contains(name)) lock (used) used.Add(key);
                    };
                Console.WriteLine($"mutants: data reach: {data.Deferred.Count} of {data.Asked.Count} switches a " +
                                  "battlefield's constructor asks are deferred (their flows: those that use the " +
                                  "battlefield)");
            }
            Console.WriteLine($"mutants: {chosen.Count} flows in the union, {ids.Count} char ids locked, " +
                              $"{known.Count} mutants ({variants.Numbers.Count} with a static variant), " +
                              $"{tables.Count} tables fingerprinted, a canary every {canaryEvery} mutants" +
                              (canaryMinutes > 0 ? $" or {canaryMinutes:0.#} min" : "") +
                              (reach != null
                                  ? ", the flows' reach recorded (a reach block replays the flows whose unmutated " +
                                    "runs ask its switch; the canary, the flows they replayed), the charid tables " +
                                    $"checksummed, {wide.Count} statics of the other XI assemblies fingerprinted"
                                  : "") +
                              $" ({clock.Elapsed.TotalSeconds:F0} s)");
            Console.WriteLine("READY");

            string lastFingerprint = null;
            var loop = new MutantLoop(canaryEvery, known.Keys, canaryMinutes);
            // a reach plan: the flows the mutants' blocks replayed since the last canary
            var sinceFlows = new HashSet<string>(StringComparer.Ordinal);
            // the state's fingerprint as lastFingerprint holds it (a locked id's rows left: their count instead)
            string FingerprintNow() => FingerprintParts(out _, out _);
            // the static fingerprint (PlanStatic: a reach plan's with the wide statics, stopping on a leaf it cannot
            // see into)
            string Static(out Dictionary<string, string> parts) => PlanStatic(wide, out parts);
            string FingerprintParts(out Dictionary<string, string> parts, out Dictionary<string, string> sums)
            {
                string stat = Static(out parts);
                string dbSum = DbFingerprint(tables, charTables, ids, out long rows, out sums);
                return rows != 0 ? $"rows={rows}" : $"static={stat} db={dbSum}";
            }
            // what changed between two fingerprints' parts: the statics, then the tables
            string Changed(Dictionary<string, string> wasParts, Dictionary<string, string> parts,
                           Dictionary<string, string> wasSums, Dictionary<string, string> sums) =>
                string.Join(", ", parts.Where(p => !wasParts.TryGetValue(p.Key, out var h) || h != p.Value)
                    .Select(p => p.Key)
                    .Concat(sums.Where(p => !wasSums.TryGetValue(p.Key, out var h) || h != p.Value)
                                .Select(p => "table " + p.Key)).Take(4));
            void Fingerprint(string tag, bool strict)
            {
                var t = Stopwatch.StartNew();
                string stat = Static(out var parts);
                string dbSum = DbFingerprint(tables, charTables, ids, out long rows, out var sums);
                long heap = GC.GetTotalMemory(false) >> 20, ws = Process.GetCurrentProcess().WorkingSet64 >> 20;
                string now = $"static={stat} db={dbSum}";
                Console.WriteLine($"FINGERPRINT {tag} {now} rows={rows} heap={heap} ws={ws} " +
                                  $"({t.ElapsedMilliseconds} ms)");
                if (rows != 0) throw new StopRun($"{tag}: {rows} rows of the locked char ids left after the block");
                if (heap > ceiling)
                    throw new StopRun($"{tag}: the heap is {heap} MB, over the ceiling of {ceiling} MB");
                if (lastFingerprint != null && lastFingerprint != now)
                {
                    var was = lastParts_;
                    string what = lastFingerprint.Split(' ')[0] != now.Split(' ')[0]
                        ? "the static fingerprint: " + string.Join(", ", parts
                            .Where(p => !was.TryGetValue(p.Key, out var h) || h != p.Value).Select(p => p.Key).Take(8))
                        : "the database fingerprint: " + DbDifference(sums);
                    if (strict) throw new StopRun($"{tag} changed {what}");
                    Console.WriteLine($"FINGERPRINT-BASE {tag} (unmutated) changed {what}: the new base");
                }
                lastFingerprint = now;
                lastParts_ = parts;
                lastDb_ = sums;
            }
            // one selector replayed with switch n (0: none), the switches it asks recorded: (threw, reached)
            (bool, HashSet<int>) Replayed(int n, string sel)
            {
                var reached = new HashSet<int>();
                switch_.Now = n.ToString(CultureInfo.InvariantCulture);
                switch_.Block = reached;
                try
                {
                    return (RunBlock(all, sel, store), reached);
                }
                finally
                {
                    switch_.Now = "0";
                    switch_.Block = null;
                }
            }
            void Canary()
            {
                ResetRun();
                variants.Clear();
                var t = Stopwatch.StartNew();
                Console.WriteLine($"CANARY BEGIN after {string.Join(",", loop.SinceCanary)}");
                var (threw, reached) = Replayed(0, canary);
                string summary = $"{_pass} passed, {_fail} failed ({t.Elapsed.TotalSeconds:F0} s)";
                Console.WriteLine(summary);
                bool pass = _fail == 0 && !threw;
                Console.WriteLine($"CANARY END {summary} {(pass ? "pass" : "FAIL")}");
                if (!pass)
                    throw new StopRun($"the canary failed: rerun {string.Join(",", loop.SinceCanary)} with option 1");
                Fingerprint("CANARY", true);
                loop.Reach("CANARY", 0, canary, true, reached);
                loop.CanaryRan();
            }
            // a reach plan's unmutated block: a flow at a time, each flow's record kept (a record that differs from
            // the flow's earlier one stops: its path would depend on what ran before it) and whether it started and
            // ended in the same state (FlowReach.Clean); the selection reduced later only when every flow passed
            (bool, HashSet<int>) ReplayedBase(string tag, string sel)
            {
                var outside = new HashSet<int>();
                var asked = new HashSet<int>();
                var changed = new List<string>();
                string unclean = null;
                string prev = FingerprintParts(out var prevParts, out var prevSums);
                var (threw, ran, chosenHere) = RunBlockFlows(all, sel, store, new HashSet<string>(), outside, null,
                    (f, i, mine, part, passed) =>
                    {
                        asked.UnionWith(mine.All);
                        if (reach.Record(f.Name, mine, part) is { } why)
                            throw new StopRun($"{tag}: {why}: an unmutated flow's path depends on what ran before it");
                        string now = FingerprintParts(out var parts, out var sums);
                        if (!passed) unclean ??= $"{f.Name} failed unmutated";
                        reach.Clean(f.Name, passed && now == prev ? now : null);
                        if (now != prev)
                            changed.Add($"{f.Name} ({Changed(prevParts, parts, prevSums, sums)}" +
                                        (now.StartsWith("rows=", StringComparison.Ordinal) ? $" {now}" : "") + ")");
                        (prev, prevParts, prevSums) = (now, parts, sums);
                    }, record: true);
                asked.UnionWith(outside);
                if (chosenHere != null && !threw)
                {
                    if (ran.Count < chosenHere.Count) unclean ??= "not every flow ran unmutated";
                    reach.RecordSelection(sel, chosenHere.Select(f => f.Name).ToList(), unclean, outside);
                    Console.WriteLine($"REACH {tag} base: {chosenHere.Count} flows" +
                                      (unclean != null ? $", replayed whole: {unclean}" : "") +
                                      (changed.Count > 0
                                          ? "; changed the fingerprinted state (the flows before replayed whole " +
                                            $"unless a later unmutated run is clean): {string.Join("; ", changed)}"
                                          : ""));
                }
                return (threw, asked);
            }
            // a reach plan's mutant block, reduced: the flows whose records ask its switch (FlowReach.Plan), each
            // checked (MutantsReach.cs); the rest's coverage parts their records'
            (bool, HashSet<int>) ReplayedReduced(string tag, int n, string sel, List<string> flows,
                                                 List<string> skippedList)
            {
                var skipped = skippedList.ToHashSet(StringComparer.Ordinal);
                var outside = new HashSet<int>();
                var asked = new HashSet<int>();
                switch_.Now = n.ToString(CultureInfo.InvariantCulture);
                try
                {
                    // its static variants were made just now, under its switch: a skipped first flow starts here
                    if (flows.Count > 0 && skipped.Contains(flows[0]) && variants.Numbers.Contains(n) &&
                        FingerprintNow() != lastFingerprint)
                        throw new StopRun($"{tag}: its static variants changed the fingerprinted state before the " +
                                          $"skipped {flows[0]}");
                    var (threw, ran, chosenHere) = RunBlockFlows(all, sel, store, skipped, outside, reach.Part,
                        (f, i, mine, part, passed) =>
                        {
                            asked.UnionWith(mine.Asked);
                            if (i >= flows.Count || flows[i] != f.Name)
                                throw new StopRun($"{tag}: its selection's flows are not its unmutated block's");
                            if (FlowReach.CheckRun(tag, f.Name, n, passed, mine.Asked) is { } why)
                                throw new StopRun(why);
                            if (passed && FlowReach.GapAfter(flows, skipped, i) && FingerprintNow() != lastFingerprint)
                                throw new StopRun($"{tag}: {f.Name} left the fingerprinted state changed before the " +
                                                  $"skipped {flows[i + 1]}");
                        });
                    if (chosenHere != null && !chosenHere.Select(f => f.Name).SequenceEqual(flows))
                        throw new StopRun($"{tag}: its selection's flows are not its unmutated block's");
                    sinceFlows.UnionWith(ran.Select(f => f.Name));
                    asked.UnionWith(outside);
                    return (threw, asked);
                }
                finally
                {
                    switch_.Now = "0";
                    switch_.Block = null;
                }
            }
            // a reach plan's canary: the flows the mutants' blocks replayed since the last one, unmutated, in the
            // union's order, each compared with its record, then the gate (CanaryFlows); none replayed: the gate only
            void CanaryReach()
            {
                ResetRun();
                variants.Clear();
                var t = Stopwatch.StartNew();
                Console.WriteLine($"CANARY BEGIN after {string.Join(",", loop.SinceCanary)}");
                var flows = chosen.Where(f => sinceFlows.Contains(f.Name)).ToList();
                Console.WriteLine($"CANARY FLOWS {flows.Count} of {chosen.Count}: the flows the mutants' blocks " +
                                  "replayed since the last canary");
                string why = CanaryFlows(all, flows, store, reach, FingerprintNow, lastFingerprint, canary);
                string summary = $"{_pass} passed, {_fail} failed ({t.Elapsed.TotalSeconds:F0} s)";
                Console.WriteLine(summary);
                bool pass = why == null && _fail == 0;
                Console.WriteLine($"CANARY END {summary} {(pass ? "pass" : "FAIL")}");
                if (!pass)
                    throw new StopRun($"the canary failed ({why ?? "a failure"}): rerun " +
                                      $"{string.Join(",", loop.SinceCanary)} with option 1");
                Fingerprint("CANARY", true);
                loop.CanaryRan();
                sinceFlows.Clear();
            }
            void RunCanary()
            {
                if (reach != null) CanaryReach();
                else Canary();
            }
            while (true)
            {
                string line = Console.In.ReadLine();
                if (ParseMutantCommand(line, out string tag, out int n, out string sel, out bool reachBlock) is { } bad)
                    throw new StopRun(bad);
                if (tag == null)
                {
                    if (loop.CanaryAtQuit) RunCanary();
                    Console.WriteLine("BYE");
                    break;
                }
                if (reachBlock != (reach != null && n != 0))
                    throw new StopRun(reach == null ? $"{tag}: a reach block, but the plan records no reach"
                        : n == 0 ? $"{tag}: an unmutated block takes no reach (it records it)"
                        : $"{tag}: a mutant's block of a reach plan is sent with reach");
                if (loop.Refuse(tag, n) is { } no) throw new StopRun(no);
                if (loop.Begin(n)) RunCanary();
                ResetRun();
                variants.Clear();
                if (n != 0)
                {
                    switch_.Now = n.ToString(CultureInfo.InvariantCulture);
                    string threwVariant;
                    try { threwVariant = variants.Make(n); }
                    finally { switch_.Now = "0"; }
                    if (threwVariant != null)
                    {
                        Console.WriteLine(VariantThrew(tag, threwVariant));
                        Fingerprint(tag, true);
                        loop.End(tag, n, false);
                        continue;
                    }
                }
                string full = null;
                List<string> skipped = null, flows = null;
                if (reachBlock)
                {
                    full = reach.Plan(sel, n, lastFingerprint, out skipped, out flows, out bool stop);
                    if (stop) throw new StopRun($"{tag}: {full}");
                }
                var t = Stopwatch.StartNew();
                Console.WriteLine(BlockBegin(tag, n));
                if (reachBlock) Console.WriteLine(FlowReach.Line(tag, flows, skipped ?? new List<string>(), full));
                var (threw, reached) = reach != null && n == 0 ? ReplayedBase(tag, sel)
                    : reachBlock && full == null ? ReplayedReduced(tag, n, sel, flows, skipped)
                    : Replayed(n, sel);
                if (reachBlock && full != null) sinceFlows.UnionWith(flows);
                string summary = $"{_pass} passed, {_fail} failed ({t.Elapsed.TotalSeconds:F0} s)";
                Console.WriteLine(summary);
                Console.WriteLine(BlockEnd(tag, summary));
                Fingerprint(tag, MutantLoop.Strict(n));
                if (loop.Reach(tag, n, sel, _fail == 0 && !threw, reached) is { } why) throw new StopRun(why);
                // a block that threw outside its flows: the canary at once
                if (loop.End(tag, n, threw)) RunCanary();
            }
        }
        catch (StopRun e)
        {
            Console.WriteLine($"STOP {e.Message}");
            code = 2;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"STOP an exception outside any block: {ex}");
            code = 2;
        }
        finally
        {
            switch_.Now = "0";
            switch_.Tracking = false;
            battlefieldClosureRan_ = null;
            battlefieldUsed_ = null;
            // mutant-speed-3: each cleanup step on its own, a throw printed (after BYE every verdict is written; an
            // exception escaping here was the exit 0xE0434352 after BYE of R3 and B4, with no stack in the log)
            Cleanup("the script engine", () =>
            {
                scripts?.Dispose();
                scripts = null;
            });
            Cleanup("the snapshot", CloseSnapshot);
            Cleanup("the world tables", DropWorldTables);
            Cleanup("the char locks", UnlockChars);
            Cleanup("the fingerprint's connection", () =>
            {
                fpDb_?.Dispose();
                fpDb_ = null;
            });
        }
        return code;
    }

    // mutant-speed-3: one cleanup step of the mutants mode; a throw is printed (CLEANUP-THREW) and the rest go on
    private static void Cleanup(string what, Action step)
    {
        try
        {
            step();
        }
        catch (Exception e)
        {
            Console.WriteLine($"CLEANUP-THREW {what}: {e.GetType().FullName}: {e.Message}".Replace("\n", " "));
        }
    }

    // one selector replayed as `replay <selector> --fail-fast --no-gate` replays it (Main), on the union's loaded flows
    // and locked ids; true when it threw outside its flows (printed as Main prints it: FAIL exception)
    private static bool RunBlock(List<Flow> all, string sel, PacketStore store)
    {
        try
        {
            var chosen = Select(all, sel);
            if (chosen == null) return false;
            if (chosen.FirstOrDefault(f => f.Stub) is { } stub)
                throw new InvalidOperationException($"{stub.Name}: picked, but the plan's union left it unparsed");
            if (!FitsRange(chosen)) return false;
            var ids = chosen.SelectMany(f => CharsFor(all.IndexOf(f), f.Chars.Count)).ToList();
            Console.WriteLine(NoGateLine);
            CleanupPartyCheck(ids);
            string stoppedAt = _fail > 0 ? GateStopLabel(true) : null;
            var ran = new List<string>();
            foreach (var f in chosen)
            {
                if (stoppedAt != null) break;
                int failedBefore = _fail;
                Replay(f, all.IndexOf(f), store);
                ran.Add(f.Name);
                if (_fail > failedBefore) stoppedAt = f.Name;
            }
            if (stoppedAt != null)
                Console.WriteLine(FailFastSummary(stoppedAt, ran, chosen.Select(f => f.Name).ToList()));
            else CoverageGate(coverage_, all, null, null);
            return false;
        }
        catch (Exception ex)
        {
            _fail++;
            Console.WriteLine($"FAIL exception: {ex}");
            return true;
        }
        finally
        {
            if (world_ != null) world_.Chars = null;
        }
    }

    // ---- the fingerprints -------------------------------------------------------------------------------------------

    private static Dictionary<string, string> lastParts_ = new();
    private static Dictionary<string, string> lastDb_ = new();

    // the statics a mutant could leave changed: every static field of XI.QuestContent (the compiler's lambda caches
    // and the schema's own variant caches __c<n>_<F> aside: each block clears and makes those), the named ones of
    // XI.Zone and XI.Common, and the harness's process caches. {field: hash}; the hash of them all
    // fix round I1 (a reach plan, Mutants): wide, the statics of the other XI assemblies too (WideStatics); opaque (not
    // null), per XI.QuestContent field, the leaves its hash cannot see (ValueHasher.Opaque); wideOpaque, the same for
    // the wide fields. Re-review R1: with wide (a reach plan) XI.QuestContent's static auto-properties too (their
    // backing fields); without, the list as it was
    internal static string StaticFingerprint(out Dictionary<string, string> parts,
                                             Dictionary<string, List<string>> opaque = null,
                                             IReadOnlyList<FieldInfo> wide = null,
                                             Dictionary<string, List<string>> wideOpaque = null)
    {
        parts = new Dictionary<string, string>(StringComparer.Ordinal);
        var fields = QuestContentStatics(backing: wide != null);
        int qc = fields.Count;
        foreach (var (type, name) in NamedStatics)
        {
            var f = type.GetField(name, StaticFlags) ??
                    throw new InvalidOperationException(
                        $"the static fingerprint names {type.FullName}.{name}, which is gone");
            fields.Add(f);
        }
        int named = fields.Count;
        if (wide != null) fields.AddRange(wide);
        using var sha = System.Security.Cryptography.SHA256.Create();
        var all = new StringBuilder();
        for (int i = 0; i < fields.Count; i++)
        {
            var f = fields[i];
            var into = i < qc ? opaque : i >= named ? wideOpaque : null;
            var h = new ValueHasher { Opaque = into != null ? new List<string>() : null };
            h.Value(f.GetValue(null));
            string hash = h.Hash();
            string name = $"{f.DeclaringType.FullName}.{f.Name}";
            parts[name] = hash;
            if (h.Opaque is { Count: > 0 }) into[name] = h.Opaque;
            all.Append(hash);
        }
        return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(all.ToString()))).Substring(0, 16)
            .ToLowerInvariant();
    }

    private const BindingFlags StaticFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic |
                                             BindingFlags.DeclaredOnly;

    // every static field of XI.QuestContent but the compiler's and the schema's variant caches; backing (a reach plan,
    // re-review R1): a static auto-property's backing field too
    internal static List<FieldInfo> QuestContentStatics(bool backing = false)
    {
        var fields = new List<FieldInfo>();
        foreach (var t in typeof(XI.QuestContent.Zone).Assembly.GetTypes().Where(ListedType)
                     .OrderBy(t => t.FullName, StringComparer.Ordinal))
            fields.AddRange(HashedStatics(t, backing).Where(f => !SchemaVariant.IsMatch(f.Name))
                .OrderBy(f => f.Name, StringComparer.Ordinal));
        return fields;
    }

    // a type whose statics the fingerprint lists: not an open generic one (its statics live per closed instantiation,
    // which no reflection lists: GenericStatics, the reach tripwire), not the compiler's (`<>c` lambda caches, `<>O`
    // method-group caches, <PrivateImplementationDetails>). A file-local type (`file class`, metadata name
    // `<File>F<hex>__Name`) is source code, not the compiler's: kept (second re-review I1)
    internal static bool ListedType(Type t) => !t.ContainsGenericParameters && !CompilerType(t);

    // a compiler-generated type: its name starts with '<' and is not a file-local type's
    internal static bool CompilerType(Type t) => t.Name.StartsWith('<') && !FileLocalName.IsMatch(t.Name);

    private static readonly Regex FileLocalName = new(@"^<[^>]+>F[0-9A-F]+__", RegexOptions.CultureInvariant);

    // a type's static fields the fingerprint hashes: not constants, not the compiler's own (`<>`-named). backing
    // (re-review R1: a reach plan): a static auto-property's backing field `<X>k__BackingField` is kept; without, every
    // `<`-named field is dropped, as the default and plain --one-process always did
    internal static IEnumerable<FieldInfo> HashedStatics(Type t, bool backing) =>
        t.GetFields(StaticFlags).Where(f => !f.IsLiteral &&
                                            !(backing ? f.Name.StartsWith("<>", StringComparison.Ordinal)
                                                : f.Name.StartsWith('<')));

    // re-review R1: the static fields that open generic types declare (one per closed instantiation, which the
    // fingerprint cannot list), the compiler's types and fields aside: "Type.field"
    internal static List<string> GenericStatics(IEnumerable<Type> types) =>
        types.Where(t => t.ContainsGenericParameters && !CompilerType(t))
            .SelectMany(t => HashedStatics(t, true).Where(f => !SchemaVariant.IsMatch(f.Name))
                            .Select(f => $"{t.FullName}.{f.Name}"))
            .OrderBy(x => x, StringComparer.Ordinal).ToList();

    // fix round I1: the statics of the src assemblies other than XI.QuestContent (XI.Zone, XI.Quests, XI.Script, ...,
    // every XI.* assembly the harness references, loaded here), which a reach plan fingerprints too: a mutant's code
    // can write one through the API it calls, and a later skipped flow would read it. Aside: the named ones (already
    // in), the compiler's, [ThreadStatic] ones (scoped to a call: the transaction, the prefetch read set) and
    // WideAside's, which change by design with every world and that no flow reads back
    // re-review R1: a static auto-property's backing field included (HashedStatics, backing)
    internal static List<FieldInfo> WideStatics()
    {
        var named = NamedStatics.Select(x => $"{x.Item1.FullName}.{x.Item2}").ToHashSet(StringComparer.Ordinal);
        var fields = new List<FieldInfo>();
        foreach (var a in WideAssemblies())
            foreach (var t in a.GetTypes().Where(ListedType).OrderBy(t => t.FullName, StringComparer.Ordinal))
                fields.AddRange(HashedStatics(t, true)
                    .Where(f => f.GetCustomAttribute<ThreadStaticAttribute>() == null &&
                                !named.Contains($"{t.FullName}.{f.Name}") &&
                                !WideAside.ContainsKey($"{t.FullName}.{f.Name}"))
                    .OrderBy(f => f.Name, StringComparer.Ordinal));
        return fields;
    }

    // the wide statics' assemblies: every XI.* assembly the harness references (transitively), the harness's own
    // (XI.Verify.*) and XI.QuestContent aside, in name order
    internal static List<Assembly> WideAssemblies()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var todo = new Queue<Assembly>();
        todo.Enqueue(typeof(Program).Assembly);
        var found = new List<Assembly>();
        while (todo.Count > 0)
        {
            var a = todo.Dequeue();
            foreach (var r in a.GetReferencedAssemblies())
                if (r.Name is { } n && n.StartsWith("XI.", StringComparison.Ordinal) && seen.Add(n))
                {
                    var loaded = Assembly.Load(r);
                    todo.Enqueue(loaded);
                    if (!n.StartsWith("XI.Verify", StringComparison.Ordinal) && n != "XI.QuestContent")
                        found.Add(loaded);
                }
        }
        return found.OrderBy(a => a.GetName().Name, StringComparer.Ordinal).ToList();
    }

    // the wide statics a reach plan leaves out, each with why (found by the base's per-flow fingerprints: each
    // changes with every world, by design, and no flow reads what an earlier one left there)
    internal static readonly Dictionary<string, string> WideAside = new(StringComparer.Ordinal)
    {
        ["XI.Script.LuaState.states_"] = "one slot per LuaState, each world's added by its constructor and nulled " +
                                         "by its Dispose (LuaState.cs:48-89): a flow reads only its own world's slot",
    };

    // re-review R1: the wide generic types' statics reviewed (the reach tripwire stops on any other: the fingerprint
    // cannot list a closed instantiation's statics), each with why no flow can carry state through it
    internal static readonly Dictionary<string, string> WideGenericReviewed = new(StringComparer.Ordinal)
    {
    };

    // the wide statics whose leaves the hash takes by type only, reviewed (the walk names any other in its WARNING):
    // each holds a value made once that no code changes after
    internal static readonly Dictionary<string, string> WideUnseenReviewed = new(StringComparer.Ordinal)
    {
        ["XI.Common.SchedulerToken.CancelledSource"] = "a token source cancelled when made (Scheduler.cs:22); " +
                                                       "cancelling is one-way",
        ["XI.Script.ScriptFileWatcher.ChangeOrder"] = "a comparer over a static comparison (ScriptFileWatcher.cs:71)",
        ["XI.World.HttpApi.JsonOpts"] = "the HTTP API's serializer options, set once (HttpServer.cs:34); no flow " +
                                        "serves HTTP",
    };

    internal static readonly Regex SchemaVariant = new($"^{MutantSchema.VariantCachePrefix}[0-9]+_");

    // the fingerprinted memo caches of constant tables, made on first use and the same in every world: made before
    // the first fingerprint, so a mutant's block that first reaches one (a shared handler label in a failure's text
    // names its zone; a string's Shift-JIS) is no change. N2's M29 stopped the process on zoneConstNames_ so
    internal static void PrimeMemos()
    {
        XI.Zone.ZoneHost.ZoneConstName(0);
        XI.Zone.Sjis.FromUnicode("");
    }

    internal static readonly string[] PrimedMemos = { "zoneConstNames_", "map_" };

    // the XI.Zone / XI.Common statics of the design (section 2.2) and the harness's process caches (not
    // csharpModules_, which each block makes again: ResetRun; not loader_: the char loader caches database rows as the
    // flows read them (ItemData) and takes each world's hooks)
    private static readonly (Type, string)[] NamedStatics =
    {
        (typeof(XI.Zone.GameOkPackets), "AttrOverride"), (typeof(XI.Zone.MountUtils), "SpeedLimit"),
        (typeof(XI.Zone.MountUtils), "MountSpeed"), (typeof(XI.Zone.MountUtils), "BaseSpeed"),
        (typeof(XI.Zone.ZoneHost), "zoneConstNames_"), (typeof(XI.Zone.Sjis), "map_"),
        (typeof(XI.Common.EarthTime), "offsetMs_"),
        (typeof(Program), nameof(zoneNpcs_)), (typeof(Program), nameof(itemStackExempt_)),
        (typeof(Program), nameof(worldSnapshot_)), (typeof(Program), nameof(stateTables_)),
    };

    // a value's hash over its graph: primitives and strings by value, collections by their elements, objects of XI's
    // own assemblies (and value types) by their fields, anything else (a database, a regex) by its type only.
    // fix round I1: Opaque (when not null) collects the leaves whose state the hash cannot see: an object hashed by its
    // type only that has instance fields and is not of an immutable kind (OpaqueLeaf), a delegate whose target has
    // fields (a closure's captures, an instance method's object), a database. The hash itself is unchanged
    internal sealed class ValueHasher
    {
        private readonly StringBuilder sb_ = new();
        private readonly Dictionary<object, int> seen_ = new(ReferenceEqualityComparer.Instance);
        private int budget_ = 5_000_000;
        public List<string> Opaque;

        private void Unseen(string what)
        {
            if (Opaque != null && Opaque.Count < 16 && !Opaque.Contains(what)) Opaque.Add(what);
        }

        // a leaf hashed by its type only whose state that hides: one with instance fields, not of a kind whose state
        // never changes after it is made (a regex, a culture, an encoding, a comparer of the BCL's)
        internal static bool OpaqueLeaf(Type t)
        {
            if (!HasFields(t)) return false;
            return !(typeof(Regex).IsAssignableFrom(t) || typeof(CultureInfo).IsAssignableFrom(t) ||
                     typeof(Encoding).IsAssignableFrom(t) || typeof(StringComparer).IsAssignableFrom(t) ||
                     typeof(CompareInfo).IsAssignableFrom(t) || t == typeof(Version) || t == typeof(Uri));
        }

        internal static bool HasFields(Type t)
        {
            for (var c = t; c != null && c != typeof(object); c = c.BaseType)
                if (c.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic |
                                BindingFlags.DeclaredOnly).Length > 0)
                    return true;
            return false;
        }

        public string Hash() =>
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(sb_.ToString())))
                .Substring(0, 16).ToLowerInvariant();

        public void Value(object o)
        {
            if (--budget_ < 0) throw new InvalidOperationException("the static fingerprint's graph is too large");
            if (o == null) { sb_.Append('~'); return; }
            var t = o.GetType();
            if (t.IsPrimitive || t.IsEnum || o is string || o is decimal)
            {
                sb_.Append(t.Name).Append(':').Append(Convert.ToString(o, CultureInfo.InvariantCulture)).Append(';');
                return;
            }
            if (o is Type ty) { sb_.Append("t:").Append(ty.FullName).Append(';'); return; }
            if (!t.IsValueType)
            {
                if (seen_.TryGetValue(o, out int id)) { sb_.Append('@').Append(id).Append(';'); return; }
                seen_[o] = seen_.Count;
            }
            // a delegate by its method only: a world's hooks (GameOkPackets.AttrOverride, the char loader's) are new
            // closures over each new world, the same code
            if (o is Delegate d)
            {
                foreach (var one in d.GetInvocationList())
                {
                    sb_.Append("d:").Append(one.Method.DeclaringType?.FullName).Append('.').Append(one.Method.Name)
                        .Append(';');
                    if (Opaque != null && one.Target != null && HasFields(one.Target.GetType()))
                        Unseen($"a delegate over a {one.Target.GetType().FullName} ({one.Method.Name})");
                }
                return;
            }
            if (o is IDatabase)
            {
                sb_.Append("db:").Append(t.FullName).Append(';');
                if (Opaque != null) Unseen($"a database {t.FullName}");
                return;
            }
            if (o is Array a)
            {
                sb_.Append('[');
                foreach (var x in a) Value(x);
                sb_.Append(']');
                return;
            }
            if (o is System.Collections.IEnumerable e && t.Namespace != null &&
                t.Namespace.StartsWith("System.Collections", StringComparison.Ordinal))
            {
                sb_.Append(t.Name).Append('[');
                foreach (var x in e) Value(x);
                sb_.Append(']');
                return;
            }
            // XI's own objects and every struct (a dictionary's KeyValuePair, a tuple) by their fields
            if (Ours(t) || t.IsValueType)
            {
                sb_.Append(t.Name).Append('{');
                for (var c = t; c != null && c != typeof(object); c = c.BaseType)
                    foreach (var f in c.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic |
                                                  BindingFlags.DeclaredOnly))
                    {
                        sb_.Append(f.Name).Append('=');
                        Value(f.GetValue(o));
                    }
                sb_.Append('}');
                return;
            }
            sb_.Append("o:").Append(t.FullName).Append(';');
            // re-review R3: the reflection only when collecting (a reach plan); the default path pays nothing
            if (Opaque != null && OpaqueLeaf(t)) Unseen(t.FullName);
        }

        private static bool Ours(Type t) =>
            t.Assembly.GetName().Name is { } n && n.StartsWith("XI.", StringComparison.Ordinal);
    }

    // the fingerprint's own connection (MySqlConnector: CHECKSUM TABLE is no SELECT for ResultSet), kept for the run
    private static MySqlConnector.MySqlConnection fpDb_;

    private static List<(string A, string B)> Query(string q)
    {
        if (fpDb_ == null)
        {
            fpDb_ = new MySqlConnector.MySqlConnection(StateConnectionString);
            fpDb_.Open();
        }
        using var cmd = new MySqlConnector.MySqlCommand(q, fpDb_);
        using var r = cmd.ExecuteReader();
        var rows = new List<(string, string)>();
        while (r.Read())
            rows.Add((Convert.ToString(r.GetValue(0), CultureInfo.InvariantCulture),
                      r.FieldCount > 1 ? Convert.ToString(r.GetValue(1), CultureInfo.InvariantCulture) : null));
        return rows;
    }

    // the tables of the database fingerprint: every base table with no charid column, the private world tables
    // (golden_*, restored at each world) aside
    private static List<string> FingerprintTables() =>
        Query("SELECT t.table_name FROM information_schema.tables t WHERE t.table_schema = DATABASE() " +
              "AND t.table_type = 'BASE TABLE' AND t.table_name NOT LIKE 'golden\\_%' AND NOT EXISTS (SELECT 1 " +
              "FROM information_schema.columns c WHERE c.table_schema = t.table_schema AND " +
              "c.table_name = t.table_name AND c.column_name = 'charid') ORDER BY t.table_name")
            .Select(r => r.A).ToList();

    // the tables CHECKSUM TABLE sums: those with no charid column; a reach plan's (fix round I1) the charid tables too
    internal static List<string> SummedTables(List<string> plain, List<string> charTables, bool reach) =>
        reach ? plain.Concat(charTables).Distinct().OrderBy(t => t, StringComparer.Ordinal).ToList() : plain;

    // the tables with a charid column (Cleanup's), the private world tables aside: listed once a run
    private static List<string> CharIdTables() =>
        Query("SELECT DISTINCT table_name FROM information_schema.columns WHERE table_schema = DATABASE() " +
              "AND column_name = 'charid' AND table_name NOT LIKE 'golden\\_%' ORDER BY table_name")
            .Select(r => r.A).ToList();

    private static Dictionary<string, string> DbChecksums(List<string> tables)
    {
        var sums = new Dictionary<string, string>(StringComparer.Ordinal);
        for (int i = 0; i < tables.Count; i += 50)
            foreach (var (t, sum) in
                     Query("CHECKSUM TABLE " + string.Join(", ", tables.Skip(i).Take(50).Select(t => $"`{t}`"))))
                sums[t] = sum;
        return sums;
    }

    // the checksums (one CHECKSUM TABLE pass: sums) and their hash, and the rows of the ids in every charid table,
    // chars and accounts (Cleanup's tables)
    private static string DbFingerprint(List<string> tables, List<string> charTables, List<uint> ids, out long rows,
                                        out Dictionary<string, string> sums)
    {
        sums = DbChecksums(tables);
        string text = string.Join("|", sums.OrderBy(k => k.Key, StringComparer.Ordinal)
            .Select(k => $"{k.Key}={k.Value}"));
        string inList = string.Join(",", ids);
        var counts = charTables.Select(t => $"(SELECT COUNT(*) FROM `{t}` WHERE charid IN ({inList}))")
            .Append($"(SELECT COUNT(*) FROM accounts WHERE id IN ({inList}))")
            .Append($"(SELECT COUNT(*) FROM accounts_parties WHERE partyid IN ({inList}) OR allianceid IN ({inList}))");
        rows = long.Parse(Query("SELECT " + string.Join(" + ", counts)).Single().A, CultureInfo.InvariantCulture);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(text)))
            .Substring(0, 16).ToLowerInvariant();
    }

    // the tables whose checksums differ from the last fingerprint's
    private static string DbDifference(Dictionary<string, string> now) =>
        string.Join(", ", now.Where(k => !lastDb_.TryGetValue(k.Key, out var v) || v != k.Value).Select(k => k.Key)
            .Take(8));
}
