// XI.Verify.Quests -- quest rework C5 CO8 (campaign-ops-field): the campaign field ops. New C# behaviour over CO5's
// merged engine, CO6's op table / ops-NPC port and CO7's instanced ops, so there is no Lua text to diff; every CO8
// rule is checked over the pure helpers and the port directly. This first commit ships one op whose full success
// lifecycle is captured -- Aegis Scream II (S) (op 22, a defensive field op; C5-capture-20261124 F2): the op-22 decode
// (Playable, FieldBattle, Defensive, rank 4 [A], notes 1332 [R], exp 888 [R]), the OfferableField filter (disjoint from
// the Quartermaster's Offerable and the Allied Ensign's OfferableInstanced), the CompletesOnWin theatre-match matrix,
// the ops-NPC accept gate admitting the field op, and the report paying the notes with no EXP. The one new live glue --
// the battle-win step flip and EXP pay in XI.Zone's LiveBattleHost (CampaignAwardTaggedChars) -- needs real players in a
// real campaign fight, so it is harness-unreachable: its decisions are CampaignOpsField.CompletesOnWin and
// CampaignOpTable.ExpPaid, pinned here, and the flip and pay themselves are waived exactly as the CO3 battle path and
// the CO7 instance hooks are.
using System;
using System.Linq;
using System.Collections.Generic;
using XI.QuestContent.Campaign;
using XI.Quests.Authoring;
using QC = XI.QuestContent;

internal static partial class Program
{
    internal static void RunC5CO8()
    {
        Console.WriteLine("\n== c5 co8: the campaign field ops (op 22 decode, OfferableField, CompletesOnWin, accept/report) ==");
        CO8Decode();
        CO8OfferableField();
        CO8CompletesOnWin();
        CO8PortLifecycle();
    }

    static void CO8Decode()
    {
        // Aegis Scream II (S) carries the capture's op id (22) and reward (1332 Allied Notes), sits at a defensive
        // theatre, and is a FieldBattle op -- a field op completed by winning a campaign battle, not a hand-in or a run
        var op = CampaignOpTable.ByKey("aegis_scream_2_s");

        Check("c5 co8: Aegis Scream II (S) = op 22, San d'Oria, FieldBattle, Defensive, Playable",
              "22/SanDoria/FieldBattle/Defensive/True",
              $"{op.Id}/{op.Nation}/{op.Kind}/{op.Group}/{op.Playable}");
        Check("c5 co8: rank 4 [A], notes 1332 [R], exp 888 [R], no instance (field ops bind to no run)",
              "4/1332/888/0",
              $"{op.Rank}/{op.NotesReward}/{op.ExpReward}/{op.InstanceId}");

        // ById(22) resolves it; ops-NPC given (the ops NPC offers and reports it, as for supply/instanced ops)
        Check("c5 co8: ById(22) is Aegis Scream II (S), OpsNpc-given", "aegis_scream_2_s/OpsNpc",
              $"{CampaignOpTable.ById(22)?.OpKey ?? "null"}/{op.Giver}");

        // the op is neither a Quartermaster supply op (Offerable) nor an Allied Ensign instanced op (OfferableInstanced):
        // it is only a field op (OfferableField). The three filters are disjoint.
        Check("c5 co8: op 22 is OfferableField only -- not Offerable, not OfferableInstanced",
              "False/False/True",
              $"{CampaignOpTable.Offerable(op)}/{CampaignOpTable.OfferableInstanced(op)}/{CampaignOpTable.OfferableField(op)}");

        // the EXP the battle win pays (CampaignAwardTaggedChars, after the step flip): retail's 371 888 right after msg
        // 7636 (retailtap-20261124-190752 19:38:13, a level 99 char); level-gated as every op's EXP (none under
        // MinExpLevel 10)
        Check("c5 co8: the win pays ExpPaid -- 888 at 99 and at 10, 0 at 9 (MinExpLevel)", "888/888/0",
              $"{CampaignOpTable.ExpPaid(op, 99, CampaignOpsParams.Defaults)}/" +
              $"{CampaignOpTable.ExpPaid(op, 10, CampaignOpsParams.Defaults)}/" +
              $"{CampaignOpTable.ExpPaid(op, 9, CampaignOpsParams.Defaults)}");
    }

    static void CO8OfferableField()
    {
        string Field(string key) => CampaignOpTable.OfferableField(CampaignOpTable.ByKey(key)).ToString();

        // OfferableField: an ops-NPC FieldBattle op of a live field nation. Aegis Scream II (S) qualifies; a supply op
        // (Quartermaster giver), an instanced op (Instanced kind), and the undecoded FieldKill/FieldInteract rows (not
        // Playable -- BaseId Undecoded) do not.
        Check("c5 co8: OfferableField -- Aegis Scream II (S) is live", "True", Field("aegis_scream_2_s"));
        Check("c5 co8: not OfferableField -- a supply op, an instanced op, a field-kill op, a field-interact op",
              "False,False,False,False",
              $"{Field("stock_and_awe_1_s")},{Field("brave_dawn_1_s")},{Field("kinslayer_baileys_s")},{Field("search_and_seizure_1_s")}");

        // the field-kill / field-interact rows are carries (BaseId Undecoded -> not Playable), so OfferableField is false
        // for them even though their Kind is a field kind -- nothing offers them until their op ids are captured
        Check("c5 co8: the FieldKill/FieldInteract carries are not Playable (op id undecoded)", "False,False",
              $"{CampaignOpTable.ByKey("kinslayer_baileys_s").Playable},{CampaignOpTable.ByKey("search_and_seizure_1_s").Playable}");

        // OfferableFieldFor(nation): San d'Oria lists exactly Aegis Scream II (S); Bastok and Windurst are empty carries
        // (no ops NPC placed -- their field ops await the nation being added to LiveFieldNations)
        Check("c5 co8: OfferableFieldFor(San d'Oria) = Aegis Scream II (S)", "aegis_scream_2_s",
              string.Join(",", CampaignOpTable.OfferableFieldFor(CampaignNation.SanDoria).Select(r => r.OpKey)));
        Check("c5 co8: OfferableFieldFor(Bastok) / (Windurst) are empty (the nation carries)", "|",
              string.Join(",", CampaignOpTable.OfferableFieldFor(CampaignNation.Bastok).Select(r => r.OpKey)) + "|" +
              string.Join(",", CampaignOpTable.OfferableFieldFor(CampaignNation.Windurst).Select(r => r.OpKey)));
    }

    static void CO8CompletesOnWin()
    {
        // CompletesOnWin(op, defensiveBattle): a playable FieldBattle op completes on a won battle of its own theatre --
        // a Defensive op <-> a defensive win, an Offensive op <-> an offensive win -- and on nothing else.
        var aegis = CampaignOpTable.ByKey("aegis_scream_2_s");   // Defensive FieldBattle, Playable

        Check("c5 co8: Aegis Scream II (defensive) completes on a defensive win, not an offensive win", "True,False",
              $"{CampaignOpsField.CompletesOnWin(aegis, true)},{CampaignOpsField.CompletesOnWin(aegis, false)}");

        // an offensive FieldBattle op would complete on an offensive win only (theatre match); build a bare offensive
        // field op to pin the mirror arm without inventing a table row
        var offensive = new CampaignOp
        {
            OpKey = "co8_offensive_probe", Name = "probe", Nation = CampaignNation.SanDoria, Series = "probe",
            Tier = 1, Rank = 1, Group = CampaignOpGroup.Offensive, Giver = CampaignOpGiver.OpsNpc,
            Kind = CampaignOpKind.FieldBattle, BaseId = 7, Unlock = Array.Empty<CampaignUnlock>(),
            ExpReward = 0, NotesReward = 1,
        };
        Check("c5 co8: an offensive field op completes on an offensive win, not a defensive win", "True,False",
              $"{CampaignOpsField.CompletesOnWin(offensive, false)},{CampaignOpsField.CompletesOnWin(offensive, true)}");

        // a non-FieldBattle op never completes this way, whatever the battle: a supply op, an instanced op, a field-kill
        // op, and null all return false for either kind -- a campaign win never touches them
        var supply = CampaignOpTable.ByKey("stock_and_awe_1_s");
        var instanced = CampaignOpTable.ByKey("brave_dawn_1_s");
        var fieldKill = CampaignOpTable.ByKey("kinslayer_baileys_s");
        Check("c5 co8: a supply / instanced / field-kill op and null never complete on any win",
              "False,False,False,False",
              $"{CompletesEither(supply)},{CompletesEither(instanced)},{CompletesEither(fieldKill)},{CompletesEither(null)}");

        // a non-playable FieldBattle row (op id undecoded) is not completable either -- guards against a future carry row
        var carry = new CampaignOp
        {
            OpKey = "co8_carry_probe", Name = "carry", Nation = CampaignNation.SanDoria, Series = "carry",
            Tier = 1, Rank = 1, Group = CampaignOpGroup.Defensive, Giver = CampaignOpGiver.OpsNpc,
            Kind = CampaignOpKind.FieldBattle, BaseId = CampaignOp.Undecoded, Unlock = Array.Empty<CampaignUnlock>(),
        };
        Check("c5 co8: a non-playable FieldBattle carry (op id undecoded) never completes", "False/False",
              $"{carry.Playable}/{CompletesEither(carry)}");
    }

    // true if the op completes on EITHER a defensive or an offensive win (so "False" means no win of any theatre counts)
    static bool CompletesEither(CampaignOp op) =>
        CampaignOpsField.CompletesOnWin(op, true) || CampaignOpsField.CompletesOnWin(op, false);

    // ---- the ops NPC (CampaignOpsPort) over a fake call ----------------------------------------------------------
    // The same pattern as CO7: a QuestContextFake, a fake ILuaGlobalCall whose Facet gives the port its ICampaignOpsHost
    // (a CO5Host carrying the char's current op). CO8 adds one thing to the port -- the accept gate (OfferEvent) admits
    // a field op -- so these drives pin that the ops NPC accepts op 22 the same way it accepts a supply/instanced op,
    // and that the existing report path pays the field op's notes and NO EXP (the EXP guard stays OfferableInstanced).

    sealed class CO8Fake : QuestContextFake { }

    sealed class CO8Call : ILuaGlobalCall
    {
        private readonly ICampaignOpsHost host_;
        public CO8Call(CO8Fake q, ICampaignOpsHost host) { Fake = q; host_ = host; }
        public CO8Fake Fake { get; }
        public IQuestContext Q => Fake;
        public double? Number(int position) => null;
        public int ArgCount => 4;
        public List<string> Labels { get; } = new List<string>();
        public void Reached(string label) => Labels.Add(label);
        public T Facet<T>() where T : class =>
            host_ is T t ? t : throw new InvalidOperationException("CO8Call: no " + typeof(T).Name + " facet");
    }

    // a char at the San d'Oria [S] ops NPC (Rasdinice), San d'Oria allegiance, holding the first `medalRank` ribbons
    static CO8Fake CO8OpsChar(int medalRank, int step = 0)
    {
        var f = new CO8Fake
        {
            Zone = (ushort)QC.Zone.SouthernSanDoriaS,
            Allegiance = (int)CampaignNation.SanDoria,
        };
        for (int i = 0; i < medalRank; i++) f.KeyItems[QC.KeyItem.BronzeRibbonOfService + i] = true;
        f.CharVars[CampaignOpsPort.StepVar] = step;
        return f;
    }

    static CO5Host CO8OpsHost(int currentOp = 0, int credits = 1)
    {
        var h = new CO5Host
        {
            Params = CampaignOpsParams.Defaults, Nation = CampaignNation.SanDoria, CharLevel = 75,
            StoredCredits = credits, StoredCreditEpoch = long.MaxValue / 2, NowUnix = 1000,
        };
        if (currentOp != 0) h.SetCurrentOp(currentOp);
        return h;
    }

    static string CO8Run(CO8Fake f, CO5Host host, int csid, int option)
    {
        f.Csid = csid;
        f.Option = option;
        var c = new CO8Call(f, host);
        try
        {
            CampaignOpsPort.OpsOnEventFinish(c);
            return string.Join(" ", f.Calls) + " | " + string.Join(",", c.Labels);
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}: {e.Message}";
        }
    }

    // a talk to the ops NPC (OpsOnTrigger): the report is made there, as its cs 310 starts (retail's order)
    static string CO8Talk(CO8Fake f, CO5Host host)
    {
        var c = new CO8Call(f, host);
        try
        {
            CampaignOpsPort.OpsOnTrigger(c);
            return string.Join(" ", f.Calls) + " | " + string.Join(",", c.Labels);
        }
        catch (Exception e)
        {
            return $"threw {e.GetType().Name}: {e.Message}";
        }
    }

    static void CO8PortLifecycle()
    {
        int accept = (22 << 16) | 1;                 // the capture's accept option for op 22 (0x160001 = 1441793)
        int offer = 307, report = 310;               // CampaignOpsPort OfferEvent / ReportEvent

        // --- accept: a rank-4 San d'Oria char accepts op 22 at the ops NPC exactly as a supply/instanced op -- the one
        // credit spent, the current op set, [campaign]opStep -> accepted (1). This is the only new port behaviour. ---
        var f = CO8OpsChar(medalRank: 4);
        var host = CO8OpsHost();
        Check("c5 co8: ops accept op 22 (rank 4 met): OpsAccept, current = 22, step accepted, credit spent",
              $"Player.SetCharVar({CampaignOpsPort.StepVar},{CampaignOpsPort.StepAccepted},0) | ops:accept / 22,{CampaignOpsPort.StepAccepted},0",
              CO8Run(f, host, offer, accept) + $" / {host.CurrentOp},{f.CharVar(CampaignOpsPort.StepVar)},{host.StoredCredits}");

        // below the rank gate (rank 3 < 4): the ops NPC refuses, nothing spent or set -- the gate is the port's
        var fLow = CO8OpsChar(medalRank: 3);
        var hostLow = CO8OpsHost();
        Check("c5 co8: ops accept op 22 below rank (rank 3): refused, current stays 0, no step, credit kept",
              $" | ops:accept:refused / 0,0,1",
              CO8Run(fLow, hostLow, offer, accept) + $" / {hostLow.CurrentOp},{fLow.CharVar(CampaignOpsPort.StepVar)},{hostLow.StoredCredits}");

        // --- report: once the (harness-unreachable) battle win has flipped the step to supplied, a talk to the ops NPC
        // starts the report event 310 (num0 the notes 1332, num2 100) and makes the report as it starts, as retail: the
        // current op cleared, then the completion, the 1332 Allied Notes paid and NO EXP (the win paid it; the report EXP
        // guard stays OfferableInstanced-only, and a field op is not OfferableInstanced). This is CO6's report path. ---
        var fr = CO8OpsChar(medalRank: 4, step: CampaignOpsPort.StepSupplied);
        var hostr = CO8OpsHost(currentOp: 22);
        string rep = CO8Talk(fr, hostr);
        Check("c5 co8: ops talk at step supplied: cs 310 (notes 1332, 0, 100), the report made as it starts -- 1332 Allied Notes, NO AddExp, current cleared, then the completion",
              $"Player.StartEvent(310,1332,0,100,0,0,0,0,0) Player.AddCurrency({AlliedSigil.AlliedNotes},1332) Player.SetCharVar({CampaignOpsPort.StepVar},0,0) | ops:trigger:report,ops:report / 0,1332 / current 22,current 0,completed 22",
              rep + $" / {hostr.CurrentOp},{fr.Currency(AlliedSigil.AlliedNotes)} / {string.Join(",", hostr.Writes)}");
        Check("c5 co8: the report paid no EXP (the win paid it; the guard stays OfferableInstanced)", "False/0",
              $"{fr.Calls.Any(x => x.StartsWith("Player.AddExp"))}/{hostr.ExpPays.Count}");
        // the report's finish changes nothing, whatever its option (retail's client finishes cs 310 with 0)
        int frCalls = fr.Calls.Count;
        Check("c5 co8: the report's finish (option 0, and 1) changes nothing", "ops:finish:none/ops:finish:none/0/1332",
              $"{CO8Run(fr, hostr, report, 0).Split(" | ").Last()}/{CO8Run(fr, hostr, report, 1).Split(" | ").Last()}/" +
              $"{fr.Calls.Count - frCalls}/{fr.Currency(AlliedSigil.AlliedNotes)}");

        // an instanced op's report (CO7: Brave Dawn I, op 61, no Quartermaster) pays its EXP here, through the host's
        // PayExp (its line a 0x029, as retail's 371 at Everbloom Hollow's cs 10000), not player:addExp
        var fi = CO8OpsChar(medalRank: 4, step: CampaignOpsPort.StepSupplied);
        var hosti = CO8OpsHost(currentOp: 61);
        int instExp = CampaignOpTable.ExpPaid(CampaignOpTable.ById(61), hosti.CharLevel, hosti.Params);
        string repi = CO8Talk(fi, hosti);
        Check("c5 co8: an instanced op's report (61) pays its EXP through PayExp, no Player.AddExp",
              $"ops:trigger:report,ops:report / {instExp} / False / True",
              $"{repi.Split(" | ").Last()} / {string.Join(",", hosti.ExpPays)} / {fi.Calls.Any(x => x.StartsWith("Player.AddExp"))} / {instExp > 0}");

        // step supplied but the current op unknown (no table row): no report; the talk falls to the abandon event 308
        // with the current op, and its abandon clears it -- the char is not stuck
        var fu = CO8OpsChar(medalRank: 4, step: CampaignOpsPort.StepSupplied);
        var hostu = CO8OpsHost(currentOp: 9999, credits: 0);
        string tu = CO8Talk(fu, hostu);
        Check("c5 co8: a talk at step supplied with an unknown current op: no report, the abandon event 308; its abandon clears it",
              $"Player.StartEvent(308,9999,0,0,0,0,0,0,0) | ops:trigger:in_progress / Player.SetCharVar({CampaignOpsPort.StepVar},0,0) | ops:abandon / 0,0,0",
              tu + " / " + CO8Run(new CO8Fake { Zone = fu.Zone, Allegiance = fu.Allegiance }, hostu, 308, 2) +
              $" / {hostu.CurrentOp},{fu.Currency(AlliedSigil.AlliedNotes)},{hostu.CompletedWrites.Count}");

        // abandon leaves no refund (ruling 2026-11-24): an accepted field op is abandoned like any op; the credit is
        // gone. Drive the abandon event (308) with the abandon option (2).
        var fa = CO8OpsChar(medalRank: 4, step: CampaignOpsPort.StepAccepted);
        var hosta = CO8OpsHost(currentOp: 22, credits: 0);     // the credit was already spent at accept
        Check("c5 co8: ops abandon op 22: OpsAbandon, current cleared, step cleared, no refund (credits stay 0)",
              $"Player.SetCharVar({CampaignOpsPort.StepVar},0,0) | ops:abandon / 0,0",
              CO8Run(fa, hosta, 308, 2) + $" / {hosta.CurrentOp},{hosta.StoredCredits}");
    }
}
