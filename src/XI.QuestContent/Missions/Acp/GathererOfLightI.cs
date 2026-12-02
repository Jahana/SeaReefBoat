// Gatherer of Light I (A Crystalline Prophecy Mission 3, Log ID 9, Mission ID 2), a line-for-line port of
// scripts/missions/acp/03_Gatherer_Of_Light_I.lua (quest rework C3 A1): one section, the mission current, with no
// handler; the reward Gatherer of Light II next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class GathererOfLightI : AcpMission
    {
        public GathererOfLightI()
            : base("GATHERER_OF_LIGHT_I", Mission.Acp.GathererOfLightIi)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/03_Gatherer_Of_Light_I";
    }
}
