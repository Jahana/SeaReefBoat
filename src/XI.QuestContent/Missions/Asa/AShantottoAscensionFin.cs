// A Shantotto Ascension Fin (A Shantotto Ascension Mission 15, Log ID 11, Mission ID 14), a line-for-line port of
// scripts/missions/asa/15_A_Shantotto_Ascension_Fin.lua (quest rework C3 A4):
// AsaMission's one section, no handler, the empty reward (no next mission).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class AShantottoAscensionFin : AsaMission
    {
        public AShantottoAscensionFin() : base("A_SHANTOTTO_ASCENSION_FIN", null) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/15_A_Shantotto_Ascension_Fin";
    }
}
