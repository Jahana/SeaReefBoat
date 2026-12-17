// Quest rework C5 CO5 (campaign-ops-core): the Campaign Ops engine (design 5.1/5.2/5.4). The three verbs the ops NPC
// drives -- resolve credits, accept an op, abandon the current op, report a cleared op -- as pure transitions over an
// ICampaignOpsHost. The engine owns the rules (one credit per accept taken at accept with NO refund ever, Q11 (a) own
// nation, the unlock predicates, the under-level-10 no-EXP cut, the mission-log-8 writes); the host owns the state (the
// credit store, the region control, the clears, the CampaignLog and its 0x056 pushes). CO6 wires a live host to the
// Rasdinice dialogue once the Q8 ops capture pins the client op ids; CO5 proves every branch through the fake host.
namespace XI.QuestContent.Campaign
{
    // why an accept did not go through, or that it did (design 5.4; the NPC turns this into the right message/menu).
    public enum CampaignOpAcceptResult
    {
        Accepted,         // the credit was spent and the op is now the current op
        NoCredit,         // the char holds no credit (no refund path -- it simply was not spent)
        WrongNation,      // Q11 (a): the op is not this char's nation's
        Locked,           // an unlock predicate does not hold
        AlreadyActive,    // the char already has a current op (one at a time, design 5.4)
        Undecoded,        // the op's client id is not decoded yet, so it cannot be offered (design 5.4)
    }

    // the outcome of reporting a cleared op: the rewards actually paid (design 5.2). Notes are always the op's; EXP is
    // cut to 0 under MinExpLevel.
    public readonly record struct CampaignOpReportResult(bool Reported, int ExpPaid, int NotesPaid)
    {
        public static CampaignOpReportResult None => new(false, 0, 0);
    }

    public static class CampaignOps
    {
        // resolve the lazily-accrued credits to now and write the new store back; return how many the char holds.
        public static int ResolveCredits(ICampaignOpsHost host)
        {
            var (credits, epoch) = CampaignOpCredits.Resolve(
                host.Params, host.StoredCredits, host.StoredCreditEpoch, host.NowUnix, host.HasRhapsody);
            if (credits != host.StoredCredits || epoch != host.StoredCreditEpoch)
                host.SetCredits(credits, epoch);
            return credits;
        }

        // whether the char may take this op now: own nation and every unlock predicate (design 5.2). Does not consider
        // credits or the current-op slot -- Accept layers those on so the NPC can grey a locked op apart from a broke one.
        public static bool CanTake(ICampaignOpsHost host, CampaignOp op) =>
            op != null && CampaignOpTable.CanTake(op, host.Nation, host.Params, host.ControllerOf, host.ServerWideClears);

        // accept an op: spend exactly one credit (no refund) and set it as the current op. The order matters -- the id,
        // nation, unlock and current-op checks all fail WITHOUT touching the credit, and only a clean accept spends one.
        public static CampaignOpAcceptResult Accept(ICampaignOpsHost host, CampaignOp op)
        {
            if (op == null || !op.Playable) return CampaignOpAcceptResult.Undecoded;
            if (op.Nation != host.Nation) return CampaignOpAcceptResult.WrongNation;
            if (host.CurrentOp != 0) return CampaignOpAcceptResult.AlreadyActive;
            if (!CanTake(host, op)) return CampaignOpAcceptResult.Locked;

            int credits = ResolveCredits(host);
            if (!CampaignOpCredits.CanSpend(credits)) return CampaignOpAcceptResult.NoCredit;

            host.SetCredits(CampaignOpCredits.Spend(credits), host.StoredCreditEpoch); // no refund, clock keeps running
            host.SetCurrentOp(op.Id);
            return CampaignOpAcceptResult.Accepted;
        }

        // abandon the current op: clear the slot, pay nothing and refund nothing (design 5.1 "no refund ever"). Returns
        // whether there was an op to abandon.
        public static bool Abandon(ICampaignOpsHost host)
        {
            if (host.CurrentOp == 0) return false;
            host.SetCurrentOp(0);
            return true;
        }

        // report a cleared op: free the current-op slot, mark the completion flag, record the clear, and give the notes and
        // (level-gated) EXP to pay. The op must be the char's current op; otherwise nothing happens.
        public static CampaignOpReportResult Report(ICampaignOpsHost host, CampaignOp op)
        {
            if (op == null || !op.Playable) return CampaignOpReportResult.None;
            if (host.CurrentOp != op.Id) return CampaignOpReportResult.None;

            int exp = CampaignOpTable.ExpPaid(op, host.CharLevel, host.Params);
            int notes = op.NotesReward;

            // the slot freed first, then the completion: retail's pages come 0x80, then 0x30 (6 of 6 reports)
            host.SetCurrentOp(0);         // the slot is free for the next op (port 0x80)
            host.SetOpCompleted(op.Id);   // mission-log-8 completion flag + its half's page (0x30 / 0x38)
            host.AddCharClear(op.OpKey);  // char_campaign_ops clear (feeds the x16 unlocks)
            return new CampaignOpReportResult(true, exp, notes);
        }
    }
}
