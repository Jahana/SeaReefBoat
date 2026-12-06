// XI.Quests — the Phase-6 wire projection codec.
//
// This is the compatibility boundary between the NEW normalized model (a quest is
// (stable area, id, explicit QuestStatus), backed by char_quest_state rows) and the
// LEGACY client wire representation (the 704-byte chars.quests bitmask that the
// 0x05F/0x056 quest-log packets memcpy straight to the socket).
//
// Invariant the migration relies on:
//   Project(Extract(legacyBlob)) == canonical(legacyBlob)   for every blob the ENGINE can produce.
// completeQuest clears current when it sets complete, except for the quests retail keeps
// current after completion (KeepCurrentOnComplete below). canonical() is the identity
// except there: a keep-current quest stored complete-only (0,1) -- an LSB/C++ save, a save
// from before the login fix, or a completion without a prior addQuest (GM !setbag, flow
// fixtures) -- comes back (1,1), as retail shows it. The pairs:
//   (cur,comp)  ->  status      ->  canonical (cur,comp)
//   (0,0)       ->  Available   ->  (0,0)
//   (1,0)       ->  Accepted    ->  (1,0)
//   (0,1)       ->  Completed   ->  (0,1), or (1,1) for a keep-current quest
//   (1,1)       ->  Completed   ->  the same: (1,1) for a keep-current quest, else (0,1)
//                                  <-- LOSSY for any other quest: only rawSet produces
//                                      that, so Extract/Project is not identity there.
// QuestWireCodec therefore projects canonical pairs; the (1,1) case of the other quests is
// asserted as a documented lossy edge in the verifier, not silently hidden.
using System.Collections.Generic;

namespace XI.Quests
{
    // One normalized quest fact: which area, which quest, what explicit status.
    // In the full model `Id` is backed by a stable string key resolved to (area, numericId)
    // only at this boundary; the numeric pair is what the client's bitmask understands.
    public readonly struct QuestCell
    {
        public readonly QuestLog Area;
        public readonly ushort Id;
        public readonly QuestStatus Status;

        public QuestCell(QuestLog area, ushort id, QuestStatus status)
        {
            Area = area; Id = id; Status = status;
        }
    }

    public static class QuestWireCodec
    {
        // Quests whose current bit survives completion (retail captures, 2026-11-15 and 2026-12-05; non-exhaustive —
        // extend as captured). (QuestLog area, quest id): Sandoria The Trader in the Forest 7 (retailtap-20261205-094434)
        // / Trust 119, Windurst Trust 96, Jeuno Lakeside Minuet 95 / Road to Aht Urhgan 91 / Gobbiebag I 27, Other Areas
        // The Old Lady 10, Abyssea A Journey Begins 160 / The Truth Beckons 161. Everything else clears the current bit
        // (matches C++/LSB). completeQuest (ZoneHost.Progress.cs) keeps the bit, and Project keeps it at the next login.
        private static readonly HashSet<(int Area, int Id)> KeepCurrentOnComplete = new()
        { (0, 7), (0, 119), (2, 96), (3, 95), (3, 91), (3, 27), (4, 10), (8, 160), (8, 161) };

        public static bool KeepsCurrentOnComplete(int area, int id) => KeepCurrentOnComplete.Contains((area, id));

        // Project a set of normalized cells onto a fresh canonical 704-byte blob.
        // Only Accepted/Completed carry wire bits; Available is the zero state.
        public static QuestBitBlob Project(IEnumerable<QuestCell> cells)
        {
            var blob = new QuestBitBlob();
            foreach (var c in cells)
            {
                int area = (int)c.Area;
                int id = c.Id;
                switch (c.Status)
                {
                    case QuestStatus.Accepted:
                        blob.RawSet(area, id, current: true, complete: false);
                        break;
                    case QuestStatus.Completed:
                        blob.RawSet(area, id, current: KeepsCurrentOnComplete(area, id), complete: true);
                        break;
                    case QuestStatus.Available:
                        blob.RawSet(area, id, current: false, complete: false);
                        break;
                }
            }
            return blob;
        }

        // Extract the normalized cells (non-Available quests) from a legacy blob, using
        // the engine's own precedence (getQuestStatus): completed bit wins.
        public static List<QuestCell> Extract(QuestBitBlob blob)
        {
            var cells = new List<QuestCell>();
            for (int area = 0; area < QuestBitBlob.Areas; area++)
            {
                for (int id = 0; id < QuestBitBlob.MaxQuestId; id++)
                {
                    var status = blob.GetStatus(area, id);
                    if (status != QuestStatus.Available)
                        cells.Add(new QuestCell((QuestLog)area, (ushort)id, status));
                }
            }
            return cells;
        }
    }
}
