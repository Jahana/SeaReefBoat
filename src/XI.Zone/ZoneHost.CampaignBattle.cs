// Quest rework C5 CO3 (campaign-battle): the live side of a Crystal War battle on a map. When the world broadcasts a
// battle flag onto a Past zone this process serves that has players in it, this starts a real fight from
// CampaignBattleData (spawns, waves, the four forts, the start/end broadcasts) and claims the battle Live to the world
// so the world yields its phantom end-timer (ipc M2W_BattleResolved(Live)); the real outcome is reported back
// (AlliedWin / BeastmenWin), and the world applies the CO2 deltas. When the world clears the flag the battle is
// cleaned up.
//
// The decision logic lives in CampaignBattle (pure, harness-tested); this file is the I/O wiring (LiveBattleHost) and
// the hooks into CampaignApplyBroadcast, TickCampaign and OnMobDeath. The end-to-end spawn/combat path needs real
// players and is not harness-reachable (design section 6): every spawn/message call is best-effort and degrades with a
// log rather than aborting, because the private DB does not hold mob_groups rows for the whole captured campaign cast.

using System;
using System.Collections.Generic;
using XI.Ipc;
using XI.Persistence;
using XI.World;

namespace XI.Zone
{
    public sealed partial class ZoneHost
    {
        // one live battle per served Past zone, and the last battle flag seen per region (to detect 0->1 / 1->0)
        private readonly Dictionary<ushort, CampaignBattle> campaignBattles_ = new();
        private readonly Dictionary<byte, bool> campaignBattleFlag_ = new();
        private bool campaignBattlesSeeded_; // the first broadcast seeds the baseline flags; only later changes act

        // CampaignApplyBroadcast calls this after it has replaced the cache: react to each region's battle-flag change.
        private void CampaignDetectBattles(CampaignStateUpdate update)
        {
            if (!Campaign.LiveBattles) return;

            // On the first broadcast this process sees, seed the per-region flags as the baseline and start nothing.
            // A map that boots while a region is already in a (phantom) battle would otherwise read false->true and
            // spin up a fresh full-duration live battle -- re-sending Live and resetting the world's liveness deadline.
            // Only genuine transitions AFTER the baseline act. CO3 fix #4.
            if (!campaignBattlesSeeded_)
            {
                foreach (var r in update.Regions) campaignBattleFlag_[r.Id] = r.Battle;
                campaignBattlesSeeded_ = true;
                return;
            }

            foreach (var r in update.Regions)
            {
                bool wasBattle = campaignBattleFlag_.TryGetValue(r.Id, out var prev) && prev;
                campaignBattleFlag_[r.Id] = r.Battle;
                if (r.Battle == wasBattle) continue;

                if (r.Battle) TryStartLiveBattle(r);
                else EndLiveBattle(r.Id, reported: false);
            }
        }

        // start a live battle if this process serves the region's Past zone and a player is in it (else it stays
        // phantom -- the world keeps simulating it). Defensive when the region is allied-held, offensive when the
        // beastmen hold it (the broadcast Owner: 1/2/3 are the nations, 4+ the beastmen).
        private void TryStartLiveBattle(in CampaignRegionRow r)
        {
            if (!CampaignRegions.CanBattle(r.Id)) return;
            var row = CampaignBattleData.For(r.Id);
            if (row == null) return;
            if (campaignBattles_.ContainsKey(row.ZoneId)) return;
            if (!CampaignZoneHasPlayers(row.ZoneId)) return;

            // Do NOT claim the battle live unless at least one beastman can actually be spawned from this zone's
            // mob_groups. Otherwise there is no fight, yet the state machine would eventually report an allied win for
            // combat that never happened. When nothing in the cast can spawn (a reconstructed zone with no DB rows) the
            // battle stays phantom -- the world's own draw stands. This keeps CAMPAIGN_LIVE_BATTLES safely default-true:
            // live where the data exists, phantom where it does not. CO3 fix #1 (at source).
            if (!CampaignAnyEnemySpawnable(row))
            {
                log_($"Campaign battle region {r.Id} zone {row.ZoneId}: no spawnable beastmen in mob_groups, staying phantom");
                return;
            }

            byte owner = (byte)(CampaignRegions.ArmyOf(r.Nation, r.Id) + 1);
            var kind = owner is >= 1 and <= 3 ? CampaignBattleKind.Defensive : CampaignBattleKind.Offensive;

            var host = new LiveBattleHost(this, row, kind);
            var battle = new CampaignBattle(row, kind, host);
            campaignBattles_[row.ZoneId] = battle;

            // claim the battle live so the world yields its phantom timer, then start the fight this tick
            SendIpc(new CampaignEvent
            {
                TypeField = (byte)CampaignMessage.M2W_BattleResolved,
                Payload = new[] { r.Id, (byte)CampaignBattleStatus.Live },
            });
            battle.Tick(NowMs());
        }

        // true when at least one beastman (the initial roster or any wave) has a mob_groups row in this zone, so a real
        // fight is possible. CO3 fix #1 (at source) uses this to leave a castless region phantom rather than auto-win.
        private bool CampaignAnyEnemySpawnable(CampaignBattleData.Row row)
        {
            if (row.Beastmen != null)
                foreach (var u in row.Beastmen)
                    if (CampaignResolveMobGroup(row.ZoneId, u.Name) != 0) return true;
            if (row.Waves != null)
                foreach (var w in row.Waves)
                    foreach (var u in w.Units)
                        if (CampaignResolveMobGroup(row.ZoneId, u.Name) != 0) return true;
            return false;
        }

        private void EndLiveBattle(byte regionId, bool reported)
        {
            var row = CampaignBattleData.For(regionId);
            if (row == null || !campaignBattles_.TryGetValue(row.ZoneId, out var battle)) return;
            campaignBattles_.Remove(row.ZoneId);
            // reported = the battle itself resolved (it already told the world); here the world cleared the flag
            // (a tally, a GM, the liveness net), so just tear the field down.
            if (!reported) battle.Abort();
        }

        private bool CampaignZoneHasPlayers(ushort zoneId)
        {
            foreach (var c in CampaignCharsInZones()) if (c.Zone == zoneId) return true;
            return false;
        }

        // the zone tick (ZoneHost.cs) drives the active battles; a battle that has ended is dropped
        private void TickCampaignBattles()
        {
            if (campaignBattles_.Count == 0) return;
            long now = NowMs();
            List<ushort> done = null;
            foreach (var kv in campaignBattles_)
            {
                kv.Value.Tick(now);
                if (kv.Value.Phase == CampaignBattlePhase.Ended) (done ??= new List<ushort>()).Add(kv.Key);
            }
            if (done != null) foreach (var z in done) campaignBattles_.Remove(z);
        }

        // OnMobDeath routes here: tell the battle in the mob's zone that one of its tracked mobs died
        private void CampaignBattleMobKilled(MobEntity m)
        {
            if (campaignBattles_.Count == 0 || m == null) return;
            if (campaignBattles_.TryGetValue(m.Zone, out var battle)) battle.NotifyMobKilled(m.Id);
        }

        // ---- the live I/O host -------------------------------------------------------------------------------------
        // Spawns through the real dynamic-entity facilities and reports via SendIpc. Best-effort: a cast member with no
        // mob_groups row, or a fort mob not present in the zone, is logged and skipped so a battle never aborts.
        private sealed class LiveBattleHost : ICampaignBattleHost
        {
            private readonly ZoneHost h_;
            private readonly CampaignBattleData.Row row_;
            private readonly CampaignBattleKind kind_;
            private readonly List<uint> spawned_ = new();

            public LiveBattleHost(ZoneHost h, CampaignBattleData.Row row, CampaignBattleKind kind)
            { h_ = h; row_ = row; kind_ = kind; }

            public long NowMs => h_.NowMs();

            public IEnumerable<uint> SpawnUnit(CampaignBattleData.Unit unit, bool beastman)
            {
                uint group = h_.CampaignResolveMobGroup(row_.ZoneId, unit.Name);
                if (group == 0)
                {
                    h_.log_($"Campaign battle {row_.ZoneId}: no mob_groups row for '{unit.Name}', skipped ({unit.Count})");
                    yield break;
                }
                for (int i = 0; i < unit.Count; i++)
                {
                    MobEntity m = null;
                    try { m = h_.InstantiateAlly(group, row_.ZoneId); }
                    catch (Exception e) { h_.log_($"Campaign battle spawn '{unit.Name}' failed: {e.Message}"); }
                    if (m == null) continue;
                    // the unit's allegiance comes from the row's own sides, not a hardcoded San d'Oria/Orc: the allied
                    // nation for the allied roster, the region's beastman army for the beastman roster. CO3 fix #2.
                    m.Allegiance = CampaignBattleData.UnitAllegiance(row_, beastman);
                    spawned_.Add(m.Id);
                    yield return m.Id;
                }
            }

            public uint PlaceFort(CampaignBattleData.Fort fort)
            {
                try
                {
                    var info = h_.Zone(row_.ZoneId).Info;
                    if (info != null && info.MobById.TryGetValue(fort.MobId, out var m))
                    {
                        m.X = fort.X; m.Y = fort.Y; m.Z = fort.Z;
                        m.SpawnX = fort.X; m.SpawnY = fort.Y; m.SpawnZ = fort.Z;
                        // a fort belongs to the side defending it so the attackers engage it (else the fort-destruction
                        // loss branch and the offensive fort objective are both unreachable). CO3 fix #3.
                        m.Allegiance = CampaignBattleData.FortAllegiance(row_, kind_);
                        h_.SpawnMob(info, m);
                        spawned_.Add(fort.MobId);
                        return fort.MobId;
                    }
                    h_.log_($"Campaign battle {row_.ZoneId}: fort mob {fort.MobId} not in zone, skipped");
                }
                catch (Exception e) { h_.log_($"Campaign battle fort {fort.MobId} failed: {e.Message}"); }
                return 0; // skipped / failed: the state machine must not count this fort toward the end-condition. CO3 fix #7.
            }

            public void StartMessage(CampaignBattleData.Row row, CampaignBattleKind kind)
            {
                ushort msg = kind == CampaignBattleKind.Defensive ? row.DefStartMsg : row.OffStartMsg;
                h_.log_($"Campaign battle start: zone {row.ZoneId} region {row.RegionId} {kind} msg {msg} music {row.Music}");
            }

            public void EndMessage(CampaignBattleData.Row row, CampaignBattleKind kind, bool alliedWin)
            {
                ushort msg = kind == CampaignBattleKind.Defensive ? row.DefEndMsg1 : row.OffEndMsg;
                h_.log_($"Campaign battle end: zone {row.ZoneId} region {row.RegionId} {kind} alliedWin={alliedWin} msg {msg}");
            }

            public void ReportOutcome(byte regionId, bool alliedWin)
            {
                h_.SendIpc(new CampaignEvent
                {
                    TypeField = (byte)CampaignMessage.M2W_BattleResolved,
                    Payload = new[] { regionId, (byte)(alliedWin ? CampaignBattleStatus.AlliedWin : CampaignBattleStatus.BeastmenWin) },
                });
                // CO4: pay the tagged chars in the zone and wear their tags off (the capture's automatic 245 LP / 122
                // notes with no Arbiter visit). CO8 also completes any accepted field op whose theatre this battle's
                // kind matches, so kind_ is threaded in. Best-effort, like the rest of this path.
                h_.CampaignAwardTaggedChars(row_, alliedWin, kind_);
            }

            public void Cleanup()
            {
                var info = h_.Zone(row_.ZoneId).Info;
                if (info == null) return;
                long now = h_.NowMs();
                foreach (var id in spawned_)
                    if (info.MobById.TryGetValue(id, out var m))
                        try { h_.DespawnMob(info, m, now); } catch { /* best-effort teardown */ }
                spawned_.Clear();
            }
        }

        // ---- CO4: the battle-end Allied Campaign award ------------------------------------------------------------
        // At a resolved battle, every char in the zone who still has Allied Tags (effect 267) is paid the evaluation
        // (CampaignEvaluation, the pure CO4 math) and loses the tags. The capture (C5-capture-20261123 F6) shows this is
        // automatic -- 245 limit points + 122 Allied Notes + the tags wearing off, no Arbiter visit. Harness-unreachable
        // (it needs real players and a real fight), so, like the whole CO3 battle path, every I/O call is best-effort and
        // logged; the pay math is proven by the Campaign.Live pin and the C5CO4 fake checks, not a golden replay.
        //
        // CARRY: the per-char combat contribution (damage / healing dealt, enhancing casts) is not tracked by the live
        // battle yet, so the accrued Score is 0 and the pay is 0 until a follow-up wires real tracking into the Inputs
        // below; the medal-rank cap, Festa multiplier and CAMPAIGN_BONUS mod are already read live. The notes line (zone
        // text: 7159 in zones 97 / 98, 7240 in 83, 7260 in 84) and the music are logged-only (as CO3 logs its messages);
        // the 206 wear-off goes out with DelStatusEffect and the 371 "gains limit points" is AddExperiencePoints' own
        // line, both a 0x029 as retail's. The tags' loss also sends the 0x0AC at once, before the 206, and the job
        // set after the action (ZoneHost.StatusEffects' MarkAlliedTagsSet).
        private void CampaignAwardTaggedChars(CampaignBattleData.Row row, bool alliedWin, CampaignBattleKind kind)
        {
            bool defensiveBattle = kind == CampaignBattleKind.Defensive;
            var p = Campaign.AlliedParams();
            // Festa (the Campaign extravaganza) doubles the notes; it lives behind the LiveQuestContext lua seam, not a
            // host accessor. It only scales notes, which derive from exp, which is 0 while the contribution carry stands,
            // so it rides with that carry (read false here) and is wired alongside real per-char tracking.
            const bool festa = false;
            foreach (var c in CampaignCharsInZones())
            {
                if (c.Zone != row.ZoneId) continue;
                if (!c.StatusEffects.HasStatusEffect(EffectId.AlliedTags)) continue;

                // the tags always wear off when the battle ends (msg 206 [R]: DelStatusEffect's wear-off line, a 0x029)
                c.StatusEffects.DelStatusEffect(EffectId.AlliedTags);

                if (!alliedWin)
                {
                    // the losing side's pay is uncaptured (the sample is an allied win); pay nothing, just clear the tags
                    log_($"Campaign award zone {row.ZoneId} char {c.Id}: beastmen win, tags cleared, no pay");
                    continue;
                }

                var inputs = new XI.QuestContent.Campaign.CampaignEvaluation.Inputs(
                    Damage: 0, Healing: 0, EnhancingCasts: 0,      // CARRY: no per-char contribution tracking yet
                    MedalRank: CampaignMedalRankLive(c), FestaActive: festa, BonusPercent: c.GetMod(Mod.CAMPAIGN_BONUS));
                var pay = XI.QuestContent.Campaign.CampaignEvaluation.Evaluate(inputs, p);

                if (pay.Exp > 0)
                {
                    // paid as limit points at 99 [R]; retail's line is a 0x029 371 after the tags' 206 (retailtap-20261123-103119
                    // 10:46:08, -20261124-190752 19:38:13, -20261125-124956 13:21:53, -20261128-200634 22:03:35), the C++'s
                    // a 0x02D; a level it brings keeps its LEVEL_UP line (uncaptured, the C++'s)
                    AddExperiencePoints(true, c, c, (uint)pay.Exp, MobTooWeak, false, true, basicLine: true);
                    SetCampaignAlliedNotes(c, CampaignAlliedNotes(c) + pay.Notes);
                    SetCharVar(c, XI.QuestContent.Campaign.AlliedSigil.PointsVar,
                        CharVar(c, XI.QuestContent.Campaign.AlliedSigil.PointsVar) + pay.Exp, 0);
                }

                log_($"Campaign award zone {row.ZoneId} char {c.Id}: exp {pay.Exp} notes {pay.Notes} " +
                     $"(the notes line logged-only)");

                // CO8: complete an accepted field op (CampaignOpKind.FieldBattle) whose theatre this won battle matches.
                // The tagged, in-zone char is exactly a confirmed participant; if their current op is such a field op at
                // step accepted, flip it to supplied so the ops NPC report (CampaignOpsPort) pays the notes, and pay the
                // op's EXP here: retail's 0x029 371 (888) right after msg 7636 "objective completed, report to <NPC>",
                // after the award's 206 / 371 (retailtap-20261124-190752 19:38:13), the report paying none. There is no
                // in-battle counter (C5-capture-20261124 F2) -- the win IS the completion. msg 7636 is logged-only, like
                // every zone-text message on this path; the charvar flip is the real state.
                int currentOp = c.CampaignCurrent;
                if (currentOp > 0 &&
                    CharVar(c, XI.QuestContent.Campaign.CampaignOpsPort.StepVar)
                        == XI.QuestContent.Campaign.CampaignOpsPort.StepAccepted)
                {
                    var fieldOp = XI.QuestContent.Campaign.CampaignOpTable.ById(currentOp);
                    if (XI.QuestContent.Campaign.CampaignOpsField.CompletesOnWin(fieldOp, defensiveBattle))
                    {
                        SetCharVar(c, XI.QuestContent.Campaign.CampaignOpsPort.StepVar,
                            XI.QuestContent.Campaign.CampaignOpsPort.StepSupplied, 0);
                        var ops = new LiveCampaignOps(this, c);
                        int opExp = XI.QuestContent.Campaign.CampaignOpTable.ExpPaid(fieldOp, ops.CharLevel, ops.Params);
                        if (opExp > 0) ops.PayExp(opExp);
                        log_($"Campaign field op zone {row.ZoneId} char {c.Id}: op {currentOp} ({fieldOp.OpKey}) " +
                             $"completed on {kind} win, step -> supplied, exp {opExp}" +
                             (c.Hp <= 0 ? " not paid (KO'd: AddExperiencePoints pays no char at 0 HP)" : "") +
                             " (msg 7636 logged-only)");
                    }
                }
            }
        }

        // the char's medal rank live: key items 924..943 held consecutively from Bronze (mirrors AlliedSigil.GetMedalRank
        // over the live CharData). Stops at the first missing medal.
        private int CampaignMedalRankLive(CharData c)
        {
            int rank = 0;
            for (int ki = XI.QuestContent.KeyItem.BronzeRibbonOfService; ki <= XI.QuestContent.KeyItem.MedalOfAltana; ki++)
            {
                if (!c.HasKeyItem(ki)) break;
                rank++;
            }
            return rank;
        }

        // resolve a campaign unit's mob_groups groupid by its name in the Past zone; 0 when the DB has no such row
        private uint CampaignResolveMobGroup(ushort zoneId, string name)
        {
            var r = Exec("SELECT groupid FROM mob_groups WHERE zoneid = ? AND name = ? LIMIT 1",
                BoundValue.Of(zoneId), BoundValue.Of(name));
            return r != null && r.Next() ? r.Get<uint>("groupid") : 0u;
        }
    }
}
