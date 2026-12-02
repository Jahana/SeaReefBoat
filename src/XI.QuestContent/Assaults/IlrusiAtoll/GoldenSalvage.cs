// Assault: Golden Salvage (Ilrusi Atoll, instance 5500), a line-for-line port of
// scripts/assaults/Ilrusi_Atoll/golden_salvage.lua (quest rework C5 A1). Objective: recover the golden figurehead.
// Arrapago Reef's Runic Seal enters through xi.assault.onRunicTrigger (Lua), which finds this content in
// xi.assault.contentsByZone (its table, ZoneHost.AssaultScripts) when the char has the orders, the assault current,
// assaultEntered and AssaultFailed 0 and level 50. The hooks are InstanceAssault's (AssaultScript) but
// onInstanceCreated: one of the twelve Cursed Chests picked to hold the figurehead ('[Chest]NonMimicId'), the twelve
// placed one per region in 12 of the 18 regions (utils.shuffle, then a random point of each), then InstanceAssault's
// (the rune, the lockbox, the four wall NPCs opened, the Percipient Fish and the Cursed Chests spawned, the lockbox's
// listener), then three bridges kept closed. The chest's script sets progress 1 when opened, which completes the run.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults.IlrusiAtoll
{
    public sealed class GoldenSalvage : AssaultScript
    {
        // xi.assault.mission.GOLDEN_SALVAGE, xi.assault.instance.GOLDEN_SALVAGE, xi.assault.assaultArea.ILRUSI_ATOLL
        // (scripts/enum/assault.lua)
        public const int AssaultId = 41;
        public const int Instance = 5500;
        public const int Area = 4;

        // xi.animation.CLOSE_DOOR (scripts/enum/animation.codegen.lua)
        public const int AnimationCloseDoor = 9;

        private const int ZoneId = Zone.IlrusiAtoll;

        public GoldenSalvage() : base(Content)
        {
        }

        public static readonly AssaultData Content = new AssaultData
        {
            ZoneId = ZoneId,
            ZoneFolder = "Ilrusi_Atoll",
            InstanceName = "golden_salvage",
            AssaultId = AssaultId,
            InstanceId = Instance,
            AssaultArea = Area,
            RequiredOrders = KeyItem.IlrusiAssaultOrders,

            // Retail capture coordinates are listed in x, z, y order; setPos takes x, y (height), z.
            RuneOfReleasePos = (380.000, -7.885, 64.999, 0),
            AncientBoxPos = (380.000, -7.752, 61.999, 0),
            ReleasePos = (7, 7),

            // Collision props gating the Golden Salvage area; opened at instance creation.
            WallNpcs = new[] { "_1jp", "_jja", "_jjb", "_1jo" },

            // Progress is set to 1 after opening the chest with the Golden Figurehead.
            SuggestedLevel = 60,
            BasePoints = 1100,
            RequiredProgress = 1,

            Entrance = new AssaultEntrance(Instance, new[] { 219, 41, -4, 0, 60, 4, 1 }, (219, 4), (222, 4)),

            Mobs = new[]
            {
                new AssaultGroup(Mob.IlrusiAtoll.PERCIPIENT_FISH, 7),
                new AssaultGroup(Mob.IlrusiAtoll.CURSED_CHEST, 11),
            },

            AppraisalReward = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.UnappraisedEarring, 7000 },
                    { Item.UnappraisedBox, 3000 },
                },
            },

            BonusLoot = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.Remedy, 10000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiPotionP3, 5000 },
                    { Item.Remedy, 5000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiPotionP3, 1000 },
                    { Item.None, 9000 },
                },
            },
        };

        // Retail captured positions, 18 regions, with some regions having multiple spawn points. TODO: Spawn regions?
        // Fish also seem to have spawn regions as well that need to be captured.
        public static readonly IReadOnlyList<IReadOnlyList<(double X, double Y, double Z)>> ChestSpawnPoints = new[]
        {
            // [ 1]
            new[]
            {
                (222.815, -2.598, -26.028),
                (222.981, -2.374, -31.139),
                (228.292, -2.156, -25.363),
                (228.597, -2.288, -31.253),
            },
            // [ 2]
            new[]
            {
                (254.253, -1.000, 29.583),
                (259.472, -2.000, 24.611),
                (259.739, -1.528, 30.681),
            },
            // [ 3]
            new[]
            {
                (287.048, -2.724, 49.817),
                (290.109, -3.000, 47.068),
            },
            // [ 4]
            new[]
            {
                (302.973, -7.000, -53.250),
                (303.300, -7.500, -56.050),
                (304.196, -7.500, -59.205),
                (306.678, -7.000, -55.765),
                (308.197, -7.500, -58.652),
            },
            // [ 5]
            new[]
            {
                (317.109, -4.491, -22.393),
                (318.279, -7.347, -16.922),
            },
            // [ 6]
            new[]
            {
                (333.867, -16.287, -148.647),
                (336.613, -16.294, -150.729),
                (339.151, -16.018, -187.016),
                (340.843, -16.219, -152.912),
                (342.024, -16.797, -144.020),
            },
            // [ 7]
            new[]
            {
                (345.358, -3.305, 107.569),
                (347.173, -2.837, 112.185),
                (351.337, -3.550, 107.287),
            },
            // [ 8]
            new[]
            {
                (347.386, -16.302, -13.217),
                (349.759, -16.028, -10.616),
            },
            // [ 9]
            new[]
            {
                (368.781, -16.276, -132.078),
                (372.355, -16.502, -127.022),
                (378.170, -15.000, -126.916),
            },
            // [10]
            new[]
            {
                (433.062, -7.499, -121.791),
                (436.278, -7.500, -122.607),
                (438.778, -7.500, -122.998),
            },
            // [11]
            new[]
            {
                (454.148, -7.000, 131.891),
                (455.183, -7.740, 124.322),
                (461.871, -4.575, 123.948),
            },
            // [12]
            new[]
            {
                (467.187, -7.499, 225.479),
                (468.074, -7.499, 229.404),
                (469.415, -7.499, 222.882),
                (471.071, -7.000, 231.699),
                (475.257, -7.500, 226.042),
            },
            // [13]
            new[]
            {
                (463.875, -2.305, 187.548),
                (470.484, -2.239, 187.388),
            },
            // [14]
            new[]
            {
                (506.696, -7.500, 101.896),
                (508.958, -7.500, 106.356),
                (511.790, -7.500, 101.802),
            },
            // [15]
            new[]
            {
                (529.484, -5.110, 254.873),
                (530.257, -6.640, 260.204),
                (541.296, -7.999, 257.660),
                (541.307, -5.643, 253.104),
            },
            // [16]
            new[]
            {
                (536.697, -4.337, 165.781),
                (539.176, -4.912, 171.565),
                (544.142, -7.035, 164.850),
                (545.364, -6.736, 171.748),
            },
            // [17]
            new[]
            {
                (545.765, -16.104, 131.891),
            },
            // [18]
            new[]
            {
                (578.367, -15.782, 97.985),
            },
        };

        public override void OnInstanceCreated(IInstanceContext q)
        {
            var e = q.Facet<IAssaultEngine>();
            var instance = q.Instance;
            int chests = AssaultFramework.MobId(q, ZoneId, Mob.IlrusiAtoll.CURSED_CHEST);

            // Assign a random Cursed Chest to be the one that holds the Golden Figurehead.
            int goldenChestId = chests + e.RandomInt(0, 11);
            instance.SetLocalVar("[Chest]NonMimicId", goldenChestId);

            // Assign 12 Cursed Chests randomly within 18 defined regions, one chest per region.
            var shuffledRegions = AssaultFramework.Shuffle(e, ChestSpawnPoints);

            for (int i = 1; i <= 12; i++)
            {
                int chestId = chests + i - 1;
                var region = shuffledRegions[i - 1];
                var position = region[e.RandomInt(1, region.Count) - 1];
                var cursedChest = e.Mob(chestId, instance);

                if (cursedChest != null)
                {
                    cursedChest.SetSpawn(position.X, position.Y, position.Z, 0);
                }
            }

            base.OnInstanceCreated(q);

            // Keep bridges at _1ji, _1jj and _1jq removed/blocked for Golden Salvage.
            foreach (string bridge in new[] { "_1ji", "_1jj", "_1jq" })
            {
                AssaultFramework.NpcOf(e, ZoneId, bridge, instance).SetAnimation(AnimationCloseDoor);
            }
        }
    }
}
