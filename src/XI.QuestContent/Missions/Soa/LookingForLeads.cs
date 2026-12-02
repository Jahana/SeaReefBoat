// Looking for Leads (Seekers of Adoulin Mission 3-5-3, Log ID 12, Mission ID 61), a line-for-line port of
// scripts/missions/soa/3_5_3_Looking_for_Leads.lua (quest rework C3 S4). Its one section (current): Western Adoulin's
// Levil plays 144 (an event); entering Eastern Adoulin's trigger area 3 (the cuboid 4 yalms around Wegellion) plays a
// progressEvent 1517, whose finish completes the mission (the Tintinnabulum, Drifting Northwest next).
// Kept as the Lua has it: 1517's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class LookingForLeads : MissionScript
    {
        public LookingForLeads() : base(XI.Quests.MissionLog.SoA, "LOOKING_FOR_LEADS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_5_3_Looking_for_Leads";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.Tintinnabulum,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.DriftingNorthwest,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(144))
                .OnTriggerAreaEnter(Zone.EasternAdoulin, 3, q => QuestReply.ProgressEvent(1517))
                .OnEventFinish(Zone.EasternAdoulin, 1517, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
