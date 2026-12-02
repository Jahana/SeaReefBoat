// Shattering Stars (BRD) (Qu'Bia Arena), a line-for-line port of
// scripts/battlefields/QuBia_Arena/shattering_stars_brd.lua (quest rework C3, B1). Index 7, the Bard's Testimony, a
// Bard; Maat at MAAT + 6, MAAT + 7, MAAT + 8. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class ShatteringStarsBrd : ShatteringStarsBattlefield
    {
        public ShatteringStarsBrd()
            : base("SHATTERING_STARS_BRD", Zone.QubiaArena, Battlefield.ShatteringStarsBrd, 7,
                   Npc.QubiaArena.BCEntrance, Npc.QubiaArena.BurningCircle, Item.BardsTestimony,
                   Text.QubiaArena.TESTIMONY_WEARS, Text.QubiaArena.TESTIMONY_IS_TORN, Job.Brd,
                   new[] { 6, 7, 8 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/shattering_stars_brd";
    }
}
