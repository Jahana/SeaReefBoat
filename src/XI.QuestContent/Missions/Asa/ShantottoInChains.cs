// Shantotto in Chains (A Shantotto Ascension Mission 8, Log ID 11, Mission ID 7), a line-for-line port of
// scripts/missions/asa/08_Shantotto_In_Chains.lua (quest rework C3 A3): AsaMission's one section, no handler, Fountain
// of Trouble next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class ShantottoInChains : AsaMission
    {
        public ShantottoInChains() : base("SHANTOTTO_IN_CHAINS", Mission.Asa.FountainOfTrouble) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/08_Shantotto_In_Chains";
    }
}
