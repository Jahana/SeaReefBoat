// Ode of Life Bestowing (A Crystalline Prophecy Mission 11, Log ID 9, Mission ID 10), a line-for-line port of
// scripts/missions/acp/11_Ode_Of_Life_Bestowing.lua (quest rework C3 A1): one section, the mission current, with no
// handler; the reward A Crystalline Prophecy Fin next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class OdeOfLifeBestowing : AcpMission
    {
        public OdeOfLifeBestowing()
            : base("ODE_OF_LIFE_BESTOWING", Mission.Acp.ACrystallineProphecyFin)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/11_Ode_Of_Life_Bestowing";
    }
}
