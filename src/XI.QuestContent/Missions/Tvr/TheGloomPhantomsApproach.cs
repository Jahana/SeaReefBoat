// The Gloom Phantom's Approach (The Voracious Resurgence Mission 1-2, Log ID 14, Mission ID 1), a line-for-line port of
// scripts/missions/tvr/1_2_The_Gloom_Phantoms_Approach.lua (quest rework C3 V1): one section, the mission current, with
// no handler; the reward The Brygid Cup next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheGloomPhantomsApproach : TvrMission
    {
        public TheGloomPhantomsApproach()
            : base("THE_GLOOM_PHANTOMS_APPROACH", Mission.Tvr.TheBrygidCup)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/1_2_The_Gloom_Phantoms_Approach";
    }
}
