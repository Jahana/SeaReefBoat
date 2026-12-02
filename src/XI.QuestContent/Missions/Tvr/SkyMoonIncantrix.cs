// Sky, Moon, Incantrix (The Voracious Resurgence Mission 6-1, Log ID 14, Mission ID 23), a line-for-line port of
// scripts/missions/tvr/6_1_Sky_Moon_Incantrix.lua (quest rework C3 V2): one section, the mission current, with no
// handler; the reward Nii's Last Stand next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class SkyMoonIncantrix : TvrMission
    {
        public SkyMoonIncantrix()
            : base("SKY_MOON_INCANTRIX", Mission.Tvr.NiisLastStand)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/6_1_Sky_Moon_Incantrix";
    }
}
