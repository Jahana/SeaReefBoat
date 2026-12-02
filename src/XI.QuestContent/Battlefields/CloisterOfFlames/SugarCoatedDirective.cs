// Sugar-Coated Directive (Cloister of Flames, A Shantotto Ascension Mission 4's fight), a line-for-line port of
// scripts/battlefields/Cloister_of_Flames/sugar-coated_directive.lua (quest rework C3 A4), on
// SugarCoatedDirectiveBattlefield: index 3, entered at FP_Entrance with the Domina's Scarlet Seal (Mission[11][3]Ifrit
// at 1) and left at Fire_Protocrystal; its prime is IFRIT_PRIME_ASA (+0, +1, +2 by area).
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.CloisterOfFlames
{
    public sealed class SugarCoatedDirective : SugarCoatedDirectiveBattlefield
    {
        public SugarCoatedDirective() : base("SUGAR_COATED_DIRECTIVE_CLOISTER_OF_FLAMES", Zone.CloisterOfFlames,
                                             Battlefield.SugarCoatedDirectiveCloisterOfFlames, 3,
                                             Npc.CloisterOfFlames.FPEntrance, Npc.CloisterOfFlames.FireProtocrystal,
                                             KeyItem.DominasScarletSeal, "Ifrit", "IFRIT_PRIME_ASA") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Cloister_of_Flames/sugar-coated_directive";
    }
}
