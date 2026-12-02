// Shattering Stars (BST) (Waughroon Shrine), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/shattering_stars_bst.lua (quest rework C3, B1). Index 8, the Beastmaster's
// Testimony, a Beastmaster; Maat at MAAT + 6, MAAT + 8, MAAT + 10; Maat's pet (Maats_Pet) at MAAT + 7, MAAT + 9, MAAT +
// 11, not spawned with the fight. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class ShatteringStarsBst : ShatteringStarsBattlefield
    {
        public ShatteringStarsBst()
            : base("SHATTERING_STARS_BST", Zone.WaughroonShrine, Battlefield.ShatteringStarsBst, 8,
                   Npc.WaughroonShrine.BCEntrance, Npc.WaughroonShrine.BurningCircle, Item.BeastmastersTestimony,
                   Text.WaughroonShrine.TESTIMONY_WEARS, Text.WaughroonShrine.TESTIMONY_IS_TORN, Job.Bst,
                   new[] { 6, 8, 10 }, new[] { 7, 9, 11 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/shattering_stars_bst";
    }
}
