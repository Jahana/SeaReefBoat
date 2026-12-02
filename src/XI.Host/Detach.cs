// XI.Host detach=hidden|window: the process relaunches itself detached from the launching shell and returns once the
// server is serving, so one script can start all five in order (docs/superpowers/specs/2026-11-30-host-detach-design.md).
//
//   detach=hidden (detach=1)  no window; stdout / stderr are <cwd>/<mode>.log and <mode>.err.log (OS handles, so the
//                             runtime's own crash text lands there too); an existing pair goes to old-logs/<stamp>/
//   detach=window             a new minimized console titled "XI.Host <mode>", no redirect
//   detach.wait=180           seconds to wait for the child's ready signal; 0 = return once started
//
// The child gets detach.ready=<event name> and sets that event (SignalReady) at its mode's ready point.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;

internal static class Detach
{
    internal const string ReadyKey = "detach.ready";
    private const int TimeoutExit = 7;

    private static EventWaitHandle ready_;

    // child side: the detach.ready event the parent waits on (no-op when not started detached)
    internal static void OpenReady(IReadOnlyDictionary<string, string> o)
    {
        if (!OperatingSystem.IsWindows() || !o.TryGetValue(ReadyKey, out var name) || name.Length == 0) return;
        // a launcher that ignores Ctrl+C (an agent or tool shell) passes that on: a detach=window server would then
        // never see Ctrl+C in its window and could only be closed, skipping the graceful stop
        Native.SetConsoleCtrlHandler(IntPtr.Zero, false);
        // a hidden child's console has the OEM code page: <mode>.log in UTF-8 instead, as log/<name>-server.log is (set
        // before the server's log takes Console.Out)
        try { Console.OutputEncoding = new UTF8Encoding(false); } catch (IOException) { }
        // a click in a detach=window console starts QuickEdit's selection, which blocks every console write and so the
        // server's loop: off in a detached server's console
        IntPtr conin = Native.CreateFile("CONIN$", Native.GENERIC_READ | Native.GENERIC_WRITE, 3, IntPtr.Zero, 3, 0, IntPtr.Zero);
        if (conin != Native.INVALID_HANDLE_VALUE)
        {
            if (Native.GetConsoleMode(conin, out uint m))
                Native.SetConsoleMode(conin, (m & ~Native.ENABLE_QUICK_EDIT_MODE) | Native.ENABLE_EXTENDED_FLAGS);
            Native.CloseHandle(conin);
        }
        try { ready_ = EventWaitHandle.OpenExisting(name); }
        catch (Exception) { ready_ = null; }  // the parent is gone (or never waited): nothing to tell
    }

    internal static void SignalReady()
    {
        var e = Interlocked.Exchange(ref ready_, null);
        if (e == null) return;
        try { e.Set(); } finally { e.Dispose(); }
    }

    // parent side: null when no detach flag is given (run in this process), else the exit code to return
    internal static int? TryRun(string mode, string[] args, IReadOnlyDictionary<string, string> o, string root)
    {
        if (!o.TryGetValue("detach", out var style) || style == "0" || style.Length == 0) return null;
        try { return Run(mode, args, o, style, root); }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is Win32Exception)
        {
            Console.Error.WriteLine($"XI.Host {mode}: detach failed: {e.Message}");
            return 1;
        }
    }

    private static int Run(string mode, string[] args, IReadOnlyDictionary<string, string> o, string style, string root)
    {
        style = style.ToLowerInvariant();
        if (style == "1") style = "hidden";
        if (style != "hidden" && style != "window")
        {
            Console.Error.WriteLine($"XI.Host: detach={style}: expected hidden, window or 1");
            return 2;
        }
        if (!OperatingSystem.IsWindows())
        {
            Console.Error.WriteLine("XI.Host: detach is Windows only");
            return 2;
        }
        int waitSeconds = 180;
        if (o.TryGetValue("detach.wait", out var ws) && !int.TryParse(ws, out waitSeconds))
        {
            Console.Error.WriteLine($"XI.Host: detach.wait={ws}: expected seconds");
            return 2;
        }
        waitSeconds = Math.Min(waitSeconds, 24 * 3600);

        string readyName = $"Local\\XI.Host.ready.{Environment.ProcessId}.{Guid.NewGuid():N}";
        using var ready = new EventWaitHandle(false, EventResetMode.ManualReset, readyName);

        var childArgs = new List<string> { mode };
        foreach (var a in args.Skip(1))
        {
            int eq = a.IndexOf('=');
            string key = eq > 0 ? a.Substring(0, eq) : a;
            if (key.Equals("detach", StringComparison.OrdinalIgnoreCase) || key.Equals("detach.wait", StringComparison.OrdinalIgnoreCase)
                || key.Equals(ReadyKey, StringComparison.OrdinalIgnoreCase)) continue;
            childArgs.Add(a);
        }
        childArgs.Add($"{ReadyKey}={readyName}");

        string cwd = Directory.GetCurrentDirectory();
        string outLog = Path.Combine(cwd, $"{mode}.log"), errLog = Path.Combine(cwd, $"{mode}.err.log");
        var cmdLine = new StringBuilder(Quote(Environment.ProcessPath));
        // started as `dotnet XI.Host.dll`: the child needs the dll too
        if (Path.GetFileNameWithoutExtension(Environment.ProcessPath).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
            cmdLine.Append(' ').Append(Quote(Path.Combine(AppContext.BaseDirectory, "XI.Host.dll")));
        foreach (var a in childArgs) cmdLine.Append(' ').Append(Quote(a));

        Native.PROCESS_INFORMATION pi;
        FileStream outStream = null, errStream = null;
        IntPtr attrList = IntPtr.Zero, handleList = IntPtr.Zero;
        try
        {
            var si = new Native.STARTUPINFOEX { StartupInfo = { cb = Marshal.SizeOf<Native.STARTUPINFOEX>() } };
            uint flags = Native.CREATE_UNICODE_ENVIRONMENT | Native.CREATE_NEW_PROCESS_GROUP;
            bool inherit = false;
            if (style == "hidden")
            {
                RotateLogs(cwd, outLog, errLog);
                outStream = OpenInheritable(outLog);
                errStream = OpenInheritable(errLog);
                si.StartupInfo.dwFlags = Native.STARTF_USESTDHANDLES;
                si.StartupInfo.hStdOutput = outStream.SafeFileHandle.DangerousGetHandle();
                si.StartupInfo.hStdError = errStream.SafeFileHandle.DangerousGetHandle();
                flags |= Native.CREATE_NO_WINDOW;
                inherit = true;
                // only the two log handles: a server that inherited the launching shell's stdout pipe would keep it
                // open, and a script reading this process's output would never see it end
                handleList = Marshal.AllocHGlobal(2 * IntPtr.Size);
                Marshal.WriteIntPtr(handleList, 0, si.StartupInfo.hStdOutput);
                Marshal.WriteIntPtr(handleList, IntPtr.Size, si.StartupInfo.hStdError);
                IntPtr size = IntPtr.Zero;
                Native.InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref size);
                attrList = Marshal.AllocHGlobal(size);
                if (!Native.InitializeProcThreadAttributeList(attrList, 1, 0, ref size))
                {
                    int err = Marshal.GetLastWin32Error();
                    Marshal.FreeHGlobal(attrList);
                    attrList = IntPtr.Zero;
                    throw new Win32Exception(err);
                }
                if (!Native.UpdateProcThreadAttribute(attrList, 0, Native.PROC_THREAD_ATTRIBUTE_HANDLE_LIST, handleList,
                        (IntPtr)(2 * IntPtr.Size), IntPtr.Zero, IntPtr.Zero))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                si.lpAttributeList = attrList;
                flags |= Native.EXTENDED_STARTUPINFO_PRESENT;
            }
            else
            {
                si.StartupInfo.dwFlags = Native.STARTF_USESHOWWINDOW;
                si.StartupInfo.wShowWindow = Native.SW_SHOWMINNOACTIVE;
                si.StartupInfo.lpTitle = $"XI.Host {mode}";
                flags |= Native.CREATE_NEW_CONSOLE;
            }
            // a shell that runs its children in a kill-on-close job would take the server with it: break away when the
            // job allows it, else start inside it
            if (!Native.CreateProcess(null, new StringBuilder(cmdLine.ToString()), IntPtr.Zero, IntPtr.Zero, inherit,
                    flags | Native.CREATE_BREAKAWAY_FROM_JOB, IntPtr.Zero, cwd, ref si, out pi))
            {
                int err = Marshal.GetLastWin32Error();
                if (err != Native.ERROR_ACCESS_DENIED
                    || !Native.CreateProcess(null, new StringBuilder(cmdLine.ToString()), IntPtr.Zero, IntPtr.Zero, inherit,
                        flags, IntPtr.Zero, cwd, ref si, out pi))
                {
                    Console.Error.WriteLine($"XI.Host {mode}: could not start the detached process: {new Win32Exception(Marshal.GetLastWin32Error()).Message}");
                    return 1;
                }
            }
        }
        finally
        {
            if (attrList != IntPtr.Zero)
            {
                Native.DeleteProcThreadAttributeList(attrList);
                Marshal.FreeHGlobal(attrList);
            }
            if (handleList != IntPtr.Zero) Marshal.FreeHGlobal(handleList);
            // the child holds its own copies of the log handles
            outStream?.Dispose();
            errStream?.Dispose();
        }

        Native.CloseHandle(pi.hThread);
        WriteRecord(root, mode, pi.dwProcessId, style, outLog, errLog);
        using var process = new ManualResetEvent(false) { SafeWaitHandle = new SafeWaitHandle(pi.hProcess, true) };
        string where = style == "hidden" ? $"; logs {outLog}, {errLog}" : $"; window \"XI.Host {mode}\"";
        if (waitSeconds <= 0)
        {
            Console.WriteLine($"XI.Host {mode}: detached pid {pi.dwProcessId}, started{where}");
            return 0;
        }

        int which = WaitHandle.WaitAny(new WaitHandle[] { ready, process }, TimeSpan.FromSeconds(waitSeconds));
        if (which == 0)
        {
            Console.WriteLine($"XI.Host {mode}: detached pid {pi.dwProcessId}, ready{where}");
            return 0;
        }
        if (which == WaitHandle.WaitTimeout)
        {
            Console.Error.WriteLine($"XI.Host {mode}: pid {pi.dwProcessId} still running but not ready after {waitSeconds} s{where}");
            return TimeoutExit;
        }
        Native.GetExitCodeProcess(process.SafeWaitHandle, out uint code);
        Console.Error.WriteLine($"XI.Host {mode}: pid {pi.dwProcessId} exited with code {(int)code} before it was ready{where}");
        if (style == "hidden")
        {
            Tail(outLog, 15);
            Tail(errLog, 15);
        }
        return code == 0 ? 1 : (int)code;
    }

    // the detached servers' records for XI.Host attach: <root>/log/detached/<mode>-<pid>.txt holding the style, the two
    // log paths and the process start time (a reused pid is not the server)
    internal sealed record Record(int Pid, string Style, string OutLog, string ErrLog);

    internal static string RecordDir(string root) => Path.Combine(root, "log", "detached");

    private static long StartTicks(System.Diagnostics.Process p) => p.StartTime.ToUniversalTime().Ticks;

    private static void WriteRecord(string root, string mode, int pid, string style, string outLog, string errLog)
    {
        try
        {
            using var p = System.Diagnostics.Process.GetProcessById(pid);
            Directory.CreateDirectory(RecordDir(root));
            File.WriteAllLines(Path.Combine(RecordDir(root), $"{mode}-{pid}.txt"),
                new[] { style, outLog, errLog, StartTicks(p).ToString() });
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException || e is InvalidOperationException)
        {
            // exited already (the wait reports it), or no record: attach cannot find this one
        }
    }

    // the records of mode whose server still runs; the others are deleted
    internal static List<Record> LiveRecords(string root, string mode)
    {
        var live = new List<Record>();
        if (!Directory.Exists(RecordDir(root))) return live;
        foreach (var f in Directory.GetFiles(RecordDir(root), $"{mode}-*.txt"))
        {
            bool alive = false;
            try
            {
                string[] l;
                try { l = File.ReadAllLines(f); }
                catch (Exception x) when (x is IOException || x is UnauthorizedAccessException) { continue; }
                if (!int.TryParse(Path.GetFileNameWithoutExtension(f).Substring(mode.Length + 1), out int pid)) throw new FormatException();
                using var p = System.Diagnostics.Process.GetProcessById(pid);
                if (l.Length >= 4 && !p.HasExited && p.ProcessName == "XI.Host" && StartTicks(p).ToString() == l[3])
                {
                    live.Add(new Record(pid, l[0], l[1], l[2]));
                    alive = true;
                }
            }
            catch (Exception e) when (e is IOException || e is FormatException || e is ArgumentException || e is InvalidOperationException
                || e is Win32Exception) { }
            // a record whose server is gone; one being written right now (an IOException reading it) stays
            if (!alive) try { File.Delete(f); } catch (Exception x) when (x is IOException || x is UnauthorizedAccessException) { }
        }
        return live;
    }

    private static void RotateLogs(string cwd, string outLog, string errLog)
    {
        var present = new[] { outLog, errLog }.Where(File.Exists).ToList();
        if (present.Count == 0) return;
        string dir = Path.Combine(cwd, "old-logs", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(dir);
        foreach (var f in present)
        {
            string to = Path.Combine(dir, Path.GetFileName(f));
            if (File.Exists(to)) to = Path.Combine(dir, $"{Path.GetFileNameWithoutExtension(f)}-{Guid.NewGuid():N}{Path.GetExtension(f)}");
            File.Move(f, to);
        }
    }

    private static FileStream OpenInheritable(string path)
    {
        var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
        if (!Native.SetHandleInformation(fs.SafeFileHandle, Native.HANDLE_FLAG_INHERIT, Native.HANDLE_FLAG_INHERIT))
            throw new Win32Exception(Marshal.GetLastWin32Error());
        return fs;
    }

    private static void Tail(string path, int lines)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var rd = new StreamReader(fs);
            var all = rd.ReadToEnd().Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).ToList();
            if (all.Count == 0) return;
            Console.Error.WriteLine($"--- {Path.GetFileName(path)} (last {Math.Min(lines, all.Count)} lines)");
            foreach (var l in all.Skip(Math.Max(0, all.Count - lines))) Console.Error.WriteLine(l);
        }
        catch (IOException) { }
    }

    // CommandLineToArgvW's rules: quote when needed, double the backslashes that end up before a quote
    internal static string Quote(string arg)
    {
        if (arg.Length > 0 && arg.IndexOfAny(new[] { ' ', '\t', '"' }) < 0) return arg;
        var sb = new StringBuilder("\"");
        int backslashes = 0;
        foreach (char c in arg)
        {
            if (c == '\\') { backslashes++; continue; }
            if (c == '"') sb.Append('\\', backslashes * 2 + 1);
            else sb.Append('\\', backslashes);
            backslashes = 0;
            sb.Append(c);
        }
        sb.Append('\\', backslashes * 2).Append('"');
        return sb.ToString();
    }

    private static class Native
    {
        internal const uint CREATE_NEW_CONSOLE = 0x00000010, CREATE_NEW_PROCESS_GROUP = 0x00000200, EXTENDED_STARTUPINFO_PRESENT = 0x00080000,
            CREATE_UNICODE_ENVIRONMENT = 0x00000400, CREATE_BREAKAWAY_FROM_JOB = 0x01000000, CREATE_NO_WINDOW = 0x08000000;
        internal const int STARTF_USESHOWWINDOW = 0x00000001, STARTF_USESTDHANDLES = 0x00000100;
        internal const short SW_SHOWMINNOACTIVE = 7;
        internal const uint HANDLE_FLAG_INHERIT = 0x00000001;
        internal const int ERROR_ACCESS_DENIED = 5;
        internal static readonly IntPtr PROC_THREAD_ATTRIBUTE_HANDLE_LIST = (IntPtr)0x00020002;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        internal struct STARTUPINFO
        {
            public int cb;
            public string lpReserved, lpDesktop, lpTitle;
            public int dwX, dwY, dwXSize, dwYSize, dwXCountChars, dwYCountChars, dwFillAttribute, dwFlags;
            public short wShowWindow, cbReserved2;
            public IntPtr lpReserved2, hStdInput, hStdOutput, hStdError;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct STARTUPINFOEX
        {
            public STARTUPINFO StartupInfo;
            public IntPtr lpAttributeList;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct PROCESS_INFORMATION
        {
            public IntPtr hProcess, hThread;
            public int dwProcessId, dwThreadId;
        }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        internal static extern bool CreateProcess(string lpApplicationName, StringBuilder lpCommandLine, IntPtr lpProcessAttributes,
            IntPtr lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory,
            ref STARTUPINFOEX lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool InitializeProcThreadAttributeList(IntPtr lpAttributeList, int dwAttributeCount, int dwFlags, ref IntPtr lpSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool UpdateProcThreadAttribute(IntPtr lpAttributeList, uint dwFlags, IntPtr attribute, IntPtr lpValue,
            IntPtr cbSize, IntPtr lpPreviousValue, IntPtr lpReturnSize);

        [DllImport("kernel32.dll")]
        internal static extern void DeleteProcThreadAttributeList(IntPtr lpAttributeList);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool SetHandleInformation(SafeFileHandle hObject, uint dwMask, uint dwFlags);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool GetExitCodeProcess(SafeWaitHandle hProcess, out uint lpExitCode);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool SetConsoleCtrlHandler(IntPtr handlerRoutine, bool add);

        internal const uint GENERIC_READ = 0x80000000, GENERIC_WRITE = 0x40000000;
        internal const uint ENABLE_QUICK_EDIT_MODE = 0x0040, ENABLE_EXTENDED_FLAGS = 0x0080;
        internal static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        internal static extern IntPtr CreateFile(string name, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool GetConsoleMode(IntPtr handle, out uint mode);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool SetConsoleMode(IntPtr handle, uint mode);
    }
}
