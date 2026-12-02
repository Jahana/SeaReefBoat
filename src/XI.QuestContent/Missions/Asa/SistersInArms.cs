// Sisters in Arms (A Shantotto Ascension Mission 12, Log ID 11, Mission ID 11), a line-for-line port of
// scripts/missions/asa/12_Sisters_In_Arms.lua (quest rework C3 A4):
// AsaMission's one section, no handler, Project Shantottofication next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class SistersInArms : AsaMission
    {
        public SistersInArms() : base("SISTERS_IN_ARMS", Mission.Asa.ProjectShantottofication) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/12_Sisters_In_Arms";
    }
}
