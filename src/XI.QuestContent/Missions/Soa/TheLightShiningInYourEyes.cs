// The Light Shining in Your Eyes (Seekers of Adoulin Mission 2-1-1, Log ID 12, Mission ID 12), a line-for-line port of
// scripts/missions/soa/2_1_1_The_Light_Shining_in_Your_Eyes.lua (quest rework C3 S1). Levil !pos -87.204 3.350 12.655
// 256. Its one section (current): Levil plays 9, whose finish completes the mission (The Heirloom next).
// Kept as the Lua has it: 9's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheLightShiningInYourEyes : MissionScript
    {
        public TheLightShiningInYourEyes() : base(XI.Quests.MissionLog.SoA, "THE_LIGHT_SHINING_IN_YOUR_EYES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_1_1_The_Light_Shining_in_Your_Eyes";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheHeirloom,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q => QuestReply.ProgressEvent(9))
                .OnEventFinish(Zone.WesternAdoulin, 9, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
