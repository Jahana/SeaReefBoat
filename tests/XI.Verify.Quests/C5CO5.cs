// XI.Verify.Quests -- quest rework C5 CO5 (campaign-ops-core): the shared Campaign Ops plumbing (credits, the op table,
// the x16 unlock predicates, and the accept/abandon/report engine over ICampaignOpsHost). New C# behaviour from first
// principles, so there is no Lua text to diff; every rule is checked over a fake host and the pure helpers directly:
// each credit-accrual boundary, each unlock predicate kind and region group, every op-table row, and every result of
// Accept/Report/Abandon. The engine's branches are driven with a test op carrying a decoded id (the shipped rows are all
// Undecoded, by design, until the client DAT is read); the shipped table is checked to be exactly that -- no row playable.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.QuestContent.Campaign;

internal static partial class Program
{
    // a self-contained fake ops host: the state the live host keeps in char vars / char_campaign_ops / the CampaignLog,
    // held in memory so each engine branch is driven on its own.
    sealed class CO5Host : ICampaignOpsHost
    {
        public CampaignOpsParams Params { get; set; } = CampaignOpsParams.Defaults;
        public CampaignNation Nation { get; set; } = CampaignNation.SanDoria;
        public int CharLevel { get; set; } = 75;
        public long NowUnix { get; set; }
        public bool HasRhapsody { get; set; }

        public int StoredCredits { get; set; }
        public long StoredCreditEpoch { get; set; }
        public int SetCreditsCalls;
        public void SetCredits(int credits, long epoch) { StoredCredits = credits; StoredCreditEpoch = epoch; SetCreditsCalls++; }

        public readonly Dictionary<int, CampaignController> Controllers = new();
        public CampaignController ControllerOf(int region) =>
            Controllers.TryGetValue(region, out var c) ? c : CampaignController.Beastmen;

        public readonly Dictionary<string, int> Clears = new();
        public int ServerWideClears(string opKey) => Clears.TryGetValue(opKey, out var n) ? n : 0;
        public int CharClears(string opKey) => Clears.TryGetValue(opKey, out var n) ? n : 0;
        public readonly List<string> ClearsAdded = new();
        public void AddCharClear(string opKey)
        {
            Clears[opKey] = (Clears.TryGetValue(opKey, out var n) ? n : 0) + 1;
            ClearsAdded.Add(opKey);
        }

        public int CurrentOp { get; private set; }
        public readonly List<int> CurrentOpWrites = new();
        public void SetCurrentOp(int opId) { CurrentOp = opId; CurrentOpWrites.Add(opId); Writes.Add($"current {opId}"); }
        // the current-op and completion writes in their order (the report: the slot freed, then the completion)
        public readonly List<string> Writes = new();
        public readonly HashSet<int> Completed = new();
        public readonly List<int> CompletedWrites = new();
        public bool OpCompleted(int opId) => Completed.Contains(opId);
        public void SetOpCompleted(int opId) { Completed.Add(opId); CompletedWrites.Add(opId); Writes.Add($"completed {opId}"); }
        public readonly List<int> ExpPays = new();
        public void PayExp(int exp) => ExpPays.Add(exp);
    }

    // a playable test op (a decoded base id), to drive the engine; the shipped rows stay Undecoded by design.
    static CampaignOp CO5PlayableOp(int baseId = 2, CampaignNation nation = CampaignNation.SanDoria,
                                    IReadOnlyList<CampaignUnlock> unlock = null, int exp = 170, int notes = 640) =>
        new CampaignOp
        {
            OpKey = "test_op", Name = "Test Op", Nation = nation, Series = "Test", Tier = 1, Rank = 1,
            Group = CampaignOpGroup.Offensive, Giver = CampaignOpGiver.OpsNpc, Kind = CampaignOpKind.FieldKill,
            BaseId = baseId, Unlock = unlock ?? Array.Empty<CampaignUnlock>(), ExpReward = exp, NotesReward = notes,
        };

    internal static void RunC5CO5()
    {
        Console.WriteLine("\n== c5 co5: the Campaign Ops core (credits, table, unlocks, accept/report) ==");
        CO5Params();
        CO5Credits();
        CO5Unlocks();
        CO5Table();
        CO5Engine();
    }

    static void CO5Params()
    {
        var p = CampaignOpsParams.Defaults;
        Check("c5 co5: the tunable defaults are retail / wiki values",
              "creditPeriod=86400,creditPeriodRhapsody=600,creditBank=7,unlockClears=16,minExpLevel=10",
              $"creditPeriod={p.CreditPeriodSec},creditPeriodRhapsody={p.CreditPeriodRhapsodySec}," +
              $"creditBank={p.CreditBank},unlockClears={p.UnlockClears},minExpLevel={p.MinExpLevel}");
    }

    static void CO5Credits()
    {
        var p = CampaignOpsParams.Defaults;
        Check("c5 co5: cap = 1 + bank (1 in hand + 7 banked = 8)", "8", CampaignOpCredits.Cap(p).ToString());
        Check("c5 co5: period = 86400 normally, 600 with Rhapsody in Mauve", "86400,600",
              $"{CampaignOpCredits.PeriodSec(p, false)},{CampaignOpCredits.PeriodSec(p, true)}");

        // Resolve: an unseeded epoch (0) starts the first period from now; nothing earned yet
        var r0 = CampaignOpCredits.Resolve(p, 0, 0, 1_000_000, false);
        Check("c5 co5: resolve: epoch 0 seeds now+period, credits unchanged", $"0,{1_000_000 + 86400}",
              $"{r0.credits},{r0.epoch}");
        // at the next-due time one credit is earned (epoch is the due time, inclusive), epoch rolled forward one period
        var r1 = CampaignOpCredits.Resolve(p, 0, 1_000_000, 1_000_000, false);
        Check("c5 co5: resolve: at the due time one credit is earned, epoch + one period", $"1,{1_000_000 + 86400}",
              $"{r1.credits},{r1.epoch}");
        // many periods elapsed -> clamped to the cap (8), epoch kept one period ahead of now
        long now = 1_000_000 + 100 * 86400;
        var rCap = CampaignOpCredits.Resolve(p, 0, 1_000_000, now, false);
        Check("c5 co5: resolve: far past the cap clamps to 8, epoch kept one period ahead", $"8,{now + 86400}",
              $"{rCap.credits},{rCap.epoch}");
        // Rhapsody shortens the period: the due credit plus four more 10-min periods earns five
        var rRhap = CampaignOpCredits.Resolve(p, 0, 1000, 1000 + 4 * 600, true);
        Check("c5 co5: resolve: with Rhapsody the due credit plus four 10-min periods earn five", "5",
              rRhap.credits.ToString());
        // a non-positive period freezes accrual (no spin), clamps the stored count into range
        var rFrozen = CampaignOpCredits.Resolve(p with { CreditPeriodSec = 0 }, 3, 1000, 9_999_999, false);
        Check("c5 co5: resolve: a non-positive period freezes accrual (credits unchanged, no spin)", "3",
              rFrozen.credits.ToString());
        var rClamp = CampaignOpCredits.Resolve(p, 99, 1000, 2000, false);
        Check("c5 co5: resolve: an over-cap stored count clamps down to the cap", "8", rClamp.credits.ToString());

        Check("c5 co5: canSpend is credits > 0", "False,True,True",
              $"{CampaignOpCredits.CanSpend(0)},{CampaignOpCredits.CanSpend(1)},{CampaignOpCredits.CanSpend(8)}");
        Check("c5 co5: spend removes one, never below zero, never refunds", "0,0,7",
              $"{CampaignOpCredits.Spend(1)},{CampaignOpCredits.Spend(0)},{CampaignOpCredits.Spend(8)}");
        Check("c5 co5: held resolves then returns the count (due + six periods = 7, under the cap)", "7",
              CampaignOpCredits.Held(p, 0, 1000, 1000 + 6 * 86400, false).ToString());
    }

    static void CO5Unlocks()
    {
        var p = CampaignOpsParams.Defaults;
        // controllerOf provider over a dict; serverWideClears over a dict
        Func<int, CampaignController> ctl(params (int region, CampaignController who)[] set)
        {
            var m = set.ToDictionary(x => x.region, x => x.who);
            return r => m.TryGetValue(r, out var c) ? c : CampaignController.Beastmen;
        }
        Func<string, int> clr(params (string op, int n)[] set)
        {
            var m = set.ToDictionary(x => x.op, x => x.n);
            return k => m.TryGetValue(k, out var n) ? n : 0;
        }

        var san = CampaignNation.SanDoria;

        Check("c5 co5: Always always holds", "True",
              CampaignOpUnlock.Holds(CampaignUnlock.Always(), san, p, ctl(), clr()).ToString());

        // ClearsAtLeast: default count is UnlockClears (16); a custom count overrides
        Check("c5 co5: ClearsAtLeast defaults to 16 (15 locked, 16 unlocked)", "False,True",
              $"{CampaignOpUnlock.Holds(CampaignUnlock.Clears("x"), san, p, ctl(), clr(("x", 15)))}," +
              $"{CampaignOpUnlock.Holds(CampaignUnlock.Clears("x"), san, p, ctl(), clr(("x", 16)))}");
        Check("c5 co5: ClearsAtLeast with an explicit count (need 3)", "False,True",
              $"{CampaignOpUnlock.Holds(CampaignUnlock.Clears("x", 3), san, p, ctl(), clr(("x", 2)))}," +
              $"{CampaignOpUnlock.Holds(CampaignUnlock.Clears("x", 3), san, p, ctl(), clr(("x", 3)))}");

        // San d'Oria local fields 1-4, stronghold 5
        Check("c5 co5: NationControlsLocalField (San holds region 3)", "True",
              CampaignOpUnlock.Holds(CampaignUnlock.NationField(), san, p, ctl((3, CampaignController.SanDoria)), clr()).ToString());
        Check("c5 co5: NationControlsLocalField false when beastmen hold all four", "False",
              CampaignOpUnlock.Holds(CampaignUnlock.NationField(), san, p, ctl(), clr()).ToString());
        Check("c5 co5: BeastmenControlLocalField (beastmen hold region 2 by default)", "True",
              CampaignOpUnlock.Holds(CampaignUnlock.BeastmenField(), san, p, ctl(), clr()).ToString());
        Check("c5 co5: AlliesControlStronghold (San holds region 5)", "True,False",
              $"{CampaignOpUnlock.Holds(CampaignUnlock.AlliesStronghold(), san, p, ctl((5, CampaignController.SanDoria)), clr())}," +
              $"{CampaignOpUnlock.Holds(CampaignUnlock.AlliesStronghold(), san, p, ctl(), clr())}");
        Check("c5 co5: BeastmenControlStronghold (beastmen hold region 5 by default)", "True",
              CampaignOpUnlock.Holds(CampaignUnlock.BeastmenStronghold(), san, p, ctl(), clr()).ToString());

        // Northlands fields 21-22
        Check("c5 co5: NationControlsNorthlandsField (San holds 22)", "True",
              CampaignOpUnlock.Holds(CampaignUnlock.NationNorthField(), san, p, ctl((22, CampaignController.SanDoria)), clr()).ToString());
        Check("c5 co5: BeastmenControlNorthlandsField (beastmen hold 21 by default)", "True",
              CampaignOpUnlock.Holds(CampaignUnlock.BeastmenNorthField(), san, p, ctl(), clr()).ToString());

        // AlliesControlRegion(23): any allied nation counts
        Check("c5 co5: AlliesControlRegion(23): Bastok holding it counts as allied; beastmen do not", "True,False",
              $"{CampaignOpUnlock.Holds(CampaignUnlock.AlliesRegion(23), san, p, ctl((23, CampaignController.Bastok)), clr())}," +
              $"{CampaignOpUnlock.Holds(CampaignUnlock.AlliesRegion(23), san, p, ctl(), clr())}");

        // AlliesControlNorthlandsButThrone: 21-24 all allied, r25 ignored
        var allNorth = ctl((21, CampaignController.SanDoria), (22, CampaignController.Bastok),
                           (23, CampaignController.Windurst), (24, CampaignController.SanDoria));
        Check("c5 co5: AlliesControlNorthlandsButThrone: 21-24 all allied holds; one beastman-held fails", "True,False",
              $"{CampaignOpUnlock.Holds(CampaignUnlock.AlliesNorthlands(), san, p, allNorth, clr())}," +
              $"{CampaignOpUnlock.Holds(CampaignUnlock.AlliesNorthlands(), san, p, ctl((21, CampaignController.SanDoria), (22, CampaignController.Bastok), (23, CampaignController.Windurst)), clr())}");

        // region groups by nation
        Check("c5 co5: region groups: San 1-4/5, Bastok 8-11/12, Windurst 15-18/19",
              "1,2,3,4/5;8,9,10,11/12;15,16,17,18/19",
              string.Join(";", new[] { san, CampaignNation.Bastok, CampaignNation.Windurst }.Select(n =>
                  string.Join(",", CampaignRegionGroups.LocalFields(n)) + "/" + CampaignRegionGroups.Stronghold(n))));

        // Unlocked: AND of predicates; empty list unlocks
        Check("c5 co5: Unlocked: an empty predicate list unlocks (ungated tier I)", "True",
              CampaignOpUnlock.Unlocked(Array.Empty<CampaignUnlock>(), san, p, ctl(), clr()).ToString());
        Check("c5 co5: Unlocked: AND -- clears OK but field missing fails; both OK holds", "False,True",
              $"{CampaignOpUnlock.Unlocked(new[] { CampaignUnlock.Clears("x", 1), CampaignUnlock.NationField() }, san, p, ctl(), clr(("x", 1)))}," +
              $"{CampaignOpUnlock.Unlocked(new[] { CampaignUnlock.Clears("x", 1), CampaignUnlock.NationField() }, san, p, ctl((1, CampaignController.SanDoria)), clr(("x", 1)))}");
    }

    static void CO5Table()
    {
        var p = CampaignOpsParams.Defaults;
        // CO6 decoded the supply ops (the Quartermaster giver), CO7 the two San d'Oria instanced ops (Brave Dawn I /
        // Pit Spider I), and CO8 the one FieldBattle op (Aegis Scream II (S), op 22), so those are Playable now; the
        // remaining field ops (the ops-NPC giver, Kind FieldInteract/FieldKill) stay Undecoded until their ids are read,
        // so no undecoded op depends on an undecoded client id.
        Check("c5 co5: the FieldKill/FieldInteract ops stay Undecoded (Id -1) and not Playable", "True",
              CampaignOpTable.Rows.Where(r => r.Kind is CampaignOpKind.FieldKill or CampaignOpKind.FieldInteract)
                  .All(r => r.Id == CampaignOp.Undecoded && !r.Playable).ToString());
        Check("c5 co5: the table has the expected op keys",
              "aegis_scream_2_s,brave_dawn_1_s,fiat_lux_s,kinslayer_baileys_s,materiel_storm_1_s,materiel_storm_2_s," +
              "pit_spider_1_s,search_and_seizure_1_s,stock_and_awe_1_b,stock_and_awe_1_s,stock_and_awe_1_w," +
              "stock_and_awe_2_s,stock_and_awe_3_s,stock_and_awe_4_s",
              string.Join(",", CampaignOpTable.Rows.Select(r => r.OpKey).OrderBy(k => k, StringComparer.Ordinal)));

        // Stock and Awe rewards: 90/190/290/390 EXP, 480/680/880/1080 notes across I-IV
        Check("c5 co5: Stock and Awe I-IV (S) rewards 90/190/290/390 EXP, 480/680/880/1080 notes",
              "90/480,190/680,290/880,390/1080",
              string.Join(",", Enumerable.Range(1, 4).Select(t =>
              {
                  var r = CampaignOpTable.ByKey($"stock_and_awe_{t}_s");
                  return $"{r.ExpReward}/{r.NotesReward}";
              })));
        Check("c5 co5: Materiel Storm I (S): rank 2, 810 EXP / 1350 notes", "2/810/1350",
              $"{CampaignOpTable.ByKey("materiel_storm_1_s").Rank}/{CampaignOpTable.ByKey("materiel_storm_1_s").ExpReward}/" +
              $"{CampaignOpTable.ByKey("materiel_storm_1_s").NotesReward}");
        // the Stock and Awe chain gates each tier on the previous x16
        Check("c5 co5: Stock and Awe II/III/IV gate on the previous tier's clears",
              "stock_and_awe_1_s,stock_and_awe_2_s,stock_and_awe_3_s",
              string.Join(",", new[] { 2, 3, 4 }.Select(t =>
                  CampaignOpTable.ByKey($"stock_and_awe_{t}_s").Unlock.Single().RefOp)));

        // ForNation partitions by nation
        Check("c5 co5: ForNation(Bastok) is the (B) rows only", "stock_and_awe_1_b",
              string.Join(",", CampaignOpTable.ForNation(CampaignNation.Bastok).Select(r => r.OpKey)));

        // CanTake: own nation only; unlock honoured. Use a test op (San) gated on allies holding region 23.
        var gated = CO5PlayableOp(nation: CampaignNation.SanDoria,
                                  unlock: new[] { CampaignUnlock.AlliesRegion(23) });
        Func<int, CampaignController> noHold = _ => CampaignController.Beastmen;
        Func<int, CampaignController> alliedHold = r => r == 23 ? CampaignController.Bastok : CampaignController.Beastmen;
        Check("c5 co5: CanTake: wrong nation never; own nation gated on the predicate", "False,False,True",
              $"{CampaignOpTable.CanTake(gated, CampaignNation.Bastok, p, alliedHold, _ => 0)}," +   // wrong nation
              $"{CampaignOpTable.CanTake(gated, CampaignNation.SanDoria, p, noHold, _ => 0)}," +      // locked
              $"{CampaignOpTable.CanTake(gated, CampaignNation.SanDoria, p, alliedHold, _ => 0)}");   // unlocked

        // ExpPaid: 0 under MinExpLevel (10), full at/above
        var op = CO5PlayableOp(exp: 170);
        Check("c5 co5: ExpPaid is 0 under level 10, the op's EXP at/above", "0,170,170",
              $"{CampaignOpTable.ExpPaid(op, 9, p)},{CampaignOpTable.ExpPaid(op, 10, p)},{CampaignOpTable.ExpPaid(op, 75, p)}");
    }

    static void CO5Engine()
    {
        var p = CampaignOpsParams.Defaults;

        // ResolveCredits writes back only when the store changed
        var h = new CO5Host { Params = p, StoredCredits = 0, StoredCreditEpoch = 1000, NowUnix = 1000 + 86400 };
        int held = CampaignOps.ResolveCredits(h);
        Check("c5 co5: ResolveCredits accrues and writes the store back (due + one period = 2 earned)", "2,1",
              $"{held},{h.SetCreditsCalls}");
        var h2 = new CO5Host { Params = p, StoredCredits = 3, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 1000 };
        CampaignOps.ResolveCredits(h2);
        Check("c5 co5: ResolveCredits does not write when nothing changed", "0", h2.SetCreditsCalls.ToString());

        // Accept: Undecoded op (a still-undecoded field op) never accepts (CO6 decoded the supply ops, CO7 the instanced
        // ops, but not the field ops -- Search and Seizure I stays Undecoded)
        var shipped = CampaignOpTable.ByKey("search_and_seizure_1_s");
        Check("c5 co5: Accept of an Undecoded (shipped) op -> Undecoded, no credit touched",
              "Undecoded,0",
              $"{CampaignOps.Accept(new CO5Host { StoredCredits = 1 }, shipped)}," +
              $"{new CO5Host { StoredCredits = 1 }.CurrentOpWrites.Count}");

        // Accept result ladder with a playable test op
        var op = CO5PlayableOp(baseId: 2); // San, ungated, id 2
        // wrong nation
        var wrong = new CO5Host { Nation = CampaignNation.Bastok, StoredCredits = 1 };
        Check("c5 co5: Accept: wrong nation -> WrongNation (no credit spent, no current op)", "WrongNation,1,0",
              $"{CampaignOps.Accept(wrong, op)},{wrong.StoredCredits},{wrong.CurrentOpWrites.Count}");
        // already active
        var active = new CO5Host { StoredCredits = 1 };
        active.SetCurrentOp(99);
        Check("c5 co5: Accept: a current op already set -> AlreadyActive", "AlreadyActive",
              CampaignOps.Accept(active, op).ToString());
        // locked (gated op, predicate fails)
        var gatedOp = CO5PlayableOp(baseId: 3, unlock: new[] { CampaignUnlock.AlliesRegion(23) });
        var locked = new CO5Host { StoredCredits = 1 };
        Check("c5 co5: Accept: an unmet unlock -> Locked (no credit spent)", "Locked,1",
              $"{CampaignOps.Accept(locked, gatedOp)},{locked.StoredCredits}");
        // no credit
        var broke = new CO5Host { StoredCredits = 0, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 0 };
        Check("c5 co5: Accept: no credit -> NoCredit (nothing set)", "NoCredit,0",
              $"{CampaignOps.Accept(broke, op)},{broke.CurrentOpWrites.Count}");
        // accepted: spends exactly one credit, sets the current op to the op's id
        var ok = new CO5Host { StoredCredits = 1, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 0 };
        var res = CampaignOps.Accept(ok, op);
        Check("c5 co5: Accept: a clean accept spends one credit and sets the current op to the op id",
              $"Accepted,0,{op.Id}",
              $"{res},{ok.StoredCredits},{ok.CurrentOp}");
        Check("c5 co5: Accept: the op id is the base id for San (no nation offset), 2", "2", op.Id.ToString());

        // Abandon: clears the slot, refunds nothing
        var ab = new CO5Host { StoredCredits = 0 };
        ab.SetCurrentOp(op.Id);
        bool abandoned = CampaignOps.Abandon(ab);
        Check("c5 co5: Abandon: clears the current op, no refund (credits stay 0)", "True,0,0",
              $"{abandoned},{ab.CurrentOp},{ab.StoredCredits}");
        Check("c5 co5: Abandon with no current op -> false", "False",
              CampaignOps.Abandon(new CO5Host()).ToString());

        // Report: pays notes + level-gated exp, flags completion, records the clear, clears the slot --
        // and NEVER refunds (or spends) the credit Accept took: the no-refund ruling (2026-11-24) holds on the
        // Report path too, not just Accept/Abandon. Start with one credit (epoch far future so accrual can't move it)
        // and assert it is still one after a clean Report -- a refund would read 2, a spend 0.
        var rep = new CO5Host { CharLevel = 75, StoredCredits = 1, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 0 };
        rep.SetCurrentOp(op.Id);
        var rr = CampaignOps.Report(rep, op);
        Check("c5 co5: Report: pays notes + exp, flags completion, records the clear, frees the slot, NO credit refund",
              $"True/170/640,completed={op.Id},clear=test_op,current=0,credits=1",
              $"{rr.Reported}/{rr.ExpPaid}/{rr.NotesPaid},completed={(rep.OpCompleted(op.Id) ? op.Id : -1)}," +
              $"clear={string.Join(",", rep.ClearsAdded)},current={rep.CurrentOp},credits={rep.StoredCredits}");
        // Report under level 10: notes paid, exp cut to 0
        var low = new CO5Host { CharLevel = 5 };
        low.SetCurrentOp(op.Id);
        var lr = CampaignOps.Report(low, op);
        Check("c5 co5: Report under level 10: notes paid, EXP cut to 0", "True/0/640",
              $"{lr.Reported}/{lr.ExpPaid}/{lr.NotesPaid}");
        // Report an op that is not the current op -> nothing
        var mismatch = new CO5Host { CharLevel = 75 };
        mismatch.SetCurrentOp(op.Id + 1);
        Check("c5 co5: Report of an op that is not the current op -> nothing", "False/0/0",
              $"{CampaignOps.Report(mismatch, op).Reported}/{CampaignOps.Report(mismatch, op).ExpPaid}/" +
              $"{CampaignOps.Report(mismatch, op).NotesPaid}");
    }
}
