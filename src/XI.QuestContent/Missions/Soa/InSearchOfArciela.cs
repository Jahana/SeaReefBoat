// In Search of Arciela (Seekers of Adoulin Mission 3-5-2, Log ID 12, Mission ID 59), a line-for-line port of
// scripts/missions/soa/3_5_2_In_Search_of_Arciela.lua (quest rework C3 S4). Its one section (current): Eastern
// Adoulin's Ploh Trishbahk plays 1516 (a progressEvent made important once: Event priority the first time, Default
// priority after it); Western Adoulin's Levil plays a progressEvent 137, whose finish completes the mission (Looking
// for Leads next).
// Kept as the Lua has it: 137's finish completes on any option; importantOnce sets 1516's priority whatever its kind.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class InSearchOfArciela : MissionScript
    {
        public InSearchOfArciela() : base(XI.Quests.MissionLog.SoA, "IN_SEARCH_OF_ARCIELA") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_5_2_In_Search_of_Arciela";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.LookingForLeads,
            });

            b.State(current: true)
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                    .OnTrigger(QuestReply.ProgressEvent(1516).ImportantOnce())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.ProgressEvent(137))
                .OnEventFinish(Zone.WesternAdoulin, 137, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
