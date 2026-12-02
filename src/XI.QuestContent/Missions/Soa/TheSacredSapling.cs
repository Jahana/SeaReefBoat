// The Sacred Sapling (Seekers of Adoulin Mission 4-3-3, Log ID 12, Mission ID 86), a line-for-line port of
// scripts/missions/soa/4_3_3_The_Sacred_Sapling.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257. Its one section (current): Eastern Adoulin's Ploh Trishbahk plays a
// progressEvent 1528 (257, 0, 3, 0, 25163255, 6221159, 4095, 0), whose finish completes the mission (Tree Grafting
// next); Western Adoulin's Levil plays 165 (an event).
// Kept as the Lua has it: 1528's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheSacredSapling : MissionScript
    {
        public TheSacredSapling() : base(XI.Quests.MissionLog.SoA, "THE_SACRED_SAPLING") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_3_The_Sacred_Sapling";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TreeGrafting,
            });

            b.State(current: true)
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                .OnTrigger(QuestReply.ProgressEvent(1528, 257, 0, 3, 0, 25163255, 6221159, 4095, 0))
                .OnEventFinish(Zone.EasternAdoulin, 1528, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(165));
        }
    }
}
