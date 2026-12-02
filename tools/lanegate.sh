#!/bin/sh
# Lane gate: sh tools/lanegate.sh <checkout> <lane db> <ABSOLUTE out dir>
# <checkout> is a worktree name under ../wt (a bare name), or a path to a checkout (with a / in it, or "."; the
# csharp folder itself on a branch). The suites' temp files go to <out>/tmp (replay --jobs keeps its shard counts
# there), so a hand clean of the temp folder mid-run cannot lose them.
# Builds it, then (holding one of two gate slots) replays every flow and runs the harness selftest, select-check,
# startup, XI.Verify.Quests, QuestScripts.Live and QuestState.Live on the lane DB. Writes <out>/done.txt last;
# <out>/summary.txt holds the last line of each log, which is each suite's whole result.
# JOBS (default 4) sets the replay's --jobs; GATE_LOCKS (default ../wt/.gate-locks) holds the two slot locks,
# shared by every gate on this machine, so at most two full replays run at once.
W=$1; DB=$2; T=$3
[ -n "$W" ] && [ -n "$DB" ] && [ -n "$T" ] || { echo "usage: lanegate.sh <checkout> <db> <abs out dir>"; exit 2; }
case "$T" in /*|[A-Za-z]:/*) ;; *) echo "the out dir must be absolute: $T"; exit 2;; esac
# an earlier run's result goes before any refusal below, so a poller of done.txt never reads it as this run's
rm -f "$T/done.txt" "$T/summary.txt"
# never the live xidb: a lane db only (xidb_lane2, xidb_lanebf1, ...)
case "$DB" in xidb_lane?*) ;; *) echo "refusing db '$DB': a lane db (xidb_lane...) only"; exit 2;; esac
ROOT=H:/023-FFXI-server
LOCKS=${GATE_LOCKS:-$ROOT/wt/.gate-locks}
JOBS=${JOBS:-4}
mkdir -p "$T/tmp" "$LOCKS" || { echo "cannot make $T/tmp or $LOCKS"; exit 1; }
export TMP="$T/tmp" TEMP="$T/tmp"
case "$W" in */*|.) dir=$W;; *) dir=$ROOT/wt/$W;; esac
cd "$dir" || { echo "no checkout $dir" > "$T/done.txt"; exit 1; }
git log --oneline -1 > "$T/head.txt"
# the meshes are git-ignored: without them, or with a nested copy, positions differ and traces fail far from the cause
for m in navmeshes:307 ximeshes:299; do
  d=${m%:*}; want=${m#*:}
  got=$(find "$d" -type f 2>/dev/null | wc -l | tr -d ' ')
  [ "$got" = "$want" ] || { echo "$d: $got files, expected $want" > "$T/done.txt"; exit 1; }
done
dotnet build XI.sln -c Release > "$T/build.log" 2>&1 || { echo "build failed" > "$T/done.txt"; exit 1; }
# the slot is released on exit only; a signal ends the script (a handler that returned would let it run on with no
# slot, then remove the lock again at exit, perhaps another gate's by then). Set before the lock is taken: harmless
# while SLOT is empty
SLOT=""
trap '[ -n "$SLOT" ] && rm -rf "$SLOT"' EXIT
trap 'exit 130' INT
trap 'exit 143' TERM
waited=0
while [ -z "$SLOT" ]; do
  for n in 1 2; do
    if mkdir "$LOCKS/gate$n.lock" 2>/dev/null; then SLOT="$LOCKS/gate$n.lock"; echo "$W $DB $(date)" > "$SLOT/owner"; break; fi
  done
  if [ -z "$SLOT" ]; then
    sleep 30; waited=$((waited + 30))
    # a lock left by a killed gate is never released: after 40 minutes say whose they are, and go on waiting
    [ "$waited" -eq 2400 ] && cat "$LOCKS"/gate*.lock/owner > "$T/waiting.txt" 2>&1
  fi
done
rm -f "$T/waiting.txt"
G=./tests/XI.Verify.QuestGolden.Live/bin/Release/net10.0/XI.Verify.QuestGolden.Live.exe
$G replay all --jobs "$JOBS" --db "$DB" > "$T/replay.log" 2>&1
$G --selftest --db "$DB" > "$T/selftest.log" 2>&1
$G select-check --db "$DB" > "$T/selcheck.log" 2>&1
$G startup --db "$DB" > "$T/startup.log" 2>&1
./tests/XI.Verify.Quests/bin/Release/net10.0/XI.Verify.Quests.exe > "$T/vq.log" 2>&1
# QuestScripts.Live and QuestState.Live honour only --db (a bare db name as an argument runs on the live xidb)
./tests/XI.Verify.QuestScripts.Live/bin/Release/net10.0/XI.Verify.QuestScripts.Live.exe 3307 --db "$DB" > "$T/qsl.log" 2>&1
./tests/XI.Verify.QuestState.Live/bin/Release/net10.0/XI.Verify.QuestState.Live.exe 3307 --db "$DB" > "$T/qs.log" 2>&1
for f in replay selftest selcheck startup vq qsl qs; do echo "== $f: $(tail -1 "$T/$f.log" | tr -d '\r')"; done > "$T/summary.txt"
echo done > "$T/done.txt"
