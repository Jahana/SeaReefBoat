// Sugar-Coated Directive (Cloister of Tides, A Shantotto Ascension Mission 4's fight), a line-for-line port of
// scripts/battlefields/Cloister_of_Tides/sugar-coated_directive.lua (quest rework C3 A4), on
// SugarCoatedDirectiveBattlefield: index 3, entered at WP_Entrance with the Domina's Cerulean Seal
// (Mission[11][3]Leviathan at 1) and left at Water_Protocrystal; its prime is LEVIATHAN_PRIME_ASA (+0, +1, +2 by area).
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.CloisterOfTides
{
    public sealed class SugarCoatedDirective : SugarCoatedDirectiveBattlefield
    {
        public SugarCoatedDirective() : base("SUGAR_COATED_DIRECTIVE_CLOISTER_OF_TIDES", Zone.CloisterOfTides,
                                             Battlefield.SugarCoatedDirectiveCloisterOfTides, 3,
                                             Npc.CloisterOfTides.WPEntrance, Npc.CloisterOfTides.WaterProtocrystal,
                                             KeyItem.DominasCeruleanSeal, "Leviathan", "LEVIATHAN_PRIME_ASA") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Cloister_of_Tides/sugar-coated_directive";
    }
}
