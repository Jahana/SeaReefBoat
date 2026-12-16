// XI.Verify.Quests -- quest rework C5 CO6 (campaign-ops-supply): the first playable campaign ops. New C# behaviour over
// CO5's merged engine, so there is no Lua text to diff; every CO6 rule is checked over the pure helpers and the op table
// directly: the client-DAT id decode (81-84 / 91-94 with the (B)=(S)+170 / (W)=(S)+340 offsets), the Playable => Id > 0
// guard (CO5 finding #1), the Offerable filter (Quartermaster giver + a live nation + a materiel pool, CO5 finding #4),
// the materiel pools and their deterministic per-char draw, and the accept -> supply -> report lifecycle with the
// EXP-at-hand-in / Notes-and-completion-at-report split. The NPC dispatch itself (the port handlers) is driven by the
// golden flows (campaignops.supply_*.flow) and the real 0x056 bytes by Campaign.Live.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.QuestContent;
using XI.QuestContent.Campaign;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC5CO6()
    {
        Console.WriteLine("\n== c5 co6: the playable supply ops (id decode, materiel, offer/supply/report) ==");
        CO6Decode();
        CO6Offerable();
        CO6Materiel();
        CO6Lifecycle();
        CO6QmGrant();
    }

    static void CO6Decode()
    {
        // the client DAT names Stock and Awe I-IV from (S) ids 81-84 and Materiel Storm I-IV from 91-94 (ruling B)
        Check("c5 co6: Stock and Awe I-IV (S) decode to ids 81-84", "81,82,83,84",
              string.Join(",", Enumerable.Range(1, 4).Select(t => CampaignOpTable.ByKey($"stock_and_awe_{t}_s").Id)));
        Check("c5 co6: Materiel Storm I/II (S) decode to ids 91/92", "91,92",
              $"{CampaignOpTable.ByKey("materiel_storm_1_s").Id},{CampaignOpTable.ByKey("materiel_storm_2_s").Id}");

        // the nation offsets: (B) = (S) + 170, (W) = (S) + 340
        Check("c5 co6: Stock and Awe I nation offsets (S 81 / B 251 / W 421)", "81,251,421",
              $"{CampaignOpTable.ByKey("stock_and_awe_1_s").Id},{CampaignOpTable.ByKey("stock_and_awe_1_b").Id}," +
              $"{CampaignOpTable.ByKey("stock_and_awe_1_w").Id}");

        // CO5 finding #1: Playable => Id > 0, so a San d'Oria op whose base id is 0 (which collides with the "no current
        // op" sentinel) is not Playable; a decoded op is
        var sentinel = CO5PlayableOp(baseId: 0, nation: CampaignNation.SanDoria);
        var decoded = CO5PlayableOp(baseId: 2, nation: CampaignNation.SanDoria);
        Check("c5 co6: Playable => Id > 0 (an id-0 San d'Oria op is not playable; a decoded op is)", "0/False,2/True",
              $"{sentinel.Id}/{sentinel.Playable},{decoded.Id}/{decoded.Playable}");

        // ById resolves a decoded op and refuses the sentinel / an undecoded id
        Check("c5 co6: ById resolves a decoded op, null for 0 and for an undecoded op",
              "stock_and_awe_2_s,null,null",
              $"{CampaignOpTable.ById(82)?.OpKey ?? "null"}," +
              $"{(CampaignOpTable.ById(0)?.OpKey ?? "null")}," +
              $"{(CampaignOpTable.ById(CampaignOp.Undecoded)?.OpKey ?? "null")}");
    }

    static void CO6Offerable()
    {
        // Offerable (CO5 finding #4): a live supply offer needs Playable + a Quartermaster giver + a live nation (S/W,
        // Bastok is a carry) + a sourced materiel pool. SaA I/II (S) and MS II (S) qualify; MS I (S) and SaA III/IV (S)
        // are Playable but have no sourced pool (documented carries); SaA I (B) is Playable but Bastok is not live; the
        // field/instanced ops are not Quartermaster givers.
        string Off(string key) => CampaignOpTable.Offerable(CampaignOpTable.ByKey(key)).ToString();
        Check("c5 co6: Offerable supply ops -- SaA I/II (S) and MS II (S) are live", "True,True,True",
              $"{Off("stock_and_awe_1_s")},{Off("stock_and_awe_2_s")},{Off("materiel_storm_2_s")}");
        Check("c5 co6: not Offerable -- MS I (S)/SaA III (S) (no pool), SaA I (B) (not live), a field op",
              "False,False,False,False",
              $"{Off("materiel_storm_1_s")},{Off("stock_and_awe_3_s")},{Off("stock_and_awe_1_b")},{Off("search_and_seizure_1_s")}");

        // OfferableFor(nation) lists exactly the live supply ops of that nation
        Check("c5 co6: OfferableFor(San d'Oria) = SaA I/II (S) + MS II (S)",
              "stock_and_awe_1_s,stock_and_awe_2_s,materiel_storm_2_s",
              string.Join(",", CampaignOpTable.OfferableFor(CampaignNation.SanDoria)
                  .Select(r => r.OpKey).OrderBy(k => k == "stock_and_awe_1_s" ? 0 : k == "stock_and_awe_2_s" ? 1 : 2)));
        Check("c5 co6: OfferableFor(Windurst) = SaA I (W) (the only (W) op with a pool)", "stock_and_awe_1_w",
              string.Join(",", CampaignOpTable.OfferableFor(CampaignNation.Windurst).Select(r => r.OpKey)));
        // Bastok has no live offer (no ops NPC placed -- the booked carry)
        Check("c5 co6: OfferableFor(Bastok) is empty (the Bastok carry)", "",
              string.Join(",", CampaignOpTable.OfferableFor(CampaignNation.Bastok).Select(r => r.OpKey)));
    }

    static void CO6Materiel()
    {
        // the captured sample draws (C5-capture-co6): SaA II (S) = sheepskin 505 x1 [R op 82]; MS II (S) = baked_apple
        // 4406 x6 [R op 92]
        var saa2 = CampaignOpMateriel.Draw("stock_and_awe_2_s", 0);
        var ms2 = CampaignOpMateriel.Draw("materiel_storm_2_s", 0);
        Check("c5 co6: SaA II (S) materiel is sheepskin 505 x1", $"{Item.Sheepskin}/1", $"{saa2.Item}/{saa2.Qty}");
        Check("c5 co6: MS II (S) materiel is baked_apple 4406 x6", $"{Item.BakedApple}/6", $"{ms2.Item}/{ms2.Qty}");

        // SaA I draws a log from the 3-entry pool, deterministic per seed (so the order and the hand-in draw the same)
        Check("c5 co6: SaA I (S) materiel draw is deterministic over the 3-log pool (seed 0/1/2)",
              $"{Item.ArrowwoodLog},{Item.AshLog},{Item.MapleLog}",
              $"{CampaignOpMateriel.Draw("stock_and_awe_1_s", 0).Item}," +
              $"{CampaignOpMateriel.Draw("stock_and_awe_1_s", 1).Item}," +
              $"{CampaignOpMateriel.Draw("stock_and_awe_1_s", 2).Item}");
        Check("c5 co6: the draw wraps the pool and is stable for a seed (seed 3 == seed 0)", "True",
              (CampaignOpMateriel.Draw("stock_and_awe_1_s", 3).Item == CampaignOpMateriel.Draw("stock_and_awe_1_s", 0).Item)
              .ToString());

        // an op with no sourced pool draws nothing (never offered live)
        var empty = CampaignOpMateriel.Draw("materiel_storm_1_s", 7);
        Check("c5 co6: an unsourced op draws item 0 / qty 0", "0/0", $"{empty.Item}/{empty.Qty}");

        // MaterielFor routes the op's key to the pool draw
        var saa1 = CampaignOpTable.ByKey("stock_and_awe_1_s");
        var mf = CampaignOpTable.MaterielFor(saa1, 1);
        Check("c5 co6: MaterielFor(op, seed) == Draw(op.OpKey, seed)", $"{Item.AshLog}/1", $"{mf.Item}/{mf.Qty}");
    }

    static void CO6Lifecycle()
    {
        var p = CampaignOpsParams.Defaults;

        // the supply lifecycle over a fake host (MS II (S), id 92, a first clear): accept spends the one credit and sets
        // the current op; report pays the notes, records the clear, sets the completion flag, and clears the slot. The
        // EXP figure the hand-in pays is ExpPaid (level-gated); the port pays it at the Quartermaster, the notes at the
        // report (the C5-capture-co6 split).
        var op = CampaignOpTable.ByKey("materiel_storm_2_s");
        var host = new CO5Host { Params = p, Nation = CampaignNation.SanDoria, CharLevel = 75, StoredCredits = 1, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 1000 };

        var accept = CampaignOps.Accept(host, op);
        Check("c5 co6: accept MS II (S) spends the credit and sets current = 92", "Accepted,92,0",
              $"{accept},{host.CurrentOp},{host.StoredCredits}");

        int expAtHandIn = CampaignOpTable.ExpPaid(op, host.CharLevel, p);
        var report = CampaignOps.Report(host, op);
        Check("c5 co6: report pays notes 1550, EXP figure 1010 is the hand-in's, clears current, records the clear",
              "True/1010/1550,0,1,1",
              $"{report.Reported}/{report.ExpPaid}/{report.NotesPaid},{host.CurrentOp}," +
              $"{(host.OpCompleted(92) ? 1 : 0)},{host.CharClears("materiel_storm_2_s")}");
        Check("c5 co6: the hand-in EXP figure equals the report's ExpPaid (one level-gated value)", "1010",
              expAtHandIn.ToString());

        // EXP is level-gated: under level 10 the hand-in pays 0 (the report's notes still land)
        Check("c5 co6: ExpPaid is 0 under level 10 for a supply op", "0",
              CampaignOpTable.ExpPaid(op, 9, p).ToString());

        // no credit -> the accept is refused and nothing is spent or set (no refund path is even reached)
        var broke = new CO5Host { Params = p, Nation = CampaignNation.SanDoria, StoredCredits = 0, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 1000 };
        var noCredit = CampaignOps.Accept(broke, CampaignOpTable.ByKey("stock_and_awe_1_s"));
        Check("c5 co6: accept with no credit -> NoCredit, current stays 0", "NoCredit,0",
              $"{noCredit},{broke.CurrentOp}");

        // first clear only: a second report of the same op re-marks the (idempotent) completion flag; the live host
        // pushes the 0x30/0x38 page once (Campaign.Live pins the real bytes)
        Check("c5 co6: the completion flag stays set after a first clear", "True", host.OpCompleted(92).ToString());
    }

    // ---- the Quartermaster order over a fake call (CO6 F3: a full bag must not lose the materiel) ------------------
    // The CO7 pattern: a QuestContextFake + a fake ILuaGlobalCall whose Facet hands the port its ICampaignOpsHost (a
    // CO5Host carrying the char's current op). This pins qm:order:full, the arm no golden flow reaches -- the harness
    // never fills a bag at the Quartermaster, so its golden waiver sits in campaignops.supply_sandoria#edges.flow -- and
    // guards the fix: the grant must respect AddItem's return so a full bag holds the op instead of losing the reward.

    sealed class CO6Fake : QuestContextFake { }

    sealed class CO6Call : ILuaGlobalCall
    {
        private readonly ICampaignOpsHost host_;
        public CO6Call(CO6Fake q, ICampaignOpsHost host) { Fake = q; host_ = host; }
        public CO6Fake Fake { get; }
        public IQuestContext Q => Fake;
        public double? Number(int position) => null;
        public int ArgCount => 4;
        public List<string> Labels { get; } = new List<string>();
        public void Reached(string label) => Labels.Add(label);
        public T Facet<T>() where T : class =>
            host_ is T t ? t : throw new InvalidOperationException("CO6Call: no " + typeof(T).Name + " facet");
    }

    // a San d'Oria char at the Quartermaster at the given step; bagHasRoom drives whether AddItem succeeds (GiveResult)
    static CO6Fake CO6QmChar(int step, bool bagHasRoom)
    {
        var f = new CO6Fake { Zone = (ushort)QC.Zone.SouthernSanDoriaS, Allegiance = (int)CampaignNation.SanDoria, GiveResult = bagHasRoom };
        f.CharVars[CampaignOpsPort.StepVar] = step;
        return f;
    }

    static ICampaignOpsHost CO6QmHost(int currentOp)
    {
        var h = new CO5Host { Params = CampaignOpsParams.Defaults, Nation = CampaignNation.SanDoria };
        h.SetCurrentOp(currentOp);
        return h;
    }

    static string CO6QmRun(Func<ILuaGlobalCall, object> fn, CO6Fake f, ICampaignOpsHost host, int csid, int option = 0)
    {
        f.Csid = csid;
        f.Option = option;
        var c = new CO6Call(f, host);
        try
        {
            object r = fn(c);
            return string.Join(" ", f.Calls) + (r == null ? "" : $" -> {r}")
                 + " | " + string.Join(",", c.Labels) + " | step=" + f.CharVars[CampaignOpsPort.StepVar];
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}: {e.Message}";
        }
    }

    static void CO6QmGrant()
    {
        int accepted = CampaignOpsPort.StepAccepted;   // 1
        var host = CO6QmHost(92);                       // Materiel Storm II (S), accepted; materiel baked_apple 4406 x6

        // happy path: a bag with room -> the materiel is granted and kept, the step advances to ordered (2)
        Check("c5 co6: QM order, bag has room -> grant baked_apple 4406 x6, advance to ordered (qm:ordered)",
              "Player.AddItem(4406,6) Player.SetCharVar([campaign]opStep,2,0) | qm:ordered | step=2",
              CO6QmRun(CampaignOpsPort.QmOnEventFinish, CO6QmChar(accepted, bagHasRoom: true), host, CampaignOpsPort.QmOrderEvent));

        // CO6 F3: a full bag -> AddItem refuses; the materiel is NOT lost and the op is NOT advanced. The char is told
        // (ITEM_CANNOT_BE_OBTAINED, the item) and the op holds at accepted (1), so a re-order works once there is room.
        Check("c5 co6: QM order, full bag -> hold at accepted, tell the char, qm:order:full (no silent loss) [waiver pin]",
              "Player.AddItem(4406,6) Text.Special(80:ITEM_CANNOT_BE_OBTAINED,4406) | qm:order:full | step=1",
              CO6QmRun(CampaignOpsPort.QmOnEventFinish, CO6QmChar(accepted, bagHasRoom: false), host, CampaignOpsPort.QmOrderEvent));

        // the hand-in (cs 203) at ordered: the level-gated EXP through the host's PayExp (its line a 0x029, as retail's
        // 371 at cs 203), not player:addExp (a 0x02D); the step advances to supplied (3)
        var handHost = new CO5Host { Params = CampaignOpsParams.Defaults, Nation = CampaignNation.SanDoria };
        handHost.SetCurrentOp(92);
        int handExp = CampaignOpTable.ExpPaid(CampaignOpTable.ById(92), handHost.CharLevel, handHost.Params);
        Check("c5 co6: QM hand-in at ordered -> EXP through PayExp (the 0x029 line), no Player.AddExp, step supplied (qm:supply)",
              $"Player.SetCharVar([campaign]opStep,3,0) | qm:supply | step=3 / {handExp} / True",
              CO6QmRun(CampaignOpsPort.QmOnEventFinish, CO6QmChar(CampaignOpsPort.StepSupplied - 1, bagHasRoom: true), handHost,
                       CampaignOpsPort.QmHandInEvent) + $" / {string.Join(",", handHost.ExpPays)} / {handExp > 0}");
    }
}
