// Quest rework C5 CO2 (campaign-world): the world server's view of the Crystal War campaign map, and the glaze-CBOR
// payload the world broadcasts to the map processes inside ipc::CampaignEvent.payload. New behaviour from first
// principles (C5 design D4; there is no Lua or C++ to port), modelled on ConquestData.cs.
//
// XI.World does not reference XI.Map, so the region layout and the army/control conversions that XI.Map.CampaignMap
// also holds are repeated here (R3, the C5 campaign-ops design section 1). They are the same constants; the
// Campaign.Live fake checks pin them to CampaignMap's.

using System;
using System.Collections.Generic;
using System.Formats.Cbor;

namespace XI.World
{
    // The status a map reports to the world for a live campaign battle (quest rework C5 CO3), carried as the second
    // byte of ipc::CampaignEvent(M2W_BattleResolved)'s [regionId, status] payload. Live claims the battle so the world
    // yields its phantom timer; AlliedWin / BeastmenWin report the real outcome (the world calls EndBattle). Shared
    // between XI.World (interprets it) and XI.Zone (sends it; XI.Zone already references XI.World).
    public enum CampaignBattleStatus : byte
    {
        Live = 1,
        AlliedWin = 2,
        BeastmenWin = 3,
    }

    // campaign_map.nation: xi.campaign.control. The army that holds a region is stored as this value (R3).
    public static class CampaignControl
    {
        public const byte Sandoria = 2, Bastok = 4, Windurst = 6, Beastmen = 8;

        // control for an allied side index (0 San d'Oria, 1 Bastok, 2 Windurst) or the beastmen (3)
        public static byte OfSide(int side) => side switch { 0 => Sandoria, 1 => Bastok, 2 => Windurst, _ => Beastmen };
    }

    // The 26 regions of campaign_map (ids 0-25). San d'Oria 0-6 (city 0, fields 1-4, La Vaule 5, Eldieme 6); Bastok
    // 7-13 (city 7, fields 8-11, Beadeaux 12, Crawlers' Nest 13); Windurst 14-20 (city 14, fields 15-18, Castle
    // Oztroja 19, Garlaige 20); Northlands 21-25 (Beaucedine 21, Xarcabard 22, Baileys 23, Keep 24, Throne Room 25).
    public static class CampaignRegions
    {
        public const int Count = 26;

        // the three national cities (R3: their owner never changes)
        public static bool IsCity(byte id) => id == 0 || id == 7 || id == 14;

        // the three beastman strongholds (R3: their owner never changes)
        public static bool IsStronghold(byte id) => id == 5 || id == 12 || id == 19;

        // the 20 regions that flip at the tally: everything but the cities and the strongholds. All 20 (r25 included)
        // change hands by influence at the tally (R8).
        public static bool IsFrontline(byte id) => id < Count && !IsCity(id) && !IsStronghold(id);

        // Throne Room (Castle Zvahl, the Shadow Lord's region). It flips at the tally like any frontline region but
        // R4 ([R]) says the battle flag is never set on it.
        public const byte ThroneRoom = 25;

        // the frontline regions that can hold a battle: R4 ([R]) -- "never on the cities, the strongholds or r25". So
        // the battle flag is set on the 19 frontline regions other than r25, never on r25 itself.
        public static bool CanBattle(byte id) => IsFrontline(id) && id != ThroneRoom;

        // R4 ([R]): battles are set only "rarely" on r23 (Baileys) and r24 (Keep) -- the two Castle Zvahl approach
        // regions -- so their start rate is damped by CampaignWorldSettings.RareBattleFactor. (r19 Castle Oztroja is
        // also "rarely" in R4, but it is a stronghold and so already never gets a battle.)
        public static bool IsRareBattle(byte id) => id == 23 || id == 24;

        // the beastman army whose territory a region sits in (R3): the Orcs 3, the Quadav 4, the Yagudo 5, the Kindred 6
        public static byte BeastmanArmy(byte id) => id switch { <= 6 => 3, <= 13 => 4, <= 20 => 5, _ => 6 };

        // the army that holds a region from its nation column (CampaignMap.ArmyOf): San d'Oria 0, Bastok 1, Windurst 2,
        // else the region's own beastmen
        public static byte ArmyOf(byte control, byte id) => control switch
        {
            CampaignControl.Sandoria => 0,
            CampaignControl.Bastok => 1,
            CampaignControl.Windurst => 2,
            _ => BeastmanArmy(id),
        };

        // the allied side (0 San d'Oria, 1 Bastok, 2 Windurst) a frontline region naturally belongs to, by its block
        public static int NationSideOf(byte id) => id switch { <= 6 => 0, <= 13 => 1, <= 20 => 2, _ => -1 };
    }

    // one campaign_map row as the world carries it to the maps
    public struct CampaignRegionRow
    {
        public byte Id;
        public bool Battle;
        public byte Nation; // campaign_map.nation (control: 2/4/6/8)
        public byte Heroism;
        public byte InfluenceSandoria, InfluenceBastok, InfluenceWindurst, InfluenceBeastman;
        public ushort Fortifications, Resources, MaxFortifications, MaxResources;
    }

    // one campaign_nation row (an army's standing)
    public struct CampaignArmyRow
    {
        public byte Reconnaissance, Morale, Prosperity;
    }

    // W2M_BroadcastState: struct CampaignStateUpdate { bool tallied; vector<region> regions; vector<army> armies; }
    // The whole campaign state after the world changed it (a tally, a battle start or end). A map replaces its cache
    // with this and refreshes its chars, so every process stays in step with the one world simulation (fixes G7).
    // tallied marks the broadcast that follows a weekly tally, when chars in the Past zones get the results message.
    public sealed class CampaignStateUpdate
    {
        public bool Tallied;
        public List<CampaignRegionRow> Regions = new();
        public List<CampaignArmyRow> Armies = new();

        public byte[] ToBytes()
        {
            var w = new CborWriter();
            w.WriteStartMap(3);
            w.WriteTextString("tallied"); w.WriteBoolean(Tallied);
            w.WriteTextString("regions");
            w.WriteStartArray(Regions.Count);
            foreach (var r in Regions)
            {
                w.WriteStartMap(12);
                w.WriteTextString("id"); w.WriteUInt32(r.Id);
                w.WriteTextString("battle"); w.WriteBoolean(r.Battle);
                w.WriteTextString("nation"); w.WriteUInt32(r.Nation);
                w.WriteTextString("heroism"); w.WriteUInt32(r.Heroism);
                w.WriteTextString("inf_sandoria"); w.WriteUInt32(r.InfluenceSandoria);
                w.WriteTextString("inf_bastok"); w.WriteUInt32(r.InfluenceBastok);
                w.WriteTextString("inf_windurst"); w.WriteUInt32(r.InfluenceWindurst);
                w.WriteTextString("inf_beastman"); w.WriteUInt32(r.InfluenceBeastman);
                w.WriteTextString("fortifications"); w.WriteUInt32(r.Fortifications);
                w.WriteTextString("resources"); w.WriteUInt32(r.Resources);
                w.WriteTextString("max_fortifications"); w.WriteUInt32(r.MaxFortifications);
                w.WriteTextString("max_resources"); w.WriteUInt32(r.MaxResources);
                w.WriteEndMap();
            }
            w.WriteEndArray();
            w.WriteTextString("armies");
            w.WriteStartArray(Armies.Count);
            foreach (var a in Armies)
            {
                w.WriteStartMap(3);
                w.WriteTextString("reconnaissance"); w.WriteUInt32(a.Reconnaissance);
                w.WriteTextString("morale"); w.WriteUInt32(a.Morale);
                w.WriteTextString("prosperity"); w.WriteUInt32(a.Prosperity);
                w.WriteEndMap();
            }
            w.WriteEndArray();
            w.WriteEndMap();
            return w.Encode();
        }

        public static CampaignStateUpdate FromBytes(byte[] payload)
        {
            try
            {
                var r = new CborReader(payload);
                r.ReadStartMap();
                var o = new CampaignStateUpdate();
                r.ReadTextString(); o.Tallied = r.ReadBoolean();
                r.ReadTextString();
                int rn = r.ReadStartArray().Value;
                for (int k = 0; k < rn; k++)
                {
                    r.ReadStartMap();
                    var row = new CampaignRegionRow();
                    r.ReadTextString(); row.Id = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); row.Battle = r.ReadBoolean();
                    r.ReadTextString(); row.Nation = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); row.Heroism = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); row.InfluenceSandoria = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); row.InfluenceBastok = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); row.InfluenceWindurst = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); row.InfluenceBeastman = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); row.Fortifications = checked((ushort)r.ReadUInt32());
                    r.ReadTextString(); row.Resources = checked((ushort)r.ReadUInt32());
                    r.ReadTextString(); row.MaxFortifications = checked((ushort)r.ReadUInt32());
                    r.ReadTextString(); row.MaxResources = checked((ushort)r.ReadUInt32());
                    r.ReadEndMap();
                    o.Regions.Add(row);
                }
                r.ReadEndArray();
                r.ReadTextString();
                int an = r.ReadStartArray().Value;
                for (int k = 0; k < an; k++)
                {
                    r.ReadStartMap();
                    var army = new CampaignArmyRow();
                    r.ReadTextString(); army.Reconnaissance = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); army.Morale = checked((byte)r.ReadUInt32());
                    r.ReadTextString(); army.Prosperity = checked((byte)r.ReadUInt32());
                    r.ReadEndMap();
                    o.Armies.Add(army);
                }
                r.ReadEndArray();
                r.ReadEndMap();
                return o;
            }
            catch (Exception e) when (CborUtil.IsDecodeError(e)) { return null; }
        }
    }
}
