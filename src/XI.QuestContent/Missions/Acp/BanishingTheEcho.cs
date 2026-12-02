// Banishing the Echo (A Crystalline Prophecy Mission 10, Log ID 9, Mission ID 9), a line-for-line port of
// scripts/missions/acp/10_Banishing_The_Echo.lua (quest rework C3 A1): one section, the mission current, with no
// handler; the reward Ode of Life Bestowing next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class BanishingTheEcho : AcpMission
    {
        public BanishingTheEcho()
            : base("BANISHING_THE_ECHO", Mission.Acp.OdeOfLifeBestowing)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/10_Banishing_The_Echo";
    }
}
