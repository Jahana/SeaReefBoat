// Battaru Royale (A Shantotto Ascension Mission 10, Log ID 11, Mission ID 9), a line-for-line port of
// scripts/missions/asa/10_Battaru_Royale.lua (quest rework C3 A4):
// AsaMission's one section, no handler, Romancing the Clone next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class BattaruRoyale : AsaMission
    {
        public BattaruRoyale() : base("BATTARU_ROYALE", Mission.Asa.RomancingTheClone) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/10_Battaru_Royale";
    }
}
