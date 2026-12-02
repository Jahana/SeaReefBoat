// Gatherer of Light II (A Crystalline Prophecy Mission 4, Log ID 9, Mission ID 3), a line-for-line port of
// scripts/missions/acp/04_Gatherer_Of_Light_II.lua (quest rework C3 A1): one section, the mission current, with no
// handler; the reward Those Who Lurk in Shadows I next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class GathererOfLightIi : AcpMission
    {
        public GathererOfLightIi()
            : base("GATHERER_OF_LIGHT_II", Mission.Acp.ThoseWhoLurkInShadowsI)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/04_Gatherer_Of_Light_II";
    }
}
