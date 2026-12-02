// The Merciless One (Seekers of Adoulin Mission 3-1-1, Log ID 12, Mission ID 38), a line-for-line port of
// scripts/missions/soa/3_1_1_The_Merciless_One.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256 (the Lua
// header's `!addmission 12 37` names the mission before). Its one section (current): Western Adoulin's Levil plays
// 138 (an event); entering Eastern Adoulin's trigger area 1 (the cuboid 7 yalms around Ploh Trishbahk, registered by
// the zone's onInitialize) plays 1509, whose finish completes the mission (A Curse from the Past next).
// Kept as the Lua has it: 1509's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheMercilessOne : MissionScript
    {
        public TheMercilessOne() : base(XI.Quests.MissionLog.SoA, "THE_MERCILESS_ONE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_1_1_The_Merciless_One";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ACurseFromThePast,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(138))
                .OnTriggerAreaEnter(Zone.EasternAdoulin, 1, q => QuestReply.ProgressEvent(1509))
                .OnEventFinish(Zone.EasternAdoulin, 1509, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
