// Those Who Lurk in Shadows II (A Crystalline Prophecy Mission 6, Log ID 9, Mission ID 5), a line-for-line port of
// scripts/missions/acp/06_Those_Who_Lurk_In_Shadows_II.lua (quest rework C3 A1): one section, the mission current, with
// no handler; the reward Those Who Lurk in Shadows III next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class ThoseWhoLurkInShadowsIi : AcpMission
    {
        public ThoseWhoLurkInShadowsIi()
            : base("THOSE_WHO_LURK_IN_SHADOWS_II", Mission.Acp.ThoseWhoLurkInShadowsIii)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/06_Those_Who_Lurk_In_Shadows_II";
    }
}
