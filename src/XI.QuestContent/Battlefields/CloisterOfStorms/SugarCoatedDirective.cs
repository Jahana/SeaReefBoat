// Sugar-Coated Directive (Cloister of Storms, A Shantotto Ascension Mission 4's fight), a line-for-line port of
// scripts/battlefields/Cloister_of_Storms/sugar-coated_directive.lua (quest rework C3 A4), on
// SugarCoatedDirectiveBattlefield: index 4, entered at LP_Entrance with the Domina's Violet Seal (Mission[11][3]Ramuh
// at 1) and left at Lightning_Protocrystal; its prime is RAMUH_PRIME_ASA (+0, +1, +2 by area).
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.CloisterOfStorms
{
    public sealed class SugarCoatedDirective : SugarCoatedDirectiveBattlefield
    {
        public SugarCoatedDirective() : base("SUGAR_COATED_DIRECTIVE_CLOISTER_OF_STORMS", Zone.CloisterOfStorms,
                                             Battlefield.SugarCoatedDirectiveCloisterOfStorms, 4,
                                             Npc.CloisterOfStorms.LPEntrance,
                                             Npc.CloisterOfStorms.LightningProtocrystal,
                                             KeyItem.DominasVioletSeal, "Ramuh", "RAMUH_PRIME_ASA") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Cloister_of_Storms/sugar-coated_directive";
    }
}
