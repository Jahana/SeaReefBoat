// Seeds of Doubt (Seekers of Adoulin Mission 4-4-1, Log ID 12, Mission ID 94), a line-for-line port of
// scripts/missions/soa/4_4_1_Seeds_of_Doubt.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257, Chalvava !pos -318.000 -1.000 -318.000 258. Its one section (current):
// Western Adoulin's Levil plays an event 40 (256, 0, 1, 0, 0, 0, 4095, 4); Eastern Adoulin's Ploh Trishbahk plays a
// progressEvent 1540; Rala Waterways' Chalvava plays a progressEvent 367 (258, 3033627, 1756, utils.MAX_UINT32 - 6266,
// 20780, 121, 554049, 0), whose finish completes the mission (The Tomatoes of Wrath next).
// Kept as the Lua has it: 367's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class SeedsOfDoubt : MissionScript
    {
        public SeedsOfDoubt() : base(XI.Quests.MissionLog.SoA, "SEEDS_OF_DOUBT") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_4_1_Seeds_of_Doubt";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheTomatoesOfWrath,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 1, 0, 0, 0, 4095, 4))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(QuestReply.ProgressEvent(1540))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.Chalvava)
                .OnTrigger(QuestReply.ProgressEvent(367, 258, 3033627, 1756, unchecked((int)(uint.MaxValue - 6266)),
                    20780, 121, 554049, 0))
                .OnEventFinish(Zone.RalaWaterways, 367, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
