// An Awful Autopsy (Qu'Bia Arena, BCNM50, Comet Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/awful_autopsy.lua (quest rework C3, B5). A plain Battlefield: index 15, 15 minutes
// for 3, level cap 50, the Comet Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Two groups by id per area: Chahnameed's Stomach, and his Intestine, Liver
// and Chahnameed himself, spawned false; each group's death is the file's own handleDeath (HandleDeath): the win
// (handleAllMonstersDefeated, the area's armoury crate, armouryCrates, with the 4 loot groups below) once none of the
// arena's four (CHAHNAMEEDS_STOMACH + (area - 1) * 5 + 0 to 3) is alive. onBattlefieldTick (after the base tick) spawns
// the adds on a timer, the battlefield's local var Phase counting them: while the Stomach lives, the Intestine when 480
// seconds are left, the Liver at 360, Chahnameed at 120 (timedSpawns), each set by the Stomach (math.randomInt(-1, 1) *
// 0.5 off it in x and z) and on its target.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class AwfulAutopsy : BattlefieldScript
    {
        public AwfulAutopsy() : base("AWFUL_AUTOPSY") { }

        // ID.mob.CHAHNAMEEDS_STOMACH
        const string Stomach = Mob.QubiaArena.CHAHNAMEEDS_STOMACH;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/awful_autopsy";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.AwfulAutopsy,
            MaxPlayers = 3,
            LevelCap = 50,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 15,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.CometOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Stomach, 4) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Stomach, 9) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Stomach, 14) },
            },
            Groups =
            {
                // Chahnameed's Stomach
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Stomach) },
                        new[] { new BattlefieldMobId(Stomach, 5) },
                        new[] { new BattlefieldMobId(Stomach, 10) },
                    },
                    Death = HandleDeath,
                },

                // Chahnameed's Intestine, Chahnameed's Liver, Chahnameed
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Stomach, 1),
                            new BattlefieldMobId(Stomach, 2),
                            new BattlefieldMobId(Stomach, 3),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Stomach, 6),
                            new BattlefieldMobId(Stomach, 7),
                            new BattlefieldMobId(Stomach, 8),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Stomach, 11),
                            new BattlefieldMobId(Stomach, 12),
                            new BattlefieldMobId(Stomach, 13),
                        },
                    },
                    Death = HandleDeath,
                    Spawned = false,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 15000 },
                },
                Rolled(3, new BattlefieldLootGroup
                {
                    { Item.UndeadSkin, 10000 },
                }),
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.ManaCirclet, 620 },
                    { Item.RivalRibbon, 620 },
                    { Item.ShockMask, 620 },
                    { Item.SuperRibbon, 620 },
                    { Item.IvoryMitts, 620 },
                    { Item.RushGloves, 620 },
                    { Item.SlyGauntlets, 620 },
                    { Item.SpikedFingerGauntlets, 620 },
                    { Item.EsotericMantle, 620 },
                    { Item.HeavyMantle, 620 },
                    { Item.SnipersMantle, 620 },
                    { Item.TemplarsMantle, 620 },
                    { Item.BenignNecklace, 620 },
                    { Item.HatefulCollar, 620 },
                    { Item.IntellectTorque, 620 },
                    { Item.StormGorget, 620 },
                }),
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.MahoganyLog, 400 },
                    { Item.EbonyLog, 400 },
                    { Item.PetrifiedLog, 400 },
                    { Item.ChunkOfMythrilOre, 400 },
                    { Item.ChunkOfGoldOre, 400 },
                    { Item.ChunkOfDarksteelOre, 400 },
                    { Item.ChunkOfPlatinumOre, 400 },
                    { Item.MythrilIngot, 400 },
                    { Item.GoldIngot, 400 },
                    { Item.DarksteelIngot, 400 },
                    { Item.PlatinumIngot, 400 },
                    { Item.RamHorn, 400 },
                    { Item.CoralFragment, 400 },
                    { Item.DemonHorn, 400 },
                    { Item.HandfulOfWyvernScales, 400 },
                    { Item.RamSkin, 400 },
                    { Item.ManticoreHide, 400 },
                    { Item.WyvernSkin, 400 },
                    { Item.ScrollOfFreeze, 400 },
                    { Item.ScrollOfQuake, 400 },
                    { Item.ScrollOfRaiseIi, 400 },
                    { Item.ScrollOfRegenIii, 400 },
                    { Item.FireSpiritPact, 400 },
                    { Item.LightSpiritPact, 400 },
                    { Item.Reraiser, 200 },
                    { Item.VileElixir, 200 },
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }

        // Table of timed spawns for Chahnameed and his organs. Intestine at 8 minutes, Liver at 6 minutes, Chahnameed
        // at 2 minutes: [phase] = { time, offset }
        static readonly (int Time, int Offset)[] TimedSpawns =
        {
            (480, 1),
            (360, 2),
            (120, 3),
        };

        // We will call this function whenever one of the mobs in the battlefield dies to allow for early victory (the
        // file's local handleDeath(battlefield, mob), each group's death). The death count the engine passes is not
        // read
        static void HandleDeath(IBattlefieldContext q, IBattlefieldMob mob, int deathCount)
        {
            int baseId = q.Engine.ZoneMobId(Zone.QubiaArena, Stomach).Value + (q.Battlefield.Area - 1) * 5;

            for (int i = 0; i <= 3; i++)
            {
                var entity = q.Engine.MobById(baseId + i);
                if (entity != null && entity.IsAlive)
                {
                    return;
                }
            }

            q.Framework.HandleAllMonstersDefeated(mob);
        }

        public override void OnBattlefieldTick(IBattlefieldContext q, int tick)
        {
            base.OnBattlefieldTick(q, tick);

            var battlefield = q.Battlefield;
            int phase = (int)battlefield.LocalVar("Phase");
            if (phase == 3)
            {
                return;
            }

            // Find out what battlefield we're in and fetch the correct base ID
            int stomachId = q.Engine.ZoneMobId(Zone.QubiaArena, Stomach).Value + (battlefield.Area - 1) * 5;
            var stomach = q.Engine.MobById(stomachId);

            // If Chahnameed's Stomach is defeated, nothing else to do here.
            if (stomach == null || !stomach.IsAlive)
            {
                return;
            }

            // Fetch position and target of the stomach every tick to have it ready for spawning adds.
            if (battlefield.RemainingTime <= TimedSpawns[phase].Time)
            {
                battlefield.SetLocalVar("Phase", phase + 1);

                int addEntityId = stomachId + TimedSpawns[phase].Offset;
                var addEntity = q.Engine.MobById(addEntityId);
                if (addEntity == null)
                {
                    return;
                }

                var stomachPosition = stomach.GetPos();
                // the arguments in the Lua's order: the x offset's roll, then the z offset's
                double x = stomachPosition.X + q.Engine.RandomInt(-1, 1) * 0.5;
                double z = stomachPosition.Z + q.Engine.RandomInt(-1, 1) * 0.5;
                addEntity.SetSpawn(x, stomachPosition.Y, z, stomachPosition.Rot);

                q.Engine.SpawnMob(addEntityId);

                // Have the freshly spawned add attack the stomachs target
                var stomachTarget = stomach.GetTarget();
                if (stomachTarget != null)
                {
                    addEntity.UpdateEnmity(stomachTarget);
                }
            }
        }
    }
}
