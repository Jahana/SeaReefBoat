// Shattering Stars (NIN) (Chamber of Oracles), a line-for-line port of
// scripts/battlefields/Chamber_of_Oracles/shattering_stars_nin.lua (quest rework C3, B1). Index 3, the Ninja's
// Testimony, a Ninja; Maat at MAAT + 3, MAAT + 4, MAAT + 5. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ChamberOfOracles
{
    public sealed class ShatteringStarsNin : ShatteringStarsBattlefield
    {
        public ShatteringStarsNin()
            : base("SHATTERING_STARS_NIN", Zone.ChamberOfOracles, Battlefield.ShatteringStarsNin, 3,
                   Npc.ChamberOfOracles.SCEntrance, Npc.ChamberOfOracles.ShimmeringCircle, Item.NinjasTestimony,
                   Text.ChamberOfOracles.TESTIMONY_WEARS, Text.ChamberOfOracles.TESTIMONY_IS_TORN, Job.Nin,
                   new[] { 3, 4, 5 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Chamber_of_Oracles/shattering_stars_nin";
    }
}
