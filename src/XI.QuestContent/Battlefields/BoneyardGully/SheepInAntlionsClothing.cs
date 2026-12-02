// Sheep in Antlion's Clothing (Boneyard Gully), a line-for-line port of
// scripts/battlefields/Boneyard_Gully/sheep_in_antlions_clothing.lua (quest rework C3, B8). A plain Battlefield: index
// 2, 15 minutes for 18, level cap 75, 2500 experience for the win (grantXP), entered at _081 with the key item
// MIASMA_FILTER (each member's; used up on entry, with no message), _082, _084 and _086 the exits. Two groups by id per
// area: Tuchulcha, whose death wins (handleAllMonstersDefeated, the area's armoury crate with the 3 loot groups below),
// and the Swift, Shrewd and Armored Hunters. setupBattlefield puts the area's three hunters at three of its eleven
// positions (utils.permgen's order) and gives Tuchulcha the next three as its sand pits (local vars sand_pit1 to 3,
// Tuchulcha.lua's). Superlink false in both groups (the engine default).
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.BoneyardGully
{
    public sealed class SheepInAntlionsClothing : BattlefieldScript
    {
        public SheepInAntlionsClothing() : base("SHEEP_IN_ANTLIONS_CLOTHING") { }

        // ID.mob.TUCHULCHA
        const string Tuchulcha = Mob.BoneyardGully.TUCHULCHA;

        // Possible Swift, Armored, and Shrewd Hunter Antlion spawn positions as well as possible Sandpit locations
        // for Tuchulcha: per area, eleven { x, y, z, rot }
        static readonly Dictionary<int, double[][]> AntlionPositions = new Dictionary<int, double[][]>
        {
            [1] = new[]
            {
                new[] { -516, 0.0, -517, 171 },
                new[] { -533, 0.2, -460, 171 },
                new[] { -552, 2.2, -440, 171 },
                new[] { -570, -3.6, -464, 171 },
                new[] { -589, 0.2, -484, 171 },
                new[] { -527, 0.2, -471, 171 },
                new[] { -530, 0.3, -478, 171 },
                new[] { -574, 0.6, -478, 171 },
                new[] { -560, 0.0, -476, 171 },
                new[] { -596, 0.2, -478, 171 },
                new[] { -570, 3.0, -433, 171 },
            },
            [2] = new[]
            {
                new[] { 43, 0.0, 40, 7 },
                new[] { 27, 0.2, 99, 7 },
                new[] { 7, 2.2, 117, 7 },
                new[] { -11, -3.4, 96, 7 },
                new[] { -30, 0.2, 76, 7 },
                new[] { 32, 0.2, 89, 7 },
                new[] { 29, 0.3, 82, 7 },
                new[] { -15, 0.6, 82, 7 },
                new[] { -1, 0.0, 84, 7 },
                new[] { -37, 0.2, 82, 7 },
                new[] { -11, 3.0, 127, 7 },
            },
            [3] = new[]
            {
                new[] { 522, 0.0, 528, 240 },
                new[] { 505, 0.2, 585, 240 },
                new[] { 486, 2.2, 605, 240 },
                new[] { 468, -3.4, 575, 240 },
                new[] { 449, 0.2, 555, 240 },
                new[] { 511, 0.2, 568, 240 },
                new[] { 508, 0.3, 561, 240 },
                new[] { 464, 0.6, 561, 240 },
                new[] { 478, 0.0, 563, 240 },
                new[] { 442, 0.2, 561, 240 },
                new[] { 468, 3.0, 606, 240 },
            },
        };

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Boneyard_Gully/sheep_in_antlions_clothing";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.BoneyardGully,
            BattlefieldId = Battlefield.SheepInAntlionsClothing,
            MaxPlayers = 18,
            LevelCap = 75,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.BoneyardGully._081 },
            ExitNpcs = new[] { Npc.BoneyardGully._082, Npc.BoneyardGully._084, Npc.BoneyardGully._086 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.MiasmaFilter },
            },
            GrantXP = 2500,
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Tuchulcha, 4) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Tuchulcha, 10) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Tuchulcha, 16) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Tuchulcha) },
                        new[] { new BattlefieldMobId(Tuchulcha, 6) },
                        new[] { new BattlefieldMobId(Tuchulcha, 12) },
                    },
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Tuchulcha, 1),
                            new BattlefieldMobId(Tuchulcha, 2),
                            new BattlefieldMobId(Tuchulcha, 3),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Tuchulcha, 7),
                            new BattlefieldMobId(Tuchulcha, 8),
                            new BattlefieldMobId(Tuchulcha, 9),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Tuchulcha, 13),
                            new BattlefieldMobId(Tuchulcha, 14),
                            new BattlefieldMobId(Tuchulcha, 15),
                        },
                    },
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
                    { Item.None, 1500 },
                    { Item.SquareOfGalateia, 2500 },
                    { Item.SquareOfKejusuSatin, 2500 },
                    { Item.PotOfViridianUrushi, 3500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.None, 7500 },
                    { Item.Hagun, 500 },
                    { Item.MartialAxe, 500 },
                    { Item.MartialWand, 500 },
                    { Item.ForagersMantle, 500 },
                    { Item.HarmoniasTorque, 500 },
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }

        // content.groups[group].mobIds[area][index]: the mob id the group lists there (group and index 1-based, as the
        // Lua)
        int GroupMobId(IBattlefieldContext q, int group, int area, int index)
        {
            var id = Data.Groups[group - 1].AreaMobIds[area - 1][index - 1];
            return q.Engine.ZoneMobId(Data.ZoneId, id.Key).Value + id.Offset;
        }

        public override void SetupBattlefield(IBattlefieldContext q)
        {
            int area = q.Battlefield.Area;
            if (!AntlionPositions.TryGetValue(area, out var positions))
            {
                return;
            }

            // Using the permgen utility to generate a random order of unique indices.
            var order = q.Engine.Permgen(positions.Length);

            // Assign positions to the Swift, Armored, and Shrewd Antlions
            for (int i = 1; i <= 3; i++)
            {
                var mob = q.Engine.MobById(GroupMobId(q, 2, area, i));
                if (mob != null)
                {
                    var pos = positions[order[i - 1] - 1];
                    mob.SetPos(pos[0], pos[1], pos[2], (int)pos[3]);
                }
            }

            // Assign 3 unique sandpit destinations for Tuchulcha
            var tuchulcha = q.Engine.MobById(GroupMobId(q, 1, area, 1));
            if (tuchulcha != null)
            {
                tuchulcha.SetLocalVar("sand_pit1", (uint)order[3]);
                tuchulcha.SetLocalVar("sand_pit2", (uint)order[4]);
                tuchulcha.SetLocalVar("sand_pit3", (uint)order[5]);
            }
        }
    }
}
