// The Cardian's Duty (The Voracious Resurgence Mission 2-2, Log ID 14, Mission ID 5), a line-for-line port of
// scripts/missions/tvr/2_2_The_Cardians_Duty.lua (quest rework C3 V1): one section, the mission current, with no
// handler; the reward Zhuu Buxu's Gambit next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class TheCardiansDuty : TvrMission
    {
        public TheCardiansDuty()
            : base("THE_CARDIANS_DUTY", Mission.Tvr.ZhuuBuxusGambit)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/2_2_The_Cardians_Duty";
    }
}
