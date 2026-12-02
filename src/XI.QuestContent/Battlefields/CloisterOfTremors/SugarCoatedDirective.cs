// Sugar-Coated Directive (Cloister of Tremors, A Shantotto Ascension Mission 4's fight), a line-for-line port of
// scripts/battlefields/Cloister_of_Tremors/sugar-coated_directive.lua (quest rework C3 A4), on
// SugarCoatedDirectiveBattlefield: index 4, entered at EP_Entrance with the Domina's Amber Seal (Mission[11][3]Titan at
// 1) and left at Earth_Protocrystal; its prime is TITAN_PRIME_ASA (+0, +1, +2 by area).
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.CloisterOfTremors
{
    public sealed class SugarCoatedDirective : SugarCoatedDirectiveBattlefield
    {
        public SugarCoatedDirective() : base("SUGAR_COATED_DIRECTIVE_CLOISTER_OF_TREMORS", Zone.CloisterOfTremors,
                                             Battlefield.SugarCoatedDirectiveCloisterOfTremors, 4,
                                             Npc.CloisterOfTremors.EPEntrance, Npc.CloisterOfTremors.EarthProtocrystal,
                                             KeyItem.DominasAmberSeal, "Titan", "TITAN_PRIME_ASA") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Cloister_of_Tremors/sugar-coated_directive";
    }
}
