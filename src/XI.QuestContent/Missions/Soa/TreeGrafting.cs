// Tree Grafting (Seekers of Adoulin Mission 4-3-4, Log ID 12, Mission ID 87), a line-for-line port of
// scripts/missions/soa/4_3_4_Tree_Grafting.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1530; Western Adoulin's Levil plays a
// progressEvent 160 (256, 0, 1, 1, 0, 0, 0, 4), whose finish completes the mission (A Shrouded Canopy next).
// Kept as the Lua has it: 160's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TreeGrafting : MissionScript
    {
        public TreeGrafting() : base(XI.Quests.MissionLog.SoA, "TREE_GRAFTING") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_4_Tree_Grafting";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.AShroudedCanopy,
            });

            b.State(current: true)
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(QuestReply.ProgressEvent(1530))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.ProgressEvent(160, 256, 0, 1, 1, 0, 0, 0, 4))
                .OnEventFinish(Zone.WesternAdoulin, 160, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
