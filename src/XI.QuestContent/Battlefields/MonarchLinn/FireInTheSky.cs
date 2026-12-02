// Fire in the Sky (Monarch Linn), a line-for-line port of
// scripts/battlefields/Monarch_Linn/fire_in_the_sky.lua (quest rework C3, B8). A plain Battlefield: index 2, 15 minutes
// for 18, level cap 40, 2500 experience for the win (grantXP), entered at SD_Entrance with the key item MONARCH_BEARD
// (each member's; used up on entry: TORN_FROM_YOUR_HANDS), SD_BCNM_Exit_1, SD_BCNM_Exit_2 and SD_BCNM_Exit_3 the exits.
// One group by name: Razon, whose allDeath (the file's own) wins (handleAllMonstersDefeated, the area's armoury crate
// with the 3 loot groups below) while the battlefield's local var phase (Razon.lua's) is below 4.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.MonarchLinn
{
    public sealed class FireInTheSky : BattlefieldScript
    {
        public FireInTheSky() : base("FIRE_IN_THE_SKY") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Monarch_Linn/fire_in_the_sky";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.MonarchLinn,
            BattlefieldId = Battlefield.FireInTheSky,
            MaxPlayers = 18,
            LevelCap = 40,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.MonarchLinn.SDEntrance },
            ExitNpcs = new[] { Npc.MonarchLinn.SDBCNMExit1, Npc.MonarchLinn.SDBCNMExit2, Npc.MonarchLinn.SDBCNMExit3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.MonarchBeard },
                Message = Text.MonarchLinn.TORN_FROM_YOUR_HANDS,
            },
            GrantXP = 2500,
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Razon" },
                    AllDeath = AllDeath,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.None, 9750 },
                    { Item.CloudEvoker, 250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 5000 },
                    { Item.ThugsZamburak, 2500 },
                    { Item.HorrorVoulge, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 3500 },
                    { Item.CrossbowmansRing, 2000 },
                    { Item.WoodsmanRing, 1500 },
                    { Item.EtherRing, 3000 },
                },
            },
        };

        // the group's allDeath: the win unless Razon's phase has reached 4 (Razon.lua's self-destruct)
        static void AllDeath(IBattlefieldContext q, IBattlefieldMob mob)
        {
            // If Razon dies from self-destruct, everyone gets kicked out anyway, but this keeps the chest from
            // spawning.
            if (q.Battlefield.LocalVar("phase") < 4)
            {
                q.Framework.HandleAllMonstersDefeated(mob);
            }
        }
    }
}
