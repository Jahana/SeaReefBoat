// Quest rework C5 CO5 (campaign-ops-core): the Campaign Ops table (design 5.2), data. One row per op and nation:
// series/tier/rank/group/giver/kind, the unlock predicates (CampaignOpUnlock), and the Allied Notes / EXP rewards.
//
// Ids (design 5.4, Q9): the client names each op from ROM/196/8.DAT by its mission-log-8 id, 0-511, with (B) = (S) + 170
// and (W) = (S) + 340. The (S) base ids are not decoded in the repo yet, so every row here carries BaseId = Undecoded
// (-1) and Id resolves to -1. Nothing that depends on a real id is shipped: Playable is false for every row until the
// DAT is decoded (a later branch sets BaseId from the capture, e.g. Smokescreen II (S) = 2 from the 2026-11-23 accept).
// The mission-log plumbing itself works on raw ids the NPC seam decodes from the accept option, so it is exercised
// independently of this table (the golden trace accepts op 2 directly).
//
// Rewards are the wiki's fixed figures (design 5.2 "Rewards [W]"), re-based later by the hidden-demand model once the
// capture pins Base/Bonus; each is a fake check so a ruling changes one assertion, not a trace set. Rows cover what the
// wiki gives op-by-op (design 5.5): Stock and Awe I-IV (S) and tier I (B)/(W), Materiel Storm I (S), and gate-only
// representatives of the two tracks and the late region-gated ops.
using System;
using System.Collections.Generic;
using System.Linq;

namespace XI.QuestContent.Campaign
{
    public enum CampaignOpGroup
    {
        ResourceProcurement, SupplyTransport, Security, SupplyManufacture,
        Offensive, Defensive, IntelGathering, MilitaryTraining,
    }

    public enum CampaignOpGiver { OpsNpc, Quartermaster, Adjutant }

    // CO8: FieldBattle -- a field op completed by *participating in (winning) a campaign battle* of the op's theatre
    // (Defensive / Offensive), with no Quartermaster leg and no instance run. Distinct from FieldKill/FieldInteract,
    // which target a specific NM / object in a specific region.
    public enum CampaignOpKind { TurnIn, Instanced, FieldKill, FieldInteract, FieldBattle }

    public sealed class CampaignOp
    {
        public const int Undecoded = -1;
        // id offsets by nation into ROM/196/8.DAT (design 5.4)
        public const int BastokIdOffset = 170;
        public const int WindurstIdOffset = 340;

        public string OpKey { get; init; }             // stable server key, e.g. "stock_and_awe_1_s"
        public string Name { get; init; }              // the display name, for the fake check text
        public CampaignNation Nation { get; init; }
        public string Series { get; init; }
        public int Tier { get; init; }                 // 1..5
        public int Rank { get; init; }                 // medal rank required, 1..20
        public CampaignOpGroup Group { get; init; }
        public CampaignOpGiver Giver { get; init; }
        public CampaignOpKind Kind { get; init; }
        public int BaseId { get; init; } = Undecoded;  // the (S) mission-log id; Undecoded until the DAT is read
        // (CO7) the instance_list id the Allied Ensign starts for an Instanced op (the C# InstanceScript's id); 0 for a
        // non-instanced op. The same run serves every nation -- the op id is nation-offset, the instance is not.
        public int InstanceId { get; init; }
        public IReadOnlyList<CampaignUnlock> Unlock { get; init; } = Array.Empty<CampaignUnlock>();
        public int ExpReward { get; init; }            // EXP paid at the objective step (0 under MinExpLevel)
        public int NotesReward { get; init; }          // Allied Notes paid at the report

        // the resolved mission-log-8 id for this op's nation, or Undecoded when the base id is not known yet
        public int Id => BaseId < 0 ? Undecoded : BaseId + Nation switch
        {
            CampaignNation.Bastok => BastokIdOffset,
            CampaignNation.Windurst => WindurstIdOffset,
            _ => 0,
        };

        // whether this op may actually be offered: it needs a decoded id so the client shows the right name (design 5.4).
        // CO5 review finding #1: Id 0 is the "no current op" mission-log sentinel, so an op whose resolved id is 0 must
        // not be offerable -- Playable requires Id > 0, not Id >= 0.
        public bool Playable => Id > 0;
    }

    public static class CampaignOpTable
    {
        // Stock and Awe pays 90/190/290/390 EXP and 480/680/880/1080 notes for I-IV (design 5.2): +100 EXP, +200 notes
        // a tier. Helper for the resource-procurement series.
        private static int StockExp(int tier) => 90 + 100 * (tier - 1);
        private static int StockNotes(int tier) => 480 + 200 * (tier - 1);

        // CO6 (ruling B): the client DAT names Stock and Awe I-IV from the (S) ids 81-84 (ROM/196/8.DAT); BaseId = 80 +
        // tier. (B)/(W) carry the same base, offset by nation in CampaignOp.Id ((B)=+170, (W)=+340).
        private static int StockBaseId(int tier) => 80 + tier;

        private static CampaignOp StockAndAwe(CampaignNation nation, int tier, int rank, IReadOnlyList<CampaignUnlock> unlock)
            => new CampaignOp
            {
                OpKey = $"stock_and_awe_{tier}_{Suffix(nation)}",
                Name = $"Stock and Awe {Roman(tier)} ({Suffix(nation).ToUpperInvariant()})",
                Nation = nation, Series = "Stock and Awe", Tier = tier, Rank = rank,
                Group = CampaignOpGroup.ResourceProcurement, Giver = CampaignOpGiver.Quartermaster,
                Kind = CampaignOpKind.TurnIn, Unlock = unlock, BaseId = StockBaseId(tier),
                ExpReward = StockExp(tier), NotesReward = StockNotes(tier),
            };

        private static string Suffix(CampaignNation n) => n switch
        {
            CampaignNation.SanDoria => "s", CampaignNation.Bastok => "b", CampaignNation.Windurst => "w", _ => "?"
        };

        private static string Roman(int t) => t switch { 1 => "I", 2 => "II", 3 => "III", 4 => "IV", 5 => "V", _ => t.ToString() };

        // the known rows (design 5.5). Ids are Undecoded; the unlock chains reference the previous tier by OpKey.
        private static readonly List<CampaignOp> _rows = BuildRows();

        private static List<CampaignOp> BuildRows()
        {
            var rows = new List<CampaignOp>();

            // Stock and Awe I-IV (S): Track A ranks 1/4/8/13, each tier gated on the previous x16. Tier I is ungated.
            rows.Add(StockAndAwe(CampaignNation.SanDoria, 1, 1, Array.Empty<CampaignUnlock>()));
            rows.Add(StockAndAwe(CampaignNation.SanDoria, 2, 4, new[] { CampaignUnlock.Clears("stock_and_awe_1_s") }));
            rows.Add(StockAndAwe(CampaignNation.SanDoria, 3, 8, new[] { CampaignUnlock.Clears("stock_and_awe_2_s") }));
            rows.Add(StockAndAwe(CampaignNation.SanDoria, 4, 13, new[] { CampaignUnlock.Clears("stock_and_awe_3_s") }));
            // tier I (B) and (W) pay the same (design 5.5)
            rows.Add(StockAndAwe(CampaignNation.Bastok, 1, 1, Array.Empty<CampaignUnlock>()));
            rows.Add(StockAndAwe(CampaignNation.Windurst, 1, 1, Array.Empty<CampaignUnlock>()));

            // Materiel Storm I (S): Track B rank 2, resource procurement, 810 EXP / 1350 notes (design 5.5); ungated.
            // CO6 ruling B: the client DAT names Materiel Storm I-IV from (S) ids 91-94; MS I = 91. No materiel pool is
            // sourced for MS I, so it is Playable (the name resolves) but not Offerable live -- a documented carry.
            rows.Add(new CampaignOp
            {
                OpKey = "materiel_storm_1_s", Name = "Materiel Storm I (S)", Nation = CampaignNation.SanDoria,
                Series = "Materiel Storm", Tier = 1, Rank = 2, Group = CampaignOpGroup.ResourceProcurement,
                Giver = CampaignOpGiver.Quartermaster, Kind = CampaignOpKind.TurnIn, BaseId = 91,
                Unlock = Array.Empty<CampaignUnlock>(), ExpReward = 810, NotesReward = 1350,
            });

            // Materiel Storm II (S): id 92 from the capture (op 92, first clear, baked_apple x6 -- C5-capture-co6). The
            // capture char (rank 5) accepted it directly, so it is ungated [A]; rewards are [A] placeholders on the
            // Materiel Storm track (fake checks, re-based later by the hidden-demand model, like every reward here).
            rows.Add(new CampaignOp
            {
                OpKey = "materiel_storm_2_s", Name = "Materiel Storm II (S)", Nation = CampaignNation.SanDoria,
                Series = "Materiel Storm", Tier = 2, Rank = 5, Group = CampaignOpGroup.ResourceProcurement,
                Giver = CampaignOpGiver.Quartermaster, Kind = CampaignOpKind.TurnIn, BaseId = 92,
                Unlock = Array.Empty<CampaignUnlock>(), ExpReward = 1010, NotesReward = 1550,
            });

            // Search and Seizure I (S): rank 8, gated on Materiel Storm II x16 AND beastmen holding a local field
            // (design 5.5). Rewards unstated by the wiki -> 0 placeholders ([A]).
            rows.Add(new CampaignOp
            {
                OpKey = "search_and_seizure_1_s", Name = "Search and Seizure I (S)", Nation = CampaignNation.SanDoria,
                Series = "Search and Seizure", Tier = 1, Rank = 8, Group = CampaignOpGroup.Security,
                Giver = CampaignOpGiver.OpsNpc, Kind = CampaignOpKind.FieldInteract,
                Unlock = new[] { CampaignUnlock.Clears("materiel_storm_2_s"), CampaignUnlock.BeastmenField() },
                ExpReward = 0, NotesReward = 0,
            });

            // Brave Dawn I (S): military training, instanced at the Allied Ensign, rank 1, 110 EXP / 620 notes (design
            // 5.5); ungated (tier I). CO7: BaseId 61 is the mission-log-8 id the capture's first run carried (op 61,
            // C5-capture-co7 RUN1) [A -- the (S) base read off that one accept, like Materiel Storm II]. The run is
            // instance_list 8603 (Everbloom Hollow, scripts/zones/Everbloom_Hollow/instances/brave_dawn_i; the C#
            // InstanceScript BraveDawnI).
            rows.Add(new CampaignOp
            {
                OpKey = "brave_dawn_1_s", Name = "Brave Dawn I (S)", Nation = CampaignNation.SanDoria,
                Series = "Brave Dawn", Tier = 1, Rank = 1, Group = CampaignOpGroup.MilitaryTraining,
                Giver = CampaignOpGiver.OpsNpc, Kind = CampaignOpKind.Instanced, BaseId = 61, InstanceId = 8603,
                Unlock = Array.Empty<CampaignUnlock>(), ExpReward = 110, NotesReward = 620,
            });

            // Pit Spider I (S): offensive, instanced at the Allied Ensign, Track B rank 2, 170 EXP / 640 notes (design
            // 5.5); ungated. CO7: BaseId 11 is the op the capture's second run carried (op 11, C5-capture-co7 RUN2) [A].
            // The run is instance_list 8604 (Everbloom Hollow, the C# InstanceScript PitSpiderI).
            rows.Add(new CampaignOp
            {
                OpKey = "pit_spider_1_s", Name = "Pit Spider I (S)", Nation = CampaignNation.SanDoria,
                Series = "Pit Spider", Tier = 1, Rank = 2, Group = CampaignOpGroup.Offensive,
                Giver = CampaignOpGiver.OpsNpc, Kind = CampaignOpKind.Instanced, BaseId = 11, InstanceId = 8604,
                Unlock = Array.Empty<CampaignUnlock>(), ExpReward = 170, NotesReward = 640,
            });

            // Aegis Scream II (S): CO8, the first playable FIELD op -- a defensive op completed by winning a defensive
            // campaign battle of the allied theatre (no Quartermaster, no instance). BaseId 22 is the op the capture
            // accepted (op 22 = 0x16, C5-capture-20261124 F2) [R]. Rank 4 [A] (the medal-rank gate: the tier-II
            // position, one tier below the evidence -- the 1124 capture accepted it at medal rank 5 and the 1123
            // rank-5 offer did not list it, so the exact gate is undecoded and 4 is a placeholder). No clears
            // prerequisite (Unlock empty), like Materiel Storm II. Notes 1332 [R] (the report num0). EXP 888 [R]: retail
            // pays it at the win, a 0x029 371 right after msg 7636 'Objective completed' (retailtap-20261124-190752
            // 19:38:13, a level 99 char: limit points; one sample, the figure's rule unknown), and the report none (the
            // report's EXP guard stays OfferableInstanced-only). The loss/failure report is an uncaptured carry: a lost
            // battle leaves the op accepted.
            rows.Add(new CampaignOp
            {
                OpKey = "aegis_scream_2_s", Name = "Aegis Scream II (S)", Nation = CampaignNation.SanDoria,
                Series = "Aegis Scream", Tier = 2, Rank = 4, Group = CampaignOpGroup.Defensive,
                Giver = CampaignOpGiver.OpsNpc, Kind = CampaignOpKind.FieldBattle, BaseId = 22,
                Unlock = Array.Empty<CampaignUnlock>(), ExpReward = 888, NotesReward = 1332,
            });

            // Kinslayer: Baileys (S): field kill in Castle Zvahl Baileys [S] (region 23), needs the allies to hold
            // Baileys, rank 18 (design 5.5). Rewards unstated -> 0 ([A]).
            rows.Add(new CampaignOp
            {
                OpKey = "kinslayer_baileys_s", Name = "Kinslayer: Baileys (S)", Nation = CampaignNation.SanDoria,
                Series = "Kinslayer", Tier = 1, Rank = 18, Group = CampaignOpGroup.Offensive,
                Giver = CampaignOpGiver.OpsNpc, Kind = CampaignOpKind.FieldKill,
                Unlock = new[] { CampaignUnlock.AlliesRegion(23) }, ExpReward = 0, NotesReward = 0,
            });

            // Fiat Lux (S): the Shadow Lord in the Throne Room, needs all 4 Northlands allied, rank 20 (design 5.5)
            rows.Add(new CampaignOp
            {
                OpKey = "fiat_lux_s", Name = "Fiat Lux (S)", Nation = CampaignNation.SanDoria,
                Series = "Fiat Lux", Tier = 1, Rank = 20, Group = CampaignOpGroup.Offensive,
                Giver = CampaignOpGiver.OpsNpc, Kind = CampaignOpKind.FieldKill,
                Unlock = new[] { CampaignUnlock.AlliesNorthlands() }, ExpReward = 0, NotesReward = 0,
            });

            return rows;
        }

        public static IReadOnlyList<CampaignOp> Rows => _rows;

        public static CampaignOp ByKey(string opKey) => _rows.FirstOrDefault(r => r.OpKey == opKey);

        // the op with this resolved mission-log id (nation-offset, so unique across nations), or null. Only decoded ids
        // match (Id > 0); the "no current op" sentinel 0 never does.
        public static CampaignOp ById(int id) => id <= 0 ? null : _rows.FirstOrDefault(r => r.Id == id);

        // every op of a nation
        public static IEnumerable<CampaignOp> ForNation(CampaignNation nation) => _rows.Where(r => r.Nation == nation);

        // whether a char of `nation` may take the op now (design 5.2 unlock; Q11 (a): own nation's ops only)
        public static bool CanTake(
            CampaignOp op, CampaignNation nation, CampaignOpsParams p,
            Func<int, CampaignController> controllerOf, Func<string, int> serverWideClears)
        {
            if (op == null) return false;
            if (op.Nation != nation) return false; // Q11 (a): a char takes only its own nation's ops
            return CampaignOpUnlock.Unlocked(op.Unlock, nation, p, controllerOf, serverWideClears);
        }

        // the EXP actually paid: 0 for a char under MinExpLevel, else the op's EXP (design 5.2 "Level")
        public static int ExpPaid(CampaignOp op, int charLevel, CampaignOpsParams p) =>
            (op == null || charLevel < p.MinExpLevel) ? 0 : op.ExpReward;

        // CO6 (ruling A): CO6 ships the supply ops live for San d'Oria and Windurst only. Bastok's ops NPC + Quartermaster
        // are not placed on this server, so the (B) rows stay named-but-not-live -- Playable (the DAT id resolves) but not
        // Offerable -- a documented carry (place Hieronymus + a Bastok Quartermaster, then add Bastok here).
        public static readonly IReadOnlyList<CampaignNation> LiveNations =
            new[] { CampaignNation.SanDoria, CampaignNation.Windurst };

        // whether CO6 offers this op live: a playable supply op (Quartermaster giver) of a live nation that has a sourced
        // materiel pool. The ops NPC's offer menu is built from this (CO5 review finding #4: filter on offerability, not
        // raw CanTake, which the port then applies on top for the rank/unlock gate).
        public static bool Offerable(CampaignOp op) =>
            op != null && op.Playable && op.Giver == CampaignOpGiver.Quartermaster &&
            LiveNations.Contains(op.Nation) && CampaignOpMateriel.Has(op.OpKey);

        // the live supply ops a char of `nation` could be offered (before the per-char rank/unlock gate)
        public static IEnumerable<CampaignOp> OfferableFor(CampaignNation nation) =>
            _rows.Where(r => r.Nation == nation && Offerable(r));

        // CO7: whether CO7 offers this instanced op live. A playable instanced op (ops-NPC giver) of a live nation that
        // resolves to a real instance_list run. The ops NPC (Rasdinice) accepts it just like a supply op, but it has no
        // Quartermaster leg (Offerable is false for it, so the Quartermaster ignores it): the Allied Ensign starts the
        // run and the run's completion stands in for the hand-in. (B) Bastok stays a carry, as with the supply ops.
        public static bool OfferableInstanced(CampaignOp op) =>
            op != null && op.Playable && op.Giver == CampaignOpGiver.OpsNpc &&
            op.Kind == CampaignOpKind.Instanced && op.InstanceId > 0 && LiveNations.Contains(op.Nation);

        // the live instanced ops a char of `nation` could be offered (before the per-char rank/unlock gate)
        public static IEnumerable<CampaignOp> OfferableInstancedFor(CampaignNation nation) =>
            _rows.Where(r => r.Nation == nation && OfferableInstanced(r));

        // CO8: the nations whose field ops are placed live. Only San d'Oria's ops NPC (Rasdinice) is placed, so only
        // San d'Oria field ops are offerable; Bastok and Windurst field ops are a carry, as with supply (CO6) and
        // instanced (CO7) ops. Kept separate from the supply/instanced LiveNations (Windurst has a captured supply op
        // but no captured field op).
        public static readonly IReadOnlyList<CampaignNation> LiveFieldNations =
            new[] { CampaignNation.SanDoria };

        // CO8: whether CO8 offers this field op live. A playable FieldBattle op (ops-NPC giver) of a live field nation.
        // The ops NPC (Rasdinice) accepts it exactly as a supply/instanced op (same accept option, credit spend,
        // abandon/report); there is no Quartermaster leg (Offerable is false) and no instance run (OfferableInstanced is
        // false -- a field op has no InstanceId). Completion comes from winning a campaign battle of the op's theatre
        // (CampaignOpsField), which marks the op supplied so the ops NPC report pays the notes.
        public static bool OfferableField(CampaignOp op) =>
            op != null && op.Playable && op.Giver == CampaignOpGiver.OpsNpc &&
            op.Kind == CampaignOpKind.FieldBattle && LiveFieldNations.Contains(op.Nation);

        // the live field ops a char of `nation` could be offered (before the per-char rank/unlock gate)
        public static IEnumerable<CampaignOp> OfferableFieldFor(CampaignNation nation) =>
            _rows.Where(r => r.Nation == nation && OfferableField(r));

        // the materiel one order asks for: a per-char seeded draw from the op's pool (the char brings it and trades it)
        public static CampaignMateriel MaterielFor(CampaignOp op, int seed) =>
            op == null ? default : CampaignOpMateriel.Draw(op.OpKey, seed);
    }
}
