// Enemy of the Empire II (A Shantotto Ascension Mission 6, Log ID 11, Mission ID 5), a line-for-line port of
// scripts/missions/asa/06_Enemy_Of_The_Empire_II.lua (quest rework C3 A3): AsaMission's one section, no handler, Sugar-
// Coated Subterfuge next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class EnemyOfTheEmpireIi : AsaMission
    {
        public EnemyOfTheEmpireIi() : base("ENEMY_OF_THE_EMPIRE_II", Mission.Asa.SugarCoatedSubterfuge) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/06_Enemy_Of_The_Empire_II";
    }
}
