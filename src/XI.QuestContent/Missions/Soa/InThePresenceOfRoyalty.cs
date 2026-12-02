// In the Presence of Royalty (Seekers of Adoulin Mission 2-2-2, Log ID 12, Mission ID 16), a line-for-line port of
// scripts/missions/soa/2_2_2_In_the_Presence_of_Royalty.lua (quest rework C3 S1). Ergon Locus ??? !pos 171.814 0.172
// 47.156 263 (the Lua header names Ergon_Locus_3 !pos 442.000 0.660 -224.000 263, but its section answers at
// Ergon_Locus_qm, the NPC named here); Pellucid Afflusion !pos -175.100 1.700 387.700 263. Reward: Rosulatia's Pome,
// the title Queen's Confidante, The Twin World Trees next. Section 1 (current, without Yorcia's Tear): the Ergon
// Locus ??? gives Yorcia's Tear (a key item action). Section 2 (current, with it): Pellucid Afflusion plays 2 (263), whose finish
// completes the mission and then sets The Twin World Trees' Timer var to tomorrow (VanadielUniqueDay() + 1).
// Kept as the Lua has it: the Harvesting Point's sickle trade (the Lua's commented-out option 2) is not there; 2's
// finish completes on any option and keeps Yorcia's Tear.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class InThePresenceOfRoyalty : MissionScript
    {
        public InThePresenceOfRoyalty() : base(XI.Quests.MissionLog.SoA, "IN_THE_PRESENCE_OF_ROYALTY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_2_2_In_the_Presence_of_Royalty";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.RosulatiasPome,
                Title = Title.QueensConfidante,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheTwinWorldTrees,
            });

            // Need the key item
            b.State(current: true, when: q => !q.Player.HasKeyItem(KeyItem.YorciasTear))
                .Npc(Zone.YorciaWeald, Npc.YorciaWeald.ErgonLocusqm)
                    .OnTrigger(q => QuestReply.KeyItem(KeyItem.YorciasTear));

            // Has the key item
            b.State(current: true, when: q => q.Player.HasKeyItem(KeyItem.YorciasTear))
                .Npc(Zone.YorciaWeald, Npc.YorciaWeald.PellucidAfflusion)
                    .OnTrigger(q => QuestReply.ProgressEvent(2, 263))
                .OnEventFinish(Zone.YorciaWeald, 2, q =>
                {
                    q.Mission.Complete();
                    q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.TheTwinWorldTrees, "Timer",
                        q.Player.VanadielUniqueDay + 1);
                });
        }
    }
}
