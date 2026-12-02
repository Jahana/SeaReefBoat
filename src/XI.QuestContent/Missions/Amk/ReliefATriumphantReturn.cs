// Relief! A Triumphant Return (A Moogle Kupo d'Etat Mission 11, Log ID 10, Mission ID 10), a line-for-line port of
// scripts/missions/amk/11_Relief_A_Triumphant_Return.lua (quest rework C3 A3): UpperJeunoDoorMission's section, Joy!
// Summoned to a Fabulous Fete next.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class ReliefATriumphantReturn : UpperJeunoDoorMission
    {
        public ReliefATriumphantReturn()
            : base("RELIEF_A_TRIUMPHANT_RETURN", Mission.Amk.JoySummonedToAFabulousFete) { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/11_Relief_A_Triumphant_Return";
    }
}
