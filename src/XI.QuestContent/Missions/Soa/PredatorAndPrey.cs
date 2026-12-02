// Predators and Prey (Seekers of Adoulin Mission 2-7-0, Log ID 12, Mission ID 30), a line-for-line port of
// scripts/missions/soa/2_7_0_Predators_and_Prey.lua (quest rework C3 S2). Sluice Gate #6 !pos -561.522 -7.500 60.002
// 258. Its one section (current): Western Adoulin's Levil plays 126 (an event); Rala Waterways' Sluice Gate #6 plays
// 352, whose finish completes the mission (Behind the Sluices next).
// Kept as the Lua has it: 352's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class PredatorAndPrey : MissionScript
    {
        public PredatorAndPrey() : base(XI.Quests.MissionLog.SoA, "PREDATOR_AND_PREY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_7_0_Predators_and_Prey";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.BehindTheSluices,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(126))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.SluiceGate6).OnTrigger(q => QuestReply.ProgressEvent(352))
                .OnEventFinish(Zone.RalaWaterways, 352, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
