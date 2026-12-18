using System;
using System.Collections.Generic;
using System.IO;
using XI.Map;
using XI.Persistence;
using XI.Script;
using XI.Zone;

// XI.Verify.Roe.Live -- live gate for Records of Eminence (ZoneHost.Roe: c2s 0x10C ROE_START, 0x10D ROE_REMOVE,
// 0x10E ROE_CLAIM; roeutils' parse, onCharLoad resets, the JST hourly cycles, onRecordTrigger; the RoE / currency /
// exp bindings) against the real MariaDB (xidb) with the real xi.roe global (C#) and the C# records.
//
// usage: XI.Verify.Roe.Live [port=3307] [database=xidb]  (a lane database keeps the run off the live one)
//
// Exit codes: 0 = all checks passed; 1 = a check failed; 3 = DB not reachable (prerequisite).
internal static class Program
{
    private static int _pass, _fail;

    private const uint CharId = 990701;
    private const string CharName = "Roea";
    private static readonly string[] UnityColumns = { "members_current", "points_current", "members_prev", "points_prev" };

    private static void Check(string name, object expected, object actual)
    {
        bool ok = Equals(expected?.ToString(), actual?.ToString());
        if (ok) _pass++; else _fail++;
        Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {name}" + (ok ? "" : $"  expected=[{expected}] actual=[{actual}]"));
    }

    private static ResultSet Sql(IDatabase db, string q, params BoundValue[] a) => db.Execute(q, a);

    private static string Q1(IDatabase db, string q)
    {
        var r = Sql(db, q, BoundValue.Of(CharId));
        return r != null && r.Next() ? r.Get<string>(0u) : "-";
    }

    // every table with a charid column, read from the schema at run time: chars' char_insert trigger fills char_equip, char_exp,
    // char_history, char_inventory, char_jobs, char_pet, char_points, char_profile, char_storage and char_unlocks and only
    // char_delete clears them, so a run aborted with one of them left behind would make the next run's INSERT INTO chars collide
    private static List<string> CharidTables(IDatabase db)
    {
        var tables = new List<string>();
        var r = Sql(db, "SELECT table_name AS t FROM information_schema.columns WHERE table_schema = DATABASE() AND column_name = 'charid' AND table_name <> 'chars'");
        while (r != null && r.Next()) tables.Add(r.Get<string>("t"));
        foreach (var t in new[] { "char_equip", "char_exp", "char_history", "char_inventory", "char_jobs", "char_pet", "char_points", "char_profile",
                                  "char_storage", "char_unlocks" })
            if (!tables.Contains(t)) tables.Add(t);
        return tables;
    }

    private static void Cleanup(IDatabase db)
    {
        foreach (var t in CharidTables(db))
            Sql(db, $"DELETE FROM `{t}` WHERE charid = ?", BoundValue.Of(CharId));
        Sql(db, "DELETE FROM chars WHERE charid = ?", BoundValue.Of(CharId));
        Sql(db, "DELETE FROM accounts WHERE id = ?", BoundValue.Of(CharId));
    }

    private static string FindDataDir()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var cand = Path.Combine(d.FullName, "data");
            if (File.Exists(Path.Combine(cand, "grades.yaml"))) return cand;
        }
        throw new DirectoryNotFoundException("data (grades.yaml) not found above " + AppContext.BaseDirectory);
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
        catch (Exception ex)
        {
            Console.WriteLine($"DB not reachable ({ex.GetType().Name}: {ex.Message})");
            return 3;
        }

        // unity_system is shared: put it back as it was
        var unity = new List<string[]>();
        var ur = Sql(db, "SELECT leader, members_current, points_current, members_prev, points_prev FROM unity_system");
        while (ur != null && ur.Next())
            unity.Add(new[] { ur.Get<string>("leader"), ur.Get<string>("members_current"), ur.Get<string>("points_current"), ur.Get<string>("members_prev"), ur.Get<string>("points_prev") });

        try
        {
            Cleanup(db);
            Run(db);
        }
        catch (Exception ex)
        {
            _fail++;
            Console.WriteLine($"FAIL exception: {ex}");
        }
        finally
        {
            Cleanup(db);
            foreach (var u in unity)
                Sql(db, "UPDATE unity_system SET members_current = ?, points_current = ?, members_prev = ?, points_prev = ? WHERE leader = ?",
                    BoundValue.Of(u[1]), BoundValue.Of(u[2]), BoundValue.Of(u[3]), BoundValue.Of(u[4]), BoundValue.Of(u[0]));
        }

        Console.WriteLine($"{_pass} passed, {_fail} failed");
        return _fail == 0 ? 0 : 1;
    }

    private static int Opcode(BasicPacket p) => p.Buffer[0] | (p.Buffer[1] & 1) << 8;

    private static ushort Active(byte[] log, int slot) => BitConverter.ToUInt16(log, 2 * slot);
    private static uint Progress(byte[] log, int slot) => BitConverter.ToUInt32(log, 64 + 4 * slot);
    private static bool Complete(byte[] log, int id) => (log[188 + id / 8] & 1 << id % 8) != 0;

    private static void Run(IDatabase db)
    {
        var dataDir = FindDataDir();
        var grades = Grades.Load(dataDir);
        var stats = new CharStats(GrowthTables.Load(db), new ItemData(db), new StatSettings());
        uint next29 = stats.Growth.GetExpNextLevel(29);

        // Wednesday 2026-10-14 10:00:30 JST: timed block 3 (08-12), record 4019
        long now = new DateTimeOffset(2026, 10, 14, 1, 0, 30, TimeSpan.Zero).ToUnixTimeSeconds();

        // the log: 4082 (daily) active with progress, First Step Forward, 4082 and the timed 4012 complete; offline
        // for twenty days
        var blob = new byte[700];
        BitConverter.GetBytes((ushort)4082).CopyTo(blob, 0);
        BitConverter.GetBytes(7u).CopyTo(blob, 64);
        blob[188 + 1 / 8] |= 1 << 1;
        blob[188 + 4082 / 8] |= 1 << 4082 % 8;
        blob[188 + 4012 / 8] |= 1 << 4012 % 8;
        Sql(db, "INSERT INTO accounts(id,login,password,content_ids) VALUES (?,?,?,?)",
            BoundValue.Of(CharId), BoundValue.Of("roe" + CharName), BoundValue.Of("x"), BoundValue.Of((byte)1));
        // a Hume past its first login (the NEW_ADVENTURER title: no charCreate) that has seen the RoV opening
        // (Rhapsodies of Vana'diel, a zone-in cutscene in the starting cities: Resonance current, the other logs as a
        // new char has them), standing at Port Windurst's mog house exit (a char at 0,0,0 is moved there by the zone's
        // onZoneIn)
        var titles = new byte[143];
        titles[206 >> 3] |= 1 << (206 & 7);
        var missions = new byte[15 * 70];
        for (int i = 0; i <= 3; i++) BitConverter.GetBytes((ushort)0xFFFF).CopyTo(missions, i * 70);
        BitConverter.GetBytes((ushort)101).CopyTo(missions, 6 * 70);
        BitConverter.GetBytes((ushort)1).CopyTo(missions, 13 * 70);
        missions[13 * 70 + 6] = 1;
        Sql(db, "INSERT INTO chars(charid,accid,charname,pos_zone,pos_prevzone,pos_x,pos_y,pos_z,nation,gmlevel,eminence,lastupdate,titles,missions) " +
                "VALUES (?,?,?,?,?,?,?,?,?,?,?,FROM_UNIXTIME(?),?,?)",
            BoundValue.Of(CharId), BoundValue.Of(CharId), BoundValue.Of(CharName), BoundValue.Of((ushort)240), BoundValue.Of((ushort)0),
            BoundValue.Of(198.0f), BoundValue.Of(-15.65f), BoundValue.Of(258.0f),
            BoundValue.Of((byte)2), BoundValue.Of((byte)0), BoundValue.Of(blob), BoundValue.Of((uint)(now - 20 * 86400)),
            BoundValue.Of(titles), BoundValue.Of(missions));
        Sql(db, "REPLACE INTO char_look(charid, race) VALUES (?, 1)", BoundValue.Of(CharId));
        Sql(db, "INSERT INTO accounts_sessions(accid,charid,server_addr,server_port) VALUES (?,?,?,?)",
            BoundValue.Of(CharId), BoundValue.Of(CharId), BoundValue.Of(0u), BoundValue.Of((ushort)0));
        Sql(db, "REPLACE INTO char_stats(charid, hp, mp, mjob, mlvl, sjob, slvl) VALUES (?, 300, 50, 1, 29, 0, 1)", BoundValue.Of(CharId));
        Sql(db, "REPLACE INTO char_jobs(charid, war) VALUES (?, 29)", BoundValue.Of(CharId));
        Sql(db, "REPLACE INTO char_exp(charid, war) VALUES (?, ?)", BoundValue.Of(CharId), BoundValue.Of((ushort)(next29 - 100)));
        Sql(db, "REPLACE INTO char_profile(charid, unity_leader) VALUES (?, 1)", BoundValue.Of(CharId));
        Sql(db, "REPLACE INTO char_points(charid, spark_of_eminence, current_accolades, prev_accolades) VALUES (?, 50, 6000, 0)", BoundValue.Of(CharId));

        var log = new List<string>();
        var zone = new ZoneHost(db, new CharLoader(db, grades, new AbilityTable(), stats), dataDir, true, log.Add);
        zone.UnixNow = () => now;
        using var scripts = new ScriptEngine(Path.GetDirectoryName(dataDir), log.Add, log.Add);
        zone.InitScripts(scripts);

        Console.WriteLine("parse (the C# records):");
        Check("no unknown trigger / flag", false, log.Exists(l => l.Contains("ROEUtils: Unknown")));

        Console.WriteLine("onCharLoad:");
        var s = new MapSession { CharId = CharId, AccountId = CharId };
        zone.OnLogin(s);
        var c = (CharData)s.Char;
        Check("loaded, offline twenty days", now - 20 * 86400, c.LastOnline);
        Check("daily: progress cleared, the record kept", "4082/0", $"{Active(c.EminenceLog, 0)}/{Progress(c.EminenceLog, 0)}");
        Check("daily: 4082's completion cleared, 1 kept", "False/True", $"{Complete(c.EminenceLog, 4082)}/{Complete(c.EminenceLog, 1)}");
        // retail: the daily reset clears the timed records' too (retailtap-20261113-192151 19:22:32)
        Check("daily: the timed 4012's completion cleared", false, Complete(c.EminenceLog, 4012));
        Check("timed: Wednesday 08-12 is 4019", 4019, Active(c.EminenceLog, 30));
        Check("the log saved", Convert.ToHexString(c.EminenceLog), Q1(db, "SELECT HEX(eminence) FROM chars WHERE charid = ?"));
        Check("weekly: accolades rolled, then the stale previous week zeroed", "0/0",
              Q1(db, "SELECT CONCAT(current_accolades, '/', prev_accolades) FROM char_points WHERE charid = ?"));
        Check("weekly: 6000 accolades grant Pieuje's trust (953)", "953", Q1(db, "SELECT spellid FROM char_spells WHERE charid = ?"));
        Check("the trust known", true, (c.SpellList[953 / 8] & 1 << 953 % 8) != 0);

        void Send(ushort opcode, int size, Action<byte[]> fill = null)
        {
            var buf = new byte[size];
            buf[0] = (byte)opcode; buf[1] = (byte)(buf.Length / 4 << 1 | opcode >> 8);
            fill?.Invoke(buf);
            zone.Dispatch(s, opcode, new BasicPacket(buf));
            zone.AfterParse(s);
        }
        List<BasicPacket> Of(int opcode) => new List<BasicPacket>(s.PacketList).FindAll(p => Opcode(p) == opcode);
        // 0x029 messages as msg:param:value
        List<string> Msgs() => Of(0x029).ConvertAll(p => $"{BitConverter.ToUInt16(p.Buffer, 24)}:{BitConverter.ToUInt32(p.Buffer, 12)}:{BitConverter.ToUInt32(p.Buffer, 16)}");
        // 0x02D messages as msg:param:value (the record lines, as retail sends them)
        List<string> MsgsD() => Of(0x02D).ConvertAll(p => $"{BitConverter.ToUInt16(p.Buffer, 24)}:{BitConverter.ToUInt32(p.Buffer, 16)}:{BitConverter.ToUInt32(p.Buffer, 20)}");
        // 0x02D messages as msg:param
        List<string> Msgs2() => Of(0x02D).ConvertAll(p => $"{BitConverter.ToUInt16(p.Buffer, 24)}:{BitConverter.ToUInt32(p.Buffer, 16)}");
        void Clear() { s.PacketList.Clear(); log.Clear(); }
        void Roe(ushort opcode, int id) => Send(opcode, 8, buf => BitConverter.GetBytes((ushort)id).CopyTo(buf, 4));

        var reports = new List<string>();
        scripts.Lua.SetGlobal("roePlayer", l => { l.PushObject(c); return 1; });
        scripts.Lua.SetGlobal("report", l => { reports.Add(l.ToStringValue(1)); return 0; });
        string Lua(string code)
        {
            reports.Clear();
            scripts.Lua.DoString("local player = roePlayer()\n" + code, "=verify_roe");
            return string.Join("|", reports);
        }
        string M(string name) => Lua($"report(xi.msg.basic.{name})");

        Send(0x00A, 92, buf => BitConverter.GetBytes(CharId).CopyTo(buf, 12));
        Clear();
        Send(0x00C, 12);
        var ok = new List<BasicPacket>(s.PacketList);
        static bool IsTimedMsg(BasicPacket p) => Opcode(p) == 0x029 && BitConverter.ToUInt16(p.Buffer, 24) == 705;
        int unityAt = ok.FindIndex(p => Opcode(p) == 0x110), timed = ok.FindIndex(IsTimedMsg),
            active = ok.FindIndex(p => Opcode(p) == 0x111), logPages = ok.FindLastIndex(p => Opcode(p) == 0x056);
        // retail: the log pages, the 705, the 0x110, the 0x111 (retailtap-20261113-045236 04:53:18)
        bool inOrder = logPages >= 0 && logPages < timed && timed < unityAt && unityAt < active;
        Check("game OK: ROE_TIMED (705) for 4019 after the log pages, before the UNITY and the active log", "4019/True",
              timed < 0 ? "none" : $"{BitConverter.ToUInt32(ok[timed].Buffer, 12)}/{inOrder}");
        Clear();
        Send(0x00C, 12);
        Check("game OK again: no timed message", false, Msgs().Exists(m => m.StartsWith("705:")));

        Console.WriteLine("0x10C ROE_START:");
        Clear();
        Roe(0x10C, 1200);
        Check("1200 taken into slot 1", 1200, Active(c.EminenceLog, 1));
        Check("ROE_START (704)", true, Msgs().Contains("704:1200:0"));
        // retail: a take sends the 0x111 alone (102 takes in the captures, retailtap-20261112-200752 20:09:55), the
        // 0x110 only when a completion's sparks change (the C++ sends it at every take)
        Check("ACTIVE_LOG sent, no UNITY", "1/0", $"{Of(0x111).Count}/{Of(0x110).Count}");
        Check("retro: the level check fails at 29, nothing completes", false, Complete(c.EminenceLog, 1200));
        Check("saved", Convert.ToHexString(c.EminenceLog), Q1(db, "SELECT HEX(eminence) FROM chars WHERE charid = ?"));
        Clear();
        Roe(0x10C, 1200);
        Check("taken twice: ROE_UNABLE (742)", "742:1200:0", string.Join(",", Msgs()));
        Clear();
        Roe(0x10C, 4096);
        Check("4096: refused", true, log.Exists(l => l.Contains("ObjectiveId out of range")));
        Clear();
        Roe(0x10C, 4022);
        Check("not implemented: told, and ROE_UNABLE", "True/742:4022:0",
              $"{Of(0x017).Exists(p => System.Text.Encoding.ASCII.GetString(p.Buffer).Contains("The record #4022 is not implemented at this time."))}/{string.Join(",", Msgs())}");
        Clear();
        Roe(0x10C, 1);
        Check("a completed record that is not repeatable: refused", true, log.Exists(l => l.Contains("Cannot start a completed record")));
        Clear();
        // a timed record (4019, this block's, in slot 30): the guard refuses it (the C++'s ParseTimedSchedule cleared the
        // timed flags, so 0x10C took it into a normal slot too)
        Roe(0x10C, 4019);
        int timedInNormal = 0;
        for (int i = 0; i < 30; i++) if (Active(c.EminenceLog, i) == 4019) timedInNormal++;
        Check("the timed record (4019, slot 30): refused, no normal slot takes it", "True/0/4019",
              $"{log.Exists(l => l.Contains("Cannot start a timed record"))}/{timedInNormal}/{Active(c.EminenceLog, 30)}");

        Console.WriteLine("bindings:");
        Roe(0x10C, 2);
        Check("2 taken", 2, Active(c.EminenceLog, 2));
        Check("hasEminenceRecord / getEminenceProgress / nil off the log", "true|0|nil",
              Lua("report(tostring(player:hasEminenceRecord(2))) report(tostring(player:getEminenceProgress(2))) report(tostring(player:getEminenceProgress(3)))"));
        Clear();
        Check("setEminenceProgress returns true", "true", Lua("report(tostring(player:setEminenceProgress(2, 1, 1)))"));
        Check("ROE_RECORD (697) and ROE_PROGRESS (698), as 0x02D", "697:2:0,698:1:1/", string.Join(",", MsgsD()) + "/" + string.Join(",", Msgs()));
        Check("setEminenceProgress off the log: false", "false", Lua("report(tostring(player:setEminenceProgress(3, 1, 1)))"));
        Check("getUnityLeader / getUnityRank / getJobLevel / getMainJob", "1|true|29|1",
              Lua("report(player:getUnityLeader()) local r = player:getUnityRank() report(tostring(r >= 1 and r <= 11)) report(player:getJobLevel(xi.job.WAR)) report(player:getMainJob())"));
        Check("getCurrency", "50", Lua("report(player:getCurrency('spark_of_eminence'))"));
        log.Clear();
        Check("getCurrency charid: 0, logged", "0/True", Lua("report(player:getCurrency('charid'))") + "/" + log.Exists(l => l.Contains("charutils::GetPoints: Invalid type charid for Roea")));

        Console.WriteLine("0x10E ROE_CLAIM -> completeRecord -> addExp level up -> ACHIEVE_LEVEL:");
        Clear();
        Roe(0x10E, 2);
        Check("ROE_COMPLETE for 2", true, MsgsD().Contains($"{M("ROE_COMPLETE")}:2:0"));
        Check("first time: triple sparks, for 2 and for 1200", "650", Q1(db, "SELECT spark_of_eminence FROM char_points WHERE charid = ?"));
        // retail: a level a record's exp reaches has no "attains level" line (LEVEL_UP), the HP restored all the same
        Check("EXPERIENCE_GAINED 500 (0x02D), no LEVEL_UP line", true, Msgs2().Contains("8:500") && !Msgs2().Exists(m => m.StartsWith("9:")));
        Check("level 30: char_jobs / char_stats / char_exp", $"30/30/{500 - 100 + 500}",
              Q1(db, "SELECT CONCAT(j.war, '/', s.mlvl, '/', e.war) FROM char_jobs j JOIN char_stats s USING (charid) JOIN char_exp e USING (charid) WHERE charid = ?"));
        Check("the char at 30, HP full", $"30/30/True", $"{c.MLvl}/{c.JobLevels[1]}/{c.Hp == c.MaxHp}");
        Check("level-up packets: JOB_INFO, CLISTATUS", true, Of(0x01B).Count > 0 && Of(0x061).Count > 0);
        Check("2 completed and off the log", "True/False", $"{Complete(c.EminenceLog, 2)}/{Lua("report(tostring(player:hasEminenceRecord(2)))") == "true"}");
        Check("ACHIEVE_LEVEL ran 1200's check: ROE_COMPLETE for 1200", true, MsgsD().Contains($"{M("ROE_COMPLETE")}:1200:0"));
        Check("1200's item reward", "12", Lua("report(xi.item.COPY_OF_DEATH_FOR_DIMWITS)") is var dimwits &&
              c.Items.Find(i => i.ItemId.ToString() == dimwits) is Item given ? given.Quantity.ToString() : "none");
        Check("CURRENCIES_1 after the claim", 1, Of(0x113).Count);
        int completedShown = 0;
        for (int i = 0; i < 4096; i++)
            if (Complete(c.EminenceLog, i) && (zone.RoeRecordForTest(i)?.Flags & XI.Quests.RoeFlags.Hidden) is null or XI.Quests.RoeFlags.None)
                completedShown++;
        Check("getNumEminenceCompleted", completedShown.ToString(), Lua("report(player:getNumEminenceCompleted())"));

        Console.WriteLine("0x10D ROE_REMOVE:");
        Roe(0x10C, 3);
        Roe(0x10C, 4);
        Lua("player:setEminenceProgress(4, 5)");
        string Slots() { var l = new List<string>(); for (int i = 0; i < 30 && Active(c.EminenceLog, i) != 0; i++) l.Add($"{Active(c.EminenceLog, i)}:{Progress(c.EminenceLog, i)}"); return string.Join(",", l); }
        string before = Slots();
        Clear();
        Roe(0x10D, 3);
        Check("3 removed, 4 moved up with its progress", before.Replace("3:0,", ""), Slots());
        // retail: the 0x111 alone (12 cancels in the captures, retailtap-20261114-105645 11:14:18)
        Check("ACTIVE_LOG sent, no UNITY", "1/0", $"{Of(0x111).Count}/{Of(0x110).Count}");
        Check("the activemap", "false", Lua("report(tostring(player:hasEminenceRecord(3)))"));

        Console.WriteLine("triggerRoeEvent / onRecordTrigger:");
        string roeSeen = null;
        zone.AddRoeRecordForTest(new XI.Quests.RoeRecord(3999)
        {
            Trigger = 18, // TRIGGER_NPC
            TestCheck = (player, p) =>
            {
                roeSeen = $"{p.Text("tag")}:{p.Number("count")}:{p.Progress}";
                return false;
            },
        });
        Roe(0x10C, 3999);
        Lua("player:triggerRoeEvent(xi.roeTrigger.TRIGGER_NPC, { tag = 'x', count = 3 })");
        Check("the record's check sees the datagrams and its progress", "x:3:0", roeSeen ?? "nil");
        roeSeen = null;
        Lua("player:triggerRoeEvent(xi.roeTrigger.HEAL_ALLY, { tag = 'y', count = 1 })");
        Check("another trigger: not called", "nil", roeSeen ?? "nil");

        Console.WriteLine("currencies:");
        Clear();
        double points0 = double.Parse(Q1(db, "SELECT points_current FROM unity_system WHERE leader = 1 AND ? > 0"));
        Lua("player:addCurrency('unity_accolades', 1500)");
        Check("unity accolades: the total, the week", "1500/1500", Q1(db, "SELECT CONCAT(unity_accolades, '/', current_accolades) FROM char_points WHERE charid = ?"));
        Check("unity_system points for leader 1", "1.5",
              (double.Parse(Q1(db, "SELECT points_current FROM unity_system WHERE leader = 1 AND ? > 0")) - points0).ToString(System.Globalization.CultureInfo.InvariantCulture));
        Check("MAGIC_DATA and CLISTATUS sent", "1/1", $"{Of(0x0AA).Count}/{Of(0x061).Count}");
        Lua("player:addCurrency('spark_of_eminence', -1000)");
        Check("clamped at 0", "0", Q1(db, "SELECT spark_of_eminence FROM char_points WHERE charid = ?"));
        Lua("player:addCurrency('spark_of_eminence', 500, 300)");
        Check("clamped at the max", "300", Q1(db, "SELECT spark_of_eminence FROM char_points WHERE charid = ?"));
        // a GM's calls come in a chat packet, whose end sends the sparks' 0x110 (FlushActionEnd), once
        zone.AfterParse(s);
        Check("the sparks' UNITY at the chat packet's end, once", 1, Of(0x110).Count);

        Console.WriteLine("0x116 UNITY_MENU / 0x117 UNITY_QUEST:");
        void Unity(ushort opcode, uint kind) => Send(opcode, 8, buf => BitConverter.GetBytes(kind).CopyTo(buf, 4));
        Clear();
        Unity(0x116, 0);
        var unity = new List<BasicPacket>(s.PacketList);
        Check("UNITY, then 64 MISCDATA unity pages", "110/64/64", $"{Opcode(unity[0]):X3}/{Of(0x063).Count}/{unity.Count - 1}");
        Check("UNITY's sparks: the clamped 300", 300u, BitConverter.ToUInt32(unity[0].Buffer, 4) & 0xFFFFFF);
        // page 2 is the previous week's points, page 34 the current week's (type 7, result set, data type 2)
        Check("the pages: previous then current week's points", "7:0:2/7:1:2", $"{BitConverter.ToUInt16(unity[3].Buffer, 4)}:{unity[3].Buffer[8]}:{unity[3].Buffer[9]}/" +
              $"{BitConverter.ToUInt16(unity[35].Buffer, 4)}:{unity[35].Buffer[8]}:{unity[35].Buffer[9]}");
        Check("leader 1's current points", (uint)double.Parse(Q1(db, "SELECT points_current FROM unity_system WHERE leader = 1 AND ? > 0")),
              BitConverter.ToUInt32(unity[35].Buffer, 20));
        Clear();
        Unity(0x116, 1);
        Check("Kind 1: the same", 65, s.PacketList.Count);
        Clear();
        Unity(0x116, 2);
        Check("Kind 2 refused", "True/0", $"{log.Exists(l => l.Contains("Kind out of range: 2 not in [0, 1]"))}/{s.PacketList.Count}");
        Clear();
        Unity(0x117, 0);
        Check("0x117: the same", "110/65", $"{Opcode(s.PacketList.First.Value):X3}/{s.PacketList.Count}");
        Clear();
        Unity(0x117, 1);
        Check("0x117 Kind 1 refused", "True/0", $"{log.Exists(l => l.Contains("Kind not 0x0"))}/{s.PacketList.Count}");

        Console.WriteLine("addRegimeExp (ours: a training regime's pay):");
        {
            // retail: the regime's exp line is a 0x029 msg 8, and a level it reaches has no LEVEL_UP line (35 of 35 pays)
            int lvl = c.JobLevels[1];
            c.Hp = 1;
            Clear();
            Lua("player:addRegimeExp(20000)");
            Check("the exp line a 0x029 (8, 20000); no 0x02D exp or LEVEL_UP line; one level up, HP full", $"True/False/{lvl + 1}/True",
                  $"{Msgs().Contains("8:20000:0")}/{Msgs2().Exists(m => m.StartsWith("8:") || m.StartsWith("9:"))}/{c.JobLevels[1]}/{c.Hp == c.MaxHp}");
            // the action's end (a packet's AfterParse, the tick): the level up's set, which later gains wait for
            zone.AfterParse(s);
        }

        Console.WriteLine("addExp limit mode / addCapacityPoints:");
        c.JobLevels[1] = 75; c.MLvl = 75; c.MeritMode = true; c.LimitPoints = 9900; c.MeritPoints = 0;
        Clear();
        Lua("player:addExp(200)");
        Check("LIMIT_POINTS_GAINED (371) and MERIT_POINT_GAINED (50)", true, Msgs2().Contains("371:200") && Msgs2().Contains("50:1"));
        Check("char_exp merits / limits", "1/100", Q1(db, "SELECT CONCAT(merits, '/', limits) FROM char_exp WHERE charid = ?"));
        Check("MERITS sent", true, Of(0x063).Count > 0);
        // retail: a gain that earns no merit point sends no status menus, at the action's end nor at an event's
        // release (retailtap-20261123-103119 10:46:45; -20261117-145152 14:55:40)
        Clear();
        Lua("player:addExp(200)");
        zone.AfterParse(s);
        Check("no merit point: LIMIT_POINTS_GAINED, saved, no status menus nor 0x063 at the action's end",
              "True/1/300/False/0",
              $"{Msgs2().Contains("371:200")}/" +
              $"{Q1(db, "SELECT CONCAT(merits, '/', limits) FROM char_exp WHERE charid = ?")}/{c.StatusMenusDue}/" +
              $"{Of(0x061).Count + Of(0x062).Count + Of(0x119).Count + Of(0x063).Count}");
        Lua("player:startEvent(992)");
        Clear();
        Lua("player:addExp(200)");
        Check("  mid-event: the line, nothing of the menus", "True/0",
              $"{Msgs2().Contains("371:200")}/{Of(0x061).Count + Of(0x063).Count}");
        Clear();
        Send(0x05B, 20, b => { BitConverter.GetBytes((ushort)992).CopyTo(b, 0x12); });
        Check("  then the release, no status menus", "052",
              string.Join(" ", new List<BasicPacket>(s.PacketList).FindAll(p => Opcode(p) is 0x052 or 0x061)
                  .ConvertAll(p => $"{Opcode(p):X3}")));
        Check("  the event ended", -1, c.CurrentEvent.EventId);
        // a record's EXP as limit points and its accolades: no 0x061 (retail: none of the 17 limit-mode completions
        // with a 741, retailtap-20261125-124956 13:33:30 three)
        zone.AddRoeRecordForTest(new XI.Quests.RoeRecord(3996)
        {
            Reward = new XI.Quests.RoeReward { Exp = 100, Accolades = 50 },
        });
        Roe(0x10C, 3996);
        Lua("player:setEminenceProgress(3996, 1)");
        Clear();
        Roe(0x10E, 3996);
        Check("  a record's limit points and accolades: both lines, no 0x061", "True/True/0",
              $"{Msgs2().Exists(m => m.StartsWith("371:"))}/{Msgs2().Exists(m => m.StartsWith("741:"))}/" +
              $"{Of(0x061).Count}");
        Clear();
        // no capacity points below 99 (user ruling 2026-11-30): at 75 nothing, then the job at 99
        Lua("player:addCapacityPoints(100)");
        Check("below 99: no capacity points, no CAPACITY_POINTS_GAINED", "False/-", $"{Msgs2().Exists(m => m.StartsWith("718:"))}/" +
              Q1(db, "SELECT capacity_points FROM char_job_points WHERE charid = ? AND jobid = 1 AND capacity_points > 0"));
        c.JobLevels[1] = 99; c.MLvl = 99;
        Clear();
        Lua("player:addCapacityPoints(100)");
        Check("at 99: CAPACITY_POINTS_GAINED (718)", true, Msgs2().Contains("718:100"));
        Check("char_job_points capacity", "100/0", Q1(db, "SELECT CONCAT(capacity_points, '/', job_points) FROM char_job_points WHERE charid = ? AND jobid = 1"));
        Clear();
        Lua("player:addCapacityPoints(30000)");
        Check("a job point: JOB_POINT_GAINED (719)", true, Msgs2().Contains("719:1"));
        Check("char_job_points: the remainder and the point", "100/1", Q1(db, "SELECT CONCAT(capacity_points, '/', job_points) FROM char_job_points WHERE charid = ? AND jobid = 1"));
        c.JobLevels[1] = 75; c.MLvl = 75;

        Console.WriteLine("a level-up in an event's finish: its 0x01B before the release, the rest of its set after");
        c.JobLevels[1] = 30; c.MLvl = 30; c.MeritMode = false;
        Lua("local z = xi.zones.Port_Windurst.Zone roeSavedFinish = z.onEventFinish " +
            "z.onEventFinish = function(player, csid, option) if csid == 990 then player:addExp(20000) end end");
        Lua("player:startEvent(990)");
        Clear();
        Send(0x05B, 20, b => { BitConverter.GetBytes((ushort)990).CopyTo(b, 0x12); });
        // retail (retailtap-20261129-132023 13:23:47): the exp lines, the 0x01B, the 0x052, then the status menus
        var finish = new List<BasicPacket>(s.PacketList).FindAll(p => Opcode(p) is 0x02D or 0x01B or 0x052 or 0x061)
            .ConvertAll(p => $"{Opcode(p):X3}");
        Check("levelled, the exp line, the 0x01B (once) before the 0x052, the set's 0x061 after", "True 01B 052 061",
              $"{c.MLvl > 30} {string.Join(" ", finish.FindAll(o => o != "02D"))}");
        Check("the exp line came first", "02D", finish.Count > 0 ? finish[0] : "none");
        // 15:09:28: 0x052, 0x0DF, the 0x063 type 9 ... 0x0AC, one 0x037 (shown), nothing of it before the 0x052
        var order = new List<BasicPacket>(s.PacketList).FindAll(p => Opcode(p) is 0x052 or 0x0DF or 0x037 or 0x0AC ||
                                                                       Opcode(p) == 0x063 && p.Buffer[4] == 9)
            .ConvertAll(p => Opcode(p) == 0x037 ? $"037:{p.Buffer[48]}" : $"{Opcode(p):X3}");
        Check("the 0x0DF after the 0x052, before the set; the set's 0x037 the only one", "052 0DF 063 0AC 037:0",
              string.Join(" ", order));
        var jobInfo = Of(0x01B);
        Check("the 0x01B: the new level", $"{c.JobLevels[1]}",
              jobInfo.Count == 1 ? $"{jobInfo[0].Buffer[72 + 1]}" : "none");
        Lua("xi.zones.Port_Windurst.Zone.onEventFinish = roeSavedFinish");
        // an update's level-up (no capture): the same order, the 0x037 still in the event (4)
        c.JobLevels[1] = 30; c.MLvl = 30;
        Lua("local z = xi.zones.Port_Windurst.Zone roeSavedUpdate = z.onEventUpdate " +
            "z.onEventUpdate = function(player, csid, option) if csid == 991 then player:addExp(20000) end end");
        Lua("player:startEvent(991)");
        Clear();
        Send(0x05B, 20, b => { b[0x0E] = 1; BitConverter.GetBytes((ushort)991).CopyTo(b, 0x12); });
        order = new List<BasicPacket>(s.PacketList).FindAll(p => Opcode(p) is 0x052 or 0x0DF or 0x037 or 0x0AC ||
                                                                   Opcode(p) == 0x063 && p.Buffer[4] == 9)
            .ConvertAll(p => Opcode(p) == 0x037 ? $"037:{p.Buffer[48]}" : $"{Opcode(p):X3}");
        Check("an update's level-up: the 0x0DF before the set, one 0x037 (in the event)", "True 052 0DF 063 0AC 037:4",
              $"{c.MLvl > 30} {string.Join(" ", order)}");
        Send(0x05B, 20, b => { BitConverter.GetBytes((ushort)991).CopyTo(b, 0x12); });
        Check("the event ended", -1, c.CurrentEvent.EventId);
        Lua("xi.zones.Port_Windurst.Zone.onEventUpdate = roeSavedUpdate");
        c.JobLevels[1] = 75; c.MLvl = 75; c.MeritMode = true;

        Console.WriteLine("hourly cycles:");
        zone.Tick(); // the first tick only schedules the next JST hour
        Check("10:00 JST: no cycle yet", 4019, Active(c.EminenceLog, 30));
        Clear();
        now = new DateTimeOffset(2026, 10, 14, 3, 0, 5, TimeSpan.Zero).ToUnixTimeSeconds(); // 12:00 JST
        zone.Tick();
        Check("12:00 JST: the timed record is 4008", 4008, Active(c.EminenceLog, 30));
        Check("  the last block's 4019 no longer active, 4008 active", "False/True", $"{c.EminenceActive[4019]}/{c.EminenceActive[4008]}");
        Check("ROE_TIMED (705) for it", true, Msgs().Contains("705:4008:0"));
        // retail: the 705, then the 0x111, no 0x112 (4008 not complete; retailtap-20261116-204829 21:00:00)
        var tickPackets = new List<BasicPacket>(s.PacketList);
        int timedAt = tickPackets.FindIndex(IsTimedMsg), activeAt = tickPackets.FindIndex(p => Opcode(p) == 0x111);
        Check("  then the ACTIVE_LOG, no LOG", "True/0", $"{timedAt >= 0 && timedAt < activeAt}/{Of(0x112).Count}");
        Check("  saved", Convert.ToHexString(c.EminenceLog),
              Q1(db, "SELECT HEX(eminence) FROM chars WHERE charid = ?"));
        // a timed record complete at its change (not in retail, whose daily reset clears them): its bit cleared, the
        // logs sent after the 0x111
        c.EminenceLog[188 + 4021 / 8] |= 1 << 4021 % 8;
        Clear();
        now = new DateTimeOffset(2026, 10, 14, 7, 0, 5, TimeSpan.Zero).ToUnixTimeSeconds(); // 16:00 JST
        zone.Tick();
        tickPackets = new List<BasicPacket>(s.PacketList);
        timedAt = tickPackets.FindIndex(IsTimedMsg);
        activeAt = tickPackets.FindIndex(p => Opcode(p) == 0x111);
        int logAt = tickPackets.FindIndex(p => Opcode(p) == 0x112);
        Check("16:00 JST, 4021 complete: 4021, its bit cleared, 705, ACTIVE_LOG, then 4 LOGs", "4021/False/True/4",
              $"{Active(c.EminenceLog, 30)}/{Complete(c.EminenceLog, 4021)}/" +
              $"{timedAt >= 0 && timedAt < activeAt && activeAt < logAt}/{Of(0x112).Count}");
        Check("  saved", Convert.ToHexString(c.EminenceLog),
              Q1(db, "SELECT HEX(eminence) FROM chars WHERE charid = ?"));
        c.EminenceLog[188 + 4013 / 8] |= 1 << 4013 % 8;
        Check("members counted", Q1(db, "SELECT COUNT(*) FROM char_profile WHERE unity_leader = 1 AND ? > 0"),
              Q1(db, "SELECT members_current FROM unity_system WHERE leader = 1 AND ? > 0"));
        string pointsBefore = Q1(db, "SELECT points_current FROM unity_system WHERE leader = 1 AND ? > 0");
        Lua("player:setEminenceProgress(4082, 9)");
        now = new DateTimeOffset(2026, 10, 18, 15, 0, 5, TimeSpan.Zero).ToUnixTimeSeconds(); // Monday 00:00 JST
        zone.Tick();
        Check("Monday: the week rolled", $"{pointsBefore}/0", Q1(db, "SELECT CONCAT(points_prev, '/', points_current) FROM unity_system WHERE leader = 1 AND ? > 0"));
        // the week's: the 1500 added, the 50 of the limit-mode record (3996)
        Check("Monday: accolades rolled", "1550/0",
              Q1(db, "SELECT CONCAT(prev_accolades, '/', current_accolades) FROM char_points WHERE charid = ?"));
        Check("Monday: under 5000 both weeks, the trust removed", "-", Q1(db, "SELECT spellid FROM char_spells WHERE charid = ?"));
        Check("midnight: the daily progress cleared", 0u, Progress(c.EminenceLog, 0));
        Check("midnight: the timed 4013's completion cleared (retail)", false, Complete(c.EminenceLog, 4013));
        Check("Monday 00-04: the timed record is 4015", 4015, Active(c.EminenceLog, 30));

        Console.WriteLine("accolades: the unity rank's bonus");
        // leader 1 ranks 3rd: 1.1 * 300 is 330
        Sql(db, "UPDATE unity_system SET members_prev = 0, points_prev = 0");
        foreach (var (leader, prev) in new[] { (2, 90), (3, 80), (1, 70) })
            Sql(db, "UPDATE unity_system SET members_prev = 1, points_prev = ? WHERE leader = ?",
                BoundValue.Of(prev), BoundValue.Of(leader));
        zone.AddRoeRecordForTest(new XI.Quests.RoeRecord(3998)
        {
            Reward = new XI.Quests.RoeReward { Accolades = 300 },
        });
        Roe(0x10C, 3998);
        Lua("player:setEminenceProgress(3998, 1)");
        Clear();
        Roe(0x10E, 3998);
        Check("rank 3: 5% a rank", true, MsgsD().Exists(m => m.StartsWith($"{M("ROE_RECEIVED_ACCOLADES")}:330:")));

        // the monthly (M) records (C# only, user ruling 2026-11-30): reset at 00:00 JST on main.ROE_MONTHLY_RESET_DAY (the
        // 1st), and under main.ROE_MONTHLY_ROTATION a record listed in RoeRecords.MonthlyRotation is only offered in its
        // months. 3779 (Gobbie Mystery Box) is group B (Feb/May/Aug/Nov); 3997 is monthly and in no rotation.
        Console.WriteLine("monthly:");
        zone.AddRoeRecordForTest(new XI.Quests.RoeRecord(3997) { Goal = 5, Flags = XI.Quests.RoeFlags.Monthly });
        Clear();
        Roe(0x10C, 3779);
        Check("October: 3779 (group B) out of rotation, ROE_UNABLE (742)", "False/742:3779:0",
              $"{Lua("report(tostring(player:hasEminenceRecord(3779)))") == "true"}/{string.Join(",", Msgs())}");
        Roe(0x10C, 3997);
        Lua("player:setEminenceProgress(3997, 2)");
        Check("3997 (no rotation) taken in October, progress 2", "2", Lua("report(player:getEminenceProgress(3997))"));
        now = new DateTimeOffset(2026, 10, 20, 15, 0, 5, TimeSpan.Zero).ToUnixTimeSeconds(); // Wednesday 21st 00:00 JST
        zone.Tick();
        Check("a midnight that is not the 1st: monthly progress kept", "2", Lua("report(player:getEminenceProgress(3997))"));
        now = new DateTimeOffset(2026, 10, 31, 15, 0, 5, TimeSpan.Zero).ToUnixTimeSeconds(); // November 1st 00:00 JST
        zone.Tick();
        Check("November 1st: monthly progress cleared, the record kept", "true/0",
              Lua("report(tostring(player:hasEminenceRecord(3997))) report(player:getEminenceProgress(3997))").Replace("|", "/"));
        Clear();
        Roe(0x10C, 3779);
        Check("November: 3779 in rotation, taken (ROE_START 704)", "true/True",
              $"{Lua("report(tostring(player:hasEminenceRecord(3779)))")}/{Msgs().Contains("704:3779:0")}");

        // 3779: only the special dial counts, spun with tally points or an SP Gobbie Key (user, from retail 2026-11-30),
        // and it counts once the spin's item is received (capture 20261130-141917: 697/698 come with the item)
        string Gobbie(string code) => Lua("local events = { INTRO = 1, DEFAULT = 2, KEY_TRADE = 3, HOLDING_ITEM = 4, FULL_INV = 5 }\n" +
                                          code + "\nreport(player:getEminenceProgress(3779))");
        Lua("player:setCurrency('daily_tally', 500) player:setCharVar('gobbieBoxUsed', 0) player:setCharVar('gobbieBoxHoldingItem', 0) " +
            "player:setCharVar('gobbieBoxSpecialHeld', 0)");
        Check("3779: the Materials dial (1) spun and its item taken: no count", "0",
              Gobbie("xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 1 * 8 + 1, events) " +
                     "xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 1 * 8 + 5, events)"));
        Check("3779: the special dial (6) spun for 50 tally points: not yet, the item still held", "0",
              Gobbie("xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 6 * 8 + 1, events)"));
        Check("3779: ... its item received: counts", "1",
              Gobbie("xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 6 * 8 + 5, events)"));
        Check("3779: the special dial again the same day: already used, no count", "1",
              Gobbie("xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 6 * 8 + 1, events) " +
                     "xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 6 * 8 + 5, events)"));
        Check("3779: an Abjuration key (9217) spun and taken: no count", "1",
              Gobbie("player:setLocalVar('gobbieBoxKey', 9217) xi.gobbieMysteryBox.onEventUpdate(player, events.KEY_TRADE, 1, events) " +
                     "xi.gobbieMysteryBox.onEventUpdate(player, events.KEY_TRADE, 2, events)"));
        Check("3779: an SP Gobbie Key (8973) spun: not yet", "1",
              Gobbie("player:setLocalVar('gobbieBoxKey', 8973) xi.gobbieMysteryBox.onEventUpdate(player, events.KEY_TRADE, 1, events)"));
        Check("3779: ... its item taken later, at the box's held-item event: counts", "2",
              Gobbie("xi.gobbieMysteryBox.onEventFinish(player, events.HOLDING_ITEM, 0, events)"));
        Check("3779: a special spin's item replaced by a Fortune key's (9218) before it is taken: no count", "2",
              Gobbie("player:setCharVar('gobbieBoxUsed', 0) xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 6 * 8 + 1, events) " +
                     "player:setLocalVar('gobbieBoxKey', 9218) xi.gobbieMysteryBox.onEventUpdate(player, events.KEY_TRADE, 1, events) " +
                     "xi.gobbieMysteryBox.onEventUpdate(player, events.KEY_TRADE, 2, events)"));
        // retail gives the item on the type-2 update and ticks 3779 there: ITEM_OBTAINED, the daily-tally text, the
        // record's messages (697/698, a 0x02D as retail's), then the update (capture 20261130-141917 14:42:26; RD1 G1).
        // The char stands in Port Windurst, which has no box, so the call borrows Windurst Woods' text id and puts it back
        Lua("player:setCharVar('gobbieBoxHoldingItem', 0) player:setEminenceProgress(3779, 1)"); // under the goal of 3
        Clear();
        string gobbieTake = Gobbie("local pw = zones[xi.zone.PORT_WINDURST].text " +
                                   "pw.GOBBIE_DAILY_TALLY_USED = zones[xi.zone.WINDURST_WOODS].text.GOBBIE_DAILY_TALLY_USED " +
                                   "player:setCharVar('gobbieBoxUsed', 0) xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 6 * 8 + 1, events) " +
                                   "xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 6 * 8 + 2, events) pw.GOBBIE_DAILY_TALLY_USED = nil");
        var take = new List<BasicPacket>(s.PacketList);
        int tallyId = int.Parse(Lua("report(zones[xi.zone.WINDURST_WOODS].text.GOBBIE_DAILY_TALLY_USED)"));
        int tally = take.FindIndex(p => Opcode(p) == 0x02A && (BitConverter.ToUInt16(p.Buffer, 26) & 0x7FFF) == tallyId), roeMsg = take.FindIndex(p => Opcode(p) == 0x02D && BitConverter.ToUInt16(p.Buffer, 24) == 697),
            upd = take.FindLastIndex(p => Opcode(p) == 0x05C);
        Check("3779: the special dial taken on the type-2 update: counts; the tally text, then the record's messages, then the update",
              "2/True/True", $"{gobbieTake}/{tally >= 0 && tally < roeMsg}/{roeMsg >= 0 && roeMsg < upd}");
        Check("3779: ... the take (type 5) after it: nothing held, no second count", "2/0",
              Gobbie("xi.gobbieMysteryBox.onEventUpdate(player, events.DEFAULT, 6 * 8 + 5, events)") + "/" + Lua("report(player:getCharVar('gobbieBoxHoldingItem'))"));
        Lua("player:setEminenceProgress(3779, 3)");
        string deedsBefore = Q1(db, "SELECT deeds FROM char_points WHERE charid = ?");
        Roe(0x10E, 3779);
        Check("3779 claimed at its goal: complete", true, Complete(c.EminenceLog, 3779));
        Check("3779: 10 deeds", $"{deedsBefore}+10", $"{deedsBefore}+{int.Parse(Q1(db, "SELECT deeds FROM char_points WHERE charid = ?")) - int.Parse(deedsBefore)}");

        Clear();
        Roe(0x10C, 3779);
        Check("completed and not repeatable: refused until the reset", true, log.Exists(l => l.Contains("Cannot start a completed record")));

        // 3782: a race counts when its cutscene starts for a player in the grandstand (user, from retail 2026-11-30)
        Clear();
        Roe(0x10C, 3782);
        Check("November: 3782 taken", true, Msgs().Contains("704:3782:0"));
        const uint testRace = 4000000000;
        Sql(db, "DELETE FROM chocobo_race_results WHERE race_no = ? AND ? > 0", BoundValue.Of(testRace), BoundValue.Of(CharId));
        string Race(string pos) => Lua($"player:setPos({pos}) xi.chocoboRacing.runRace({testRace}) " +
                                       $"xi.chocoboRacing.broadcastRace({{ player }}, {testRace}) report(tostring(player:isInEvent()))");
        Check("3782: a race run with the char outside the grandstand: no cutscene", "false", Race("-325, 0, -486"));
        Check("3782: ... and no count", "true/False", $"{Lua("report(tostring(player:hasEminenceRecord(3782)))")}/{Complete(c.EminenceLog, 3782)}");
        deedsBefore = Q1(db, "SELECT deeds FROM char_points WHERE charid = ?");
        Clear();
        Check("3782: in the grandstand the race cutscene starts", "true", Race("-59, -14, -124"));
        Check("3782: counted at once: complete (goal 1, ROE_COMPLETE 690) and off the log", "True/True/false",
              $"{Complete(c.EminenceLog, 3782)}/{MsgsD().Contains("690:3782:0")}/{Lua("report(tostring(player:hasEminenceRecord(3782)))")}");
        // retail's order (capture 20261130-141917): 690, the first-time sparks (707, 3 x 100), the deeds (795), ..., the
        // Trust Primer (693, 6716)
        var roeMsgs = MsgsD().FindAll(m => m.StartsWith("690:") || m.StartsWith("707:") || m.StartsWith("795:") || m.StartsWith("693:"))
                            .ConvertAll(m => string.Join(":", m.Split(':')[0], m.Split(':')[1]));
        Check("3782: 690, 707 300 sparks, 795 10 deeds, 693 the Trust Primer, in that order", "690:3782,707:300,795:10,693:6716",
              string.Join(",", roeMsgs));
        Check("3782: 10 deeds", "10", (int.Parse(Q1(db, "SELECT deeds FROM char_points WHERE charid = ?")) - int.Parse(deedsBefore)).ToString());
        Sql(db, "DELETE FROM chocobo_race_results WHERE race_no = ? AND ? > 0", BoundValue.Of(testRace), BoundValue.Of(CharId));

        // onCharLoad across a reset: the log as saved in November (3779 and 3997 active, 3779 complete), back in December
        // (group C): 3779 out of rotation leaves the log, 3997 is cleared and kept, 3779's completion cleared, 1 kept
        int Slot(byte[] l, int id) { for (int i = 0; i < 30; i++) if (Active(l, i) == id) return i; return -1; }
        Check("claimed and not repeatable: 3779 left the log", -1, Slot(c.EminenceLog, 3779));
        long november = now;
        var saved = (byte[])c.EminenceLog.Clone();
        // and a second 3779 still under way in a free slot, as if taken again before the claim: rotation removes it
        int free = Slot(saved, 0);
        BitConverter.GetBytes((ushort)3779).CopyTo(saved, 2 * free);
        BitConverter.GetBytes(1u).CopyTo(saved, 64 + 4 * free);
        Sql(db, "UPDATE chars SET eminence = ?, lastupdate = FROM_UNIXTIME(?) WHERE charid = ?",
            BoundValue.Of(saved), BoundValue.Of((uint)november), BoundValue.Of(CharId));
        now = new DateTimeOffset(2026, 12, 2, 3, 0, 0, TimeSpan.Zero).ToUnixTimeSeconds(); // December 2nd 12:00 JST
        var s2 = new MapSession { CharId = CharId, AccountId = CharId };
        zone.OnLogin(s2);
        var c2 = (CharData)s2.Char;
        Check("December login: 3779 (group B, under way) off the log", -1, Slot(c2.EminenceLog, 3779));
        int s3997 = Slot(c2.EminenceLog, 3997);
        Check("December login: 3997 kept, progress 0", "True/0", $"{s3997 >= 0}/{(s3997 >= 0 ? Progress(c2.EminenceLog, s3997) : 99)}");
        Check("December login: 3779's completion cleared, First Step Forward kept", "False/True",
              $"{Complete(c2.EminenceLog, 3779)}/{Complete(c2.EminenceLog, 1)}");
        Check("December login: saved", Convert.ToHexString(c2.EminenceLog), Q1(db, "SELECT HEX(eminence) FROM chars WHERE charid = ?"));
    }
}
