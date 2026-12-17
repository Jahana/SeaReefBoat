// Quest rework C5 CO6 (campaign-ops-supply): the first playable campaign ops -- the Quartermaster "supply" ops the ops
// NPC (Rasdinice [S] / Emhi Tchaoryo [W]) offers and the nation's Quartermaster fulfils. A LuaGlobalPort over the merged
// CO5 engine (CampaignOps / CampaignOpTable / CampaignOpCredits) and the live ICampaignOpsHost (XI.Zone's
// LiveCampaignOps). The four thin per-NPC stubs forward here; all logic is C# (ruling C: "no Lua logic").
//
// Flow (C5-capture-co6): the ops NPC offers (cs 307) -> accept spends 1 credit and sets the current op -> the
// Quartermaster orders (cs 202: the materiel, an item and its quantity, which the char brings: nothing is given) -> the
// char trades the materiel to the Quartermaster: taken at the trade, the EXP paid, then the hand-in event (cs 203) ->
// the ops NPC report (cs 310) pays Allied Notes, sets the first-clear completion bit, and clears the current op. An
// accepted op can be abandoned at the ops NPC (cs 308, no refund). Retail (retailtap-20261125-124956): the char bought
// the sheepskin (op 82: a shop, 12:55:28) and cooked the six baked apples (op 92: 13:03-13:09) after each order, then
// traded them (12:56:51, 13:10:31), each trade's EXP line (the 0x029 371: 723, 904) at once and cs 203 after it. (CO6
// first modelled the order as a give-and-keep reward, the seam then having no trade shape: campaign-qm-trade
// (2026-12-16) added LuaGlobalShape.PlayerNpcTrade and the trade.) (B) Bastok is a booked carry -- no ops NPC is
// placed on this server.
//
// The ops NPC and Quartermaster carry NO DefaultActions entry (removed in the two zones' DefaultActions.lua): these
// stubs are the sole handler, so the multi-event flow is deterministic. A DefaultActions event would alternate with the
// stub (interaction_lookup onHandler toggles a per-NPC UseFallback localvar), shadowing a multi-event NPC on every
// other trigger -- which a 3-event ops NPC (offer/abandon/report) and a 2-event Quartermaster (order/hand-in) cannot
// tolerate. With no DefaultAction (#actions == 0) onHandler always runs the fallback stub.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Campaign
{
    public sealed class CampaignOpsPort : LuaGlobalPort
    {
        public const string Key = "campaignops";
        public const string File = "scripts/globals/campaignops.lua";

        public const int EventCancelledOption = 1 << 30;
        // the port's sub-state across the four interactions (a quest char var), ordering the two NPCs across visits:
        //   0 none       no current op (the engine owns the current op; this orders the steps)
        //   1 accepted   accepted at the ops NPC, awaiting the Quartermaster order
        //   2 ordered    the Quartermaster ordered the materiel, awaiting its trade
        //   3 supplied   the materiel traded (taken, EXP paid), awaiting the ops NPC report
        public const string StepVar = "[campaign]opStep";
        private const int StepNone = 0, StepOrdered = 2;
        // public for CO7: the Allied Ensign (CampaignOpsInstancedPort) offers entry only while an instanced op is
        // accepted, and the instance run marks it supplied on completion so the ops NPC report (above) records the clear.
        public const int StepAccepted = 1, StepSupplied = 3;
        // the ops NPC menu options: accept encodes the op id as (opId << 16) | 1; abandon is 2 (the report's finish has none).
        private const int AbandonOption = 2;

        // the retail events (C5-capture-co6), shared across nations (the supply framework is one, and the Windurst
        // events are [A] off the San d'Oria capture): the ops NPC offers at 307, prompts abandon at 308 and the report
        // at 310; the Quartermaster orders at 202 and answers the materiel's trade at 203.
        private const int OfferEvent = 307, AbandonEvent = 308, ReportEvent = 310;
        public const int QmOrderEvent = 202, QmHandInEvent = 203;

        public override string CoverageKey => Key;
        public override string LuaFile => File;

        // the enlisted ops zones and the nation each serves (the ops NPC refuses a char of another allegiance). (B)
        // Bastok is a booked carry -- its ops NPC/Quartermaster are not placed on this server, so it is not enlisted.
        private static readonly IReadOnlyDictionary<ushort, CampaignNation> Zones = new Dictionary<ushort, CampaignNation>
        {
            [QuestContent.Zone.SouthernSanDoriaS] = CampaignNation.SanDoria,
            [QuestContent.Zone.WindurstWatersS]   = CampaignNation.Windurst,
        };

        public const string
            OpsTriggerOffer = "ops:trigger:offer",
            OpsTriggerReport = "ops:trigger:report",
            OpsTriggerInProgress = "ops:trigger:in_progress",
            OpsTriggerWrongNation = "ops:trigger:wrong_nation",
            OpsAccept = "ops:accept",
            OpsAcceptRefused = "ops:accept:refused",
            OpsAcceptNoCredit = "ops:accept:no_credit",
            OpsAcceptOther = "ops:accept:other",
            OpsReport = "ops:report",
            OpsAbandon = "ops:abandon",
            OpsFinishNone = "ops:finish:none",
            OpsFinishOther = "ops:finish:other",
            QmOrder = "qm:order",
            // a talk while ordered: the order event again, naming what to bring
            QmRemind = "qm:remind",
            QmNone = "qm:none",
            QmOrdered = "qm:ordered",
            // the materiel traded while ordered: taken, the EXP paid, supplied, cs 203
            QmHandIn = "qm:handin",
            // any other trade: nothing
            QmTradeNone = "qm:trade:none",
            QmFinishNone = "qm:finish:none";

        public override IReadOnlyList<LuaGlobalFunction> Functions { get; } = new[]
        {
            new LuaGlobalFunction("xi.campaignops.opsOnTrigger", LuaGlobalShape.PlayerNpc, OpsOnTrigger),
            new LuaGlobalFunction("xi.campaignops.opsOnEventFinish", LuaGlobalShape.PlayerCsidOptionNpc, OpsOnEventFinish),
            new LuaGlobalFunction("xi.campaignops.qmOnTrigger", LuaGlobalShape.PlayerNpc, QmOnTrigger),
            new LuaGlobalFunction("xi.campaignops.qmOnTrade", LuaGlobalShape.PlayerNpcTrade, QmOnTrade),
            new LuaGlobalFunction("xi.campaignops.qmOnEventFinish", LuaGlobalShape.PlayerCsidOptionNpc, QmOnEventFinish),
        };

        public override IReadOnlyList<string> ArmLabels { get; } = new[]
        {
            OpsTriggerOffer, OpsTriggerReport, OpsTriggerInProgress, OpsTriggerWrongNation,
            OpsAccept, OpsAcceptRefused, OpsAcceptNoCredit, OpsAcceptOther, OpsReport, OpsAbandon,
            OpsFinishNone, OpsFinishOther,
            QmOrder, QmRemind, QmNone, QmOrdered, QmHandIn, QmTradeNone, QmFinishNone,
        };

        // ---- helpers ----------------------------------------------------------------------------------------------

        static ICampaignOpsHost Host(ILuaGlobalCall c) => c.Facet<ICampaignOpsHost>();
        static int Step(IQuestContext q) => q.Player.CharVar(StepVar);
        static void SetStep(IQuestContext q, int step) => q.Player.SetCharVar(StepVar, step, 0);

        // the figure the offer menu shows for num0: the credit bank size (the capture's constant 7 across every offer,
        // unchanged by accepting -- C5-capture-co6 cs 307 num0; CO5 review finding #3 "Held total-vs-bank"). Whether the
        // retail field tracks spendable credits instead is [A] (a spend-down capture is needed); CO6 shows the bank.
        static int OfferCreditFigure(ICampaignOpsHost h) => h.Params.CreditBank;

        // the accept option carries the chosen op id in the high 16 bits with the low bit set: (opId << 16) | 1
        static bool IsAccept(uint option, out int opId)
        {
            opId = (int)(option >> 16);
            return (option & 1) != 0 && opId > 0;
        }

        // ---- ops NPC (Rasdinice / Emhi Tchaoryo) ------------------------------------------------------------------

        public static object OpsOnTrigger(ILuaGlobalCall c)
        {
            var q = c.Q;
            if (!Zones.TryGetValue(q.Zone, out var nation) || q.Player.CampaignAllegiance != (int)nation)
            {
                c.Reached(OpsTriggerWrongNation);
                return null;
            }

            var host = Host(c);
            int current = host.CurrentOp;

            if (current == 0)
            {
                // the offer menu (cs 307): the client reads the op list from the DAT by rank/unlock; the port shows the
                // credit figure. num1..3 (1,0,1) are the capture's constants [A]; the rank gate is enforced on accept.
                c.Reached(OpsTriggerOffer);
                q.Player.StartEventNumbers(OfferEvent, OfferCreditFigure(host), 1, 0, 1, 0, 0, 0, 0);
            }
            else if (Step(q) == StepSupplied && CampaignOpTable.ById(current) is { Playable: true } op)
            {
                // the report (cs 310), made as the event starts: retail's pages (the op cleared, 0x80, then its
                // completion, 0x30) follow the event's 0x034 in all six captured reports, and the client finishes it
                // with option 0 (retailtap-20261123-164506 17:34:32 / 17:43:11, -20261124-190752 19:39:47,
                // -20261125-124956 12:57:01 / 13:10:41 / 13:39:02), as RD1 M3's progress saved at the event start. num0
                // is the notes paid (1155, 2340, 1332, 1085, 1266, 3786 there), num1 0, num2 the constant 100; num3 to
                // num7 vary there (num3 4 to 40, num6 5 to 15, num7 0 to 7) and are [A] 0. The notes and (an instanced op's) EXP are paid here: a supply
                // op's EXP was paid at the Quartermaster's trade and a field op's at the battle win (CO8, retail's 371
                // there), and the guard keeps them from a second pay. An unknown current op falls to the abandon event.
                c.Reached(OpsTriggerReport);
                q.Player.StartEventNumbers(ReportEvent, op.NotesReward, 0, 100, 0, 0, 0, 0, 0);
                var res = CampaignOps.Report(host, op);
                if (res.Reported)
                {
                    if (res.NotesPaid > 0) q.Player.AddCurrency(AlliedSigil.AlliedNotes, res.NotesPaid);
                    if (res.ExpPaid > 0 && CampaignOpTable.OfferableInstanced(op)) host.PayExp(res.ExpPaid);
                    SetStep(q, StepNone);
                    c.Reached(OpsReport);
                }
            }
            else
            {
                // an op is accepted but not yet supplied: the ops NPC offers to abandon it (cs 308)
                c.Reached(OpsTriggerInProgress);
                q.Player.StartEventNumbers(AbandonEvent, current, 0, 0, 0, 0, 0, 0, 0);
            }
            return null;
        }

        public static object OpsOnEventFinish(ILuaGlobalCall c)
        {
            var q = c.Q;
            uint option = unchecked((uint)q.Option);
            if (!Zones.TryGetValue(q.Zone, out var nation) || option == EventCancelledOption)
            {
                c.Reached(OpsFinishNone);
                return null;
            }

            var host = Host(c);

            // the report was made as cs 310 started (OpsOnTrigger): its finish changes nothing, whatever the option
            if (q.Csid == ReportEvent)
            {
                c.Reached(OpsFinishNone);
                return null;
            }

            if (q.Csid == AbandonEvent)
            {
                if (option == AbandonOption && host.CurrentOp != 0 && CampaignOps.Abandon(host))
                {
                    // no refund (ruled 2026-11-24): Abandon clears the current op; the spent credit is not returned
                    SetStep(q, StepNone);
                    c.Reached(OpsAbandon);
                }
                else c.Reached(OpsFinishNone);
                return null;
            }

            if (q.Csid == OfferEvent)
            {
                if (IsAccept(option, out int opId))
                {
                    var op = CampaignOpTable.ById(opId);
                    // the port enforces the medal-rank gate the client menu applies; the engine does the rest. CO7: the
                    // ops NPC accepts an instanced op (CampaignOpsInstancedPort then starts its run at the Allied Ensign)
                    // exactly as it accepts a supply op -- same accept option, same credit spend, same abandon/report.
                    // CO8: a field op (CampaignOpTable.OfferableField) is accepted the same way too -- its middle step is
                    // winning a campaign battle (CampaignOpsField marks it supplied), then this NPC reports it.
                    if (op == null || op.Nation != nation ||
                        !(CampaignOpTable.Offerable(op) || CampaignOpTable.OfferableInstanced(op) ||
                          CampaignOpTable.OfferableField(op)) ||
                        AlliedSigil.GetMedalRank(q) < op.Rank)
                    {
                        c.Reached(OpsAcceptRefused);
                        return null;
                    }
                    switch (CampaignOps.Accept(host, op))
                    {
                        case CampaignOpAcceptResult.Accepted: SetStep(q, StepAccepted); c.Reached(OpsAccept); break;
                        case CampaignOpAcceptResult.NoCredit: c.Reached(OpsAcceptNoCredit); break;
                        default: c.Reached(OpsAcceptOther); break;
                    }
                }
                else c.Reached(OpsFinishOther);
                return null;
            }

            c.Reached(OpsFinishNone);
            return null;
        }

        // ---- Quartermaster --------------------------------------------------------------------------------------

        public static object QmOnTrigger(ILuaGlobalCall c)
        {
            var q = c.Q;
            if (!Zones.ContainsKey(q.Zone))
            {
                c.Reached(QmNone);
                return null;
            }

            var host = Host(c);
            var op = host.CurrentOp != 0 ? CampaignOpTable.ById(host.CurrentOp) : null;
            if (op == null || !CampaignOpTable.Offerable(op))
            {
                c.Reached(QmNone);
                return null;
            }

            int step = Step(q);
            if (step == StepAccepted || step == StepOrdered)
            {
                // the order (cs 202): the materiel is a per-char draw seeded by the char id, so the order and the trade
                // name the same item. num shape is [op] [item] [0] [qty] (C5-capture-co6). While ordered a talk plays it
                // again, naming what to bring ([A]: the capture has no talk while ordered); its finish changes nothing.
                var mat = CampaignOpTable.MaterielFor(op, q.Player.Id);
                c.Reached(step == StepAccepted ? QmOrder : QmRemind);
                q.Player.StartEventNumbers(QmOrderEvent, op.Id, mat.Item, 0, mat.Qty, 0, 0, 0, 0);
            }
            else c.Reached(QmNone);
            return null;
        }

        // the hand-in: a trade of the ordered materiel and nothing else, while ordered. Retail pays the EXP at the trade,
        // its 0x029 371 line first, then the materiel's removal (0x01E), then cs 203 (retailtap-20261125-124956 12:56:51:
        // sheepskin x1, 723; 13:10:31: baked apple x6, 904), the materiel taken at the trade as RD1 M2's trades; cs 203's
        // finish then changes nothing. Any other trade does nothing [A]: retail answered an X-Potion +3 (12:56:40, not the materiel) with a
        // cs 203 of other numbers (75, 18, 1, 0 against 386, 105, 1, 0), kept the item and paid nothing.
        public static object QmOnTrade(ILuaGlobalCall c)
        {
            var q = c.Q;
            if (!Zones.ContainsKey(q.Zone))
            {
                c.Reached(QmTradeNone);
                return null;
            }

            var host = Host(c);
            var op = host.CurrentOp != 0 ? CampaignOpTable.ById(host.CurrentOp) : null;
            var mat = op != null && CampaignOpTable.Offerable(op) && Step(q) == StepOrdered
                ? CampaignOpTable.MaterielFor(op, q.Player.Id) : default;
            if (mat.Item <= 0 || mat.Qty <= 0 || !q.Trade.HasExactly((mat.Item, mat.Qty)))
            {
                c.Reached(QmTradeNone);
                return null;
            }

            int exp = CampaignOpTable.ExpPaid(op, host.CharLevel, host.Params);
            if (exp > 0) host.PayExp(exp);
            q.Trade.Confirm();
            SetStep(q, StepSupplied);
            c.Reached(QmHandIn);
            // the reward values are [A] (separate packets in the capture); num0 is the op id
            q.Player.StartEventNumbers(QmHandInEvent, op.Id, 0, 0, 0, 0, 0, 0, 0);
            return null;
        }

        public static object QmOnEventFinish(ILuaGlobalCall c)
        {
            var q = c.Q;
            uint option = unchecked((uint)q.Option);
            if (!Zones.ContainsKey(q.Zone) || option == EventCancelledOption)
            {
                c.Reached(QmFinishNone);
                return null;
            }

            var host = Host(c);
            var op = host.CurrentOp != 0 ? CampaignOpTable.ById(host.CurrentOp) : null;
            if (op == null || !CampaignOpTable.Offerable(op))
            {
                c.Reached(QmFinishNone);
                return null;
            }

            if (q.Csid == QmOrderEvent && Step(q) == StepAccepted)
            {
                // the order: nothing is given (the char brings the materiel), then await its trade
                SetStep(q, StepOrdered);
                c.Reached(QmOrdered);
            }
            else c.Reached(QmFinishNone);
            return null;
        }
    }
}
