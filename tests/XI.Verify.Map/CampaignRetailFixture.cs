// Quest rework C5 CO1: the campaign map as retail sends it. Two 0x071 INFLUENCE::CAMPAIGN halves captured on
// retail (RetailTap, H:/023-FFXI-server/retailtap/captures/retailtap-20261122-113841.jsonl, lines 89451 and 89504:
// S2C 0x071 at 2026-11-22 13:31:20 and 13:31:22 US Central, the replies to the C2S 0x05A at 13:31:20; the capture
// clock is Central, not UTC) are decoded, the decoded state is built back with XI.Map.CampaignMap, and the 204 bytes
// must match, all but the header's sequence word (bytes 2-3, the session's). The same snapshot seeds the server
// (ruling Q1, 2026-11-23): sql/campaign_map.sql and sql/campaign_nation.sql must hold it, and CampaignMap's seed
// tables the fields no column has.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using XI.Map;

internal static class CampaignRetailFixture
{
    // the two halves, 204 bytes each (the capture pads the record to 512 with zeros)
    public const string Half0 =
        "716604000200C4000100000000000000A594050002067FC5DAED7EC54126FFAE4A0E7FC546FE92C9420E93C949DE92C9" +
        "C2D24600FA0000002CB13400C306130FE30000258990118023091909FA00000D969011805907190CFA00005496901180" +
        "C286170BFA00001296901100C8D23600000000FA2C6D33002288130AFA0000048E9011009411060000FA00002C913100" +
        "9587140900ED0016949011806549200600FA0000960412805B47211200F500678714128015C9180700FA000096901180" +
        "CA524500000000FA2C553400";
    public const string Half13 =
        "716605000200C400010D000000000000A594050002067FC5DAED7EC54126FFAE4A0E7FC546FE92C9420E93C949DE92C9" +
        "0544230E00E900356634128046D217000000FA002C91310076C61C0A0000D95494D8110037481B080000EB1395381280" +
        "DD88130F00006DD6909011806DC92208000054FA96541280CCD24400000018FA2C4D3400D70800070000F20C8D901180" +
        "8E0C1507000000FAC89011007E8B1C05000000FACC281200AE8F3E05000005FAFAE81300AE8F3E02000000FAFAE81300" +
        "96820E020000F48340E83000";

    // an earlier pair, after the 2026-11-15 tally, while retail sent no region flags, to a char with 65502 allied
    // notes: retailtap-20261116-124052.jsonl lines 70 and 125 (12:41:19 and 12:41:20 Central). Its half 13 carries 0x47 in
    // body byte 1 (the C++'s padding05); 74 of the 712 halves have something there, with no pattern, and the server
    // sends 0 as the other 638 do
    public const string Earlier0 =
        "716604000200C40001000000DEFF0000A5A40300331E93C91A0E93C944262FB54A262F82040693C94A2693C94AFE92C9" +
        "C2D24600FA0000002CB10400B805207FFA000000963C020072892547FA0000009758020082071646EE00002284900100" +
        "63082532FA00000496580280C8D23600000000FA2C6D0300C3482234FA0000028E5802809411060000FA00002C910100" +
        "05491C5F00F90003900C0280A588153B04FA02008B9001806AC91C49004900FA9620020064891D3100FA0000960C0200" +
        "CA524500000000FA2C550400";
    public const string Earlier13 =
        "716605000247C400010D0000DEFF0000A5A40300331E93C91A0E93C944262FB54A262F82040693C94A2693C94AFE92C9" +
        "DA881C47004000EC8DFC010046D217000000FA002C91010077C716290000F010969001801749181A0000F90696900180" +
        "76481C260000F10D94C4010046C61A2B0000D94894AC0100CC124A38000000FA2CA1040097C60F230000FA006E900180" +
        "3705264C0000CE86C878028045C0183A009C0C8BC8D40180A78F3E360000C59EFAE80380A68F3E340000C29FFAE80300" +
        "8E179760000000FA22730900";

    public static void Run(Action<string, string, string> check)
    {
        Console.WriteLine("== C5 CO1: 0x071 CAMPAIGN rebuilt from retail captures (retailtap-20261122-113841) ==");
        byte[] h0 = Convert.FromHexString(Half0), h13 = Convert.FromHexString(Half13);
        check("CO1 fixture sizes (204 = 4 + 200)", "204/204", $"{h0.Length}/{h13.Length}");

        var d0 = CampaignMap.Decode(h0.AsSpan(4));
        var d13 = CampaignMap.Decode(h13.AsSpan(4));
        var regions = d0.Regions.Concat(d13.Regions).ToList();
        check("CO1 the halves hold regions 0-12 and 13-25 (R2)", "0/13/26",
            $"{d0.Offset}/{d13.Offset}/{regions.Select(r => r.Id).Distinct().Count()}");
        string Armies(List<CampaignArmyState> a) =>
            string.Join(" ", a.Select(x => $"{x.Reconnaissance},{x.Morale},{x.Prosperity},{x.Unknown}"));
        check("CO1 both halves carry the same armies", Armies(d0.Armies), Armies(d13.Armies));
        // the second word's top bit is the battle flag again (R4), in every region of both halves
        bool mirror = true;
        foreach (var (h, off) in new[] { (h0, 0), (h13, 13) })
            for (int i = 0; i < CampaignMap.HalfRegions; i++)
                mirror &= (S2cInfluenceCampaign.GetZoneUnused01(h.AsSpan(4), i) >= ZoneEntry.Unused01BattleMask) ==
                          (S2cInfluenceCampaign.GetZoneBattle(h.AsSpan(4), i) != 0);
        check("CO1 the top bit of each region's second word is its battle flag", "True", mirror.ToString());

        // the rebuild: the state alone (owners, battles, flags, armies, notes), the controlled areas counted from it
        Compare(check, "half 0", CampaignMap.Packet(regions, d0.Armies, d0.AlliedNotes, 0), h0);
        Compare(check, "half 13", CampaignMap.Packet(regions, d13.Armies, d13.AlliedNotes, 13), h13);

        // the fields by their retail meaning
        var byId = regions.ToDictionary(r => r.Id);
        check("CO1 owners are army + 1 (R3): the three cities 1 / 2 / 3, La Vaule (Orcs) 4, Beadeaux (Quadav) 5, " +
              "Castle Oztroja (Yagudo) 6, Beaucedine (Kindred) 7", "1/2/3/4/5/6/7",
            string.Join("/", new byte[] { 0, 7, 14, 5, 12, 19, 21 }.Select(id => byId[id].Owner)));
        check("CO1 the battle flags (R4): Ronfaure, Zulkheim and Norvallen on, the cities off",
            "True/True/True/False/False/False", string.Join("/", new byte[] { 1, 2, 3, 0, 7, 14 }.Select(id => byId[id].Battle)));
        var ca = CampaignMap.ControlledAreas(regions);
        var b0 = h0.AsSpan(4).ToArray();
        check("CO1 controlled areas over the 26 regions (R10): 5 / 5 / 5 / 11, as the capture's word", "5/5/5/11 5/5/5/11",
            $"{ca.Sandoria}/{ca.Bastok}/{ca.Windurst}/{ca.Beastman} {S2cInfluenceCampaign.GetCASandoria(b0)}/" +
            $"{S2cInfluenceCampaign.GetCABastok(b0)}/{S2cInfluenceCampaign.GetCAWindurst(b0)}/{S2cInfluenceCampaign.GetCABeastman(b0)}");
        check("CO1 the beastmen of each nation's regions (R3): Orcs 0-6, Quadav 7-13, Yagudo 14-20, Kindred 21-25",
            "33333334444444555555566666", string.Concat(Enumerable.Range(0, 26).Select(i => CampaignMap.BeastmanArmy((byte)i))));
        var armyOf = new (byte Control, byte Region)[] { (2, 0), (4, 9), (6, 20), (8, 1), (8, 12), (8, 19), (8, 25) };
        check("CO1 ArmyOf / ControlOf: the nation column (xi.campaign.control 2/4/6/8) and back", "0,1,2,3,4,5,6 2,4,6,8,8,8,8",
            string.Join(",", armyOf.Select(x => CampaignMap.ArmyOf(x.Control, x.Region))) + " " +
            string.Join(",", Enumerable.Range(1, 7).Select(o => CampaignMap.ControlOf((byte)o))));

        // the earlier pair: no flags, the allied notes, other owners (Ronfaure the Orcs', Windurst 9 areas)
        byte[] e0 = Convert.FromHexString(Earlier0), e13 = Convert.FromHexString(Earlier13);
        var f0 = CampaignMap.Decode(e0.AsSpan(4));
        var f13 = CampaignMap.Decode(e13.AsSpan(4));
        var earlier = f0.Regions.Concat(f13.Regions).ToList();
        var eca = CampaignMap.ControlledAreas(earlier);
        check("CO1 earlier pair: 65502 allied notes, no region flags, Ronfaure 4, areas 5 / 5 / 9 / 7", "65502/0/4/5/5/9/7",
            $"{f0.AlliedNotes}/{earlier.Max(r => r.Flags)}/{earlier[1].Owner}/" +
            $"{eca.Sandoria}/{eca.Bastok}/{eca.Windurst}/{eca.Beastman}");
        Compare(check, "earlier half 0", CampaignMap.Packet(earlier, f0.Armies, f0.AlliedNotes, 0), e0);
        Compare(check, "earlier half 13 (body byte 1 aside, retail's 0x47)",
            CampaignMap.Packet(earlier, f13.Armies, f13.AlliedNotes, 13), e13, 5);

        Seed(check, regions, d0.Armies);
    }

    // bytes 2-3 are the header's sequence word; skip names one more byte left out (retail's padding05 noise)
    private static void Compare(Action<string, string, string> check, string name, BasicPacket built, byte[] want,
                                int skip = -1)
    {
        var got = built.Buffer.AsSpan(0, want.Length).ToArray();
        var diffs = new List<string>();
        for (int i = 0; i < want.Length; i++)
            if (i is not (2 or 3) && i != skip && got[i] != want[i]) diffs.Add($"@{i}:{got[i]:X2}!={want[i]:X2}");
        check($"CO1 {name} rebuilt byte for byte (bytes 2-3, the sequence, aside)", "0 differences",
            diffs.Count == 0 ? "0 differences" : $"{diffs.Count} differences {string.Join(" ", diffs.Take(24))}");
        if (skip >= 0)
            check($"CO1 {name}: the byte left out is retail's, the server's 0", $"{want[skip]:X2}/00", $"{want[skip]:X2}/{got[skip]:X2}");
    }

    // the Q1 seed: sql/'s rows and CampaignMap's seed tables are the snapshot, but for the battle flags, which start
    // off (a battle lasts minutes to hours, R4, and nothing ends one before the world campaign system)
    private static void Seed(Action<string, string, string> check, List<CampaignRegionState> regions,
                             List<CampaignArmyState> armies)
    {
        string sql = FindSqlDir();
        if (sql == null)
        {
            check("CO1 the seed: sql/campaign_map.sql found above the binary", "found", "missing");
            return;
        }
        var map = Rows(Path.Combine(sql, "campaign_map.sql"), "campaign_map");
        var zones = new[] { 80, 81, 82, 83, 84, 85, 175, 87, 88, 89, 90, 91, 92, 171, 94, 95, 96, 97, 98, 99, 164, 136, 137,
                            138, 155, 156 };
        var want = regions.OrderBy(r => r.Id).Select(r =>
            $"{r.Id},{zones[r.Id]},0,{CampaignMap.ControlOf(r.Owner)},{r.Heroism},{r.InfluenceSandoria},{r.InfluenceBastok}," +
            $"{r.InfluenceWindurst},{r.InfluenceBeastman},{r.Fortifications},{r.Resources},{r.MaxFortifications},{r.MaxResources}");
        check("CO1 the seed: sql/campaign_map.sql is the snapshot, battles off", string.Join(" ", want), string.Join(" ", map));
        var nations = Rows(Path.Combine(sql, "campaign_nation.sql"), "campaign_nation");
        check("CO1 the seed: sql/campaign_nation.sql is the snapshot",
            string.Join(" ", armies.Select((a, i) => $"{i},{a.Reconnaissance},{a.Morale},{a.Prosperity}")), string.Join(" ", nations));
        check("CO1 the seed: CampaignMap.SeedRegionFlags is the snapshot's",
            string.Join(",", regions.OrderBy(r => r.Id).Select(r => r.Flags)), string.Join(",", CampaignMap.SeedRegionFlags));
        check("CO1 the seed: CampaignMap.SeedArmyUnknown is the snapshot's", string.Join(",", armies.Select(a => a.Unknown)),
            string.Join(",", CampaignMap.SeedArmyUnknown));
    }

    private static List<string> Rows(string path, string table)
    {
        var row = new Regex($@"^INSERT INTO `{table}` VALUES \(([^)]*)\);");
        return File.ReadLines(path).Select(l => row.Match(l)).Where(m => m.Success)
            .Select(m => m.Groups[1].Value.Replace(" ", "")).ToList();
    }

    private static string FindSqlDir()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
            if (File.Exists(Path.Combine(d.FullName, "sql", "campaign_map.sql"))) return Path.Combine(d.FullName, "sql");
        return null;
    }
}
