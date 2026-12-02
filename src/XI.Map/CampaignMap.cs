// The Crystal War campaign map as retail sends it: 0x071 GP_SERV_COMMAND_INFLUENCE::CAMPAIGN, two halves of 13
// regions each. The layout is S2cInfluenceCampaign's (the compiler oracle's); what each field means comes from the
// RetailTap captures of 2026-11-12..22 (712 halves; the C5 campaign-ops design, H:/023-FFXI-server/wt/quest-c5-sdd/
// C5-campaign-ops-design.md, findings R1-R13), decoded with tools/retailtap_campaign.py.

using System;
using System.Collections.Generic;

namespace XI.Map
{
    // A region of the campaign map, one campaign_map row (id 0-25 = zones 80, 81, 82, 83, 84, 85, 175, 87, ... 156)
    public sealed class CampaignRegionState
    {
        // campaign_map.id, the region's place on the map (R2: half 0 holds 0-12, half 13 holds 13-25)
        public byte Id;
        // campaign_map.isbattle: a campaign battle is on (R4)
        public bool Battle;
        // the army that holds it, plus 1: 1 San d'Oria, 2 Bastok, 3 Windurst, 4 the Orcs, 5 the Quadav, 6 the Yagudo,
        // 7 the Dark Kindred (R3)
        public byte Owner;
        public ushort Fortifications, Resources, MaxFortifications, MaxResources;
        public byte Heroism;
        // the beastmen share one (R9)
        public byte InfluenceSandoria, InfluenceBastok, InfluenceWindurst, InfluenceBeastman;
        // the low 11 bits of the second word's top 12, meaning unknown (R12)
        public ushort Flags;
    }

    // One of the seven armies (campaign_nation in id order: San d'Oria, Bastok, Windurst, Orcish, Quadav, Yagudo,
    // Kindred)
    public sealed class CampaignArmyState
    {
        public byte Reconnaissance, Morale, Prosperity;
        // the 14 bits the C++ calls unused: two 7-bit values of 90-100 in retail, meaning unknown
        public ushort Unknown;
    }

    public static class CampaignMap
    {
        public const int RegionCount = 26;
        public const int HalfRegions = S2cInfluenceCampaign.ZonesCount;
        public const ushort Length = 0xC4;

        // The starting state's fields that campaign_map and campaign_nation have no column for (ruling Q1, 2026-11-23:
        // the latest retail snapshot, the 0x071 halves of 2026-11-22 13:31:20 and 13:31:22 US Central in
        // retailtap-20261122-113841): each region's flags (R12) and each army's two unknown 7-bit values (low, high:
        // San d'Oria 96/96, Bastok 93/93, Windurst 100/100, Orcs 100/97, Quadav 100/95, Yagudo 100/97, Kindred 100/91).
        // Neither is a constant in retail. The flags are 0, 1, 2, 3 or 4 (the frontline 0 or 1; the cities, the
        // strongholds and the Throne Room 0, 2, 3 and r00 also 4), and the whole map's switched off and on at times
        // that are not the tallies; the army values drift over the days (the Orcs' from 95/95 to 100/100, 97/96,
        // 98/100). They are live state whose meaning is unknown: the server sends this snapshot unchanged, and the
        // world campaign system (CO2) is to own and carry them.
        public static readonly ushort[] SeedRegionFlags =
            { 3, 1, 1, 1, 1, 3, 1, 3, 1, 1, 1, 1, 3, 1, 3, 1, 1, 1, 1, 3, 1, 1, 1, 1, 1, 3 };
        public static readonly ushort[] SeedArmyUnknown = { 12384, 11997, 12900, 12516, 12260, 12516, 11748 };

        // The army that holds a campaign_map row: its nation column is xi.campaign.control (San d'Oria 2, Bastok 4,
        // Windurst 6, the beastmen 8). The beastmen are the region's own (R3: in every sample San d'Oria's regions 0-6
        // fall to the Orcs, Bastok's 7-13 to the Quadav, Windurst's 14-20 to the Yagudo, the Northlands 21-25 to the
        // Kindred).
        public static byte ArmyOf(byte control, byte regionId) => control switch
        {
            2 => 0,
            4 => 1,
            6 => 2,
            _ => BeastmanArmy(regionId),
        };

        public static byte BeastmanArmy(byte regionId) => regionId switch
        {
            <= 6 => 3,
            <= 13 => 4,
            <= 20 => 5,
            _ => 6,
        };

        // xi.campaign.control for an owner (army + 1): the column's value back
        public static byte ControlOf(byte owner) => owner switch
        {
            1 => 2,
            2 => 4,
            3 => 6,
            _ => 8,
        };

        // The areas each side controls: the regions of the map, counted by owner (R10: they always sum to 26)
        public static (byte Sandoria, byte Bastok, byte Windurst, byte Beastman) ControlledAreas(
            IEnumerable<CampaignRegionState> regions)
        {
            byte s = 0, b = 0, w = 0, x = 0;
            foreach (var r in regions)
            {
                switch (r.Owner)
                {
                    case 1: s++; break;
                    case 2: b++; break;
                    case 3: w++; break;
                    default: x++; break;
                }
            }
            return (s, b, w, x);
        }

        // One half's body (the 200 bytes after the 4-byte header): the regions offset .. offset + 12, by id
        public static byte[] Body(IReadOnlyList<CampaignRegionState> regions, IReadOnlyList<CampaignArmyState> armies,
                                  int alliedNotes, byte offset)
        {
            var body = new byte[S2cInfluenceCampaign.SizeOf];
            S2cInfluenceCampaign.SetMode(body, InfluenceMode.Campaign);
            S2cInfluenceCampaign.SetLength(body, Length);
            S2cInfluenceCampaign.SetPadding07(body, 1);
            S2cInfluenceCampaign.SetZoneOffset(body, offset);
            S2cInfluenceCampaign.SetAlliedNotes(body, alliedNotes);
            var (cs, cb, cw, cx) = ControlledAreas(regions);
            S2cInfluenceCampaign.SetCASandoria(body, cs);
            S2cInfluenceCampaign.SetCABastok(body, cb);
            S2cInfluenceCampaign.SetCAWindurst(body, cw);
            S2cInfluenceCampaign.SetCABeastman(body, cx);
            for (int i = 0; i < S2cInfluenceCampaign.NationsCount && i < armies.Count; i++)
            {
                S2cInfluenceCampaign.SetNationReconnaissance(body, i, armies[i].Reconnaissance);
                S2cInfluenceCampaign.SetNationMorale(body, i, armies[i].Morale);
                S2cInfluenceCampaign.SetNationProsperity(body, i, armies[i].Prosperity);
                S2cInfluenceCampaign.SetNationUnused(body, i, armies[i].Unknown);
            }
            foreach (var r in regions)
            {
                int idx = r.Id - offset;
                if (idx < 0 || idx >= HalfRegions) continue;
                S2cInfluenceCampaign.SetZoneBattle(body, idx, r.Battle ? 1u : 0u);
                S2cInfluenceCampaign.SetZoneOwner(body, idx, r.Owner);
                S2cInfluenceCampaign.SetZoneCurrentFortifications(body, idx, r.Fortifications);
                S2cInfluenceCampaign.SetZoneCurrentResources(body, idx, r.Resources);
                S2cInfluenceCampaign.SetZoneHeroism(body, idx, r.Heroism);
                S2cInfluenceCampaign.SetZoneInfluenceSandoria(body, idx, r.InfluenceSandoria);
                S2cInfluenceCampaign.SetZoneInfluenceBastok(body, idx, r.InfluenceBastok);
                S2cInfluenceCampaign.SetZoneInfluenceWindurst(body, idx, r.InfluenceWindurst);
                S2cInfluenceCampaign.SetZoneInfluenceBeastman(body, idx, r.InfluenceBeastman);
                S2cInfluenceCampaign.SetZoneMaxFortifications(body, idx, r.MaxFortifications);
                S2cInfluenceCampaign.SetZoneMaxResources(body, idx, r.MaxResources);
                uint mask = ZoneEntry.Unused01BattleMask;
                S2cInfluenceCampaign.SetZoneUnused01(body, idx, (r.Flags & ~mask) | (r.Battle ? mask : 0));
            }
            return body;
        }

        // The whole packet: opcode 0x071, 204 bytes (4 + 200)
        public static BasicPacket Packet(IReadOnlyList<CampaignRegionState> regions,
                                         IReadOnlyList<CampaignArmyState> armies, int alliedNotes, byte offset)
        {
            var p = new BasicPacket(new byte[4 + S2cInfluenceCampaign.SizeOf]);
            p.SetOpcode(0x071);
            p.SetSize(4 + S2cInfluenceCampaign.SizeOf);
            Body(regions, armies, alliedNotes, offset).CopyTo(p.Buffer, 4);
            return p;
        }

        // A captured half read back (the fixtures): its 13 regions, the seven armies and the allied notes. The
        // controlled areas are not part of the state (the builder counts them from the regions).
        public static (List<CampaignRegionState> Regions, List<CampaignArmyState> Armies, int AlliedNotes, byte Offset)
            Decode(ReadOnlySpan<byte> body)
        {
            byte offset = S2cInfluenceCampaign.GetZoneOffset(body);
            var regions = new List<CampaignRegionState>();
            for (int i = 0; i < HalfRegions; i++)
            {
                uint unused01 = S2cInfluenceCampaign.GetZoneUnused01(body, i);
                regions.Add(new CampaignRegionState
                {
                    Id = (byte)(offset + i),
                    Battle = S2cInfluenceCampaign.GetZoneBattle(body, i) != 0,
                    Owner = (byte)S2cInfluenceCampaign.GetZoneOwner(body, i),
                    Fortifications = (ushort)S2cInfluenceCampaign.GetZoneCurrentFortifications(body, i),
                    Resources = (ushort)S2cInfluenceCampaign.GetZoneCurrentResources(body, i),
                    Heroism = (byte)S2cInfluenceCampaign.GetZoneHeroism(body, i),
                    InfluenceSandoria = S2cInfluenceCampaign.GetZoneInfluenceSandoria(body, i),
                    InfluenceBastok = S2cInfluenceCampaign.GetZoneInfluenceBastok(body, i),
                    InfluenceWindurst = S2cInfluenceCampaign.GetZoneInfluenceWindurst(body, i),
                    InfluenceBeastman = S2cInfluenceCampaign.GetZoneInfluenceBeastman(body, i),
                    MaxFortifications = (ushort)S2cInfluenceCampaign.GetZoneMaxFortifications(body, i),
                    MaxResources = (ushort)S2cInfluenceCampaign.GetZoneMaxResources(body, i),
                    Flags = (ushort)(unused01 & ~(uint)ZoneEntry.Unused01BattleMask),
                });
            }
            var armies = new List<CampaignArmyState>();
            for (int i = 0; i < S2cInfluenceCampaign.NationsCount; i++)
                armies.Add(new CampaignArmyState
                {
                    Reconnaissance = (byte)S2cInfluenceCampaign.GetNationReconnaissance(body, i),
                    Morale = (byte)S2cInfluenceCampaign.GetNationMorale(body, i),
                    Prosperity = (byte)S2cInfluenceCampaign.GetNationProsperity(body, i),
                    Unknown = (ushort)S2cInfluenceCampaign.GetNationUnused(body, i),
                });
            return (regions, armies, S2cInfluenceCampaign.GetAlliedNotes(body), offset);
        }
    }
}
