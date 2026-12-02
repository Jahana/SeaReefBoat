// Shattering Stars (WHM) (Balga's Dais), a line-for-line port of
// scripts/battlefields/Balgas_Dais/shattering_stars_whm.lua (quest rework C3, B1). Index 6, the White Mage's Testimony,
// a White Mage; Maat at MAAT + 3, MAAT + 4, MAAT + 5. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class ShatteringStarsWhm : ShatteringStarsBattlefield
    {
        public ShatteringStarsWhm()
            : base("SHATTERING_STARS_WHM", Zone.BalgasDais, Battlefield.ShatteringStarsWhm, 6,
                   Npc.BalgasDais.BCEntrance, Npc.BalgasDais.BurningCircle, Item.WhiteMagesTestimony,
                   Text.BalgasDais.TESTIMONY_WEARS, Text.BalgasDais.TESTIMONY_IS_TORN, Job.Whm,
                   new[] { 3, 4, 5 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/shattering_stars_whm";
    }
}
