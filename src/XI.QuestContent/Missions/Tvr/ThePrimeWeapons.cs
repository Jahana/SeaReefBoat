// The Prime Weapons (The Voracious Resurgence Mission 9-4, Log ID 14, Mission ID 36), a line-for-line port of
// scripts/missions/tvr/9_4_The_Prime_Weapons.lua (quest rework C3 V3): one section, the mission current, with no
// handler; the reward To Movalpolos next (TvrMission).
namespace XI.QuestContent.Missions.Tvr
{
    public sealed class ThePrimeWeapons : TvrMission
    {
        public ThePrimeWeapons()
            : base("THE_PRIME_WEAPONS", Mission.Tvr.ToMovalpolos)
        {
        }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/tvr/9_4_The_Prime_Weapons";
    }
}
