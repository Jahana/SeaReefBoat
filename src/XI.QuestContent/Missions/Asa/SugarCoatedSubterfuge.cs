// Sugar-Coated Subterfuge (A Shantotto Ascension Mission 7, Log ID 11, Mission ID 6), a line-for-line port of
// scripts/missions/asa/07_Sugar-Coated_Subterfuge.lua (quest rework C3 A3): AsaMission's one section, no handler,
// Shantotto in Chains next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class SugarCoatedSubterfuge : AsaMission
    {
        public SugarCoatedSubterfuge() : base("SUGAR_COATED_SUBTERFUGE", Mission.Asa.ShantottoInChains) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/07_Sugar-Coated_Subterfuge";
    }
}
