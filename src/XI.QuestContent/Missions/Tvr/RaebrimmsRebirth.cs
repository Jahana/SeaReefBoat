// Raebrimm's Rebirth (The Voracious Resurgence Mission 7-1, Log ID 14, Mission ID 26), a line-for-line port of
// scripts/missions/tvr/7_1_Raebrimms_Rebirth.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward Uran-Mafran of the Maelstrom next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class RaebrimmsRebirth : TvrMission
    {
        public RaebrimmsRebirth()
            : base("RAEBRIMMS_REBIRTH", Mission.Tvr.UranMafranOfTheMaelstrom)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/7_1_Raebrimms_Rebirth";
    }
}
