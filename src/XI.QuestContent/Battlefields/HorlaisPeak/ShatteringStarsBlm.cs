// Shattering Stars (BLM) (Horlais Peak), a line-for-line port of
// scripts/battlefields/Horlais_Peak/shattering_stars_blm.lua (quest rework C3, B1). Index 6, the Black Mage's
// Testimony, a Black Mage; Maat at MAAT + 3, MAAT + 4, MAAT + 5. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.HorlaisPeak
{
    public sealed class ShatteringStarsBlm : ShatteringStarsBattlefield
    {
        public ShatteringStarsBlm()
            : base("SHATTERING_STARS_BLM", Zone.HorlaisPeak, Battlefield.ShatteringStarsBlm, 6,
                   Npc.HorlaisPeak.BCEntrance, Npc.HorlaisPeak.BurningCircle, Item.BlackMagesTestimony,
                   Text.HorlaisPeak.TESTIMONY_WEARS, Text.HorlaisPeak.TESTIMONY_IS_TORN, Job.Blm,
                   new[] { 3, 4, 5 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Horlais_Peak/shattering_stars_blm";
    }
}
