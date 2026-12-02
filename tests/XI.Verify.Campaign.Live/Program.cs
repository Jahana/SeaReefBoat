using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using XI.Common;
using XI.Ipc;
using XI.Login;
using XI.Map;
using XI.Persistence;
using XI.World;
using XI.Zone;

// XI.Verify.Campaign.Live -- live gate for the Crystal War campaign world system (quest rework C5 CO2): the world's
// CampaignSystem (the weekly tally, the battle scheduler, phantom battles, army drift), CampaignWorldSettings, the
// CampaignData region layout and CBOR payload, the TimeServer tally hook, and the map side's broadcast apply
// (ZoneHost.CampaignHandleMessage) kept in step across two map processes (the G7 fix). It is new behaviour from first
// principles (C5 design D4): there is no Lua or C++ to port, so the checks pin the reconstruction's [A]/[W]/[R]
// decisions and prove the behaviour against the real MariaDB. campaign_map, campaign_nation and conquest_system are
// snapshotted and restored.
//
// Usage: XI.Verify.Campaign.Live [port] [db]   (default 3307 xidb; the lanes pass their lane db, e.g. 3307 xidb_lane2).
// Exit codes: 0 = all checks passed; 1 = a check failed; 3 = DB not reachable (prerequisite).
internal static class Program
{
    private static int _pass, _fail;

    private static void Check(string name, object expected, object actual)
    {
        bool ok = Equals(expected?.ToString(), actual?.ToString());
        if (ok) _pass++; else _fail++;
        Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {name}" + (ok ? "" : $"  expected=[{expected}] actual=[{actual}]"));
    }

    private static void Sql(IDatabase db, string q, params object[] a) => LoginDb.PreparedStmt(db, q, a);

    private static int MapInt(IDatabase db, int id, string col)
    {
        var r = LoginDb.PreparedStmt(db, $"SELECT {col} AS v FROM campaign_map WHERE id = ?", id);
        r.Next();
        return r.Get<int>("v");
    }

    private static string MapRow(IDatabase db, int id) =>
        $"{MapInt(db, id, "isbattle")},{MapInt(db, id, "nation")},{MapInt(db, id, "heroism")}," +
        $"{MapInt(db, id, "influence_sandoria")},{MapInt(db, id, "influence_bastok")},{MapInt(db, id, "influence_windurst")}," +
        $"{MapInt(db, id, "influence_beastman")},{MapInt(db, id, "current_fortifications")}";

    private static void CleanMap(IDatabase db) => Sql(db,
        "UPDATE campaign_map SET isbattle = 0, nation = 8, heroism = 0, influence_sandoria = 0, influence_bastok = 0, " +
        "influence_windurst = 0, influence_beastman = 0, current_fortifications = 0, current_resources = 0, " +
        "max_fortifications = 0, max_resources = 0");

    // set a frontline region's control, heroism, the four influences and its fortifications (isbattle off)
    private static void SetRegion(IDatabase db, int id, int nation, int hero, int s, int b, int w, int x, int fort, int maxFort) => Sql(db,
        "UPDATE campaign_map SET nation = ?, heroism = ?, influence_sandoria = ?, influence_bastok = ?, " +
        "influence_windurst = ?, influence_beastman = ?, isbattle = 0, current_fortifications = ?, max_fortifications = ? WHERE id = ?",
        nation, hero, s, b, w, x, fort, maxFort, id);

    private static long Utc(int y, int mo, int d, int h, int mi, int sec, int ms = 0) =>
        new DateTimeOffset(y, mo, d, h, mi, sec, ms, TimeSpan.Zero).ToUnixTimeMilliseconds();

    private static string FindDataDir()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var cand = Path.Combine(d.FullName, "data");
            if (File.Exists(Path.Combine(cand, "grades.yaml"))) return cand;
        }
        throw new DirectoryNotFoundException("data (grades.yaml) not found above " + AppContext.BaseDirectory);
    }

    private static readonly string[] MapCols =
        { "isbattle", "nation", "heroism", "influence_sandoria", "influence_bastok", "influence_windurst",
          "influence_beastman", "current_fortifications", "current_resources", "max_fortifications", "max_resources" };
    private static readonly string[] NationCols = { "reconnaissance", "morale", "prosperity" };
    private static readonly string[] ConquestCols =
        { "sandoria_influence", "bastok_influence", "windurst_influence", "mob_kills", "player_homepoints", "region_control", "region_control_prev" };

    private static List<int[]> Snapshot(IDatabase db, string table, string key, string[] cols, out List<int> keys)
    {
        keys = new List<int>();
        var rows = new List<int[]>();
        var r = LoginDb.PreparedStmt(db, $"SELECT {key}, {string.Join(",", cols)} FROM {table} ORDER BY {key}");
        while (r != null && r.Next())
        {
            keys.Add(r.Get<int>(key));
            var row = new int[cols.Length];
            for (int i = 0; i < cols.Length; i++) row[i] = r.Get<int>(cols[i]);
            rows.Add(row);
        }
        return rows;
    }

    private static void Restore(IDatabase db, string table, string key, string[] cols, List<int> keys, List<int[]> rows)
    {
        if (rows == null) return;
        string set = string.Join(", ", cols.Select(c => $"{c} = ?"));
        for (int i = 0; i < keys.Count; i++)
        {
            var args = new List<object>(rows[i].Select(v => (object)v)) { keys[i] };
            Sql(db, $"UPDATE {table} SET {set} WHERE {key} = ?", args.ToArray());
        }
    }

    private static int Main(string[] argv)
    {
        int dbPort = argv.Length > 0 ? int.Parse(argv[0]) : 3307;
        string dbName = argv.Length > 1 ? argv[1] : "xidb";
        var settings = new NetworkSettings { SqlHost = "127.0.0.1", SqlPort = dbPort, SqlLogin = "root", SqlPassword = "root", SqlDatabase = dbName };
        using var db = new MySqlDatabase(settings);
        try
        {
            var probe = db.Execute("SELECT 1", Array.Empty<BoundValue>());
            if (probe == null || !probe.Next()) { Console.WriteLine("DB not reachable"); return 3; }
        }
        catch (Exception ex) { Console.WriteLine($"DB not reachable ({ex.GetType().Name}: {ex.Message})"); return 3; }

        var mapSnap = Snapshot(db, "campaign_map", "id", MapCols, out var mapKeys);
        var nationSnap = Snapshot(db, "campaign_nation", "id", NationCols, out var nationKeys);
        var conquestSnap = Snapshot(db, "conquest_system", "region_id", ConquestCols, out var conquestKeys);

        try { Run(db); }
        catch (Exception ex) { _fail++; Console.WriteLine($"FAIL exception {ex}"); }
        finally
        {
            Restore(db, "campaign_map", "id", MapCols, mapKeys, mapSnap);
            Restore(db, "campaign_nation", "id", NationCols, nationKeys, nationSnap);
            Restore(db, "conquest_system", "region_id", ConquestCols, conquestKeys, conquestSnap);
        }

        Console.WriteLine($"{_pass} passed, {_fail} failed");
        return _fail == 0 ? 0 : 1;
    }

    private static void Run(IDatabase db)
    {
        PureChecks();
        TallyChecks(db);
        BattleChecks(db);
        SchedulerChecks(db);
        DriftAndHandleChecks(db);
        TimeServerChecks(db);
        EngineAndRoundTripChecks(db);
        BattleResolvedChecks(db);   // CO3: the world's M2W_BattleResolved (live supersedes phantom, drives the outcome)
        BattleDataChecks();         // CO3: CampaignBattleData -- Batallia [R] vs F3, every frontline zone has a row ([A])
        BattleStateMachineChecks(); // CO3: CampaignBattle -- the pure fight state machine (defensive/offensive/timeout)
        AlliedCampaignChecks();     // CO4: the settings->params seam and the battle-end award math (ZoneHost.CampaignAwardTaggedChars)
        CampaignOpsChecks(db);      // CO5: the ops-core settings seam, the mission-log-8 0x056 byte proofs, the char_campaign_ops round-trip
        CampaignOpsSupplyChecks();  // CO6: the decoded supply-op ids land in the real mission-log-8 bytes the client reads
    }

    // --- CO6 (campaign-ops-supply): the first playable ops. The engine/table/materiel/offer rules are driven by
    // XI.Verify.Quests (c5 co6, no DB); the port's NPC dispatch is driven by the golden flows. What needs the live build
    // is pinned here: the specific DECODED supply-op ids (Stock and Awe II = 82, Materiel Storm II = 92) produce correct
    // mission-log-8 0x056 bytes -- so the decode -> current-op/completion packet chain the Quartermaster and ops NPC drive
    // lands exactly where the client's campaignlog reads it.
    private static void CampaignOpsSupplyChecks()
    {
        Console.WriteLine("CO6 Campaign Ops supply: the decoded supply ids in the real mission-log-8 bytes");
        Check("the decoded supply ids (SaA II (S) = 82, MS II (S) = 92) match the table", "82,92",
            $"{XI.QuestContent.Campaign.CampaignOpTable.ByKey("stock_and_awe_2_s").Id}," +
            $"{XI.QuestContent.Campaign.CampaignOpTable.ByKey("materiel_storm_2_s").Id}");

        // accept MS II (S): its id 92 lands in the current-op slot d[7] of the ToAU offer page (port 0x80)
        var c = new CharData();
        c.SetCampaignCurrent(92);
        var offer = GameOkPackets.QuestOffer(c, 6, 0);
        Check("accept MS II: op 92 lands in the current-op slot d[7] on port 0x80", "86,128,92",
            $"{offer.GetOpcode()},{BitConverter.ToUInt16(offer.Buffer, 36)},{BitConverter.ToUInt32(offer.Buffer, 32)}");

        // report the first clears of SaA II (82) and MS II (92): both ids are 0-255, so both flags land in the 0x30 half,
        // both in word 2 (82/32 = 92/32 = 2) at bits 18 and 28 -> 0x40000 | 0x10000000
        c.SetCampaignComplete(82, true);
        c.SetCampaignComplete(92, true);
        var cc0 = GameOkPackets.CampaignComplete(c, 0);
        Check("report SaA II + MS II: bits 18 and 28 of word 2 on the 0x30 packet (0x10040000)", 0x10040000u,
            BitConverter.ToUInt32(cc0.Buffer, 12));
        Check("the completion half for ids < 256 is 0 (port 0x30)", 48,
            BitConverter.ToUInt16(cc0.Buffer, 36));
        Check("round-trip: the two supply clears read back, an un-cleared tier does not", "True,True,False",
            $"{c.CampaignComplete(82)},{c.CampaignComplete(92)},{c.CampaignComplete(83)}");
    }

    // --- CO5 (campaign-ops-core): the settings->params seam, mission log 8's real 0x056 bytes, and the clears store ---
    // The ops engine, credit accrual and unlock predicates are exercised by XI.Verify.Quests (c5 co5, fake-host driven,
    // no DB). What needs the live build and the real MariaDB is pinned here: the CampaignSettings -> CampaignOpsParams
    // seam, the exact mission-log-8 packet bytes (so a current op and a completion flag land where the client reads them
    // -- the plumbing the CO6 ops NPC will drive), and the char_campaign_ops clears table the x16 unlocks read.
    private static void CampaignOpsChecks(IDatabase db)
    {
        Console.WriteLine("CO5 Campaign Ops: the settings->ops-params seam");
        var p = new CampaignSettings().OpsParams();
        Check("[A] OpsParams defaults (credit period / rhapsody / bank / unlock clears / min-exp level)",
            "86400,600,7,16,10", $"{p.CreditPeriodSec},{p.CreditPeriodRhapsodySec},{p.CreditBank},{p.UnlockClears},{p.MinExpLevel}");
        Check("OpsParams equals CampaignOpsParams.Defaults", true,
            p.Equals(XI.QuestContent.Campaign.CampaignOpsParams.Defaults));
        Check("CampaignSettings.From(null).OpsParams() -> defaults", "86400,7,16",
            $"{CampaignSettings.From(null).OpsParams().CreditPeriodSec},{CampaignSettings.From(null).OpsParams().CreditBank},{CampaignSettings.From(null).OpsParams().UnlockClears}");
        var over = CampaignSettings.From(Settings.Parse(
            "xi.settings.main.CAMPAIGN_OPS_CREDIT_PERIOD = 3600\n" +
            "xi.settings.main.CAMPAIGN_OPS_CREDIT_BANK = 3\n" +
            "xi.settings.main.CAMPAIGN_OPS_UNLOCK_CLEARS = 8\n" +
            "xi.settings.main.CAMPAIGN_OPS_MIN_EXP_LEVEL = 20\n")).OpsParams();
        Check("settings override: the CAMPAIGN_OPS_* keys flow to the params", "3600,3,8,20",
            $"{over.CreditPeriodSec},{over.CreditBank},{over.UnlockClears},{over.MinExpLevel}");
        Check("the override's credit cap is 1 + bank (1 + 3 = 4)", 4,
            XI.QuestContent.Campaign.CampaignOpCredits.Cap(over));

        Console.WriteLine("CO5 Campaign Ops: mission log 8 -- the real 0x056 current-op and completion bytes");
        var c = new CharData();
        c.SetCampaignCurrent(42);
        var offer = GameOkPackets.QuestOffer(c, 6, 0); // the ToAU offer page (log 6) carries the current Campaign op at d[7]
        Check("current op: 0x056 opcode on the ToAU offer page, port 0x80", "86,128",
            $"{offer.GetOpcode()},{BitConverter.ToUInt16(offer.Buffer, 36)}");
        Check("current op 42 lands in d[7] (the client's campaignlog current slot)", 42u,
            BitConverter.ToUInt32(offer.Buffer, 32));

        c.SetCampaignComplete(5, true);    // half 0: word 0, bit 5
        c.SetCampaignComplete(300, true);  // half 1: id 300 -> (300-256)=44 -> word 1, bit 12
        var cc0 = GameOkPackets.CampaignComplete(c, 0);
        var cc1 = GameOkPackets.CampaignComplete(c, 1);
        Check("completion flags 0-255 push on port 0x30, 256-511 on port 0x38", "48,56",
            $"{BitConverter.ToUInt16(cc0.Buffer, 36)},{BitConverter.ToUInt16(cc1.Buffer, 36)}");
        Check("op 5 complete -> bit 5 of word 0 on the 0x30 packet (0x20)", 0x20u,
            BitConverter.ToUInt32(cc0.Buffer, 4));
        Check("op 300 complete -> bit 12 of word 1 on the 0x38 packet (0x1000)", 0x1000u,
            BitConverter.ToUInt32(cc1.Buffer, 8));
        Check("round-trip: SetCampaignCurrent/Complete read back through CharData", "42,True,True,False",
            $"{c.CampaignCurrent},{c.CampaignComplete(5)},{c.CampaignComplete(300)},{c.CampaignComplete(6)}");

        Console.WriteLine("CO5 Campaign Ops: the char_campaign_ops clears table (CampaignOpsStore) against MariaDB");
        const uint ch1 = 990001, ch2 = 990002, ch3 = 990003;
        const int opId = 123, otherOp = 124;
        foreach (var ch in new uint[] { ch1, ch2, ch3 })
            Sql(db, XI.Quests.CampaignOpsStore.SqlDeleteCharOps, ch);
        try
        {
            XI.Quests.CampaignOpsStore.AddClear(db, ch1, opId);  // ch1 -> 1
            XI.Quests.CampaignOpsStore.AddClear(db, ch1, opId);  // ch1 -> 2 (ON DUPLICATE KEY bumps)
            XI.Quests.CampaignOpsStore.SetClears(db, ch2, opId, 5);
            Check("CharClears: AddClear bumps the running count (ch1 -> 2)", 2,
                XI.Quests.CampaignOpsStore.CharClears(db, ch1, opId));
            Check("CharClears: SetClears sets it outright (ch2 -> 5)", 5,
                XI.Quests.CampaignOpsStore.CharClears(db, ch2, opId));
            Check("CharClears: a char with no row reads 0 (not -1)", 0,
                XI.Quests.CampaignOpsStore.CharClears(db, ch3, opId));
            Check("ServerWideClears: SUM over every char for the op (2 + 5 = 7)", 7,
                XI.Quests.CampaignOpsStore.ServerWideClears(db, opId));
            Check("ServerWideClears: an op no char has cleared reads 0", 0,
                XI.Quests.CampaignOpsStore.ServerWideClears(db, otherOp));
            XI.Quests.CampaignOpsStore.AddClear(db, ch3, opId);  // a fresh char's first clear inserts the row
            Check("AddClear inserts a new (charid, op_id) row at 1, lifting the server-wide total to 8", "1,8",
                $"{XI.Quests.CampaignOpsStore.CharClears(db, ch3, opId)},{XI.Quests.CampaignOpsStore.ServerWideClears(db, opId)}");
        }
        finally
        {
            foreach (var ch in new uint[] { ch1, ch2, ch3 })
                Sql(db, XI.Quests.CampaignOpsStore.SqlDeleteCharOps, ch);
        }
    }

    // --- the settings defaults ([R]/[W]/[A]) and the loader; each [A] constant has its own check -------------------
    private static void PureChecks()
    {
        Console.WriteLine("CampaignWorldSettings defaults (each [A]/[W]/[R] pinned) and the loader");
        var d = new CampaignWorldSettings();
        // [W] the tally time (R8: Monday 00:00 JST)
        Check("[W] TallyWeekday = 1 (Monday)", 1, d.TallyWeekday);
        Check("[W] TallyHour = 0", 0, d.TallyHour);
        // [R] the scheduler rates and caps (R4, R7, R9)
        Check("[R] BattlesPerDayMin = 1.4", 1.4, d.BattlesPerDayMin);
        Check("[R] BattlesPerDayMax = 2.5", 2.5, d.BattlesPerDayMax);
        Check("[A] RareBattleFactor default 0.25 (R4: r23/r24 'rarely')", 0.25, d.RareBattleFactor);
        Check("[R] BattleMinutesMedian = 28", 28.0, d.BattleMinutesMedian);
        Check("[R] BattleMinutesMin = 1.5", 1.5, d.BattleMinutesMin);
        Check("[R] BattleMinutesMax = 115", 115.0, d.BattleMinutesMax);
        Check("[R] HeroismCap = 200", 200, d.HeroismCap);
        Check("[R] InfluenceCap = 250", 250, d.InfluenceCap);
        // [A] the reconstructions, each its own check
        Check("[A] PhantomBattles default true", true, d.PhantomBattles);
        Check("[A] BattleWinHeroism default 1", 1, d.BattleWinHeroism);
        Check("[A] BattleWinInfluence default 10", 10, d.BattleWinInfluence);
        Check("[A] BattleLossFortificationsPct default 20", 20, d.BattleLossFortificationsPct);
        Check("[A] BattleLossInfluence default 10", 10, d.BattleLossInfluence);
        Check("[A] TieKeepsOwner default true (Q3 (a))", true, d.TieKeepsOwner);
        Check("[A] ArmyDriftStep default 0 (no-op)", 0, d.ArmyDriftStep);
        Check("[A] TallyMessage default true (retail intent)", true, d.TallyMessage);

        var s = Settings.Parse(
            "xi.settings.main.CAMPAIGN_TIE_KEEPS_OWNER = false\n" +
            "xi.settings.main.CAMPAIGN_BATTLE_WIN_HEROISM = 7\n" +
            "xi.settings.main.CAMPAIGN_TALLY_HOUR = 5\n" +
            "xi.settings.main.CAMPAIGN_BATTLES_PER_DAY_MAX = 3.5\n" +
            "xi.settings.main.CAMPAIGN_RARE_BATTLE_FACTOR = 0.5\n");
        var ld = CampaignWorldSettings.From(s);
        Check("loader overrides only present keys", "False,7,5,3.5,0.5", $"{ld.TieKeepsOwner},{ld.BattleWinHeroism},{ld.TallyHour},{ld.BattlesPerDayMax},{ld.RareBattleFactor}");
        Check("loader keeps defaults for absent keys", "1,True,1.4", $"{ld.TallyWeekday},{ld.PhantomBattles},{ld.BattlesPerDayMin}");
        Check("loader null settings -> defaults", "True,1", $"{CampaignWorldSettings.From(null).TieKeepsOwner},{CampaignWorldSettings.From(null).TallyWeekday}");

        Console.WriteLine("CampaignData pinned to XI.Map.CampaignMap, and the CBOR payload");
        Check("CampaignRegions.Count == CampaignMap.RegionCount", CampaignMap.RegionCount, CampaignRegions.Count);
        bool armyOk = true;
        int frontline = 0, canBattle = 0, rareBattle = 0;
        for (byte id = 0; id < CampaignRegions.Count; id++)
        {
            foreach (byte ctl in new byte[] { 2, 4, 6, 8 })
                if (CampaignRegions.ArmyOf(ctl, id) != CampaignMap.ArmyOf(ctl, id)) armyOk = false;
            if (CampaignRegions.BeastmanArmy(id) != CampaignMap.BeastmanArmy(id)) armyOk = false;
            if (CampaignRegions.IsFrontline(id)) frontline++;
            if (CampaignRegions.CanBattle(id)) canBattle++;
            if (CampaignRegions.IsRareBattle(id)) rareBattle++;
        }
        Check("CampaignData.ArmyOf / BeastmanArmy match CampaignMap for every region and control", true, armyOk);
        Check("20 frontline regions (all but the 3 cities and 3 strongholds)", 20, frontline);
        // R4 ([R]): the battle flag is never set on r25, so 19 of the 20 frontline regions can hold a battle.
        Check("19 battle-capable frontline regions (R4: never r25)", 19, canBattle);
        Check("CanBattle excludes r25 (Throne Room) but IsFrontline includes it (flips at tally)", "False,True",
            $"{CampaignRegions.CanBattle(25)},{CampaignRegions.IsFrontline(25)}");
        Check("IsRareBattle is exactly r23 (Baileys) and r24 (Keep) -- R4 'rarely'", "2,True,True",
            $"{rareBattle},{CampaignRegions.IsRareBattle(23)},{CampaignRegions.IsRareBattle(24)}");
        Check("CampaignControl values (San d'Oria/Bastok/Windurst/beastmen)", "2,4,6,8",
            $"{CampaignControl.Sandoria},{CampaignControl.Bastok},{CampaignControl.Windurst},{CampaignControl.Beastmen}");
        Check("CampaignControl.OfSide matches CampaignMap.ControlOf(side + 1)",
            $"{CampaignMap.ControlOf(1)},{CampaignMap.ControlOf(2)},{CampaignMap.ControlOf(3)},{CampaignMap.ControlOf(4)}",
            $"{CampaignControl.OfSide(0)},{CampaignControl.OfSide(1)},{CampaignControl.OfSide(2)},{CampaignControl.OfSide(3)}");
        Check("NationSideOf: San d'Oria 0, Bastok 1, Windurst 2, Northlands -1", "0,1,2,-1",
            $"{CampaignRegions.NationSideOf(3)},{CampaignRegions.NationSideOf(9)},{CampaignRegions.NationSideOf(16)},{CampaignRegions.NationSideOf(22)}");

        var up = new CampaignStateUpdate { Tallied = true };
        up.Regions.Add(new CampaignRegionRow
        {
            Id = 3, Battle = true, Nation = 4, Heroism = 9,
            InfluenceSandoria = 1, InfluenceBastok = 2, InfluenceWindurst = 3, InfluenceBeastman = 4,
            Fortifications = 100, Resources = 50, MaxFortifications = 500, MaxResources = 200,
        });
        up.Armies.Add(new CampaignArmyRow { Reconnaissance = 5, Morale = 60, Prosperity = 70 });
        var rt = CampaignStateUpdate.FromBytes(up.ToBytes());
        Check("codec round-trip: tallied, 1 region, 1 army", "True,1,1", $"{rt.Tallied},{rt.Regions.Count},{rt.Armies.Count}");
        var r0 = rt.Regions[0];
        Check("codec region fields", "3,True,4,9,1,2,3,4,100,50,500,200",
            $"{r0.Id},{r0.Battle},{r0.Nation},{r0.Heroism},{r0.InfluenceSandoria},{r0.InfluenceBastok},{r0.InfluenceWindurst},{r0.InfluenceBeastman},{r0.Fortifications},{r0.Resources},{r0.MaxFortifications},{r0.MaxResources}");
        var a0 = rt.Armies[0];
        Check("codec army fields", "5,60,70", $"{a0.Reconnaissance},{a0.Morale},{a0.Prosperity}");
        Check("codec garbage -> null", true, CampaignStateUpdate.FromBytes(new byte[] { 0xFF, 0x00 }) == null);
    }

    // --- CO4 (campaign-allied): the Allied Campaign tunables seam + the battle-end award math -----------------------
    // The battle-end award (ZoneHost.CampaignAwardTaggedChars) is harness-unreachable (it needs real players and a real
    // fight), so its pure pay is pinned here through the same CampaignSettings -> AlliedParams -> CampaignEvaluation chain
    // the live seam uses. The 245 EXP -> 122 notes sample is [R]-locked (C5-capture-20261123 F6).
    private static void AlliedCampaignChecks()
    {
        Console.WriteLine("CO4 Allied Campaign: the settings->params seam and the battle-end award math");
        var p = new CampaignSettings().AlliedParams();
        Check("[R]/[W] AlliedParams defaults (notes permille, cap base/perRank, divisor, weight)",
            "500,600,100,10,10", $"{p.TagNotesPermille},{p.TagExpCapBase},{p.TagExpCapPerRank},{p.TagScoreDivisor},{p.TagEnhancingWeight}");
        Check("[W] AlliedParams cadence/validity/promotion/realign/floor defaults",
            "120,1,30,10000,300,0", $"{p.EvalHours},{p.EvalHoursRhapsody},{p.MedalValidDays},{p.PromotionPoints},{p.RealignNotes},{p.DemotionWotgFloor}");
        Check("AlliedParams equals CampaignAlliedParams.Defaults", true,
            p.Equals(XI.QuestContent.Campaign.CampaignAlliedParams.Defaults));
        Check("CampaignSettings.From(null).AlliedParams() -> defaults", "500,120,10000",
            $"{CampaignSettings.From(null).AlliedParams().TagNotesPermille},{CampaignSettings.From(null).AlliedParams().EvalHours},{CampaignSettings.From(null).AlliedParams().PromotionPoints}");

        // the battle-award pay: score 2450 at rank 0 -> 245 EXP (floor(2450/10), under the 600 cap) -> 122 notes [R-locked]
        var award = XI.QuestContent.Campaign.CampaignEvaluation.Evaluate(
            new XI.QuestContent.Campaign.CampaignEvaluation.Inputs(Damage: 2450, Healing: 0, EnhancingCasts: 0,
                MedalRank: 0, FestaActive: false, BonusPercent: 0), p);
        Check("[R] battle-award: score 2450 at rank 0 -> 245 EXP / 122 notes (the capture)", "245,122", $"{award.Exp},{award.Notes}");

        // Festa doubles the pre-floor notes (245.0 -> 245), the CAMPAIGN_BONUS mod adds its percent (128.6 -> 128)
        var festa = XI.QuestContent.Campaign.CampaignEvaluation.Evaluate(
            new XI.QuestContent.Campaign.CampaignEvaluation.Inputs(2450, 0, 0, 0, true, 0), p);
        Check("Festa doubles the notes (245 EXP -> 245 notes)", "245,245", $"{festa.Exp},{festa.Notes}");
        var bonus = XI.QuestContent.Campaign.CampaignEvaluation.Evaluate(
            new XI.QuestContent.Campaign.CampaignEvaluation.Inputs(2450, 0, 0, 0, false, 50), p);
        Check("CAMPAIGN_BONUS 50% raises the notes (122 -> 128)", "245,128", $"{bonus.Exp},{bonus.Notes}");

        // the medal rank raises the EXP cap: a huge score at rank 5 caps at 600 + 100*5 = 1100
        var capped = XI.QuestContent.Campaign.CampaignEvaluation.Evaluate(
            new XI.QuestContent.Campaign.CampaignEvaluation.Inputs(1_000_000, 0, 0, 5, false, 0), p);
        Check("medal rank 5 raises the EXP cap to 1100", 1100, capped.Exp);

        // enhancing casts feed the score through the weight (10 * 5 = 50 score -> 5 EXP)
        var casts = XI.QuestContent.Campaign.CampaignEvaluation.Evaluate(
            new XI.QuestContent.Campaign.CampaignEvaluation.Inputs(0, 0, 5, 0, false, 0), p);
        Check("enhancing casts feed the score (5 casts -> 50 score -> 5 EXP)", 5, casts.Exp);

        // a settings override flows through CampaignSettings.AlliedParams into the award ratio
        var over = CampaignSettings.From(Settings.Parse("xi.settings.main.CAMPAIGN_TAG_NOTES_PERMILLE = 1000\n")).AlliedParams();
        Check("settings override: CAMPAIGN_TAG_NOTES_PERMILLE 1000 flows to the params", 1000, over.TagNotesPermille);
    }

    // --- the weekly tally (R8, R7, Q3) ----------------------------------------------------------------------------
    private static void TallyChecks(IDatabase db)
    {
        Console.WriteLine("the weekly tally: frontline flips to the highest influence, tie keeps the owner, heroism resets");
        CleanMap(db);
        // frontline flips
        SetRegion(db, 1, nation: 8, hero: 150, s: 100, b: 0, w: 0, x: 0, fort: 0, maxFort: 0);   // San d'Oria wins
        SetRegion(db, 2, nation: 2, hero: 10, s: 0, b: 0, w: 0, x: 200, fort: 0, maxFort: 0);     // beastmen win
        SetRegion(db, 3, nation: 2, hero: 5, s: 50, b: 50, w: 0, x: 0, fort: 0, maxFort: 0);      // tie San d'Oria/Bastok
        SetRegion(db, 4, nation: 2, hero: 20, s: 30, b: 0, w: 80, x: 0, fort: 0, maxFort: 0);     // Windurst wins
        // the cities and strongholds never change (R3)
        Sql(db, "UPDATE campaign_map SET nation = 2, heroism = 99, influence_beastman = 240 WHERE id = 0");  // San d'Oria city
        Sql(db, "UPDATE campaign_map SET nation = 4, heroism = 88, influence_sandoria = 240 WHERE id = 5");  // La Vaule stronghold

        var sent = new List<IIpcMessage>();
        var cs = new CampaignSystem(db, sent.Add, new CampaignWorldSettings(), () => 1.0);
        cs.UpdateWeekCampaign();

        Check("frontline flips to strictly highest: region 1 -> San d'Oria (2)", 2, MapInt(db, 1, "nation"));
        Check("frontline flips to highest: region 2 -> beastmen (8)", 8, MapInt(db, 2, "nation"));
        Check("tie keeps the owner (Q3 (a)): region 3 stays San d'Oria (2)", 2, MapInt(db, 3, "nation"));
        Check("frontline flips: region 4 -> Windurst (6)", 6, MapInt(db, 4, "nation"));
        Check("heroism resets to 0 on the frontline (R7): region 1", 0, MapInt(db, 1, "heroism"));
        Check("heroism resets: region 4", 0, MapInt(db, 4, "heroism"));
        Check("influence is NOT reset (R7, unlike conquest): region 1 San d'Oria still 100", 100, MapInt(db, 1, "influence_sandoria"));
        Check("a city never changes (R3): region 0 nation 2, heroism 99 kept", "2,99", $"{MapInt(db, 0, "nation")},{MapInt(db, 0, "heroism")}");
        Check("a stronghold never changes (R3): region 5 nation 4, heroism 88 kept", "4,88", $"{MapInt(db, 5, "nation")},{MapInt(db, 5, "heroism")}");

        var ev = sent.OfType<CampaignEvent>().Single();
        Check("tally broadcasts one W2M_BroadcastState", (byte)CampaignMessage.W2M_BroadcastState, ev.TypeField);
        var state = CampaignStateUpdate.FromBytes(ev.Payload);
        Check("the broadcast is tallied (TallyMessage on) and carries all 26 regions + 7 armies", "True,26,7",
            $"{state.Tallied},{state.Regions.Count},{state.Armies.Count}");

        // TallyMessage off: the state is still broadcast, but not flagged tallied (chars are not told)
        CleanMap(db);
        SetRegion(db, 1, nation: 8, hero: 0, s: 100, b: 0, w: 0, x: 0, fort: 0, maxFort: 0);
        var sent2 = new List<IIpcMessage>();
        var csQuiet = new CampaignSystem(db, sent2.Add, new CampaignWorldSettings { TallyMessage = false }, () => 1.0);
        csQuiet.UpdateWeekCampaign();
        Check("TallyMessage off: region still flips (2), broadcast not tallied", "2,False",
            $"{MapInt(db, 1, "nation")},{CampaignStateUpdate.FromBytes(sent2.OfType<CampaignEvent>().Single().Payload).Tallied}");

        // tie -> beastmen when TieKeepsOwner is off (Q3 (b))
        CleanMap(db);
        SetRegion(db, 6, nation: 2, hero: 0, s: 50, b: 50, w: 0, x: 0, fort: 0, maxFort: 0);
        var csTieBeast = new CampaignSystem(db, _ => { }, new CampaignWorldSettings { TieKeepsOwner = false }, () => 1.0);
        csTieBeast.UpdateWeekCampaign();
        Check("TieKeepsOwner off: a tie goes to the beastmen (8), region 6", 8, MapInt(db, 6, "nation"));
    }

    // --- battles: explicit start/end and phantom outcomes (R4, R5, Q5) -------------------------------------------
    private static void BattleChecks(IDatabase db)
    {
        Console.WriteLine("battles: StartBattle / EndBattle, the phantom outcomes and their Q5 amounts");
        CleanMap(db);
        long now = 1_000_000;

        // start sets the flag and broadcasts
        var sent = new List<IIpcMessage>();
        var cs = new CampaignSystem(db, sent.Add, new CampaignWorldSettings(), () => 0.5);
        cs.StartBattle(1, now);
        Check("StartBattle(1): isbattle set, broadcast carries the battle", "1,True", $"{MapInt(db, 1, "isbattle")}," +
            $"{CampaignStateUpdate.FromBytes(sent.OfType<CampaignEvent>().Last().Payload).Regions.First(r => r.Id == 1).Battle}");
        cs.StartBattle(0, now); // a city is not a frontline, so this is a no-op
        Check("StartBattle ignores a city (not frontline): region 0 stays off", 0, MapInt(db, 0, "isbattle"));
        cs.StartBattle(25, now); // R4 ([R]): r25 (Throne Room) never gets a battle, even via the CO3 StartBattle seam
        Check("StartBattle ignores r25 (Throne Room, R4): region 25 stays off", 0, MapInt(db, 25, "isbattle"));

        // explicit loss: fortifications fall by the pct, the beastmen gain influence
        SetRegion(db, 1, nation: 2, hero: 0, s: 0, b: 0, w: 0, x: 0, fort: 100, maxFort: 500);
        cs.StartBattle(1, now);
        cs.EndBattle(1, alliedWin: false);
        Check("EndBattle(loss): isbattle cleared, fortifications fall 20% (100 -> 80), beastmen +10", "0,80,10",
            $"{MapInt(db, 1, "isbattle")},{MapInt(db, 1, "current_fortifications")},{MapInt(db, 1, "influence_beastman")}");

        // explicit win (the CO3 seam): heroism +1, the region's nation gains influence
        SetRegion(db, 2, nation: 2, hero: 5, s: 0, b: 0, w: 0, x: 0, fort: 0, maxFort: 0); // region 2 is San d'Oria's (side 0)
        cs.StartBattle(2, now);
        cs.EndBattle(2, alliedWin: true);
        Check("EndBattle(win): isbattle cleared, heroism +1 (6), the region's nation (San d'Oria) +10", "0,6,10",
            $"{MapInt(db, 2, "isbattle")},{MapInt(db, 2, "heroism")},{MapInt(db, 2, "influence_sandoria")}");

        // phantom draw -> loss (rng >= 0.5)
        CleanMap(db);
        SetRegion(db, 8, nation: 4, hero: 0, s: 0, b: 0, w: 0, x: 0, fort: 200, maxFort: 500); // Bastok block
        var csLoss = new CampaignSystem(db, _ => { }, new CampaignWorldSettings(), () => 0.9);
        csLoss.StartBattle(8, now);
        csLoss.EndBattle(8); // phantom: rng 0.9 -> loss
        Check("phantom draw (rng high) -> loss: fortifications fall (200 -> 160), beastmen +10", "0,160,10",
            $"{MapInt(db, 8, "isbattle")},{MapInt(db, 8, "current_fortifications")},{MapInt(db, 8, "influence_beastman")}");

        // phantom draw -> win (rng < 0.5)
        SetRegion(db, 9, nation: 4, hero: 10, s: 0, b: 0, w: 0, x: 0, fort: 0, maxFort: 0); // Bastok block (side 1)
        var csWin = new CampaignSystem(db, _ => { }, new CampaignWorldSettings(), () => 0.1);
        csWin.StartBattle(9, now);
        csWin.EndBattle(9); // phantom: rng 0.1 -> win
        Check("phantom draw (rng low) -> win: heroism +1 (11), Bastok +10", "0,11,10",
            $"{MapInt(db, 9, "isbattle")},{MapInt(db, 9, "heroism")},{MapInt(db, 9, "influence_bastok")}");

        // caps: heroism at HeroismCap, influence at InfluenceCap
        SetRegion(db, 10, nation: 2, hero: 200, s: 250, b: 0, w: 0, x: 0, fort: 0, maxFort: 0);
        cs.StartBattle(10, now);
        cs.EndBattle(10, alliedWin: true);
        Check("win at the caps: heroism stays 200, San d'Oria influence stays 250", "200,250",
            $"{MapInt(db, 10, "heroism")},{MapInt(db, 10, "influence_sandoria")}");
    }

    // --- the scheduler at the R4 rates (deterministic with injected rng) -----------------------------------------
    private static void SchedulerChecks(IDatabase db)
    {
        Console.WriteLine("the battle scheduler: starts at the R4 rate and ends due battles (injected rng)");
        CleanMap(db);
        double rngVal = 1.0;
        var sch = new CampaignSystem(db, _ => { }, new CampaignWorldSettings(), () => rngVal);
        long t = 10_000_000;

        sch.ScheduleTick(t); // the first call only arms the baseline
        rngVal = 1.0; t += 2400; sch.ScheduleTick(t);
        Check("first scheduler tick arms the baseline, then rng high -> no battle starts", 0, MapInt(db, 1, "isbattle"));

        CleanMap(db);
        rngVal = 0.0; t += 2400; sch.ScheduleTick(t); // rng 0 < p -> every eligible frontline region starts
        Check("rng 0 -> a frontline region starts (region 1)", 1, MapInt(db, 1, "isbattle"));
        Check("the scheduler never starts a city (region 0)", 0, MapInt(db, 0, "isbattle"));
        Check("the scheduler never starts a stronghold (region 5)", 0, MapInt(db, 5, "isbattle"));
        // R4 ([R]): even with rng 0 (every eligible region starts), r25 is not eligible and stays off.
        Check("the scheduler never starts r25 (Throne Room), even at rng 0", 0, MapInt(db, 25, "isbattle"));

        rngVal = 1.0; t += 200_000; sch.ScheduleTick(t); // past the battle lengths; rng high -> none restart
        Check("due battles end: region 1 back to no battle", 0, MapInt(db, 1, "isbattle"));
    }

    // --- army drift (R11, [A]) and HandleMessage -----------------------------------------------------------------
    private static void DriftAndHandleChecks(IDatabase db)
    {
        Console.WriteLine("army drift (no-op at step 0) and HandleMessage (M2W_GM_Tally)");
        string nationBefore = $"{NationInt(db, 1, "reconnaissance")},{NationInt(db, 1, "morale")},{NationInt(db, 1, "prosperity")}";
        var cs = new CampaignSystem(db, _ => { }, new CampaignWorldSettings(), () => 1.0);
        cs.DriftArmies();
        string nationAfter = $"{NationInt(db, 1, "reconnaissance")},{NationInt(db, 1, "morale")},{NationInt(db, 1, "prosperity")}";
        Check("DriftArmies at ArmyDriftStep 0 is a no-op (campaign_nation unchanged)", nationBefore, nationAfter);

        CleanMap(db);
        SetRegion(db, 1, nation: 8, hero: 0, s: 100, b: 0, w: 0, x: 0, fort: 0, maxFort: 0);
        var ipp = new Ipp(1, 2);
        bool handled = cs.HandleMessage((byte)CampaignMessage.M2W_GM_Tally, new IppPayload(ipp, Array.Empty<byte>()));
        Check("HandleMessage(M2W_GM_Tally): runs the tally (region 1 -> San d'Oria 2), returns true", "True,2",
            $"{handled},{MapInt(db, 1, "nation")}");
        Check("HandleMessage(unknown type): returns false", false, cs.HandleMessage(99, new IppPayload(ipp, Array.Empty<byte>())));
    }

    private static int NationInt(IDatabase db, int id, string col)
    {
        var r = LoginDb.PreparedStmt(db, $"SELECT {col} AS v FROM campaign_nation WHERE id = ?", id);
        r.Next();
        return r.Get<int>("v");
    }

    // --- the TimeServer tally hook (Monday 00:00 JST) ------------------------------------------------------------
    private static void TimeServerChecks(IDatabase db)
    {
        Console.WriteLine("TimeServer drives the campaign tally at Monday 00:00 JST, once");
        CleanMap(db);
        SetRegion(db, 1, nation: 8, hero: 50, s: 100, b: 0, w: 0, x: 0, fort: 0, maxFort: 0);

        var sent = new List<IIpcMessage>();
        var conquest = new ConquestSystem(db, sent.Add);
        var campaign = new CampaignSystem(db, sent.Add, new CampaignWorldSettings(), () => 1.0); // rng high: no battle noise
        long now = Utc(2026, 10, 18, 14, 59, 59); // Sunday 23:59:59 JST
        var ts = new TimeServer(conquest, db, new DailyTallySettings { Enable = false }, () => now, null, campaign, new CampaignWorldSettings());

        int Tallies() => sent.OfType<CampaignEvent>().Count(e =>
            e.TypeField == (byte)CampaignMessage.W2M_BroadcastState && CampaignStateUpdate.FromBytes(e.Payload).Tallied);

        ts.Tick(); // first tick arms the markers
        Check("before Monday: no campaign tally", 0, Tallies());
        now = Utc(2026, 10, 18, 15, 0, 0, 500); // Monday 00:00 JST
        ts.Tick();
        Check("Monday 00:00 JST: the campaign tally fires once (region 1 -> San d'Oria 2)", "1,2", $"{Tallies()},{MapInt(db, 1, "nation")}");
        now += 1000; ts.Tick();
        Check("same hour again: no second tally", 1, Tallies());
    }

    // --- the engine wiring and the map-side broadcast apply across two processes (G7) ----------------------------
    private static void EngineAndRoundTripChecks(IDatabase db)
    {
        Console.WriteLine("the engine exposes Campaign and routes CampaignEvent; two map processes stay in step (G7)");
        long now = Utc(2026, 10, 19, 12, 0, 0);

        CleanMap(db);
        SetRegion(db, 1, nation: 8, hero: 0, s: 100, b: 0, w: 0, x: 0, fort: 0, maxFort: 0);
        var chan = new QueueWorldChannel();
        var eng = new WorldEngine(db, chan, new ZoneSettings(), new DailyTallySettings(), () => now);
        Check("WorldEngine exposes a real CampaignSystem (not the null system)", true, eng.Campaign != null);
        var framed = IpcFraming.ToBytesWithHeader(new CampaignEvent { TypeField = (byte)CampaignMessage.M2W_GM_Tally, Payload = Array.Empty<byte>() });
        chan.Inject(new Ipp(1, 2), framed);
        eng.Pump();
        Check("the engine routes a CampaignEvent to CampaignSystem (GM tally flips region 1 -> 2)", 2, MapInt(db, 1, "nation"));

        // two map processes applying the same world broadcast
        var dataDir = FindDataDir();
        var grades = Grades.Load(dataDir);
        var stats = new CharStats(GrowthTables.Load(db), new ItemData(db), new StatSettings());
        ZoneHost NewZone() => new ZoneHost(db, new CharLoader(db, grades, new AbilityTable(), stats), dataDir, true, _ => { });
        var zoneA = NewZone();
        var zoneB = NewZone();
        var world = new CampaignSystem(db, m => { zoneA.OnIpc(m); zoneB.OnIpc(m); }, new CampaignWorldSettings(), () => 1.0);

        byte Owner(ZoneHost z, byte id) => z.CampaignState.Regions.First(r => r.Id == id).Owner;

        world.SetRegionControl(1, CampaignControl.Bastok); // nation 4 -> owner army(1)+1 = 2, broadcast to both
        Check("both processes apply the broadcast: region 1 owner 2 on A and B", "2,2", $"{Owner(zoneA, 1)},{Owner(zoneB, 1)}");

        // a direct DB change WITHOUT a broadcast does not reach the caches (they hold the broadcast state)
        Sql(db, "UPDATE campaign_map SET nation = ? WHERE id = 1", CampaignControl.Windurst);
        Check("no broadcast -> both caches stay at owner 2 (not the stale per-map DB read of G7)", "2,2", $"{Owner(zoneA, 1)},{Owner(zoneB, 1)}");

        world.SetRegionControl(1, CampaignControl.Windurst); // now broadcast the change
        Check("after the broadcast: both caches move to owner 3 together", "3,3", $"{Owner(zoneA, 1)},{Owner(zoneB, 1)}");

        // a tallied broadcast applies cleanly on a map with no scripts loaded (the results message guard no-ops)
        CleanMap(db);
        SetRegion(db, 2, nation: 2, hero: 0, s: 0, b: 0, w: 0, x: 200, fort: 0, maxFort: 0);
        world.UpdateWeekCampaign(); // Tallied = true to both zones
        Check("a tallied broadcast applies without scripts (region 2 owner = Orcs 4) on both", "4,4", $"{Owner(zoneA, 2)},{Owner(zoneB, 2)}");
    }

    // --- CO3: the world's live-battle protocol (M2W_BattleResolved) ----------------------------------------------
    // The world reaches CampaignSystem only here (the golden harness never does), so this is CO3's real proof that a
    // map claiming a battle Live makes the world yield the phantom end-timer, that a reported win/loss drives the CO2
    // EndBattle deltas, and that the liveness net ends a Live battle the map never resolves.
    private static void BattleResolvedChecks(IDatabase db)
    {
        Console.WriteLine("CO3: M2W_BattleResolved -- a live battle supersedes the phantom scheduler and drives the real outcome");
        CleanMap(db);
        long now = 20_000_000;
        var ipp = new Ipp(1, 2);
        byte[] Msg(byte region, CampaignBattleStatus s) => new[] { region, (byte)s };

        // a Live claim (via HandleMessage) marks the region live; the phantom end-loop then yields it
        SetRegion(db, 4, nation: 2, hero: 0, s: 0, b: 0, w: 0, x: 0, fort: 100, maxFort: 500); // Batallia, San d'Oria
        var cs = new CampaignSystem(db, _ => { }, new CampaignWorldSettings(), () => 0.9); // rng high: phantom would draw a loss, and no new starts
        cs.ScheduleTick(now);          // arm the baseline clock (the world's only clock in HandleMessage)
        cs.StartBattle(4, now);
        bool live = cs.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.Live)));
        Check("M2W_BattleResolved(Live): handled, the battle stays flagged (region 4)", "True,1", $"{live},{MapInt(db, 4, "isbattle")}");
        cs.ScheduleTick(now + 1_000_000); // well past any battle length (<= 115 min) but the live claim must survive it
        Check("the phantom scheduler never ends a live battle (region 4 still flagged)", 1, MapInt(db, 4, "isbattle"));

        // AlliedWin drives EndBattle(win): heroism +1, the region's nation +10, flag cleared
        SetRegion(db, 4, nation: 2, hero: 5, s: 0, b: 0, w: 0, x: 0, fort: 100, maxFort: 500);
        cs.StartBattle(4, now);
        cs.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.Live)));
        bool win = cs.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.AlliedWin)));
        Check("M2W_BattleResolved(AlliedWin): win deltas (heroism 6, San d'Oria +10), flag cleared", "True,0,6,10",
            $"{win},{MapInt(db, 4, "isbattle")},{MapInt(db, 4, "heroism")},{MapInt(db, 4, "influence_sandoria")}");

        // BeastmenWin drives EndBattle(loss): fortifications fall 20%, beastmen +10
        SetRegion(db, 4, nation: 2, hero: 0, s: 0, b: 0, w: 0, x: 0, fort: 100, maxFort: 500);
        cs.StartBattle(4, now);
        cs.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.Live)));
        bool loss = cs.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.BeastmenWin)));
        Check("M2W_BattleResolved(BeastmenWin): loss deltas (fort 100->80, beastmen +10), flag cleared", "True,0,80,10",
            $"{loss},{MapInt(db, 4, "isbattle")},{MapInt(db, 4, "current_fortifications")},{MapInt(db, 4, "influence_beastman")}");

        // the liveness net: a Live battle the map never resolves is force-ended as a loss after LiveBattleTimeoutMs,
        // measured from the last ScheduleTick (a small timeout keeps the elapsed -- and so the start probability -- tiny)
        CleanMap(db);
        SetRegion(db, 4, nation: 2, hero: 0, s: 0, b: 0, w: 0, x: 0, fort: 100, maxFort: 500);
        var csNet = new CampaignSystem(db, _ => { }, new CampaignWorldSettings { LiveBattleTimeoutMs = 1000 }, () => 0.9);
        csNet.ScheduleTick(now);
        csNet.StartBattle(4, now);
        csNet.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.Live)));
        csNet.ScheduleTick(now + 1500); // past the 1000 ms net deadline
        Check("liveness net: a Live battle unresolved past LiveBattleTimeoutMs ends as a loss (fort 100->80), flag cleared", "0,80",
            $"{MapInt(db, 4, "isbattle")},{MapInt(db, 4, "current_fortifications")}");

        // CanBattle still guards the Live path (r25 can never be flagged, even by a map's Live claim)
        Check("M2W_BattleResolved(Live) on r25 (Throne Room) is a no-op (CanBattle guard)", 0, MapInt(db, 25, "isbattle"));
        cs.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(25, CampaignBattleStatus.Live)));
        Check("r25 still off after a Live claim", 0, MapInt(db, 25, "isbattle"));

        // a malformed payload is rejected
        Check("M2W_BattleResolved short payload (< 2 bytes) -> false", false,
            cs.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, new byte[] { 4 })));

        // #5: a resolve for a region NOT in a battle is a no-op (a stray outcome, or a duplicate after the real one),
        // so it cannot re-apply the win/loss deltas.
        CleanMap(db);
        SetRegion(db, 3, nation: 2, hero: 7, s: 20, b: 0, w: 0, x: 0, fort: 0, maxFort: 0); // San d'Oria, NOT battling
        var csStray = new CampaignSystem(db, _ => { }, new CampaignWorldSettings(), () => 0.9);
        csStray.ScheduleTick(now);
        bool stray = csStray.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(3, CampaignBattleStatus.AlliedWin)));
        Check("[#5] a stray AlliedWin for a region not in a battle is a handled no-op (heroism stays 7, San d'Oria stays 20)", "True,7,20",
            $"{stray},{MapInt(db, 3, "heroism")},{MapInt(db, 3, "influence_sandoria")}");

        SetRegion(db, 4, nation: 2, hero: 5, s: 0, b: 0, w: 0, x: 0, fort: 100, maxFort: 500);
        csStray.StartBattle(4, now);
        csStray.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.Live)));
        csStray.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.AlliedWin))); // real: heroism 6, San +10
        csStray.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.AlliedWin))); // duplicate: no-op
        Check("[#5] a duplicate resolve after the real one does not re-apply deltas (heroism stays 6, San d'Oria stays 10)", "6,10",
            $"{MapInt(db, 4, "heroism")},{MapInt(db, 4, "influence_sandoria")}");

        // #6: a Live claim that arrives BEFORE the first ScheduleTick (no world clock yet) must survive later ticks --
        // its liveness deadline is anchored to the next real tick, not to an absolute LiveBattleTimeoutMs measured from 0
        // (which would force-end it as a loss on the second tick).
        CleanMap(db);
        SetRegion(db, 4, nation: 2, hero: 0, s: 0, b: 0, w: 0, x: 0, fort: 100, maxFort: 500);
        var csPre = new CampaignSystem(db, _ => { }, new CampaignWorldSettings(), () => 0.9);
        csPre.StartBattle(4, now);                                                                                     // flagged, no tick yet
        csPre.HandleMessage((byte)CampaignMessage.M2W_BattleResolved, new IppPayload(ipp, Msg(4, CampaignBattleStatus.Live))); // Live before any ScheduleTick
        csPre.ScheduleTick(now);        // first tick: arms the baseline AND anchors the parked live deadline to 'now'
        csPre.ScheduleTick(now + 1000); // a tick well within the (default 2 h) net -> the battle must still be live
        Check("[#6] a Live claim made before the first ScheduleTick survives later ticks (region 4 still flagged)", 1,
            MapInt(db, 4, "isbattle"));
    }

    // --- CO3: the battle data table (Batallia [R] from F3, every frontline zone covered [A]) ----------------------
    private static void BattleDataChecks()
    {
        Console.WriteLine("CO3: CampaignBattleData -- Batallia Downs [R] pinned to capture F3, the other frontline zones [A]");
        var b = CampaignBattleData.For(4);
        Check("Batallia is region 4 -> zone 84, San d'Oria (side 0), Orcish (3), and is [R] (not reconstructed)", "84,0,3,False",
            $"{b.ZoneId},{b.AlliedSide},{b.BeastmanArmy},{b.Reconstructed}");
        Check("[R] Batallia music 247, forts placed 240 s in, duration 660 s", "247,240,660",
            $"{b.Music},{b.FortDelaySeconds},{b.DurationSeconds}");
        Check("[R] Batallia messages: defensive 7632 / 7633 / 7634, offensive 7532 / 7571", "7632,7633,7634,7532,7571",
            $"{b.DefStartMsg},{b.DefEndMsg1},{b.DefEndMsg2},{b.OffStartMsg},{b.OffEndMsg}");
        Check("[R] Batallia num1: start [84,5,1,88] (flag on), end [84,5,0,88] (flag off)",
            "84,5,1,88|84,5,0,88", $"{string.Join(",", b.StartNum1)}|{string.Join(",", b.EndNum1)}");
        Check("[R] Batallia hero: Leonoyne, model 0x01000203, count 1, Hero flag",
            "Leonoyne,16777731,1,True", $"{b.Allied[0].Name},{b.Allied[0].Model},{b.Allied[0].Count},{b.Allied[0].Hero}");
        Check("[R] Batallia allied roster is 9 unit kinds; a healer (Royal Palliator) and siege (Allied Mantelet) are flagged",
            "9,True,True", $"{b.Allied.Length},{b.Allied.Any(u => u.Healer)},{b.Allied.Any(u => u.Siege)}");
        Check("[R] Batallia beastmen: 11 attackers across 6 kinds; one 450 s wave of 16 (9+6+1)",
            "11,6,1,16", $"{b.Beastmen.Sum(u => u.Count)},{b.Beastmen.Length},{b.Waves.Length}," +
            $"{b.Waves[0].Units.Sum(u => u.Count)}");
        Check("[R] Batallia wave fires at 450 s", 450, b.Waves[0].DelaySeconds);
        Check("[R] Batallia four forts 17121965-17121968 at F3 positions, hpp 100", "4,17121965,17121968,209.7,8.1,23.8,100",
            $"{b.Forts.Length},{b.Forts[0].MobId},{b.Forts[3].MobId},{b.Forts[0].X},{b.Forts[0].Y},{b.Forts[0].Z},{b.Forts[0].Hpp}");

        // every battle-capable frontline region has a row (so "a battle runs in every frontline zone from data" holds)
        int rows = 0, canBattle = 0; bool everyCanBattleHasRow = true, reconstructedFlagged = true, distinctForts = true;
        var fortIds = new HashSet<uint>();
        for (byte id = 0; id < CampaignRegions.Count; id++)
        {
            if (CampaignRegions.CanBattle(id))
            {
                canBattle++;
                var r = CampaignBattleData.For(id);
                if (r == null) { everyCanBattleHasRow = false; continue; }
                if (id != 4 && !r.Reconstructed) reconstructedFlagged = false; // only Batallia is [R]
                foreach (var f in r.Forts) if (!fortIds.Add(f.MobId)) distinctForts = false;
            }
            if (CampaignBattleData.For(id) != null) rows++;
        }
        Check("a row for every battle-capable frontline region (19), and no extras", "19,19", $"{canBattle},{rows}");
        Check("every battle-capable region has a data row", true, everyCanBattleHasRow);
        Check("only Batallia (region 4) is [R]; every other row is [A] (Reconstructed)", true, reconstructedFlagged);
        Check("every fort id across all rows is distinct (reconstructions don't collide with Batallia's 17121965-968)", true, distinctForts);

        // the region -> zone map and the [A] reconstruction fields (side / beastman army from the region)
        var r1 = CampaignBattleData.For(1);
        Check("[A] region 1 -> zone 81, San d'Oria (0), Orcish (3), reconstructed, 4 forts, same template music/delays",
            "81,0,3,True,4,247,240", $"{r1.ZoneId},{r1.AlliedSide},{r1.BeastmanArmy},{r1.Reconstructed},{r1.Forts.Length},{r1.Music},{r1.FortDelaySeconds}");
        var r22 = CampaignBattleData.For(22);
        Check("[A] a Northlands region (22): AlliedSide -1, Kindred (6), reconstructed", "-1,6,True",
            $"{r22.AlliedSide},{r22.BeastmanArmy},{r22.Reconstructed}");
        Check("[A] reconstruction side/army come from CampaignRegions (region 24 -> zone 155, side -1, Kindred 6)",
            $"155,{CampaignRegions.NationSideOf(24)},{CampaignRegions.BeastmanArmy(24)}",
            $"{CampaignBattleData.For(24).ZoneId},{CampaignBattleData.For(24).AlliedSide},{CampaignBattleData.For(24).BeastmanArmy}");
    }

    // --- CO3: the pure fight state machine (CampaignBattle), driven with a fake host -----------------------------
    private sealed class FakeBattleHost : ICampaignBattleHost
    {
        public long Now;
        private uint _next = 1000;
        public readonly List<uint> Beastmen = new();
        public readonly List<uint> Forts = new();
        public int StartMessages, EndMessages, Cleanups, Outcomes;
        public bool? LastAlliedWin;
        public byte LastRegion;
        public bool NoBeastmen; // #1: suppress every beastman spawn (model a zone with no spawnable cast rows)
        public bool SkipForts;  // #7: every fort placement is skipped (the fort mob is not in the zone -> returns 0)
        public long NowMs => Now;
        public IEnumerable<uint> SpawnUnit(CampaignBattleData.Unit unit, bool beastman)
        {
            var ids = new List<uint>();
            if (beastman && NoBeastmen) return ids;
            for (int i = 0; i < unit.Count; i++) { uint id = _next++; ids.Add(id); if (beastman) Beastmen.Add(id); }
            return ids;
        }
        public uint PlaceFort(CampaignBattleData.Fort fort) { if (SkipForts) return 0; uint id = _next++; Forts.Add(id); return id; }
        public void StartMessage(CampaignBattleData.Row row, CampaignBattleKind kind) => StartMessages++;
        public void EndMessage(CampaignBattleData.Row row, CampaignBattleKind kind, bool alliedWin) { EndMessages++; LastAlliedWin = alliedWin; }
        public void ReportOutcome(byte regionId, bool alliedWin) { Outcomes++; LastRegion = regionId; LastAlliedWin = alliedWin; }
        public void Cleanup() => Cleanups++;
    }

    private static void BattleStateMachineChecks()
    {
        Console.WriteLine("CO3: CampaignBattle state machine (fake host) -- start, fort/wave timing, and the end conditions");
        var row = CampaignBattleData.For(4); // Batallia: 11 initial beastmen, one 450 s wave of 16, 4 forts at 240 s, 660 s cap
        const long fortMs = 240_000, waveMs = 450_000, capMs = 660_000;

        // fort and wave timing
        var h = new FakeBattleHost();
        var fight = new CampaignBattle(row, CampaignBattleKind.Defensive, h);
        fight.Tick(0);
        Check("start: phase Active, start message once, 11 beastmen spawned, no forts yet", "Active,1,11,False",
            $"{fight.Phase},{h.StartMessages},{fight.BeastmenAlive},{fight.FortsPlaced}");
        fight.Tick(fortMs - 1000);
        Check("before 240 s: forts not placed, wave not spawned (still 11 beastmen)", "False,0,11",
            $"{fight.FortsPlaced},{fight.FortsAlive},{fight.BeastmenAlive}");
        fight.Tick(fortMs);
        Check("at 240 s: four forts placed, wave still not due (11 beastmen)", "True,4,11",
            $"{fight.FortsPlaced},{fight.FortsAlive},{fight.BeastmenAlive}");
        fight.Tick(waveMs - 1000);
        Check("before 450 s: wave not yet spawned (11 beastmen)", 11, fight.BeastmenAlive);
        fight.Tick(waveMs);
        Check("at 450 s: the wave spawns (11 + 16 = 27 beastmen alive)", 27, fight.BeastmenAlive);

        // defensive win: every attacker (initial + wave) dead, forts still standing
        var hw = new FakeBattleHost();
        var win = new CampaignBattle(row, CampaignBattleKind.Defensive, hw);
        win.Tick(0);
        win.Tick(waveMs); // forts placed, wave in
        foreach (var id in hw.Beastmen.ToArray()) win.NotifyMobKilled(id);
        win.Tick(waveMs + 1000);
        Check("defensive win: all beastmen dead -> Ended/AlliedWin, outcome reported allied, cleaned up once", "Ended,AlliedWin,True,1,1",
            $"{win.Phase},{win.Result},{hw.LastAlliedWin},{hw.Outcomes},{hw.Cleanups}");
        Check("defensive win reports region 4", 4, hw.LastRegion);

        // defensive loss: the four forts fall (beastmen still alive)
        var hl = new FakeBattleHost();
        var loss = new CampaignBattle(row, CampaignBattleKind.Defensive, hl);
        loss.Tick(0);
        loss.Tick(fortMs); // forts placed, wave not yet due (so not all waves in -> the win branch can't fire)
        foreach (var id in hl.Forts.ToArray()) loss.NotifyMobKilled(id);
        loss.Tick(fortMs + 1000);
        Check("defensive loss: all four forts destroyed -> Ended/BeastmenWin, outcome reported beastmen", "Ended,BeastmenWin,False",
            $"{loss.Phase},{loss.Result},{hl.LastAlliedWin}");

        // offensive win: the defenders AND all four points must be down
        var ho = new FakeBattleHost();
        var off = new CampaignBattle(row, CampaignBattleKind.Offensive, ho);
        off.Tick(0);
        off.Tick(waveMs); // forts placed, wave in
        foreach (var id in ho.Beastmen.ToArray()) off.NotifyMobKilled(id);
        off.Tick(waveMs + 1000);
        Check("offensive: defenders dead but forts standing -> not ended yet", "Active", $"{off.Phase}");
        foreach (var id in ho.Forts.ToArray()) off.NotifyMobKilled(id);
        off.Tick(waveMs + 2000);
        Check("offensive win: defenders and all four points down -> Ended/AlliedWin", "Ended,AlliedWin",
            $"{off.Phase},{off.Result}");

        // timeout: the duration cap is reached with the fight unresolved -> a beastman win ([A])
        var ht = new FakeBattleHost();
        var timeout = new CampaignBattle(row, CampaignBattleKind.Defensive, ht);
        timeout.Tick(0);
        timeout.Tick(capMs);
        Check("timeout: at the duration cap with beastmen alive -> Ended/BeastmenWin (an allied loss)", "Ended,BeastmenWin,False",
            $"{timeout.Phase},{timeout.Result},{ht.LastAlliedWin}");

        // #1 (belt-and-suspenders): a battle whose cast never spawned a single beastman must NEVER auto-win -- it can
        // only end by timeout. (The zone side also leaves such a region phantom via CampaignAnyEnemySpawnable; this
        // guards the pure state machine itself so an empty cast can't resolve as an allied win.)
        var hz = new FakeBattleHost { NoBeastmen = true };
        var zero = new CampaignBattle(row, CampaignBattleKind.Defensive, hz);
        zero.Tick(0);
        Check("[#1] zero-spawn: no beastman tracked, battle stays Active", "Active,0", $"{zero.Phase},{zero.BeastmenAlive}");
        zero.Tick(waveMs + 1000); // forts placed, the (suppressed) wave 'spawned', all waves in, still 0 enemies
        Check("[#1] zero-spawn: the all-enemies-dead branch cannot fire with no enemy ever spawned -> still Active (no auto-win)",
            "Active,None", $"{zero.Phase},{zero.Result}");
        zero.Tick(capMs);
        Check("[#1] zero-spawn: ends only by timeout (BeastmenWin), never a free AlliedWin", "Ended,BeastmenWin",
            $"{zero.Phase},{zero.Result}");

        // #7: a fort the host skipped (returns 0) is not counted alive, so it neither forces a loss nor is a phantom
        // fort that can never die -- here all four forts are skipped yet the allied win still completes.
        var hsk = new FakeBattleHost { SkipForts = true };
        var skip = new CampaignBattle(row, CampaignBattleKind.Defensive, hsk);
        skip.Tick(0);
        skip.Tick(fortMs); // fort placement attempted; every fort skipped (0) -> none counted, no instant fort-loss
        Check("[#7] skipped forts: placement attempted but 0 counted alive, and NO instant fort-loss", "Active,0",
            $"{skip.Phase},{skip.FortsAlive}");
        skip.Tick(waveMs);
        foreach (var id in hsk.Beastmen.ToArray()) skip.NotifyMobKilled(id);
        skip.Tick(waveMs + 1000);
        Check("[#7] skipped forts don't block an allied win (all beastmen dead -> AlliedWin)", "Ended,AlliedWin",
            $"{skip.Phase},{skip.Result}");

        // #2 / #3: the spawned units' and forts' allegiance is taken from the row, not a hardcoded San d'Oria/Orc. A
        // non-San d'Oria region (9 -> Bastok side 1, Quadav 4) proves it (CampaignArmy: Bastok 1, Quadav 4).
        var r9 = CampaignBattleData.For(9);
        Check("[#2] region 9 unit allegiance from the row: allied = Bastok (1), beastman = Quadav (4)", "1,4",
            $"{CampaignBattleData.UnitAllegiance(r9, false)},{CampaignBattleData.UnitAllegiance(r9, true)}");
        Check("[#3] region 9 fort allegiance: defensive -> the allied defender (Bastok 1), offensive -> the beastmen (Quadav 4)", "1,4",
            $"{CampaignBattleData.FortAllegiance(r9, CampaignBattleKind.Defensive)},{CampaignBattleData.FortAllegiance(r9, CampaignBattleKind.Offensive)}");
        Check("[#2] Batallia (region 4) stays San d'Oria (0) / Orcish (3)", "0,3",
            $"{CampaignBattleData.UnitAllegiance(row, false)},{CampaignBattleData.UnitAllegiance(row, true)}");

        // Abort (the world cleared the flag): tear down without reporting an outcome
        var ha = new FakeBattleHost();
        var abort = new CampaignBattle(row, CampaignBattleKind.Defensive, ha);
        abort.Tick(0);
        abort.Abort();
        Check("Abort: Ended, cleaned up once, but no outcome reported (the world already decided)", "Ended,1,0",
            $"{abort.Phase},{ha.Cleanups},{ha.Outcomes}");
    }
}
