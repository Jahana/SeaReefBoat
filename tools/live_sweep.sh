#!/bin/sh
# usage: sh tools/live_sweep.sh <outdir> [--keep]   (from the csharp folder; needs the docker container xi-live-db running)
#
# Runs every XI.Verify.*.Live suite that names the live database (SqlDatabase = "xidb") on a throwaway copy of xidb
# instead, so the live suites can be run without touching the live server's data. The lane gate (tools/lanegate.sh) runs
# none of them, so a change that moves what a live suite checks goes unseen until someone runs it: the first sweep
# (2026-12-05, PRs #32 and #34) found Missions3, Content4, Quests and Missions stale that way.
#
# - The copy is the lane xidb_lanesweep (tools/golden_lane_db.sh, made again from xidb as it is now).
# - The suites run from a throwaway detached worktree of HEAD (../wt/live-sweep-run) whose test sources are edited:
#   SqlDatabase = "xidb" becomes the lane in every .cs of a suite (bin and obj aside), and a suite that starts XI.Host children with db.port
#   only (CrossZone, LoginSettings) gets db.name=<lane> on their command lines too, else the children would use the
#   default xidb (the first sweep's CrossZone bind and LoginSettings auth failures). The edits are never committed: the
#   worktree is removed at the end, and the lane dropped, unless --keep (also on an interrupt).
# - Before it builds it refuses (exit 4) a swapped suite that could still reach xidb: a "xidb" literal left in any of
#   its .cs files, or an XI.Host child (ProcessStartInfo or db.port=) in a suite that never passes db.name=<lane>.
# - Suites already taking a database (Roe, QuestState, QuestScripts, Persistence, NavMesh, Capacity, Campaign,
#   QuestGolden) and Bots (its own xidb_bots) are not run here. XI.Verify.Battlefields.Live is never run (the standing
#   rule: the repo's version writes the live xidb).
# - SUITES='CrossZone|LoginSettings' (an extended regex of the names between XI.Verify. and .Live) runs only those.
# - Do not run it while someone plays (the suites bind the game's ports and load the CPU), nor two at once (they share
#   the worktree and the lane). Each suite has 40 minutes; a suite killed then leaves its XI.Host children, which are
#   stopped right after it (and once more before the worktree goes), the summary naming the suite.
# - <outdir>/summary.txt: one line per suite (exit code, FAIL lines, seconds, its last result line), DONE, then what the
#   cleanup did; <outdir>/<suite>.log the whole output. Exit 0 when every suite run passed, 1 when one failed, 2-5 a
#   setup failure (4: a suite refused, see the summary), 130 interrupted.
set -u
usage() { echo "usage: sh tools/live_sweep.sh <outdir> [--keep]" >&2; exit 2; }
out="${1:-}"
keep="${2:-}"
case "$out" in ""|-*) usage ;; esac
case "$keep" in ""|--keep) ;; *) usage ;; esac
[ $# -le 2 ] || usage
lane=xidb_lanesweep
root=$(pwd)
[ -f "$root/XI.sln" ] || { echo "live_sweep: run it from the csharp folder" >&2; exit 2; }
# ../wt beside the main checkout (csharp), also when run from a worktree
wt="$(cd "$(git rev-parse --git-common-dir)/../.." && pwd)/wt/live-sweep-run"
mkdir -p "$out"
out=$(cd "$out" && pwd)
: > "$out/summary.txt"

# the XI.Host children (dotnet <worktree>/.../XI.Host.dll) a killed suite left running (they hold the worktree's files and
# the game's ports); only those: other processes can have the worktree's name in their command line (a shell)
stop_children() {
  powershell -NoProfile -Command "Get-CimInstance Win32_Process | Where-Object { \$_.Name -eq 'dotnet.exe' -and \$_.CommandLine -like '*live-sweep-run*XI.Host*' } |
    ForEach-Object { Stop-Process -Id \$_.ProcessId -Force -ErrorAction SilentlyContinue; \$_.ProcessId }" 2>/dev/null |
    tr -d '\r' | grep -c .
}
cleanup() {
  cd "$root"
  n=$(stop_children)
  [ "$n" = 0 ] || echo "cleanup: stopped $n process(es) still running from the worktree" >> "$out/summary.txt"
  if [ "$keep" = "--keep" ]; then
    echo "cleanup: --keep, the worktree $wt and the lane $lane kept" >> "$out/summary.txt"
    return
  fi
  if [ -d "$wt" ]; then
    if git worktree remove --force "$wt"; then echo "cleanup: worktree removed" >> "$out/summary.txt"
    else echo "cleanup: the worktree $wt could NOT be removed" >> "$out/summary.txt"; fi
  fi
  if docker exec -i xi-live-db mariadb -uroot -proot -e "DROP DATABASE IF EXISTS \`$lane\`"; then
    echo "cleanup: lane $lane dropped" >> "$out/summary.txt"
  else echo "cleanup: the lane $lane could NOT be dropped" >> "$out/summary.txt"; fi
}
trap 'echo "interrupted" >> "$out/summary.txt"; cleanup; exit 130' INT TERM

sh tools/golden_lane_db.sh "$lane" > "$out/lane.log" 2>&1 || { echo "live_sweep: the lane copy failed ($out/lane.log)" >&2; cleanup; exit 3; }
git worktree remove --force "$wt" 2>/dev/null
git worktree add -q --detach "$wt" HEAD || { echo "live_sweep: no worktree" >&2; cleanup; exit 3; }
# the git-ignored meshes and TLS keys, as tools/new_worktree.sh gives a worktree
for d in navmeshes ximeshes; do [ -d "$d" ] && cp -rl "$d" "$wt/$d"; done
for f in login.cert login.key profile.cert profile.key; do [ -f "$f" ] && cp "$f" "$wt/"; done

cd "$wt"
cs_of() { find "$1" -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*'; }
for d in tests/*/; do
  d=${d%/}
  files=$(cs_of "$d")
  [ -n "$files" ] && grep -q 'SqlDatabase = "xidb" }' $files || continue
  sed -i "s/SqlDatabase = \"xidb\" }/SqlDatabase = \"$lane\" }/" $files
  # XI.Host children started with db.port only get the lane's name as well
  if grep -q 'db\.port=' $files && ! grep -q 'db\.name=' $files; then
    sed -i "s/db\.port=\([^ \"]*\)/db.port=\1 db.name=$lane/" $files
  fi
done
# refuse a swapped suite that could still reach xidb (a new suite's pattern the edits above do not know)
bad=""
for d in tests/XI.Verify.*.Live; do
  files=$(cs_of "$d")
  [ -n "$files" ] && grep -q "SqlDatabase = \"$lane\" }" $files || continue
  grep -q '"xidb"' $files && bad="$bad ${d#tests/}(a \"xidb\" left)"
  if grep -qE 'ProcessStartInfo|db\.port=' $files && ! grep -q "db\.name=$lane" $files; then bad="$bad ${d#tests/}(an XI.Host child without the lane)"; fi
done
left=$(grep -l 'SqlDatabase = "xidb" }' tests/*/*.cs | wc -l)
echo "unswapped: $left${bad:+; refused:$bad}" >> "$out/summary.txt"
[ "$left" = 0 ] && [ -z "$bad" ] || { echo "live_sweep: refused (see $out/summary.txt)" >&2; cleanup; exit 4; }
dotnet build XI.sln -c Release -nodeReuse:false > "$out/build.log" 2>&1
grep -q " 0 Error(s)" "$out/build.log" || { echo "build failed" >> "$out/summary.txt"; cleanup; exit 5; }

failed=0
for d in tests/XI.Verify.*.Live; do
  s=${d#tests/}
  files=$(cs_of "$d")
  [ -n "$files" ] && grep -q "SqlDatabase = \"$lane\" }" $files || continue
  [ -z "${SUITES:-}" ] || echo "$s" | grep -qE "^XI\.Verify\.($SUITES)\.Live$" || continue
  case "$s" in XI.Verify.Battlefields.Live) echo "$s SKIPPED (never run: the standing rule, the repo's version writes the live xidb)" >> "$out/summary.txt"; continue ;; esac
  exe="tests/$s/bin/Release/net10.0/$s.exe"
  [ -x "$exe" ] || { echo "$s NO EXE" >> "$out/summary.txt"; failed=1; continue; }
  start=$(date +%s)
  timeout 2400 "$exe" 3307 > "$out/$s.log" 2>&1 < /dev/null
  code=$?
  [ "$code" = 0 ] || failed=1
  n=$(stop_children)
  [ "$n" = 0 ] || echo "$s: stopped $n leftover XI.Host child(ren)" >> "$out/summary.txt"
  last=$(grep -E "passed|RESULT" "$out/$s.log" | tail -1 | tr -d '\r')
  nfail=$(grep -cE "^\s*(\[)?FAIL" "$out/$s.log")
  echo "$s exit=$code fails=$nfail $(( $(date +%s) - start ))s | $last" >> "$out/summary.txt"
done
echo DONE >> "$out/summary.txt"
trap - INT TERM
cleanup
exit $failed
