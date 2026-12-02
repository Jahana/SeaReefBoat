using System;
using System.Collections.Generic;
using XI.Ipc;
using XI.Map;
using XI.Persistence;
using XI.World;

namespace XI.Zone
{
    // campaign_handler.h's CampaignArmy and CampaignControl
    public static class CampaignArmy
    {
        public const byte Sandoria = 0, Bastok = 1, Windurst = 2, Orcish = 3, Quadav = 4, Yagudo = 5, Kindred = 6;
    }

    // campaign_handler.cpp: CCampaignHandler, every zone's (its campaign_map row, all zeros without one) and the setters
    // that write it back. The unions are counts held in memory only.
    public sealed class CampaignHandler
    {
        private readonly Func<string, BoundValue[], ResultSet> exec_;
        private readonly Action<string> log_;
        private readonly ushort zone_;

        public byte CampaignId, BattleStatus, ZoneControl, Heroism;
        public byte InfluenceSandoria, InfluenceBastok, InfluenceWindurst, InfluenceBeastman;
        public ushort Fortification, Resource, MaxFortification, MaxResource;
        private readonly byte[] unions_ = new byte[6]; // CampaignUnion: Adder 1 .. Eland 5

        internal CampaignHandler(ushort zone, Func<string, BoundValue[], ResultSet> exec, Action<string> log)
        {
            zone_ = zone;
            exec_ = exec;
            log_ = log;
            // LoadCampaignZone
            var r = exec_("SELECT id, zoneid, isbattle, nation, heroism, influence_sandoria, influence_bastok, influence_windurst, " +
                          "influence_beastman, current_fortifications, current_resources, max_fortifications, max_resources " +
                          "FROM campaign_map WHERE zoneid = ?", new[] { BoundValue.Of(zone) });
            if (r != null && r.Next())
            {
                CampaignId = (byte)r.Get<uint>("id");
                BattleStatus = (byte)r.Get<uint>("isbattle");
                ZoneControl = (byte)r.Get<uint>("nation");
                Heroism = (byte)r.Get<uint>("heroism");
                InfluenceSandoria = (byte)r.Get<uint>("influence_sandoria");
                InfluenceBastok = (byte)r.Get<uint>("influence_bastok");
                InfluenceWindurst = (byte)r.Get<uint>("influence_windurst");
                InfluenceBeastman = (byte)r.Get<uint>("influence_beastman");
                Fortification = (ushort)r.Get<uint>("current_fortifications");
                Resource = (ushort)r.Get<uint>("current_resources");
                MaxFortification = (ushort)r.Get<uint>("max_fortifications");
                MaxResource = (ushort)r.Get<uint>("max_resources");
            }
        }

        // GetInfluence: the beastmen share one
        public byte GetInfluence(byte army) => army switch
        {
            CampaignArmy.Sandoria => InfluenceSandoria,
            CampaignArmy.Bastok => InfluenceBastok,
            CampaignArmy.Windurst => InfluenceWindurst,
            CampaignArmy.Orcish or CampaignArmy.Quadav or CampaignArmy.Yagudo or CampaignArmy.Kindred => InfluenceBeastman,
            _ => 0,
        };

        public byte GetUnionCount(byte union) => union is >= 1 and <= 5 ? unions_[union] : (byte)0;

        public void SetUnionCount(byte union, byte amount)
        {
            if (union is >= 1 and <= 5) unions_[union] = amount;
        }

        private bool Update(string column, int value, string error)
        {
            if (exec_($"UPDATE campaign_map SET {column} = ? WHERE zoneid = ?", new[] { BoundValue.Of(value), BoundValue.Of(zone_) }) != null) return true;
            log_(error);
            return false;
        }

        public void SetBattleStatus(byte status)
        {
            if (Update("isbattle", status, "Unable to set campaign battle status.")) BattleStatus = status;
        }

        public void SetZoneControl(byte nation)
        {
            if (Update("nation", nation, "Unable to set campaign zone control.")) ZoneControl = nation;
        }

        public void SetHeroism(short amount)
        {
            short current = Math.Clamp(amount, (short)0, (short)200);
            if (Update("heroism", current, "Unable to set campaign region control.")) Heroism = (byte)current;
        }

        public void SetFortification(short amount)
        {
            short current = Math.Clamp(amount, (short)0, (short)MaxFortification);
            if (Update("current_fortifications", current, "Unable to update campaign fortifications.")) Fortification = (ushort)current;
        }

        public void SetResource(short amount)
        {
            short current = Math.Clamp(amount, (short)0, (short)MaxResource);
            if (Update("current_resources", current, "Unable to update campaign resources.")) Resource = (ushort)current;
        }

        public void SetMaxFortification(short amount)
        {
            short max = Math.Clamp(amount, (short)0, (short)1023);
            if (Update("max_fortifications", max, "Unable to update max campaign fortifications.")) MaxFortification = (ushort)max;
        }

        public void SetMaxResource(short amount)
        {
            short max = Math.Clamp(amount, (short)0, (short)1023);
            if (Update("max_resources", max, "Unable to update max campaign resources.")) MaxResource = (ushort)max;
        }

        // SetInfluence, capped at 250. The C++'s San d'Oria statement carries a stray "%d" for its zone, so it fails and
        // that influence never changes (a C++ bug, C5 campaign-ops design G5); here it is written like the others.
        public void SetInfluence(byte army, short amount)
        {
            short current = Math.Clamp(amount, (short)0, (short)250);
            bool ok = army switch
            {
                CampaignArmy.Sandoria => Updated("influence_sandoria", current),
                CampaignArmy.Bastok => Updated("influence_bastok", current),
                CampaignArmy.Windurst => Updated("influence_windurst", current),
                CampaignArmy.Orcish or CampaignArmy.Quadav or CampaignArmy.Yagudo or CampaignArmy.Kindred => Updated("influence_beastman", current),
                _ => false,
            };
            if (!ok)
            {
                log_("Unable to update influence.");
                return;
            }
            switch (army)
            {
                case CampaignArmy.Sandoria: InfluenceSandoria = (byte)current; break;
                case CampaignArmy.Bastok: InfluenceBastok = (byte)current; break;
                case CampaignArmy.Windurst: InfluenceWindurst = (byte)current; break;
                default: InfluenceBeastman = (byte)current; break;
            }
        }

        private bool Updated(string column, int value) =>
            exec_($"UPDATE campaign_map SET {column} = ? WHERE zoneid = ?", new[] { BoundValue.Of(value), BoundValue.Of(zone_) }) != null;
    }

    // campaign_system.cpp: the campaign state (the 26 regions of campaign_map, in id order, and the areas each side
    // holds) and the seven armies' standing (campaign_nation), loaded once the zones are (zoneutils::LoadZoneList); the
    // allied notes; the 0x071 INFLUENCE::CAMPAIGN halves as retail sends them (XI.Map.CampaignMap; quest rework C5
    // CO1).
    public sealed partial class ZoneHost
    {
        public sealed class CampaignStateData
        {
            public List<CampaignRegionState> Regions = new List<CampaignRegionState>();
            public List<CampaignArmyState> Nations = new List<CampaignArmyState>();
            // the areas each side holds, counted from the regions whenever read (R10)
            public byte ControlSandoria => CampaignMap.ControlledAreas(Regions).Sandoria;
            public byte ControlBastok => CampaignMap.ControlledAreas(Regions).Bastok;
            public byte ControlWindurst => CampaignMap.ControlledAreas(Regions).Windurst;
            public byte ControlBeastman => CampaignMap.ControlledAreas(Regions).Beastman;
        }

        private Dictionary<ushort, CampaignHandler> campaignHandlers_;
        private readonly CampaignStateData campaign_ = new CampaignStateData();
        private bool campaignLoaded_;
        // the half 13 each 0x05A still waits for: the char, its session and when it is due
        private readonly List<(CharData Char, MapSession Session, long DueMs)> campaignHalf13_ =
            new List<(CharData, MapSession, long)>();

        // the campaign's tunables: retail's values unless a main.CAMPAIGN_* key sets one (XI.Host)
        public CampaignSettings Campaign { get; set; } = new CampaignSettings();

        public CampaignStateData CampaignState => EnsureCampaign();

        // CZone::campaignHandler: one per zone this process serves (zone_settings at ProcessIpp, or all)
        public CampaignHandler CampaignHandlerOf(ushort zone)
        {
            CampaignHandlers().TryGetValue(zone, out var h);
            return h;
        }

        private Dictionary<ushort, CampaignHandler> CampaignHandlers()
        {
            if (campaignHandlers_ != null) return campaignHandlers_;
            campaignHandlers_ = new Dictionary<ushort, CampaignHandler>();
            string ipString = XI.Map.MapIpp.ToString(ProcessIpp).Split(':')[0];
            var r = Exec("SELECT zoneid FROM zone_settings WHERE IF(? <> 0, ? = zoneip AND ? = zoneport, TRUE) ORDER BY zoneid",
                BoundValue.Of(XI.Map.MapIpp.Ip(ProcessIpp)), BoundValue.Of(ipString), BoundValue.Of(XI.Map.MapIpp.Port(ProcessIpp)));
            var zones = new List<ushort>();
            while (r != null && r.Next()) zones.Add(r.Get<ushort>("zoneid"));
            foreach (var z in zones) campaignHandlers_[z] = new CampaignHandler(z, (q, a) => Exec(q, a), log_);
            return campaignHandlers_;
        }

        // the zone loader's campaign::LoadState / LoadNations; the host calls it at startup, the first use does if not
        public void LoadCampaign()
        {
            LoadCampaignState();
            LoadCampaignNations();
            campaignLoaded_ = true;
        }

        private CampaignStateData EnsureCampaign()
        {
            if (!campaignLoaded_) LoadCampaign();
            return campaign_;
        }

        // campaign::LoadState. The regions are campaign_map's 26 rows whichever zones this process serves: the C++
        // takes every zone it serves, counts a zone without a row as San d'Oria's and the areas in bytes that wrap
        // (design G4). The owner is the army + 1 (R3: the nation column is xi.campaign.control, the beastmen are the
        // region's own), the battle flag isbattle (R4), the flags with no column CampaignMap's seed (R12); the areas
        // count the 26 (R10).
        private void LoadCampaignState()
        {
            campaign_.Regions.Clear();
            var r = Exec("SELECT id, isbattle, nation, heroism, influence_sandoria, influence_bastok, " +
                         "influence_windurst, influence_beastman, current_fortifications, current_resources, " +
                         "max_fortifications, max_resources FROM campaign_map ORDER BY id");
            while (r != null && r.Next())
            {
                byte id = (byte)r.Get<uint>("id");
                campaign_.Regions.Add(new CampaignRegionState
                {
                    Id = id,
                    Battle = r.Get<uint>("isbattle") != 0,
                    Owner = (byte)(CampaignMap.ArmyOf((byte)r.Get<uint>("nation"), id) + 1),
                    Heroism = (byte)r.Get<uint>("heroism"),
                    InfluenceSandoria = (byte)r.Get<uint>("influence_sandoria"),
                    InfluenceBastok = (byte)r.Get<uint>("influence_bastok"),
                    InfluenceWindurst = (byte)r.Get<uint>("influence_windurst"),
                    InfluenceBeastman = (byte)r.Get<uint>("influence_beastman"),
                    Fortifications = (ushort)r.Get<uint>("current_fortifications"),
                    Resources = (ushort)r.Get<uint>("current_resources"),
                    MaxFortifications = (ushort)r.Get<uint>("max_fortifications"),
                    MaxResources = (ushort)r.Get<uint>("max_resources"),
                    Flags = id < CampaignMap.SeedRegionFlags.Length ? CampaignMap.SeedRegionFlags[id] : (ushort)0,
                });
            }
        }

        // campaign::LoadNations: campaign_nation in id order, the bits with no column from CampaignMap's seed
        private void LoadCampaignNations()
        {
            campaign_.Nations.Clear();
            var r = Exec("SELECT id, reconnaissance, morale, prosperity FROM campaign_nation ORDER BY id ASC");
            while (r != null && r.Next())
            {
                int army = campaign_.Nations.Count;
                campaign_.Nations.Add(new CampaignArmyState
                {
                    Reconnaissance = (byte)r.Get<uint>("reconnaissance"),
                    Morale = (byte)r.Get<uint>("morale"),
                    Prosperity = (byte)r.Get<uint>("prosperity"),
                    Unknown = army < CampaignMap.SeedArmyUnknown.Length ? CampaignMap.SeedArmyUnknown[army] : (ushort)0,
                });
            }
        }

        public byte CampaignReconnaissance(byte army) => EnsureCampaign().Nations[army].Reconnaissance;
        public byte CampaignMorale(byte army) => EnsureCampaign().Nations[army].Morale;
        public byte CampaignProsperity(byte army) => EnsureCampaign().Nations[army].Prosperity;

        // SetReconnaissance (0-10), SetMorale and SetProsperity (0-100): written to campaign_nation, then held
        public void SetCampaignReconnaissance(byte army, sbyte amount) => SetCampaignNation(army, "reconnaissance", Math.Clamp((int)amount, 0, 10), "Unable to update nation reconnaissance.", (n, v) => n.Reconnaissance = v);
        public void SetCampaignMorale(byte army, sbyte amount) => SetCampaignNation(army, "morale", Math.Clamp((int)amount, 0, 100), "Unable to update nation morale.", (n, v) => n.Morale = v);
        public void SetCampaignProsperity(byte army, sbyte amount) => SetCampaignNation(army, "prosperity", Math.Clamp((int)amount, 0, 100), "Unable to update nation prosperity.", (n, v) => n.Prosperity = v);

        private void SetCampaignNation(byte army, string column, int current, string error, Action<CampaignArmyState, byte> set)
        {
            var state = EnsureCampaign();
            if (Exec($"UPDATE campaign_nation SET {column} = ? WHERE id = ?", BoundValue.Of(current), BoundValue.Of((int)army)) == null)
            {
                log_(error);
                return;
            }
            set(state.Nations[army], (byte)current);
        }

        // GetAlliedNotes / SetAlliedNotes: char_points.allied_notes
        public int CampaignAlliedNotes(CharData c) => GetPoints(c, "allied_notes");
        public void SetCampaignAlliedNotes(CharData c, int amount) => SetPoints(c, "allied_notes", amount);

        // campaign::SendUpdate: both halves of the map at once, regions 0-12 and 13-25
        public void SendCampaignUpdate(CharData c)
        {
            var state = EnsureCampaign();
            PushTo(c, CampaignPacket(c, state, 0));
            PushTo(c, CampaignPacket(c, state, 13));
        }

        // 0x071 GP_SERV_COMMAND_INFLUENCE::CAMPAIGN: the half from region `offset` (0 or 13), with the char's notes
        private BasicPacket CampaignPacket(CharData c, CampaignStateData state, byte offset) =>
            CampaignMap.Packet(state.Regions, state.Nations, CampaignAlliedNotes(c), offset);

        // 0x05A's second campaign half (R1: retail sends it 0-3 s after the first, 1 s in 226 of 356 pairs), due
        // CAMPAIGN_0071_HALF13_DELAY_MS after the request; at 0 it goes at once, after the others
        private void QueueCampaignHalf13(MapSession s, CharData c)
        {
            if (Campaign.Half13DelayMs <= 0)
            {
                Push(s, CampaignPacket(c, EnsureCampaign(), 13));
                return;
            }
            campaignHalf13_.Add((c, s, NowMs() + Campaign.Half13DelayMs));
        }

        // the zone tick: each half 13 that is due goes to its char, built from the state as it is then. It is dropped
        // when, at that moment, the char has logged out, has another session, or is not in a zone of this process
        // (mid zone change; the next zone-in asks again). A char that zones out and back in within the delay, in the
        // same process, still gets it, after its new zone-in; the map is the same everywhere, so that is harmless [A].
        private void TickCampaign()
        {
            TickCampaignBattles(); // CO3: advance any live battles (waves, forts, end conditions, timeout)
            if (campaignHalf13_.Count == 0) return;
            long now = NowMs();
            for (int i = 0; i < campaignHalf13_.Count; i++)
            {
                var (c, s, due) = campaignHalf13_[i];
                if (now < due) continue;
                campaignHalf13_.RemoveAt(i--);
                if (!charSessions_.TryGetValue(c, out var current) || current != s || !s.InZone) continue;
                Push(s, CampaignPacket(c, EnsureCampaign(), 13));
            }
        }

        // ---- campaign::HandleMessage (the world's broadcasts) --------------------------------------------------------
        // The one world process owns the campaign simulation (XI.World.CampaignSystem) and broadcasts the whole state in
        // ipc::CampaignEvent after each change. A map replaces its cache with the broadcast and refreshes its chars, so
        // every map process stays in step with the world (C5 CO2 fixes G7: each map used to read campaign_map once and
        // drift apart with more than one process). W2M_BroadcastState is the only world -> map message today.
        private void CampaignHandleMessage(CampaignEvent m)
        {
            switch ((CampaignMessage)m.TypeField)
            {
                case CampaignMessage.W2M_BroadcastState:
                    if (CampaignStateUpdate.FromBytes(m.Payload) is { } state) CampaignApplyBroadcast(state);
                    break;
                default:
                    log_($"Message: unhandled campaign type message received: {m.TypeField}");
                    break;
            }
        }

        // Replace the cache with the world's state (the same conversions LoadCampaignState / LoadCampaignNations use:
        // Owner = army + 1, the flags and the army unknowns from CampaignMap's seed), then push both 0x071 halves to the
        // chars in the Past zones so their campaign map matches. A broadcast that follows a tally (Tallied) also tells
        // those chars the results.
        private void CampaignApplyBroadcast(CampaignStateUpdate update)
        {
            campaign_.Regions.Clear();
            foreach (var r in update.Regions)
                campaign_.Regions.Add(new CampaignRegionState
                {
                    Id = r.Id,
                    Battle = r.Battle,
                    Owner = (byte)(CampaignMap.ArmyOf(r.Nation, r.Id) + 1),
                    Heroism = r.Heroism,
                    InfluenceSandoria = r.InfluenceSandoria,
                    InfluenceBastok = r.InfluenceBastok,
                    InfluenceWindurst = r.InfluenceWindurst,
                    InfluenceBeastman = r.InfluenceBeastman,
                    Fortifications = r.Fortifications,
                    Resources = r.Resources,
                    MaxFortifications = r.MaxFortifications,
                    MaxResources = r.MaxResources,
                    Flags = r.Id < CampaignMap.SeedRegionFlags.Length ? CampaignMap.SeedRegionFlags[r.Id] : (ushort)0,
                });

            campaign_.Nations.Clear();
            for (int i = 0; i < update.Armies.Count; i++)
            {
                var a = update.Armies[i];
                campaign_.Nations.Add(new CampaignArmyState
                {
                    Reconnaissance = a.Reconnaissance,
                    Morale = a.Morale,
                    Prosperity = a.Prosperity,
                    Unknown = i < CampaignMap.SeedArmyUnknown.Length ? CampaignMap.SeedArmyUnknown[i] : (ushort)0,
                });
            }

            campaignLoaded_ = true;

            // CO3: react to the battle-flag changes in this broadcast (start a live fight on a served Past zone with
            // players, or tear one down) before the chars are refreshed.
            CampaignDetectBattles(update);

            foreach (var c in CampaignCharsInZones()) SendCampaignUpdate(c);
            if (update.Tallied) CampaignTallyMessage();
        }

        // the Past zones (campaign_map.zoneid), cached; the chars currently in one of them get the 0x071 refresh and the
        // results message
        private HashSet<ushort> campaignZoneIds_;

        private HashSet<ushort> CampaignZoneIds()
        {
            if (campaignZoneIds_ != null) return campaignZoneIds_;
            campaignZoneIds_ = new HashSet<ushort>();
            var r = Exec("SELECT zoneid FROM campaign_map WHERE zoneid <> 0");
            while (r != null && r.Next()) campaignZoneIds_.Add(r.Get<ushort>("zoneid"));
            return campaignZoneIds_;
        }

        // CZone::ForEachChar over the Past zones this process serves (mirrors ConquestCharsIn)
        private List<CharData> CampaignCharsInZones()
        {
            var set = CampaignZoneIds();
            var list = new List<CharData>();
            foreach (var (c, s) in charSessions_)
                if (s.InZone && s.Char == c && set.Contains(c.Zone)) list.Add(c);
            return list;
        }

        // "Campaign results tallied." to the chars in the Past zones. The text and the packet are [A] (R14 captured no
        // campaign message; design line 171 "who gets the message"): the text is resolved by name per zone and is absent
        // from scripts/ today, so this no-ops cleanly. A later increment pins the text entry and the exact packet.
        private void CampaignTallyMessage()
        {
            if (lua_ == null) return;
            foreach (var c in CampaignCharsInZones())
            {
                int? textId = ZoneTextId(lua_, c.Zone, "CAMPAIGN_RESULTS_TALLIED");
                if (textId == null) continue;
                PushTo(c, EventPackets.TalkNum(c.Id, c.TargId, true, (ushort)textId.Value, false, 0));
            }
        }
    }
}
