// Maat on the Rampage (The Voracious Resurgence Mission 8-1, Log ID 14, Mission ID 30), a line-for-line port of
// scripts/missions/tvr/8_1_Maat_on_the_Rampage.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward Not Just a Pretty Face next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class MaatOnTheRampage : TvrMission
    {
        public MaatOnTheRampage()
            : base("MAAT_ON_THE_RAMPAGE", Mission.Tvr.NotJustAPrettyFace)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/8_1_Maat_on_the_Rampage";
    }
}
