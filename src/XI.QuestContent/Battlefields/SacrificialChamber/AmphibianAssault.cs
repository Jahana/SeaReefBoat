// Amphibian Assault (Sacrificial Chamber), a line-for-line port of
// scripts/battlefields/Sacrificial_Chamber/amphibian_assault.lua (quest rework C3, B6). A plain Battlefield: index 2,
// 30 minutes for 6, level cap 60, the Moon Orb traded to _4j0 and worn on entry (A_CRACK_HAS_FORMED), a worn one
// refused (ORB_IS_CRACKED), _4j2 to _4j4 the exit. Two groups by id per area: the four Sahagins (superlink group 1) and
// their wyvern (superlinked, spawned false: Pevv the Riverleaper's pet, Pevv_the_Riverleaper.lua:13); both groups'
// allDeath is the file's own handleDeath (HandleDeath): the win (handleAllMonstersDefeated, the area's armoury crate
// with the 6 loot groups below) once none of the arena's Sahagins and wyvern (QULL_THE_FALLSTOPPER + (area - 1) * 6 +
// 0, 1, 2, 3, 5) is alive.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.SacrificialChamber
{
    public sealed class AmphibianAssault : BattlefieldScript
    {
        public AmphibianAssault() : base("AMPHIBIAN_ASSAULT") { }

        // ID.mob.QULL_THE_FALLSTOPPER
        const string Qull = Mob.SacrificialChamber.QULL_THE_FALLSTOPPER;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Sacrificial_Chamber/amphibian_assault";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.SacrificialChamber,
            BattlefieldId = Battlefield.AmphibianAssault,
            MaxPlayers = 6,
            LevelCap = 60,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 2,
            EntryNpcs = new[] { Npc.SacrificialChamber._4j0 },
            ExitNpcs = new[] { Npc.SacrificialChamber._4j2, Npc.SacrificialChamber._4j3, Npc.SacrificialChamber._4j4 },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.MoonOrb },
                WearMessage = Text.SacrificialChamber.A_CRACK_HAS_FORMED,
                WornMessage = Text.SacrificialChamber.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Qull, 4) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Qull, 10) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Qull, 16) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Qull), // Qull the Fallstopper
                            new BattlefieldMobId(Qull, 1), // Rauu the Whaleswooner
                            new BattlefieldMobId(Qull, 2), // Hyohh the Conchblower
                            new BattlefieldMobId(Qull, 3), // Pevv the Riverleaper
                        },
                        new[]
                        {
                            new BattlefieldMobId(Qull, 6), // Qull the Fallstopper
                            new BattlefieldMobId(Qull, 7), // Rauu the Whaleswooner
                            new BattlefieldMobId(Qull, 8), // Hyohh the Conchblower
                            new BattlefieldMobId(Qull, 9), // Pevv the Riverleaper
                        },
                        new[]
                        {
                            new BattlefieldMobId(Qull, 12), // Qull the Fallstopper
                            new BattlefieldMobId(Qull, 13), // Rauu the Whaleswooner
                            new BattlefieldMobId(Qull, 14), // Hyohh the Conchblower
                            new BattlefieldMobId(Qull, 15), // Pevv the Riverleaper
                        },
                    },

                    SuperlinkGroup = 1,
                    AllDeath = HandleDeath,
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Qull, 5) }, // Sahagins Wyvern
                        new[] { new BattlefieldMobId(Qull, 11) }, // Sahagins Wyvern
                        new[] { new BattlefieldMobId(Qull, 17) }, // Sahagins Wyvern
                    },

                    Superlink = true,
                    Spawned = false,
                    AllDeath = HandleDeath,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 18000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.DivineTorque, 2500 },
                    { Item.EnfeeblingTorque, 2500 },
                    { Item.ShieldTorque, 2500 },
                    { Item.StringTorque, 2500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.PlatinumBeastcoin, 5000 },
                    { Item.FireSpiritPact, 1000 },
                    { Item.ScrollOfAbsorbStr, 1000 },
                    { Item.ScrollOfErase, 1000 },
                    { Item.ScrollOfPhalanx, 1000 },
                    { Item.ScrollOfRaiseIi, 1000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.PlatinumBeastcoin, 5000 },
                    { Item.ChunkOfGoldOre, 500 },
                    { Item.ChunkOfDarksteelOre, 500 },
                    { Item.ChunkOfDarkOre, 500 },
                    { Item.ChunkOfEarthOre, 500 },
                    { Item.ChunkOfFireOre, 500 },
                    { Item.ChunkOfIceOre, 500 },
                    { Item.ChunkOfLightOre, 500 },
                    { Item.ChunkOfLightningOre, 500 },
                    { Item.ChunkOfWaterOre, 500 },
                    { Item.ChunkOfWindOre, 500 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ElementalTorque, 2000 },
                    { Item.EnhancingTorque, 2000 },
                    { Item.EvasionTorque, 2000 },
                    { Item.GuardingTorque, 2000 },
                    { Item.SummoningTorque, 2000 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.Aquamarine, 400 },
                    { Item.Chrysoberyl, 400 },
                    { Item.Fluorite, 400 },
                    { Item.Jadeite, 400 },
                    { Item.Moonstone, 400 },
                    { Item.Painite, 400 },
                    { Item.Sunstone, 400 },
                    { Item.Zircon, 400 },
                    { Item.BlackRock, 400 },
                    { Item.BlueRock, 400 },
                    { Item.GreenRock, 400 },
                    { Item.PurpleRock, 400 },
                    { Item.RedRock, 400 },
                    { Item.TranslucentRock, 400 },
                    { Item.WhiteRock, 400 },
                    { Item.YellowRock, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.MahoganyLog, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.SteelIngot, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.CoralFragment, 400 },
                    { Item.HiReraiser, 200 },
                    { Item.VileElixirP1, 200 },
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }

        // the file's local handleDeath(battlefield, mob): an alternate death handler to check all mobs including the
        // wyvern; once none of the arena's Sahagins and wyvern is alive, content:handleAllMonstersDefeated
        static void HandleDeath(IBattlefieldContext q, IBattlefieldMob mob)
        {
            int baseMobId = q.Engine.ZoneMobId(Zone.SacrificialChamber, Mob.SacrificialChamber.QULL_THE_FALLSTOPPER)
                .Value + (q.Battlefield.Area - 1) * 6;
            foreach (int mobOffset in new[] { 0, 1, 2, 3, 5 })
            {
                var battlefieldMob = q.Engine.MobById(baseMobId + mobOffset);
                if (battlefieldMob != null && battlefieldMob.IsAlive)
                {
                    return;
                }
            }

            q.Framework.HandleAllMonstersDefeated(mob);
        }
    }
}
