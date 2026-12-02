// The Doll Whisperer (The Voracious Resurgence Mission 2-5, Log ID 14, Mission ID 8), a line-for-line port of
// scripts/missions/tvr/2_5_The_Doll_Whisperer.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward Dancing Prince next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheDollWhisperer : TvrMission
    {
        public TheDollWhisperer()
            : base("THE_DOLL_WHISPERER", Mission.Tvr.DancingPrince)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/2_5_The_Doll_Whisperer";
    }
}
