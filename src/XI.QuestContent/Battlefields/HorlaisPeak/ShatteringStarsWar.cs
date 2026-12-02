// Shattering Stars (WAR) (Horlais Peak), a line-for-line port of
// scripts/battlefields/Horlais_Peak/shattering_stars_war.lua (quest rework C3, B1). Index 5, the Warrior's Testimony, a
// Warrior; Maat at MAAT, MAAT + 1, MAAT + 2. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class ShatteringStarsWar : ShatteringStarsBattlefield
    {
        public ShatteringStarsWar()
            : base("SHATTERING_STARS_WAR", Zone.HorlaisPeak, Battlefield.ShatteringStarsWar, 5,
                   Npc.HorlaisPeak.BCEntrance, Npc.HorlaisPeak.BurningCircle, Item.WarriorsTestimony,
                   Text.HorlaisPeak.TESTIMONY_WEARS, Text.HorlaisPeak.TESTIMONY_IS_TORN, Job.War,
                   new[] { 0, 1, 2 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/shattering_stars_war";
    }
}
