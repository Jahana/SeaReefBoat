// The Echo Awakens (A Crystalline Prophecy Mission 2, Log ID 9, Mission ID 1), a line-for-line port of
// scripts/missions/acp/02_The_Echo_Awakens.lua (quest rework C3 A1): one section, the mission current, with no handler;
// the reward Gatherer of Light I next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class TheEchoAwakens : AcpMission
    {
        public TheEchoAwakens()
            : base("THE_ECHO_AWAKENS", Mission.Acp.GathererOfLightI)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/02_The_Echo_Awakens";
    }
}
