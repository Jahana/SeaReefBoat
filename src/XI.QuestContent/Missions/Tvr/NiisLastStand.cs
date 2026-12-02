// Nii's Last Stand (The Voracious Resurgence Mission 6-2, Log ID 14, Mission ID 24), a line-for-line port of
// scripts/missions/tvr/6_2_Niis_Last_Stand.lua (quest rework C3 V2): one section, the mission current, with no handler;
// the reward Dance of the Tengu next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class NiisLastStand : TvrMission
    {
        public NiisLastStand()
            : base("NIIS_LAST_STAND", Mission.Tvr.DanceOfTheTengu)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/6_2_Niis_Last_Stand";
    }
}
