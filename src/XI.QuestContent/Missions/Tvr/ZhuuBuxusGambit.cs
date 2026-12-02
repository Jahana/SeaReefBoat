// Zhuu Buxu's Gambit (The Voracious Resurgence Mission 2-3, Log ID 14, Mission ID 6), a line-for-line port of
// scripts/missions/tvr/2_3_Zhuu_Buxus_Gambit.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward Star Onion Fortune next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class ZhuuBuxusGambit : TvrMission
    {
        public ZhuuBuxusGambit()
            : base("ZHUU_BUXUS_GAMBIT", Mission.Tvr.StarOnionFortune)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/2_3_Zhuu_Buxus_Gambit";
    }
}
