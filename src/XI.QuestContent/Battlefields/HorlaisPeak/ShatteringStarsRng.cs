// Shattering Stars (RNG) (Horlais Peak), a line-for-line port of
// scripts/battlefields/Horlais_Peak/shattering_stars_rng.lua (quest rework C3, B1). Index 7, the Ranger's Testimony, a
// Ranger; Maat at MAAT + 6, MAAT + 7, MAAT + 8. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class ShatteringStarsRng : ShatteringStarsBattlefield
    {
        public ShatteringStarsRng()
            : base("SHATTERING_STARS_RNG", Zone.HorlaisPeak, Battlefield.ShatteringStarsRng, 7,
                   Npc.HorlaisPeak.BCEntrance, Npc.HorlaisPeak.BurningCircle, Item.RangersTestimony,
                   Text.HorlaisPeak.TESTIMONY_WEARS, Text.HorlaisPeak.TESTIMONY_IS_TORN, Job.Rng,
                   new[] { 6, 7, 8 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/shattering_stars_rng";
    }
}
