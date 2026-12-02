// Project Shantottofication (A Shantotto Ascension Mission 13, Log ID 11, Mission ID 12), a line-for-line port of
// scripts/missions/asa/13_Project_Shantottofication.lua (quest rework C3 A4):
// AsaMission's one section, no handler, An Uneasy Peace next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class ProjectShantottofication : AsaMission
    {
        public ProjectShantottofication() : base("PROJECT_SHANTOTTOFICATION", Mission.Asa.AnUneasyPeace) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/13_Project_Shantottofication";
    }
}
