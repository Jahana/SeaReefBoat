// XI.Verify.Quests -- quest rework C5 O1 (H:/023-FFXI-server/wt/quest-c5-sdd/2026-11-22-quest-rework-c5-plan.md,
// section 3 O1): scripts/globals/assault/npc_handler.lua on C# (XI.QuestContent.Assaults). The arms no trace reaches:
// the extravaganza cipher (xi.extravaganza.campaignActive answers NONE in the Lua, whatever the settings), the four-tag
// cap and its one-time bonus (every assault completed: no flow statement sets the assault log), a var other than 1 in
// the == 1 tests, the map range's ends, a refused npcUtil.giveKeyItem (the Lua's always answers true); and the
// constants and labels against the Lua text and the gate's label set. The Nyzul failure is also a flow
// (assault.rytaal#nyzul_fail); its check here pins the map loop with a Nyzul map held.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using XI.QuestContent.Assaults;
using XI.Quests;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC5O1()
    {
        Console.WriteLine("\n== c5 o1: the assault orders and Rytaal on C# ==");
        RunC5O1Giver();
        RunC5O1TagCap();
        RunC5O1Finish();
        RunC5O1Tags();
        RunC5O1Parts();
        RunC5O1Constants();
        RunC5O1Port();
    }

    sealed class O1Fake : QuestContextFake
    {
    }

    // the assault tables of data.lua's shape for Yahsra's area 0 (two shop items, the six orders, area 0's keys)
    static AssaultTablesFake O1Tables(QuestContextFake f)
    {
        var t = new AssaultTablesFake { Player = f };
        t.ShopAreas.Add(0);
        t.Shops[(0, 1)] = new AssaultShopChoice(QC.Item.StoicEarring, 3000);
        t.MissionAreas[1] = 0;
        t.MissionAreas[11] = 1;
        t.Areas[0] = (QC.KeyItem.LeujaoamAssaultOrders, QC.KeyItem.MapOfLeujaoamSanctum);
        t.Orders.AddRange(new[]
        {
            QC.KeyItem.LeujaoamAssaultOrders, QC.KeyItem.MamoolJaAssaultOrders, QC.KeyItem.LebrosAssaultOrders,
            QC.KeyItem.PeriqiaAssaultOrders, QC.KeyItem.IlrusiAssaultOrders, QC.KeyItem.NyzulIsleAssaultOrders,
        });
        return t;
    }

    // what a call did, and the labels it reported: "<calls> | <labels>"
    static string O1Run(QuestContextFake f, Action<Action<string>> call)
    {
        var labels = new List<string>();
        try
        {
            call(labels.Add);
        }
        catch (Exception e)
        {
            return $"threw: {e.Message}";
        }
        return $"{string.Join(";", f.Calls)} | {string.Join(",", labels)}";
    }

    static O1Fake O1Rytaal(int rank = 1)
    {
        var f = new O1Fake { MainLevel = 75, MercRank = rank, Now = 1_800_000_000 };
        f.CurrentMissions[QC.MissionLog.Toau] = QC.Mission.Toau.KnightOfGold;
        return f;
    }

    static void RunC5O1Giver()
    {
        // the cipher: campaignActive SPRING_FALL (2) or BOTH (3) sets it, NONE (0) and SUMMER_NY (1) do not
        foreach (int active in new[] { 0, 1, 2, 3 })
        {
            var f = new O1Fake { MercRank = 1, ExtravaganzaActive = active };
            Check($"c5 o1: the giver's menu with xi.extravaganza.campaignActive {active}",
                  $"Player.StartEvent(273,1,0,0,0,{(active >= 2 ? 1 : 0)}) | {AssaultLabels.GiverMenu}",
                  O1Run(f, r => AssaultOrders.OnMissionGiverTrigger(f, 273, 0, r)));
        }
        // npcUtil.giveKeyItem refused (the Lua's always answers true, so no trace sees it): no orders taken
        var g = new O1Fake { Csid = 273, Option = 17, GiveResult = false };
        g.KeyItems[QC.KeyItem.ImperialArmyIdTag] = true;
        var gt = O1Tables(g);
        Check("c5 o1: taking orders with npcUtil.giveKeyItem refused: nothing more",
              $"Player.GiveKeyItem({QC.KeyItem.LeujaoamAssaultOrders}) | {AssaultLabels.FinishOrdersRefused}",
              O1Run(g, r => AssaultOrders.OnMissionGiverEventFinish(g, gt, 273, 0, r)));
        // a nil shop raises at shop[item], in the update and in the finish, as the Lua's index does
        var s = new O1Fake { Csid = 273, Option = 16386 };
        var st = O1Tables(s);
        Check("c5 o1: the update of an area with no shop raises",
              "threw: attempt to index a nil value",
              O1Run(s, r => AssaultOrders.OnMissionGiverUpdate(s, st, 273, 5, r)));
        Check("c5 o1: the finish of an area with no shop raises",
              "threw: attempt to index a nil value",
              O1Run(s, r => AssaultOrders.OnMissionGiverEventFinish(s, st, 273, 5, r)));
        // the option's bits as bit.rshift reads a uint32: item (option >> 14) of an option above 2^31
        var big = new O1Fake { Csid = 273, Option = unchecked((int)0x80004002u) };
        var bt = O1Tables(big);
        bt.Shops[(0, 0x20001)] = new AssaultShopChoice(QC.Item.StoicEarring, 1);
        Check("c5 o1: an option above 2^31 picks item option >> 14 (logical)",
              $"Player.CanEquipItem({QC.Item.StoicEarring},False);Player.UpdateEvent(0,0,0,0,0) | " +
              AssaultLabels.UpdateShop,
              O1Run(big, r => AssaultOrders.OnMissionGiverUpdate(big, bt, 273, 0, r)));
    }

    static void RunC5O1TagCap()
    {
        var all = O1Rytaal(Rytaal.SecondLieutenant);
        for (int id = 1; id <= Rytaal.NyzulIsleInvestigation; id++) all.CompletedAssaults.Add(id);
        Check("c5 o1: the cap: a Second Lieutenant with every assault 1 to 51 completed", "4",
              Rytaal.GetMaxTagStock(all).ToString());
        var no51 = O1Rytaal(Rytaal.SecondLieutenant);
        for (int id = 1; id < Rytaal.NyzulIsleInvestigation; id++) no51.CompletedAssaults.Add(id);
        Check("c5 o1: the cap: assault 51 alone not completed", "3", Rytaal.GetMaxTagStock(no51).ToString());
        var chief = O1Rytaal(Rytaal.SecondLieutenant - 1);
        for (int id = 1; id <= Rytaal.NyzulIsleInvestigation; id++) chief.CompletedAssaults.Add(id);
        Check("c5 o1: the cap: a Chief Sergeant with every assault completed", "3",
              Rytaal.GetMaxTagStock(chief).ToString());
        var cap = O1Rytaal(Rytaal.SecondLieutenant + 2);
        for (int id = 1; id <= Rytaal.NyzulIsleInvestigation; id++) cap.CompletedAssaults.Add(id);
        Check("c5 o1: the cap: a Captain with every assault completed", "4", Rytaal.GetMaxTagStock(cap).ToString());

        // the one-time bonus: the stock made at 4, then one more (capped at 4), the var set once
        var f = O1Rytaal(Rytaal.SecondLieutenant);
        for (int id = 1; id <= Rytaal.NyzulIsleInvestigation; id++) f.CompletedAssaults.Add(id);
        var t = O1Tables(f);
        Check("c5 o1: Rytaal at the four-tag cap, nothing yet: the stock made at 4, the bonus capped at 4",
              "Player.SetCurrency(id_tags,4);Player.SetCharVar(tagStockInitialized,1,0);" +
              "Player.SetCurrency(id_tags,4);Player.SetCharVar(assaultMaxStockGranted,1,0);" +
              $"Player.StartEvent(268,2,4,0,0,0,1) | {AssaultLabels.TagsInit},{AssaultLabels.RytaalTags}",
              O1Run(f, r => Rytaal.OnRytaalTrigger(f, t, r)));
        f.Calls.Clear();
        Check("c5 o1: Rytaal again: the bonus granted once",
              $"Player.StartEvent(268,2,4,0,0,0,1) | {AssaultLabels.RytaalTags}",
              O1Run(f, r => Rytaal.OnRytaalTrigger(f, t, r)));
        var b = O1Rytaal(Rytaal.SecondLieutenant);
        for (int id = 1; id <= Rytaal.NyzulIsleInvestigation; id++) b.CompletedAssaults.Add(id);
        b.CharVars["tagStockInitialized"] = 1;
        b.CurrencyHeld["id_tags"] = 2;
        var bt = O1Tables(b);
        Check("c5 o1: the bonus on a stock of 2: 3",
              "Player.SetCurrency(id_tags,3);Player.SetCharVar(assaultMaxStockGranted,1,0);" +
              $"Player.StartEvent(268,2,3,0,0,0,1) | {AssaultLabels.RytaalTags}",
              O1Run(b, r => Rytaal.OnRytaalTrigger(b, bt, r)));
        // a tag from the full four starts the timer; from three of four it does not
        var four = O1Rytaal(Rytaal.SecondLieutenant);
        for (int id = 1; id <= Rytaal.NyzulIsleInvestigation; id++) four.CompletedAssaults.Add(id);
        four.Csid = 268;
        four.Option = 1;
        four.CurrencyHeld["id_tags"] = 4;
        var ft = O1Tables(four);
        Check("c5 o1: a tag from the full four starts the timer",
              $"Player.GiveKeyItem({QC.KeyItem.ImperialArmyIdTag});Player.SetCharVar(tagStockInitialized,1,0);" +
              $"Player.SetCharVar(tagDrawTime,1800000000,0);Player.SetCurrency(id_tags,3) | {AssaultLabels.RytaalTag}",
              O1Run(four, r => Rytaal.OnRytaalEventFinish(four, ft, r)));
        four.Calls.Clear();
        four.KeyItems[QC.KeyItem.ImperialArmyIdTag] = false;
        Check("c5 o1: a tag from three of four leaves the timer",
              $"Player.GiveKeyItem({QC.KeyItem.ImperialArmyIdTag});Player.SetCharVar(tagStockInitialized,1,0);" +
              $"Player.SetCurrency(id_tags,2) | {AssaultLabels.RytaalTag}",
              O1Run(four, r => Rytaal.OnRytaalEventFinish(four, ft, r)));
    }

    static void RunC5O1Finish()
    {
        var calls = "Player.SetCharVar(AssaultComplete,0,0);Player.SetCharVar(AssaultFailed,0,0);" +
                    "Player.SetCharVar(assaultEntered,0,0);Player.SetCharVar(Assault_Armband,0,0)";
        // the Nyzul failure: current assault 51 with AssaultFailed 1 (a flow too: assault.rytaal#nyzul_fail)
        var n = O1Rytaal();
        n.CurrentAssaultId = Rytaal.NyzulIsleInvestigation;
        n.CharVars["AssaultFailed"] = 1;
        n.KeyItems[QC.KeyItem.MapOfNyzulIsle] = true;
        n.KeyItems[QC.KeyItem.NyzulIsleAssaultOrders] = true;
        var nt = O1Tables(n);
        Check("c5 o1: Rytaal after a failed Nyzul Isle Investigation: NYZUL_FAIL, the assault deleted",
              "Text.MessageTextFromPlayer(50:NYZUL_FAIL);Player.DelAssault(51);" +
              $"Player.DelKeyItem({QC.KeyItem.MapOfNyzulIsle});{calls};" +
              $"Player.DelKeyItem({QC.KeyItem.NyzulIsleAssaultOrders}) | {AssaultLabels.RytaalNyzulFail}",
              O1Run(n, r => Rytaal.OnRytaalTrigger(n, nt, r)));
        // a won Nyzul: AssaultComplete 1 wins over the Nyzul arm
        var nw = O1Rytaal();
        nw.CurrentAssaultId = Rytaal.NyzulIsleInvestigation;
        nw.CharVars["AssaultComplete"] = 1;
        var nwt = O1Tables(nw);
        Check("c5 o1: Rytaal after a won Nyzul Isle Investigation: ASSAULT_COMPLETE",
              $"Text.MessageTextFromPlayer(50:ASSAULT_COMPLETE);Player.CompleteAssault(51);{calls} | " +
              AssaultLabels.RytaalComplete,
              O1Run(nw, r => Rytaal.OnRytaalTrigger(nw, nwt, r)));
        // == 1, not ~= 0: AssaultComplete 2 is no win, AssaultFailed 2 no failure
        var c2 = O1Rytaal();
        c2.CurrentAssaultId = 1;
        c2.CharVars["AssaultComplete"] = 2;
        c2.CharVars["AssaultFailed"] = 2;
        c2.CharVars["tagStockInitialized"] = 1;
        var c2t = O1Tables(c2);
        Check("c5 o1: AssaultComplete 2 and AssaultFailed 2 with no assaultEntered: no finish, the tags event",
              $"Player.StartEvent(268,2,0,1,0,0,0) | {AssaultLabels.RytaalTags}",
              O1Run(c2, r => Rytaal.OnRytaalTrigger(c2, c2t, r)));
        c2.Calls.Clear();
        c2.CharVars["assaultEntered"] = 2;
        Check("c5 o1: AssaultComplete 2 with assaultEntered 2: the finish, as a failure",
              $"Text.MessageTextFromPlayer(50:ASSAULT_FAILED);Player.DelAssault(1);{calls} | " +
              AssaultLabels.RytaalFailed,
              O1Run(c2, r => Rytaal.OnRytaalTrigger(c2, c2t, r)));
        // the map range's ends (1866 and 1871) and the keys just outside it; every orders key item, in order
        var m = O1Rytaal();
        m.CurrentAssaultId = 1;
        m.CharVars["AssaultComplete"] = 1;
        foreach (int ki in new[] { QC.KeyItem.MapOfLeujaoamSanctum - 1, QC.KeyItem.MapOfLeujaoamSanctum,
                                   QC.KeyItem.MapOfNyzulIsle, QC.KeyItem.MapOfNyzulIsle + 1 })
            m.KeyItems[ki] = true;
        var mt = O1Tables(m);
        foreach (int orders in mt.Orders) m.KeyItems[orders] = true;
        Check("c5 o1: the finish takes the maps 1866 to 1871 and every orders key item, nothing else",
              $"Text.MessageTextFromPlayer(50:ASSAULT_COMPLETE);Player.CompleteAssault(1);" +
              $"Player.DelKeyItem({QC.KeyItem.MapOfLeujaoamSanctum});Player.DelKeyItem({QC.KeyItem.MapOfNyzulIsle});" +
              $"{calls};{string.Join(";", mt.Orders.Select(o => $"Player.DelKeyItem({o})"))} | " +
              AssaultLabels.RytaalComplete,
              O1Run(m, r => Rytaal.OnRytaalTrigger(m, mt, r)));
        // ending an assault (option 2) takes every orders key item held, in order
        var e = O1Rytaal();
        e.Csid = 268;
        e.Option = 2;
        e.CurrentAssaultId = 11;
        var et = O1Tables(e);
        e.KeyItems[QC.KeyItem.MamoolJaAssaultOrders] = true;
        e.KeyItems[QC.KeyItem.NyzulIsleAssaultOrders] = true;
        Check("c5 o1: option 2 with two orders held: both taken, the tag given, the assault deleted",
              $"Player.DelKeyItem({QC.KeyItem.MamoolJaAssaultOrders});" +
              $"Player.DelKeyItem({QC.KeyItem.NyzulIsleAssaultOrders});" +
              $"Player.GiveKeyItem({QC.KeyItem.ImperialArmyIdTag});Player.DelAssault(11) | {AssaultLabels.RytaalEnd}",
              O1Run(e, r => Rytaal.OnRytaalEventFinish(e, et, r)));
    }

    static void RunC5O1Tags()
    {
        // the timer's arithmetic: two days and a half since the draw with 0 of 3: two tags, the timer two days on
        var f = O1Rytaal();
        f.CharVars["tagStockInitialized"] = 1;
        f.CharVars["tagDrawTime"] = 1_800_000_000 - 86400 * 2 - 43200;
        var t = O1Tables(f);
        int moved = 1_800_000_000 - 43200;
        Check("c5 o1: 2.5 periods with 0 of 3 tags: 2 added, the timer moved by 2 periods",
              $"Player.SetCurrency(id_tags,2);Player.SetCharVar(tagDrawTime,{moved},0);" +
              $"Player.StartEvent(268,2,2,0,0,{moved - QC.Time.VanadielEpoch},1) | " +
              $"{AssaultLabels.TagsRefill},{AssaultLabels.RytaalTags}",
              O1Run(f, r => Rytaal.OnRytaalTrigger(f, t, r)));
        // a draw time in the future: no period (the Lua's math.floor of a negative)
        var fut = O1Rytaal();
        fut.CharVars["tagStockInitialized"] = 1;
        fut.CharVars["tagDrawTime"] = 1_800_000_100;
        var ft = O1Tables(fut);
        Check("c5 o1: a draw time 100 s ahead: no tag, the timer kept",
              $"Player.StartEvent(268,2,0,0,0,{1_800_000_100 - QC.Time.VanadielEpoch},0) | {AssaultLabels.RytaalTags}",
              O1Run(fut, r => Rytaal.OnRytaalTrigger(fut, ft, r)));
        // a stock above the cap (4 of 3, a GM's addCurrency) with a timer: neither arm, the timer kept
        var over = O1Rytaal();
        over.CharVars["tagStockInitialized"] = 1;
        over.CharVars["tagDrawTime"] = 5;
        over.CurrencyHeld["id_tags"] = 4;
        var ot = O1Tables(over);
        Check("c5 o1: 4 tags of 3 with a timer: no refill, no stop",
              $"Player.StartEvent(268,2,4,0,0,{5 - QC.Time.VanadielEpoch},1) | {AssaultLabels.RytaalTags}",
              O1Run(over, r => Rytaal.OnRytaalTrigger(over, ot, r)));
        // the level lock at 49 and 50
        var l50 = O1Rytaal();
        l50.MainLevel = 50;
        l50.CharVars["tagStockInitialized"] = 1;
        var lt = O1Tables(l50);
        Check("c5 o1: level 50 is not locked",
              $"Player.StartEvent(268,2,0,0,0,0,0) | {AssaultLabels.RytaalTags}",
              O1Run(l50, r => Rytaal.OnRytaalTrigger(l50, lt, r)));
        var president = O1Rytaal();
        president.CurrentMissions[QC.MissionLog.Toau] = QC.Mission.Toau.PresidentSalaheem;
        president.CharVars["tagStockInitialized"] = 1;
        var pt = O1Tables(president);
        Check("c5 o1: ToAU President Salaheem (2) is not locked, Immortal Sentries (1) is",
              $"Player.StartEvent(268,2,0,0,0,0,0) | {AssaultLabels.RytaalTags}",
              O1Run(president, r => Rytaal.OnRytaalTrigger(president, pt, r)));
    }

    // the arms and parts the traces leave undecided (the first mutant run's survivors: G03, U02, U04, F21, X04, R03,
    // R17, T06, T14, E01, E15)
    static void RunC5O1Parts()
    {
        // the ineligible event and the locked event are events, not cutscenes (startEvent, not startCutscene)
        var r0 = new O1Fake();
        Check("c5 o1: rank 0: the not-eligible event 279 (startEvent)",
              $"Player.StartEvent(279) | {AssaultLabels.GiverIneligible}",
              O1Run(r0, r => AssaultOrders.OnMissionGiverTrigger(r0, 273, 0, r)));
        var lock49 = O1Rytaal();
        lock49.MainLevel = 49;
        var l49 = O1Tables(lock49);
        Check("c5 o1: level 49: the locked event 270 (startEvent)",
              $"Player.StartEvent(270) | {AssaultLabels.RytaalLocked}",
              O1Run(lock49, r => Rytaal.OnRytaalTrigger(lock49, l49, r)));
        // the update's csid part alone: 279 with a shop option for an item the shop has
        var u = new O1Fake { Csid = 279, Option = 16386 };
        var ut = O1Tables(u);
        Check("c5 o1: an update of 279 with item 1's shop option: ignored (the csid part alone)",
              $" | {AssaultLabels.UpdateIgnored}",
              O1Run(u, r => AssaultOrders.OnMissionGiverUpdate(u, ut, 273, 0, r)));
        // the selection is the low four bits: selection 10 with item 1's bits is no shop option
        var s10 = new O1Fake { Csid = 273, Option = (1 << 14) | 10 };
        var s10t = O1Tables(s10);
        Check("c5 o1: an update with selection 10 (bit 3 set) and item 1: ignored",
              $" | {AssaultLabels.UpdateIgnored}",
              O1Run(s10, r => AssaultOrders.OnMissionGiverUpdate(s10, s10t, 273, 0, r)));
        // a price of 0 (no shop item has one) is bought with no points
        var p0 = new O1Fake { Csid = 273, Option = (2 << 14) | 2 };
        var p0t = O1Tables(p0);
        p0t.Shops[(0, 2)] = new AssaultShopChoice(QC.Item.StoicEarring, 0);
        Check("c5 o1: an item priced 0 is bought with 0 points",
              $"Player.GiveItem({QC.Item.StoicEarring});Player.DelAssaultPoint(0,0) | {AssaultLabels.FinishBuy}",
              O1Run(p0, r => AssaultOrders.OnMissionGiverEventFinish(p0, p0t, 273, 0, r)));
        // the cap's loop from assault 1: every assault but 1 completed is 3
        var no1 = O1Rytaal(Rytaal.SecondLieutenant);
        for (int id = 2; id <= Rytaal.NyzulIsleInvestigation; id++) no1.CompletedAssaults.Add(id);
        Check("c5 o1: the cap: assault 1 alone not completed", "3", Rytaal.GetMaxTagStock(no1).ToString());
        // the period's edges: 86399 s is no day, 86400 s one; with a timer and no period passed, nothing is written
        var edge = O1Rytaal();
        edge.CharVars["tagStockInitialized"] = 1;
        edge.CharVars["tagDrawTime"] = 1_800_000_000 - 86399;
        var et = O1Tables(edge);
        Check("c5 o1: 86399 s since the draw, 0 of 3: no tag, nothing written",
              $"Player.StartEvent(268,2,0,0,0,{1_800_000_000 - 86399 - QC.Time.VanadielEpoch},0) | " +
              AssaultLabels.RytaalTags,
              O1Run(edge, r => Rytaal.OnRytaalTrigger(edge, et, r)));
        // one tag: available
        var one = O1Rytaal();
        one.CharVars["tagStockInitialized"] = 1;
        one.CurrencyHeld["id_tags"] = 1;
        var ot = O1Tables(one);
        Check("c5 o1: 1 tag: tags available",
              $"Player.StartEvent(268,2,1,0,0,0,1) | {AssaultLabels.RytaalTags}",
              O1Run(one, r => Rytaal.OnRytaalTrigger(one, ot, r)));
        // Rytaal's finish of another csid (269) with option 1: nothing
        var c269 = O1Rytaal();
        c269.Csid = 269;
        c269.Option = 1;
        c269.CurrencyHeld["id_tags"] = 3;
        var ct = O1Tables(c269);
        Check("c5 o1: Rytaal's finish of 269 with option 1: ignored",
              $" | {AssaultLabels.RytaalFinishIgnored}",
              O1Run(c269, r => Rytaal.OnRytaalEventFinish(c269, ct, r)));
        // option 2 with no orders and no tag (the orders part alone): nothing
        var o2 = O1Rytaal();
        o2.Csid = 268;
        o2.Option = 2;
        var o2t = O1Tables(o2);
        Check("c5 o1: option 2 with no orders and no tag: refused (the orders part alone)",
              $" | {AssaultLabels.RytaalFinishRefused}",
              O1Run(o2, r => Rytaal.OnRytaalEventFinish(o2, o2t, r)));
        // the fake's points as the binding keeps them: areas 0-4 only, a delete clamped at 0
        var pts = new O1Fake();
        pts.AssaultPoints[5] = 100;
        pts.AssaultPoints[1] = 50;
        pts.DelAssaultPoint(5, 10);
        pts.DelAssaultPoint(1, 80);
        Check("c5 o1: the fake's points: area 5 reads 0 and keeps its row, a delete below 0 leaves 0",
              "0/100/0", $"{pts.AssaultPoint(5)}/{pts.AssaultPoints[5]}/{pts.AssaultPoint(1)}");
    }

    // the C# constants against the Lua text that defines them (D5: these files stay Lua)
    static void RunC5O1Constants()
    {
        string root = QuestsLuaRoot();
        if (root == null)
        {
            Bad("c5 o1: no csharp folder above the binaries (scripts/globals/quests.lua)");
            return;
        }
        string Read(string rel) => File.ReadAllText(Path.Combine(root, rel));
        int Const(string text, string name) =>
            int.Parse(Regex.Match(text, @"\b" + name + @"\s*=\s*(\d+)").Groups[1].Value);
        string assault = Read("scripts/enum/assault.lua");
        string extravaganza = Read("scripts/globals/extravaganza.lua");
        Check("c5 o1: NYZUL_ISLE_INVESTIGATION and SECOND_LIEUTENANT as scripts/enum/assault.lua has them",
              $"{Const(assault, "NYZUL_ISLE_INVESTIGATION")}/{Const(assault, "SECOND_LIEUTENANT")}",
              $"{Rytaal.NyzulIsleInvestigation}/{Rytaal.SecondLieutenant}");
        Check("c5 o1: the extravaganza campaign's SPRING_FALL and BOTH as scripts/globals/extravaganza.lua has them",
              $"{Const(extravaganza, "SPRING_FALL")}/{Const(extravaganza, "BOTH")}",
              $"{AssaultOrders.CampaignSpringFall}/{AssaultOrders.CampaignBoth}");
        string time = Read("scripts/enum/time.lua");
        Check("c5 o1: xi.time.VANADIEL_EPOCH", Const(time, "VANADIEL_EPOCH").ToString(),
              QC.Time.VanadielEpoch.ToString());
        // the giver's (eventOffset, area) pairs of the five NPC scripts, the callers this port keeps
        var givers = new[] { ("Yahsra", 273, "LEUJAOAM_SANCTUM"), ("Isdebaaq", 274, "MAMOOL_JA_TRAINING_GROUNDS"),
                             ("Famad", 275, "LEBROS_CAVERN"), ("Lageegee", 276, "PERIQIA"),
                             ("Bhoy_Yhupplo", 277, "ILRUSI_ATOLL") };
        foreach (var (npc, offset, area) in givers)
        {
            string text = Read($"scripts/zones/Aht_Urhgan_Whitegate/npcs/{npc}.lua");
            int calls = Regex.Matches(text, @"xi\.assault\.onMissionGiver(Trigger|Update|EventFinish)\(player, " +
                                            @"(csid, option, )?npc, " + offset + @", xi\.assault\.assaultArea\." +
                                            area + @"\)").Count;
            Check($"c5 o1: {npc}.lua calls the three giver globals with {offset} and {area}", "3", calls.ToString());
        }
        string rytaal = Read("scripts/zones/Aht_Urhgan_Whitegate/npcs/Rytaal.lua");
        Check("c5 o1: Rytaal.lua calls the two Rytaal globals", "2",
              Regex.Matches(rytaal,
                            @"xi\.assault\.onRytaal(Trigger\(player, npc\)|EventFinish\(player, csid, option, npc\))")
                   .Count.ToString());
    }

    // one call of a port body over a fake: the arguments by position, the assault tables as the host's facet
    sealed class O1Call : ILuaGlobalCall
    {
        private readonly Dictionary<int, double> args_;
        private readonly AssaultTablesFake tables_;

        public O1Call(QuestContextFake q, AssaultTablesFake tables, Dictionary<int, double> args)
        {
            Q = q;
            tables_ = tables;
            args_ = args;
        }

        public IQuestContext Q { get; }
        public double? Number(int position) => args_.TryGetValue(position, out var v) ? v : null;
        public int ArgCount => 6;
        public List<string> Labels { get; } = new List<string>();
        public void Reached(string label) => Labels.Add(label);
        public T Facet<T>() where T : class =>
            tables_ as T ?? throw new InvalidOperationException($"O1Call has no facet {typeof(T).Name}");
    }

    // the fake with points in an area
    static QuestContextFake Points(QuestContextFake f, int area, int points)
    {
        f.AssaultPoints[area] = points;
        return f;
    }

    // a port function's run by its Lua name: "<calls> | <labels>", or what it threw
    static string O1PortRun(string path, QuestContextFake f, AssaultTablesFake t, Dictionary<int, double> args)
    {
        var fn = new AssaultOrdersPort().Functions.Single(x => x.Path == path);
        var c = new O1Call(f, t, args);
        try
        {
            object r = fn.Body(c);
            return $"{string.Join(";", f.Calls)} | {string.Join(",", c.Labels)}" + (r == null ? "" : $" -> {r}");
        }
        catch (Exception e)
        {
            return $"threw: {e.Message}";
        }
    }

    // the port: its row (key, file, the five functions and their shapes), its registration, its bodies' argument
    // positions and facet, its labels (each the label grammar's fn: form, unique) and the Lua file gone
    static void RunC5O1Port()
    {
        var p = new AssaultOrdersPort();
        Check("c5 o1: the assault port's row",
              "assault|scripts/globals/assault/npc_handler.lua|" +
              "xi.assault.onMissionGiverTrigger:PlayerNpc,xi.assault.onMissionGiverUpdate:PlayerCsidOptionNpc," +
              "xi.assault.onMissionGiverEventFinish:PlayerCsidOptionNpc,xi.assault.onRytaalTrigger:PlayerNpc," +
              "xi.assault.onRytaalEventFinish:PlayerCsidOptionNpc",
              $"{p.CoverageKey}|{p.LuaFile}|" + string.Join(",", p.Functions.Select(f => $"{f.Path}:{f.Shape}")));
        Check("c5 o1: the port is one of QC.LuaGlobalPorts.All, the shipped set has no key or path problem",
              "1/", $"{QC.LuaGlobalPorts.All.OfType<AssaultOrdersPort>().Count()}/" +
                    string.Join(" | ", LuaGlobalPort.SetProblems(QC.LuaGlobalPorts.All)));
        Check("c5 o1: the port's labels: its five functions', then AssaultLabels'", "29/" +
              string.Join(",", p.Functions.Select(f => f.Label).Concat(AssaultLabels.CoverageLabels())),
              $"{p.CoverageLabels().Count}/{string.Join(",", p.CoverageLabels())}");
        // the bodies: the giver's eventOffset and area at 3 and 4 (trigger), 5 and 6 (update, finish); the tables
        // the host's facet
        var g = new O1Fake { MercRank = 1 };
        Check("c5 o1: onMissionGiverTrigger(player, npc, 273, 0): the menu 273",
              $"Player.StartEvent(273,1,0,0,0,0) | {AssaultLabels.GiverMenu}",
              O1PortRun("xi.assault.onMissionGiverTrigger", g, O1Tables(g), new() { [3] = 273, [4] = 0 }));
        var g6 = new O1Fake { MercRank = 0 };
        Check("c5 o1: onMissionGiverTrigger(player, npc, 275, 2) at rank 0: event 281 (the offset is argument 3)",
              $"Player.StartEvent(281) | {AssaultLabels.GiverIneligible}",
              O1PortRun("xi.assault.onMissionGiverTrigger", g6, O1Tables(g6), new() { [3] = 275, [4] = 2 }));
        var a = new O1Fake { MercRank = 1 };
        var at = O1Tables(a);
        at.Areas[3] = (QC.KeyItem.PeriqiaAssaultOrders, QC.KeyItem.MapOfPeriqia);
        Check("c5 o1: onMissionGiverTrigger's area is argument 4 (area 3's points)",
              $"Player.StartEvent(273,1,0,40,0,0) | {AssaultLabels.GiverMenu}",
              O1PortRun("xi.assault.onMissionGiverTrigger", Points(a, 3, 40), at, new() { [3] = 273, [4] = 3 }));
        Check("c5 o1: onMissionGiverTrigger with no eventOffset raises", "threw: attempt to perform arithmetic on " +
              "a nil value (eventOffset)",
              O1PortRun("xi.assault.onMissionGiverTrigger", new O1Fake(), null, new() { [4] = 0 }));
        var u = new O1Fake { Csid = 273, Option = 16386 };
        Check("c5 o1: onMissionGiverUpdate(player, 273, item 1, npc, 273, 0): the shop's update, area 0's points",
              "Player.CanEquipItem(" + QC.Item.StoicEarring + ",False);Player.UpdateEvent(0,0,1234,0,0) | " +
              AssaultLabels.UpdateShop,
              O1PortRun("xi.assault.onMissionGiverUpdate", Points(u, 0, 1234), O1Tables(u),
                        new() { [5] = 273, [6] = 0 }));
        var u5 = new O1Fake { Csid = 273, Option = 16386 };
        Check("c5 o1: onMissionGiverUpdate's area is argument 6 (area 5 has no shop: raises)",
              "threw: attempt to index a nil value",
              O1PortRun("xi.assault.onMissionGiverUpdate", u5, O1Tables(u5), new() { [5] = 273, [6] = 5 }));
        var f = new O1Fake { Csid = 273, Option = 17, MercRank = 1 };
        f.KeyItems[QC.KeyItem.ImperialArmyIdTag] = true;
        Check("c5 o1: onMissionGiverEventFinish(player, 273, 17, npc, 273, 0): the orders taken",
              $"Player.GiveKeyItem({QC.KeyItem.LeujaoamAssaultOrders});Player.AddAssault(1);" +
              $"Player.DelKeyItem({QC.KeyItem.ImperialArmyIdTag});" +
              $"Player.AddKeyItem({QC.KeyItem.MapOfLeujaoamSanctum})" +
              $" | {AssaultLabels.FinishOrders}",
              O1PortRun("xi.assault.onMissionGiverEventFinish", f, O1Tables(f), new() { [5] = 273, [6] = 0 }));
        var f2 = new O1Fake { Csid = 273, Option = 17, MercRank = 1 };
        Check("c5 o1: onMissionGiverEventFinish's offset is argument 5 (offset 275: csid 273 is no menu)",
              $" | {AssaultLabels.FinishIgnored}",
              O1PortRun("xi.assault.onMissionGiverEventFinish", f2, O1Tables(f2), new() { [5] = 275, [6] = 0 }));
        var r = O1Rytaal();
        Check("c5 o1: onRytaalTrigger(player, npc): the first stock",
              "Player.SetCurrency(id_tags,3);Player.SetCharVar(tagStockInitialized,1,0);" +
              $"Player.StartEvent(268,2,3,0,0,0,1) | {AssaultLabels.TagsInit},{AssaultLabels.RytaalTags}",
              O1PortRun("xi.assault.onRytaalTrigger", r, O1Tables(r), new()));
        var re = O1Rytaal();
        re.Csid = 268;
        re.Option = 2;
        Check("c5 o1: onRytaalEventFinish(player, 268, 2, npc) with nothing held: refused",
              $" | {AssaultLabels.RytaalFinishRefused}",
              O1PortRun("xi.assault.onRytaalEventFinish", re, O1Tables(re), new()));
        var labels = AssaultLabels.CoverageLabels();
        Check("c5 o1: 24 labels, unique, each fn:<function>:<arm>", "24/24/24",
              $"{labels.Count}/{labels.Distinct().Count()}/" +
              $"{labels.Count(l => Regex.IsMatch(l, @"^fn:[A-Za-z][A-Za-z0-9_]*(:[A-Za-z][A-Za-z0-9_]*)+$"))}");
        Check("c5 o1: the Nyzul failure's label is demanded (assault.rytaal#nyzul_fail reaches it)", "True",
              labels.Contains(AssaultLabels.RytaalNyzulFail).ToString());
        string root = QuestsLuaRoot();
        if (root != null)
            Check("c5 o1: scripts/globals/assault/npc_handler.lua is deleted", "False",
                  File.Exists(Path.Combine(root, p.LuaFile)).ToString());
    }
}
