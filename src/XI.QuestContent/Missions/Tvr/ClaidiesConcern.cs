// Claidie's Concern (The Voracious Resurgence Mission 3-2, Log ID 14, Mission ID 10), a line-for-line port of
// scripts/missions/tvr/3_2_Claidies_Concern.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward Curilla Unleashed next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class ClaidiesConcern : TvrMission
    {
        public ClaidiesConcern()
            : base("CLAIDIES_CONCERN", Mission.Tvr.CurillaUnleashed)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/3_2_Claidies_Concern";
    }
}
