// Quest rework C5 CO6 (campaign-ops-supply): the materiel a Quartermaster orders for a supply op.
//
// The materiel is a per-char random draw from the op's pool: the Quartermaster's order (cs 202) names the item and its
// quantity, the char brings them and trades them to the Quartermaster, who takes them (CampaignOpsPort.QmOnTrade). The
// retail capture (retailtap-20261125-124956, C5-capture-co6.md): the char bought the sheepskin and cooked the baked
// apples after each order, then traded them. (CO6 first modelled the order as a give-and-keep reward, C5-capture-co6
// ruling B, the seam then having no trade shape; campaign-qm-trade, 2026-12-16, made it the trade.)
//
// Pools (confidence tags: [R] exact from the capture, [A] reconstructed from the campaign-ops wiki):
//   Stock and Awe I   (s/b/w): a random log -- Arrowwood / Ash / Maple x1   [A] (wiki summary)
//   Stock and Awe II  (s)    : sheepskin x1                                 [R] a sample draw (op 82 in the capture)
//   Materiel Storm II (s)    : baked_apple x6                               [R] a sample draw (op 92 in the capture)
// The captured ops (82, 92) drew one concrete item each; the full pool is not decoded, so the captured item stands as
// the op's pool (a single-entry draw). Tiers whose materiel list is not sourced (Stock and Awe III/IV (S), Materiel
// Storm I (S)) have no pool, so CampaignOpTable.Offerable leaves them out of the live offer -- a documented CO6 carry.
using System;
using System.Collections.Generic;

namespace XI.QuestContent.Campaign
{
    // one materiel item and its quantity
    public readonly struct CampaignMateriel
    {
        public int Item { get; }
        public int Qty { get; }
        public CampaignMateriel(int item, int qty) { Item = item; Qty = qty; }
    }

    public static class CampaignOpMateriel
    {
        // a random log, Arrowwood / Ash / Maple x1 -- the Stock and Awe I materiel [A]
        private static readonly CampaignMateriel[] Logs =
        {
            new CampaignMateriel(global::XI.QuestContent.Item.ArrowwoodLog, 1),
            new CampaignMateriel(global::XI.QuestContent.Item.AshLog, 1),
            new CampaignMateriel(global::XI.QuestContent.Item.MapleLog, 1),
        };

        private static readonly Dictionary<string, CampaignMateriel[]> Pools = new Dictionary<string, CampaignMateriel[]>
        {
            ["stock_and_awe_1_s"] = Logs,
            ["stock_and_awe_1_b"] = Logs,
            ["stock_and_awe_1_w"] = Logs,
            ["stock_and_awe_2_s"] = new[] { new CampaignMateriel(global::XI.QuestContent.Item.Sheepskin, 1) },   // [R] op 82
            ["materiel_storm_2_s"] = new[] { new CampaignMateriel(global::XI.QuestContent.Item.BakedApple, 6) }, // [R] op 92
        };

        // the op's materiel pool, or an empty list for an op with no sourced materiel (never offered live)
        public static IReadOnlyList<CampaignMateriel> Pool(string opKey) =>
            opKey != null && Pools.TryGetValue(opKey, out var p) ? p : Array.Empty<CampaignMateriel>();

        // whether this op has a materiel pool (a precondition of a live supply offer)
        public static bool Has(string opKey) => Pool(opKey).Count > 0;

        // the materiel for one order: a deterministic draw from the op's pool, so a golden/replay is stable. `seed` is
        // the char's id, so one char is always asked for the same materiel of an op [A]; an empty pool yields item 0 /
        // qty 0 (never reached live).
        public static CampaignMateriel Draw(string opKey, int seed)
        {
            var pool = Pool(opKey);
            if (pool.Count == 0) return new CampaignMateriel(0, 0);
            int idx = (int)(((uint)seed) % (uint)pool.Count);
            return pool[idx];
        }
    }
}
