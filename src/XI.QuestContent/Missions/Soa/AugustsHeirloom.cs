// August's Heirloom (Seekers of Adoulin Mission 3-4-4, Log ID 12, Mission ID 56), a line-for-line port of
// scripts/missions/soa/3_4_4_Augusts_Heirloom.lua (quest rework C3 S4). Ploh Trishbahk !pos 100.580 -40.150 -63.830
// 257. Its one section (current): Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1514, whose finish completes
// the mission (Beauty and the Beast next); Western Adoulin's Levil plays 143 (an event).
// Kept as the Lua has it: 1514's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AugustsHeirloom : MissionScript
    {
        public AugustsHeirloom() : base(XI.Quests.MissionLog.SoA, "AUGUSTS_HEIRLOOM") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_4_4_Augusts_Heirloom";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.BeautyAndTheBeast,
            });

            b.State(current: true)
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(QuestReply.ProgressEvent(1514))
                .OnEventFinish(Zone.EasternAdoulin, 1514, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(143));
        }
    }
}
