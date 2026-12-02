// Shattering Stars (MNK) (Balga's Dais), a line-for-line port of
// scripts/battlefields/Balgas_Dais/shattering_stars_mnk.lua (quest rework C3, B1). Index 5, the Monk's Testimony, a
// Monk; Maat at MAAT, MAAT + 1, MAAT + 2. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class ShatteringStarsMnk : ShatteringStarsBattlefield
    {
        public ShatteringStarsMnk()
            : base("SHATTERING_STARS_MNK", Zone.BalgasDais, Battlefield.ShatteringStarsMnk, 5,
                   Npc.BalgasDais.BCEntrance, Npc.BalgasDais.BurningCircle, Item.MonksTestimony,
                   Text.BalgasDais.TESTIMONY_WEARS, Text.BalgasDais.TESTIMONY_IS_TORN, Job.Mnk,
                   new[] { 0, 1, 2 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/shattering_stars_mnk";
    }
}
