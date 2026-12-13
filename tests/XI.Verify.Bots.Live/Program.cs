using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading;
using MySqlConnector;
using XI.Bots;
using StatsRow = (long Ticks, double P50, double P99, double Max, long Dropped, long Sessions, long Pending, long Chars, long HeapMb,
                  long WsMb, System.DateTime At);

// XI.Verify.Bots.Live -- a load / soak run of the whole C# stack against bots that speak the real protocol
// (tools/XI.Bots): XI.Host world, search, profile, login and two map processes as child processes, on a port block of
// their own (55xxx) and a database of their own (xidb_bots, made fresh from xidb's schema and static data each run).
//
//   0. the host-stall rule (HostStalled) on fixed windows from a failed run
//   1. xidb_bots: every xidb table (CREATE TABLE LIKE), the static rows (accounts, chars and the other player tables
//      left empty), the triggers; zone_settings: West Ronfaure (100) on map A 127.0.0.1:55232, Northern San d'Oria
//      (231) on map B 127.0.0.1:55233, every other zone on 55299 (nothing listens there)
//   2. the stack: world (router 55003, no HTTP), search 55002, profile 55220 / IRC 55240, map A, map B, login (auth
//      55231, data 55230, view 55001, its 0x0B naming search 55002); every port checked free first
//   3. N bots (default 20) at once: auth create + login, the lobby's name check and char create
//   4. their chars moved to West Ronfaure (pos 0,0,0: the zone's onZoneIn places them)
//   5. N bots at once: auth login, lobby select, the map login; seeing each other (0x00D), say / shout / a tell round
//      the ring, an emote each, /sea; a soak of walking and chatter; the zone line to Northern San d'Oria (map B) and
//      back; /logout
//   6. afterwards: no accounts_sessions row left, no exception or error line in any server log, the map tick and the
//      memory within bounds; the round trip and tick numbers
//
//   XI.Verify.Bots.Live [bots=20] [soak=60] [laps=1] [tick=300] [keepdb=1] [prefetch=0: the maps load chars in the tick]
// The last line is "N passed, M failed"; exit 0 only when nothing failed (3 = the database is not reachable).
internal static class Program
{
    private static int _pass, _fail;

    private const string Db = "xidb_bots", Source = "xidb";
    private const int DbPort = 3307;
    // a steady window holds no bot's 0x00B within this of its ends (the stats line and the packet each take a moment to come in)
    private static readonly TimeSpan ZoneOutSlack = TimeSpan.FromSeconds(1);
    // a host-wide stall's signs in one map's window: idle (no session, none pending) and ticking under HostStallRate of its
    // idle windows' median rate, or a tick of HostStallMs or more. An idle map's rate is a clock (WaitForIngress(2) rounds up
    // to the 15.625 ms timer: about 64 a second); a rate, not a count, as a window closes at the first tick past its 5 s, so a
    // stall across its end makes it longer, not shorter of ticks
    private const double HostStallRate = 0.85;
    private const double HostStallMs = 1000;
    // the steady check's longest tick. A shorter host-wide pause is set aside too: a window of one map with a tick this
    // long or more, while an overlapping idle window of the other map, with no tick this long of its own, ran at least
    // half as long short of its idle median rate (a busy window's ticks, or an idle one's long tick, may be its own
    // work: only a quiet idle clock counts). 2026-12-12 (main f4cd88ffa): mapA steady with one 598 ms tick (the same
    // window's p99 46.48 ms), while idle mapB's overlapping window ran 275 ticks in 5.05 s against its median 63.9/s
    // (about 750 ms short), 0.852 of it, above the rate sign's 0.85. The rate sign stays: an idle window just after a
    // herd leaves dips to 0.71-0.92 with its own departure saves, where one mid-run holds 0.99-1.02
    private const double SteadyMaxMs = 250;

    private static bool Idle(StatsRow x) => x.Sessions == 0 && x.Pending == 0;

    // ticks a second over window i (stats[i-1].At to stats[i].At); the first window's start is not known
    private static double Rate(List<StatsRow> stats, int i) =>
        i < 1 ? double.NaN : stats[i].Ticks / Math.Max(0.001, (stats[i].At - stats[i - 1].At).TotalSeconds);

    // per window: its stall sign, the time an idle window lost (its ticks short of the idle median rate, in ms; 0 when
    // not idle or not known), and what shows them (for the check's detail)
    private static (bool Sign, double LostMs, string Why)[] StallSigns(List<StatsRow> stats)
    {
        var rates = Enumerable.Range(1, Math.Max(0, stats.Count - 1)).Where(i => Idle(stats[i])).Select(i => Rate(stats, i)).OrderBy(r => r).ToList();
        double median = rates.Count < 5 ? 0 : rates[rates.Count / 2]; // 5 idle windows at least, else the rate tells nothing
        return stats.Select((x, i) =>
        {
            double rate = Rate(stats, i);
            bool known = Idle(x) && median > 0 && i >= 1;
            bool slowIdle = known && rate < HostStallRate * median;
            double seconds = i < 1 ? 0 : (stats[i].At - stats[i - 1].At).TotalSeconds;
            double lost = known ? Math.Max(0, seconds * median - x.Ticks) / median * 1000 : 0;
            string why = FormattableString.Invariant($"{x.Ticks} ticks, {rate:0.0}/s (idle median {median:0.0}/s");
            if (known) why += FormattableString.Invariant($", {lost:0} ms short");
            why += FormattableString.Invariant($"), max {x.Max:0.0} ms");
            return (x.Max >= HostStallMs || slowIdle, lost, why);
        }).ToArray();
    }

    // a window of one map set aside for a stall of the whole host: it shows a stall's sign and so does a window of the
    // other map overlapping it; or its longest tick is SteadyMaxMs or more and an overlapping idle window of the other
    // map, with no tick that long of its own, lost at least half as long. One map slow alone is never set aside.
    // Returns the other map's window that shows it, or null
    private static string HostStalled(List<StatsRow> stats, int i, List<StatsRow> other)
    {
        if (i < 1) return null;
        bool sign = StallSigns(stats)[i].Sign, pause = stats[i].Max >= SteadyMaxMs;
        if (!sign && !pause) return null;
        var signs = StallSigns(other);
        DateTime from = stats[i - 1].At, to = stats[i].At;
        for (int j = 1; j < other.Count; j++)
        {
            if (other[j].At <= from || other[j - 1].At >= to) continue;
            if (sign && signs[j].Sign) return signs[j].Why;
            if (pause && signs[j].LostMs >= stats[i].Max / 2 && other[j].Max < SteadyMaxMs) return signs[j].Why;
        }
        return null;
    }
    private const int World = 55003, Search = 55002, Profile = 55220, Irc = 55240, MapA = 55232, MapB = 55233,
                      Auth = 55231, Data = 55230, View = 55001, Nowhere = 55299;
    private const ushort WestRonfaure = 100, NorthernSandoria = 231;

    private static void Check(string name, bool ok, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {name}" + (detail.Length > 0 ? $"  ({detail})" : ""));
    }

    private static string FindRoot()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var cand = d.FullName;
            if (File.Exists(Path.Combine(cand, "data", "grades.yaml"))) return cand;
        }
        throw new DirectoryNotFoundException("data (grades.yaml) not found above " + AppContext.BaseDirectory);
    }

    // XI.Host.dll as the build left it beside this suite (the same configuration)
    private static string FindHost()
    {
        var baseDir = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        string tfm = baseDir.Name, config = baseDir.Parent?.Name ?? "Debug";
        for (var d = baseDir; d != null; d = d.Parent)
        {
            var cand = Path.Combine(d.FullName, "src", "XI.Host", "bin", config, tfm, "XI.Host.dll");
            if (File.Exists(cand)) return cand;
        }
        return null;
    }

    // the host-stall rule on fixed windows: 2026-12-12's run (main f4cd88ffa, run 3) as mapA's and mapB's stats rows
    private static void CheckStallRule()
    {
        var t0 = new DateTime(2026, 12, 12, 16, 20, 0);
        // mapB: 12 windows of 5.05 s, idle at 322 ticks (63.8/s, longest tick 8 ms); window `at` (6, the one
        // overlapping mapA's window 6 most) runs `ticks`, with a `max` tick, and with `busy` 20 sessions
        List<StatsRow> RowsB(int ticks, bool busy = false, double max = 8.0, int at = 6) => Enumerable.Range(0, 12)
            .Select(k =>
            {
                long n = busy && k == at ? 20 : 0;
                return ((long)(k == at ? ticks : 322), 0.1, 2.0, k == at ? max : 8.0, 0L, n, 0L, n, 27L, 143L,
                        t0.AddSeconds(5.05 * k));
            }).ToList();
        // mapA steady: 20 sessions, 300 ticks every 5 s from 0.36 s after mapB's lines; window 6 with a `max` tick
        List<StatsRow> RowsA(double max) => Enumerable.Range(0, 12).Select(k =>
            (300L, 0.6, k == 6 ? 46.5 : 8.0, k == 6 ? max : 10.0, 0L, 20L, 0L, 20L, 48L, 186L,
             t0.AddSeconds(0.36 + 5.0 * k)))
            .ToList();
        Check("the stall rule: a 598 ms tick while the idle map ran 47 ticks (about 740 ms) short: set aside",
              HostStalled(RowsA(597.8), 6, RowsB(275)) != null);
        Check("  the same tick with the idle map on time: kept", HostStalled(RowsA(597.8), 6, RowsB(322)) == null);
        Check("  the idle map 13 ticks (about 200 ms) short, under half the tick: kept",
              HostStalled(RowsA(597.8), 6, RowsB(309)) == null);
        Check("  the idle map 47 ticks short with a 400 ms tick of its own: kept",
              HostStalled(RowsA(597.8), 6, RowsB(275, max: 400)) == null);
        Check("  the idle map 47 ticks short in the window before, not overlapping: kept",
              HostStalled(RowsA(597.8), 6, RowsB(275, at: 5)) == null);
        Check("  the other map busy, 47 ticks short: kept (only an idle clock counts)",
              HostStalled(RowsA(597.8), 6, RowsB(275, busy: true)) == null);
        Check("  the other map busy with a 1566 ms tick of its own: kept",
              HostStalled(RowsA(597.8), 6, RowsB(322, busy: true, max: 1566)) == null);
        Check("  a 3303 ms tick while the idle map lost a third of its ticks: set aside (2026-11-06)",
              HostStalled(RowsA(3303), 6, RowsB(215)) != null);
    }

    private static int Main(string[] argv)
    {
        var o = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var a in argv)
        {
            int eq = a.IndexOf('=');
            if (eq > 0) o[a.Substring(0, eq)] = a.Substring(eq + 1);
        }
        int Arg(string k, int d) => o.TryGetValue(k, out var v) ? int.Parse(v, CultureInfo.InvariantCulture) : d;
        int bots = Arg("bots", 20), soak = Arg("soak", 60), laps = Arg("laps", 1), tick = Arg("tick", 300), prefetch = Arg("prefetch", 1);

        Console.WriteLine("0. the host-stall rule on fixed windows");
        CheckStallRule();

        string admin = $"Server=127.0.0.1;Port={DbPort};User ID=root;Password=root;AllowUserVariables=true;Default Command Timeout=120";
        try
        {
            using var c = new MySqlConnection(admin);
            c.Open();
        }
        catch (Exception e)
        {
            Console.WriteLine($"DB not reachable ({e.GetType().Name}: {e.Message})");
            return 3;
        }

        var procs = new List<HostProc>();
        var sw = Stopwatch.StartNew();
        try
        {
            Console.WriteLine($"1. {Db} from {Source}'s schema and static data");
            MakeDatabase(admin);

            Console.WriteLine("2. the stack on its own ports");
            var host = FindHost();
            Check("XI.Host.dll built beside the suite", host != null);
            if (host == null) return Finish();
            string root = FindRoot();
            var ports = new[] { World, Search, Profile, Irc, MapA, MapB, Auth, Data, View };
            Check("no port of the run is a live one", ports.All(p => !Endpoints.Forbidden.Contains(p)));
            var busy = ports.Where(p => !PortFree(p)).ToList();
            Check("every port of the run is free", busy.Count == 0, busy.Count == 0 ? "" : "busy: " + string.Join(",", busy));
            if (busy.Count > 0) return Finish();

            string logDir = Path.Combine(AppContext.BaseDirectory, "bots-logs");
            Directory.CreateDirectory(logDir);
            string common = $"root=\"{root}\" db.port={DbPort} db.name={Db} ipc=tcp://127.0.0.1:{World} bind=127.0.0.1 roe=1";
            HostProc Start(string name, string args)
            {
                var p = new HostProc(name, host, root, args, Path.Combine(logDir, name + ".log"));
                procs.Add(p);
                return p;
            }
            var world = Start("world", $"world {common} http=0 dailytally=0");
            var search = Start("search", $"search {common} search={Search} expire=0");
            var profile = Start("profile", $"profile {common} profile={Profile} irc={Irc} auth.ip=127.0.0.1");
            var mapA = Start("mapA", $"map {common} ip=127.0.0.1 port={MapA} stats=5 prefetch={prefetch}");
            var mapB = Start("mapB", $"map {common} ip=127.0.0.1 port={MapB} stats=5 prefetch={prefetch}");
            var login = Start("login", $"login {common} auth={Auth} data={Data} view={View} self=127.0.0.1:{Auth} search={Search}");
            bool up = WaitFor(() => world.Saw("IPC router bound") && search.Saw($"listening on {Search}") && profile.Saw($"listening on {Profile}") &&
                                    mapA.Saw($"map: UDP {MapA}") && mapB.Saw($"map: UDP {MapB}") && login.Saw($"auth {Auth}"), 180_000);
            Check("world, search, profile, two maps and login up", up, $"{sw.Elapsed.TotalSeconds:0} s");
            Check("each map holds its one zone", mapA.Saw("Zones assigned to this process: 1") && mapB.Saw("Zones assigned to this process: 1"));
            if (!up)
            {
                foreach (var p in procs)
                    foreach (var l in p.Lines.TakeLast(8)) Console.WriteLine($"    {p.Name} | {l}");
                return Finish();
            }
            foreach (var p in procs) p.MarkBaseline();

            var cfg = new SwarmConfig
            {
                Endpoints = new Endpoints { Host = "127.0.0.1", Auth = Auth, Data = Data, View = View },
                Bots = bots, SoakSeconds = soak, Laps = laps, TickMs = tick,
                Log = s => { if (o.ContainsKey("verbose")) Console.WriteLine("    " + s); },
            };
            var swarm = new Swarm(cfg);
            using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(20));

            Console.WriteLine($"3. {bots} bots: accounts and chars through auth and the lobby");
            var t0 = sw.Elapsed;
            swarm.Create(cts.Token).GetAwaiter().GetResult();
            int created = swarm.Bots.Count(b => b.CharId != 0);
            Check("every bot made its account and char", created == bots, $"{created}/{bots} in {(sw.Elapsed - t0).TotalSeconds:0.0} s");
            Check("the chars are in xidb_bots", Count(admin, $"SELECT COUNT(*) FROM {Db}.chars WHERE charname LIKE 'Xibot%'") == bots);

            Console.WriteLine("4. the chars to West Ronfaure");
            Exec(admin, $"UPDATE {Db}.chars SET pos_zone = {WestRonfaure}, pos_prevzone = {WestRonfaure}, pos_x = 0, pos_y = 0, pos_z = 0, pos_rot = 0 " +
                        "WHERE charname LIKE 'Xibot%'");

            Console.WriteLine($"5. {bots} bots in game (soak {soak} s, {laps} zone lap(s))");
            var sampler = new MemorySampler(procs);
            t0 = sw.Elapsed;
            swarm.Play(cts.Token).GetAwaiter().GetResult();
            var played = sw.Elapsed - t0;
            sampler.Stop();

            // every bot check, by name across the bots
            var names = swarm.Bots.SelectMany(b => b.Checks.Keys).Distinct().ToList();
            foreach (var name in names)
            {
                var failed = swarm.Bots.Where(b => b.Checks.TryGetValue(name, out var r) && !r.Ok).ToList();
                int had = swarm.Bots.Count(b => b.Checks.ContainsKey(name));
                Check($"bots: {name}", failed.Count == 0 && had == bots,
                      $"{had - failed.Count}/{bots}" + string.Concat(failed.Take(3).Select(b => $"; {b.CharName}: {b.Checks[name].Detail}")));
            }
            var stopped = swarm.Bots.Where(b => b.Failure != null).ToList();
            Check("no bot stopped early", stopped.Count == 0, string.Join("; ", stopped.Take(5).Select(b => $"{b.CharName}: {b.Failure}")));
            Check("every bot zoned out and back", swarm.Bots.All(b => b.ZoneIns >= 1 + 2 * laps), string.Join(",", swarm.Bots.Select(b => b.ZoneIns).Distinct()));

            Console.WriteLine("6. afterwards");
            Thread.Sleep(3000);
            long sessionsLeft = Count(admin, $"SELECT COUNT(*) FROM {Db}.accounts_sessions");
            Check("no accounts_sessions row left", sessionsLeft == 0, $"{sessionsLeft} rows");
            Check("no char left zoning (char_stats.zoning)", Count(admin, $"SELECT COUNT(*) FROM {Db}.char_stats WHERE zoning <> 0") == 0);
            Check("every process still running", procs.All(p => !p.P.HasExited), string.Join(",", procs.Where(p => p.P.HasExited).Select(p => p.Name)));
            foreach (var p in procs)
            {
                var bad = p.ErrorLines();
                Check($"{p.Name}: no exception or error line", bad.Count == 0,
                      bad.Count == 0 ? $"{p.Lines.Count} lines" : $"{bad.Count}: " + string.Join(" | ", bad.Take(4)));
            }

            // the map tick and memory: what MapStatistics would report, from the "map: stats" lines of the play phase
            var statsOf = new[] { mapA, mapB }.ToDictionary(m => m, m => m.Stats());
            foreach (var m in new[] { mapA, mapB })
            {
                var stats = statsOf[m];
                if (stats.Count == 0)
                {
                    Check($"{m.Name}: tick statistics", false, "no map: stats line");
                    continue;
                }
                double p50 = stats.Average(s => s.P50), p99 = stats.Max(s => s.P99), max = stats.Max(s => s.Max);
                long heapFirst = stats[0].HeapMb, heapLast = stats[^1].HeapMb, wsPeak = stats.Max(s => s.WsMb);
                // a steady window: nobody logging in, out or zoning (every session has its char, none pending, the same
                // count as the two windows before and the one after: a logout's session closes after the line that counted
                // it, and a herd's zone-ins still have their game-OK packets and zoneutils::AfterZoneIn, 4 s on, in the
                // window after its last login); the others hold a login or logout herd, whose ticks wait on the database
                // (the saves are synchronous queries in the C++ too; the loads read ahead on a worker unless prefetch=0)
                // Nor a window holding a bot's 0x00B (a zone change or the logout: the save is the tick before it goes out,
                // the session's own queries just before it), ZoneOutSlack either side, any bot's (a zone-out of one map
                // loads the other): what the counts already catch, said outright.
                var zoneOuts = swarm.Bots.SelectMany(b => { lock (b.ZoneOutsAt) return b.ZoneOutsAt.ToList(); }).ToList();
                var steady = stats.Where((s, i) => i > 1 && i < stats.Count - 1 && s.Pending == 0 && s.Sessions == s.Chars &&
                                                   s.Sessions == stats[i - 1].Sessions && s.Sessions == stats[i - 2].Sessions &&
                                                   s.Sessions == stats[i + 1].Sessions &&
                                                   !zoneOuts.Any(t => t > stats[i - 1].At - ZoneOutSlack && t < s.At + ZoneOutSlack)).ToList();
                // A steady window the whole host stalled in is set aside (neither steady nor herd): both maps show a
                // stall's sign in overlapping windows (HostStalled). The 2026-11-06 failure was such a window (mapA
                // steady, max 3303 ms, while mapB with no char lost a third of its ticks); so was 2026-12-05's (mapA
                // idle at 111 ticks, p99 45.8 ms, while mapB stalled 3204 ms); and 2026-12-12's a shorter one (mapA
                // steady, max 598 ms, while idle mapB's window ran about 750 ms short: SteadyMaxMs).
                var otherMap = m == mapA ? mapB : mapA;
                var stalls = steady.Select(s => (Row: s, Why: HostStalled(stats, stats.IndexOf(s), statsOf[otherMap])))
                                   .Where(x => x.Why != null).ToList();
                var hostStalled = stalls.Select(x => x.Row).ToList();
                steady = steady.Except(hostStalled).ToList();
                var herd = stats.Except(steady).Except(hostStalled).ToList();
                double steadyP99 = steady.Count == 0 ? 0 : steady.Max(s => s.P99), steadyMax = steady.Count == 0 ? 0 : steady.Max(s => s.Max);
                double herdMax = herd.Count == 0 ? 0 : herd.Max(s => s.Max);
                Check($"{m.Name}: map tick bounded while steady",
                      steady.Count > 0 && steadyP99 < 25 && steadyMax < SteadyMaxMs,
                      FormattableString.Invariant($"tick p50 {p50:0.00} ms; {zoneOuts.Count} 0x00B; {steady.Count} steady windows: p99 {steadyP99:0.00} ms, max {steadyMax:0.0} ms; {stats.Sum(s => s.Ticks)} ticks") +
                      string.Concat(stalls.Select(x => FormattableString.Invariant(
                          $"; set aside for a host-wide stall: {x.Row.Ticks} ticks, max {x.Row.Max:0.0} ms, with {otherMap.Name} {x.Why}"))));
                // the C++ watchdog (INACTIVITY_WATCHDOG_PERIOD, 2000 ms) would kill a map stalled that long, but only
                // between ticks: a herd of N logins in one tick is N loads long there as well (about 200 ms each here, on
                // docker). With the loads' reads ahead (MapNetwork.PrefetchLogin) the held logins go a budget's worth per
                // tick; what is left is the first login's zone (loaded on first use) and the zone-out and logout saves
                double herdBound = prefetch != 0 ? Math.Max(4000, bots * 60) : Math.Max(10000, bots * 300);
                Check($"{m.Name}: map tick bounded in a herd", herdMax < herdBound,
                      FormattableString.Invariant($"{herd.Count} herd windows: worst p99 {(herd.Count == 0 ? 0 : herd.Max(s => s.P99)):0.00} ms, max {herdMax:0.0} ms"));
                Check($"{m.Name}: memory bounded", wsPeak < 3000 && heapLast < Math.Max(2 * heapFirst, heapFirst + 300),
                      $"heap {heapFirst} -> {heapLast} MB, working set peak {wsPeak} MB, dropped datagrams {stats[^1].Dropped}");
            }
            foreach (var p in procs)
                Console.WriteLine($"     {p.Name,-7} working set {sampler.First(p)} -> {sampler.Last(p)} MB (peak {sampler.Peak(p)} MB)");

            var rt = swarm.RoundTrips.ToList();
            Check("round trips measured", rt.Count > bots * 100, $"{rt.Count}");
            Console.WriteLine(FormattableString.Invariant(
                $"     {bots} bots, play {played.TotalSeconds:0} s (whole run {sw.Elapsed.TotalSeconds:0} s): {swarm.Summary()}"));
        }
        catch (Exception e)
        {
            Check("the run", false, e.ToString());
        }
        finally
        {
            foreach (var p in procs) p.Dispose();
            if (!o.ContainsKey("keepdb")) { /* xidb_bots stays for a look; the next run makes it afresh */ }
        }
        return Finish();
    }

    private static int Finish()
    {
        Console.WriteLine($"{_pass} passed, {_fail} failed");
        return _fail == 0 ? 0 : 1;
    }

    private static bool PortFree(int port)
    {
        try
        {
            var t = new TcpListener(IPAddress.Loopback, port);
            t.Start();
            t.Stop();
            using var u = new UdpClient(new IPEndPoint(IPAddress.Loopback, port));
            return true;
        }
        catch (SocketException) { return false; }
    }

    private static bool WaitFor(Func<bool> cond, int ms)
    {
        var until = DateTime.UtcNow.AddMilliseconds(ms);
        while (DateTime.UtcNow < until)
        {
            if (cond()) return true;
            Thread.Sleep(100);
        }
        return cond();
    }

    // ---------------------------------------------------------------- the database

    private static void Exec(string cs, string sql)
    {
        using var c = new MySqlConnection(cs);
        c.Open();
        using var cmd = new MySqlCommand(sql, c);
        cmd.ExecuteNonQuery();
    }

    private static long Count(string cs, string sql)
    {
        using var c = new MySqlConnection(cs);
        c.Open();
        using var cmd = new MySqlCommand(sql, c);
        return Convert.ToInt64(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    // player tables: the schema only
    private static bool PlayerTable(string t) =>
        t.StartsWith("accounts") || t.StartsWith("account_") || t.StartsWith("char_") || t == "chars" || t.StartsWith("audit_") ||
        t is "auction_house" or "delivery_box" or "linkshells" or "linkshell_concierge" or "help_desk" or "ip_exceptions" or
             "fishing_contest_entries" or "chocobo_race_quills" or "bcnm_records";

    // xidb is only read, at READ COMMITTED so the copy takes no row locks the live server could wait on
    private static void MakeDatabase(string admin)
    {
        var watch = Stopwatch.StartNew();
        using var c = new MySqlConnection(admin);
        c.Open();
        void Run(string sql)
        {
            using var cmd = new MySqlCommand(sql, c);
            cmd.ExecuteNonQuery();
        }
        List<string> Column(string sql)
        {
            var list = new List<string>();
            using var cmd = new MySqlCommand(sql, c);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(r.GetString(0));
            return list;
        }
        if (Db == Source) throw new InvalidOperationException("refusing to write the source database");
        Run("SET SESSION TRANSACTION ISOLATION LEVEL READ COMMITTED");
        Run($"DROP DATABASE IF EXISTS `{Db}`");
        Run($"CREATE DATABASE `{Db}`");
        var tables = Column($"SELECT table_name FROM information_schema.tables WHERE table_schema = '{Source}' AND table_type = 'BASE TABLE' ORDER BY table_name");
        int copied = 0;
        foreach (var t in tables)
        {
            Run($"CREATE TABLE `{Db}`.`{t}` LIKE `{Source}`.`{t}`");
            if (PlayerTable(t)) continue;
            Run($"INSERT INTO `{Db}`.`{t}` SELECT * FROM `{Source}`.`{t}`");
            copied++;
        }
        // the triggers (char_insert's rows, session_delete's zoning reset, ...), created in xidb_bots
        var triggers = Column($"SELECT trigger_name FROM information_schema.triggers WHERE trigger_schema = '{Source}'");
        var bodies = new List<string>();
        foreach (var tr in triggers)
        {
            using var cmd = new MySqlCommand($"SHOW CREATE TRIGGER `{Source}`.`{tr}`", c);
            using var r = cmd.ExecuteReader();
            if (r.Read()) bodies.Add(r.GetString(r.GetOrdinal("SQL Original Statement")));
        }
        Run($"USE `{Db}`");
        foreach (var body in bodies) Run(body);

        // the zones: the two of the run on the two maps, every other one where nothing listens
        Run($"UPDATE zone_settings SET zoneip = '127.0.0.1', zoneport = {Nowhere} WHERE zoneport <> 0");
        Run($"UPDATE zone_settings SET zoneport = {MapA} WHERE zoneid = {WestRonfaure}");
        Run($"UPDATE zone_settings SET zoneport = {MapB} WHERE zoneid = {NorthernSandoria}");
        long live = Count(admin, $"SELECT COUNT(*) FROM `{Db}`.zone_settings WHERE zoneport IN (54230, 54001, 54002, 54003, 54231)");
        Check($"{Db}: {tables.Count} tables ({copied} with rows), {bodies.Count} triggers", tables.Count > 100 && bodies.Count == triggers.Count,
              $"{watch.ElapsedMilliseconds} ms");
        Check($"{Db}: no zone points at a live port", live == 0);
    }

    // ---------------------------------------------------------------- the processes

    private sealed class HostProc : IDisposable
    {
        public readonly string Name;
        public readonly Process P;
        public readonly ConcurrentQueue<string> Lines = new ConcurrentQueue<string>();
        private readonly StreamWriter _file;
        private int _baseline;
        private DateTime _baselineAt;
        // the "map: stats" lines with when they came in (UTC): the end of the window each one closes
        private readonly ConcurrentQueue<(DateTime At, string Line)> _statsLines = new ConcurrentQueue<(DateTime, string)>();

        public HostProc(string name, string dll, string root, string args, string logFile)
        {
            Name = name;
            _file = new StreamWriter(logFile, false) { AutoFlush = true };
            P = new Process
            {
                StartInfo = new ProcessStartInfo("dotnet", $"\"{dll}\" {args}")
                {
                    UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true,
                    WorkingDirectory = root, // res/badnames.bin and the other root-relative paths
                },
            };
            // no XI_* setting of the caller's environment reaches the stack, but the tests' defaults-only switch
            foreach (var k in P.StartInfo.Environment.Keys.Where(k => k.StartsWith("XI_", StringComparison.OrdinalIgnoreCase) &&
                     k != "XI_SETTINGS_DEFAULTS_ONLY").ToList())
                P.StartInfo.Environment.Remove(k);
            P.OutputDataReceived += (_, e) => Add(e.Data, "");
            P.ErrorDataReceived += (_, e) => Add(e.Data, "[stderr] ");
            P.Start();
            P.BeginOutputReadLine();
            P.BeginErrorReadLine();
        }

        private void Add(string line, string tag)
        {
            if (line == null) return;
            Lines.Enqueue(tag + line);
            if (line.Contains("map: stats ")) _statsLines.Enqueue((DateTime.UtcNow, line));
            lock (_file) _file.WriteLine(tag + line);
        }

        public bool Saw(string text) => Lines.Any(l => l.Contains(text));

        // the start-up lines are not the run's
        public void MarkBaseline()
        {
            _baseline = Lines.Count;
            _baselineAt = DateTime.UtcNow;
        }

        private static readonly Regex Bad = new Regex(
            @"exception|error|query failed|\bfail|unhandled|invalid|bad packet|traceback|stack overflow|nullreference|lua:|\[stderr\]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // lines that look bad but are the protocol working as it should:
        //   a lobby socket the client closed, or the server did after the 0x0B (handler_session::do_read's read error:
        //   DebugSockets, not an error)
        private static readonly Regex Benign = new Regex(
            @"login: (view|data) [\d.]+: ended: (IOException|ObjectDisposedException)",
            RegexOptions.Compiled);

        public List<string> ErrorLines() =>
            Lines.Skip(_baseline).Where(l => Bad.IsMatch(l) && !Benign.IsMatch(l)).Distinct().ToList();

        private static readonly Regex StatsLine = new Regex(
            @"map: stats ticks (\d+) tick_ms p50 ([\d.]+) p99 ([\d.]+) max ([\d.]+) datagrams_in (\d+) dropped (\d+) sessions (\d+) pending (\d+) chars (\d+) heap_mb (\d+) ws_mb (\d+)",
            RegexOptions.Compiled);

        public List<StatsRow> Stats()
        {
            var list = new List<StatsRow>();
            foreach (var (at, l) in _statsLines.Where(x => x.At >= _baselineAt))
            {
                var m = StatsLine.Match(l);
                if (!m.Success) continue;
                double D(int i) => double.Parse(m.Groups[i].Value, CultureInfo.InvariantCulture);
                long L(int i) => long.Parse(m.Groups[i].Value, CultureInfo.InvariantCulture);
                list.Add((L(1), D(2), D(3), D(4), L(6), L(7), L(8), L(9), L(10), L(11), at));
            }
            return list;
        }

        public void Dispose()
        {
            try { if (!P.HasExited) P.Kill(true); } catch (InvalidOperationException) { }
            P.WaitForExit(5000);
            P.Dispose();
            lock (_file) _file.Dispose();
        }
    }

    // each process's working set every second through the play phase
    private sealed class MemorySampler
    {
        private readonly Dictionary<HostProc, List<long>> _mb = new Dictionary<HostProc, List<long>>();
        private readonly Thread _thread;
        private volatile bool _stop;

        public MemorySampler(List<HostProc> procs)
        {
            foreach (var p in procs) _mb[p] = new List<long>();
            _thread = new Thread(() =>
            {
                while (!_stop)
                {
                    foreach (var (p, list) in _mb)
                    {
                        try
                        {
                            p.P.Refresh();
                            lock (list) list.Add(p.P.WorkingSet64 / (1024 * 1024));
                        }
                        catch (InvalidOperationException) { }
                    }
                    Thread.Sleep(1000);
                }
            }) { IsBackground = true };
            _thread.Start();
        }

        public void Stop()
        {
            _stop = true;
            _thread.Join(3000);
        }

        private long Pick(HostProc p, Func<List<long>, long> f)
        {
            var l = _mb[p];
            lock (l) return l.Count == 0 ? -1 : f(l);
        }

        public long First(HostProc p) => Pick(p, l => l[0]);
        public long Last(HostProc p) => Pick(p, l => l[^1]);
        public long Peak(HostProc p) => Pick(p, l => l.Max());
    }
}
