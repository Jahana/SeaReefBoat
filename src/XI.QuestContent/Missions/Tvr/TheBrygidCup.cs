// The Brygid Cup (The Voracious Resurgence Mission 1-3, Log ID 14, Mission ID 2), a line-for-line port of
// scripts/missions/tvr/1_3_The_Brygid_Cup.lua (quest rework C3 V1): one section, the mission current, with no handler;
// the reward The Destiny Destroyers next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheBrygidCup : TvrMission
    {
        public TheBrygidCup()
            : base("THE_BRYGID_CUP", Mission.Tvr.TheDestinyDestroyers)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/1_3_The_Brygid_Cup";
    }
}
