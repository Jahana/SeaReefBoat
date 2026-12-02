// Shattering Stars (THF) (Waughroon Shrine), a line-for-line port of
// scripts/battlefields/Waughroon_Shrine/shattering_stars_thf.lua (quest rework C3, B1). Index 7, the Thief's Testimony,
// a Thief; Maat at MAAT + 3, MAAT + 4, MAAT + 5. The shared shape is ShatteringStarsBattlefield's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.WaughroonShrine
{
    public sealed class ShatteringStarsThf : ShatteringStarsBattlefield
    {
        public ShatteringStarsThf()
            : base("SHATTERING_STARS_THF", Zone.WaughroonShrine, Battlefield.ShatteringStarsThf, 7,
                   Npc.WaughroonShrine.BCEntrance, Npc.WaughroonShrine.BurningCircle, Item.ThiefsTestimony,
                   Text.WaughroonShrine.TESTIMONY_WEARS, Text.WaughroonShrine.TESTIMONY_IS_TORN, Job.Thf,
                   new[] { 3, 4, 5 })
        {
        }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Waughroon_Shrine/shattering_stars_thf";
    }
}
