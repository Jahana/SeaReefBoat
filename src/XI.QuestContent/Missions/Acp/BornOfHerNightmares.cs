// Born of Her Nightmares (A Crystalline Prophecy Mission 9, Log ID 9, Mission ID 8), a line-for-line port of
// scripts/missions/acp/09_Born_Of_Her_Nightmares.lua (quest rework C3 A1): one section, the mission current, with no
// handler; the reward Banishing the Echo next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class BornOfHerNightmares : AcpMission
    {
        public BornOfHerNightmares()
            : base("BORN_OF_HER_NIGHTMARES", Mission.Acp.BanishingTheEcho)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/09_Born_Of_Her_Nightmares";
    }
}
