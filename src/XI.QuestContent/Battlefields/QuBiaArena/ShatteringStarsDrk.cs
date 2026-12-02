// Shattering Stars (DRK) (Qu'Bia Arena), a line-for-line port of
// scripts/battlefields/QuBia_Arena/shattering_stars_drk.lua (quest rework C3, B1). Index 6, the Dark Knight's
// Testimony, a Dark Knight; Maat at MAAT + 3, MAAT + 4, MAAT + 5. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class ShatteringStarsDrk : ShatteringStarsBattlefield
    {
        public ShatteringStarsDrk()
            : base("SHATTERING_STARS_DRK", Zone.QubiaArena, Battlefield.ShatteringStarsDrk, 6,
                   Npc.QubiaArena.BCEntrance, Npc.QubiaArena.BurningCircle, Item.DarkKnightsTestimony,
                   Text.QubiaArena.TESTIMONY_WEARS, Text.QubiaArena.TESTIMONY_IS_TORN, Job.Drk,
                   new[] { 3, 4, 5 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/shattering_stars_drk";
    }
}
