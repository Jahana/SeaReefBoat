// Sugar-Coated Directive (Cloister of Gales, A Shantotto Ascension Mission 4's fight), a line-for-line port of
// scripts/battlefields/Cloister_of_Gales/sugar-coated_directive.lua (quest rework C3 A4), on
// SugarCoatedDirectiveBattlefield: index 4, entered at WP_Entrance with the Domina's Emerald Seal (Mission[11][3]Garuda
// at 1) and left at Wind_Protocrystal; its prime is GARUDA_PRIME_ASA (+0, +1, +2 by area). Kept as the Lua has it: the
// zone's IDs.lua has no TIME_IN_THE_BATTLEFIELD_IS_UP, so the framework's time-up raises on every tick and the fight
// never ends by time (no #timeup flow; the fake check "c3 A4 bf: time up" pins it).
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.CloisterOfGales
{
    public sealed class SugarCoatedDirective : SugarCoatedDirectiveBattlefield
    {
        public SugarCoatedDirective() : base("SUGAR_COATED_DIRECTIVE_CLOISTER_OF_GALES", Zone.CloisterOfGales,
                                             Battlefield.SugarCoatedDirectiveCloisterOfGales, 4,
                                             Npc.CloisterOfGales.WPEntrance, Npc.CloisterOfGales.WindProtocrystal,
                                             KeyItem.DominasEmeraldSeal, "Garuda", "GARUDA_PRIME_ASA") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Cloister_of_Gales/sugar-coated_directive";
    }
}
