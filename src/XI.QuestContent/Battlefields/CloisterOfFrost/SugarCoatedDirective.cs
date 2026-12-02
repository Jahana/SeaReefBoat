// Sugar-Coated Directive (Cloister of Frost, A Shantotto Ascension Mission 4's fight), a line-for-line port of
// scripts/battlefields/Cloister_of_Frost/sugar-coated_directive.lua (quest rework C3 A4), on
// SugarCoatedDirectiveBattlefield: index 4, entered at IP_Entrance with the Domina's Azure Seal (Mission[11][3]Shiva at
// 1) and left at Ice_Protocrystal; its prime is SHIVA_PRIME_ASA (+0, +1, +2 by area).
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.CloisterOfFrost
{
    public sealed class SugarCoatedDirective : SugarCoatedDirectiveBattlefield
    {
        public SugarCoatedDirective() : base("SUGAR_COATED_DIRECTIVE_CLOISTER_OF_FROST", Zone.CloisterOfFrost,
                                             Battlefield.SugarCoatedDirectiveCloisterOfFrost, 4,
                                             Npc.CloisterOfFrost.IPEntrance, Npc.CloisterOfFrost.IceProtocrystal,
                                             KeyItem.DominasAzureSeal, "Shiva", "SHIVA_PRIME_ASA") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Cloister_of_Frost/sugar-coated_directive";
    }
}
