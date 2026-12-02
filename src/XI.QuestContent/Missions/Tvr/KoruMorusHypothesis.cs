// Koru-Moru's Hypothesis (The Voracious Resurgence Mission 7-3, Log ID 14, Mission ID 28), a line-for-line port of
// scripts/missions/tvr/7_3_Koru_Morus_Hypothesis.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward Altennia Burns Bright next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class KoruMorusHypothesis : TvrMission
    {
        public KoruMorusHypothesis()
            : base("KORU_MORUS_HYPOTHESIS", Mission.Tvr.AltenniaBurnsBright)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/7_3_Koru_Morus_Hypothesis";
    }
}
