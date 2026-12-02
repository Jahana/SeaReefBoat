// Shattering Stars (PLD) (Qu'Bia Arena), a line-for-line port of
// scripts/battlefields/QuBia_Arena/shattering_stars_pld.lua (quest rework C3, B1). Index 5, the Paladin's Testimony, a
// Paladin; Maat at MAAT, MAAT + 1, MAAT + 2. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class ShatteringStarsPld : ShatteringStarsBattlefield
    {
        public ShatteringStarsPld()
            : base("SHATTERING_STARS_PLD", Zone.QubiaArena, Battlefield.ShatteringStarsPld, 5,
                   Npc.QubiaArena.BCEntrance, Npc.QubiaArena.BurningCircle, Item.PaladinsTestimony,
                   Text.QubiaArena.TESTIMONY_WEARS, Text.QubiaArena.TESTIMONY_IS_TORN, Job.Pld,
                   new[] { 0, 1, 2 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/shattering_stars_pld";
    }
}
