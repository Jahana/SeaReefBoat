// Rescue! A Moogle's Labor of Love (A Moogle Kupo d'Etat Mission 9, Log ID 10, Mission ID 8), a line-for-line port of
// scripts/missions/amk/09_Rescue_A_Moogles_Labor_of_Love.lua (quest rework C3 A2). Goblin Geologist !pos -737 -6 -550
// 208; the geologist's cutscene args: csid, progress, has the Quicksand Caves map (1 or 0), the marker set (1-10).
// The var Mission[10][8]markerSet holds one of ten sets of nine of Quicksand Caves' twenty qm_amk (QM_AMK's indices);
// getMarkerSet rolls it (math.randomInt(1, 10)) and saves it when it is 0. Four sections:
// - this mission current, progress 0: the geologist plays 100 (0, the map, the set); its finish sets progress 1.
// - current at this mission or later, progress 1, not all nine Stones (Surya to Ketu), no Navaratna Talisman: the
//   geologist plays 100 (2, the map, the set); a qm_amk with no set saved answers NOTHING_OUT_OF_ORDINARY; one of the
//   set gives its stone (the n-th of the set the n-th stone, a keyItem action) when the char lacks it; any other
//   answers nothing (the qm's own script then).
// - current at this mission or later, all nine stones, no talisman: the geologist plays 100 (1, the map, 0); its
//   finish takes the nine stones, clears the set and gives the talisman.
// - this mission current, the talisman: the geologist sends GRANT_YOU_EASY_ENTRANCE (a message sent, no action
//   returned); the Chamber of Oracles' Shimmering_Circle plays 5, whose finish completes the mission (Roar! A Cat
//   Burglar Bares Her Fangs next).
// Kept as the Lua has it: the second and third sections hold for any later AMK mission too (>=); the progress var is
// never reset, so a later mission with progress 1 can earn the talisman again; 100's two finish handlers are told
// apart by the checks only; the qm loop goes on after a match (the last match wins); the geologist's fourth-section
// reply is a message the handler sends itself, not an action; 5's finish reads no option and ignores
// mission:complete's answer; the header's "shimmering cicle" spelling.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class RescueAMooglesLaborOfLove : MissionScript
    {
        public RescueAMooglesLaborOfLove() : base(XI.Quests.MissionLog.AMK, "RESCUE_A_MOOGLES_LABOR_OF_LOVE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/09_Rescue_A_Moogles_Labor_of_Love";

        // There are ten possible sets of QM locations that could be assigned to the player
        // that give the stone KIs. The table below holds the 10 sets that can be
        // randomly assigned, which stores the indices of the QM ids from a table
        // that is pulled from the database
        internal static readonly int[][] MarkerSets =
        {
            new[] { 1, 2, 5, 7,  8,  11, 14, 19, 20 },
            new[] { 3, 4, 6, 9,  11, 13, 16, 17, 18 },
            new[] { 2, 6, 7, 8,  10, 12, 15, 19, 20 },
            new[] { 1, 3, 4, 5,  8,  9,  10, 17, 18 },
            new[] { 2, 4, 7, 11, 12, 13, 15, 16, 20 },
            new[] { 1, 3, 5, 6,  8,  9,  14, 18, 19 },
            new[] { 2, 5, 7, 10, 11, 12, 15, 16, 17 },
            new[] { 1, 3, 4, 6,  8,  13, 14, 17, 20 },
            new[] { 2, 4, 7, 9,  10, 11, 16, 18, 19 },
            new[] { 3, 5, 6, 12, 13, 14, 15, 18, 20 },
        };

        // getMarkerSet(player): markerSet is the setIndex of a random table within markerSets defined above
        static int GetMarkerSet(IQuestContext q)
        {
            int markerSet = q.Player.CharVar("Mission[10][8]markerSet");
            if (markerSet == 0)
            {
                markerSet = q.Player.RandomInt(1, MarkerSets.Length);
                q.Player.SetCharVar("Mission[10][8]markerSet", markerSet);
            }

            return markerSet;
        }

        // hasAllStones(player)
        static bool HasAllStones(IQuestPlayerView player)
        {
            for (int keyItemId = KeyItem.StoneOfSurya; keyItemId <= KeyItem.StoneOfKetu; keyItemId++)
            {
                if (!player.HasKeyItem(keyItemId))
                {
                    return false;
                }
            }

            return true;
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.RoarACatBurglarBaresHerFangs,
            });

            // 0: Initiate quest, get markers
            b.State(current: true, when: q =>
                    q.Player.CharVar("Mission[10][8]progress") == 0)
                .Npc(Zone.QuicksandCaves, Npc.QuicksandCaves.GoblinGeologist)
                .OnTrigger(q =>
                {
                    int hasMap = q.Player.HasKeyItem(KeyItem.MapOfTheQuicksandCaves) ? 1 : 0;
                    return QuestReply.ProgressEvent(100, 0, hasMap, GetMarkerSet(q));
                })
                .OnEventFinish(Zone.QuicksandCaves, 100, q =>
                {
                    q.Player.SetCharVar("Mission[10][8]progress", 1);
                });

            // 1: Have Markers, don't have all stones
            b.State(current: null, when: q =>
                    q.Player.CurrentMission(MissionLog.Amk) >= Mission.Amk.RescueAMooglesLaborOfLove &&
                    q.Player.CharVar("Mission[10][8]progress") == 1 &&
                    !HasAllStones(q.Player) &&
                    !q.Player.HasKeyItem(KeyItem.NavaratnaTalisman))
                .Npc(Zone.QuicksandCaves, Npc.QuicksandCaves.GoblinGeologist)
                .OnTrigger(q =>
                {
                    int hasMap = q.Player.HasKeyItem(KeyItem.MapOfTheQuicksandCaves) ? 1 : 0;
                    return QuestReply.ProgressEvent(100, 2, hasMap, GetMarkerSet(q));
                })
                .Npc(Zone.QuicksandCaves, Npc.QuicksandCaves.qmamk)
                .OnTrigger(q =>
                {
                    // Get set of markers assigned by geologist
                    int amkMarkerSet = q.Player.CharVar("Mission[10][8]markerSet");
                    if (amkMarkerSet == 0)
                    {
                        return QuestReply.MessageSpecial(Text.QuicksandCaves.NOTHING_OUT_OF_ORDINARY);
                    }

                    // Determine if QM triggered is in markerset
                    int? keyItem = null;
                    var qmAmk = q.Player.NpcIdsOf("QM_AMK");
                    int[] markers = MarkerSets[amkMarkerSet - 1];
                    for (int idx = 1; idx <= markers.Length; idx++)
                    {
                        int markerIdIndex = markers[idx - 1];
                        if (q.Npc.Id == qmAmk[markerIdIndex - 1])
                        {
                            keyItem = KeyItem.StoneOfSurya + idx - 1;
                        }
                    }

                    // Give KI if QM is correct
                    if (keyItem != null && !q.Player.HasKeyItem(keyItem.Value))
                    {
                        return QuestReply.KeyItem(keyItem.Value);
                    }

                    return null;
                });

            // 2: Have all stones, award talisman
            b.State(current: null, when: q =>
                    q.Player.CurrentMission(MissionLog.Amk) >= Mission.Amk.RescueAMooglesLaborOfLove &&
                    HasAllStones(q.Player) &&
                    !q.Player.HasKeyItem(KeyItem.NavaratnaTalisman))
                .Npc(Zone.QuicksandCaves, Npc.QuicksandCaves.GoblinGeologist)
                .OnTrigger(q =>
                {
                    int hasMap = q.Player.HasKeyItem(KeyItem.MapOfTheQuicksandCaves) ? 1 : 0;
                    return QuestReply.ProgressEvent(100, 1, hasMap, 0);
                })
                .OnEventFinish(Zone.QuicksandCaves, 100, q =>
                {
                    for (int keyItemId = KeyItem.StoneOfSurya; keyItemId <= KeyItem.StoneOfKetu; keyItemId++)
                    {
                        q.Player.DelKeyItem(keyItemId);
                    }

                    q.Player.SetCharVar("Mission[10][8]markerSet", 0);
                    q.Player.GiveKeyItem(KeyItem.NavaratnaTalisman);
                });

            // 3: Have talisman, CS at shimmering cicle
            b.State(current: true, when: q =>
                    q.Player.HasKeyItem(KeyItem.NavaratnaTalisman))
                .Npc(Zone.QuicksandCaves, Npc.QuicksandCaves.GoblinGeologist)
                .OnTrigger(q =>
                {
                    q.Text.Special(Text.QuicksandCaves.GRANT_YOU_EASY_ENTRANCE, KeyItem.NavaratnaTalisman);
                    return null;
                })
                .Npc(Zone.ChamberOfOracles, Npc.ChamberOfOracles.ShimmeringCircle)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(5);
                })
                .OnEventFinish(Zone.ChamberOfOracles, 5, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
