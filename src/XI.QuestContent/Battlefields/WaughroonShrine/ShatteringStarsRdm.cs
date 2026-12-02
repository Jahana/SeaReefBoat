// Shattering Stars (RDM) (Waughroon Shrine), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/shattering_stars_rdm.lua (quest rework C3, B1). Index 6, the Red Mage's
// Testimony, a Red Mage; Maat at MAAT, MAAT + 1, MAAT + 2. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class ShatteringStarsRdm : ShatteringStarsBattlefield
    {
        public ShatteringStarsRdm()
            : base("SHATTERING_STARS_RDM", Zone.WaughroonShrine, Battlefield.ShatteringStarsRdm, 6,
                   Npc.WaughroonShrine.BCEntrance, Npc.WaughroonShrine.BurningCircle, Item.RedMagesTestimony,
                   Text.WaughroonShrine.TESTIMONY_WEARS, Text.WaughroonShrine.TESTIMONY_IS_TORN, Job.Rdm,
                   new[] { 0, 1, 2 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/shattering_stars_rdm";
    }
}
