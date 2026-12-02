// Wildcat with a Gold Pelt (Seekers of Adoulin Mission 3-5-1, Log ID 12, Mission ID 58), a line-for-line port of
// scripts/missions/soa/3_5_1_Wildcat_with_a_Gold_Pelt.lua (quest rework C3 S4). Its one section (current): entering
// Eastern Adoulin's trigger area 1 (the cuboid 7 yalms around Ploh Trishbahk) plays a progressEvent 1515, whose
// finish completes the mission (In Search of Arciela next); Western Adoulin's Levil plays 143 (an event).
// Kept as the Lua has it: 1515's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class WildcatWithAGoldPelt : MissionScript
    {
        public WildcatWithAGoldPelt() : base(XI.Quests.MissionLog.SoA, "WILDCAT_WITH_A_GOLD_PELT") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_5_1_Wildcat_with_a_Gold_Pelt";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.InSearchOfArciela,
            });

            b.State(current: true)
                .OnTriggerAreaEnter(Zone.EasternAdoulin, 1, q => QuestReply.ProgressEvent(1515))
                .OnEventFinish(Zone.EasternAdoulin, 1515, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(143));
        }
    }
}
