// Fountain of Trouble (A Shantotto Ascension Mission 9, Log ID 11, Mission ID 8), a line-for-line port of
// scripts/missions/asa/09_Fountain_Of_Trouble.lua (quest rework C3 A4):
// AsaMission's one section, no handler, Battaru Royale next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class FountainOfTrouble : AsaMission
    {
        public FountainOfTrouble() : base("FOUNTAIN_OF_TROUBLE", Mission.Asa.BattaruRoyale) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/09_Fountain_Of_Trouble";
    }
}
