// Shattering Stars (SAM) (Chamber of Oracles), a line-for-line port of
// scripts/battlefields/Chamber_of_Oracles/shattering_stars_sam.lua (quest rework C3, B1). Index 2, the Samurai's
// Testimony, a Samurai; Maat at MAAT, MAAT + 1, MAAT + 2. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.ChamberOfOracles
{
    public sealed class ShatteringStarsSam : ShatteringStarsBattlefield
    {
        public ShatteringStarsSam()
            : base("SHATTERING_STARS_SAM", Zone.ChamberOfOracles, Battlefield.ShatteringStarsSam, 2,
                   Npc.ChamberOfOracles.SCEntrance, Npc.ChamberOfOracles.ShimmeringCircle, Item.SamuraisTestimony,
                   Text.ChamberOfOracles.TESTIMONY_WEARS, Text.ChamberOfOracles.TESTIMONY_IS_TORN, Job.Sam,
                   new[] { 0, 1, 2 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Chamber_of_Oracles/shattering_stars_sam";
    }
}
