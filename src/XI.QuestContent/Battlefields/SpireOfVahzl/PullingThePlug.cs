// Pulling the Plug (Spire of Vahzl), a line-for-line port of
// scripts/battlefields/Spire_of_Vahzl/pulling_the_plug.lua (quest rework C3, B8). A plain Battlefield: index 1, 30
// minutes for 18, level cap 50, no trusts (allowTrusts false, the default), 3000 experience for the win (grantXP),
// entered at _0n0 with the key item CENSER_OF_ACRIMONY (each member's; used up on entry: FADES_INTO_NOTHINGNESS), _0n1,
// _0n2 and _0n3 the exits. Two groups by name: Memory_Receptacle_Red, whose death wins (handleAllMonstersDefeated, the
// area's armoury crate with the 4 loot groups below), and Memory_Receptacle_Shield, Contemplator, Ingurgitator, Repiner
// and Neoingurgitator (spawned false). content.positions (a proxy field, read by Memory_Receptacle_Red.lua:56 when the
// red receptacle engages): per area the shields' eight formation positions. onBattlefieldTick (after the base tick):
// once the moveTimer the red receptacle armed is reached (GetSystemTime), a new formation position (math.randomInt,
// never the last one), each living shield of the area pathed to its point of it, and the timer 30 s on.
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.SpireOfVahzl
{
    public sealed class PullingThePlug : BattlefieldScript
    {
        public PullingThePlug() : base("PULLING_THE_PLUG") { }

        // ID.mob.MEMORY_RECEPTACLE_RED
        const string Red = Mob.SpireOfVahzl.MEMORY_RECEPTACLE_RED;

        // ID.mob.MEMORY_RECEPTACLE_SHIELD
        const string Shield = Mob.SpireOfVahzl.MEMORY_RECEPTACLE_SHIELD;

        // xi.mobMod.NO_MOVE
        const int MobModNoMove = 65;

        // Table of coordinated positions per shield receptacle per battlefield area
        // Shield Receptacles move around the room in a coordinated formation every 30 seconds, choosing a random
        // entry from this table each time. Per area, per shield, the eight positions: content.positions below
        static readonly (double X, double Y, double Z)[][][] Positions =
        {
            // [1]
            new[]
            {
                // [1]
                new[]
                {
                    (-249.450, 60.75, -8.710), // NE
                    (-230.980, 60.75, -8.650), // NW
                    (-230.650, 60.75, 9.290), // SW
                    (-249.310, 60.75, 10.030), // SE
                    (-224.921, 60.00, -0.095), // WW
                    (-255.249, 60.00, 0.028), // NN
                    (-240.320, 60.00, -14.790), // EE
                    (-224.921, 60.00, -0.095), // WW
                },
                // [2]
                new[]
                {
                    (-240.022, 60.75, -9.150), // N
                    (-230.690, 60.75, -0.360), // W
                    (-239.835, 60.75, 9.620), // S
                    (-249.410, 60.75, 0.078), // E
                    (-240.320, 60.00, -14.790), // EE
                    (-240.320, 60.00, -14.790), // EE
                    (-224.921, 60.00, -0.095), // WW
                    (-255.249, 60.00, 0.028), // NN
                },
                // [3]
                new[]
                {
                    (-230.980, 60.75, -8.650), // NW
                    (-230.650, 60.75, 9.290), // SW
                    (-249.310, 60.75, 10.030), // SE
                    (-249.450, 60.75, -8.710), // NE
                    (-255.249, 60.00, 0.028), // NN
                    (-224.921, 60.00, -0.095), // WW
                    (-239.954, 60.00, 15.768), // SS
                    (-240.320, 60.00, -14.790), // EE
                },
            },
            // [2]
            new[]
            {
                // [1]
                new[]
                {
                    (-9.450, 0.75, -8.710), // NE
                    (10.980, 0.75, -8.650), // NW
                    (10.650, 0.75, 9.290), // SW
                    (-9.310, 0.75, 10.030), // SE
                    (16.921, 0.00, -0.095), // WW
                    (-15.249, 0.00, 0.028), // NN
                    (0.320, 0.00, -14.790), // EE
                    (16.921, 0.00, -0.095), // WW
                },
                // [2]
                new[]
                {
                    (0.022, 0.75, -9.150), // N
                    (10.690, 0.75, -0.360), // W
                    (1.835, 0.75, 9.620), // S
                    (-9.410, 0.75, 0.078), // E
                    (0.320, 0.00, -14.790), // EE
                    (0.320, 0.00, -14.790), // EE
                    (16.921, 0.00, -0.095), // WW
                    (-15.249, 0.00, 0.028), // NN
                },
                // [3]
                new[]
                {
                    (10.980, 0.75, -8.650), // NW
                    (10.650, 0.75, 9.290), // SW
                    (-9.310, 0.75, 10.030), // SE
                    (-9.450, 0.75, -8.710), // NE
                    (-15.249, 0.00, 0.028), // NN
                    (16.921, 0.00, -0.095), // WW
                    (-0.092, 0.00, 16.114), // SS
                    (0.320, 0.00, -14.790), // EE
                },
            },
            // [3]
            new[]
            {
                // [1]
                new[]
                {
                    (231.450, -59.75, -8.710), // NE
                    (250.980, -59.75, -8.650), // NW
                    (250.650, -59.75, 9.290), // SW
                    (231.310, -59.75, 10.030), // SE
                    (256.921, -60.00, -0.095), // WW
                    (225.249, -60.00, 0.028), // NN
                    (240.320, -60.00, -14.790), // EE
                    (256.921, -60.00, -0.095), // WW
                },
                // [2]
                new[]
                {
                    (240.022, -59.75, -9.150), // N
                    (250.690, -59.75, -0.360), // W
                    (241.835, -59.75, 9.620), // S
                    (231.410, -59.75, 0.078), // E
                    (240.320, -60.00, -14.790), // EE
                    (240.320, -60.00, -14.790), // EE
                    (256.921, -60.00, -0.095), // WW
                    (225.249, -60.00, 0.028), // NN
                },
                // [3]
                new[]
                {
                    (250.980, -59.75, -8.650), // NW
                    (250.650, -59.75, 9.290), // SW
                    (231.310, -59.75, 10.030), // SE
                    (231.450, -59.75, -8.710), // NE
                    (225.249, -60.00, 0.028), // NN
                    (256.921, -60.00, -0.095), // WW
                    (239.720, -60.00, 16.031), // SS
                    (240.320, -60.00, -14.790), // EE
                },
            },
        };

        // the positions as the Lua table content.positions: { [area] = { [shield] = { { x =, y =, z = }, ... } } }
        static object[] PositionsTable() =>
            Positions.Select(area => (object)area.Select(shield => (object)shield.Select(p => (object)
                new Dictionary<string, object> { ["x"] = p.X, ["y"] = p.Y, ["z"] = p.Z }).ToArray()).ToArray())
                .ToArray();

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/Spire_of_Vahzl/pulling_the_plug";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.SpireOfVahzl,
            BattlefieldId = Battlefield.PullingThePlug,
            MaxPlayers = 18,
            LevelCap = 50,
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 1,
            EntryNpcs = new[] { Npc.SpireOfVahzl._0n0 },
            ExitNpcs = new[] { Npc.SpireOfVahzl._0n1, Npc.SpireOfVahzl._0n2, Npc.SpireOfVahzl._0n3 },
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.CenserOfAcrimony },
                Message = Text.SpireOfVahzl.FADES_INTO_NOTHINGNESS,
            },
            GrantXP = 3000,
            ArmouryCrates = new[]
            {
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Red, 9) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Red, 19) },
                new BattlefieldArmouryCrate { Id = new BattlefieldMobId(Red, 29) },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    Mobs = new[] { "Memory_Receptacle_Red" },
                    AllDeath = (q, mob) => q.Framework.HandleAllMonstersDefeated(mob),
                },
                new BattlefieldGroup
                {
                    Mobs = new[]
                    {
                        "Memory_Receptacle_Shield",
                        "Contemplator",
                        "Ingurgitator",
                        "Repiner",
                        "Neoingurgitator",
                    },
                    Spawned = false,
                },
            },
            Loot = new List<BattlefieldLootGroup>
            {
                new BattlefieldLootGroup
                {
                    { Item.ClusterOfBitterMemories, 1250 },
                    { Item.ClusterOfBurningMemories, 1250 },
                    { Item.ClusterOfFleetingMemories, 1250 },
                    { Item.ClusterOfMalevolentMemories, 1250 },
                    { Item.ClusterOfProfaneMemories, 1250 },
                    { Item.ClusterOfRadiantMemories, 1250 },
                    { Item.ClusterOfSomberMemories, 1250 },
                    { Item.ClusterOfStartlingMemories, 1250 },
                },
                new BattlefieldLootGroup
                {
                    { Item.BeatificImage, 3334 },
                    { Item.GraveImage, 3333 },
                    { Item.ValorousImage, 3333 },
                },
                new BattlefieldLootGroup
                {
                    { Item.AncientImage, 5000 },
                    { Item.VirginImage, 5000 },
                },
                new BattlefieldLootGroup
                {
                    { Item.None, 7000 },
                    { Item.ImpetuousVision, 1500 },
                    { Item.SnideVision, 1000 },
                    { Item.TenuousVision, 500 },
                },
            },
            ProxyFields = { ["positions"] = PositionsTable() },
        };

        // Every 30 seconds, shield receptacles choose a new position slot and move to it in a coordinated formation
        public override void OnBattlefieldTick(IBattlefieldContext q, int tick)
        {
            base.OnBattlefieldTick(q, tick);

            var battlefield = q.Battlefield;
            double moveTimer = battlefield.LocalVar("moveTimer");
            int area = battlefield.Area;
            int offset = (area - 1) * 10;

            if (moveTimer > 0 && q.Engine.GetSystemTime() >= moveTimer)
            {
                // All shields share the same position entry ID to maintain a coordinated formation
                var positions = Positions;
                double lastPosition = battlefield.LocalVar("position");
                int newPosition = q.Engine.RandomInt(1, positions[area - 1][0].Length);

                // Ensure position is new
                while (newPosition == lastPosition)
                {
                    newPosition = q.Engine.RandomInt(1, positions[area - 1][0].Length);
                }

                battlefield.SetLocalVar("position", newPosition);

                for (int i = 0; i <= 2; i++)
                {
                    var shieldMob = q.Engine.MobById(q.Engine.ZoneMobId(Zone.SpireOfVahzl, Shield).Value + offset + i);

                    if (shieldMob != null && shieldMob.IsAlive)
                    {
                        var targetPos = positions[area - 1][i][newPosition - 1];

                        shieldMob.SetLocalVar("wasPathing", 1);
                        shieldMob.SetMobMod(MobModNoMove, 0);
                        shieldMob.PathTo(targetPos.X, targetPos.Y, targetPos.Z);
                    }
                }

                battlefield.SetLocalVar("moveTimer", q.Engine.GetSystemTime() + 30);
            }
        }
    }
}
