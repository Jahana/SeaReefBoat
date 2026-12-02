// Those Who Lurk in Shadows I (A Crystalline Prophecy Mission 5, Log ID 9, Mission ID 4), a line-for-line port of
// scripts/missions/acp/05_Those_Who_Lurk_In_Shadows_I.lua (quest rework C3 A1): one section, the mission current, with
// no handler; the reward Those Who Lurk in Shadows II next (AcpMission).
namespace XI.QuestContent.Missions.Acp
{
    public sealed class ThoseWhoLurkInShadowsI : AcpMission
    {
        public ThoseWhoLurkInShadowsI()
            : base("THOSE_WHO_LURK_IN_SHADOWS_I", Mission.Acp.ThoseWhoLurkInShadowsIi)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/05_Those_Who_Lurk_In_Shadows_I";
    }
}
