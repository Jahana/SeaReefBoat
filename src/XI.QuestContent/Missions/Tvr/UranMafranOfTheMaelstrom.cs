// Uran-Mafran of the Maelstrom (The Voracious Resurgence Mission 7-2, Log ID 14, Mission ID 27), a line-for-line port
// of scripts/missions/tvr/7_2_Uran_Mafran_of_the_Maelstrom.lua (quest rework C3 V3): one section, the mission current,
// with no handler; the reward Koru-Moru's Hypothesis next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class UranMafranOfTheMaelstrom : TvrMission
    {
        public UranMafranOfTheMaelstrom()
            : base("URAN_MAFRAN_OF_THE_MAELSTROM", Mission.Tvr.KoruMorusHypothesis)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/7_2_Uran_Mafran_of_the_Maelstrom";
    }
}
