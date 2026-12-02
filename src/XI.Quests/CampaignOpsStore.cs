// XI.Quests -- reads and writes char_campaign_ops (quest rework C5 CO5): a char's cleared-op tally. One row per
// (charid, op_id) with a running `clears` count. The x16 unlocks read the nation's server-wide all-time total
// (ServerWideClears: SUM over every char for the op_id, the nation encoded in the id); a report bumps the char's own
// count (AddClear). No transactions here: the live ops host wraps a report's writes as the rest of the progress does.
// op_id is the mission-log-8 id, 0-511, so it binds as a ushort.
using System.Collections.Generic;
using XI.Persistence;

namespace XI.Quests
{
    public static class CampaignOpsStore
    {
        public const string SqlCharClears =
            "SELECT clears FROM char_campaign_ops WHERE charid = ? AND op_id = ?";
        public const string SqlServerWideClears =
            "SELECT CAST(SUM(clears) AS SIGNED) AS total FROM char_campaign_ops WHERE op_id = ?";
        public const string SqlAddClear =
            "INSERT INTO char_campaign_ops (charid, op_id, clears) VALUES (?, ?, 1) " +
            "ON DUPLICATE KEY UPDATE clears = clears + 1";
        public const string SqlSetClears =
            "INSERT INTO char_campaign_ops (charid, op_id, clears) VALUES (?, ?, ?) " +
            "ON DUPLICATE KEY UPDATE clears = VALUES(clears)";
        public const string SqlDeleteCharOps = "DELETE FROM char_campaign_ops WHERE charid = ?";

        // this char's clears of the op (0 when it has no row); -1 when the read failed.
        public static int CharClears(IDatabase db, uint charId, int opId)
        {
            var r = db.Execute(SqlCharClears, new[] { BoundValue.Of(charId), BoundValue.Of((ushort)opId) });
            if (r == null) return -1;
            return r.Next() ? (int)r.Get<uint>("clears") : 0;
        }

        // every char's clears of the op summed (the nation's server-wide all-time total, the nation encoded in op_id);
        // 0 when no char has cleared it, -1 when the read failed.
        public static int ServerWideClears(IDatabase db, int opId)
        {
            var r = db.Execute(SqlServerWideClears, new[] { BoundValue.Of((ushort)opId) });
            if (r == null) return -1;
            if (!r.Next() || r.IsNull("total")) return 0;
            return (int)r.Get<long>("total");
        }

        // record one clear of the op by the char. Returns whether the statement ran.
        public static bool AddClear(IDatabase db, uint charId, int opId) =>
            db.Execute(SqlAddClear, new[] { BoundValue.Of(charId), BoundValue.Of((ushort)opId) }) != null;

        // set the char's clears of the op outright (test / migration helper). Returns whether the statement ran.
        public static bool SetClears(IDatabase db, uint charId, int opId, int clears) =>
            db.Execute(SqlSetClears,
                new[] { BoundValue.Of(charId), BoundValue.Of((ushort)opId), BoundValue.Of((uint)(clears < 0 ? 0 : clears)) }) != null;
    }
}
