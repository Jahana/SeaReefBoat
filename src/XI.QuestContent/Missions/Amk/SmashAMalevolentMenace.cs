// Smash! A Malevolent Menace (A Moogle Kupo d'Etat Mission 14, Log ID 10, Mission ID 13), a line-for-line port of
// scripts/missions/amk/14_Smash_A_Malevolent_Menace.lua (quest rework C3 A3): UpperJeunoDoorMission's section, its
// reward an empty table (no next mission).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class SmashAMalevolentMenace : UpperJeunoDoorMission
    {
        public SmashAMalevolentMenace() : base("SMASH_A_MALEVOLENT_MENACE", null) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/14_Smash_A_Malevolent_Menace";
    }
}
