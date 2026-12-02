// Shattering Stars (SMN) (Balga's Dais), a line-for-line port of
// scripts/battlefields/Balgas_Dais/shattering_stars_smn.lua (quest rework C3, B1). Index 7, the Summoner's Testimony, a
// Summoner; Maat at MAAT + 6, MAAT + 8, MAAT + 10; Maat's avatar (Maats_Avatar) at MAAT + 7, MAAT + 9, MAAT + 11, not
// spawned with the fight. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BalgasDais
{
    public sealed class ShatteringStarsSmn : ShatteringStarsBattlefield
    {
        public ShatteringStarsSmn()
            : base("SHATTERING_STARS_SMN", Zone.BalgasDais, Battlefield.ShatteringStarsSmn, 7,
                   Npc.BalgasDais.BCEntrance, Npc.BalgasDais.BurningCircle, Item.SummonersTestimony,
                   Text.BalgasDais.TESTIMONY_WEARS, Text.BalgasDais.TESTIMONY_IS_TORN, Job.Smn,
                   new[] { 6, 8, 10 }, new[] { 7, 9, 11 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Balgas_Dais/shattering_stars_smn";
    }
}
