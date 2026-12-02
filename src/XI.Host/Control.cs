// XI.Host stop / attach: control of running servers (docs/superpowers/specs/2026-11-30-host-detach-design.md).
//
//   XI.Host stop [all | <mode> ...] [wait=120] [kill=0]
//       every XI.Host server of this build listens on Local\XI.Host.stop.<mode>.<pid> (ListenForStop); setting it is
//       Ctrl+C: the server leaves its loop and shuts down as it does there (map: a last persist sweep, then its write).
//       The servers stop one at a time in the order login, map, search, profile, world; a server not gone after wait
//       seconds is killed under kill=1, else left and reported (exit 7).
//   XI.Host attach <mode> [pid=N] [lines=40]
//       a detach=hidden server: the tail of its <mode>.log / <mode>.err.log, then both followed live until the server
//       exits or Ctrl+C (which leaves the viewer, not the server); a detach=window server: its console brought back up.
//       The servers read no console input, so the output is all a console would give.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

internal static class Control
{
    internal static readonly string[] Modes = { "login", "world", "map", "profile", "search" };
    // login first (no new logins), map next (its chars written while world still routes), world last
    private static readonly string[] StopOrder = { "login", "map", "search", "profile", "world" };
    private const int NotStoppedExit = 7;

    internal static string StopEventName(string mode, int pid) => $"Local\\XI.Host.stop.{mode}.{pid}";

    private static EventWaitHandle stop_;
    private static RegisteredWaitHandle stopWait_;

    // server side: the stop event, which cancels as Ctrl+C does
    internal static void ListenForStop(string mode, CancellationTokenSource cts)
    {
        if (!OperatingSystem.IsWindows()) return;
        stop_ = new EventWaitHandle(false, EventResetMode.ManualReset, StopEventName(mode, Environment.ProcessId));
        // a stop that lands while Main is disposing (after Ctrl+C) finds the source gone: nothing left to cancel
        stopWait_ = ThreadPool.RegisterWaitForSingleObject(stop_, (_, _) =>
        {
            try { cts.Cancel(); } catch (ObjectDisposedException) { }
        }, null, Timeout.Infinite, true);
    }

    // the running XI.Host servers of this build: pid -> mode, found by their stop events
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static List<(Process Process, string Mode)> RunningServers(List<int> denied)
    {
        var found = new List<(Process, string)>();
        foreach (var p in Process.GetProcessesByName("XI.Host"))
        {
            if (p.Id == Environment.ProcessId) { p.Dispose(); continue; }
            string mode = null;
            foreach (var m in Modes)
            {
                EventWaitHandle e;
                // an XI.Host of another user or elevated: its event is not ours to open
                try { if (!EventWaitHandle.TryOpenExisting(StopEventName(m, p.Id), out e)) continue; }
                catch (UnauthorizedAccessException) { if (!denied.Contains(p.Id)) denied.Add(p.Id); continue; }
                e.Dispose();
                mode = m;
                break;
            }
            if (mode != null) found.Add((p, mode));
            else p.Dispose();
        }
        return found;
    }

    internal static int Stop(string[] args)
    {
        if (!OperatingSystem.IsWindows()) { Console.Error.WriteLine("XI.Host stop: Windows only"); return 2; }
        var o = Options(args);
        var wanted = args.Skip(1).Where(a => !a.Contains('=')).Select(a => a.ToLowerInvariant()).ToList();
        if (wanted.Count == 0 || wanted.Contains("all")) wanted = Modes.ToList();
        var bad = wanted.Where(m => !Modes.Contains(m)).ToList();
        if (bad.Count > 0)
        {
            Console.Error.WriteLine($"XI.Host stop: unknown mode {string.Join(", ", bad)}; expected all or {string.Join(", ", Modes)}");
            return 2;
        }
        int waitSeconds = o.TryGetValue("wait", out var ws) && int.TryParse(ws, out var w) ? Math.Clamp(w, 0, 3600) : 120;
        bool kill = o.TryGetValue("kill", out var k) && k != "0";

        var denied = new List<int>();
        var servers = RunningServers(denied);
        int result = 0;
        if (denied.Count > 0)
        {
            Console.WriteLine($"XI.Host stop: pid {string.Join(", ", denied)}: an elevated or other user's XI.Host, not ours to stop: left running");
            result = NotStoppedExit;
        }
        var other = Process.GetProcessesByName("XI.Host").Where(p => p.Id != Environment.ProcessId && !denied.Contains(p.Id) && servers.All(s => s.Process.Id != p.Id)).ToList();
        if (other.Count > 0)
            Console.WriteLine($"XI.Host stop: pid {string.Join(", ", other.Select(p => p.Id))}: no stop event (an attach viewer, or a server older than stop): left running");
        var targets = servers.Where(s => wanted.Contains(s.Mode)).OrderBy(s => Array.IndexOf(StopOrder, s.Mode)).ToList();
        if (targets.Count == 0)
        {
            Console.WriteLine($"XI.Host stop: no running {string.Join(" / ", wanted)} server");
            return result;
        }

        foreach (var (p, mode) in targets)
        {
            using (p)
            {
                if (!EventWaitHandle.TryOpenExisting(StopEventName(mode, p.Id), out var e))
                {
                    Console.WriteLine($"XI.Host stop: {mode} pid {p.Id} already gone");
                    continue;
                }
                // the handle open before the exit, so its exit code can be read after it
                try { _ = p.SafeHandle; }
                catch (Exception x) when (x is System.ComponentModel.Win32Exception || x is InvalidOperationException)
                {
                    e.Dispose();
                    Console.WriteLine($"XI.Host stop: {mode} pid {p.Id}: cannot open the process ({x.Message}): left running");
                    result = NotStoppedExit;
                    continue;
                }
                var clock = Stopwatch.StartNew();
                using (e) e.Set();
                Console.Write($"XI.Host stop: {mode} pid {p.Id} ... ");
                if (p.WaitForExit(TimeSpan.FromSeconds(waitSeconds)))
                {
                    Console.WriteLine($"stopped in {clock.Elapsed.TotalSeconds:0.0} s (exit {p.ExitCode})");
                    continue;
                }
                if (kill)
                {
                    p.Kill();
                    p.WaitForExit(5000);
                    Console.WriteLine($"not stopped after {waitSeconds} s: killed");
                }
                else
                {
                    Console.WriteLine($"not stopped after {waitSeconds} s: left running (kill=1 kills it)");
                    result = NotStoppedExit;
                }
            }
        }
        foreach (var (p, _) in servers) p.Dispose();
        return result;
    }

    internal static int Attach(string[] args, string root)
    {
        if (!OperatingSystem.IsWindows()) { Console.Error.WriteLine("XI.Host attach: Windows only"); return 2; }
        var o = Options(args);
        string mode = args.Skip(1).FirstOrDefault(a => !a.Contains('='))?.ToLowerInvariant();
        if (mode == null || !Modes.Contains(mode))
        {
            Console.Error.WriteLine($"usage: XI.Host attach <{string.Join("|", Modes)}> [pid=N] [lines=40]");
            return 2;
        }
        int lines = o.TryGetValue("lines", out var ls) && int.TryParse(ls, out var n) ? Math.Max(0, n) : 40;
        var records = Detach.LiveRecords(root, mode);
        if (o.TryGetValue("pid", out var ps) && int.TryParse(ps, out var pid)) records = records.Where(r => r.Pid == pid).ToList();
        if (records.Count == 0)
        {
            Console.Error.WriteLine($"XI.Host attach: no detached {mode} server running (records in {Detach.RecordDir(root)})");
            return 1;
        }
        if (records.Count > 1)
        {
            Console.Error.WriteLine($"XI.Host attach: {records.Count} detached {mode} servers; pick one with pid=: {string.Join(", ", records.Select(r => r.Pid))}");
            return 2;
        }
        var rec = records[0];
        Process proc;
        try
        {
            proc = Process.GetProcessById(rec.Pid);
            // the handle open now, so the exit code can be read once it exits
            _ = proc.SafeHandle;
        }
        catch (Exception x) when (x is ArgumentException || x is InvalidOperationException || x is System.ComponentModel.Win32Exception)
        {
            Console.Error.WriteLine($"XI.Host attach: {mode} pid {rec.Pid}: {x.Message}");
            return 1;
        }
        using var procScope = proc;

        if (rec.Style == "window")
        {
            IntPtr hwnd = proc.MainWindowHandle;
            if (hwnd == IntPtr.Zero)
            {
                Console.Error.WriteLine($"XI.Host attach: {mode} pid {rec.Pid} has no window of its own (a terminal app may host it): look for \"XI.Host {mode}\"");
                return 1;
            }
            ShowWindow(hwnd, SW_RESTORE);
            SetForegroundWindow(hwnd);
            Console.WriteLine($"XI.Host attach: {mode} pid {rec.Pid}: window restored");
            return 0;
        }

        Console.WriteLine($"--- attached to {mode} pid {rec.Pid} ({rec.OutLog}); Ctrl+C leaves the viewer, `XI.Host stop {mode}` stops the server");
        using var leave = new ManualResetEventSlim(false);
        ConsoleCancelEventHandler onCancel = (_, e) => { e.Cancel = true; leave.Set(); };
        Console.CancelKeyPress += onCancel;
        // the logs are UTF-8: so is the view, the console's own encoding back on leaving (it outlives this process)
        var consoleEncoding = Console.OutputEncoding;
        try { Console.OutputEncoding = new UTF8Encoding(false); } catch (IOException) { }
        try
        {
            using var outTail = new Follower(rec.OutLog, lines, Console.Out);
            using var errTail = new Follower(rec.ErrLog, lines, Console.Error);
            while (true)
            {
                outTail.Pump();
                errTail.Pump();
                if (proc.HasExited)
                {
                    outTail.Finish();
                    errTail.Finish();
                    Console.WriteLine($"--- {mode} pid {rec.Pid} exited (code {proc.ExitCode})");
                    return 0;
                }
                if (leave.Wait(250))
                {
                    Console.WriteLine($"--- left the viewer; {mode} pid {rec.Pid} still running");
                    return 0;
                }
            }
        }
        finally
        {
            Console.CancelKeyPress -= onCancel;
            try { Console.OutputEncoding = consoleEncoding; } catch (IOException) { }
        }
    }

    // a log file read from where it ended last time; the last `lines` lines first. Bytes, decoded by a UTF-8 decoder
    // that keeps a character split across two writes for the next read; a line still being written waits for its end.
    private sealed class Follower : IDisposable
    {
        // the tail shown on attach comes from at most this much of the file's end
        private const int TailBytes = 256 * 1024;
        private readonly FileStream fs_;
        private readonly TextWriter to_;
        private readonly Decoder decoder_ = new UTF8Encoding(false).GetDecoder();
        private readonly byte[] buf_ = new byte[64 * 1024];
        private readonly char[] chars_ = new char[64 * 1024 + 4];
        private readonly StringBuilder pending_ = new StringBuilder();

        public Follower(string path, int lines, TextWriter to)
        {
            to_ = to;
            if (!File.Exists(path)) return;
            fs_ = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            bool cut = fs_.Length > TailBytes;
            if (cut) fs_.Seek(-TailBytes, SeekOrigin.End);
            var all = new List<string>();
            Read(all);
            // a cut start is mid-line: that first line goes
            if (cut && all.Count > 0) all.RemoveAt(0);
            foreach (var l in all.Skip(Math.Max(0, all.Count - lines))) to_.WriteLine(l);
        }

        // the complete lines read since last time into into, or written out
        private void Read(List<string> into)
        {
            int n;
            while ((n = fs_.Read(buf_, 0, buf_.Length)) > 0)
            {
                int c = decoder_.GetChars(buf_, 0, n, chars_, 0, false);
                pending_.Append(chars_, 0, c);
            }
            string text = pending_.ToString();
            int last = text.LastIndexOf('\n');
            if (last < 0) return;
            foreach (var l in text.Substring(0, last).Split('\n'))
            {
                var line = l.TrimEnd('\r');
                if (into != null) into.Add(line); else to_.WriteLine(line);
            }
            pending_.Clear().Append(text, last + 1, text.Length - last - 1);
        }

        public void Pump()
        {
            if (fs_ != null) Read(null);
        }

        // the server is gone: a last line without its newline too
        public void Finish()
        {
            Pump();
            if (pending_.Length > 0) to_.WriteLine(pending_.ToString().TrimEnd('\r'));
            pending_.Clear();
        }

        public void Dispose() => fs_?.Dispose();
    }

    private static Dictionary<string, string> Options(string[] args)
    {
        var o = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var a in args.Skip(1))
        {
            int eq = a.IndexOf('=');
            if (eq > 0) o[a.Substring(0, eq)] = a.Substring(eq + 1);
        }
        return o;
    }

    private const int SW_RESTORE = 9;

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);
}
