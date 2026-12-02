// Star Onion Fortune (The Voracious Resurgence Mission 2-4, Log ID 14, Mission ID 7), a line-for-line port of
// scripts/missions/tvr/2_4_Star_Onion_Fortune.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward The Doll Whisperer next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class StarOnionFortune : TvrMission
    {
        public StarOnionFortune()
            : base("STAR_ONION_FORTUNE", Mission.Tvr.TheDollWhisperer)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/2_4_Star_Onion_Fortune";
    }
}
