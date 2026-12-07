using System.Collections.Generic;

namespace XI.Zone
{
    // Accumulates the state packets whose retail order is "after the event's 0x052": 0x055 key items, 0x056
    // quest/mission log pages, 0x05E conquest, and the 0x061 status menu (sent with the rest of
    // SendLocalPlayerPackets). While a char is mid-event the progress writers mark entries here
    // instead of pushing; ZoneHost.FlushDeferredState emits the folded packets after the event release, built from
    // current char state (so repeated writes in one event collapse to final values) and deduped so each 0x056 log
    // page is sent at most once per burst (retail invariant) even when several entries render the same page.
    public sealed class DeferredLogState
    {
        public readonly HashSet<int> KeyItemTables = new();                     // 0x055, table 0..7
        public bool Mount;                                                      // MountData, follows ScenarioItem(6)
        public readonly HashSet<int> QuestOfferAreas = new();                   // 0x056 offer page, QuestLog area
        public readonly HashSet<int> QuestCompleteAreas = new();                // 0x056 complete page, QuestLog area
        public readonly HashSet<(int Log, bool Completed)> MissionCalls = new(); // replay SendPartialMissionLog
        public bool Conquest;                                                   // 0x05E
        public bool Status;                                                     // 0x061 + SendLocalPlayerPackets' rest

        public bool IsEmpty => KeyItemTables.Count == 0 && !Mount && QuestOfferAreas.Count == 0 &&
                               QuestCompleteAreas.Count == 0 && MissionCalls.Count == 0 && !Conquest && !Status;

        public void Clear()
        {
            KeyItemTables.Clear();
            Mount = false;
            QuestOfferAreas.Clear();
            QuestCompleteAreas.Clear();
            MissionCalls.Clear();
            Conquest = false;
            Status = false;
        }
    }
}
