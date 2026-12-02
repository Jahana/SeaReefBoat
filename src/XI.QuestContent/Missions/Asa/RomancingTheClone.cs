// Romancing the Clone (A Shantotto Ascension Mission 11, Log ID 11, Mission ID 10), a line-for-line port of
// scripts/missions/asa/11_Romancing_The_Clone.lua (quest rework C3 A4):
// AsaMission's one section, no handler, Sisters in Arms next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class RomancingTheClone : AsaMission
    {
        public RomancingTheClone() : base("ROMANCING_THE_CLONE", Mission.Asa.SistersInArms) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/11_Romancing_The_Clone";
    }
}
