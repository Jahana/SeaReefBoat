"""Golden harness mutant runner (harness-speed): the lanes' mutant scripts' loop, faster, with the same TSV and kill rules.

A lane's script keeps its mutant list and calls main():

    import os, sys
    WT = sys.argv[1]
    sys.dont_write_bytecode = True                # no tools/__pycache__ in the worktree
    sys.path.insert(0, os.path.join(WT, 'tools'))
    import golden_mutants as gm
    keys = gm.keys_of(WT)                         # keys('mission.cop.three_paths*') -> ['flow:...', ...]
    SC = keys('mission.cop.three_paths*') + ...   # the scope
    ALL = sorted(set(SC + keys(...)))             # the group
    M = [('M01', 'src/XI.QuestContent/...cs', 'old text', 'new text'), ...]   # a 5th element: that mutant's scope
    gm.main(WT, sys.argv[2], M, scope=SC, group=ALL, db='xidb_laneN', checks=['--only', 'c3 C3b'], argv=sys.argv[3:])

    usage: python -I <script> <worktree> <out.tsv> [--no-base] [--checks-first] [ALLIDS | id ...]
      (default)   the base first, unmutated (BASE lines): each scope replayed alone, each mutant's exact replay (its
                  scope, then its group's others, --no-gate) and the fake checks (exit 0, no [FAIL]). A failing base
                  stops the run before any mutant. With no ids: only the base. --base (or BASE) is accepted, a no-op
      --no-base   no base (a rerun of a few ids on a tree whose base passed): printed as a WARNING and written to the
                  TSV as `BASE<TAB>skipped (--no-base)`
      --checks-first  the checks before each mutant's flows (mutant-speed-3, opt-in; see below)
      ALLIDS      every mutant; else the ids given

group is a list, or a function of a mutant's scope that returns its group. checks: the arguments after `--` of the
fake checks (tests/XI.Verify.Quests), or None for none. `python -I -B tools/golden_mutants.py --selftest [<dir>]`
checks the selector, the kill's place and, on a made-up worktree in <dir> (default: the system's temp dir) with a fake
dotnet, the build paths, the bin checks, the base, the restore and every stop.

On any doubt the runner stops (RunnerError, exit 1) rather than guess a verdict: a wrong verdict weakens a port's proof.

Per mutant (the source restored on every path, also on an exception or Ctrl-C):
  0. <out>.inflight names the file and its original's sha (the original kept in <out>.inflight.orig) while the tree
     is mutated; a run that finds it stops unless the file is back as it was. Every write is a temp file + os.replace;
  1. the mutation applied: its old text must occur exactly once (else `BAD MUTANT: <n> matches`);
  2. the build: a mutant under src/XI.QuestContent/ builds that project alone (--no-dependencies) and its dll and pdb
     are copied into the harness's bin, checked by hash; then EVERY other dll of the harness's bin must be the base
     build's. When its reference assembly (the API other projects compile against) differs from the unmutated one, or
     the mutant is elsewhere, the harness is built whole; the bin is then dirty, and before the next mutant (and after
     the last) the restored tree is built whole again and every dll of the bin must be the base build's. A failure is
     `BUILD FAILED` with the first two error lines. The timing TSV records the path (build-path questcontent, whole,
     or whole (reference assembly changed));
  3. ONE replay: `replay <the scope's elements, then the group's others> --fail-fast --no-gate`. Every FAIL line is
     placed: a picked flow's (`FAIL <flow>:`; a missing or stale trace stops the runner), a picked flow's waiver
     (`FAIL <flow>.flow:<n>: unknown handler`), an exception thrown in a flow's replay (Program.Replay in its stack:
     the first picked flow with no line yet; a MySql exception stops the runner) or a coverage line (every flow
     passed: the scope replayed alone decides, scope when it fails there too, as the old runner's scope run did). The
     first one names the kill: `KILLED<TAB>scope` or `KILLED<TAB>group`, with the first FAIL line. Anything else stops
     the runner: a lane lock conflict, the party cleanup check (`stopped at the party cleanup check`), the item
     stacks, a parse, an exception outside a flow, any line it cannot place; so do a run with no summary line, a
     nonzero exit with no FAIL line (the database down: exit 3) and a replay over the timeout (killed);
  4. a survivor: the scope replayed alone when the group adds flows (a scope key's coverage that a group flow reached
     in the combined run): a failure is `KILLED<TAB>scope`. Then the fake checks built (tests/XI.Verify.Quests) and
     run: a printed [FAIL] kills it (`SURVIVED flows, KILLED by check`), else `SURVIVED ALL`; a failed checks build is
     `SURVIVED flows<TAB>checks build failed`; a run with no RESULT line, or a nonzero exit with no [FAIL] (a crash, an
     --only that matches nothing), stops the runner.
The harness is built whole, unmutated, before the first mutant and after the last; every dll of its bin is then the
base build's again. <out>.timing.tsv gets each mutant's phase times and build path.

--one-process (mutant-design, option 3: docs/superpowers/specs/2026-11-10-golden-mutant-process-design.md), opt-in;
without it every step above is as it was. After the whole build (and the checks' build):
  1. the schema: the mutants (their old text once: else BAD MUTANT as above) written to <out>.schema/mutants.json and
     the harness's `schema` mode run over them: each mutant a switch in a schema file of <out>.schema/gen (proven by
     projection: the schema specialised for the mutant is its text-patched file, for none the tree's file), or a
     fallback with its reason;
  2. the schema build: XI.QuestContent built from a wrapper project in <out>.schema/build (the project's own Compile
     items in their order, each schema file in its source's place); its reference assembly must be the base build's.
     Copies of the harness's bin and the checks' bin (bin/Schema beside each project's bin/Release, never those bins)
     get its dll; every other dll of each copy must be its base build's;
  3. ONE process, `mutants <out>.schema/plan.json --db <lane>` from the harness copy: the mutants a switch reached
     while the class constructors and the process's setup ran (STATICINIT) fall back; the base in it (each scope
     alone, each mutant's exact replay, unmutated: BASE lines as above; with --no-base the same selections as warm-up
     blocks, no verdict), the checks unmutated from the checks copy; then each mutant: its replay a block of the
     process (MUTANT <tag> BEGIN ... END), placed by the same rules, the scope alone in the process for a survivor
     (and a coverage line's place), the checks from the checks copy with XI_MUTANT=<switch> (no build). A mutant
     whose static variant throws when the process makes it (VARIANT-THREW) falls back. The process checks its
     fingerprints after each block and that a passing mutant's block reached its switch as the base's blocks of the
     same selection did, and runs the canary every 10 mutants and at the end; a STOP line, a block with no END, a
     block whose summary counts a failure with no FAIL line, a crash (the process gone), no line within the timeout
     (killed) stop the runner;
  4. the fallbacks: through the loop above (their own base first, out of process), then the whole build at the end.
The timing TSV marks each mutant `path one-process` or `path fallback <reason>`. --schema-only: the whole build and
step 1 only, the shares printed (no database, no replay). --one-process with no ids is refused (the base alone is the
loop's).
Limit: a run with more than one scope (or group) prints a WARNING. A cache filled by one scope's base block and read
only by another scope is not detected by the reach check; equivalence was proven on single-scope runs. No such cache
exists today; one process per scope would close it. With --reach the per-flow records detect it (the flow that fills
the cache asks the switch in its first unmutated block and not in its next, a record that differs stops the base), and
a 4-scope set matched option 1 (re-review R5), so --reach prints no such WARNING.

--one-process --reach (mutant-speed-2, option 3 step 6: tests/XI.Verify.QuestGolden.Live/MutantsReach.cs), opt-in; without
it --one-process is as above. The process's unmutated blocks (the base, the warm-ups) replay a flow at a time and record
each flow's switches, its coverage part and whether it left the fingerprinted state as it found it. A mutant's block
(its combined run, and its scope alone) then replays only the flows whose unmutated run asked its switch, in their
order; the others run as unmutated (they never reach the site) and pass, and the coverage gate gets their recorded parts.
The block's REACH line names the flows it skipped (or why it replays them all: a selection whose unmutated block left
state between flows, or asked the switch outside its flows); every FAIL line is placed as above, the skipped flows
counted as passed, and a line of a skipped flow stops the runner. A mutant whose site no flow reaches replays no flow
(only the gate) and goes to the checks; its timing row says `reach 0/<n>`. The canary: the flows the mutants' blocks
replayed since the last canary, unmutated, each compared with its record (its switches, its coverage, the state), every
--canary-every N mutants (default REACH_CANARY_EVERY; 0: none by count), and/or every --canary-minutes T, and at the
end; it also runs the coverage gate and the party check over the canary selection's recorded parts (the plan's canary
selection: in a multi-scope run, the first scope's combined selection only, as the merged canary). The verdicts since the
last passing canary wait for the next one, kept meanwhile in <out>.pending: a failed canary sends them, and every mutant
not yet run, through the option 1 loop instead (`path fallback the canary after it failed`); any other stop (Ctrl-C too)
leaves them unwritten and names them and the mutants not run yet (a stop in the fallback loop after the process names
the fallbacks not run: re-review R10). There is no resume: rerun the ids with no row by id (with
--no-base on a tree whose base passed), after deleting <out>.pending; a run that finds <out>.pending stops. --reach with
--canary-every 0 needs --canary-minutes (else every verdict would wait for the end). --canary-every and --canary-minutes
go with --one-process alone too (its canary is then the whole combined run, as above).
What --reach adds to the fingerprint, and why (fix round I1: a mutant's effect that reaches a later skipped flow through
unseen state would be a false survivor that no check catches): the charid tables checksummed whole (rows of ids no flow
locks), the statics of every other XI assembly the harness references, static auto-properties included (re-review R1),
and a tripwire: a XI.QuestContent static the fingerprint can hash by its type only (a Lazy, a Random, a closure's
captures, ...) stops the process before READY (or at the fingerprint that meets it); so does such a static outside
XI.QuestContent unless reviewed (re-review R2: a STOP, no longer a WARNING), and a static field of an open generic type
(its instantiations' statics are never listed). Not covered: process state outside every static and table (a thread, a
native library's), the database's state outside CHECKSUM TABLE (AUTO_INCREMENT counters, server and session variables:
no flow is known to depend on an id's value), statics of assemblies the harness does not reference.

mutant-speed-3 (wt/mutant-speed-3-sdd/design.md):
  data reach (harness side, --reach): a battlefield content's data switch (its `Data { get; } = new BattlefieldData {...}`
     initializer, built in its constructor when ZoneHost discovers every container, so every flow asked it) counts
     for a flow only when that flow used the content (a closure of it ran other than the entry checks, or its coverage
     part names the content), and only for the deferred fields (Loot, Groups, ArmouryCrates, Paths, EssentialMobs) of
     a switch the startup step proved changes nothing else (DATAREACH lines). Every other switch is as in step 6.
  extra_checks (main's parameter, a list): ('<name>', 'golden', [mode, args...]) runs the harness exe with the args and
     `--db <lane>` appended (a mode of replay, --selftest, startup, select-check; never --db or all in the args);
     a replay check names its selector first (no selector is all: refused);
     ('<name>', 'project', '<dir>', [args], db) runs that test project (db True: `--db <lane>` appended), e.g.
     ('qsl', 'project', 'tests/XI.Verify.QuestScripts.Live', [], True). Each runs after the fake checks, in the base
     unmutated (BASE CHECK <name>: a failure stops before any mutant) and for each survivor; its first printed FAIL line
     (a line that starts with FAIL, or holds [FAIL]) kills it: `SURVIVED flows, KILLED by check<TAB>[<name>] <line>`.
     No summary line (`<n> passed, <m> failed`, RESULT: too), or a nonzero exit or failure count with no FAIL line,
     stops the runner; so do a lane lock line, a database exception, a missing or stale trace and a run problem on a
     flow's continuation lines (a lost quest/mission or effect row write, a world that differs from the recording) (the
     lane's or the tree's, never the mutant's), and in a replay check a FAIL line placed as no picked flow's (the flow replay's rule;
     a startup gate line is the check's own verdict). Under --one-process they run from the schema copies (the golden exe from the harness copy, a
     project from <dir>/bin/Schema, its XI.QuestContent.dll the schema's) with XI_MUTANT=<switch>, and, since they
     share the lane with the mutants process, after it (their base before it).
  --checks-first (opt-in): each mutant's checks (the fake checks, then the extra checks) BEFORE its flows: a printed
     FAIL is `KILLED check (flows not run)<TAB><line>` and its flows are not replayed; otherwise its flows run as
     always (a flow kill stays a flow kill) and a survivor is SURVIVED ALL without running its checks again. The kill
     rules, the base and the canary are unchanged. Under --one-process the checks of every schema mutant run before
     the process starts (from the schema copies with its switch); the killed ones never enter it. Not the default: a
     run's verdict classes change (a mutant both a flow and a check kill is a check kill), so a lane's TSV is no longer
     comparable row for row with option 1's and earlier runs', and a check kill says less about the flows' power.
  the exit after BYE: the lines the mutants process prints after BYE (CLEANUP-THREW <step>: <exception> from its
     cleanup, an UNHANDLED <exception> from its handler) go to <out>.process.log (read for AFTER_BYE_TIMEOUT at most);
     a nonzero exit after BYE, or a CLEANUP-THREW or UNHANDLED line whatever the exit, with every verdict row written
     (no verdict waiting for a canary) is a WARNING (and an EXIT AFTER BYE timing row) and the run goes on to the
     fallbacks; with verdicts waiting it still stops, and a process still running 60 s after BYE is killed and stops
     the run (it shares the lane).
"""
import glob
import hashlib
import json
import os
import queue
import re
import shutil
import subprocess
import sys
import tempfile
import threading
import time

HARNESS = 'tests/XI.Verify.QuestGolden.Live/XI.Verify.QuestGolden.Live.csproj'
HARNESS_BIN = 'tests/XI.Verify.QuestGolden.Live/bin/Release/net10.0'
GOLDEN_DLL = HARNESS_BIN + '/XI.Verify.QuestGolden.Live.dll'
QC_DIR = 'src/XI.QuestContent/'
QC = QC_DIR + 'XI.QuestContent.csproj'
QC_BIN = QC_DIR + 'bin/Release/net10.0'
QC_REF = QC_DIR + 'obj/Release/net10.0/ref/XI.QuestContent.dll'
QC_FILES = ('XI.QuestContent.dll', 'XI.QuestContent.pdb')
CHECKS = 'tests/XI.Verify.Quests/XI.Verify.Quests.csproj'
CHECKS_RUN = ['dotnet', 'run', '--no-build', '-c', 'Release', '--project', 'tests/XI.Verify.Quests', '--']
BUILD_ARGS = ['-c', 'Release', '-m:1', '-v:q', '-nologo']
SUMMARY = re.compile(r'^(\d+) passed, (\d+) failed \(')
STOPPED = re.compile(r'^fail-fast: stopped at (.+?), the first failure;')
FLOW_PASS = re.compile(r'^PASS (\S+): \d+ steps as recorded')
COVERAGE_FAIL = re.compile(r'^FAIL coverage (\S+?):')
WAIVER_FAIL = re.compile(r'^FAIL (\S+)\.flow:\d+: unknown handler ')
CHECKS_RESULT = re.compile(r'RESULT: (\d+) passed, (\d+) failed')
REPLAY_FRAME = re.compile(r'\bProgram\.Replay\(')
DB_EXCEPTION = re.compile(r'MySql\w*Exception')
# a flow's FAIL that is its trace's, not its run's (Program.Replay): the tree's, never a mutant's
STALE_TRACE = ('no trace; record it', 'the flow changed since it was recorded', 'the harness seeds')
# a problem the Harness logs on a flow's FAIL that is the run's, not a replay diff: a lost quest/mission row write and
# a lost char_effects write (a DB deadlock or lock conflict, Harness.cs), and a world table that no longer matches the
# recording (the snapshot or schema changed since). Transient or tree-wide, never a mutant's doing, and on the FAIL's
# indented continuation lines (Program.cs joins the problems after the "FAIL <flow>:" line), so the runner stops.
RUN_PROBLEM = ('quest rows: ', 'effect rows: ', 'the world differs from the recording')
NEXT_LINE = re.compile(r'^(PASS|FAIL|SKIP|fail-fast:|\d+ passed, )')
BUILD_TIMEOUT = 1800
CHECKS_TIMEOUT = 1800
REPLAY_TIMEOUT = 3600        # until the base sets it: 5 times its longest replay, at least REPLAY_TIMEOUT_MIN
REPLAY_TIMEOUT_MIN = 1200
TMP_SUFFIX = '.golden-mutants-tmp'
# --one-process (option 3)
SCHEMA_HARNESS_BIN = 'tests/XI.Verify.QuestGolden.Live/bin/Schema'
CHECKS_BIN = 'tests/XI.Verify.Quests/bin/Release/net10.0'
SCHEMA_CHECKS_BIN = 'tests/XI.Verify.Quests/bin/Schema'
CHECKS_DLL = 'XI.Verify.Quests.dll'
QC_INFO = QC_DIR + 'obj/Release/net10.0/XI.QuestContent.AssemblyInfo.cs'
INFO_VERSION = re.compile(r'AssemblyInformationalVersionAttribute\("([^"]*)"\)')
SWITCH_ENV = 'XI_MUTANT'
CANARY_EVERY = 10
HEAP_CEILING_MB = 2048
STARTUP_TIMEOUT = 1800
AFTER_BYE_TIMEOUT = 120      # mutant-speed-3: the lines after BYE are read for this long at most
# --reach (mutant-speed-2). The canary's cadence: the same 10 as without --reach. Its cost is in its flows (only those
# the mutants replayed since the last one), not in the count: on C3b, every 10 is 239 canary flows (~12 min), every 20
# 203 (~10 min, measured), at the end only 64; and 10 halves what a failed canary sends back through option 1
REACH_CANARY_EVERY = 10
REACH_RAN = re.compile(r'^REACH (\S+) ran (\d+) of (\d+) flows; skipped(?: none|: (.+))$')
REACH_FULL = re.compile(r'^REACH (\S+) full: (.+)$')
CANARY_FLOWS = re.compile(r'^CANARY FLOWS (\d+) of (\d+):')
CANARY_REDO = 'the canary after it failed: rerun through option 1'
REACH_WARNING = 'WARNING reach: '
# mutant-speed-3: the extra check commands (main's extra_checks) and checks-first
EXTRA_SUMMARY = re.compile(r'^\s*(?:RESULT: )?(\d+) passed, (\d+) failed\b')
GOLDEN_CHECK_MODES = ('replay', '--selftest', 'startup', 'select-check')
CHECK_KILL = 'KILLED check (flows not run)'


def extra_specs(extra):
    """main's extra_checks as dicts {name, kind, args, project, db}: ('<name>', 'golden', [args]) runs the harness exe
    with the args and `--db <lane>` (the args: a check mode first, never --db or all); ('<name>', 'project', '<dir>',
    [args], db) runs that test project (db True: `--db <lane>` appended). ValueError on anything else"""
    out, names = [], set()
    for e in extra or ():
        if not isinstance(e, (tuple, list)) or len(e) < 3 or e[1] not in ('golden', 'project'):
            raise ValueError(f'an extra check is (name, golden, [args]) or (name, project, dir, [args], db): {e!r}')
        name = str(e[0])
        if not re.fullmatch(r'[A-Za-z0-9_.-]+', name) or name in names:
            raise ValueError(f'an extra check\'s name: letters, digits, _ . -, each once: {name!r}')
        names.add(name)
        if e[1] == 'golden':
            args = [str(a) for a in e[2]]
            if not args or args[0] not in GOLDEN_CHECK_MODES:
                raise ValueError(f'{name}: a golden check starts with one of {", ".join(GOLDEN_CHECK_MODES)}: {args!r}')
            if '--db' in args or 'all' in args:
                raise ValueError(f'{name}: the runner adds --db <lane> itself, and never replays all: {args!r}')
            if args[0] == 'replay' and (len(args) < 2 or args[1].startswith('-')):
                # fix round (review 5): replay's selector defaults to all (Program.cs)
                raise ValueError(f'{name}: a replay check names its selector first (no selector is all): {args!r}')
            out.append({'name': name, 'kind': 'golden', 'args': args, 'project': None, 'db': True})
        else:
            if len(e) < 4:
                raise ValueError(f'{name}: a project check is (name, project, dir, [args], db)')
            args = [str(a) for a in e[3]]
            if '--db' in args:
                raise ValueError(f'{name}: db=True appends --db <lane>; not in the args: {args!r}')
            proj = str(e[2]).replace('\\', '/').rstrip('/')
            out.append({'name': name, 'kind': 'project', 'args': args, 'project': proj,
                        'db': bool(e[4]) if len(e) > 4 else False})
    return out


LOCK_FAIL = re.compile(r'^FAIL char \d+ is in use by another QuestGolden run')


def extra_verdict(name, code, text, place=None):
    """an extra check's run: its first FAIL line (a line that starts with FAIL, or holds [FAIL]), or None when it
    passed; RunnerError when it is no verdict (no summary line, a nonzero exit or a failure count with no FAIL line).
    Fix round (review 3): never a kill from the lane or the tree: a lane lock line, a database exception, a missing or
    stale trace stop the runner, as in a flow replay. place(lines): a golden replay check's FAIL lines placed as the
    flow replay places them (a startup gate line is the check's own; a line of no picked flow and no coverage stops)"""
    lines = text.splitlines()
    fails = [l.strip() for l in lines if l.startswith('FAIL') or '[FAIL]' in l]
    lock = next((l for l in lines if LOCK_FAIL.match(l)), None)
    if lock:
        raise RunnerError(f'the extra check {name}: a lane lock conflict (no verdict): {lock[:200]}')
    if DB_EXCEPTION.search(text):
        raise RunnerError(f'the extra check {name}: a database exception (no verdict): '
                          f'{next((l for l in lines if DB_EXCEPTION.search(l)), "")[:200]}')
    stale = next((l for l in fails if any(t in l for t in STALE_TRACE)), None)
    if stale:
        raise RunnerError(f'the extra check {name}: a missing or stale trace, the tree\'s, not the mutant\'s: '
                          f'{stale[:200]}')
    summary = next((m for m in map(EXTRA_SUMMARY.match, reversed(lines)) if m), None)
    if summary is None:
        raise RunnerError(f'the extra check {name} printed no summary line (exit {code}): {" | ".join(lines[-3:])[:300]}')
    if not fails and (code != 0 or summary.group(2) != '0'):
        raise RunnerError(f'the extra check {name} exit {code}, {summary.group(2)} failed, and no FAIL line: '
                          f'{" | ".join(lines[-3:])[:300]}')
    if fails and place is not None:
        return place(lines)
    return fails[0] if fails else None


class VariantThrew(Exception):
    """--one-process: the mutant's static variant threw when the process made it (VARIANT-THREW): option 1 runs it,
    where the throwing initializer poisons its whole type"""


class RunnerError(Exception):
    """a run whose outcome is no verdict (no summary line, a crash, the database down, a line it cannot place, a bin
    that is not the base build's): the runner stops"""


class CanaryFailed(RunnerError):
    """--reach: a canary failed; the verdicts since the last passing one are not written (option 1 runs them)"""


def keys_of(wt):
    """keys(pattern) -> ['flow:<name>', ...] of tests/golden/flows/<pattern>.flow, in name order (the lanes' keys())"""
    def keys(pat):
        return ['flow:' + os.path.basename(f)[:-5] for f in sorted(glob.glob(os.path.join(wt, 'tests/golden/flows', pat)))]
    return keys


def flow_names(wt):
    """every flow's name, in the harness's order (FlowPaths: the file names', .flow included, ordinal)"""
    files = sorted(f for f in os.listdir(os.path.join(wt, 'tests/golden/flows')) if f.endswith('.flow'))
    return [f[:-5] for f in files]


def resolve(names, elements):
    """the flows a selector's elements pick, as SelectFlows does: flow:<name> one flow, <x> the flow named x and every
    flow of key x; each once, at its first place. An element that picks nothing raises"""
    out, seen = [], set()
    for e in elements:
        if e.startswith('flow:'):
            some = [n for n in names if n == e[5:]]
        else:
            some = [n for n in names if n == e or n.split('#')[0] == e]
        if not some:
            raise RunnerError(f'{e}: no flow of that name')
        for n in some:
            if n not in seen:
                seen.add(n)
                out.append(n)
    return out


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def write_atomic(path, data):
    """data as path's bytes: a temp file beside it, then os.replace (never a half-written file)"""
    tmp = path + TMP_SUFFIX
    with open(tmp, 'wb') as f:
        f.write(data)
        f.flush()
        os.fsync(f.fileno())
    os.replace(tmp, path)


def errors_of(text):
    return [l for l in text.splitlines() if ' error ' in l][:2]


class MutantProcess:
    """the harness's mutants mode as a child process: commands to its stdin, its lines read by a thread so that a wait
    can time out (readline: a line, None at the end of its output, TimeoutError past the timeout)"""

    def __init__(self, cmd, cwd, env):
        self.p = subprocess.Popen(cmd, cwd=cwd, env=env, stdin=subprocess.PIPE, stdout=subprocess.PIPE,
                                  stderr=subprocess.STDOUT, text=True, encoding='utf-8', errors='replace', bufsize=1)
        self.q = queue.Queue()
        threading.Thread(target=self._read, daemon=True).start()

    def _read(self):
        for line in self.p.stdout:
            self.q.put(line.rstrip('\r\n'))
        self.q.put(None)

    def send(self, line):
        try:
            self.p.stdin.write(line + '\n')
            self.p.stdin.flush()
        except OSError:
            pass                    # the process is gone: the next readline says so

    def readline(self, timeout):
        try:
            return self.q.get(timeout=max(1.0, timeout))
        except queue.Empty:
            raise TimeoutError from None

    def exit_code(self, wait=60):
        try:
            return self.p.wait(wait)
        except subprocess.TimeoutExpired:
            return None

    def kill(self):
        if self.p.poll() is None:
            if os.name == 'nt':
                subprocess.run(['taskkill', '/T', '/F', '/PID', str(self.p.pid)], capture_output=True)
            else:
                self.p.kill()
        try:
            self.p.wait(60)
        except subprocess.TimeoutExpired:
            pass


class Runner:
    def __init__(self, wt, out, db, checks=None, log=print, extra=None, checks_first=False):
        self.wt, self.out, self.db, self.checks, self.log = wt, out, db, checks, log
        self.extra = extra_specs(extra)     # mutant-speed-3: the extra check commands
        self.checks_first = checks_first    # mutant-speed-3: --checks-first
        self.names = flow_names(wt)
        self.base_ref = None
        self.base_bin = None        # {path in the bin: sha} of every dll, the unmutated whole build
        self.dirty = False          # a mutant's whole build left the bin (and the projects' outputs) mutated
        self.replay_timeout = REPLAY_TIMEOUT
        self.marker = out + '.inflight'
        self.proc = None            # --one-process: the mutants process
        self.schema_dir = os.path.abspath(out) + '.schema'    # handed to child processes, whose cwd is the worktree

    def p(self, rel):
        return os.path.join(self.wt, rel)

    def execute(self, cmd, timeout, env=None):
        """(exit code, stdout + stderr); the process tree killed and TimeoutExpired raised past the timeout"""
        p = subprocess.Popen(cmd, cwd=self.wt, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True,
                             encoding='utf-8', errors='replace', env=env)
        try:
            out, _ = p.communicate(timeout=timeout)
        except subprocess.TimeoutExpired:
            if os.name == 'nt':
                subprocess.run(['taskkill', '/T', '/F', '/PID', str(p.pid)], capture_output=True)
            else:
                p.kill()
            p.communicate()
            raise
        return p.returncode, out

    def run(self, cmd, timeout, env=None):
        try:
            return self.execute(cmd, timeout) if env is None else self.execute(cmd, timeout, env)
        except subprocess.TimeoutExpired:
            raise RunnerError(f'{" ".join(str(c) for c in cmd[:4])} ... ran over {timeout:.0f} s and was killed: '
                              'no verdict') from None

    def spawn(self, cmd, env):
        """--one-process: the mutants process"""
        return MutantProcess(cmd, self.wt, env)

    def write(self, line):
        with open(self.out, 'a', encoding='utf-8') as out:
            out.write(line + '\n')

    def timing(self, line):
        with open(self.out + '.timing.tsv', 'a', encoding='utf-8') as out:
            out.write(line + '\n')

    # ---- the tree: a mutated file is marked while it is

    def check_marker(self):
        """an earlier run's <out>.inflight: gone when its file is as it was, else the runner stops"""
        if not os.path.exists(self.marker):
            return
        with open(self.marker, encoding='utf-8') as f:
            rel, want = (f.read().split('\n') + ['', ''])[:2]
        full = self.p(rel)
        now = sha(full) if os.path.exists(full) else None
        backup = self.marker + '.orig'
        if now != want:
            raise RunnerError(f'{self.marker}: an earlier run stopped with {rel} mutated (sha {now}, its original '
                              f'{want}): restore it from {backup} (or git checkout -- {rel}), check the tree, then '
                              'delete the marker')
        if os.path.exists(full + TMP_SUFFIX):
            os.remove(full + TMP_SUFFIX)
        self.unmark()
        self.log(f'{self.marker}: an earlier run\'s marker, {rel} as its original: removed')

    def mark(self, rel, orig):
        write_atomic(self.marker + '.orig', orig)
        write_atomic(self.marker, f'{rel}\n{hashlib.sha256(orig).hexdigest()}\n'.encode())

    def unmark(self):
        for f in (self.marker, self.marker + '.orig'):
            if os.path.exists(f):
                os.remove(f)

    # ---- builds

    def build_whole(self):
        code, text = self.run(['dotnet', 'build', HARNESS] + BUILD_ARGS, BUILD_TIMEOUT)
        return code == 0, errors_of(text)

    def bin_hashes(self):
        """{path in the harness bin: sha} of every dll the harness loads (its own, the projects', the packages')"""
        root, out = self.p(HARNESS_BIN), {}
        for d, _, files in os.walk(root):
            for f in files:
                if f.lower().endswith('.dll'):
                    full = os.path.join(d, f)
                    out[os.path.relpath(full, root).replace('\\', '/')] = sha(full)
        return out

    def check_bin(self, what, skip=()):
        """every dll of the harness bin (but skip) the base build's, none missing or added: else the runner stops"""
        now = self.bin_hashes()
        bad = sorted(k for k in set(now) | set(self.base_bin) if k not in skip and now.get(k) != self.base_bin.get(k))
        if bad:
            raise RunnerError(f'{what}: {len(bad)} dll(s) of the harness bin are not the unmutated base build\'s: '
                              + ', '.join(bad[:8]))
        return len(now)

    def build_first(self):
        """the unmutated harness, whole: the reference assembly and every dll of the bin the mutants are checked
        against"""
        ok, errs = self.build_whole()
        if not ok:
            raise RunnerError('the unmutated harness does not build: ' + ' | '.join(errs))
        self.base_ref = sha(self.p(QC_REF))
        self.base_bin = self.bin_hashes()
        self.dirty = False
        if QC_FILES[0] not in self.base_bin:
            raise RunnerError(f'{HARNESS_BIN} holds no {QC_FILES[0]}')

    def clean(self, what):
        """the restored tree built whole again: every dll of the bin and the reference assembly the base build's"""
        t = time.monotonic()
        ok, errs = self.build_whole()
        if not ok:
            raise RunnerError(f'{what}: the restored tree does not build: ' + ' | '.join(errs))
        n = self.check_bin(what)
        if sha(self.p(QC_REF)) != self.base_ref:
            raise RunnerError(f'{what}: {QC_REF} is not the base build\'s')
        self.dirty = False
        self.log(f'{what}: the harness built whole again, all {n} dlls of its bin as the base build '
                 f'({time.monotonic() - t:.0f} s)')
        self.timing(f'CLEAN\t{what}\tbuild {time.monotonic() - t:.1f}')

    def build_mutant(self, path):
        """(ok, errors, how): XI.QuestContent alone and copied into the harness's bin (every other dll checked), or
        the harness whole (the bin dirty: clean() before the next mutant)"""
        if not path.replace('\\', '/').startswith(QC_DIR):
            self.dirty = True
            ok, errs = self.build_whole()
            return ok, errs, 'whole'
        code, text = self.run(['dotnet', 'build', QC, '--no-dependencies'] + BUILD_ARGS, BUILD_TIMEOUT)
        if code != 0:
            return False, errors_of(text), 'questcontent'
        if sha(self.p(QC_REF)) != self.base_ref:
            # the API changed: the projects that compile against it are built again, as the whole build does
            self.dirty = True
            ok, errs = self.build_whole()
            return ok, errs, 'whole (reference assembly changed)'
        for f in QC_FILES:
            src, dst = self.p(os.path.join(QC_BIN, f)), self.p(os.path.join(HARNESS_BIN, f))
            shutil.copy2(src, dst)
            if sha(src) != sha(dst):
                raise RunnerError(f'{dst}: the copy differs from {src}')
        n = self.check_bin('the fast build path, before the replay', skip=QC_FILES)
        self.log(f'the fast build path: {QC_FILES[0]} copied, the other {n - 1} dlls of the bin the base build\'s')
        return True, [], 'questcontent'

    def dll_hashes(self, bin_dir):
        """{path in bin_dir: sha} of every dll under it"""
        root, out = self.p(bin_dir), {}
        for d, _, files in os.walk(root):
            for f in files:
                if f.lower().endswith('.dll'):
                    full = os.path.join(d, f)
                    out[os.path.relpath(full, root).replace('\\', '/')] = sha(full)
        return out

    def check_bins(self):
        """(name, csproj, bin_dir) of every project (but the harness) a run builds into its own Release bin: the fake
        checks and each project extra check. Their bin can hold a mutant's XI.QuestContent.dll (run_checks / run_extra
        build them with the source mutated); build_last restores them"""
        out = []
        if self.checks is not None:
            out.append(('the checks', CHECKS, CHECKS_BIN))
        for c in self.extra:
            if c['kind'] == 'project':
                out.append((c['name'], c['project'], f'{c["project"]}/bin/Release/net10.0'))
        return out

    def build_last(self):
        """the tree's code back in the bin (the source is restored): the harness built whole, then every other project
        the run builds into its own bin (the checks, each project extra) whose XI.QuestContent.dll is still a mutant's,
        so no bin keeps the last default-path mutant's dll and the next run of that project does not fail falsely. Every
        dll of every bin the base build's; stated in the run's last line"""
        self.clean('after the last mutant')
        base_qc = self.base_bin.get(QC_FILES[0])
        restored = []
        for name, proj, bin_dir in self.check_bins():
            dll = self.p(os.path.join(bin_dir, QC_FILES[0]))
            if not os.path.exists(dll) or sha(dll) != base_qc:
                t = time.monotonic()
                code, text = self.run(['dotnet', 'build', proj] + BUILD_ARGS, BUILD_TIMEOUT)
                if code != 0:
                    raise RunnerError(f'after the last mutant: {proj} does not build restored: '
                                      + ' | '.join(errors_of(text)))
                now = self.dll_hashes(bin_dir)
                if now.get(QC_FILES[0]) != base_qc:
                    raise RunnerError(f'after the last mutant: {bin_dir}/{QC_FILES[0]} is not the base build\'s '
                                      f'after the rebuild')
                restored.append(f'{name} ({len(now)} dlls, {time.monotonic() - t:.0f} s)')
        if restored:
            self.log(f'after the last mutant: {len(restored)} more project(s) rebuilt, every bin\'s '
                     f'{QC_FILES[0]} the base build\'s again: ' + ', '.join(restored))
        else:
            self.log('after the last mutant: no other project bin held a mutant; only the harness was restored')

    # ---- replay

    def replay(self, elements):
        """one replay of the elements (--fail-fast --no-gate): (exit code, lines)"""
        sel = ','.join(elements)
        if len(sel) > 30000:
            raise RunnerError(f'the selection is {len(sel)} characters: name keys, not each flow')
        code, text = self.run(['dotnet', self.p(GOLDEN_DLL), 'replay', sel, '--fail-fast', '--no-gate', '--db', self.db],
                              self.replay_timeout)
        lines = text.splitlines()
        if not any(SUMMARY.match(l) for l in lines):
            raise RunnerError(f'replay exit {code}, no summary line: {" | ".join(lines[-3:])[:400]}')
        if code != 0 and not any(l.startswith('FAIL') for l in lines):
            raise RunnerError(f'replay exit {code} and no FAIL line: {" | ".join(lines[-3:])[:400]}')
        return code, lines

    @staticmethod
    def block(lines, i):
        """the FAIL line lines[i] with its indented continuation lines, up to the next verdict line (NEXT_LINE).
        Program.cs prints a flow's problems as continuation lines after a bare "FAIL <flow>:", so its detail lives
        here, not in the FAIL line itself"""
        out = [lines[i]]
        for l in lines[i + 1:]:
            if NEXT_LINE.match(l):
                break
            out.append(l)
        return out

    def spot(self, i, lines, picked, done):
        """('flow', name) or ('coverage', key) of the FAIL line lines[i]; RunnerError when it is neither"""
        line = lines[i]
        head = line[5:].split(':', 1)[0]
        if head in picked:
            why = line[5 + len(head) + 1:]
            if any(s in why for s in STALE_TRACE):
                raise RunnerError(f'{head}: its trace is missing or stale, the tree\'s, not the mutant\'s: {line[:200]}')
            # a problem on the flow's continuation lines that is the run's, not a replay diff (a lost row write, a world
            # that no longer matches the recording): the tree's or transient, never a mutant's, so no verdict
            block = self.block(lines, i)
            bad = next((p for p in RUN_PROBLEM if any(p in l for l in block)), None)
            if bad is not None:
                raise RunnerError(f'{head}: a problem of the run, not a replay diff ({bad.strip().rstrip(":")}), the '
                                  f'tree\'s or transient, not the mutant\'s: {" ".join(l.strip() for l in block)[:200]}')
            done.add(head)
            return 'flow', head
        m = WAIVER_FAIL.match(line)
        if m and m.group(1) in picked:
            return 'flow', m.group(1)
        m = COVERAGE_FAIL.match(line)
        if m:
            return 'coverage', m.group(1)
        if line.startswith('FAIL exception:'):
            text = '\n'.join(self.block(lines, i))
            if DB_EXCEPTION.search(text):
                raise RunnerError(f'a database exception (no verdict): {line[:200]}')
            if not REPLAY_FRAME.search(text):
                raise RunnerError(f'an exception outside any flow\'s replay (no Program.Replay in its stack): {line[:200]}')
            rest = [n for n in picked if n not in done]
            if not rest:
                raise RunnerError(f'an exception in a replay after every flow had its line: {line[:200]}')
            done.add(rest[0])
            return 'flow', rest[0]
        raise RunnerError('a FAIL line that is no picked flow\'s and no coverage line (a lane lock, the party cleanup '
                          f'check, the item stacks, a parse, ...): {line[:200]}')

    def place(self, lines, scope_names, picked, scope_fails=None, skipped=()):
        """(scope or group, the first FAIL line) of a failed replay of picked (in order), every FAIL line placed (see
        the module's text). scope_fails: () -> whether the scope alone fails (a coverage line's place); None: picked
        is the scope. skipped (--reach): the picked flows the block did not replay (they pass, and print nothing)"""
        stopped = next((m.group(1) for m in map(STOPPED.match, lines) if m), None)
        if stopped is not None and stopped not in picked:
            raise RunnerError(f'the replay stopped at {stopped}, before any flow: no verdict')
        done = {m.group(1) for m in map(FLOW_PASS.match, lines) if m}
        if skipped:
            if stopped in skipped or done & set(skipped):
                raise RunnerError(f'a skipped flow has a line ({stopped if stopped in skipped else sorted(done & set(skipped))[0]})')
            done |= set(skipped)
        spots = []
        for i, l in enumerate(lines):
            m = FLOW_PASS.match(l)
            if m:
                done.add(m.group(1))
            elif l.startswith('FAIL'):
                spots.append((self.spot(i, lines, picked, done), l))
        if not spots:
            raise RunnerError('a failed replay with no FAIL line')
        if skipped and any(k == 'flow' and w in skipped for (k, w), _ in spots):
            raise RunnerError(f'a FAIL line of a skipped flow: {next(l for (k, w), l in spots if k == "flow" and w in skipped)[:160]}')
        (kind, what), first = spots[0]
        if stopped is not None and (kind, what) != ('flow', stopped):
            raise RunnerError(f'the replay stopped at {stopped}, but its first FAIL line is {first[:160]}')
        if kind == 'flow':
            return ('scope' if what in scope_names else 'group'), first
        if any(n not in done for n in picked):
            raise RunnerError(f'a coverage line while flows had no line: {first[:160]}')
        if scope_fails is None or all(n in scope_names for n in picked):
            return 'scope', first
        return ('scope' if scope_fails() else 'group'), first

    def scope_alone(self, scope, scope_flows, times):
        """the first FAIL line of the scope replayed alone (every FAIL line placed), or None"""
        t = time.monotonic()
        code, lines = self.replay(scope)
        times['scope'] = times.get('scope', 0) + time.monotonic() - t
        if not any(l.startswith('FAIL') for l in lines):
            return None
        return self.place(lines, set(scope_flows), scope_flows)[1]

    def combined(self, scope, group):
        rest = [g for g in group if g not in scope]
        return list(scope) + rest

    # ---- the fake checks

    def run_checks(self):
        """(built, exit code, [FAIL] lines); RunnerError when the run is no verdict (no RESULT line, or a nonzero exit
        with no [FAIL]: a crash, an --only that matches nothing)"""
        code, text = self.run(['dotnet', 'build', CHECKS] + BUILD_ARGS, BUILD_TIMEOUT)
        if code != 0:
            return False, code, []
        code, text = self.run(CHECKS_RUN + list(self.checks), CHECKS_TIMEOUT)
        lines = text.splitlines()
        chk = [l.strip() for l in lines if '[FAIL]' in l]
        result = next((l.strip() for l in lines if CHECKS_RESULT.search(l)), None)
        if result is None:
            raise RunnerError(f'the checks printed no RESULT line (exit {code}): {" | ".join(lines[-3:])[:300]}')
        if code != 0 and not chk:
            raise RunnerError(f'the checks exit {code} with no [FAIL] line: {result[:200]}')
        return True, code, chk

    # ---- mutant-speed-3: the extra checks, and the checks as one verdict

    def has_checks(self):
        return self.checks is not None or bool(self.extra)

    def extra_cmd(self, c, schema=False):
        """the command of an extra check: from the worktree's bins, or (schema) the schema copies of --one-process"""
        if c['kind'] == 'golden':
            dll = (SCHEMA_HARNESS_BIN if schema else HARNESS_BIN) + '/XI.Verify.QuestGolden.Live.dll'
            return ['dotnet', self.p(dll)] + c['args'] + ['--db', self.db]
        args = c['args'] + (['--db', self.db] if c['db'] else [])
        if schema:
            return ['dotnet', self.p(f'{c["project"]}/bin/Schema/{os.path.basename(c["project"])}.dll')] + args
        return ['dotnet', 'run', '--no-build', '-c', 'Release', '--project', c['project'], '--'] + args

    def run_extra(self, c, env=None, schema=False):
        """(built, its first FAIL line or None): a project check is built first (not from a schema copy)"""
        if c['kind'] == 'project' and not schema:
            code, _ = self.run(['dotnet', 'build', c['project']] + BUILD_ARGS, BUILD_TIMEOUT)
            if code != 0:
                return False, None
        code, text = self.run(self.extra_cmd(c, schema), CHECKS_TIMEOUT, env)
        return True, extra_verdict(c['name'], code, text, self.extra_place(c))

    def extra_place(self, c):
        """a golden replay check's placing of its FAIL lines (None for any other check): a startup gate line is the
        check's own verdict; every other FAIL line is placed over the selector's flows as a flow replay's (a flow's,
        a waiver's, a coverage line, an exception in a flow), anything else stops the runner"""
        if c['kind'] != 'golden' or c['args'][0] != 'replay':
            return None

        def place(lines):
            gate = next((l for l in lines if l.startswith('FAIL gate:')), None)
            if gate:
                return gate.strip()
            picked = resolve(self.names, c['args'][1].split(','))
            return self.place([l for l in lines if not l.startswith('fail-fast: stopped at the startup gate')],
                              set(picked), picked)[1].strip()
        return place

    def all_checks(self):
        """(built, the first kill line or None): the fake checks, then each extra check in its order; the first
        printed FAIL decides (an extra check's line as `[<name>] <line>`)"""
        if self.checks is not None:
            built, _, chk = self.run_checks()
            if not built:
                return False, None
            if chk:
                return True, chk[0]
        for c in self.extra:
            built, line = self.run_extra(c)
            if not built:
                return False, None
            if line:
                return True, f'[{c["name"]}] {line}'
        return True, None

    def base_extra(self, run, prefix=''):
        """each extra check unmutated (run(c) -> (built, line)), BASE CHECK <name> rows: True when all pass"""
        for c in self.extra:
            t = time.monotonic()
            built, line = run(c)
            ok = built and line is None
            why = 'pass' if ok else ('FAIL build failed' if not built else f'FAIL {line[:150]}')
            self.write(f'BASE {prefix}CHECK {c["name"]}\t{" ".join(c["args"])}\t{why}')
            self.timing(f'BASE {prefix}CHECK {c["name"]}\tchecks\t{time.monotonic() - t:.1f}')
            self.log(f'BASE {prefix}CHECK {c["name"]}: {why} ({time.monotonic() - t:.0f} s)')
            if not ok:
                return False
        return True

    # ---- the run

    def base(self, plan, prefix=''):
        """plan: the distinct (scope, group) of the mutants. Each scope alone, each mutant's exact replay, the fake
        checks: True when all pass (the first failure stops). prefix: the BASE lines' (the fallbacks' own base)"""
        scopes = []
        for s, _ in plan:
            if s not in scopes:
                scopes.append(s)
        runs = []
        for s, g in plan:
            c = self.combined(s, g)
            if c not in runs:
                runs.append(c)
        items = [(prefix + ('SC' if len(scopes) == 1 else f'SC{i + 1}'), s) for i, s in enumerate(scopes)]
        items += [(prefix + ('RUN' if len(runs) == 1 else f'RUN{i + 1}'), c) for i, c in enumerate(runs)]
        longest = 0
        for label, sel in items:
            t = time.monotonic()
            code, lines = self.replay(sel)
            took = time.monotonic() - t
            longest = max(longest, took)
            fails = [l for l in lines if l.startswith('FAIL')]
            last = lines[-1][:120] if lines else ''
            self.write(f'BASE {label}\t{len(sel)} keys\t{"FAIL " + fails[0][:150] if fails else "pass"}\t{last}')
            self.timing(f'BASE {label}\treplay\t{took:.1f}')
            self.log(f'BASE {label}: {"FAIL" if fails else "pass"} ({took:.0f} s, {len(sel)} keys)')
            if fails or code != 0:
                return False
        self.replay_timeout = max(REPLAY_TIMEOUT_MIN, 5 * longest)
        if self.checks is not None:
            t = time.monotonic()
            built, code, chk = self.run_checks()
            ok = built and code == 0 and not chk
            why = 'pass' if ok else ('FAIL checks build failed' if not built else f'FAIL exit {code} {(chk or [""])[0][:150]}')
            self.write(f'BASE {prefix}CHECKS\t{" ".join(self.checks)}\t{why}')
            self.timing(f'BASE {prefix}CHECKS\tchecks\t{time.monotonic() - t:.1f}')
            self.log(f'BASE {prefix}CHECKS: {why} ({time.monotonic() - t:.0f} s)')
            if not ok:
                return False
        if not self.base_extra(self.run_extra, prefix):
            return False
        self.log(f'the base passes; a replay over {self.replay_timeout:.0f} s is killed')
        return True

    def mutant(self, mid, path, old, new, scope, group, note=None):
        full = self.p(path)
        with open(full, 'rb') as f:
            orig = f.read()
        o, n = old.encode(), new.encode()
        if orig.count(o) != 1:
            self.write(f'{mid}\tBAD MUTANT: {orig.count(o)} matches')
            return 'BAD MUTANT'
        times, how = {}, None
        t0 = time.monotonic()
        self.mark(path, orig)
        try:
            write_atomic(full, orig.replace(o, n))
            t = time.monotonic()
            ok, errs, how = self.build_mutant(path)
            times['build'] = time.monotonic() - t
            if not ok:
                self.write(f'{mid}\tBUILD FAILED\t{" | ".join(errs)}')
                return 'BUILD FAILED'
            picked_elements = self.combined(scope, group)
            picked = resolve(self.names, picked_elements)
            scope_flows = resolve(self.names, scope)
            scope_names = set(scope_flows)
            first = None
            if self.checks_first and self.has_checks():
                # mutant-speed-3 --checks-first: the checks before the replay; a printed FAIL kills, no flow runs
                t = time.monotonic()
                first = self.all_checks()
                times['checks'] = time.monotonic() - t
                if first[0] and first[1]:
                    self.write(f'{mid}\t{CHECK_KILL}\t{first[1][:150]}')
                    return CHECK_KILL
            t = time.monotonic()
            code, lines = self.replay(picked_elements)
            times['replay'] = time.monotonic() - t
            if any(l.startswith('FAIL') for l in lines):
                w, line = self.place(lines, scope_names, picked,
                                     lambda: self.scope_alone(scope, scope_flows, times) is not None)
                self.write(f'{mid}\tKILLED\t{w}\t{line[:160]}')
                return f'KILLED {w}'
            # review M2: a scope key's coverage a group flow reached in the combined run fails with the scope alone
            if len(scope_flows) < len(picked):
                line = self.scope_alone(scope, scope_flows, times)
                if line is not None:
                    self.write(f'{mid}\tKILLED\tscope\t{line[:160]}')
                    return 'KILLED scope'
            if not self.has_checks():
                self.write(f'{mid}\tSURVIVED flows\tno checks')
                return 'SURVIVED flows'
            if first is None:
                t = time.monotonic()
                first = self.all_checks()
                times['checks'] = time.monotonic() - t
            built, kill = first
            if not built:
                self.write(f'{mid}\tSURVIVED flows\tchecks build failed')
                return 'SURVIVED flows'
            verdict = 'SURVIVED flows, KILLED by check' if kill else 'SURVIVED ALL'
            self.write(f'{mid}\t{verdict}\t{(kill[:150] if kill else "")}')
            return verdict
        finally:
            write_atomic(full, orig)
            if sha(full) != hashlib.sha256(orig).hexdigest():
                raise RunnerError(f'{path}: the restore did not take; {self.marker} kept')
            self.unmark()
            times['total'] = time.monotonic() - t0
            self.timing(f'{mid}\t' + '\t'.join(f'{k} {v:.1f}' for k, v in times.items()) + f'\tbuild-path {how}'
                        + (f'\tpath {note}' if note else ''))


class OneProcess:
    """--one-process (see the module's text): the schema, its build, the mutants in one process, the fallbacks"""

    def __init__(self, r, reach=False, canary_every=None, canary_minutes=0):
        self.r = r
        self.checks_base = None     # {path in the checks' bin: sha}
        self.canaries = 0
        self.canary_secs = 0.0  # the canaries' time, kept out of the mutants' rows (each canary has its own)
        self.reach = reach      # --reach: the reach plan, the reduced blocks, the flows' canary, the verdicts' window
        self.canary_every = canary_every
        self.canary_minutes = canary_minutes
        self.pending = []       # --reach: the verdict rows since the last passing canary, written when the next passes
        self.window = []        # ... and their mutants
        self.exit_after_bye = None  # mutant-speed-3: the process's nonzero exit after BYE, every verdict written
        self.extra_base = {}        # mutant-speed-3: {extra project check: {path in its bin: sha}}
        self.first = {}             # --checks-first: {mid: (built, None)} of the mutants whose checks passed first
        self.checks_based = False   # the checks' base already ran (the checks-first phase, before the process)
        self.extra_queue = []       # survivors whose extra checks run after the process (they share its lane)

    # ---- the schema

    def schema(self, ms):
        """{mid: (status, kind or reason)} of the mutants (old text once each) after the harness's schema mode;
        ms: (mid, path, old, new, n)"""
        r = self.r
        os.makedirs(r.schema_dir, exist_ok=True)
        path = os.path.join(r.schema_dir, 'mutants.json')
        with open(path, 'w', encoding='utf-8') as f:
            json.dump({'mutants': [{'id': m, 'n': n, 'path': p, 'old': o, 'new': w} for m, p, o, w, n in ms]}, f, indent=1)
        # --db although the schema mode reads no database: the golden exe never runs without the lane's
        code, text = r.run(['dotnet', r.p(GOLDEN_DLL), 'schema', path, '--out', r.schema_dir, '--db', r.db], BUILD_TIMEOUT)
        if code != 0:
            raise RunnerError(f'the schema mode exit {code}: {" | ".join(text.splitlines()[-3:])[:400]}')
        with open(os.path.join(r.schema_dir, 'schema.json'), encoding='utf-8') as f:
            doc = json.load(f)
        out = {}
        for m in doc['mutants']:
            out[m['id']] = (m['status'], m['kind'] if m['status'] == 'schema' else m['reason'])
        missing = [m for m, *_ in ms if m not in out]
        if missing:
            raise RunnerError(f'the schema mode left out {" ".join(missing[:8])}')
        self.files = doc['files']
        for line in text.splitlines():
            if line.startswith('schema: '):
                r.log(line)
        return out

    def compile_items(self):
        """the XI.QuestContent project's Compile items, in its order: (relative path, full path)"""
        r = self.r
        code, text = r.run(['dotnet', 'msbuild', QC, '-getItem:Compile', '-p:Configuration=Release', '-nologo'], BUILD_TIMEOUT)
        if code != 0:
            raise RunnerError(f'msbuild -getItem:Compile exit {code}: {text[-300:]}')
        items = json.loads(text[text.index('{'):])['Items']['Compile']
        return [(i['Identity'].replace('\\', '/'), i['FullPath']) for i in items]

    def build(self):
        """XI.QuestContent with the schema files built from a wrapper project in <out>.schema/build: the project's
        Compile items in order, each schema file in its source's place, the base build's informational version; its
        reference assembly must be the base build's (QC_REF). Returns the schema dll's and pdb's paths"""
        r = self.r
        gen = {f['path'][len(QC_DIR):]: f['gen'] for f in self.files}
        items = self.compile_items()
        used = set()
        sources = []
        for rel, full in items:
            if rel in gen:
                used.add(rel)
                sources.append(gen[rel])
            else:
                sources.append(full)
        if used != set(gen):
            raise RunnerError(f'schema files with no Compile item: {sorted(set(gen) - used)[:4]}')
        with open(r.p(QC_INFO), encoding='utf-8-sig') as f:
            m = INFO_VERSION.search(f.read())
        if not m:
            raise RunnerError(f'{QC_INFO}: no informational version')
        build = os.path.join(r.schema_dir, 'build')
        if os.path.isdir(build):
            shutil.rmtree(build)
        os.makedirs(build)
        esc = lambda t: t.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;').replace('"', '&quot;')
        proj = ['<Project Sdk="Microsoft.NET.Sdk">', '  <PropertyGroup>',
                '    <TargetFramework>net10.0</TargetFramework>', '    <Nullable>disable</Nullable>',
                '    <ImplicitUsings>disable</ImplicitUsings>', '    <LangVersion>latest</LangVersion>',
                '    <AssemblyName>XI.QuestContent</AssemblyName>', '    <RootNamespace>XI.QuestContent</RootNamespace>',
                '    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>',
                '    <EnableSourceControlManagerQueries>false</EnableSourceControlManagerQueries>',
                '    <IncludeSourceRevisionInInformationalVersion>false</IncludeSourceRevisionInInformationalVersion>',
                f'    <InformationalVersion>{esc(m.group(1))}</InformationalVersion>', '  </PropertyGroup>', '  <ItemGroup>']
        proj += [f'    <Compile Include="{esc(os.path.abspath(x))}" />' for x in sources]
        proj += ['  </ItemGroup>', '  <ItemGroup>',
                 f'    <ProjectReference Include="{esc(r.p("src/XI.Quests/XI.Quests.csproj"))}" />', '  </ItemGroup>',
                 '</Project>']
        csproj = os.path.join(build, 'XI.QuestContent.csproj')
        with open(csproj, 'w', encoding='utf-8') as f:
            f.write('\n'.join(proj) + '\n')
        code, text = r.run(['dotnet', 'build', csproj, '--no-dependencies'] + BUILD_ARGS, BUILD_TIMEOUT)
        if code != 0:
            raise RunnerError('the schema build fails: ' + ' | '.join(errors_of(text)))
        ref = os.path.join(build, 'obj/Release/net10.0/ref/XI.QuestContent.dll')
        if sha(ref) != r.base_ref:
            raise RunnerError('the schema build\'s reference assembly is not the base build\'s: a schema changed the API')
        dll = os.path.join(build, 'bin/Release/net10.0/XI.QuestContent.dll')
        return dll, dll[:-4] + '.pdb'

    def place_bins(self, dll, pdb):
        """copies of the harness's and the checks' bins (bin/Schema) with the schema dll; every dll of each copy its
        base build's but XI.QuestContent.dll, which is the schema build's"""
        r = self.r
        r.check_bin('before the schema bins')
        bins = [(HARNESS_BIN, SCHEMA_HARNESS_BIN, r.base_bin), (CHECKS_BIN, SCHEMA_CHECKS_BIN, self.checks_base)]
        bins += [(f'{c["project"]}/bin/Release/net10.0', f'{c["project"]}/bin/Schema', self.extra_base[c['name']])
                 for c in r.extra if c['kind'] == 'project']
        for src, dst, base in bins:
            if base is None:
                continue
            if os.path.isdir(r.p(dst)):
                shutil.rmtree(r.p(dst))
            shutil.copytree(r.p(src), r.p(dst))
            for f, x in zip(QC_FILES, (dll, pdb)):
                shutil.copy2(x, r.p(os.path.join(dst, f)))
            now = {}
            root = r.p(dst)
            for d, _, files in os.walk(root):
                for f in files:
                    if f.lower().endswith('.dll'):
                        full = os.path.join(d, f)
                        now[os.path.relpath(full, root).replace('\\', '/')] = sha(full)
            want = dict(base)
            want[QC_FILES[0]] = sha(dll)
            bad = sorted(k for k in set(now) | set(want) if now.get(k) != want.get(k))
            if bad:
                raise RunnerError(f'{dst}: {len(bad)} dll(s) are not the base build\'s (or the schema build\'s): ' + ', '.join(bad[:8]))
            r.log(f'{dst}: the schema {QC_FILES[0]}, the other {len(now) - 1} dlls the base build\'s')

    def build_checks(self):
        r = self.r
        code, text = r.run(['dotnet', 'build', CHECKS] + BUILD_ARGS, BUILD_TIMEOUT)
        if code != 0:
            raise RunnerError('the checks do not build unmutated: ' + ' | '.join(errors_of(text)))
        root, out = r.p(CHECKS_BIN), {}
        for d, _, files in os.walk(root):
            for f in files:
                if f.lower().endswith('.dll'):
                    full = os.path.join(d, f)
                    out[os.path.relpath(full, root).replace('\\', '/')] = sha(full)
        if out.get(QC_FILES[0]) != r.base_bin.get(QC_FILES[0]):
            raise RunnerError(f'{CHECKS_BIN}/{QC_FILES[0]} is not the harness\'s base build\'s')
        self.checks_base = out

    def build_extra(self):
        """mutant-speed-3: each extra project check built unmutated and its bin hashed (its XI.QuestContent.dll must
        be the harness's base build's: a schema copy of its bin swaps it)"""
        r = self.r
        for c in r.extra:
            if c['kind'] != 'project':
                continue
            code, text = r.run(['dotnet', 'build', c['project']] + BUILD_ARGS, BUILD_TIMEOUT)
            if code != 0:
                raise RunnerError(f'the extra check {c["name"]} does not build unmutated: ' + ' | '.join(errors_of(text)))
            root, out = r.p(f'{c["project"]}/bin/Release/net10.0'), {}
            for d, _, files in os.walk(root):
                for f in files:
                    if f.lower().endswith('.dll'):
                        full = os.path.join(d, f)
                        out[os.path.relpath(full, root).replace('\\', '/')] = sha(full)
            if out.get(QC_FILES[0]) != r.base_bin.get(QC_FILES[0]):
                raise RunnerError(f'{root}/{QC_FILES[0]} is missing or not the harness\'s base build\'s: the extra '
                                  f'check {c["name"]} could not see a mutant')
            self.extra_base[c['name']] = out

    def check_env(self, n):
        """the checks' environment: XI_MUTANT=<n> (None: unset)"""
        env = {k: v for k, v in os.environ.items() if k != SWITCH_ENV}
        if n:
            env[SWITCH_ENV] = str(n)
        return env

    def all_checks(self, n):
        """Runner.all_checks from the schema copies with XI_MUTANT=<n> (the extras only while no mutants process
        runs: they share its lane)"""
        r = self.r
        if r.checks is not None:
            _, _, chk = self.run_checks(n)
            if chk:
                return True, chk[0]
        return self.extras(n)

    def extras(self, n):
        """(True, the first extra check's kill line or None), from the schema copies with XI_MUTANT=<n>"""
        r = self.r
        if r.proc is not None:
            raise RunnerError('an extra check while the mutants process runs (they would share its lane)')
        for c in r.extra:
            _, line = r.run_extra(c, env=self.check_env(n), schema=True)
            if line:
                return True, f'[{c["name"]}] {line}'
        return True, None

    def checks_first_phase(self, schema, numbers, no_base):
        """--checks-first before the process: the checks' base (unmutated, BASE CHECKS and BASE CHECK rows) unless
        --no-base, then each schema mutant's checks with its switch; a printed FAIL is its verdict
        (KILLED check (flows not run), written now: it depends on no flow and no process), the others go on to the
        process (self.first). Returns (the mutants left, how many were killed), or None when the base fails"""
        r = self.r
        if not no_base:
            if r.checks is not None and not self.base_checks():
                return None
            if not r.base_extra(lambda c: r.run_extra(c, env=self.check_env(None), schema=True)):
                return None
            self.checks_based = True
        keep, killed = [], 0
        for m in schema:
            mid, n = m[0], numbers[m[0]]
            t = time.monotonic()
            built, kill = self.all_checks(n)
            r.timing(f'{mid}\tchecks {time.monotonic() - t:.1f}\tpath checks-first')
            if built and kill:
                r.write(f'{mid}\t{CHECK_KILL}\t{kill[:150]}')
                print(f'{mid}: {CHECK_KILL}', flush=True)
                killed += 1
            else:
                self.first[mid] = (built, kill)
                keep.append(m)
        r.log(f'checks first: {killed} of {len(schema)} killed by a check (their flows not run), {len(keep)} to the '
              'process')
        return keep, killed

    def run_queued_extras(self):
        """the extra checks of the survivors the process left (it is gone now): their rows"""
        r = self.r
        queue, self.extra_queue = self.extra_queue, []
        for mid, n in queue:
            t = time.monotonic()
            _, kill = self.extras(n)
            verdict = 'SURVIVED flows, KILLED by check' if kill else 'SURVIVED ALL'
            r.write(f'{mid}\t{verdict}\t{(kill[:150] if kill else "")}')
            r.timing(f'{mid}\textra checks {time.monotonic() - t:.1f}\tafter the process')
            print(f'{mid}: {verdict} (the extra checks after the process)', flush=True)

    def base_checks(self):
        """the fake checks unmutated from the checks copy: the BASE CHECKS row; True when they pass"""
        r = self.r
        t = time.monotonic()
        _, code, chk = self.run_checks(None)
        ok = code == 0 and not chk
        why = 'pass' if ok else f'FAIL exit {code} {(chk or [""])[0][:150]}'
        r.write(f'BASE CHECKS\t{" ".join(r.checks)}\t{why}')
        r.timing(f'BASE CHECKS\tchecks\t{time.monotonic() - t:.1f}\tpath one-process')
        r.log(f'BASE CHECKS: {why} ({time.monotonic() - t:.0f} s, the checks copy)')
        return ok

    # ---- the process

    def start(self, plan):
        """the mutants process from the harness copy; the switches its class constructors reached (STATICINIT)"""
        r = self.r
        path = os.path.join(r.schema_dir, 'plan.json')
        with open(path, 'w', encoding='utf-8') as f:
            json.dump(plan, f, indent=1)
        env = {k: v for k, v in os.environ.items() if k != SWITCH_ENV}
        r.proc = r.spawn(['dotnet', r.p(SCHEMA_HARNESS_BIN + '/XI.Verify.QuestGolden.Live.dll'), 'mutants', path,
                          '--db', r.db], env)
        self.plog = open(r.out + '.process.log', 'a', encoding='utf-8')
        reached = None
        deadline = time.monotonic() + STARTUP_TIMEOUT
        while True:
            line = self.line(deadline, 'the mutants process\'s start')
            if line.startswith('STATICINIT'):
                reached = {int(x) for x in line.split()[1:]}
            elif line.startswith(REACH_WARNING):
                # re-review R2: the harness now STOPs on a wide static it cannot see into; a WARNING (a harness of the
                # fix round) is no verdict either
                r.proc.kill()
                raise RunnerError(f'{line} (no verdict: run these mutants without --reach, or review the static)')
            elif line == 'READY':
                break
        if reached is None:
            raise RunnerError('the mutants process printed no STATICINIT line')
        return reached

    def line(self, deadline, what):
        """the process's next line (logged); a STOP line, its end or no line before the deadline stop the runner"""
        r = self.r
        try:
            line = r.proc.readline(deadline - time.monotonic())
        except TimeoutError:
            r.proc.kill()
            raise RunnerError(f'{what}: no line within the timeout: the process was killed, no verdict') from None
        if line is None:
            code = r.proc.exit_code()
            raise RunnerError(f'{what}: the mutants process ended (exit {code}) with no END: a crash, no verdict')
        self.plog.write(line + '\n')
        self.plog.flush()
        if line.startswith('FINGERPRINT-BASE '):
            r.log(line)
            return self.line(deadline, what)
        if line.startswith('STOP '):
            r.proc.exit_code()
            raise RunnerError(f'the mutants process stopped at {what}: {line[5:][:300]}')
        return line

    def canary(self, first, deadline):
        """a canary section (its BEGIN line read): it must pass, its fingerprint follow"""
        t = time.monotonic()
        deadline = max(deadline, t + self.r.replay_timeout)
        end = None
        self.canary_lines = []
        while end is None:
            line = self.line(deadline, 'the canary')
            if line.startswith('CANARY END '):
                end = line
            elif line.startswith(('MUTANT ', 'CANARY BEGIN', 'FINGERPRINT')):
                raise RunnerError(f'a canary with no END: {line[:160]}')
            else:
                self.canary_lines.append(line)
        if not end.endswith(' pass'):
            if self.reach:
                raise CanaryFailed(f'the canary failed: {end[:200]}')
            raise RunnerError(f'the canary failed: {end[:200]}')
        line = self.line(deadline, 'the canary')
        if not line.startswith('FINGERPRINT CANARY '):
            raise RunnerError(f'no fingerprint after the canary: {line[:160]}')
        self.canaries += 1
        self.canary_secs += time.monotonic() - t
        if self.reach:
            # the verdicts since the last canary hold: written now
            for row in self.pending:
                self.r.write(row)
            self.pending, self.window = [], []
            self.keep_pending()
            flows = next((m for m in map(CANARY_FLOWS.match, self.canary_lines) if m), None)
            self.r.timing(f'CANARY\t{first[len("CANARY BEGIN after "):]}\treplay {time.monotonic() - t:.1f}'
                          + (f'\tflows {flows.group(1)}/{flows.group(2)}' if flows else ''))
            return
        self.r.timing(f'CANARY\t{first[len("CANARY BEGIN after "):]}\treplay {time.monotonic() - t:.1f}')

    def reach_of(self, tag, lines, picked):
        """--reach: (the picked flows the block skipped, why it replayed them all or None) from its one REACH line;
        a line that does not fit the selection stops the runner"""
        heads = [l for l in lines if l.startswith('REACH ')]
        if len(heads) != 1:
            raise RunnerError(f'{tag}: {len(heads)} REACH lines in a reach block')
        m = REACH_FULL.match(heads[0])
        if m and m.group(1) == tag:
            return [], m.group(2)
        m = REACH_RAN.match(heads[0])
        if not m or m.group(1) != tag:
            raise RunnerError(f'{tag}: a REACH line it cannot read: {heads[0][:160]}')
        skipped = m.group(4).split(',') if m.group(4) else []
        if (int(m.group(3)) != len(picked) or int(m.group(2)) != len(picked) - len(skipped)
                or len(set(skipped)) != len(skipped) or any(s not in picked for s in skipped)):
            raise RunnerError(f'{tag}: its REACH line does not fit its selection of {len(picked)} flows: {heads[0][:160]}')
        lined = [l for l in lines if (FLOW_PASS.match(l) or l.startswith('FAIL ')) and l[5:].split(':', 1)[0] in skipped]
        if lined:
            raise RunnerError(f'{tag}: a skipped flow has a line: {lined[0][:160]}')
        return skipped, None

    def block(self, tag, n, elements, reach=False):
        """the elements replayed in the process with switch n (0: none), as `replay <them> --fail-fast --no-gate`:
        (exit code as the replay's, its lines); every other outcome stops the runner. reach (--reach, a mutant's
        block): only the flows whose unmutated runs asked its switch (its REACH line says which it skipped)"""
        r = self.r
        r.proc.send(f'RUN {tag} {n} {",".join(elements)}' + (' reach' if reach else ''))
        deadline = time.monotonic() + r.replay_timeout
        begin, end_head = f'MUTANT {tag} BEGIN a={n}', f'MUTANT {tag} END '
        while True:
            line = self.line(deadline, tag)
            if line.startswith('CANARY BEGIN'):
                self.canary(line, deadline)
                deadline = time.monotonic() + r.replay_timeout
                continue
            if n and line.startswith(f'VARIANT-THREW {tag} '):
                why = line[len(f'VARIANT-THREW {tag} '):]
                line = self.line(deadline, tag)
                if not line.startswith(f'FINGERPRINT {tag} '):
                    raise RunnerError(f'{tag}: no FINGERPRINT line after its VARIANT-THREW: {line[:160]}')
                raise VariantThrew(why)
            if line != begin:
                raise RunnerError(f'{tag}: {begin} expected, not {line[:160]}')
            break
        lines, end = [], None
        while end is None:
            line = self.line(deadline, tag)
            if line.startswith(end_head):
                end = line[len(end_head):]
            elif line.startswith(('MUTANT ', 'CANARY ', 'FINGERPRINT ', 'READY', 'STATICINIT')) or line == 'BYE':
                raise RunnerError(f'{tag}: a block with no END: {line[:160]}')
            else:
                lines.append(line)
        line = self.line(deadline, tag)
        if not line.startswith(f'FINGERPRINT {tag} '):
            raise RunnerError(f'{tag}: no FINGERPRINT line after its END: {line[:160]}')
        m = SUMMARY.match(end)
        if not m or not lines or lines[-1] != end:
            raise RunnerError(f'{tag}: its END ({end[:100]}) is no summary line, or not its last line')
        # review M3: as Runner.replay's nonzero exit with no FAIL line
        if m.group(2) != '0' and not any(l.startswith('FAIL') for l in lines):
            raise RunnerError(f'{tag}: {m.group(2)} failed and no FAIL line: {" | ".join(lines[-3:])[:400]}')
        return (0 if m.group(2) == '0' else 1), lines

    def quit(self):
        """QUIT: the last canary, BYE, exit 0"""
        r = self.r
        r.proc.send('QUIT')
        deadline = time.monotonic() + r.replay_timeout
        while True:
            line = self.line(deadline, 'QUIT')
            if line.startswith('CANARY BEGIN'):
                self.canary(line, deadline)
                continue
            if line != 'BYE':
                raise RunnerError(f'QUIT: BYE expected, not {line[:160]}')
            break
        # mutant-speed-3: what the process prints after BYE (its cleanup's CLEANUP-THREW lines, an unhandled
        # exception's stack on the merged stderr) is read into the process log, never dropped
        tail = []
        deadline = time.monotonic() + AFTER_BYE_TIMEOUT
        while time.monotonic() < deadline:
            # fix round (review 6): the deadline caps the drain, also while lines keep coming
            try:
                rest = r.proc.readline(deadline - time.monotonic())
            except TimeoutError:
                break
            if rest is None:
                break
            tail.append(rest)
            self.plog.write(rest + '\n')
        self.plog.flush()
        code = r.proc.exit_code()
        if code is None:
            # fix round (review 4): still running after BYE (it holds the lane's locks): killed, and the run stops
            r.proc.kill()
            r.proc = None
            raise RunnerError('the mutants process still ran 60 s after BYE (killed: it shares the lane); after BYE '
                              f'it printed: {" | ".join(tail[-6:])[:600] or "(nothing)"}')
        r.proc = None
        hidden = [t for t in tail if t.startswith(('CLEANUP-THREW', 'UNHANDLED'))]
        if code != 0 or hidden:
            said = ' | '.join((hidden or tail)[-6:])[:600] or '(nothing after BYE)'
            if self.pending:
                raise RunnerError(f'the mutants process exit {code} after BYE: {said}')
            # mutant-speed-3: every verdict row is written and the last canary passed (a reach plan's QUIT canary,
            # or the rows written as they came): no verdict depends on the exit, so the run goes on to the fallbacks.
            # Fix round (review 4): a cleanup that threw (CLEANUP-THREW, UNHANDLED) says so whatever the exit code: the
            # lane may hold what it left (its world tables, its locks) for the fallbacks and the extra checks
            msg = (f'WARNING the mutants process exit {code} after BYE' +
                   (f', {len(hidden)} cleanup line(s)' if hidden else '') +
                   ', every verdict written and the last canary passed: the run goes on to the fallbacks; after BYE it '
                   f'printed: {said}')
            print(msg, flush=True)
            r.timing(f'EXIT AFTER BYE\t{code}\t{said}')
            self.exit_after_bye = code

    def replay_in(self, tag, n):
        """a Runner.replay stand-in: the elements as a block of the process"""
        return lambda elements: self.block(tag, n, elements)

    # ---- the checks from the checks copy

    def run_checks(self, n):
        """Runner.run_checks from the checks copy, XI_MUTANT=<n> (None: unset): (True, exit code, [FAIL] lines)"""
        r = self.r
        env = {k: v for k, v in os.environ.items() if k != SWITCH_ENV}
        if n:
            env[SWITCH_ENV] = str(n)
        code, text = r.run(['dotnet', r.p(SCHEMA_CHECKS_BIN + '/' + CHECKS_DLL)] + list(r.checks), CHECKS_TIMEOUT, env)
        lines = text.splitlines()
        chk = [l.strip() for l in lines if '[FAIL]' in l]
        result = next((l.strip() for l in lines if CHECKS_RESULT.search(l)), None)
        if result is None:
            raise RunnerError(f'the checks printed no RESULT line (exit {code}): {" | ".join(lines[-3:])[:300]}')
        if code != 0 and not chk:
            raise RunnerError(f'the checks exit {code} with no [FAIL] line: {result[:200]}')
        return True, code, chk

    # ---- the base and the mutants

    def base(self, plan):
        """Runner.base in the process (BASE lines as there), the checks from the checks copy: True when all pass"""
        r = self.r
        scopes, runs = [], []
        for s_, g in plan:
            if s_ not in scopes:
                scopes.append(s_)
            c = r.combined(s_, g)
            if c not in runs:
                runs.append(c)
        items = [('SC' if len(scopes) == 1 else f'SC{i + 1}', s_) for i, s_ in enumerate(scopes)]
        items += [('RUN' if len(runs) == 1 else f'RUN{i + 1}', c) for i, c in enumerate(runs)]
        longest = 0
        for label, sel in items:
            t = time.monotonic()
            code, lines = self.block(f'BASE/{label}', 0, sel)
            took = time.monotonic() - t
            longest = max(longest, took)
            fails = [l for l in lines if l.startswith('FAIL')]
            last = lines[-1][:120] if lines else ''
            r.write(f'BASE {label}\t{len(sel)} keys\t{"FAIL " + fails[0][:150] if fails else "pass"}\t{last}')
            r.timing(f'BASE {label}\treplay\t{took:.1f}\tpath one-process')
            r.log(f'BASE {label}: {"FAIL" if fails else "pass"} ({took:.0f} s, {len(sel)} keys, one process)')
            if fails or code != 0:
                return False
        r.replay_timeout = max(REPLAY_TIMEOUT_MIN, 5 * longest)
        if r.checks is not None and not self.checks_based and not self.base_checks():
            return False
        r.log(f'the base passes in the process; a block over {r.replay_timeout:.0f} s is killed')
        return True

    def every(self):
        """the canary's cadence in mutants"""
        if self.canary_every is not None:
            return self.canary_every
        return REACH_CANARY_EVERY if self.reach else CANARY_EVERY

    def row(self, line):
        """a verdict row: written (--reach: kept until the next canary passes, and in <out>.pending meanwhile)"""
        if self.reach:
            self.pending.append(line)
            self.keep_pending()
        else:
            self.r.write(line)

    def pending_path(self):
        return self.r.out + '.pending'

    def keep_pending(self):
        """--reach (fix round M1): <out>.pending holds the rows waiting for their canary (none: no file), so a run
        killed outside Python's reach (an agent's harness, a power cut) still says which verdicts it lost"""
        path = self.pending_path()
        if self.pending:
            write_atomic(path, ('# not verified: no canary passed after these ran; rerun their ids by id\n'
                                + ''.join(row + '\n' for row in self.pending)).encode('utf-8'))
        elif os.path.exists(path):
            os.remove(path)

    def mutant(self, mid, n, scope, group):
        """Runner.mutant's verdict, its replays blocks of the process and its checks from the checks copy. --reach:
        each block replays only the flows whose unmutated runs asked its switch (the others counted as passed)"""
        r = self.r
        times = {}
        notes = []
        t0, c0 = time.monotonic(), self.canary_secs
        threw = False

        def since(t, c):
            """the seconds since t, a canary run in them aside"""
            return time.monotonic() - t - (self.canary_secs - c)

        def reached(tag, lines, flows, what):
            """--reach: the flows the block skipped (its REACH line), noted for the timing row"""
            if not self.reach:
                return []
            skipped, full = self.reach_of(tag, lines, flows)
            notes.append(f'{what} {len(flows) - len(skipped)}/{len(flows)}' + (f' (whole: {full[:80]})' if full else ''))
            return skipped

        try:
            picked_elements = r.combined(scope, group)
            picked = resolve(r.names, picked_elements)
            scope_flows = resolve(r.names, scope)
            scope_names = set(scope_flows)

            def alone():
                t, c = time.monotonic(), self.canary_secs
                code, lines = self.block(f'{mid}/scope', n, scope, self.reach)
                times['scope'] = times.get('scope', 0) + since(t, c)
                skipped = reached(f'{mid}/scope', lines, scope_flows, 'scope-reach')
                if not any(l.startswith('FAIL') for l in lines):
                    return None
                return r.place(lines, set(scope_flows), scope_flows, skipped=skipped)[1]

            t, c = time.monotonic(), self.canary_secs
            code, lines = self.block(mid, n, picked_elements, self.reach)
            times['replay'] = since(t, c)
            skipped = reached(mid, lines, picked, 'reach')
            if any(l.startswith('FAIL') for l in lines):
                w, line = r.place(lines, scope_names, picked, lambda: alone() is not None, skipped=skipped)
                self.row(f'{mid}\tKILLED\t{w}\t{line[:160]}')
                return f'KILLED {w}'
            if len(scope_flows) < len(picked):
                line = alone()
                if line is not None:
                    self.row(f'{mid}\tKILLED\tscope\t{line[:160]}')
                    return 'KILLED scope'
            if self.reach and len(skipped) == len(picked):
                notes.append('no flow reaches its site')
            if not r.has_checks():
                self.row(f'{mid}\tSURVIVED flows\tno checks')
                return 'SURVIVED flows'
            if mid in self.first:
                # --checks-first: its checks passed before the process; the same build and switch
                self.row(f'{mid}\tSURVIVED ALL\t')
                return 'SURVIVED ALL'
            kill = None
            if r.checks is not None:
                t = time.monotonic()
                _, _, chk = self.run_checks(n)
                times['checks'] = time.monotonic() - t
                kill = chk[0] if chk else None
            if kill is None and r.extra:
                # mutant-speed-3: the extra checks share the lane with the process: they run after it
                self.extra_queue.append((mid, n))
                notes.append('extra checks after the process')
                return 'SURVIVED flows (its extra checks after the process)'
            verdict = 'SURVIVED flows, KILLED by check' if kill else 'SURVIVED ALL'
            self.row(f'{mid}\t{verdict}\t{(kill[:150] if kill else "")}')
            return verdict
        except (VariantThrew, CanaryFailed):
            # a fallback or a redo writes this mutant's timing row (fix round M10: never two)
            threw = True
            raise
        finally:
            if not threw:
                times['total'] = since(t0, c0)
                r.timing(f'{mid}\t' + '\t'.join(f'{k} {v:.1f}' for k, v in times.items()) + '\tpath one-process'
                         + ''.join('\t' + x for x in notes))

    def run(self, sel, groups_of, no_base, schema_only=False):
        """the run (see the module's text): the exit code; RunnerError stops"""
        r = self.r
        ms, bad = [], []
        numbers = {}
        for k, (mid, path, old, new, sc) in enumerate(sel):
            numbers[mid] = k + 1
            with open(r.p(path), 'rb') as f:
                count = f.read().count(old.encode())
            if count != 1:
                bad.append((mid, count))
            else:
                ms.append((mid, path, old, new, k + 1))
        if self.reach and not schema_only and os.path.exists(self.pending_path()):
            raise RunnerError(f'{self.pending_path()}: an earlier --reach run stopped with verdicts no canary verified; '
                              'rerun their ids by id, then delete the file')
        status = self.schema(ms) if ms else {}
        schema = [m for m in sel if status.get(m[0], ('',))[0] == 'schema']
        fallback = [(m, status[m[0]][1]) for m in sel if status.get(m[0], ('',))[0] == 'fallback']
        bad += [(m[0], status[m[0]][1]) for m in sel if status.get(m[0], ('',))[0] == 'bad']
        r.log(f'one process: {len(schema)} of {len(sel)} mutants in the schema, {len(fallback)} fall back, {len(bad)} bad')
        if schema_only:
            return 0
        for mid, count in bad:
            if isinstance(count, int):
                r.write(f'{mid}\tBAD MUTANT: {count} matches')
            else:
                r.write(f'{mid}\tBAD MUTANT: {count}')
            print(f'{mid}: BAD MUTANT', flush=True)
        if r.checks is not None:
            self.build_checks()
        self.build_extra()
        done = 0
        if schema:
            dll, pdb = self.build()
            self.place_bins(dll, pdb)
            if r.checks_first and r.has_checks():
                phase = self.checks_first_phase(schema, numbers, no_base)
                if phase is None:
                    print('the checks\' base fails: no mutant run')
                    return 1
                schema, killed = phase
                done += killed
            elif r.extra and not no_base:
                # mutant-speed-3: the extra checks' base before the process (they share its lane)
                if not r.base_extra(lambda c: r.run_extra(c, env=self.check_env(None), schema=True)):
                    print('an extra check\'s base fails: no mutant run')
                    return 1
        if schema:
            plan_pairs = []
            for m in schema:
                pg = (m[4], groups_of(m[4]))
                if pg not in plan_pairs:
                    plan_pairs.append(pg)
            runs = [r.combined(s_, g) for s_, g in plan_pairs]
            union = []
            for s_, g in plan_pairs:
                for e in list(s_) + list(r.combined(s_, g)):
                    if e not in union:
                        union.append(e)
            plan = {'union': ','.join(union), 'canary': ','.join(runs[0]),
                    'mutants': {m[0]: numbers[m[0]] for m in schema},
                    'variants': [numbers[m[0]] for m in schema if status[m[0]][1] == 'static-variant'],
                    'canary_every': self.every(), 'heap_ceiling_mb': HEAP_CEILING_MB}
            if self.reach:
                plan['reach'] = True
            if self.canary_minutes:
                plan['canary_minutes'] = self.canary_minutes
            try:
                reached = self.start(plan)
                late = [m for m in schema if numbers[m[0]] in reached]
                if late:
                    schema = [m for m in schema if numbers[m[0]] not in reached]
                    fallback += [(m, 'its switch runs while the class constructors or the setup run (STATICINIT)')
                                 for m in late]
                    r.log(f'STATICINIT: {" ".join(m[0] for m in late)} fall back')
                if no_base:
                    print('WARNING --no-base: no base run. A failure the unmutated tree has (a flow, the combined order, a '
                          'check) is then counted as a kill: only for a rerun of a few ids on a tree whose base passed', flush=True)
                    r.write('BASE\tskipped (--no-base)')
                    # the process's first blocks are unmutated: its fingerprints' base, and the switches each
                    # selection reaches unmutated (a passing mutant's block must reach its own as they did)
                    scopes = []
                    for s_, _ in plan_pairs:
                        if s_ not in scopes:
                            scopes.append(s_)
                    for i, sel_ in enumerate(scopes + [c for c in runs if c not in scopes]):
                        self.block(f'WARMUP{i + 1}', 0, sel_)
                elif not self.base(plan_pairs):
                    print('the base fails: no mutant run')
                    r.proc.kill()
                    return 1
                remaining = schema
                try:
                    for i, m in enumerate(schema):
                        remaining = schema[i:]
                        mid, sc = m[0], m[4]
                        try:
                            verdict = self.mutant(mid, numbers[mid], sc, groups_of(sc))
                        except VariantThrew as e:
                            fallback.append((m, f'its static variant throws (VARIANT-THREW {e})'[:300]))
                            r.log(f'VARIANT-THREW {mid}: falls back ({e})')
                            continue
                        done += 1
                        if self.reach:
                            self.window.append(m)
                            print(f'{mid}: {verdict} (written once the next canary passes)', flush=True)
                        else:
                            print(f'{mid}: {verdict}', flush=True)
                    remaining = []
                    self.quit()
                    if self.pending:
                        raise RunnerError('the process ended with no canary after the last verdicts')
                    self.run_queued_extras()
                except CanaryFailed as e:
                    # --reach: the verdicts since the last passing canary are not trusted; they and every mutant not
                    # run yet go through the option 1 loop
                    redo = self.window + [m for m in remaining if m not in self.window]
                    msg = (f'{e}: not written, rerun through the option 1 loop: '
                           f'{" ".join(m[0] for m in self.window) or "(none since the last canary)"}; and the '
                           f'{len(remaining)} mutants not run yet')
                    print(msg, flush=True)
                    r.log(msg)
                    done -= len(self.window)
                    fallback += [(m, CANARY_REDO) for m in redo]
                    redone = {m[0] for m in redo}
                    self.extra_queue = [q for q in self.extra_queue if q[0] not in redone]
                    if self.window:
                        r.timing(f'REDO\t{" ".join(m[0] for m in self.window)}\tthe canary failed: their one-process '
                                 'rows above are void, their option 1 rows follow')
                    self.pending, self.window = [], []
                    self.keep_pending()
                except BaseException as e:
                    if not self.reach:
                        raise
                    # fix round M1/M2: any stop (a RunnerError, Ctrl-C, ...) names what was lost and what never ran
                    lost = ' '.join(m[0] for m in self.window)
                    windowed = {m[0] for m in self.window}
                    unrun = ([m[0] for m in remaining if m not in self.window] + [m[0][0] for m in fallback]
                             + [q[0] for q in self.extra_queue if q[0] not in windowed])
                    if not lost and not unrun:
                        raise
                    msg = ((f'not written (no canary passed since they ran; kept in {self.pending_path()}): {lost}; '
                            if lost else '')
                           + (f'not run: {" ".join(unrun)}; ' if unrun else '')
                           + 'rerun those ids by id')
                    if isinstance(e, RunnerError):
                        raise RunnerError(f'{e}; {msg}') from None
                    print(f'runner stopped ({type(e).__name__}): {msg}', flush=True)
                    raise
            finally:
                if r.proc is not None:
                    r.proc.kill()
                    r.proc = None
                if getattr(self, 'plog', None):
                    self.plog.close()
            r.log(f'one process: {done} mutants, {self.canaries} canaries passed')
        elif done:
            # --checks-first killed every schema mutant: no process ran
            r.log(f'one process: {done} mutants, {self.canaries} canaries passed (no process: every mutant a check kill)')
        if fallback:
            ran = set()
            try:
                if not no_base:
                    plan_pairs = []
                    for m, _ in fallback:
                        pg = (m[4], groups_of(m[4]))
                        if pg not in plan_pairs:
                            plan_pairs.append(pg)
                    if not r.base(plan_pairs, prefix='FALLBACK '):
                        print('the fallbacks\' base fails: no fallback run'
                              + (f'; not run: {" ".join(m[0] for m, _ in fallback)}' if self.reach else ''))
                        return 1
                for (mid, path, old, new, sc), why in fallback:
                    if r.dirty:
                        r.clean(f'before {mid}')
                    verdict = r.mutant(mid, path, old, new, sc, groups_of(sc), note=f'fallback {why}')
                    ran.add(mid)
                    print(f'{mid}: {verdict} (fallback: {why})', flush=True)
            except BaseException as e:
                # re-review R10: a stop in the fallback loop (a failed canary's redo too) names the fallbacks not run
                unrun = [m[0] for m, _ in fallback if m[0] not in ran]
                if not self.reach or not unrun:
                    raise
                msg = f'not run: {" ".join(unrun)}; rerun those ids by id'
                if isinstance(e, RunnerError):
                    raise RunnerError(f'{e}; {msg}') from None
                print(f'runner stopped ({type(e).__name__}): {msg}', flush=True)
                raise
        return 0


MULTI_SCOPE_WARNING = ('WARNING --one-process with more than one scope: a cache filled by one scope base block and '
                       'read only by another scope is not detected by the reach check; equivalence was proven on '
                       'single-scope runs (no such cache exists today; one process per scope would close it)')


def main(wt, out, mutants, scope, group, db, checks=None, argv=(), runner=Runner, extra_checks=None):
    """the lane script's entry (see the module's text). Returns the exit code: 0, or 1 when the base failed or the
    runner stopped (RunnerError)"""
    argv = list(argv)
    valued = {}
    for name, kind in (('--canary-every', int), ('--canary-minutes', float)):
        while name in argv:
            i = argv.index(name)
            try:
                valued[name] = kind(argv[i + 1])
                if valued[name] < 0:
                    raise ValueError
            except (IndexError, ValueError):
                print(f'{name} takes a number of 0 or more')
                return 1
            del argv[i:i + 2]
    flags = ('--base', 'BASE', '--no-base', '--one-process', '--schema-only', '--reach', '--checks-first')
    args = [a for a in argv if a not in flags]
    no_base = '--no-base' in argv
    one, schema_only = '--one-process' in argv, '--schema-only' in argv
    reach = '--reach' in argv
    if no_base and ('--base' in argv or 'BASE' in argv):
        print('--base and --no-base: one or the other')
        return 1
    if (reach or valued) and not one:
        print('--reach, --canary-every and --canary-minutes go with --one-process')
        return 1
    if reach and valued.get('--canary-every') == 0 and not valued.get('--canary-minutes'):
        # fix round M3: every verdict would wait for the end, and a stop at hour 5 would lose them all
        print('--reach --canary-every 0 needs --canary-minutes T (else every verdict waits for the last canary)')
        return 1
    ms = [m if len(m) == 5 else (*m, scope) for m in mutants]
    groups_of = group if callable(group) else (lambda s: group)
    ids = [m[0] for m in ms] if 'ALLIDS' in args else args
    unknown = [i for i in ids if i not in {m[0] for m in ms}]
    if unknown:
        print(f'unknown mutant ids: {" ".join(unknown)}')
        return 1
    sel = [m for m in ms if m[0] in ids]
    if not sel and no_base:
        print('--no-base and no mutant ids: nothing to run')
        return 1
    try:
        extra_specs(extra_checks)
    except ValueError as e:
        print(f'extra_checks: {e}')
        return 1
    checks_first = '--checks-first' in argv
    if checks_first and checks is None and not extra_checks:
        print('--checks-first and no checks: nothing to run first')
        return 1
    r = runner(wt, out, db, checks, extra=extra_checks, checks_first=checks_first)
    if one and not reach and len({(tuple(m[4]), tuple(groups_of(m[4]))) for m in sel}) > 1:
        # re-review R5: not with --reach, whose per-flow records detect the cache (the module's text)
        print(MULTI_SCOPE_WARNING)
    if one or schema_only:
        return one_process(r, sel or ms if schema_only else sel, ms, groups_of, no_base, schema_only,
                           dict(reach=reach, canary_every=valued.get('--canary-every'),
                                canary_minutes=valued.get('--canary-minutes', 0)))
    try:
        r.check_marker()
        r.build_first()
        if no_base:
            print('WARNING --no-base: no base run. A failure the unmutated tree has (a flow, the combined order, a '
                  'check) is then counted as a kill: only for a rerun of a few ids on a tree whose base passed', flush=True)
            r.write('BASE\tskipped (--no-base)')
        else:
            plan = []
            for m in (sel or ms):
                pg = (m[4], groups_of(m[4]))
                if pg not in plan:
                    plan.append(pg)
            if not r.base(plan):
                print('the base fails: no mutant run')
                return 1
        stop = None
        try:
            for mid, path, old, new, sc in sel:
                if r.dirty:
                    r.clean(f'before {mid}')
                verdict = r.mutant(mid, path, old, new, sc, groups_of(sc))
                print(f'{mid}: {verdict}', flush=True)
        except BaseException as e:
            stop = e
        if sel:
            try:
                r.build_last()
            except RunnerError:
                if stop is not None:
                    print(f'runner stopped: {stop}')
                raise
        if stop is not None:
            raise stop
    except RunnerError as e:
        print(f'runner stopped: {e}')
        return 1
    return 0


def one_process(r, sel, ms, groups_of, no_base, schema_only, opts=None):
    """main()'s --one-process and --schema-only (see the module's text); opts: OneProcess's reach and canary
    cadence"""
    if not sel and not schema_only:
        # the base alone (no ids) is option 1's: the one-process base needs the schema of the mutants it guards
        print('--one-process and no mutant ids: nothing to run (the base alone: without --one-process)')
        return 1
    try:
        r.check_marker()
        r.build_first()
        stop = None
        try:
            code = OneProcess(r, **(opts or {})).run(sel, groups_of, no_base, schema_only)
        except BaseException as e:
            stop, code = e, 1
        if sel and not schema_only:
            try:
                r.build_last()
            except RunnerError:
                if stop is not None:
                    print(f'runner stopped: {stop}')
                raise
        if stop is not None:
            raise stop
        return code
    except RunnerError as e:
        print(f'runner stopped: {e}')
        return 1


# ---- the self-test --------------------------------------------------------------------------------------------------

def selftest(tmp_root=None):
    """the selector, the kill's place on made-up outputs, and the whole loop on a made-up worktree with a fake dotnet
    (FakeRunner): the build paths and the bin checks (C1), the stops (I1, M4, timeouts), the base (I2), the scope alone
    (M2), the restore and the marker (M6). No build, no database"""
    bad = []

    def check(what, want, got):
        if want != got:
            bad.append(f'{what}: want {want!r}, got {got!r}')

    def raises(what, fn, text=''):
        try:
            fn()
            bad.append(f'{what}: no RunnerError')
        except RunnerError as e:
            if text not in str(e):
                bad.append(f'{what}: RunnerError without {text!r}: {e}')

    names = ['a#x', 'a', 'b#1', 'b#2', 'c']
    r = Runner.__new__(Runner)
    r.names = names
    check('resolve: a key in name order, flow: one, each once', ['b#1', 'b#2', 'a#x', 'c'],
          resolve(names, ['b', 'flow:a#x', 'flow:b#2', 'c']))
    raises('resolve: an unknown element', lambda: resolve(names, ['zz']), 'no flow of that name')
    check('combined: the scope first, then the group\'s others in its order', ['flow:c', 'a', 'b'],
          r.combined(['flow:c', 'a'], ['a', 'b', 'flow:c']))

    picked, scope = ['a#x', 'a', 'b#1', 'b#2'], {'a#x', 'a'}
    asked = []

    def place(lines, alone=False):
        def scope_fails():
            asked.append(alone)
            return alone
        return r.place(lines, scope, picked, scope_fails)[0]

    ok_all = [f'PASS {n}: 1 steps as recorded (lua)' for n in picked]
    summary = '4 passed, 1 failed (9 s)'
    check('a scope flow stopped the run', 'scope', place(
        ['PASS a#x: 3 steps as recorded (lua)', 'FAIL a: x', 'fail-fast: stopped at a, the first failure; ran 2 of 4']))
    check('a group flow stopped the run', 'group', place(
        ['PASS a#x: 3 steps as recorded (lua)', 'PASS a: 2 steps as recorded (lua)', 'FAIL b#1: ',
         '    step 3: differs', 'fail-fast: stopped at b#1, the first failure; ran 3 of 4']))
    check('an exception in a group flow\'s replay (the first flow with no line)', 'group', place(
        ['PASS a#x: 3 steps as recorded (lua)', 'PASS a: 2 steps as recorded (lua)',
         'FAIL exception: System.InvalidOperationException: boom', '   at Program.RunFlowBody(Flow f)',
         '   at Program.Replay(Flow f, Int32 index, PacketStore store) in Program.cs:line 2116', summary]))
    check('an exception in the first flow\'s replay', 'scope', place(
        ['FAIL exception: System.Exception: boom', '   at Program.Replay(Flow f, Int32 index, PacketStore store)']))
    asked.clear()
    check('a coverage line, the scope alone fails too: scope', 'scope',
          place(ok_all + ['FAIL coverage a: 1/X/onTrigger reached by no trace'], alone=True))
    check('a coverage line, the scope alone passes: group (a group flow caused it)', 'group',
          place(ok_all + ['FAIL coverage a: waiver 1/X/onTrigger is reached by b#1'], alone=False))
    check('a coverage line asks the scope alone (each time)', [True, False], asked)
    check('a group flow\'s waiver line (FAIL <file>.flow:<n>: unknown handler) is the group\'s', 'group',
          place(ok_all + ['FAIL b#2.flow:7: unknown handler 1/X/onTrigger']))
    check('a scope flow\'s waiver line is the scope\'s', 'scope',
          place(ok_all + ['FAIL a#x.flow:4: unknown handler 1/X/onTrigger']))
    check('a coverage line of a run of the scope alone: scope, nothing asked', ('scope', 'FAIL coverage a: x'),
          r.place(['PASS a#x: 1 steps as recorded (lua)', 'PASS a: 1 steps as recorded (lua)', 'FAIL coverage a: x'],
                  scope, ['a#x', 'a']))
    for what, lines, text in [
        ('a lane lock conflict', ['FAIL char 5001 is in use by another QuestGolden run on xidb_lane7 (golden-x-5001)',
                                  '0 passed, 1 failed (1 s)'], 'no picked flow'),
        ('the party cleanup check (--no-gate)', ['FAIL gate: Cleanup drops a led party\'s rows of another char: x',
                                                 'fail-fast: stopped at the party cleanup check (--no-gate), the first '
                                                 'failure; ran 0 of 4 flows'], 'before any flow'),
        ('the startup gate', ['FAIL gate: x', 'fail-fast: stopped at the startup gate, the first failure; ran 0 of 4'],
         'before any flow'),
        ('the item stacks', ['FAIL item stacks: a.flow:3: [item 2012] x'], 'no picked flow'),
        ('a parse', ['FAIL parse: a.flow:3: x'], 'no picked flow'),
        ('an unknown line after a flow\'s', ok_all[:1] + ['FAIL something new: x'], 'no picked flow'),
        ('an exception outside a flow', ['FAIL exception: System.Exception: x', '   at Program.Setup(MySqlDatabase db)'],
         'outside any flow'),
        ('a database exception in a flow', ok_all[:2] + ['FAIL exception: MySqlConnector.MySqlException (0x80004005): '
                                                         'Connect Timeout expired', '   at Program.Replay(Flow f)'],
         'database exception'),
        ('a missing trace', ['FAIL a#x: no trace; record it'], 'missing or stale'),
        ('a stale trace', ['FAIL a#x: a#x: the flow changed since it was recorded; record it again'], 'missing or stale'),
        # N1/N2: a run problem the Harness logs on a flow's indented continuation lines (not in the FAIL line's own
        # text) is the tree's or transient, never a mutant's doing, so it is no kill
        ('a lost quest/mission row write on a flow\'s continuation lines (N1)',
         ['FAIL a#x: ', '    quest rows: progress: char 996161: a mission row write failed: deadlock',
          '0 passed, 1 failed (1 s)'], 'a problem of the run'),
        ('a lost effect row write on a flow\'s continuation lines (N1)',
         ['FAIL a#x: ', '    effect rows: persist: char 996161: rolled back on every attempt',
          '0 passed, 1 failed (1 s)'], 'a problem of the run'),
        ('a world that differs from the recording on a flow\'s continuation lines (N2)',
         ['FAIL a#x: ', '    the world differs from the recording (chars: recorded abc123, now def456): record it again',
          '0 passed, 1 failed (1 s)'], 'a problem of the run'),
        ('a coverage line while a flow had no line', ok_all[:3] + ['FAIL coverage a: x'], 'had no line'),
        ('the fail-fast flow is not the first FAIL line\'s', ['FAIL coverage a: x', 'fail-fast: stopped at a, the first '
                                                             'failure;'], 'first FAIL line'),
    ]:
        raises(f'place: {what} stops the runner', lambda lines=lines: place(lines), text)

    root = tempfile.mkdtemp(prefix='golden_mutants_selftest_', dir=tmp_root)
    try:
        selftest_loop(root, check, raises)
    finally:
        shutil.rmtree(root, ignore_errors=True)
    for b in bad:
        print('FAIL ' + b)
    print(f'golden_mutants selftest: {"ok" if not bad else f"{len(bad)} failed"}')
    return 1 if bad else 0


class FakeRunner(Runner):
    """Runner on a made-up worktree whose dotnet is execute(): a whole build compiles XI.Quests (B.cs) and
    XI.QuestContent (Q.cs, against XI.Quests' last output) and copies them into the harness bin; the QuestContent
    build alone compiles against XI.Quests' LAST output, stale or not, as --no-dependencies does. A replay's flows
    fail by the markers in the source and the bin (a mutated XI.Quests.dll in the bin fails b#1); the checks by
    markers in Q.cs"""
    log_lines = []

    def __init__(self, *a, **k):
        super().__init__(*a, **k, log=self.log_lines.append)
        self.seen = []          # (selection, XI.Quests.dll in the bin, Q.cs) of each replay
        self.quests_out = None  # XI.Quests' last build output
        self.check_builds = 0
        self.schema_runs, self.spawned, self.schema_checks, self.canaries_run = 0, [], [], 0
        self.plans = []         # the mutants processes' plans
        self.extra_runs = []    # mutant-speed-3: (the extra check's mode, XI_MUTANT) of each extra check run

    def src(self, rel):
        with open(self.p(rel), encoding='utf-8') as f:
            return f.read()

    def put(self, rel, data):
        os.makedirs(os.path.dirname(self.p(rel)), exist_ok=True)
        with open(self.p(rel), 'w', encoding='utf-8') as f:
            f.write(data)

    def compile_qc(self):
        q = self.src('src/XI.QuestContent/Q.cs')
        if 'BROKEN' in q:
            return 1, 'Q.cs(1,1): error CS1002: ; expected\nQ.cs(2,1): error CS1513: } expected'
        self.put(QC_BIN + '/XI.QuestContent.dll', 'qc ' + q + ' against ' + self.quests_out)
        self.put(QC_BIN + '/XI.QuestContent.pdb', 'pdb ' + q)
        self.put(QC_REF, 'ref ' + ''.join(l for l in q.splitlines() if l.startswith('public')))
        self.put(QC_INFO, '[assembly: System.Reflection.AssemblyInformationalVersionAttribute("1.0.0+fake")]')
        return 0, ''

    def execute(self, cmd, timeout, env=None):
        q = self.src('src/XI.QuestContent/Q.cs')
        if cmd[:3] == ['dotnet', 'build', HARNESS]:
            self.quests_out = 'quests ' + self.src('src/XI.Quests/B.cs')
            code, text = self.compile_qc()
            if code:
                return code, text
            for f in QC_FILES:
                shutil.copy2(self.p(QC_BIN + '/' + f), self.p(HARNESS_BIN + '/' + f))
            self.put(HARNESS_BIN + '/XI.Quests.dll', self.quests_out)
            self.put(HARNESS_BIN + '/XI.Verify.QuestGolden.Live.dll', 'harness against ' + self.src(QC_REF))
            self.put(HARNESS_BIN + '/runtimes/win-x64/native/x.dll', 'native')
            return 0, 'Build succeeded.'
        if cmd[:3] == ['dotnet', 'build', QC]:
            return self.compile_qc()
        if cmd[:3] == ['dotnet', 'build', CHECKS]:
            self.check_builds += 1
            self.put(CHECKS_BIN + '/XI.Verify.Quests.dll', 'checks')
            shutil.copy2(self.p(HARNESS_BIN + '/XI.QuestContent.dll'), self.p(CHECKS_BIN + '/XI.QuestContent.dll'))
            return 0, ''
        if cmd[:len(CHECKS_RUN)] == CHECKS_RUN:
            if 'CHECKCRASH' in q:
                return 134, 'Unhandled exception. System.Exception: x'
            if 'NOMATCH' in q:
                return 1, 'RESULT: 0 passed, 0 failed  [filtered by --only "zz": 0 checks ran; no check matched]'
            if 'CHECKFAIL' in q or 'CHECKFAIL' in self.src('src/XI.Quests/B.cs'):
                return 1, '  [FAIL] c3 C3b: a check\nRESULT: 4 passed, 1 failed'
            return 0, 'RESULT: 5 passed, 0 failed'
        if cmd[2] == 'replay':
            if 'HANG' in q:
                raise subprocess.TimeoutExpired(cmd, timeout)
            quests = open(self.p(HARNESS_BIN + '/XI.Quests.dll'), encoding='utf-8').read()
            self.seen.append((cmd[3], quests, q))
            return self.fake_replay(cmd[3].split(','), q, quests)
        if len(cmd) > 2 and cmd[2] == 'schema':
            return self.fake_schema(cmd[3], cmd[5])
        if cmd[:3] == ['dotnet', 'msbuild', QC]:
            return 0, json.dumps({'Items': {'Compile': [{'Identity': 'Q.cs', 'FullPath': self.p('src/XI.QuestContent/Q.cs')}]}})
        if cmd[:2] == ['dotnet', 'build'] and cmd[2].endswith('XI.QuestContent.csproj') and self.schema_dir in cmd[2]:
            return self.fake_schema_build(cmd[2])
        if (len(cmd) > 2 and cmd[1] in (self.p(HARNESS_BIN + '/XI.Verify.QuestGolden.Live.dll'),
                                        self.p(SCHEMA_HARNESS_BIN + '/XI.Verify.QuestGolden.Live.dll'))
                and cmd[2] in ('--selftest', 'startup')):
            # mutant-speed-3: an extra golden check; the source it sees: the bin's (option 1) or the schema copy's
            # with XI_MUTANT
            if cmd[-2:] != ['--db', 'xidb_lane7']:
                raise AssertionError(f'an extra golden check without --db <lane> last: {cmd}')
            if SCHEMA_HARNESS_BIN in cmd[1]:
                n = (env or {}).get(SWITCH_ENV)
                seen = self.schema_patched(SCHEMA_HARNESS_BIN, int(n) if n else 0)
            else:
                seen = open(self.p(HARNESS_BIN + '/XI.QuestContent.dll'), encoding='utf-8').read()
            self.extra_runs.append((cmd[2], (env or {}).get(SWITCH_ENV)))
            if 'XNOSUM' in seen:
                return 1, 'Unhandled exception. System.Exception: x'
            if 'XFAIL' in seen:
                return 1, 'PASS   one\nFAIL   a premise: x  expected=[1] actual=[2]\n1 passed, 1 failed'
            return 0, 'PASS   one\n2 passed, 0 failed'
        if cmd[:2] == ['dotnet', self.p(SCHEMA_CHECKS_BIN + '/' + CHECKS_DLL)]:
            n = (env or {}).get(SWITCH_ENV)
            patched = self.schema_patched(SCHEMA_CHECKS_BIN, int(n)) if n else self.schema_patched(SCHEMA_CHECKS_BIN, 0)
            self.schema_checks.append(n)
            if 'CHECKFAIL' in patched:
                return 1, '  [FAIL] c3 C3b: a check\nRESULT: 4 passed, 1 failed'
            return 0, 'RESULT: 5 passed, 0 failed'
        raise AssertionError(f'fake dotnet: {cmd}')

    def fake_replay(self, elements, q, quests, skip=()):
        """a replay of the elements on the source q and the bin's XI.Quests quests: (exit code, its output). skip
        (the mutants mode's reach block): flows not replayed, the coverage gate as if they ran (their records')"""
        flows = resolve(self.names, elements)
        if 'LOCK' in q:
            return 1, 'FAIL char 5001 is in use by another QuestGolden run on xidb_lane7\n0 passed, 1 failed (0 s)'
        if 'PARTY' in q:
            return 1, ('SKIP the startup gate (--no-gate)\nFAIL gate: Cleanup drops a led party\'s rows: x\n'
                       'fail-fast: stopped at the party cleanup check (--no-gate), the first failure; ran 0 of '
                       f'{len(flows)} flows\n0 passed, 1 failed (1 s)')
        out = ['lane xidb_lane7']
        for n in flows:
            if n in skip:
                continue
            if (n == 'b#1' and ('y=1' not in quests or 'KILL_B1' in q)) or (n == 'a' and 'KILL_A' in q):
                out += [f'FAIL {n}: ', '    step 2: differs',
                        f'fail-fast: stopped at {n}, the first failure; ran 1 of {len(flows)} flows',
                        f'0 passed, 1 failed (1 s)']
                return 1, '\n'.join(out)
            out.append(f'PASS {n}: 3 steps as recorded (lua)')
        if 'COV_MASK' in q and not any(n.startswith('b') for n in flows):
            out.append('FAIL coverage a: 1/X/onTrigger reached by no trace')
        if 'COV_GROUP' in q and any(n.startswith('b') for n in flows):
            out.append('FAIL coverage a: waiver 1/X/onTrigger is reached by b#1')
        fails = sum(l.startswith('FAIL') for l in out)
        out.append(f'{len(flows) - len(skip)} passed, {fails} failed (2 s)')
        return (1 if fails else 0), '\n'.join(out)

    # the schema mode: a mutant whose new text says FALLBACK falls back; the schema file is the source and each
    # schema mutant's (old, new), which the fake build carries into its dll and the fake process reads back
    def fake_schema(self, path, out_dir):
        with open(path, encoding='utf-8') as f:
            ms = json.load(f)['mutants']
        os.makedirs(os.path.join(out_dir, 'gen'), exist_ok=True)
        gen = os.path.join(out_dir, 'gen', 'Q.cs')
        keep = {m['n']: (m['old'], m['new']) for m in ms if 'FALLBACK' not in m['new']}
        with open(gen, 'w', encoding='utf-8') as f:
            json.dump({'orig': self.src('src/XI.QuestContent/Q.cs'), 'muts': keep}, f)
        doc = {'mutants': [{'id': m['id'], 'n': m['n'], 'path': m['path'],
                            'status': 'fallback' if 'FALLBACK' in m['new'] else 'schema',
                            'kind': None if 'FALLBACK' in m['new'] else
                            'static-variant' if 'VARIANT' in m['new'] else 'expression',
                            'reason': 'fake fallback' if 'FALLBACK' in m['new'] else None, 'climbs': 0} for m in ms],
               'files': [{'path': 'src/XI.QuestContent/Q.cs', 'gen': gen}] if keep else []}
        with open(os.path.join(out_dir, 'schema.json'), 'w', encoding='utf-8') as f:
            json.dump(doc, f)
        self.schema_runs += 1
        return 0, f'schema: {len(keep)} of {len(ms)} mutants in a schema'

    def fake_schema_build(self, csproj):
        text = open(csproj, encoding='utf-8').read()
        gen = re.search(r'<Compile Include="([^"]+)"', text).group(1)
        body = open(gen, encoding='utf-8').read()
        build = os.path.dirname(csproj)
        orig = json.loads(body)['orig']
        public = ''.join(l for l in orig.splitlines() if l.startswith('public'))
        self.put(os.path.relpath(os.path.join(build, 'obj/Release/net10.0/ref/XI.QuestContent.dll'), self.wt),
                 'ref ' + public + (' changed' if 'REFDIFF' in body else ''))
        self.put(os.path.relpath(os.path.join(build, 'bin/Release/net10.0/XI.QuestContent.dll'), self.wt), 'qc-schema ' + body)
        self.put(os.path.relpath(os.path.join(build, 'bin/Release/net10.0/XI.QuestContent.pdb'), self.wt), 'pdb')
        return 0, 'Build succeeded.'

    def schema_patched(self, bin_dir, n):
        """the source as mutant n patches it, read from the schema dll in bin_dir (0: the source)"""
        doc = json.loads(open(self.p(bin_dir + '/XI.QuestContent.dll'), encoding='utf-8').read()[len('qc-schema '):])
        if not n:
            return doc['orig']
        old, new = doc['muts'][str(n)]
        return doc['orig'].replace(old, new)

    def spawn(self, cmd, env):
        if SWITCH_ENV in env:
            raise AssertionError('the mutants process gets no XI_MUTANT')
        self.spawned.append(cmd)
        return FakeMutantProcess(self, cmd)


class FakeMutantProcess:
    """the mutants mode on the fake worktree: a block replays as fake_replay on the source as the switched mutant
    patches it (read from the schema copy's dll); markers in a mutant's new text: CRASH (gone after BEGIN), HANG (no
    line after BEGIN), NOEND (BYE inside the block), FPSTOP (a STOP after its fingerprint), CANARYFAIL (the canary after
    it fails), STATICINIT (reported at the start), VARIANT (a static variant: the plan must say so), VARIANTTHREW (its
    variant throws: VARIANT-THREW, no block), NOFAILLINE (a failure counted with no FAIL line)"""

    def __init__(self, r, cmd):
        import collections
        self.r, self.out, self.ended, self.code, self.since, self.count, self.last = r, collections.deque(), False, None, [], 0, 0
        with open(cmd[3], encoding='utf-8') as f:
            self.plan = json.load(f)
        r.plans.append(self.plan)
        self.reach, self.since_flows = self.plan.get('reach', False), []
        self.quests = open(r.p(SCHEMA_HARNESS_BIN + '/XI.Quests.dll'), encoding='utf-8').read()
        doc = json.loads(open(r.p(SCHEMA_HARNESS_BIN + '/XI.QuestContent.dll'), encoding='utf-8').read()[len('qc-schema '):])
        reached = sorted(int(n) for n, (_, new) in doc['muts'].items() if 'STATICINIT' in new)
        self.variants = sorted(int(n) for n, (_, new) in doc['muts'].items() if 'VARIANT' in new)
        self.bye_exit = any('BYEEXIT' in new for _, new in doc['muts'].values())
        self.bye_crash = any('BYEDIE' in new for _, new in doc['muts'].values())
        self.bye_hang = any('BYESTALL' in new for _, new in doc['muts'].values())
        self.out.extend(['lane xidb_lane7', 'STATICINIT' + ''.join(f' {n}' for n in reached)])
        # fix round I1: the reach plan's startup walk (the tree's XI.Quests text holds the marker)
        if self.reach and 'TRIPWIRE' in self.quests:
            self.out.append('STOP reach tripwire: 1 XI.QuestContent static(s) hold state the fingerprint hashes by its '
                            'type only, so a skipped flow could read what a mutant left there unseen: Q.Cache (System.Lazy)')
            self.end(2)
            return
        if self.reach and 'REACHWARN' in self.quests:
            # re-review R2: a wide static not reviewed stops too
            self.out.append('STOP reach tripwire: 1 static(s) outside XI.QuestContent hold state the fingerprint hashes '
                            'by its type only, so a mutant that writes there through the API it calls could reach a '
                            'skipped flow unseen: XI.Zone.Z.Memo (System.Random)')
            self.end(2)
            return
        if self.reach and 'OLDWARN' in self.quests:
            # a harness of the fix round: the WARNING it printed instead
            self.out.append('WARNING reach: 1 static(s) outside XI.QuestContent hold state the fingerprint hashes by its '
                            'type only: XI.Zone.Z.Memo (System.Random)')
        if sorted(self.plan['variants']) != self.variants:
            self.out.append(f'STOP the schema\'s static variants ({self.variants}) are not the plan\'s')
            self.end(2)
            return
        self.out.append('READY')

    def end(self, code):
        self.ended, self.code = True, code

    def run(self, n, sel, skip=()):
        patched = self.r.schema_patched(SCHEMA_HARNESS_BIN, n)
        # the selection (a reach block's: the flows it replays)
        self.r.seen.append((','.join(f for f in resolve(self.r.names, sel.split(',')) if f not in skip) if skip else sel,
                            self.quests, patched))
        _, text = self.r.fake_replay(sel.split(','), patched, self.quests, skip)
        return patched, text.splitlines()

    def canary(self, fail):
        self.out.append(f'CANARY BEGIN after {",".join(self.since)}')
        if self.reach:
            # the flows the mutants' blocks replayed since the last canary
            flows = [f for f in resolve(self.r.names, self.plan['union'].split(',')) if f in self.since_flows]
            self.out.append(f'CANARY FLOWS {len(flows)} of {len(self.r.names)}: the flows the mutants blocks replayed')
            self.since_flows = []
            lines = (self.run(0, ','.join('flow:' + f for f in flows))[1] if flows else ['0 passed, 0 failed (0 s)'])
            self.out.extend(lines)
            self.out.append(f'CANARY END {lines[-1]} {"FAIL" if fail else "pass"}')
            if fail:
                self.out.append(f'STOP the canary failed: rerun {",".join(self.since)} with option 1')
                return self.end(2)
            self.out.append('FINGERPRINT CANARY static=1 db=1 rows=0 heap=1 ws=1 (1 ms)')
            self.since = []
            self.r.canaries_run += 1
            return
        _, lines = self.run(0, self.plan['canary'])
        self.out.extend(lines)
        self.out.append(f'CANARY END {lines[-1]} {"FAIL" if fail else "pass"}')
        if fail:
            self.out.append(f'STOP the canary failed: rerun {",".join(self.since)} with option 1')
            return self.end(2)
        self.out.append('FINGERPRINT CANARY static=1 db=1 rows=0 heap=1 ws=1 (1 ms)')
        self.since = []
        self.r.canaries_run += 1

    def send(self, line):
        if self.ended:
            return
        if line == 'QUIT':
            if self.since:
                self.canary(False)
            if not self.ended:
                self.out.append('BYE')
                if self.bye_exit:
                    # mutant-speed-3 fix round: a cleanup step that threw, guarded (exit 0), as the harness does now
                    self.out.append('CLEANUP-THREW the snapshot: System.InvalidOperationException: x')
                    return self.end(0)
                if self.bye_crash:
                    # the exit 0xE0434352 after BYE, nothing said
                    return self.end(3762504530)
                if self.bye_hang:
                    # still running after BYE: no line, no exit
                    return
                self.end(0)
            return
        _, tag, n, sel = line.split(' ', 3)
        n = int(n)
        reach = sel.endswith(' reach')
        sel = sel[:-len(' reach')] if reach else sel
        if reach != bool(self.reach and n):
            self.out.append(f'STOP {tag}: a reach block where the plan says otherwise')
            return self.end(2)
        # the canary before a new mutant's first block once every canary_every mutants ran (the mutants mode's rule)
        if n and n != self.last:
            if self.count and self.plan['canary_every'] and self.count % self.plan['canary_every'] == 0 and self.since:
                self.canary(False)
            self.count += 1
            self.last = n
        if n and 'VARIANTTHREW' in self.r.schema_patched(SCHEMA_HARNESS_BIN, n):
            self.out.extend([f'VARIANT-THREW {tag} Q.F: InvalidOperationException: x',
                             f'FINGERPRINT {tag} static=1 db=1 rows=0 heap=1 ws=1 (1 ms)'])
            self.since.append(tag)
            return
        self.out.append(f'MUTANT {tag} BEGIN a={n}')
        skip, flows = [], resolve(self.r.names, sel.split(','))
        if reach:
            # the mutant's REACH=<flow>|<flow> marker: the flows whose unmutated runs ask its switch (none: every flow);
            # UNSOUND: its selection is replayed whole; BADREACH: a REACH line that skips the first flow, which it
            # replays all the same; REACHBOGUS: a REACH line that skips a flow the selection does not have
            text = self.r.schema_patched(SCHEMA_HARNESS_BIN, n)
            m = re.search(r'REACH=(\S*)', text)
            if 'UNSOUND' in text:
                self.out.append(f'REACH {tag} full: {flows[0]} changed the fingerprinted state (state carried between flows)')
            elif 'BADREACH' in text:
                self.out.append(f'REACH {tag} ran {len(flows) - 1} of {len(flows)} flows; skipped: {flows[0]}')
            elif 'REACHBOGUS' in text:
                self.out.append(f'REACH {tag} ran {len(flows)} of {len(flows) + 1} flows; skipped: zz')
            else:
                skip = [f for f in flows if m and f not in m.group(1).split('|')]
                self.out.append(f'REACH {tag} ran {len(flows) - len(skip)} of {len(flows)} flows; skipped'
                                + (': ' + ','.join(skip) if skip else ' none'))
        elif self.reach:
            self.out.append(f'REACH {tag} base: {len(flows)} flows, reducible')
        if n:
            self.since_flows += [f for f in flows if f not in skip]
        patched, lines = self.run(n, sel, skip)
        if 'NOFAILLINE' in patched:
            lines = [l for l in lines if not l.startswith('FAIL')][:-1] + ['0 passed, 1 failed (1 s)']
        if 'CRASH' in patched:
            return self.end(134)
        if 'INTERRUPT' in patched:
            raise KeyboardInterrupt
        if 'HANG' in patched:
            self.hung = True
            return
        self.out.extend(lines)
        if 'NOEND' in patched:
            self.out.append('BYE')
            return self.end(0)
        self.out.extend([f'MUTANT {tag} END {lines[-1]}', f'FINGERPRINT {tag} static=1 db=1 rows=0 heap=1 ws=1 (1 ms)'])
        if tag == 'BASE/RUN':
            # a static the base made lazily: the new base, said, no stop
            self.out.append(f'FINGERPRINT-BASE {tag} (unmutated) changed the static fingerprint: Q.Lazy: the new base')
        if 'FPSTOP' in patched:
            self.out.append(f'STOP {tag} changed the static fingerprint: Q.Table')
            return self.end(2)
        if n:
            self.since.append(tag)
            if 'CANARYFAIL' in patched:
                self.canary(True)

    def readline(self, timeout):
        if self.out:
            return self.out.popleft()
        if self.ended:
            return None
        raise TimeoutError

    def exit_code(self, wait=60):
        return self.code

    def kill(self):
        if not self.ended:
            self.end(-9)


def selftest_loop(root, check, raises):
    """the whole loop on made-up worktrees under root"""
    n = [0]

    def tree(qc='public A\nx=1\n', quests='y=1\n'):
        n[0] += 1
        wt = os.path.join(root, f'wt{n[0]}')
        for f in ['a#x', 'a', 'b#1', 'b#2', 'c']:
            os.makedirs(os.path.join(wt, 'tests/golden/flows'), exist_ok=True)
            open(os.path.join(wt, 'tests/golden/flows', f + '.flow'), 'w').close()
        for rel, data in [('src/XI.QuestContent/Q.cs', qc), ('src/XI.Quests/B.cs', quests)]:
            os.makedirs(os.path.dirname(os.path.join(wt, rel)), exist_ok=True)
            with open(os.path.join(wt, rel), 'w', encoding='utf-8', newline='') as f:
                f.write(data)
        os.makedirs(os.path.join(wt, HARNESS_BIN), exist_ok=True)
        return wt, os.path.join(root, f'out{n[0]}.tsv')

    def tsv(out):
        if not os.path.exists(out):
            return []
        with open(out, encoding='utf-8') as f:
            return [l.rstrip('\n') for l in f]

    made = {}

    def go(mutants, argv, wt, out, sc=('a',), grp=('a', 'b'), extra=None, checks=('--only', 'c3')):
        import builtins
        printed, orig_print = [], builtins.print

        class R(FakeRunner):
            def __init__(self, *a, **k):
                super().__init__(*a, **k)
                made['r'] = self
        builtins.print = lambda *a, **k: printed.append(' '.join(str(x) for x in a))
        try:
            code = main(wt, out, mutants, scope=list(sc), group=list(grp), db='xidb_lane7',
                        checks=list(checks) if checks is not None else None, argv=argv, runner=R, extra_checks=extra)
        finally:
            builtins.print = orig_print
        return code, printed, made['r']

    QC_PATH, QUESTS_PATH = 'src/XI.QuestContent/Q.cs', 'src/XI.Quests/B.cs'
    clean_quests = 'quests y=1\n'

    # C1: a mutant outside XI.QuestContent, then QuestContent ones (one changes the reference assembly), a BAD and a
    # BUILD FAILED one: each replay on the base build's dlls but its own; the tree and the bin clean at the end
    wt, out = tree()
    code, printed, r = go([('X1', QUESTS_PATH, 'y=1', 'y=2'), ('Q1', QC_PATH, 'x=1', 'x=2'),
                           ('R1', QC_PATH, 'public A', 'public A2'), ('Q2', QC_PATH, 'x=1', 'x=3 KILL_A'),
                           ('BD', QC_PATH, 'nope', 'x'), ('BF', QC_PATH, 'x=1', 'BROKEN')], ['ALLIDS'], wt, out)
    rows = tsv(out)
    check('C1 mixed list: exit 0', 0, code)
    check('C1 mixed list: the verdicts', ['X1\tKILLED\tgroup', 'Q1\tSURVIVED ALL', 'R1\tSURVIVED ALL',
                                          'Q2\tKILLED\tscope', 'BD\tBAD MUTANT: 0 matches', 'BF\tBUILD FAILED'],
          [('\t'.join(l.split('\t')[:3]) if '\tKILLED\t' in l else '\t'.join(l.split('\t')[:2])) for l in rows
           if not l.startswith('BASE')])
    check('C1 mixed list: the base replays the scope alone and the exact combined run, then the checks',
          ['BASE SC\t1 keys\tpass', 'BASE RUN\t2 keys\tpass', 'BASE CHECKS\t--only c3\tpass'],
          ['\t'.join(l.split('\t')[:3]) for l in rows if l.startswith('BASE')])
    check('I2: the base\'s replays are the scope alone and the mutants\' exact selection', ['a', 'a,b'],
          [s[0] for s in r.seen[:2]])
    mutant_runs = [s for s in r.seen[2:] if 'x=2' in s[2] or 'A2' in s[2] or 'x=3' in s[2]]
    check('C1 mixed list: every QuestContent mutant\'s replay ran on the base build\'s XI.Quests.dll',
          [clean_quests] * len(mutant_runs), [s[1] for s in mutant_runs])
    check('C1 mixed list: X1 replayed on its own XI.Quests.dll', ['quests y=2\n'],
          [s[1] for s in r.seen if 'y=1' not in s[1]][:1])
    timing = tsv(out + '.timing.tsv')
    check('M5: the timing TSV names each build path',
          ['whole', 'questcontent', 'whole (reference assembly changed)', 'questcontent', 'questcontent'],
          [l.split('build-path ')[1] for l in timing if 'build-path ' in l])
    check('C1: a clean whole build after each whole-built mutant and at the end',
          ['before Q1', 'before Q2', 'after the last mutant'],
          [l.split('\t')[1] for l in timing if l.startswith('CLEAN')])
    check('C1/M6: the sources restored, no marker or temp file left', ['public A\nx=1\n', 'y=1\n', False, False],
          [open(os.path.join(wt, QC_PATH), newline='').read(), open(os.path.join(wt, QUESTS_PATH), newline='').read(),
           os.path.exists(out + '.inflight'), os.path.exists(os.path.join(wt, QC_PATH + TMP_SUFFIX))])
    check('C1: the bin is the base build\'s at the end', r.base_bin, r.bin_hashes())
    # bug 37: a run whose checks ran leaves the last default-path mutant's XI.QuestContent.dll in the checks' bin
    # (run_checks builds the checks with the source mutated); build_last must restore it so the next checks run of
    # that bin does not fail falsely, and say so in the run's last line
    check('bug 37: the checks\' bin is the base build\'s at the end (not a mutant\'s)',
          r.base_bin.get(QC_FILES[0]), r.dll_hashes(CHECKS_BIN).get(QC_FILES[0]))
    check('bug 37: the run\'s last line names the checks\' bin restored',
          True, r.log_lines[-1].startswith('after the last mutant:') and 'rebuilt' in r.log_lines[-1]
          and 'the checks' in r.log_lines[-1])

    # C1: the old loop (no clean build after a whole-built mutant) is caught by the fast path's bin check
    wt, out = tree()
    r = FakeRunner(wt, out, 'xidb_lane7')
    r.build_first()
    full = os.path.join(wt, QUESTS_PATH)
    write_atomic(full, b'y=2\n')
    r.build_mutant(QUESTS_PATH)
    write_atomic(full, b'y=1\n')
    write_atomic(os.path.join(wt, QC_PATH), b'public A\nx=2\n')
    raises('C1: the old loop: a QuestContent mutant after an XI.Quests one sees a mutated XI.Quests.dll',
           lambda: r.build_mutant(QC_PATH), 'XI.Quests.dll')

    # I1, M4, timeouts: each stops the run with the source restored
    for what, mutant, text in [
        ('I1 a lane lock conflict', ('L1', QC_PATH, 'x=1', 'x=1 LOCK'), 'no picked flow'),
        ('I1 the party cleanup check', ('P1', QC_PATH, 'x=1', 'x=1 PARTY'), 'before any flow'),
        ('M4 the checks crash', ('C1', QC_PATH, 'x=1', 'x=1 CHECKCRASH'), 'no RESULT line'),
        ('M4 the checks match nothing', ('C2', QC_PATH, 'x=1', 'x=1 NOMATCH'), 'no [FAIL] line'),
        ('M7 a replay over the timeout', ('H1', QC_PATH, 'x=1', 'x=1 HANG'), 'killed'),
    ]:
        wt, out = tree()
        code, printed, r = go([mutant], ['--no-base', mutant[0]], wt, out)
        check(f'{what}: exit 1, the runner stopped', (1, True),
              (code, any(p.startswith('runner stopped:') and text in p for p in printed)))
        check(f'{what}: the source restored, no marker', ('public A\nx=1\n', False),
              (open(os.path.join(wt, QC_PATH), newline='').read(), os.path.exists(out + '.inflight')))

    # I2: --no-base warns and says so in the TSV; a base whose checks fail unmutated stops before any mutant
    wt, out = tree()
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--no-base', 'Q1'], wt, out)
    check('I2 --no-base: a WARNING, a BASE skipped line, the mutant run', (0, True, ['BASE\tskipped (--no-base)',
                                                                          'Q1\tSURVIVED ALL\t']),
          (code, any(p.startswith('WARNING --no-base') for p in printed), tsv(out)))
    wt, out = tree(quests='y=1 CHECKFAIL\n')
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['Q1'], wt, out)
    check('I2 a check failing unmutated: the base fails, no mutant run', (1, True, False),
          (code, any('BASE CHECKS' in l and 'FAIL' in l for l in tsv(out)), any(l.startswith('Q1') for l in tsv(out))))
    wt, out = tree()
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], [], wt, out)
    check('I2 no ids: only the base', (0, 3, 1), (code, len(tsv(out)), r.check_builds))

    # M2 / M3: a scope key's coverage a group flow reached passes combined, fails alone: KILLED scope; a coverage
    # line a group flow caused: the scope alone passes, KILLED group
    wt, out = tree()
    code, printed, r = go([('V1', QC_PATH, 'x=1', 'x=1 COV_MASK'), ('V2', QC_PATH, 'x=1', 'x=1 COV_GROUP')],
                          ['ALLIDS'], wt, out)
    check('M2/M3 coverage: the scope alone decides', ['V1\tKILLED\tscope\tFAIL coverage a: 1/X/onTrigger reached by no '
                                                      'trace', 'V2\tKILLED\tgroup\tFAIL coverage a: waiver 1/X/onTrigger '
                                                      'is reached by b#1'],
          [l for l in tsv(out) if not l.startswith('BASE')])

    # M6: a marker of a mutated file stops the run; one whose file is back is removed
    wt, out = tree()
    with open(out + '.inflight', 'w', encoding='utf-8') as f:
        f.write(f'{QC_PATH}\n{"0" * 64}\n')
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--no-base', 'Q1'], wt, out)
    check('M6 a marker whose file differs: the runner stops', (1, True),
          (code, any('an earlier run stopped with' in p for p in printed)))
    with open(out + '.inflight', 'w', encoding='utf-8') as f:
        f.write(f'{QC_PATH}\n{sha(os.path.join(wt, QC_PATH))}\n')
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--no-base', 'Q1'], wt, out)
    check('M6 a marker whose file is back: removed, the run goes', (0, False), (code, os.path.exists(out + '.inflight')))

    # M6: an exception mid-mutant (here the build's) restores the source and drops the marker
    wt, out = tree()
    r = FakeRunner(wt, out, 'xidb_lane7')
    r.build_first()

    def boom(path):
        raise KeyboardInterrupt
    r.build_mutant = boom
    try:
        r.mutant('K1', QC_PATH, 'x=1', 'x=2', ['a'], ['a', 'b'])
        check('M6 an interrupt mid-mutant propagates', True, False)
    except KeyboardInterrupt:
        pass
    check('M6 an interrupt mid-mutant: the source restored, no marker', ('public A\nx=1\n', False),
          (open(os.path.join(wt, QC_PATH), newline='').read(), os.path.exists(out + '.inflight')))

    selftest_one_process(tree, tsv, go, check, raises, QC_PATH)


def selftest_one_process(tree, tsv, go, check, raises, QC_PATH):
    """--one-process on the fake worktree (FakeMutantProcess): its verdicts are option 1's, the bins and the source
    untouched, the checks from the copy with the switch, the fallbacks through the loop, every stop"""
    mutants = [('Q1', QC_PATH, 'x=1', 'x=2'), ('Q2', QC_PATH, 'x=1', 'x=3 KILL_A'), ('V1', QC_PATH, 'x=1', 'x=1 COV_MASK'),
               ('V2', QC_PATH, 'x=1', 'x=1 COV_GROUP'), ('C3', QC_PATH, 'x=1', 'x=1 CHECKFAIL'), ('G1', QC_PATH, 'x=1', 'x=1 KILL_B1'),
               ('F1', QC_PATH, 'x=1', 'x=4 FALLBACK'), ('S1', QC_PATH, 'x=1', 'x=5 STATICINIT'), ('BD', QC_PATH, 'nope', 'x')]

    def verdicts(out):
        return sorted(('\t'.join(l.split('\t')[:3]) if '\tKILLED\t' in l else '\t'.join(l.split('\t')[:2])) for l in tsv(out)
                      if not l.startswith('BASE'))
    wt, out = tree()
    code1, _, r1 = go(mutants, ['ALLIDS'], wt, out)
    want = verdicts(out)
    wt, out = tree()
    code, printed, r = go(mutants, ['--one-process', 'ALLIDS'], wt, out)
    rows = tsv(out)
    check('one process: exit 0, the verdicts option 1 gives the same list', (0, 0, want), (code1, code, verdicts(out)))
    check('one process: the base in the process (scope, the combined run, the checks), the fallbacks\' own base after',
          ['BASE SC', 'BASE RUN', 'BASE CHECKS', 'BASE FALLBACK SC', 'BASE FALLBACK RUN', 'BASE FALLBACK CHECKS'],
          [l.split('\t')[0] for l in rows if l.startswith('BASE')])
    timing = tsv(out + '.timing.tsv')
    paths = {l.split('\t')[0]: l.split('\tpath ')[1] for l in timing if '\tpath ' in l and not l.startswith('BASE')}
    check('one process: the timing rows say the path (one process, or the fallback and why)',
          {'Q1': 'one-process', 'Q2': 'one-process', 'V1': 'one-process', 'V2': 'one-process', 'C3': 'one-process',
           'G1': 'one-process', 'F1': 'fallback fake fallback',
           'S1': 'fallback its switch runs while the class constructors or the setup run (STATICINIT)'}, paths)
    check('one process: one process, one schema run, the checks built once (and per fallback survivor), the copy\'s checks '
          'run unmutated once and per survivor with its switch', (1, 1, ['None', '1', '5']),
          (len(r.spawned), r.schema_runs, [str(n) for n in r.schema_checks]))
    check('one process: the worktree\'s bin is the base build\'s, the source restored, no marker',
          (r.base_bin, 'public A\nx=1\n', False),
          (r.bin_hashes(), open(os.path.join(wt, QC_PATH), newline='').read(), os.path.exists(out + '.inflight')))
    check('one process: the schema copies hold the schema dll, every other dll the base build\'s',
          (True, True), (open(r.p(SCHEMA_HARNESS_BIN + '/XI.QuestContent.dll')).read().startswith('qc-schema '),
                         sha(r.p(SCHEMA_HARNESS_BIN + '/XI.Quests.dll')) == r.base_bin['XI.Quests.dll']))
    check('one process: the process ran the mutants\' blocks on their own patched source (Q2 kills a, G1 b#1)', True,
          any('KILL_A' in s[2] for s in r.seen) and any('KILL_B1' in s[2] for s in r.seen))
    check('one process: the last canary ran at QUIT', 1, r.canaries_run)

    # the canary every N mutants (N = 2 here) and at the end
    global CANARY_EVERY
    saved = CANARY_EVERY
    CANARY_EVERY = 2
    try:
        wt, out = tree()
        code, printed, r = go([(f'Q{i}', QC_PATH, 'x=1', f'x=1{" " * i}') for i in range(1, 6)], ['--one-process', 'ALLIDS'], wt, out)
        check('one process: a canary after every 2 mutants and the last at QUIT (5 mutants: 3)', (0, 3, 3),
              (code, r.canaries_run, sum(l.startswith('CANARY') for l in tsv(out + '.timing.tsv'))))
    finally:
        CANARY_EVERY = saved

    # every stop: the runner stops (exit 1), the source and the bin as they were
    for what, new, text in [
        ('a crash (the process gone with no END)', 'x=1 CRASH', 'ended (exit 134)'),
        ('a hang (no line within the timeout: killed)', 'x=1 HANG', 'no line within the timeout'),
        ('a fingerprint stop', 'x=1 FPSTOP', 'changed the static fingerprint'),
        ('a canary stop', 'x=1 CANARYFAIL', 'the canary failed'),
        ('a block with no END', 'x=1 NOEND', 'a block with no END'),
        ('a reference assembly the schema changed', 'x=1 REFDIFF', 'reference assembly'),
        ('a block that counts a failure with no FAIL line (review M3)', 'x=1 NOFAILLINE', 'failed and no FAIL line'),
    ]:
        wt, out = tree()
        code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2'), ('Z1', QC_PATH, 'x=1', new)], ['--one-process', 'ALLIDS'], wt, out)
        check(f'one process: {what} stops the runner', (1, True),
              (code, any(p.startswith('runner stopped:') and text in p for p in printed)))
        check(f'one process: {what}: the source, the bin and no marker as they were', ('public A\nx=1\n', r.base_bin, False),
              (open(os.path.join(wt, QC_PATH), newline='').read(), r.bin_hashes(), os.path.exists(out + '.inflight')))

    # review N1: the WARNING for a plan of more than one scope, none for one
    wt, out = tree()
    two = [('Q1', QC_PATH, 'x=1', 'x=2', ['a']), ('Q2', QC_PATH, 'x=1', 'x=3', ['c'])]
    _, printed, _ = go(two, ['--one-process', 'ALLIDS'], wt, out)
    wt, out = tree()
    _, printed1, _ = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--one-process', 'ALLIDS'], wt, out)
    check('one process: the multi-scope WARNING for two scopes, none for one', (True, False),
          (MULTI_SCOPE_WARNING in printed, MULTI_SCOPE_WARNING in printed1))

    # --no-base: a warm-up block first (the fingerprints' base), the WARNING and the TSV line; --schema-only: no process
    wt, out = tree()
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--one-process', '--no-base', 'Q1'], wt, out)
    check('one process --no-base: a WARNING, BASE skipped, a warm-up block of each selection (the scope, the '
          'combined run), the mutant', (0, True, ['BASE\tskipped (--no-base)', 'Q1\tSURVIVED ALL\t'], ['a', 'a,b']),
          (code, any(p.startswith('WARNING --no-base') for p in printed), tsv(out), [x[0] for x in r.seen[:2]]))

    # review I3: a static variant that throws when the process makes it: VARIANT-THREW, no block, the mutant through
    # the fallback loop (its verdict option 1's), no one-process timing row for it; the plan names the variants
    wt, out = tree()
    vt = [('Q1', QC_PATH, 'x=1', 'x=2'), ('VT', QC_PATH, 'x=1', 'x=1 KILL_A VARIANTTHREW'),
          ('V2', QC_PATH, 'x=1', 'x=1 VARIANT')]
    code, printed, r = go(vt, ['--one-process', 'ALLIDS'], wt, out)
    timing = tsv(out + '.timing.tsv')
    check('one process: a static variant that throws falls back (VARIANT-THREW), its verdict the loop\'s; a variant '
          'that does not stays in the process',
          (0, 'VT\tKILLED\tscope', ['fallback its static variant throws (VARIANT-THREW Q.F: InvalidOperationException: x)'],
           ['one-process'], ['one-process']),
          (code, '\t'.join(next((l for l in tsv(out) if l.startswith('VT')), '').split('\t')[:3]),
           [l.split('\tpath ')[1] for l in timing if l.startswith('VT\t')],
           [l.split('\tpath ')[1] for l in timing if l.startswith('V2\t')],
           [l.split('\tpath ')[1] for l in timing if l.startswith('Q1\t')]))
    wt, out = tree()
    code, printed, r = go(mutants, ['--one-process'], wt, out)
    check('--one-process with no ids: refused, nothing built or run', (1, [], 0),
          (code, r.spawned if hasattr(r, 'spawned') else [], getattr(r, 'schema_runs', 0)))
    wt, out = tree()
    code, printed, r = go(mutants, ['--schema-only'], wt, out)
    check('--schema-only: the schema mode run, nothing replayed, no TSV row', (0, 1, [], []), (code, r.schema_runs, r.spawned, tsv(out)))
    check('one process (no --reach): the plan as merged, no reach, a canary every 10', [(False, 10, False)],
          [('reach' in p, p['canary_every'], 'canary_minutes' in p) for p in made_plans(go, tree, QC_PATH)])

    selftest_reach(tree, tsv, go, check, QC_PATH)
    selftest_speed3(tree, tsv, go, check, raises, QC_PATH)


def selftest_speed3(tree, tsv, go, check, raises, QC_PATH):
    """mutant-speed-3: the extra check commands (a printed FAIL kills, no verdict is a stop, the base), --checks-first
    in both options (KILLED check (flows not run), the flows not run for it, the survivors' checks not run twice),
    the exit after BYE with every verdict written (a WARNING, the fallbacks run, the tail in the process log)"""
    # the spec's refusals
    for what, bad in [('no mode', [('st', 'golden', [])]), ('a bare --db', [('st', 'golden', ['--selftest', '--db', 'x'])]),
                      ('all', [('st', 'golden', ['replay', 'all'])]), ('a mode not a check', [('st', 'golden', ['record'])]),
                      ('a name twice', [('st', 'golden', ['--selftest']), ('st', 'golden', ['startup'])]),
                      ('a project with --db in its args', [('q', 'project', 'tests/X', ['--db', 'x'], True)]),
                      ('an unknown kind', [('q', 'shell', 'x')])]:
        try:
            extra_specs(bad)
            check(f'extra checks: {what} refused', 'ValueError', 'none')
        except ValueError:
            pass
    spec = extra_specs([('st', 'golden', ['--selftest']), ('qsl', 'project', 'tests\\XI.Verify.QuestScripts.Live',
                                                          ['--only', 'x'], True)])
    wt0, _ = tree()
    r0 = Runner(wt0, 'o', 'xidb_lane7', extra=[('st', 'golden', ['--selftest']),
                                               ('qsl', 'project', 'tests/XI.Verify.QuestScripts.Live', ['--only', 'x'], True)])
    check('extra checks: the commands (the golden exe with --db last, the project with --db, the schema copies)',
          (['--selftest', '--db', 'xidb_lane7'], ['--only', 'x', '--db', 'xidb_lane7'], 'tests/XI.Verify.QuestScripts.Live',
           True),
          (r0.extra_cmd(r0.extra[0])[2:], r0.extra_cmd(r0.extra[1])[-4:], spec[1]['project'],
           r0.extra_cmd(r0.extra[1], schema=True)[1].endswith('/bin/Schema/XI.Verify.QuestScripts.Live.dll')))
    check('extra checks: a verdict from a printed FAIL ([FAIL] too), none from a pass',
          ('FAIL   x: y', '[FAIL] c3: z', None),
          (extra_verdict('a', 1, 'PASS a\nFAIL   x: y\n1 passed, 1 failed'),
           extra_verdict('a', 1, '  [FAIL] c3: z\nRESULT: 4 passed, 1 failed'),
           extra_verdict('a', 0, 'RESULT: 5 passed, 0 failed  (scenarios: 9)')))
    raises('extra checks: no summary line is no verdict', lambda: extra_verdict('a', 134, 'Unhandled'), 'no summary')
    raises('extra checks: a failure counted with no FAIL line is no verdict',
           lambda: extra_verdict('a', 1, '3 passed, 1 failed'), 'no FAIL line')
    raises('extra checks: a nonzero exit with no FAIL line is no verdict',
           lambda: extra_verdict('a', 2, '3 passed, 0 failed'), 'no FAIL line')
    # fix round (review 3): the lane's and the tree's failures are no kill, in any kind of check
    raises('extra checks: a lane lock line is no verdict (a stop)', lambda: extra_verdict(
        'a', 1, 'FAIL char 5001 is in use by another QuestGolden run on xidb_lane7 (golden-x-5001)\n0 passed, 1 failed (0 s)'),
        'lane lock')
    raises('extra checks: a database exception is no verdict (a stop)', lambda: extra_verdict(
        'a', 1, 'FAIL exception: MySqlConnector.MySqlException: Lost connection\n   at Program.Replay\n0 passed, 1 failed (1 s)'),
        'database exception')
    raises('extra checks: a stale trace is no verdict (a stop)', lambda: extra_verdict(
        'a', 1, 'FAIL a#x: a#x: the flow changed since it was recorded; record it again\n0 passed, 1 failed (1 s)'),
        'stale trace')
    raises('extra checks: a missing trace is no verdict (a stop)', lambda: extra_verdict(
        'a', 1, 'FAIL a#x: no trace; record it\n0 passed, 1 failed (1 s)'), 'stale trace')
    for what, bad in [('replay with no selector', [('rp', 'golden', ['replay'])]),
                      ('replay with an option first', [('rp', 'golden', ['replay', '--fail-fast'])])]:
        try:
            extra_specs(bad)
            check(f'extra checks: {what} refused', 'ValueError', 'none')
        except ValueError:
            pass
    # a golden replay check places its FAIL lines as the flow replay does: a flow's line kills, the gate's is the
    # check's own, a line of no picked flow (the party cleanup check, a parse) stops
    wt1, _ = tree()
    r1 = Runner(wt1, 'o', 'xidb_lane7', extra=[('rp', 'golden', ['replay', 'a,b', '--fail-fast'])])
    pl = r1.extra_place(r1.extra[0])
    check('extra checks: a replay check\'s flow line kills, the startup gate\'s line is its own, a pass is none',
          ('FAIL b#1:', 'FAIL gate: c3 x: y', None, True),
          (extra_verdict('rp', 1, 'PASS a: 3 steps as recorded (lua)\nFAIL b#1: \n    step 2: differs\n'
                                  'fail-fast: stopped at b#1, the first failure; ran 2 of 3 flows\n1 passed, 1 failed (2 s)', pl),
           extra_verdict('rp', 1, 'FAIL gate: c3 x: y\nfail-fast: stopped at the startup gate, the first failure; ran 0 '
                                  'of 3 flows\n0 passed, 1 failed (1 s)', pl),
           extra_verdict('rp', 0, 'PASS a: 3 steps as recorded (lua)\n1 passed, 0 failed (1 s)', pl),
           r1.extra_place({'kind': 'golden', 'args': ['startup']}) is None))
    raises('extra checks: a replay check\'s line of no picked flow (the party cleanup check) is no verdict',
           lambda: extra_verdict('rp', 1, 'FAIL gate: Cleanup drops a led party\'s rows: x\n'
                                          'fail-fast: stopped at the party cleanup check (--no-gate), the first '
                                          'failure; ran 0 of 3 flows\n0 passed, 1 failed (1 s)'.replace('FAIL gate:', 'FAIL party:'), pl),
           'no verdict')

    st = [('st', 'golden', ['--selftest'])]
    ms = [('Q1', QC_PATH, 'x=1', 'x=2'), ('Q2', QC_PATH, 'x=1', 'x=3 KILL_A'), ('C3', QC_PATH, 'x=1', 'x=1 CHECKFAIL'),
          ('X1', QC_PATH, 'x=1', 'x=1 XFAIL'), ('XK', QC_PATH, 'x=1', 'x=1 XFAIL KILL_A')]

    def rows(out):
        return {l.split('\t')[0]: '\t'.join(l.split('\t')[1:3]) for l in tsv(out) if not l.startswith('BASE')}

    want = {'Q1': 'SURVIVED ALL\t', 'Q2': 'KILLED\tscope', 'C3': 'SURVIVED flows, KILLED by check\t[FAIL] c3 C3b: a check',
            'X1': 'SURVIVED flows, KILLED by check\t[st] FAIL   a premise: x  expected=[1] actual=[2]',
            'XK': 'KILLED\tscope'}
    wt, out = tree()
    code, _, r = go(ms, ['ALLIDS'], wt, out, extra=st)
    check('extra checks (option 1): exit 0, a printed FAIL of the extra check kills a survivor, [st] its line; the '
          'base runs it unmutated (BASE CHECK st)',
          (0, want, ['BASE SC', 'BASE RUN', 'BASE CHECKS', 'BASE CHECK st']),
          (code, rows(out), [l.split('\t')[0] for l in tsv(out) if l.startswith('BASE')]))
    wt, out = tree()
    code, printed, r = go(ms, ['--one-process', 'ALLIDS'], wt, out, extra=st)
    check('extra checks (one process): the same verdicts; the extra check from the schema copy with the switch, '
          'after the process (its base before it)',
          (0, want, True, ['BASE CHECK st']),
          (code, rows(out), ('--selftest', None) in r.extra_runs and ('--selftest', '4') in r.extra_runs,
           [l.split('\t')[0] for l in tsv(out) if l.startswith('BASE CHECK ')]))
    wt, out = tree()
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=1 XNOSUM')], ['ALLIDS'], wt, out, extra=st)
    check('extra checks: a base with no summary line stops the runner', (1, True),
          (code, any('printed no summary line' in p for p in printed)))

    # --checks-first: the checks' FAIL is the verdict, the flows not run for it; a flow kill still a flow kill
    want_first = dict(want, C3=CHECK_KILL + '\t[FAIL] c3 C3b: a check',
                      X1=CHECK_KILL + '\t[st] FAIL   a premise: x  expected=[1] actual=[2]',
                      XK=CHECK_KILL + '\t[st] FAIL   a premise: x  expected=[1] actual=[2]')
    for argv in (['--checks-first', 'ALLIDS'], ['--one-process', '--checks-first', 'ALLIDS'],
                 ['--one-process', '--reach', '--checks-first', 'ALLIDS']):
        wt, out = tree()
        code, printed, r = go(ms, argv, wt, out, extra=st)
        check(f'--checks-first ({" ".join(argv[:-1])}): a check\'s FAIL is {CHECK_KILL}, no flow replayed with '
              'its source; the flow kills and the survivors as before',
              (0, want_first, False),
              (code, rows(out), any('CHECKFAIL' in x[2] or 'XFAIL' in x[2] for x in r.seen)))
    wt, out = tree()
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--one-process', '--checks-first', 'ALLIDS'], wt, out, extra=st)
    check('--checks-first (one process): a survivor\'s checks run once (before the process), SURVIVED ALL',
          (0, {'Q1': 'SURVIVED ALL\t'}, [None, '1'], [('--selftest', None), ('--selftest', '1')]),
          (code, rows(out), [x for x in r.schema_checks], r.extra_runs))
    wt, out = tree()
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--checks-first', 'ALLIDS'], wt, out, checks=None)
    check('--checks-first with no checks: refused', (1, True), (code, any('nothing to run first' in p for p in printed)))

    # the exit after BYE with every verdict written: a WARNING, the fallbacks run, what it printed in the log.
    # Fix round (review 4): the guarded harness exits 0 after a CLEANUP-THREW line: still a WARNING and a timing row
    wt, out = tree()
    ex = [('Q1', QC_PATH, 'x=1', 'x=2 BYEEXIT'), ('F1', QC_PATH, 'x=1', 'x=4 FALLBACK KILL_A')]
    code, printed, r = go(ex, ['--one-process', 'ALLIDS'], wt, out)
    log = open(out + '.process.log', encoding='utf-8').read()
    check('exit after BYE: a CLEANUP-THREW line with exit 0: every verdict written, a WARNING naming it, the '
          'fallbacks run (F1), the line in the process log, an EXIT AFTER BYE timing row',
          (0, {'Q1': 'SURVIVED ALL\t', 'F1': 'KILLED\tscope'}, True, True, True),
          (code, rows(out), any(p.startswith('WARNING the mutants process exit 0 after BYE, 1 cleanup line(s)') and
                                'CLEANUP-THREW the snapshot' in p for p in printed),
           'CLEANUP-THREW the snapshot' in log, any(l.startswith('EXIT AFTER BYE\t0\tCLEANUP-THREW') for l in
                                                    tsv(out + '.timing.tsv'))))
    wt, out = tree()
    ex = [('Q1', QC_PATH, 'x=1', 'x=2 BYEDIE'), ('F1', QC_PATH, 'x=1', 'x=4 FALLBACK KILL_A')]
    code, printed, r = go(ex, ['--one-process', 'ALLIDS'], wt, out)
    check('exit after BYE: a nonzero exit with nothing said: a WARNING, the fallbacks run',
          (0, {'Q1': 'SURVIVED ALL\t', 'F1': 'KILLED\tscope'}, True),
          (code, rows(out), any(p.startswith('WARNING the mutants process exit 3762504530 after BYE') for p in printed)))
    wt, out = tree()
    ex = [('Q1', QC_PATH, 'x=1', 'x=2 BYESTALL'), ('F1', QC_PATH, 'x=1', 'x=4 FALLBACK KILL_A')]
    code, printed, r = go(ex, ['--one-process', 'ALLIDS'], wt, out)
    check('exit after BYE: a process still running after BYE is killed and stops the run (the fallbacks not run)',
          (1, True, ['Q1']),
          (code, any(p.startswith('runner stopped:') and 'still ran 60 s after BYE' in p for p in printed),
           sorted(rows(out))))
    wt, out = tree()
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--one-process', 'ALLIDS'], wt, out)
    check('exit after BYE: a clean exit 0 with nothing said: no WARNING, no timing row',
          (0, False, False),
          (code, any('after BYE' in p for p in printed), any(l.startswith('EXIT AFTER BYE') for l in
                                                             tsv(out + '.timing.tsv'))))


def made_plans(go, tree, QC_PATH, argv=('--one-process', 'ALLIDS')):
    wt, out = tree()
    _, _, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], list(argv), wt, out)
    return r.plans


def selftest_reach(tree, tsv, go, check, QC_PATH):
    """--one-process --reach (mutant-speed-2) on the fake worktree: the verdicts and lines option 1 gives (a mutant
    whose site no flow reaches replays nothing and goes to the checks; a coverage line with the group's flows skipped
    still asks the scope alone), a selection the harness replays whole, the REACH lines it refuses, the canary's
    cadence and its window (rows written once a canary passes; a failed canary sends them and the rest through the
    option 1 loop), and the flags' refusals"""
    mutants = [('Q1', QC_PATH, 'x=1', 'x=2 REACH='), ('Q2', QC_PATH, 'x=1', 'x=3 KILL_A REACH=a'),
               ('V1', QC_PATH, 'x=1', 'x=1 COV_MASK REACH=a#x'), ('V2', QC_PATH, 'x=1', 'x=1 COV_GROUP REACH=a'),
               ('C3', QC_PATH, 'x=1', 'x=1 CHECKFAIL REACH='), ('G1', QC_PATH, 'x=1', 'x=1 KILL_B1 REACH=a|b#1'),
               ('U1', QC_PATH, 'x=1', 'x=1 KILL_B1 UNSOUND'), ('W1', QC_PATH, 'x=1', 'x=5 REACH=b#2'),
               ('F1', QC_PATH, 'x=1', 'x=4 FALLBACK'), ('BD', QC_PATH, 'nope', 'x')]

    def rows(out):
        return sorted(l for l in tsv(out) if not l.startswith('BASE'))
    wt, out = tree()
    code1, _, _ = go(mutants, ['ALLIDS'], wt, out)
    want = rows(out)
    wt, out = tree()
    code, printed, r = go(mutants, ['--one-process', '--reach', 'ALLIDS'], wt, out)
    check('reach: exit 0, every row (verdict and line) the one option 1 gives', (0, 0, want), (code1, code, rows(out)))
    timing = {l.split('\t')[0]: l for l in tsv(out + '.timing.tsv') if '\tpath one-process' in l and not l.startswith('BASE')}
    check('reach: the timing rows say what each block replayed; a site no flow reaches replays no flow, said so',
          (True, True, True, True, True),
          ('\treach 0/4\t' in timing['Q1'] and '\tscope-reach 0/2' in timing['Q1'] and 'no flow reaches its site' in timing['Q1'],
           '\treach 1/4' in timing['Q2'], '\treach 2/4' in timing['G1'], '\treach 4/4 (whole: a#x changed' in timing['U1'],
           'no flow reaches' not in timing['W1']))
    replayed = [s[0] for s in r.seen if 'REACH=' in s[2] and 'x=2' in s[2]]
    check('reach: Q1 (no flow reaches its site) replays no flow, in its combined run and its scope alone', ['', ''],
          replayed)
    check('reach: the plan records the reach, a canary every REACH_CANARY_EVERY by default', [(True, REACH_CANARY_EVERY)],
          [(p.get('reach'), p['canary_every']) for p in r.plans])
    check('reach: the verdicts wait for their canary: one at QUIT, then every row in the mutants\' order',
          (1, ['Q1', 'Q2', 'V1', 'V2', 'C3', 'G1', 'U1', 'W1']),
          (r.canaries_run, [l.split('\t')[0] for l in tsv(out) if not l.startswith('BASE') and l.split('\t')[0] not in ('BD', 'F1')]))

    # REACH lines the runner refuses: a skipped flow with a line of its own, a skipped flow the selection lacks
    for what, new, text in [('a skipped flow that prints a line', 'x=1 BADREACH', 'a skipped flow has a line'),
                            ('a REACH line that does not fit the selection', 'x=1 REACHBOGUS', 'does not fit')]:
        wt, out = tree()
        code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2'), ('Z1', QC_PATH, 'x=1', new)],
                              ['--one-process', '--reach', 'ALLIDS'], wt, out)
        check(f'reach: {what} stops the runner, the verdicts since the last canary unwritten and named (kept in '
              '<out>.pending)', (1, True, True, [], True),
              (code, any(p.startswith('runner stopped:') and text in p for p in printed),
               any('not written (no canary passed since they ran; kept in ' in p and '): Q1; not run: Z1;' in p
                   for p in printed),
               [l for l in tsv(out) if not l.startswith('BASE')],
               'Q1\tSURVIVED ALL' in open(out + '.pending', encoding='utf-8').read()))

    # the canary every 2 mutants: before the 3rd and the 5th, and at QUIT; the rows all written
    wt, out = tree()
    five = [(f'Q{i}', QC_PATH, 'x=1', f'x=1{" " * i} REACH=a') for i in range(1, 6)]
    code, printed, r = go(five, ['--one-process', '--reach', '--canary-every', '2', 'ALLIDS'], wt, out)
    check('reach: --canary-every 2: canaries before the 3rd and 5th mutants and at QUIT, each of the flows replayed '
          'since the last; every row written', (0, 3, 3, ['Q1', 'Q2', 'Q3', 'Q4', 'Q5'], [2]),
          (code, r.canaries_run, sum(l.startswith('CANARY') and '\tflows 1/' in l for l in tsv(out + '.timing.tsv')),
           [l.split('\t')[0] for l in tsv(out) if not l.startswith('BASE')], [p['canary_every'] for p in r.plans]))

    # a failed canary: the verdicts since the last passing one are not written; they and the mutants not run go
    # through the option 1 loop, with option 1's verdicts
    redo = [('Q1', QC_PATH, 'x=1', 'x=2 REACH=a'), ('Q2', QC_PATH, 'x=1', 'x=3 KILL_A REACH=a CANARYFAIL'),
            ('Q3', QC_PATH, 'x=1', 'x=1 KILL_B1 REACH=b#1'), ('Q4', QC_PATH, 'x=1', 'x=1 CHECKFAIL REACH=')]
    wt, out = tree()
    go(redo, ['ALLIDS'], wt, out)
    want = rows(out)
    wt, out = tree()
    code, printed, r = go(redo, ['--one-process', '--reach', 'ALLIDS'], wt, out)
    paths = [l.split('\tpath ')[1] for l in tsv(out + '.timing.tsv') if '\tpath fallback' in l]
    check('reach: a failed canary sends the unwritten verdicts and the mutants not run through the option 1 loop, '
          'whose verdicts are option 1\'s', (0, want, ['fallback ' + CANARY_REDO] * 4, True),
          (code, rows(out), paths, any('not written, rerun through the option 1 loop: Q1 Q2; and the 2 mutants' in p
                                       for p in printed)))
    timing = tsv(out + '.timing.tsv')
    check('reach: after a failed canary each redone mutant\'s one-process row is voided by a REDO row, and the mutant '
          'whose block met the failed canary has no partial one-process row (fix round M10); no <out>.pending left',
          ([1, 0, 0, 0], ['REDO\tQ1 Q2'], False),
          ([sum(l.startswith(f'{q}\t') and '\tpath one-process' in l for l in timing) for q in ('Q1', 'Q3', 'Q4', 'Q2')][:1]
           + [sum(l.startswith(f'{q}\t') and '\tpath one-process' in l for l in timing) for q in ('Q3', 'Q4', 'Q3')],
           ['\t'.join(l.split('\t')[:2]) for l in timing if l.startswith('REDO')], os.path.exists(out + '.pending')))

    # the flags
    wt, out = tree()
    code, printed, _ = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--reach', 'ALLIDS'], wt, out)
    code2, printed2, _ = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--one-process', '--canary-every', 'x', 'ALLIDS'], wt, out)
    check('reach: --reach without --one-process, and a --canary-every that is no number, refused', (1, 1, True, True),
          (code, code2, any('go with --one-process' in p for p in printed), any('a number of 0 or more' in p for p in printed2)))
    check('one process: --canary-every and --canary-minutes go into the plan', [(5, 30.0)],
          [(p['canary_every'], p['canary_minutes']) for p in
           made_plans(go, tree, QC_PATH, ['--one-process', '--canary-every', '5', '--canary-minutes', '30', 'ALLIDS'])])

    # fix round M3: --reach --canary-every 0 alone is refused; with --canary-minutes it runs (the fake: no count)
    wt, out = tree()
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2 REACH=a')], ['--one-process', '--reach', '--canary-every', '0',
                                                                  'ALLIDS'], wt, out)
    code2, printed2, r2 = go([('Q1', QC_PATH, 'x=1', 'x=2 REACH=a')], ['--one-process', '--reach', '--canary-every', '0',
                                                                     '--canary-minutes', '30', 'ALLIDS'], wt, out)
    check('reach: --canary-every 0 without --canary-minutes refused; with it, the run goes', (1, True, 0, [(0, 30.0)]),
          (code, any('needs --canary-minutes' in p for p in printed), code2,
           [(p['canary_every'], p['canary_minutes']) for p in r2.plans]))

    # fix round I1, re-review R2: the startup's tripwire stops before any block, for a XI.QuestContent static and for
    # a wide one not reviewed alike; a WARNING (a fix-round harness) stops too
    wt, out = tree(quests='y=1 TRIPWIRE\n')
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2 REACH=a')], ['--one-process', '--reach', 'ALLIDS'], wt, out)
    check('reach: a XI.QuestContent static the fingerprint hashes by type only stops the run before any block, no row',
          (1, True, []), (code, any('reach tripwire' in p for p in printed), tsv(out)))
    wt, out = tree(quests='y=1 REACHWARN\n')
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2 REACH=a')], ['--one-process', '--reach', 'ALLIDS'], wt, out)
    check('reach (re-review R2): a wide static hashed by type only stops the run before any block, no row',
          (1, True, [], False),
          (code, any(p.startswith('runner stopped:') and 'reach tripwire: 1 static(s) outside' in p for p in printed),
           tsv(out), os.path.exists(out + '.pending')))
    wt, out = tree(quests='y=1 OLDWARN\n')
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2 REACH=a')], ['--one-process', '--reach', 'ALLIDS'], wt, out)
    check('reach (re-review R2): a `WARNING reach:` line stops the run too (no verdict), no row', (1, True, []),
          (code, any(p.startswith('runner stopped: WARNING reach:') and 'no verdict' in p for p in printed), tsv(out)))
    # re-review R6: this pins the runner's side only (no reach plan is sent; the fake's tripwire answers only a reach
    # plan). The harness's side (no wide statics, no walk without a reach plan) is the C# selftest's (ReachStartup)
    wt, out = tree(quests='y=1 TRIPWIRE REACHWARN\n')
    code, printed, r = go([('Q1', QC_PATH, 'x=1', 'x=2')], ['--one-process', 'ALLIDS'], wt, out)
    check('one process without --reach: the plan asks no reach, and the run says nothing of it', (0, [False], False),
          (code, ['reach' in p for p in r.plans], any('reach' in p.lower() for p in printed)))

    # re-review R5: the multi-scope WARNING is plain --one-process's; --reach's per-flow records detect the cache
    wt, out = tree()
    two = [('Q1', QC_PATH, 'x=1', 'x=2 REACH=a', ['a']), ('Q2', QC_PATH, 'x=1', 'x=3 REACH=c', ['c'])]
    code, printed, _ = go(two, ['--one-process', '--reach', 'ALLIDS'], wt, out)
    check('reach (re-review R5): no multi-scope WARNING with --reach', (0, False),
          (code, any(p.startswith('WARNING --one-process with more than one scope') for p in printed)))

    # re-review R10: a stop in the fallback loop after the process names the fallbacks not run (the one stopped too)
    wt, out = tree()
    fb = [('Q1', QC_PATH, 'x=1', 'x=2 REACH=a'), ('F1', QC_PATH, 'x=1', 'x=4 FALLBACK LOCK'),
          ('F2', QC_PATH, 'x=1', 'x=5 FALLBACK')]
    code, printed, _ = go(fb, ['--one-process', '--reach', 'ALLIDS'], wt, out)
    wt, out1 = tree()
    code1, printed1, _ = go(fb, ['--one-process', 'ALLIDS'], wt, out1)
    check('reach (re-review R10): a stop in the fallback loop names the fallbacks not run (F1 F2); plain '
          '--one-process says it as before', (1, True, ['Q1\tSURVIVED ALL\t'], 1, False),
          (code, any(p.startswith('runner stopped:') and p.endswith('; not run: F1 F2; rerun those ids by id')
                     for p in printed), rows(out), code1, any('not run:' in p for p in printed1)))

    # fix round M1/M2: Ctrl-C (any stop) names the verdicts lost and the mutants not run; <out>.pending keeps the
    # lost rows; a later --reach run refuses until it is gone
    wt, out = tree()
    stop = [('Q1', QC_PATH, 'x=1', 'x=2 REACH=a'), ('Q2', QC_PATH, 'x=1', 'x=1 INTERRUPT REACH=a'),
            ('Q3', QC_PATH, 'x=1', 'x=4 REACH=a'), ('F1', QC_PATH, 'x=1', 'x=4 FALLBACK')]
    import builtins
    printed, orig_print, interrupted = [], builtins.print, False
    builtins.print = lambda *a, **k: printed.append(' '.join(str(x) for x in a))
    try:
        main(wt, out, stop, scope=['a'], group=['a', 'b'], db='xidb_lane7', checks=['--only', 'c3'],
             argv=['--one-process', '--reach', 'ALLIDS'], runner=FakeRunner)
    except KeyboardInterrupt:
        interrupted = True
    finally:
        builtins.print = orig_print
    pend = open(out + '.pending', encoding='utf-8').read() if os.path.exists(out + '.pending') else ''
    code, printed2, _ = go(stop[:1], ['--one-process', '--reach', 'ALLIDS'], wt, out)
    check('reach: Ctrl-C names the lost verdicts (Q1, kept in <out>.pending) and the mutants not run (Q2 Q3 F1); a '
          'rerun refuses while <out>.pending is there', (True, True, True, 1, True),
          (interrupted, 'Q1\tSURVIVED ALL' in pend,
           any('runner stopped (KeyboardInterrupt): not written' in p and '): Q1; not run: Q2 Q3 F1;' in p
               for p in printed), code, any('an earlier --reach run stopped' in p for p in printed2)))


if __name__ == '__main__':
    if sys.argv[1:2] == ['--selftest'] and len(sys.argv) <= 3:
        sys.exit(selftest(sys.argv[2] if len(sys.argv) == 3 else None))
    print('a lane script imports this module and calls main() (see its text); alone it runs --selftest [<dir>] only')
    sys.exit(1)
