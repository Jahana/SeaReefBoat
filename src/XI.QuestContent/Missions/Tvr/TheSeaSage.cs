// The Sea Sage (The Voracious Resurgence Mission 5-5, Log ID 14, Mission ID 22), a line-for-line port of
// scripts/missions/tvr/5_5_The_Sea_Sage.lua (quest rework C3 V2): one section, the mission current, with no handler;
// the reward Sky, Moon, Incantrix next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheSeaSage : TvrMission
    {
        public TheSeaSage()
            : base("THE_SEA_SAGE", Mission.Tvr.SkyMoonIncantrix)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/5_5_The_Sea_Sage";
    }
}
