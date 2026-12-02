// Shattering Stars (DRG) (Chamber of Oracles), a line-for-line port of
// scripts/battlefields/Chamber_of_Oracles/shattering_stars_drg.lua (quest rework C3, B1). Index 4, the Dragoon's
// Testimony, a Dragoon; Maat at MAAT + 6, MAAT + 8, MAAT + 10; Maat's wyvern (Maats_Wyvern; the Lua's `-- Wyvern`
// comment) at MAAT + 7, MAAT + 9, MAAT + 11, not spawned with the fight. The shared shape is
// ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ChamberOfOracles
{
    public sealed class ShatteringStarsDrg : ShatteringStarsBattlefield
    {
        public ShatteringStarsDrg()
            : base("SHATTERING_STARS_DRG", Zone.ChamberOfOracles, Battlefield.ShatteringStarsDrg, 4,
                   Npc.ChamberOfOracles.SCEntrance, Npc.ChamberOfOracles.ShimmeringCircle, Item.DragoonsTestimony,
                   Text.ChamberOfOracles.TESTIMONY_WEARS, Text.ChamberOfOracles.TESTIMONY_IS_TORN, Job.Drg,
                   new[] { 6, 8, 10 }, new[] { 7, 9, 11 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Chamber_of_Oracles/shattering_stars_drg";
    }
}
