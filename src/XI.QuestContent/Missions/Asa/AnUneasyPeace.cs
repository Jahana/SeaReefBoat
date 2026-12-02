// An Uneasy Peace (A Shantotto Ascension Mission 14, Log ID 11, Mission ID 13), a line-for-line port of
// scripts/missions/asa/14_An_Uneasy_Peace.lua (quest rework C3 A4):
// AsaMission's one section, no handler, A Shantotto Ascension Fin next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class AnUneasyPeace : AsaMission
    {
        public AnUneasyPeace() : base("AN_UNEASY_PEACE", Mission.Asa.AShantottoAscensionFin) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/14_An_Uneasy_Peace";
    }
}
