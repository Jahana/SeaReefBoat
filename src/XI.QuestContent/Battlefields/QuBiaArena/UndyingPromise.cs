// Undying Promise (Qu'Bia Arena, BCNM40, Star Orb), a line-for-line port of
// scripts/battlefields/QuBia_Arena/undying_promise.lua (quest rework C3, B5). A plain Battlefield: index 12, 15 minutes
// for 3, level cap 40, the Star Orb traded to BC_Entrance and worn on entry (A_CRACK_HAS_FORMED), a worn orb refused
// (ORB_IS_CRACKED), Burning_Circle the exit. Two groups by id per area: Ghul-I-Beaban as a Dark Knight, and as a Black
// Mage, spawned false; neither has a callback. onBattlefieldTick (after the base tick, until the battlefield's local
// var battlefieldWon is set): once neither is spawned, at the place the last one's mob script kept, the Dark Knight
// comes back while it has died fewer than three times (deaths), the Black Mage under five; at five battlefieldWon is
// set and handleAllMonstersDefeated called (the area's armoury crate, armouryCrates, with the 6 loot groups below).
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class UndyingPromise : BattlefieldScript
    {
        public UndyingPromise() : base("UNDYING_PROMISE") { }

        // ID.mob.GHUL_I_BEABAN
        const string Ghul = Mob.QubiaArena.GHUL_I_BEABAN;

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/undying_promise";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.UndyingPromise,
            MaxPlayers = 3,
            LevelCap = 40,
            // utils.minutes(15)
            TimeLimit = 15 * 60,
            Index = 12,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.StarOrb },
                WearMessage = Text.QubiaArena.A_CRACK_HAS_FORMED,
                WornMessage = Text.QubiaArena.ORB_IS_CRACKED,
            },
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Ghul, 2) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Ghul, 5) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Ghul, 8) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Ghul) },
                        new[] { new BattlefieldMobId(Ghul, 3) },
                        new[] { new BattlefieldMobId(Ghul, 6) },
                    },
                },

                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Ghul, 1) },
                        new[] { new BattlefieldMobId(Ghul, 4) },
                        new[] { new BattlefieldMobId(Ghul, 7) },
                    },
                    Spawned = false,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.Gil, 10000, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.CalveleysDagger, 1000 },
                    { Item.JongleursDagger, 1000 },
                    { Item.Kagehide, 1000 },
                    { Item.Ohaguro, 1000 },
                    { Item.JennetShield, 4000 },
                    { Item.BlackRock, 100 },
                    { Item.BlueRock, 100 },
                    { Item.GreenRock, 100 },
                    { Item.PurpleRock, 100 },
                    { Item.RedRock, 100 },
                    { Item.TranslucentRock, 100 },
                    { Item.WhiteRock, 100 },
                    { Item.YellowRock, 100 },
                    { Item.Ametrine, 100 },
                    { Item.BlackPearl, 100 },
                    { Item.Garnet, 100 },
                    { Item.Goshenite, 100 },
                    { Item.Pearl, 100 },
                    { Item.Peridot, 100 },
                    { Item.Sphene, 100 },
                    { Item.Turquoise, 100 },
                    { Item.MythrilBeastcoin, 100 },
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.VileElixir, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BehourdLance, 1000 },
                    { Item.Mutilator, 1000 },
                    { Item.Raifu, 1000 },
                    { Item.TourneyPatas, 1000 },
                    { Item.ElegantShield, 4000 },
                    { Item.BlackRock, 100 },
                    { Item.BlueRock, 100 },
                    { Item.GreenRock, 100 },
                    { Item.PurpleRock, 100 },
                    { Item.RedRock, 100 },
                    { Item.TranslucentRock, 100 },
                    { Item.WhiteRock, 100 },
                    { Item.YellowRock, 100 },
                    { Item.Ametrine, 100 },
                    { Item.BlackPearl, 100 },
                    { Item.Garnet, 100 },
                    { Item.Goshenite, 100 },
                    { Item.Pearl, 100 },
                    { Item.Peridot, 100 },
                    { Item.Sphene, 100 },
                    { Item.Turquoise, 100 },
                    { Item.MythrilBeastcoin, 100 },
                    { Item.RosewoodLog, 100 },
                    { Item.OakLog, 100 },
                    { Item.Reraiser, 100 },
                },
                new BattlefieldLootGroup
                {
                    { Item.ScrollOfIceSpikes, 3000 },
                    { Item.ScrollOfRefresh, 2000 },
                    { Item.ScrollOfUtsusemiNi, 2000 },
                    { Item.EbonyLog, 3000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.FireSpiritPact, 2000 },
                    { Item.ScrollOfAbsorbStr, 1000 },
                    { Item.ScrollOfErase, 2000 },
                    { Item.ScrollOfPhalanx, 2000 },
                    { Item.GoldIngot, 1500 },
                    { Item.DarksteelIngot, 1500 },
                },
                Rolled(2, new BattlefieldLootGroup
                {
                    { Item.BoneChip, 10000 },
                }),
            },
        };

        // quantity = n: the group is rolled n times
        static BattlefieldLootGroup Rolled(int quantity, BattlefieldLootGroup group)
        {
            group.Quantity = quantity;

            return group;
        }

        public override void OnBattlefieldTick(IBattlefieldContext q, int tick)
        {
            base.OnBattlefieldTick(q, tick);

            var battlefield = q.Battlefield;

            // If we have won, stop everything.
            if (battlefield.LocalVar("battlefieldWon") != 0)
            {
                return;
            }

            int baseId = q.Engine.ZoneMobId(Zone.QubiaArena, Ghul).Value + (battlefield.Area - 1) * 3;

            var darkKnight = q.Engine.MobById(baseId);
            if (darkKnight == null)
            {
                return;
            }

            var blackMage = q.Engine.MobById(baseId + 1);
            if (blackMage == null)
            {
                return;
            }

            if (darkKnight.IsSpawned || blackMage.IsSpawned)
            {
                return;
            }

            // If we reach here, Ghul-I-Beaban is dead, get the position before he despawns
            double xPos = battlefield.LocalVar("xPos") / 100 * (1 - 2 * battlefield.LocalVar("xPosSign"));
            double yPos = battlefield.LocalVar("yPos") / 100 * (1 - 2 * battlefield.LocalVar("yPosSign"));
            double zPos = battlefield.LocalVar("zPos") / 100 * (1 - 2 * battlefield.LocalVar("zPosSign"));
            double rPos = battlefield.LocalVar("rPos");

            // Check how many times we've defeated Ghul-I-Beaban and spawn the appropriate job
            double deaths = battlefield.LocalVar("deaths");

            if (deaths < 3)
            {
                darkKnight.Spawn();
                darkKnight.SetPos(xPos, yPos, zPos, (int)rPos);
                return;
            }
            else if (deaths < 5)
            {
                blackMage.Spawn();
                blackMage.SetPos(xPos, yPos, zPos, (int)rPos);
                return;
            }

            // If we make it all the way here, we win
            battlefield.SetLocalVar("battlefieldWon", 1);
            q.Framework.HandleAllMonstersDefeated(null);
        }
    }
}
