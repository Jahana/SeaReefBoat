// XI.Verify.Quests -- quest rework C3 S7 (docs/superpowers/plans/2026-11-11-quest-rework-c3-lanes-2.md, section 4,
// SoA): Seekers of Adoulin 4-5-0 to 5-1-3 (twelve missions) on C#, one fake check per arm no packet shows, as the Lua
// files had them: each mission's key, LegacyPath and reward; each section check on the current mission; each reply on
// the reads it branches on (its kind printed); each update and finish on its option, on complete's answer and on the
// vars and key items it reads; Anagnorisis' findRewardItem on every set of necklaces; Balamor's Ruse's death handler on
// the killer flags, the roll's bound and each part of the party loop's condition; The Charlatan's rewardItems[option]
// on every side, with the exp at its end (the Lua's nil EXP_RATE raise fixed). Every handler is looked up null-safe
// (S5Npc, S5Find): a mutant that moves one prints a [FAIL], never a throw.
using System.Linq;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC3SoaS7()
    {
        System.Console.WriteLine("\n== c3 S7: SoA 4-5-0 to 5-1-3 on C# ==");
        RunC3S7Balamor();
        RunC3S7Anagnorisis();
        RunC3S7JustTheThing();
        RunC3S7Sugarcoated();
        RunC3S7ArcielasResolve();
        RunC3S7BalamorsRuse();
        RunC3S7Charlatan();
        RunC3S7RoyalBlessings();
        RunC3S7Arboreal();
        RunC3S7Missive();
        RunC3S7HeroesUnite();
        RunC3S7Portent();
    }

    static readonly ushort S7Rala = QC.Zone.RalaWaterways, S7RalaU = QC.Zone.RalaWaterwaysU;

    // the clean / key / LegacyPath / reward line of a mission (bayld/exp/key item/key items/title/next log/next
    // mission)
    static MissionScriptDefinition S7Header(string label, MissionScript m, string key, string path, string reward)
    {
        var d = m.Compile();
        var r = d.Reward;
        string kis = r.KeyItems == null ? "" : string.Join(";", r.KeyItems);
        Check($"c3 S7 {label}: clean, its key and LegacyPath, the reward " +
              "(bayld/exp/key item/key items/title/next log/next mission)",
              $"|{key}|{path}|{reward}",
              $"{string.Join(" | ", QuestScriptValidator.Validate(d))}|{m.Key}|{m.LegacyPath}|{r.Bayld}/{r.Exp}/" +
              $"{r.KeyItem}/{kis}/{r.Title}/{r.NextLog}/{r.NextMission}");
        return d;
    }

    // a one-section mission: the section holds while current, not with the SoA mission id - 1 or id + 1 current
    static void S7CurrentOnly(string label, MissionScriptDefinition d, int id)
    {
        Check($"c3 S7 {label}: the section holds while current only (not with SoA mission id - 1 or id + 1 current)",
              "True False False", $"{S1Match(d, 0, S2F(id))} {S1Match(d, 0, S2F(id, id - 1))} " +
                                  $"{S1Match(d, 0, S2F(id, id + 1))}");
    }

    // a finish run on each option, complete answering true then false ("<true>|<false>" per option, joined by "|")
    static string S7Finishes(QuestHandlerDecl fin, int id, params int[] options) =>
        fin == null ? "no handler" : string.Join("|", options.Select(o => S5Finish(fin, id, o)));

    static void RunC3S7Balamor()
    {
        int id = QC.Mission.Soa.BalamorTheDeathborneXol, next = QC.Mission.Soa.Anagnorisis;
        var d = S7Header("balamor", new QC.Missions.Soa.BalamorTheDeathborneXol(),
                         QC.MissionKey.Soa.BalamorTheDeathborneXol,
                         "scripts/missions/soa/4_5_0_Balamor_the_Deathborne_Xol", $"/////SoA/{next}");
        S7CurrentOnly("balamor", d, id);
        Check("c3 S7 balamor: Levil an event 40 (256, 0, 1, 975, 4063, 1999, 1999, 4)",
              "Event(40,256,0,1,975,4063,1999,1999,4)", S6Levil(d, S5F(id)));
        const string now = "ProgressEvent(1536,257,23,2964,0,87,203,1995,0)";
        const string later = "ProgressEvent(1543,257,645960362,4,0,67108863,93232308,3903,0)";
        Check("c3 S7 balamor: Ploh Trishbahk a progressEvent 1536 once the Timer var is at most the day (0, 7999, " +
              "8000 at day 8000), else 1543 (8001, 9000)",
              $"{now}|{now}|{now}|{later}|{later}",
              string.Join("|", new[] { 0, 7999, 8000, 8001, 9000 }.Select(t => S6Ploh(d, S5V(id, "Timer", t)))));
        Check("c3 S7 balamor: 1536's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S6East, 1536), id, 0, 1));
    }

    static void RunC3S7Anagnorisis()
    {
        int id = QC.Mission.Soa.Anagnorisis, next = QC.Mission.Soa.JustTheThing;
        int refuge = QC.Item.AdoulinsRefuge, resolve = QC.Item.YgnassResolve, grace = QC.Item.ArcielasGrace;
        var d = S7Header("anagnorisis", new QC.Missions.Soa.Anagnorisis(), QC.MissionKey.Soa.Anagnorisis,
                         "scripts/missions/soa/4_5_1_Anagnorisis", $"/////SoA/{next}");
        S7CurrentOnly("anagnorisis", d, id);
        Check("c3 S7 anagnorisis: Levil an event 40 (256, 0, 0, 0, 4063, 1999, 4480, 0)",
              "Event(40,256,0,0,0,4063,1999,4480,0)", S6Levil(d, S5F(id)));
        S5Fake Held(params int[] items)
        {
            var f = S5F(id);
            foreach (int i in items) f.Items.Add(i);
            return f;
        }
        const string has = "ProgressEvent(1545,257,23,2964,0,4063,1999,1999,0)";
        const string none = "ProgressEvent(1553,257,1,1,0,66584575,688478,4905,0)";
        Check("c3 S7 anagnorisis: Ploh Trishbahk's trigger a progressEvent 1553 holding no necklace, 1545 holding " +
              "any one (the Refuge, the Resolve, the Grace) or two",
              $"{none}|{has}|{has}|{has}|{has}",
              string.Join("|", new[] { Held(), Held(refuge), Held(resolve), Held(grace), Held(resolve, grace) }
                  .Select(f => S6Ploh(d, f))));
        var trade = S5Npc(d, S6East, QC.Npc.EasternAdoulin.PlohTrishbahk, QuestHandlerKind.OnTrade);
        string Trade(bool matches, params int[] items)
        {
            if (trade == null) return "no handler";
            var f = Held(items);
            f.TradeResult = matches;
            return S1Reply(trade, f) + "/" + string.Join(",", f.Matched);
        }
        string ev(int item) => $"ProgressEvent(1544,{item},23,2964,975,4063,1999,1999,4)";
        Check("c3 S7 anagnorisis: Ploh Trishbahk's trade asks tradeMatches for the first necklace held, in the " +
              "table's order (Refuge, Resolve, Grace; item 0 with none), one of it, and on a match plays a " +
              "progressEvent 1544 with that item first",
              $"{ev(0)}/{{0x1}}|{ev(refuge)}/{{{refuge}x1}}|{ev(resolve)}/{{{resolve}x1}}|" +
              $"{ev(grace)}/{{{grace}x1}}|{ev(resolve)}/{{{resolve}x1}}|{ev(refuge)}/{{{refuge}x1}}|" +
              $"{ev(refuge)}/{{{refuge}x1}}",
              string.Join("|", new[]
              {
                  Trade(true), Trade(true, refuge), Trade(true, resolve), Trade(true, grace),
                  Trade(true, grace, resolve), Trade(true, grace, refuge), Trade(true, refuge, resolve, grace),
              }));
        Check("c3 S7 anagnorisis: Ploh Trishbahk's trade with no match answers nothing (no necklace, the Refuge held)",
              $"null/{{0x1}}|null/{{{refuge}x1}}", $"{Trade(false)}|{Trade(false, refuge)}");
        Check("c3 S7 anagnorisis: 1544's finish completes and, complete true, takes the trade; complete false: " +
              "nothing after it (options 0 and 1); 1553's finish completes whatever complete answers",
              "Mission.Complete(),Trade.Complete()|Mission.Complete()|Mission.Complete(),Trade.Complete()|" +
              "Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S6East, 1544), id, 0, 1) + "|" +
              S7Finishes(S5Find(d, S1Fin, S6East, 1553), id, 0));
    }

    static void RunC3S7JustTheThing()
    {
        int id = QC.Mission.Soa.JustTheThing, next = QC.Mission.Soa.SugarcoatedSalvation;
        var d = S7Header("justthething", new QC.Missions.Soa.JustTheThing(), QC.MissionKey.Soa.JustTheThing,
                         "scripts/missions/soa/4_5_2_Just_the_Thing",
                         $"//{QC.KeyItem.SufferingSacchariferous}///SoA/{next}");
        S7CurrentOnly("justthething", d, id);
        Check("c3 S7 justthething: Levil an event 40 (256, 0, 255, 0, 0, 26018, 4095, 4); Andreine a progressEvent 7 " +
              "(284, 1316886, 2963, 28635, 0, 0, 0, 0)",
              "Event(40,256,0,255,0,0,26018,4095,4)|ProgressEvent(7,284,1316886,2963,28635,0,0,0,0)",
              $"{S6Levil(d, S5F(id))}|" +
              $"{S6Reply(S5Npc(d, S6Lib, QC.Npc.CelenniaMemorialLibrary.Andreine), S5F(id))}");
        Check("c3 S7 justthething: 7's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S6Lib, 7), id, 0, 1));
    }

    static void RunC3S7Sugarcoated()
    {
        int id = QC.Mission.Soa.SugarcoatedSalvation, next = QC.Mission.Soa.ArcielasResolve;
        int ki = QC.KeyItem.SufferingSacchariferous;
        var d = S7Header("sugarcoated", new QC.Missions.Soa.SugarcoatedSalvation(),
                         QC.MissionKey.Soa.SugarcoatedSalvation, "scripts/missions/soa/4_5_3_Sugarcoated_Salvation",
                         $"//{QC.KeyItem.SepulcherEnsign}///SoA/{next}");
        S7CurrentOnly("sugarcoated", d, id);
        Check("c3 S7 sugarcoated: Levil an event 40 (256, 0, 255, 0, 0, 26018, 4095, 4); Andreine an event 8 (284, " +
              "1316886, 2963, 28635, 0, 0, 0, 0); Ploh Trishbahk a progressEvent 1537 (257, MAX_UINT32 as a signed " +
              "int, 255, 0, 66977790, 8338494, 4095, 0)",
              "Event(40,256,0,255,0,0,26018,4095,4)|Event(8,284,1316886,2963,28635,0,0,0,0)|" +
              "ProgressEvent(1537,257,-1,255,0,66977790,8338494,4095,0)",
              $"{S6Levil(d, S5F(id))}|" +
              $"{S6Reply(S5Npc(d, S6Lib, QC.Npc.CelenniaMemorialLibrary.Andreine), S5F(id))}|{S6Ploh(d, S5F(id))}");
        string take = $"Player.DelKeyItem({ki}),Text.Special({S6East}:LOST_KEYITEM,{ki}),Mission.Complete()";
        Check("c3 S7 sugarcoated: 1537's finish takes the Suffering Sacchariferous, sends LOST_KEYITEM with it, then " +
              "completes, whatever complete answers and whether the key item is held (options 0 and 1)",
              $"{take}|{take}|{take}|{take}|{take}",
              S7Finishes(S5Find(d, S1Fin, S6East, 1537), id, 0, 1) + "|" +
              S1Run(S5Find(d, S1Fin, S6East, 1537), S6K(id, ki)));
    }

    static void RunC3S7ArcielasResolve()
    {
        int id = QC.Mission.Soa.ArcielasResolve, next = QC.Mission.Soa.BalamorsRuse;
        var d = S7Header("resolve", new QC.Missions.Soa.ArcielasResolve(), QC.MissionKey.Soa.ArcielasResolve,
                         "scripts/missions/soa/4_5_4_Arcielas_Resolve", $"/////SoA/{next}");
        S7CurrentOnly("resolve", d, id);
        Check("c3 S7 resolve: Levil an event 40 (256, 0, 127, 0, 0, 0, 1999, 4); Ploh Trishbahk a progressEvent 1546 " +
              "(257, 8192, 127, 0, 66977791, 2875743, 4095, 0); the Royal Sepulcher a progressEvent 368 (258, " +
              "3223117, 1756, 0, 20558, 1452, 309278, 8)",
              "Event(40,256,0,127,0,0,0,1999,4)|ProgressEvent(1546,257,8192,127,0,66977791,2875743,4095,0)|" +
              "ProgressEvent(368,258,3223117,1756,0,20558,1452,309278,8)",
              $"{S6Levil(d, S5F(id))}|{S6Ploh(d, S5F(id))}|" +
              $"{S6Reply(S5Npc(d, S7Rala, QC.Npc.RalaWaterways.RoyalSepulcher), S5F(id))}");
        Check("c3 S7 resolve: 368's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S7Rala, 368), id, 0, 1));
    }

    static void RunC3S7BalamorsRuse()
    {
        int id = QC.Mission.Soa.BalamorsRuse, next = QC.Mission.Soa.TheCharlatan;
        int ki = QC.KeyItem.ConsummateSimulacrum;
        var d = S7Header("ruse", new QC.Missions.Soa.BalamorsRuse(), QC.MissionKey.Soa.BalamorsRuse,
                         "scripts/missions/soa/4_6_0_Balamors_Ruse", $"/////SoA/{next}");
        S7CurrentOnly("ruse", d, id);
        Check("c3 S7 ruse: Levil an event 40 (256, 0, 255, 0, 61110144, 4640962, 3903, 131181)",
              "Event(40,256,0,255,0,61110144,4640962,3903,131181)", S6Levil(d, S5F(id)));
        string[] mobs =
        {
            QC.Npc.RalaWaterways.DuskbringerBat, QC.Npc.RalaWaterways.NewMoonBats,
            QC.Npc.RalaWaterways.SkitteringSpider, QC.Npc.RalaWaterways.SpoutdrenchedToad,
            QC.Npc.RalaWaterways.WaterwayPugil,
        };
        // a death of that mob in Rala Waterways (the mob's zone), the char standing in charZone, the roll queued, the
        // other party members added after the char
        string Death(string mob, bool killer, bool noKiller, int roll, ushort charZone,
                     params (int Zone, int Mission)[] members)
        {
            var h = S5Npc(d, S7Rala, mob, QuestHandlerKind.OnMobDeath);
            if (h == null) return "no handler";
            var f = S5F(id);
            f.Zone = charZone;
            f.Mob = new QuestNpcFake(17834113) { ZoneId = S7Rala };
            f.MobDeath = new QuestMobDeathFake { IsKiller = killer, NoKiller = noKiller };
            f.Rolls.Enqueue(roll);
            foreach (var (zone, mission) in members)
            {
                var m = new QuestPartyMemberFake { ZoneId = zone };
                m.CurrentMissions[S1Log] = mission;
                f.PartyMemberFakes.Add(m);
            }
            return S6Run(h, f);
        }
        string roll = "Player.RandomInt(1,100)", give = $"Player.GiveKeyItem({ki})";
        Check("c3 S7 ruse: each of the five mobs' death (the killer, alone, in Rala Waterways) rolls " +
              "math.randomInt(1, 100) and on 20 gives the Consummate Simulacrum (npcUtil.giveKeyItem)",
              string.Join("|", mobs.Select(_ => $"{roll},{give}")),
              string.Join("|", mobs.Select(m => Death(m, true, false, 20, S7Rala))));
        string pugil = QC.Npc.RalaWaterways.WaterwayPugil;
        Check("c3 S7 ruse: the roll's bound: 1 and 20 give, 21 and 100 do not",
              $"{roll},{give}|{roll},{give}|{roll}|{roll}",
              string.Join("|", new[] { 1, 20, 21, 100 }.Select(r => Death(pugil, true, false, r, S7Rala))));
        Check("c3 S7 ruse: not the killer (isKiller false, noKiller false): no roll, nothing; noKiller alone true: " +
              "the roll and the give (isKiller or noKiller)",
              $"|{roll},{give}|{roll},{give}",
              $"{Death(pugil, false, false, 1, S7Rala)}|{Death(pugil, false, true, 1, S7Rala)}|" +
              $"{Death(pugil, true, true, 1, S7Rala)}");
        int other = QC.Mission.Soa.TheCharlatan;
        ushort west = S6West;
        Check("c3 S7 ruse: the party loop gives to each member in the mob's zone with Balamor's Ruse current (the " +
              "char, member 1), not to one in another zone with it current (member 2: the zone alone decides), nor " +
              "to one in the zone with another mission (member 3: the mission alone decides); member 4 like 1",
              $"{roll},{give},Party[1].GiveKeyItem({ki}),Party[4].GiveKeyItem({ki})",
              Death(pugil, true, false, 5, S7Rala, (S7Rala, id), (west, id), (S7Rala, other), (S7Rala, id)));
        Check("c3 S7 ruse: the zone compared is the mob's (Rala Waterways), not the char's: the char standing in " +
              "Western Adoulin gets nothing, member 1 in Rala Waterways gets it",
              $"{roll},Party[1].GiveKeyItem({ki})", Death(pugil, true, false, 5, west, (S7Rala, id)));
        var zone = S5Find(d, S1Zone, S7Rala);
        Check("c3 S7 ruse: the Rala Waterways zone-in an event 369 at Status 1 only (0, 2 nothing)",
              "null|Event(369)|null",
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(zone, S5V(id, "Status", s)))));
        Check("c3 S7 ruse: 369's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S7Rala, 369), id, 0, 1));
        string set = $"Mission.SetVar(Status,1),Player.SetPos(309.98,-5.768,-299.833,128,{S7Rala})";
        Check("c3 S7 ruse: Rala Waterways [U]'s 1000 finish sets Status 1, then sets the char in Rala Waterways " +
              "(options 0 and 1)",
              $"{set}|{set}", S6Options(S5Find(d, S1Fin, S7RalaU, 1000), id, 0, 1));
    }

    static void RunC3S7Charlatan()
    {
        int id = QC.Mission.Soa.TheCharlatan, next = QC.Mission.Soa.RoyalBlessings;
        var d = S7Header("charlatan", new QC.Missions.Soa.TheCharlatan(), QC.MissionKey.Soa.TheCharlatan,
                         "scripts/missions/soa/4_6_1_The_Charlatan", $"/////SoA/{next}");
        S7CurrentOnly("charlatan", d, id);
        Check("c3 S7 charlatan: Levil an event 40 (256, 0, 127, 0, 0, 0, 1999, 4)",
              "Event(40,256,0,127,0,0,0,1999,4)", S6Levil(d, S5F(id)));
        const string first = "ProgressEvent(1538,257,16744959,-2,0,0,1487,1997,0)";
        const string again = "ProgressEvent(1548,257,23,2964,0,0,1487,1997,0)";
        Check("c3 S7 charlatan: Ploh Trishbahk a progressEvent 1538 (257, 16744959, MAX_UINT32 - 1 as a signed int, " +
              "0, 0, 1487, 1997, 0) at Option 0, else 1548 (257, 23, 2964, 0, 0, 1487, 1997, 0) (Option 1 and 2)",
              $"{first}|{again}|{again}",
              string.Join("|", new[] { 0, 1, 2 }.Select(o => S6Ploh(d, S5V(id, "Option", o)))));
        const string updates = "Player.UpdateEvent(0)|Player.UpdateEvent(1)|Player.UpdateEvent(2)|" +
                               "Player.UpdateEvent(3)|Player.UpdateEvent(0,0,65535,900,0,0,0,0)|Player.UpdateEvent(5)";
        Check("c3 S7 charlatan: 1538's and 1548's updates on option 4 send updateEvent(0, 0, 65535, 900, 0, 0, 0, " +
              "0), on any other updateEvent(option) (0 to 3, 5)",
              $"{updates}||{updates}",
              S6Updates(S5Find(d, S1Upd, S6East, 1538), id, 1538, 0, 1, 2, 3, 4, 5) + "||" +
              S6Updates(S5Find(d, S1Upd, S6East, 1548), id, 1548, 0, 1, 2, 3, 4, 5));
        int[] items = { QC.Item.AdoulinsRefugeP1, QC.Item.YgnassResolveP1, QC.Item.ArcielasGraceP1 };
        string Give(int option) => option >= 1 && option <= 3 ? $"Player.GiveItem({items[option - 1]})" :
            "Player.GiveItem(nil)";
        string Fin(int csid, int option, bool gives)
        {
            var f = S5F(id, option);
            f.GiveResult = gives;
            f.MainNumbers["EXP_RATE"] = 1.125;
            return S6Run(S5Find(d, S1Fin, S6East, csid), f);
        }
        const string exp = "Player.AddExp(563)"; // 500 * xi.settings.main.EXP_RATE 1.125, half away from zero
        int[] opts = { 0, 1, 2, 3, 4 };
        Check("c3 S7 charlatan: 1538's finish gives rewardItems[option] (Adoulin's Refuge +1, Ygnas's Resolve +1, " +
              "Arciela's Grace +1 for 1 to 3, nil else: giveItem answers true), and on true completes; then gives " +
              "500 exp at EXP_RATE (the Lua's nil xi.settings.EXP_RATE raised there: fixed)",
              string.Join("|", opts.Select(o => $"{Give(o)},Mission.Complete(),{exp}")),
              string.Join("|", opts.Select(o => Fin(1538, o, true))));
        Check("c3 S7 charlatan: 1538's finish when the give fails (the bag full: options 1 to 3) sets Option 1, then " +
              "gives the exp all the same",
              string.Join("|", new[] { 1, 2, 3 }.Select(o => $"{Give(o)},Mission.SetVar(Option,1),{exp}")),
              string.Join("|", new[] { 1, 2, 3 }.Select(o => Fin(1538, o, false))));
        Check("c3 S7 charlatan: 1548's finish gives rewardItems[option] and on true completes; on false (options 1 " +
              "to 3) nothing after the give; no exp",
              string.Join("|", opts.Select(o => $"{Give(o)},Mission.Complete()")) + "|" +
              string.Join("|", new[] { 1, 2, 3 }.Select(Give)),
              string.Join("|", opts.Select(o => Fin(1548, o, true))) + "|" +
              string.Join("|", new[] { 1, 2, 3 }.Select(o => Fin(1548, o, false))));
    }

    static void RunC3S7RoyalBlessings()
    {
        int id = QC.Mission.Soa.RoyalBlessings, next = QC.Mission.Soa.ArborealRumors;
        var d = S7Header("blessings", new QC.Missions.Soa.RoyalBlessings(), QC.MissionKey.Soa.RoyalBlessings,
                         "scripts/missions/soa/4_6_2_Royal_Blessings", $"/////SoA/{next}");
        S7CurrentOnly("blessings", d, id);
        Check("c3 S7 blessings: Levil a progressEvent 178 (256, 0, 1, 0, 0, 0, 0, 4)",
              "ProgressEvent(178,256,0,1,0,0,0,0,4)", S6Levil(d, S5F(id)));
        Check("c3 S7 blessings: 178's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S6West, 178), id, 0, 1));
    }

    static void RunC3S7Arboreal()
    {
        int id = QC.Mission.Soa.ArborealRumors, next = QC.Mission.Soa.ArcielasMissive;
        var d = S7Header("arboreal", new QC.Missions.Soa.ArborealRumors(), QC.MissionKey.Soa.ArborealRumors,
                         "scripts/missions/soa/5_1_0_Arboreal_Rumors",
                         $"//{QC.KeyItem.HastilyScribbledNote}///SoA/{next}");
        S7CurrentOnly("arboreal", d, id);
        Check("c3 S7 arboreal: Levil an event 183 (256, 0, 3, 0, 67108863, 2811819, 4095, 4); Ploh Trishbahk a " +
              "progressEvent 1539 (257, 8)",
              "Event(183,256,0,3,0,67108863,2811819,4095,4)|ProgressEvent(1539,257,8)",
              $"{S6Levil(d, S5F(id))}|{S6Ploh(d, S5F(id))}");
        Check("c3 S7 arboreal: 1539's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S6East, 1539), id, 0, 1));
    }

    static void RunC3S7Missive()
    {
        int id = QC.Mission.Soa.ArcielasMissive, next = QC.Mission.Soa.HeroesUnite;
        int note = QC.KeyItem.HastilyScribbledNote;
        var d = S7Header("missive", new QC.Missions.Soa.ArcielasMissive(), QC.MissionKey.Soa.ArcielasMissive,
                         "scripts/missions/soa/5_1_1_Arcielas_Missive", $"/////SoA/{next}");
        S7CurrentOnly("missive", d, id);
        Check("c3 S7 missive: Levil an event 183 (256, 0, 3, 0, 67108863, 2811819, 4095, 4)",
              "Event(183,256,0,3,0,67108863,2811819,4095,4)", S6Levil(d, S5F(id)));
        var beacon = S5Npc(d, S6West, QC.Npc.WesternAdoulin.SunriseBeacon);
        S5Fake Seen(bool seen, bool held)
        {
            var f = S5F(id);
            if (seen) f.SeenKeyItems.Add(note);
            if (held) f.KeyItems[note] = true;
            return f;
        }
        const string ev179 = "ProgressEvent(179,256,3930,5,5,65306623,1589031,4095,131116)";
        Check("c3 S7 missive: the Sunrise Beacon a progressEvent 179 once the Hastily Scribbled Note is seen (held " +
              "or not), else nothing (held unseen, neither)",
              $"{ev179}|{ev179}|null|null",
              $"{S6Reply(beacon, Seen(true, true))}|{S6Reply(beacon, Seen(true, false))}|" +
              $"{S6Reply(beacon, Seen(false, true))}|{S6Reply(beacon, Seen(false, false))}");
        string take = $"Mission.Complete(),Player.DelKeyItem({note}),Text.Special({S6West}:KEYITEM_LOST,{note})";
        Check("c3 S7 missive: 179's finish completes and, complete true, takes the note and sends KEYITEM_LOST with " +
              "it; complete false: nothing after it (options 0 and 1)",
              $"{take}|Mission.Complete()|{take}|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S6West, 179), id, 0, 1));
        const string ev1554 = "ProgressEvent(1554,257,2621,2964,0,-806879873,-2013266313,3,0)";
        Check("c3 S7 missive: Ploh Trishbahk a progressEvent 1554 (257, 2621, 2964, 0, MAX_UINT32 - 806879872 and " +
              "MAX_UINT32 - 2013266312 as signed ints, 3, 0) at Option 0, else nothing (1, 2)",
              $"{ev1554}|null|null",
              string.Join("|", new[] { 0, 1, 2 }.Select(o => S6Ploh(d, S5V(id, "Option", o)))));
        Check("c3 S7 missive: 1554's finish sets Option 1 (options 0 and 1)",
              "Mission.SetVar(Option,1)|Mission.SetVar(Option,1)",
              S6Options(S5Find(d, S1Fin, S6East, 1554), id, 0, 1));
    }

    static void RunC3S7HeroesUnite()
    {
        int id = QC.Mission.Soa.HeroesUnite, next = QC.Mission.Soa.APortentMostOminous;
        var d = S7Header("heroes", new QC.Missions.Soa.HeroesUnite(), QC.MissionKey.Soa.HeroesUnite,
                         "scripts/missions/soa/5_1_2_Heroes_Unite", $"/////SoA/{next}");
        S7CurrentOnly("heroes", d, id);
        Check("c3 S7 heroes: Levil an event 40 (no parameters); the Alpine Trail a progressEvent 60 (267, 300, 200, " +
              "100, 4063, 1999, 1999, 0)",
              "Event(40)|ProgressEvent(60,267,300,200,100,4063,1999,1999,0)",
              $"{S6Levil(d, S5F(id))}|" +
              $"{S6Reply(S5Npc(d, S6Kamihr, QC.Npc.KamihrDrifts.AlpineTrail), S5F(id))}");
        Check("c3 S7 heroes: 60's finish on option 1 sets Status 1, then sets the char in Mount Kamihr; on 0 and 2 " +
              "nothing",
              $"|Mission.SetVar(Status,1),Player.SetPos(306.42,-0.073,-24.974,199,{S6Mount})|",
              S6Options(S5Find(d, S1Fin, S6Kamihr, 60), id, 0, 1, 2));
        var kz = S5Find(d, S1Zone, S6Kamihr);
        string KZ(int status, bool completes)
        {
            if (kz == null) return "no handler";
            var f = S5V(id, "Status", status);
            f.CompleteResult = completes;
            return S2Both(kz, f);
        }
        Check("c3 S7 heroes: the Kamihr Drifts zone-in completes at Status 2 (complete answering true or false) and " +
              "answers nothing; at 0, 1 and 3 nothing at all",
              "null/|null/|null/Mission.Complete()|null/Mission.Complete()|null/",
              $"{KZ(0, true)}|{KZ(1, true)}|{KZ(2, true)}|{KZ(2, false)}|{KZ(3, true)}");
        var mz = S5Find(d, S1Zone, S6Mount);
        Check("c3 S7 heroes: the Mount Kamihr zone-in an event 6 at Status 1 only (0, 2 nothing)",
              "null|Event(6)|null",
              string.Join("|", new[] { 0, 1, 2 }.Select(s => S6Reply(mz, S5V(id, "Status", s)))));
        var upd = S5Find(d, S1Upd, S6Mount, 6);
        Check("c3 S7 heroes: 6's update on option 1 (csid 6) sends updateEvent(10, 23, 1756, 0, 0, 1, 0, 0); on 0 " +
              "and 2 nothing; run as csid 7 on option 1 nothing (the csid part alone decides)",
              "|Player.UpdateEvent(10,23,1756,0,0,1,0,0)|||",
              S6Updates(upd, id, 6, 0, 1, 2) + "||" + S6Updates(upd, id, 7, 1));
        Check("c3 S7 heroes: 6's finish sets Status 2, then sets the char in Kamihr Drifts (options 0 and 1)",
              $"Mission.SetVar(Status,2),Player.SetPos(-8.495,0.454,487.467,12,{S6Kamihr})|" +
              $"Mission.SetVar(Status,2),Player.SetPos(-8.495,0.454,487.467,12,{S6Kamihr})",
              S6Options(S5Find(d, S1Fin, S6Mount, 6), id, 0, 1));
    }

    static void RunC3S7Portent()
    {
        int id = QC.Mission.Soa.APortentMostOminous, next = QC.Mission.Soa.YggdrasilBeckons;
        var d = S7Header("portent", new QC.Missions.Soa.APortentMostOminous(), QC.MissionKey.Soa.APortentMostOminous,
                         "scripts/missions/soa/5_1_3_A_Portent_Most_Ominous",
                         $"///{QC.KeyItem.SkyBluePome};{QC.KeyItem.SunYellowPome}//SoA/{next}");
        S7CurrentOnly("portent", d, id);
        Check("c3 S7 portent: Levil an event 40 (256, 0, 256); the Aged Stump a progressEvent 10 (281, 3447009, " +
              "1756, 0, 13991935, 5668390, 4095, 131184)",
              "Event(40,256,0,256)|ProgressEvent(10,281,3447009,1756,0,13991935,5668390,4095,131184)",
              $"{S6Levil(d, S5F(id))}|{S6Reply(S5Npc(d, S6Leaf, QC.Npc.Leafallia.AgedStump), S5F(id))}");
        Check("c3 S7 portent: 10's finish completes whatever complete answers (options 0 and 1)",
              "Mission.Complete()|Mission.Complete()|Mission.Complete()|Mission.Complete()",
              S7Finishes(S5Find(d, S1Fin, S6Leaf, 10), id, 0, 1));
    }
}
