// Those Who Lurk in Shadows III (A Crystalline Prophecy Mission 7, Log ID 9, Mission ID 6), a line-for-line port of
// scripts/missions/acp/07_Those_Who_Lurk_In_Shadows_III.lua (quest rework C3 A1): one section, the mission current,
// with no handler; the reward Remember Me in Your Dreams next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class ThoseWhoLurkInShadowsIii : AcpMission
    {
        public ThoseWhoLurkInShadowsIii()
            : base("THOSE_WHO_LURK_IN_SHADOWS_III", Mission.Acp.RememberMeInYourDreams)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/07_Those_Who_Lurk_In_Shadows_III";
    }
}
