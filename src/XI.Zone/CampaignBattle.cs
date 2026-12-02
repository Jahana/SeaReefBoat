// Quest rework C5 CO3 (campaign-battle): the decision logic of one live Crystal War battle in a Past zone. New
// behaviour from first principles (C5 design D4; there is no Lua or C++ to port).
//
// This class holds ALL of a battle's state and transitions and is pure/drivable: it does I/O only through
// ICampaignBattleHost (spawning, fort placement, broadcast messages, the outcome report), so the whole life cycle --
// start, fort placement partway, waves, end detection, the defensive / offensive / timeout outcomes -- is exercised in
// the Campaign.Live harness with a fake host. ZoneHost.CampaignBattle.cs supplies the live host that wires it to real
// mobs and SendIpc; that end-to-end path needs real players and is not harness-reachable (design section 6).
//
// End conditions ([A]; the capture F3 shows only a defensive win, A3 a loss is uncaptured):
//   Defensive (allied-held, beastmen attack the forts): allied win when every beastman (initial + all waves spawned)
//     is dead AND at least one beastman was ever actually spawned; beastman win when every real fort is destroyed
//     (after they are placed).
//   Offensive (beastman-held, allies beat the defenders then the points): allied win when every beastman defender and
//     every real fort point is down.
//   Timeout (now >= the duration cap): a beastman win -- a stalled fight favours the holding beastmen.
// Two guards keep a castless or fortless battle honest: a battle that never spawned a beastman can only end by
// timeout (never a free allied win -- CO3 fix #1), and a fort the host could not place (returns 0) is never counted
// toward the fort end-conditions (CO3 fix #7).

using System.Collections.Generic;

namespace XI.Zone
{
    public enum CampaignBattleKind { Defensive, Offensive }
    public enum CampaignBattlePhase { NotStarted, Active, Ended }
    public enum CampaignBattleResult { None, AlliedWin, BeastmenWin }

    // the I/O seam. The live host (ZoneHost) spawns real mobs and sends IPC; the test host records calls and lets the
    // test drive deaths. SpawnUnit returns the ids of the mobs it created so the battle can track their liveness.
    public interface ICampaignBattleHost
    {
        long NowMs { get; }
        // spawn a roster unit on a side (true = beastman, false = allied); return the spawned mob ids
        IEnumerable<uint> SpawnUnit(CampaignBattleData.Unit unit, bool beastman);
        // place a fortification point; return its mob id (the forts are themselves destructible mobs)
        uint PlaceFort(CampaignBattleData.Fort fort);
        void StartMessage(CampaignBattleData.Row row, CampaignBattleKind kind);
        void EndMessage(CampaignBattleData.Row row, CampaignBattleKind kind, bool alliedWin);
        void ReportOutcome(byte regionId, bool alliedWin);
        void Cleanup();
    }

    public sealed class CampaignBattle
    {
        private readonly CampaignBattleData.Row _row;
        private readonly ICampaignBattleHost _host;

        private long _startMs, _fortAtMs, _endMs;
        private readonly bool[] _waveSpawned;
        private int _wavesRemaining;

        // the live sets of tracked mob ids
        private readonly HashSet<uint> _beastmenAlive = new();  // defensive attackers / offensive defenders + waves
        private readonly HashSet<uint> _fortsAlive = new();
        private bool _fortsPlaced;        // the placement moment has passed (whether or not any fort actually placed)
        private bool _fortsReal;          // at least one real fort placed -- a skipped fort (host returns 0) is not counted (#7)
        private bool _everSpawnedEnemy;   // at least one beastman was ever spawned -- guards the auto-win branch (#1)

        public CampaignBattleKind Kind { get; }
        public CampaignBattlePhase Phase { get; private set; } = CampaignBattlePhase.NotStarted;
        public CampaignBattleResult Result { get; private set; } = CampaignBattleResult.None;
        public byte RegionId => _row.RegionId;
        public ushort ZoneId => _row.ZoneId;
        public bool FortsPlaced => _fortsPlaced;
        public int BeastmenAlive => _beastmenAlive.Count;
        public int FortsAlive => _fortsAlive.Count;

        public CampaignBattle(CampaignBattleData.Row row, CampaignBattleKind kind, ICampaignBattleHost host)
        {
            _row = row;
            Kind = kind;
            _host = host;
            _waveSpawned = new bool[row.Waves?.Length ?? 0];
            _wavesRemaining = _waveSpawned.Length;
        }

        public void Tick(long nowMs)
        {
            switch (Phase)
            {
                case CampaignBattlePhase.NotStarted: Start(nowMs); break;
                case CampaignBattlePhase.Active: Advance(nowMs); break;
            }
        }

        // the world cleared the battle flag (a tally, a GM, or the world's own liveness net already resolved it): tear
        // the field down without reporting an outcome of our own -- the world has already decided it.
        public void Abort()
        {
            if (Phase == CampaignBattlePhase.Ended) return;
            Phase = CampaignBattlePhase.Ended;
            _host.Cleanup();
        }

        // a tracked mob died: drop it from whichever live set it is in, then re-evaluate at the next Tick
        public void NotifyMobKilled(uint mobId)
        {
            _beastmenAlive.Remove(mobId);
            _fortsAlive.Remove(mobId);
        }

        private void Start(long nowMs)
        {
            _startMs = nowMs;
            _fortAtMs = nowMs + _row.FortDelaySeconds * 1000L;
            _endMs = nowMs + _row.DurationSeconds * 1000L;
            Phase = CampaignBattlePhase.Active;

            _host.StartMessage(_row, Kind);

            // defensive: the allied nation defends, the beastmen attack. offensive: the beastmen hold (defenders), the
            // allied nation attacks. Either way the beastman roster is the side whose death the allies drive toward.
            SpawnSide(_row.Allied, beastman: false);
            SpawnSide(_row.Beastmen, beastman: true);
        }

        private void Advance(long nowMs)
        {
            // place the four forts partway through (F3: ~4 min in, not at the start)
            if (!_fortsPlaced && nowMs >= _fortAtMs)
            {
                if (_row.Forts != null)
                    foreach (var f in _row.Forts)
                    {
                        uint id = _host.PlaceFort(f);                 // 0 => the fort mob was not in the zone (skipped)
                        if (id != 0) { _fortsAlive.Add(id); _fortsReal = true; }
                    }
                _fortsPlaced = true;
            }

            // spawn each due wave once
            for (int i = 0; i < _waveSpawned.Length; i++)
            {
                if (_waveSpawned[i]) continue;
                var w = _row.Waves[i];
                if (nowMs < _startMs + w.DelaySeconds * 1000L) continue;
                SpawnSide(w.Units, beastman: true);
                _waveSpawned[i] = true;
                _wavesRemaining--;
            }

            // timeout: a stalled fight is an allied loss ([A])
            if (nowMs >= _endMs) { End(alliedWin: false); return; }

            bool allWavesIn = _wavesRemaining == 0;
            if (Kind == CampaignBattleKind.Defensive)
            {
                // allies win once every attacker (initial + all waves) is dead -- but only if a beastman was ever
                // actually spawned, so an empty cast can never hand out a win for a fight no one had (#1)
                if (allWavesIn && _everSpawnedEnemy && _beastmenAlive.Count == 0) { End(alliedWin: true); return; }
                // the beastmen win once every real fort is destroyed; a skipped (0) fort is not counted (#7)
                if (_fortsReal && _fortsAlive.Count == 0) { End(alliedWin: false); return; }
            }
            else
            {
                // allies win once the defenders and every real fort are down (a real fort must have been placed first)
                if (allWavesIn && _everSpawnedEnemy && _beastmenAlive.Count == 0 && _fortsReal && _fortsAlive.Count == 0)
                    { End(alliedWin: true); return; }
            }
        }

        private void SpawnSide(CampaignBattleData.Unit[] roster, bool beastman)
        {
            if (roster == null) return;
            foreach (var u in roster)
                foreach (var id in _host.SpawnUnit(u, beastman))
                    if (beastman) { _beastmenAlive.Add(id); _everSpawnedEnemy = true; }
        }

        private void End(bool alliedWin)
        {
            Phase = CampaignBattlePhase.Ended;
            Result = alliedWin ? CampaignBattleResult.AlliedWin : CampaignBattleResult.BeastmenWin;
            _host.EndMessage(_row, Kind, alliedWin);
            _host.ReportOutcome(_row.RegionId, alliedWin);
            _host.Cleanup();
        }
    }
}
