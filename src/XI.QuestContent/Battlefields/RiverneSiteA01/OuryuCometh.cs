// Ouryu Cometh (Riverne Site #A01), a line-for-line port of
// scripts/battlefields/Riverne_Site_A01/ouryu_cometh.lua (quest rework C3, B8). A plain Battlefield: index 0, 60
// minutes for 18, capped at xi.settings.main.MAX_LEVEL, the fixed area 1, entered at Unstable_Displacement with the
// item CLOUD_EVOKER traded (requiredItems), Spatial_Displacement_BC the exit. battlefieldEntry heals the char (the
// file's local healCharacter: Shared/HealCharacter.cs). Two groups by name: Ouryu, with no callback (Ouryu.lua sets WON
// at his death), and Water_Elemental, Earth_Elemental and Ziryu (spawned false). No loot.
using XI.Quests.Authoring;
using XI.QuestContent.Battlefields.Shared;

namespace XI.QuestContent.Battlefields.RiverneSiteA01
{
    public sealed class OuryuCometh : BattlefieldScript
    {
        public OuryuCometh() : base("OURYU_COMETH") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Riverne_Site_A01/ouryu_cometh";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.RiverneSiteA01,
            BattlefieldId = Battlefield.OuryuCometh,
            MaxPlayers = 18,
            LevelCapSetting = "MAX_LEVEL",
            // utils.minutes(60)
            TimeLimit = 60 * 60,
            Index = 0,
            Area = 1,
            EntryNpcs = new[] { Npc.RiverneSiteA01.UnstableDisplacement },
            ExitNpcs = new[] { Npc.RiverneSiteA01.SpatialDisplacementBC },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CloudEvoker },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Ouryu" },
                },
                new BattlefieldGroup
                {
                    Mobs = new[] { "Water_Elemental", "Earth_Elemental", "Ziryu" },
                    Spawned = false,
                },
            },
        };

        // Players are healed when entering the battlefield (the file's local healCharacter, Shared/HealCharacter.cs)
        public override void BattlefieldEntry(IBattlefieldContext q)
        {
            HealCharacter.Heal(q.Player);
        }
    }
}
