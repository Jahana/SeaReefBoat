// Quest rework C5 CO2 (campaign-world): the world server's side of the Crystal War campaign, in place of the
// NullWorldSystem that WorldSystems.Campaign held. New behaviour from first principles (C5 design D4; there is no Lua
// or C++ to port), modelled on ConquestSystem.cs.
//
// One world process owns the one campaign simulation: the weekly tally (Monday 00:00 JST), the battle scheduler at the
// R4 rates, and (in CO2) phantom battles. After every change it broadcasts the whole state to the map processes inside
// ipc::CampaignEvent(W2M_BroadcastState); each map replaces its cache and refreshes its chars, so every process stays
// in step (this fixes G7, where each map read campaign_map once and drifted apart with more than one process). A live
// battle -- real mobs and players in a Past zone -- is CO3; CO2 leaves the explicit StartBattle / EndBattle(win) /
// Tally seam for it and marks the harness statements (design section 7) as CO3's.

using System;
using System.Collections.Generic;
using XI.Ipc;
using XI.Login;
using XI.Persistence;

namespace XI.World
{
    public sealed class CampaignSystem : IWorldSystem
    {
        private const long MsPerDay = 24L * 3_600_000L;

        private readonly IDatabase _db;
        private readonly Action<IIpcMessage> _broadcast; // IpcServer::broadcastMessage
        private readonly CampaignWorldSettings _settings;
        private readonly Func<double> _rng;              // [0, 1); injected so the scheduler is testable
        private readonly Action<string> _log;

        // when each region's current battle is due to end (unix ms), for the scheduler's phantom path
        private readonly Dictionary<byte, long> _battleEnd = new();
        private long _lastScheduleMs; // the previous ScheduleTick's clock; 0 until the first call sets the baseline

        // CO3: regions whose battle a map is running live (a real fight with players), with the deadline the liveness
        // net force-ends it at if no outcome is reported (LiveBattleTimeoutMs past the claim). The scheduler yields the
        // phantom timer for a live region; the map reports the real outcome via M2W_BattleResolved.
        private readonly Dictionary<byte, long> _liveBattles = new();

        public CampaignSystem(IDatabase db, Action<IIpcMessage> broadcast, CampaignWorldSettings settings = null,
                              Func<double> rng = null, Action<string> log = null)
        {
            _db = db;
            _broadcast = broadcast;
            _settings = settings ?? new CampaignWorldSettings();
            var rand = rng == null ? new Random() : null;
            _rng = rng ?? (() => rand.NextDouble());
            _log = log ?? (_ => { });
        }

        void IWorldSystem.HandleMessage(byte messageType, IppPayload message) => HandleMessage(messageType, message);

        // ipc::CampaignEvent from a map: the GM / harness "run the tally now" path (M2W_GM_Tally), like conquest's
        // M2W_GM_WeeklyUpdate. W2M_BroadcastState is world -> map, so it is not handled here.
        public bool HandleMessage(byte messageType, IppPayload message)
        {
            switch ((CampaignMessage)messageType)
            {
                case CampaignMessage.M2W_GM_Tally:
                    UpdateWeekCampaign();
                    return true;
                case CampaignMessage.M2W_BattleResolved:
                    // [regionId, status]: CO3's live battle in a Past zone reports itself to the world.
                    if (message.Payload == null || message.Payload.Length < 2)
                    {
                        _log($"Campaign M2W_BattleResolved: short payload from {message.Ipp}");
                        return false;
                    }
                    HandleBattleResolved(message.Payload[0], (CampaignBattleStatus)message.Payload[1]);
                    return true;
                default:
                    _log($"Message: unknown campaign type message received: {messageType} from {message.Ipp}");
                    return false;
            }
        }

        // --- the weekly tally -----------------------------------------------------------------------------------------

        // Monday 00:00 JST (TimeServer drives it at TallyWeekday / TallyHour). Each of the 20 frontline regions goes to
        // the side with the strictly highest influence; a tie keeps the owner (Q3 (a), TieKeepsOwner) or, with it off,
        // goes to the beastmen (Q3 (b)). Heroism resets to 0 on the frontline (R7). Influence does NOT reset (unlike
        // conquest's UpdateWeekConquest, per R7). Then the whole state is broadcast with the tallied flag, so the maps
        // tell chars in the Past zones.
        public void UpdateWeekCampaign()
        {
            var regions = LoadRegions();
            if (regions.Count == 0) _log("UpdateWeekCampaign: no campaign_map rows returned");

            foreach (var r in regions)
            {
                if (!CampaignRegions.IsFrontline(r.Id)) continue;

                byte control = TallyControl(r);
                LoginDb.PreparedStmt(_db, "UPDATE campaign_map SET nation = ?, heroism = 0 WHERE id = ?", control, r.Id);
            }

            // The tallied flag tells the maps to show chars in the Past zones the results message; TallyMessage [A] gates
            // it (default on = retail intent). The state itself is broadcast either way, so every process stays in step.
            Broadcast(tallied: _settings.TallyMessage);
        }

        // the side with the strictly highest influence among the three nations and the beastmen; on a tie, the current
        // owner (TieKeepsOwner) or the beastmen
        private byte TallyControl(in CampaignRegionRow r)
        {
            Span<int> inf = stackalloc int[4] { r.InfluenceSandoria, r.InfluenceBastok, r.InfluenceWindurst, r.InfluenceBeastman };
            int best = 0;
            for (int i = 1; i < 4; i++) if (inf[i] > inf[best]) best = i;

            int tiedAtTop = 0;
            for (int i = 0; i < 4; i++) if (inf[i] == inf[best]) tiedAtTop++;

            if (tiedAtTop > 1)
                return _settings.TieKeepsOwner ? r.Nation : CampaignControl.Beastmen;

            return CampaignControl.OfSide(best);
        }

        // --- battles --------------------------------------------------------------------------------------------------

        // The scheduler: called every world tick. Each frontline region not already in a battle has a small chance to
        // start one, at the R4 rate (the midpoint of [min, max] battles a day); every battle whose length has elapsed
        // ends. One broadcast covers the tick, at the end, when anything changed.
        public void ScheduleTick(long nowMs)
        {
            // CO3 fix #6: a Live claim can arrive before the first ScheduleTick, when there is no real clock yet
            // (_lastScheduleMs == 0). Such a claim is parked with a sentinel deadline of 0; anchor it to THIS tick's
            // real clock here, so its liveness net is measured from now rather than from an absolute timeout past 0.
            if (_liveBattles.Count != 0)
            {
                List<byte> pending = null;
                foreach (var kv in _liveBattles) if (kv.Value == 0) (pending ??= new List<byte>()).Add(kv.Key);
                if (pending != null) foreach (var id in pending) _liveBattles[id] = nowMs + _settings.LiveBattleTimeoutMs;
            }

            if (_lastScheduleMs == 0) { _lastScheduleMs = nowMs; return; }
            long elapsed = nowMs - _lastScheduleMs;
            _lastScheduleMs = nowMs;
            if (elapsed <= 0) return;

            bool changed = false;

            // CO3: a live battle whose liveness net has expired (the map claimed it live then went silent -- crash or
            // an emptied zone) is force-ended as a beastman win so the flag cannot hang. A live region never falls to
            // the phantom end-loop below.
            var timedOut = new List<byte>();
            foreach (var kv in _liveBattles) if (nowMs >= kv.Value) timedOut.Add(kv.Key);
            foreach (var id in timedOut) { EndBattleInternal(id, alliedWin: false, broadcast: false); changed = true; }

            // end the phantom battles whose length has elapsed -- but YIELD a region a map is running live (CO3): its
            // real fight, not the phantom timer, decides when it ends.
            var ending = new List<byte>();
            foreach (var kv in _battleEnd) if (nowMs >= kv.Value && !_liveBattles.ContainsKey(kv.Key)) ending.Add(kv.Key);
            foreach (var id in ending) { EndBattleInternal(id, DrawOutcome(), broadcast: false); changed = true; }

            // start new battles: per region, p = (battles a day) * elapsed / day
            double perDay = (_settings.BattlesPerDayMin + _settings.BattlesPerDayMax) / 2.0;
            double p = perDay * elapsed / MsPerDay;
            for (byte id = 0; id < CampaignRegions.Count; id++)
            {
                // R4 ([R]): never a battle on r25 (CanBattle excludes it); only "rarely" on r23/r24 (damped rate).
                if (!CampaignRegions.CanBattle(id) || _battleEnd.ContainsKey(id)) continue;
                double rp = CampaignRegions.IsRareBattle(id) ? p * _settings.RareBattleFactor : p;
                if (_rng() < rp) { StartBattleInternal(id, nowMs, broadcast: false); changed = true; }
            }

            if (changed) Broadcast(tallied: false);
        }

        // Start a battle in a frontline region: set the flag and record when it ends (a length drawn over the observed
        // range). Public for the CO3 seam and the tests.
        public void StartBattle(byte regionId, long nowMs) => StartBattleInternal(regionId, nowMs, broadcast: true);

        private void StartBattleInternal(byte regionId, long nowMs, bool broadcast)
        {
            // R4 ([R]): the battle flag is never set on the cities, the strongholds or r25 (CanBattle rules them out).
            // This also guards the CO3 seam's StartBattle(regionId, nowMs) from ever flagging the Throne Room.
            if (!CampaignRegions.CanBattle(regionId)) return;
            LoginDb.PreparedStmt(_db, "UPDATE campaign_map SET isbattle = 1 WHERE id = ?", regionId);
            _battleEnd[regionId] = nowMs + BattleLengthMs();
            if (broadcast) Broadcast(tallied: false);
        }

        // End a battle, drawing its outcome (the phantom path: no players, so the result is simulated). Public for the
        // CO3 seam and the tests.
        public void EndBattle(byte regionId) => EndBattleInternal(regionId, DrawOutcome(), broadcast: true);

        // End a battle with an explicit outcome. This is the seam CO3's live battle calls once its fight is resolved.
        public void EndBattle(byte regionId, bool alliedWin) => EndBattleInternal(regionId, alliedWin, broadcast: true);

        // CO3: a map claims a battle live (its Past zone has players and a real fight is running), so the world yields
        // the phantom end-timer for it until the map reports the outcome. The liveness net (LiveBattleTimeoutMs) force-
        // ends it if the map goes silent. A region not already flagged is flagged here, so a live claim always holds a
        // real battle (CanBattle-guarded like the scheduler). Public for the CO3 seam and the tests.
        public void MarkBattleLive(byte regionId, long nowMs)
        {
            if (!CampaignRegions.CanBattle(regionId)) return;
            if (!_battleEnd.ContainsKey(regionId)) StartBattleInternal(regionId, nowMs, broadcast: true);
            // CO3 fix #6: with no clock yet (a Live claim before the first ScheduleTick, nowMs == _lastScheduleMs == 0)
            // anchoring to 0 would make the deadline an absolute LiveBattleTimeoutMs and force-end the battle on the
            // second tick. Park the sentinel 0 instead; the next ScheduleTick anchors it to a real clock.
            _liveBattles[regionId] = nowMs > 0 ? nowMs + _settings.LiveBattleTimeoutMs : 0;
        }

        // CO3: a map reports the real outcome of its live battle. Clears the live claim and applies the CO2 deltas
        // (EndBattle), replacing the phantom draw for that region. Public for the CO3 seam and the tests.
        public void ResolveLiveBattle(byte regionId, bool alliedWin)
        {
            // CO3 fix #5: a resolve only applies to a region that is actually in a battle. A stray or duplicate resolve
            // -- a second report after the liveness net already force-ended the fight, or an outcome for a region that
            // was never battling -- must NOT re-apply the win/loss deltas. The phantom scheduler path only ever resolves
            // regions it is tracking (_battleEnd), so this guard leaves it untouched.
            if (!_battleEnd.ContainsKey(regionId) && !_liveBattles.ContainsKey(regionId))
            {
                _log($"Campaign resolve for region {regionId}: not in a battle, ignored");
                return;
            }
            EndBattleInternal(regionId, alliedWin, broadcast: true);
        }

        // M2W_BattleResolved dispatch: Live marks the region live (so the scheduler yields); a win/loss resolves it.
        // The world has no clock of its own in HandleMessage, so a Live claim's net deadline is measured from the last
        // ScheduleTick's clock (the scheduler runs every world tick).
        private void HandleBattleResolved(byte regionId, CampaignBattleStatus status)
        {
            switch (status)
            {
                case CampaignBattleStatus.Live: MarkBattleLive(regionId, _lastScheduleMs); break;
                case CampaignBattleStatus.AlliedWin: ResolveLiveBattle(regionId, alliedWin: true); break;
                case CampaignBattleStatus.BeastmenWin: ResolveLiveBattle(regionId, alliedWin: false); break;
                default: _log($"Campaign M2W_BattleResolved: unknown status {status} for region {regionId}"); break;
            }
        }

        // Q5 ([A], the captures show only the direction R5-R7): an allied win raises the region's heroism and its
        // nation's influence; a loss costs a percent of fortifications and gives the beastmen influence.
        private void EndBattleInternal(byte regionId, bool alliedWin, bool broadcast)
        {
            if (!CampaignRegions.IsFrontline(regionId)) return;
            _battleEnd.Remove(regionId);
            _liveBattles.Remove(regionId); // CO3: the live claim (if any) is settled once the battle ends

            var r = LoadRegion(regionId);
            LoginDb.PreparedStmt(_db, "UPDATE campaign_map SET isbattle = 0 WHERE id = ?", regionId);
            if (r == null) { if (broadcast) Broadcast(tallied: false); return; }

            var row = r.Value;
            int side = CampaignRegions.NationSideOf(regionId);
            if (alliedWin)
            {
                int heroism = Math.Clamp(row.Heroism + _settings.BattleWinHeroism, 0, _settings.HeroismCap);
                LoginDb.PreparedStmt(_db, "UPDATE campaign_map SET heroism = ? WHERE id = ?", (byte)heroism, regionId);
                if (side >= 0)
                    AddInfluence(regionId, row, NationInfluenceColumn(side), NationInfluence(row, side), _settings.BattleWinInfluence);
            }
            else
            {
                int fort = Math.Max(0, row.Fortifications - row.Fortifications * _settings.BattleLossFortificationsPct / 100);
                LoginDb.PreparedStmt(_db, "UPDATE campaign_map SET current_fortifications = ? WHERE id = ?", (ushort)fort, regionId);
                AddInfluence(regionId, row, "influence_beastman", row.InfluenceBeastman, _settings.BattleLossInfluence);
            }

            if (broadcast) Broadcast(tallied: false);
        }

        private void AddInfluence(byte regionId, in CampaignRegionRow row, string column, int current, int delta)
        {
            int next = Math.Clamp(current + delta, 0, _settings.InfluenceCap);
            LoginDb.PreparedStmt(_db, $"UPDATE campaign_map SET {column} = ? WHERE id = ?", (byte)next, regionId);
        }

        private static string NationInfluenceColumn(int side) => side switch
        {
            0 => "influence_sandoria",
            1 => "influence_bastok",
            2 => "influence_windurst",
            _ => "influence_beastman",
        };

        private static int NationInfluence(in CampaignRegionRow r, int side) => side switch
        {
            0 => r.InfluenceSandoria,
            1 => r.InfluenceBastok,
            2 => r.InfluenceWindurst,
            _ => r.InfluenceBeastman,
        };

        private bool DrawOutcome() => _rng() < 0.5; // the phantom outcome; CO3 resolves a real fight instead

        // a battle's length in ms: uniform over [min, max] minutes (the median when they coincide). The shape is [A].
        private long BattleLengthMs()
        {
            double min = _settings.BattleMinutesMin, max = _settings.BattleMinutesMax;
            double minutes = max > min ? min + _rng() * (max - min) : _settings.BattleMinutesMedian;
            return (long)(minutes * 60_000.0);
        }

        // --- army drift (R11, [A]) ------------------------------------------------------------------------------------

        // The armies' standing drifts over the days (R11), but the rule is unknown. At ArmyDriftStep 0 (the default)
        // this is a no-op placeholder; a later increment gives it a real rule. CO2 never changes campaign_nation.
        public void DriftArmies()
        {
            if (_settings.ArmyDriftStep == 0) return;
            // intentionally not implemented in CO2 (see CampaignWorldSettings.ArmyDriftStep)
        }

        // --- a direct seam for the harness / tests --------------------------------------------------------------------

        // Set a region's control (campaign_map.nation), then broadcast. The explicit seam a GM or a test uses.
        public void SetRegionControl(byte regionId, byte control)
        {
            LoginDb.PreparedStmt(_db, "UPDATE campaign_map SET nation = ? WHERE id = ?", control, regionId);
            Broadcast(tallied: false);
        }

        // Set a region's four influence bytes (capped), then broadcast.
        public void SetRegionInfluence(byte regionId, int sandoria, int bastok, int windurst, int beastman)
        {
            int cap = _settings.InfluenceCap;
            LoginDb.PreparedStmt(_db,
                "UPDATE campaign_map SET influence_sandoria = ?, influence_bastok = ?, influence_windurst = ?, influence_beastman = ? WHERE id = ?",
                (byte)Math.Clamp(sandoria, 0, cap), (byte)Math.Clamp(bastok, 0, cap),
                (byte)Math.Clamp(windurst, 0, cap), (byte)Math.Clamp(beastman, 0, cap), regionId);
            Broadcast(tallied: false);
        }

        // --- broadcast + load -----------------------------------------------------------------------------------------

        // W2M_BroadcastState: the whole campaign state (all 26 regions and 7 armies) read fresh from the DB.
        private void Broadcast(bool tallied)
        {
            if (_broadcast == null) return;
            _broadcast(new CampaignEvent
            {
                TypeField = (byte)CampaignMessage.W2M_BroadcastState,
                Payload = BuildState(tallied).ToBytes(),
            });
        }

        public CampaignStateUpdate BuildState(bool tallied) =>
            new CampaignStateUpdate { Tallied = tallied, Regions = LoadRegions(), Armies = LoadArmies() };

        private List<CampaignRegionRow> LoadRegions()
        {
            var rset = LoginDb.PreparedStmt(_db,
                "SELECT id, isbattle, nation, heroism, influence_sandoria, influence_bastok, influence_windurst, " +
                "influence_beastman, current_fortifications, current_resources, max_fortifications, max_resources " +
                "FROM campaign_map ORDER BY id");
            var list = new List<CampaignRegionRow>();
            if (rset != null && rset.RowsCount() != 0)
                while (rset.Next()) list.Add(ReadRegion(rset));
            return list;
        }

        private CampaignRegionRow? LoadRegion(byte regionId)
        {
            var rset = LoginDb.PreparedStmt(_db,
                "SELECT id, isbattle, nation, heroism, influence_sandoria, influence_bastok, influence_windurst, " +
                "influence_beastman, current_fortifications, current_resources, max_fortifications, max_resources " +
                "FROM campaign_map WHERE id = ?", regionId);
            if (rset == null || rset.RowsCount() == 0 || !rset.Next()) return null;
            return ReadRegion(rset);
        }

        private static CampaignRegionRow ReadRegion(ResultSet r) => new CampaignRegionRow
        {
            Id = (byte)r.Get<uint>("id"),
            Battle = r.Get<uint>("isbattle") != 0,
            Nation = (byte)r.Get<uint>("nation"),
            Heroism = (byte)r.Get<uint>("heroism"),
            InfluenceSandoria = (byte)r.Get<uint>("influence_sandoria"),
            InfluenceBastok = (byte)r.Get<uint>("influence_bastok"),
            InfluenceWindurst = (byte)r.Get<uint>("influence_windurst"),
            InfluenceBeastman = (byte)r.Get<uint>("influence_beastman"),
            Fortifications = (ushort)r.Get<uint>("current_fortifications"),
            Resources = (ushort)r.Get<uint>("current_resources"),
            MaxFortifications = (ushort)r.Get<uint>("max_fortifications"),
            MaxResources = (ushort)r.Get<uint>("max_resources"),
        };

        private List<CampaignArmyRow> LoadArmies()
        {
            var rset = LoginDb.PreparedStmt(_db, "SELECT reconnaissance, morale, prosperity FROM campaign_nation ORDER BY id ASC");
            var list = new List<CampaignArmyRow>();
            if (rset != null && rset.RowsCount() != 0)
                while (rset.Next())
                    list.Add(new CampaignArmyRow
                    {
                        Reconnaissance = (byte)rset.Get<uint>("reconnaissance"),
                        Morale = (byte)rset.Get<uint>("morale"),
                        Prosperity = (byte)rset.Get<uint>("prosperity"),
                    });
            return list;
        }
    }
}
