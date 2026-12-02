// Quest rework C5 CO3 (campaign-battle): the data a live Crystal War battle is built from -- one row per
// battle-capable frontline region (region -> Past zone, the allied and beastman rosters, the mid-battle waves, the
// four fortification points, the music and the start/end broadcast messages). New behaviour from first principles
// (C5 design D4; there is no Lua or C++ to port).
//
// Batallia Downs [S] (region 4, zone 84) is realised in full from the RetailTap capture C5-capture-20261124.md F3
// ([R]). The other 18 battle-capable frontline regions are reconstructions ([A], Reconstructed = true): their
// region -> zone comes from campaign_map.zoneid and their side / beastman army from the region block, but their
// rosters reuse Batallia's shape and their forts use Batallia's template positions with per-zone placeholder ids
// (no per-zone campaign cast or fort ids were captured). This makes "a battle runs in every frontline zone from
// data" true while keeping the one captured battle exact.
//
// The ids here are the private DB's own (npc-ids-keep-db ruling): the capture's zone-84 ids match because it is the
// same DB, not because they were changed to retail.

using System.Collections.Generic;
using XI.World;

namespace XI.Zone
{
    public static class CampaignBattleData
    {
        // a roster entry: a named campaign unit, its model (the capture's look, e.g. 0x01000203), how many spawn, and
        // its role (a hero / a healer / siege -- flags the live host may treat specially; the state machine does not).
        public readonly struct Unit
        {
            public readonly string Name;
            public readonly uint Model;
            public readonly int Count;
            public readonly bool Hero, Healer, Siege;
            public Unit(string name, uint model, int count, bool hero = false, bool healer = false, bool siege = false)
            { Name = name; Model = model; Count = count; Hero = hero; Healer = healer; Siege = siege; }
        }

        // a fortification point: the mob (Fortification_NV88) id, its position and its starting hp percent
        public readonly struct Fort
        {
            public readonly uint MobId;
            public readonly float X, Y, Z;
            public readonly int Hpp;
            public Fort(uint mobId, float x, float y, float z, int hpp) { MobId = mobId; X = x; Y = y; Z = z; Hpp = hpp; }
        }

        // a mid-battle reinforcement wave, spawned DelaySeconds after the battle starts
        public readonly struct Wave
        {
            public readonly int DelaySeconds;
            public readonly Unit[] Units;
            public Wave(int delaySeconds, Unit[] units) { DelaySeconds = delaySeconds; Units = units; }
        }

        public sealed class Row
        {
            public byte RegionId;
            public ushort ZoneId;
            public int AlliedSide;      // 0 San d'Oria / 1 Bastok / 2 Windurst; -1 for the Northlands
            public byte BeastmanArmy;   // CampaignArmy: 3 Orc / 4 Quadav / 5 Yagudo / 6 Kindred
            public Unit[] Allied;       // the allied (defending nation) roster -- the defensive core
            public Unit[] Beastmen;     // the beastman roster -- defensive attackers, or offensive defenders
            public Wave[] Waves;        // mid-battle reinforcements (beastmen)
            public Fort[] Forts;        // the four fortification points, placed FortDelaySeconds in
            public ushort Music;
            public int FortDelaySeconds;
            public int DurationSeconds; // the fight-length cap; a timeout is an allied loss
            // the broadcast messages (num1 = the message's params). Defensive: start 7632, end 7633 + 7634
            // (both fired on the captured win). Offensive: start 7532, end 7571 (checklist "already settled").
            public ushort DefStartMsg, DefEndMsg1, DefEndMsg2;
            public ushort OffStartMsg, OffEndMsg;
            public byte[] StartNum1;    // [84,5,1,88] -- flag 1 (battle on)
            public byte[] EndNum1;      // [84,5,0,88] -- flag 0 (battle off)
            public bool Reconstructed;  // [A] when true; false only for Batallia Downs ([R])
        }

        // campaign_map.zoneid for the 19 battle-capable frontline regions (frontline minus r25; cities 0/7/14 and
        // strongholds 5/12/19 never battle). From the DB.
        private static readonly Dictionary<byte, ushort> RegionZone = new()
        {
            { 1, 81 }, { 2, 82 }, { 3, 83 }, { 4, 84 }, { 6, 175 },
            { 8, 88 }, { 9, 89 }, { 10, 90 }, { 11, 91 }, { 13, 171 },
            { 15, 95 }, { 16, 96 }, { 17, 97 }, { 18, 98 }, { 20, 164 },
            { 21, 136 }, { 22, 137 }, { 23, 138 }, { 24, 155 },
        };

        private static Dictionary<byte, Row> _rows;
        private static readonly object _lock = new();

        public static IReadOnlyDictionary<byte, Row> Rows
        {
            get
            {
                if (_rows != null) return _rows;
                lock (_lock) { _rows ??= Build(); }
                return _rows;
            }
        }

        public static Row For(byte regionId) => Rows.TryGetValue(regionId, out var r) ? r : null;

        // the allegiance (CampaignArmy byte) a spawned unit takes (CO3 fix #2): the allied nation for the allied
        // roster, the region's beastman army for the beastman roster -- not a hardcoded San d'Oria/Orc. A Northlands
        // row has AlliedSide -1 (no nation); it is clamped to 0 as a harmless placeholder (those regions never run
        // live -- their cast has no mob_groups rows, so TryStartLiveBattle leaves them phantom).
        public static byte UnitAllegiance(Row row, bool beastman) =>
            beastman ? row.BeastmanArmy : (byte)System.Math.Max(0, row.AlliedSide);

        // a fortification point belongs to the side DEFENDING it, so the attacking side engages it (CO3 fix #3): the
        // allied nation in a defensive battle, the beastmen in an offensive one.
        public static byte FortAllegiance(Row row, CampaignBattleKind kind) =>
            kind == CampaignBattleKind.Defensive ? (byte)System.Math.Max(0, row.AlliedSide) : row.BeastmanArmy;

        // ---- Batallia Downs [S], region 4, zone 84 -- [R] from capture F3 --------------------------------------------

        public const uint FortNv88 = 17121965; // the first of the four Fortification_NV88 ids (17121965-968)

        private static Row Batallia()
        {
            return new Row
            {
                RegionId = 4,
                ZoneId = 84,
                AlliedSide = 0,                 // San d'Oria
                BeastmanArmy = CampaignArmy.Orcish,
                Allied = new[]
                {
                    new Unit("Leonoyne", 0x01000203, 1, hero: true),
                    new Unit("Savage Hound Condottiere", 0x01000504, 8),
                    new Unit("Crimson Wolf Esquire", 0x01000d03, 9),
                    new Unit("Royal Palliator", 0x01000c03, 6, healer: true),
                    new Unit("Royal Esquire", 0x01000704, 3),
                    new Unit("Royal Provisioner", 0x01000804, 2),
                    new Unit("Mieuseloir B. Enchelles", 0x01000003, 1),
                    new Unit("Allied Mantelet", 0x01000000, 6, siege: true),
                    new Unit("Nail Bomb", 0x01000000, 6, siege: true),
                },
                Beastmen = new[]
                {
                    new Unit("One-eyed Gwajboj", 0x01000000, 1),
                    new Unit("Deathlord Rojgnoj", 0x01000000, 1),
                    new Unit("Jagidbod's Warmachine", 0x01000000, 1),
                    new Unit("Dirtyhanded Gochakzuk", 0x01000000, 1),
                    new Unit("Orcish Strongarm", 0x01000000, 1),
                    new Unit("Confederate Mantelet", 0x01000000, 6, siege: true),
                },
                Waves = new[]
                {
                    // F3: the mid-battle wave at 19:34:56-19:35:35, ~7.5 min (~450 s) after the 19:27 start.
                    new Wave(450, new[]
                    {
                        new Unit("Gravemaker Mesmerizer", 0x01000000, 9),
                        new Unit("Iron Bomb", 0x01000000, 6),
                        new Unit("Jagidbod of Clan Reaper", 0x01000000, 1),
                    }),
                },
                Forts = new[]
                {
                    new Fort(17121965, 209.7f, 8.1f, 23.8f, 100),
                    new Fort(17121966, 228.2f, 7.9f, 39.3f, 100),
                    new Fort(17121967, 240.0f, 7.8f, 30.5f, 100),
                    new Fort(17121968, 225.0f, 7.6f, 8.1f, 100),
                },
                Music = 247,
                FortDelaySeconds = 240,     // F3: the forts first seen ~4 min in (19:31:24 vs the 19:27 start)
                DurationSeconds = 660,      // F3: the battle ran ~11 min (19:27:16 -> 19:38:13)
                DefStartMsg = 7632,
                DefEndMsg1 = 7633,
                DefEndMsg2 = 7634,
                OffStartMsg = 7532,         // checklist "already settled" (the offensive Meriphataud battle)
                OffEndMsg = 7571,
                StartNum1 = new byte[] { 84, 5, 1, 88 },
                EndNum1 = new byte[] { 84, 5, 0, 88 },
                Reconstructed = false,      // [R]
            };
        }

        // ---- the other 18 battle-capable frontline regions -- [A] reconstructions ------------------------------------

        private static Row Reconstructed(byte regionId, ushort zoneId)
        {
            var template = Batallia();
            int side = CampaignRegions.NationSideOf(regionId);
            byte beastmen = CampaignRegions.BeastmanArmy(regionId);

            // four forts at Batallia's template positions, with per-zone placeholder ids ([A]: no per-zone fort ids
            // were captured). A distinct base keeps them from colliding with Batallia's real 17121965-968.
            uint fortBase = 0xC3000000u | ((uint)zoneId << 4);
            var forts = new Fort[template.Forts.Length];
            for (int i = 0; i < forts.Length; i++)
            {
                var f = template.Forts[i];
                forts[i] = new Fort(fortBase + (uint)i, f.X, f.Y, f.Z, f.Hpp);
            }

            // the start/end num1's first byte is the zone, the flag stays index 2 ([A], mirroring F3's [84,5,1,88]).
            byte[] startNum1 = { (byte)zoneId, 5, 1, 88 };
            byte[] endNum1 = { (byte)zoneId, 5, 0, 88 };

            return new Row
            {
                RegionId = regionId,
                ZoneId = zoneId,
                AlliedSide = side,
                BeastmanArmy = beastmen,
                Allied = template.Allied,       // the roster shape is reused ([A])
                Beastmen = template.Beastmen,
                Waves = template.Waves,
                Forts = forts,
                Music = template.Music,
                FortDelaySeconds = template.FortDelaySeconds,
                DurationSeconds = template.DurationSeconds,
                DefStartMsg = template.DefStartMsg,
                DefEndMsg1 = template.DefEndMsg1,
                DefEndMsg2 = template.DefEndMsg2,
                OffStartMsg = template.OffStartMsg,
                OffEndMsg = template.OffEndMsg,
                StartNum1 = startNum1,
                EndNum1 = endNum1,
                Reconstructed = true,           // [A]
            };
        }

        private static Dictionary<byte, Row> Build()
        {
            var rows = new Dictionary<byte, Row>();
            foreach (var kv in RegionZone)
            {
                byte region = kv.Key;
                ushort zone = kv.Value;
                rows[region] = region == 4 ? Batallia() : Reconstructed(region, zone);
            }
            return rows;
        }
    }
}
