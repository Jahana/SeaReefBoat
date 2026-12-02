// XI.Verify.Quests -- quest rework C5 K1: the Allied Sigil of scripts/globals/campaign.lua on C# (XI.QuestContent.
// Campaign.AlliedSigil). Its data against the Lua file's (the expected rows were read from campaign.lua's text at the
// Lua commit by a script, with the items resolved through scripts/enum/item.lua and the zones through
// zone.codegen.lua, not from the port), its constants against the enums, and each function over fakes: every arm,
// each part of each condition on its own, and the values no trace shows (the sigil's duration for each rank, the time
// stamp's fraction, the menu mask with the extravaganza on, an item that does not exist, a page past the table).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using XI.QuestContent.Campaign;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    // noteRewardItems as the Lua text has it: "<zone> <page>: <item>:<price>:<t|f>,..."
    static readonly string[] K1LuaNoteRows =
    {
        "80 0: 15754:980:f,5428:10:f,14584:1000:t,14587:1000:t,16172:3000:t,15841:5000:f,15842:5000:f,15843:5000:f," +
            "10116:2000:f,10153:2000:f",
        "80 1: 14581:10000:t,15005:7000:t,15749:7000:t,16141:7000:t,16312:7000:t",
        "80 2: 17853:20000:t,18074:20000:t,17958:20000:t,16146:40000:t,15009:40000:t",
        "80 3: 15755:50000:t,16315:50000:t",
        "80 4: 15844:30000:t,15966:30000:t,15967:30000:t,15934:30000:t,19041:30000:t,14588:75000:t,11356:10000:t," +
            "14671:15000:t",
        "80 5: 17684:100000:t,11636:50000:t",
        "87 0: 15754:980:f,5428:10:f,14585:1000:t,14587:1000:t,18727:3000:t,15841:5000:f,15842:5000:f,15843:5000:f," +
            "10116:2000:f,10153:2000:f",
        "87 1: 14582:10000:t,15006:7000:t,15750:7000:t,16142:7000:t,16313:7000:t",
        "87 2: 18494:20000:t,18854:20000:t,18946:20000:t,16147:40000:t,15010:40000:t",
        "87 3: 15756:50000:t,16316:50000:t",
        "87 4: 16291:30000:t,18734:30000:t,18735:30000:t,16292:30000:t,16258:30000:t,14589:75000:t,11357:10000:t," +
            "14671:15000:t",
        "87 5: 17685:100000:t,11545:50000:t",
        "94 0: 15754:980:f,5428:10:f,14586:1000:t,14587:1000:t,19150:3000:t,15841:5000:f,15842:5000:f,15843:5000:f," +
            "10116:2000:f,10153:2000:f",
        "94 1: 14583:10000:t,15007:7000:t,15751:7000:t,16143:7000:t,16314:7000:t",
        "94 2: 18756:20000:t,19100:20000:t,18728:20000:t,16148:40000:t,15011:40000:t,16149:40000:t,15012:40000:t",
        "94 3: 15757:50000:t,16317:50000:t,15758:50000:t,16318:50000:t",
        "94 4: 15935:30000:t,15936:30000:t,16293:30000:t,16294:30000:t,19042:30000:t,14590:75000:t,14591:75000:t," +
            "14671:15000:t",
        "94 5: 18618:100000:t,11588:50000:t",
    };

    // sigilNpcInfo as the Lua text has it: <zone>:<baseEvent>:<nation>, by zone
    const string K1LuaNpcInfo = "80:110:1,87:13:2,94:13:3";

    // a char that can wear an item when JobOk holds it and at its level when LevelOk does too
    sealed class K1Fake : QuestContextFake
    {
        public HashSet<int> JobOk { get; } = new HashSet<int>();
        public HashSet<int> LevelOk { get; } = new HashSet<int>();
        public override bool CanEquipItem(int item, bool checkLevel)
        {
            Record("Player", "CanEquipItem", item, checkLevel);
            return JobOk.Contains(item) && (!checkLevel || LevelOk.Contains(item));
        }
    }

    // one call of a ported global over a fake: the labels it reported, in order
    sealed class K1Call : ILuaGlobalCall
    {
        public K1Call(K1Fake q) { Fake = q; }
        public K1Fake Fake { get; }
        public IQuestContext Q => Fake;
        public double? Number(int position) => null;
        public int ArgCount => 4;
        public List<string> Labels { get; } = new List<string>();
        public void Reached(string label) => Labels.Add(label);
        // the Allied Sigil asks for no host facet
        public T Facet<T>() where T : class => throw new InvalidOperationException("K1Call has no host facet");
    }

    static K1Fake K1Char(ushort zone, params int[] keyItems)
    {
        var f = new K1Fake { Zone = zone, VanaTimeNow = 1000000 };
        foreach (int k in keyItems) f.KeyItems[k] = true;
        return f;
    }

    // a function's run: its calls, then its result and labels, or what it threw
    static string K1Run(Func<ILuaGlobalCall, object> fn, K1Fake f, int csid = 0, int option = 0)
    {
        f.Csid = csid;
        f.Option = option;
        var c = new K1Call(f);
        try
        {
            object r = fn(c);
            return string.Join(" ", f.Calls) + (r == null ? "" : $" -> {r}") + " | " + string.Join(",", c.Labels);
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}: {e.Message}";
        }
    }

    static string K1Rows()
    {
        var rows = new List<string>();
        foreach (var z in AlliedSigil.NoteRewardItems.OrderBy(z => z.Key))
            for (int p = 0; p < z.Value.Length; p++)
                rows.Add($"{z.Key} {p}: " + string.Join(",", z.Value[p].Select(n =>
                    $"{n.Item}:{n.Price}:{(n.Adjusted ? "t" : "f")}")));
        return string.Join("\n", rows);
    }

    static int K1Enum(string root, string file, string name)
    {
        var m = Regex.Match(File.ReadAllText(Path.Combine(root, "scripts", "enum", file)),
                            @"(?m)^\s*" + name + @"\s*=\s*(0x[0-9A-Fa-f]+|\d+)");
        if (!m.Success) return -1;
        string v = m.Groups[1].Value;
        return v.StartsWith("0x", StringComparison.Ordinal)
            ? Convert.ToInt32(v.Substring(2), 16)
            : int.Parse(v, CultureInfo.InvariantCulture);
    }

    internal static void RunC5K1()
    {
        Console.WriteLine("\n== c5 k1: the Allied Sigil on C# ==");
        K1Data();
        K1Ranks();
        K1Trigger();
        K1Update();
        K1FinishSigil();
        K1FinishItem();
    }

    static void K1Data()
    {
        Check("c5 k1: noteRewardItems, every zone, page and entry as the Lua text has it",
              string.Join("\n", K1LuaNoteRows), K1Rows());
        Check("c5 k1: sigilNpcInfo as the Lua text has it", K1LuaNpcInfo,
              string.Join(",", AlliedSigil.SigilNpcInfo.OrderBy(z => z.Key)
                                   .Select(z => $"{z.Key}:{z.Value.BaseEvent}:{z.Value.Nation}")));
        Check("c5 k1: every adjusted price times 1.5 is a whole number (delCurrency gets the same number)", "",
              string.Join(",", AlliedSigil.NoteRewardItems.Values.SelectMany(p => p).SelectMany(p => p)
                                   .Where(n => n.Adjusted && n.Price * 3 % 2 != 0).Select(n => n.Item)));
        string root = QuestsLuaRoot();
        Check("c5 k1: the repo root found", "True", (root != null).ToString());
        if (root == null) return;
        Check("c5 k1: xi.effect.SIGIL", K1Enum(root, "effect.codegen.lua", "SIGIL").ToString(),
              AlliedSigil.EffectSigil.ToString());
        Check("c5 k1: xi.effectFlag.INFLUENCE", K1Enum(root, "effect_flag.codegen.lua", "INFLUENCE").ToString(),
              AlliedSigil.EffectFlagInfluence.ToString());
        Check("c5 k1: utils.EVENT_CANCELLED_OPTION is bit.lshift(1, 30)", "True",
              File.ReadAllText(Path.Combine(root, "scripts", "utils", "utils.lua"))
                  .Contains("utils.EVENT_CANCELLED_OPTION = bit.lshift(1, 30)").ToString());
        Check("c5 k1: ... the port's", (1 << 30).ToString(), AlliedSigil.EventCancelledOption.ToString());
        Check("c5 k1: the medals, BRONZE_RIBBON_OF_SERVICE to MEDAL_OF_ALTANA",
              $"{K1Enum(root, "key_item.codegen.lua", "BRONZE_RIBBON_OF_SERVICE")}-" +
              $"{K1Enum(root, "key_item.codegen.lua", "MEDAL_OF_ALTANA")}",
              $"{QC.KeyItem.BronzeRibbonOfService}-{QC.KeyItem.MedalOfAltana}");
        // the sigil's own four functions (CO4 appends the Arbiter and Official after them; C5CO4 checks those)
        Check("c5 k1: the port's functions, by Lua name",
              "xi.campaign.getMedalRank,xi.campaign.sigilOnTrigger,xi.campaign.sigilOnEventUpdate," +
              "xi.campaign.sigilOnEventFinish",
              string.Join(",", new AlliedSigil().Functions.Take(4).Select(f => f.Path)));
        Check("c5 k1: their shapes", "Player,PlayerNpc,PlayerCsidOptionNpc,PlayerCsidOptionNpc",
              string.Join(",", new AlliedSigil().Functions.Take(4).Select(f => f.Shape)));
        Check("c5 k1: the port is listed, under its key and file", "campaign scripts/globals/campaign.lua",
              string.Join(",", QC.LuaGlobalPorts.All.OfType<AlliedSigil>()
                                   .Select(p => $"{p.CoverageKey} {p.LuaFile}")));
        string lua = File.ReadAllText(Path.Combine(root, "scripts", "globals", "campaign.lua"));
        Check("c5 k1: campaign.lua keeps its three enums", "True/True/True",
              $"{lua.Contains("xi.campaign.control =")}/{lua.Contains("xi.campaign.union =")}/" +
              $"{lua.Contains("xi.campaign.army =")}");
    }

    const int K1Bronze = QC.KeyItem.BronzeRibbonOfService, K1Brass = QC.KeyItem.BrassRibbonOfService,
        K1Altana = QC.KeyItem.MedalOfAltana;

    static void K1Ranks()
    {
        ushort b = QC.Zone.BastokMarketsS;
        Check("c5 k1: getMedalRank: none 0, Bronze 1, Bronze and Brass 2, all twenty 20", "0,1,2,20",
              string.Join(",", new[]
              {
                  AlliedSigil.GetMedalRank(K1Char(b)), AlliedSigil.GetMedalRank(K1Char(b, K1Bronze)),
                  AlliedSigil.GetMedalRank(K1Char(b, K1Bronze, K1Brass)),
                  AlliedSigil.GetMedalRank(K1Char(b, Enumerable.Range(K1Bronze, 20).ToArray())),
              }));
        Check("c5 k1: getMedalRank stops at the first missing: Altana alone 0, Bronze and Altana 1", "0,1",
              $"{AlliedSigil.GetMedalRank(K1Char(b, K1Altana))}," +
              $"{AlliedSigil.GetMedalRank(K1Char(b, K1Bronze, K1Altana))}");
        Check("c5 k1: getSigilRank takes the highest: none 0, Bronze 1, Brass 2, Altana 20, Bronze and Altana 20",
              "0,1,2,20,20",
              string.Join(",", new[]
              {
                  AlliedSigil.GetSigilRank(K1Char(b)), AlliedSigil.GetSigilRank(K1Char(b, K1Bronze)),
                  AlliedSigil.GetSigilRank(K1Char(b, K1Brass)), AlliedSigil.GetSigilRank(K1Char(b, K1Altana)),
                  AlliedSigil.GetSigilRank(K1Char(b, K1Bronze, K1Altana)),
              }));
        string Mask(int active, bool sigil)
        {
            var f = K1Char(b);
            f.ExtravaganzaActive = active;
            if (sigil) f.StatusEffects.Add(AlliedSigil.EffectSigil);
            return AlliedSigil.GetSigilMenuOptions(f).ToString();
        }
        Check("c5 k1: the menu mask: the extravaganza times 4, bit 1 without a sigil (0 to 3, off then on)",
              "2,0,6,4,10,8,14,12",
              string.Join(",", Enumerable.Range(0, 4).SelectMany(a => new[] { Mask(a, false), Mask(a, true) })));
        Check("c5 k1: the time stamp: VanadielTime() without a sigil", "1000000",
              AlliedSigil.GetSigilTimeStamp(K1Char(b)).ToString(CultureInfo.InvariantCulture));
        var on = K1Char(b);
        on.StatusEffects.Add(AlliedSigil.EffectSigil);
        on.EffectTimeRemaining[AlliedSigil.EffectSigil] = 11699600;
        Check("c5 k1: ... plus the milliseconds left over 1000, the fraction kept", "1011699.6",
              AlliedSigil.GetSigilTimeStamp(on).ToString(CultureInfo.InvariantCulture));
    }

    static void K1Trigger()
    {
        ushort b = QC.Zone.BastokMarketsS, s = QC.Zone.SouthernSanDoriaS, w = QC.Zone.WindurstWatersS;
        Check("c5 k1: sigilOnTrigger, no medal: baseEvent + 1 in each zone (Bastok, San d'Oria, Windurst)",
              "Player.StartEvent(14) | getMedalRank,trigger:no_medal;Player.StartEvent(111) | getMedalRank," +
              "trigger:no_medal;Player.StartEvent(14) | getMedalRank,trigger:no_medal",
              string.Join(";", new[] { b, s, w }.Select(z => K1Run(AlliedSigil.SigilOnTrigger, K1Char(z)))));
        Check("c5 k1: ... a later medal alone is no medal", "Player.StartEvent(14) | getMedalRank,trigger:no_medal",
              K1Run(AlliedSigil.SigilOnTrigger, K1Char(b, K1Altana)));
        var f = K1Char(s, K1Bronze, K1Altana);
        f.Allegiance = 1;
        f.CurrencyHeld[AlliedSigil.AlliedNotes] = 1234;
        f.ExtravaganzaActive = 1;
        Check("c5 k1: the menu: baseEvent, allegiance, notes, 0, the mask, the sigil rank, 0, the time stamp, 0",
              "Player.StartEvent(110,1,1234,0,6,20,0,1000000,0) | getMedalRank,trigger:menu",
              K1Run(AlliedSigil.SigilOnTrigger, f));
        var g = K1Char(w, K1Bronze);
        g.StatusEffects.Add(AlliedSigil.EffectSigil);
        g.EffectTimeRemaining[AlliedSigil.EffectSigil] = 2500;
        Check("c5 k1: ... with a sigil on: no bit 1, the stamp plus its 2.5 s",
              "Player.StartEvent(13,0,0,0,0,1,0,1000002.5,0) | getMedalRank,trigger:menu",
              K1Run(AlliedSigil.SigilOnTrigger, g));
        Check("c5 k1: getMedalRank, the global, returns the rank", " -> 2 | ",
              K1Run(c => AlliedSigil.GetMedalRank(c.Q), K1Char(b, K1Bronze, K1Brass)));
    }

    static void K1Update()
    {
        ushort b = QC.Zone.BastokMarketsS;
        const int gun = QC.Item.FourthDivisionGun;
        // option 1026: type 2, page 0, entry 4 (the Fourth Division Gun, level 60)
        K1Fake Gun(bool job, bool level, bool exists = true, int reqLvl = 60)
        {
            var f = K1Char(b, K1Bronze);
            if (job) f.JobOk.Add(gun);
            if (level) f.LevelOk.Add(gun);
            if (!exists) f.MissingItems.Add(gun);
            if (reqLvl > 0) f.ItemLevels[gun] = reqLvl;
            return f;
        }
        Check("c5 k1: update, the wrong job: 0",
              $"Player.CanEquipItem({gun},False) Player.UpdateEvent(0,0,0,0,0,0,0,0) | update:canEquip:0",
              K1Run(AlliedSigil.SigilOnEventUpdate, Gun(false, false), 13, 1026));
        Check("c5 k1: update, the job but not the level: 1",
              $"Player.CanEquipItem({gun},False) Player.CanEquipItem({gun},True) " +
              "Player.UpdateEvent(0,0,0,0,0,0,0,1) | " +
              "update:canEquip:1",
              K1Run(AlliedSigil.SigilOnEventUpdate, Gun(true, false), 13, 1026));
        Check("c5 k1: update, both: 2",
              $"Player.CanEquipItem({gun},False) Player.CanEquipItem({gun},True) " +
              "Player.UpdateEvent(0,0,0,0,0,0,0,2) | " +
              "update:canEquip:2",
              K1Run(AlliedSigil.SigilOnEventUpdate, Gun(true, true), 13, 1026));
        Check("c5 k1: update, an item that does not exist: 2, no canEquipItem (the 'item and' part alone)",
              "Player.UpdateEvent(0,0,0,0,0,0,0,2) | update:canEquip:2",
              K1Run(AlliedSigil.SigilOnEventUpdate, Gun(false, false, exists: false), 13, 1026));
        Check("c5 k1: update, level 0 (no equipment): 2, no canEquipItem (the 'reqLevel > 0' part alone)",
              "Player.UpdateEvent(0,0,0,0,0,0,0,2) | update:canEquip:2",
              K1Run(AlliedSigil.SigilOnEventUpdate, Gun(false, false, reqLvl: 0), 13, 1026));
        Check("c5 k1: update, csid 110 (San d'Oria's menu): nothing (the 'csid == 13' part alone)", " | update:none",
              K1Run(AlliedSigil.SigilOnEventUpdate, Gun(false, false), 110, 1026));
        Check("c5 k1: update, option type 1: nothing (the 'optionType == 2' part alone)", " | update:none",
              K1Run(AlliedSigil.SigilOnEventUpdate, Gun(false, false), 13, 1025));
        // the K1 review's N4: only that row (the Fourth Division Mantle) has a level, and no job may equip it, so only
        // it answers 0, and canEquipItem names it
        var mantle = K1Char(b);
        mantle.ItemLevels[QC.Item.FourthDivisionMantle] = 1;
        Check("c5 k1: update, page 5 entry 1 (the last of Bastok's table, the Fourth Division Mantle) is read",
              $"Player.CanEquipItem({QC.Item.FourthDivisionMantle},False) Player.UpdateEvent(0,0,0,0,0,0,0,0) | " +
              "update:canEquip:0",
              K1Run(AlliedSigil.SigilOnEventUpdate, mantle, 13, 2 | 5 << 4 | 1 << 8));
        Check("c5 k1: update, an entry past the page raises (the Lua indexes nil)",
              "threw InvalidOperationException: campaign: no note reward at page 5, entry 2 " +
              "(attempt to index a nil value)",
              K1Run(AlliedSigil.SigilOnEventUpdate, K1Char(b), 13, 2 | 5 << 4 | 2 << 8));
        Check("c5 k1: update, page 6 raises", "threw InvalidOperationException: campaign: no note reward at page 6, " +
              "entry 0 (attempt to index a nil value)",
              K1Run(AlliedSigil.SigilOnEventUpdate, K1Char(b), 13, 2 | 6 << 4));
    }

    static void K1FinishSigil()
    {
        ushort b = QC.Zone.BastokMarketsS;
        string Sigil(int option, params int[] medals) =>
            K1Run(AlliedSigil.SigilOnEventFinish, K1Char(b, medals), 13, option);
        Check("c5 k1: finish, the sigil with no option: 3 h 15 min with one medal, no notes",
              $"Player.DelStatusEffectsByFlag({0x01000000},True) Player.AddStatusEffectWithSubPower(268,0,11700," +
              $"subPower=35) Text.Special({b}:ALLIED_SIGIL) | getMedalRank,finish:sigil",
              Sigil(1, K1Bronze));
        Check("c5 k1: ... the duration for each rank: 10800 + 900 per medal (2, 20)", "12600,28800",
              string.Join(",", new[] { 2, 20 }.Select(n =>
                  Regex.Match(Sigil(1, Enumerable.Range(K1Bronze, n).ToArray()), @"268,0,(\d+),").Groups[1].Value)));
        string Cost(int option) =>
            Regex.Match(Sigil(option, K1Bronze), @"DelCurrency\(allied_notes,(\d+)\)") is { Success: true } m
                ? m.Groups[1].Value : "0";
        Check("c5 k1: each selection bit alone: bit 0 (option 2049) free, bits 1 to 4 (4097 ... 32769) 50 each",
              "0,50,50,50,50", string.Join(",", new[] { 2049, 4097, 8193, 16385, 32769 }.Select(Cost)));
        Check("c5 k1: all four: 200, the power the selections as shifted (30)",
              $"Player.DelStatusEffectsByFlag({0x01000000},True) Player.AddStatusEffectWithSubPower(268,30,11700," +
              $"subPower=35) Text.Special({b}:ALLIED_SIGIL) Player.DelCurrency(allied_notes,200) | getMedalRank," +
              "finish:sigil,finish:sigil:bonus",
              Sigil(61441, K1Bronze));
        Check("c5 k1: bit 5 (option 65537) is no option: free, power 32", "0 32",
              Cost(65537) + " " + Regex.Match(Sigil(65537, K1Bronze), @"268,(\d+),").Groups[1].Value);
        Check("c5 k1: finish, cancelled: nothing (the option part alone)", " | finish:none",
              Sigil(1 << 30, K1Bronze));
        Check("c5 k1: finish, the no-medal event 14: nothing (the csid part alone)", " | finish:none",
              K1Run(AlliedSigil.SigilOnEventFinish, K1Char(b, K1Bronze), 14, 1));
        Check("c5 k1: finish in San d'Oria: 110 is its menu, 13 is not", "finish:sigil/finish:none",
              Regex.Match(K1Run(AlliedSigil.SigilOnEventFinish, K1Char(QC.Zone.SouthernSanDoriaS, K1Bronze), 110, 1),
                          @"finish:\w+").Value + "/" +
              Regex.Match(K1Run(AlliedSigil.SigilOnEventFinish, K1Char(QC.Zone.SouthernSanDoriaS, K1Bronze), 13, 1),
                          @"finish:\w+").Value);
        Check("c5 k1: finish, option type 0 and 3: nothing", " | finish:other; | finish:other",
              Sigil(0, K1Bronze) + ";" + Sigil(3, K1Bronze));
    }

    static void K1FinishItem()
    {
        ushort b = QC.Zone.BastokMarketsS;
        const int gun = QC.Item.FourthDivisionGun, scroll = QC.Item.ScrollOfInstantRetrace;
        string Buy(int option, int allegiance, int notes, bool gives = true)
        {
            var f = K1Char(b, K1Bronze);
            f.Allegiance = allegiance;
            f.CurrencyHeld[AlliedSigil.AlliedNotes] = notes;
            f.GiveResult = gives;
            return K1Run(AlliedSigil.SigilOnEventFinish, f, 13, option);
        }
        Check("c5 k1: an adjusted item, own nation (2): its price",
              $"Player.GiveItem({gun}) Player.DelCurrency(allied_notes,3000) | finish:item:given",
              Buy(1026, 2, 3000));
        Check("c5 k1: ... another nation (1): 1.5 times (the allegiance part alone)",
              $"Player.GiveItem({gun}) Player.DelCurrency(allied_notes,4500) | finish:item:other_nation," +
              "finish:item:given",
              Buy(1026, 1, 4500));
        Check("c5 k1: ... no allegiance (0) is another nation", "finish:item:other_nation",
              Regex.Match(Buy(1026, 0, 9000), @"finish:item:other_nation").Value);
        Check("c5 k1: an item not adjusted, another nation: its price (the isAdjusted part alone)",
              $"Player.GiveItem({scroll}) Player.DelCurrency(allied_notes,10) | finish:item:given",
              Buy(258, 0, 10));
        Check("c5 k1: one note short: nothing, the price compared as a number (4499 < 4500)",
              " | finish:item:other_nation,finish:item:too_few", Buy(1026, 1, 4499));
        Check("c5 k1: a full inventory: npcUtil.giveItem only, the notes kept",
              $"Player.GiveItem({gun}) | finish:item:full", Buy(1026, 2, 3000, gives: false));
        Check("c5 k1: an entry past the page raises", "threw InvalidOperationException: campaign: no note reward at " +
              "page 0, entry 10 (attempt to index a nil value)", Buy(2 | 10 << 8, 2, 100000));
        Check("c5 k1: Windurst's nation is 3, San d'Oria's 1: their own price", "3000/3000",
              Regex.Match(K1Run(AlliedSigil.SigilOnEventFinish, K1Buyer(QC.Zone.WindurstWatersS, 3), 13, 1026),
                          @"allied_notes,(\d+)").Groups[1].Value + "/" +
              Regex.Match(K1Run(AlliedSigil.SigilOnEventFinish, K1Buyer(QC.Zone.SouthernSanDoriaS, 1), 110, 1026),
                          @"allied_notes,(\d+)").Groups[1].Value);
    }

    static K1Fake K1Buyer(ushort zone, int allegiance)
    {
        var f = K1Char(zone, K1Bronze);
        f.Allegiance = allegiance;
        f.CurrencyHeld[AlliedSigil.AlliedNotes] = 100000;
        return f;
    }
}
