// Quest rework C5 CO5 (campaign-ops-core): Op Credits, pure (design 5.1). The store is two numbers per char --
//   credits:      how many the char holds plus the ops NPC banks (0 .. 1 + CreditBank)
//   creditEpoch:  the Earth-seconds time the NEXT credit is due
// computed lazily when the NPC is talked to: no ticking. One credit is earned per CreditPeriodSec (24 h), or per
// CreditPeriodRhapsodySec (10 min) while the char holds Rhapsody in Mauve (key item 2889). The player holds one and
// the NPC banks CreditBank (7), so the cap is 1 + CreditBank. An op costs exactly one credit, taken at accept, and
// NO REFUND is ever issued -- not on report, abandon or failure (ruled 2026-11-24, user). Nothing here persists; the
// host reads and writes the two numbers.
using System;

namespace XI.QuestContent.Campaign
{
    public static class CampaignOpCredits
    {
        // the most a char can hold: the one in hand plus the bank.
        public static int Cap(CampaignOpsParams p) => 1 + Math.Max(0, p.CreditBank);

        // the earn period now: shorter with Rhapsody in Mauve. Guarded against a zero/negative setting so Resolve never
        // spins (a non-positive period means "never earn more").
        public static int PeriodSec(CampaignOpsParams p, bool hasRhapsody)
        {
            int period = hasRhapsody ? p.CreditPeriodRhapsodySec : p.CreditPeriodSec;
            return period;
        }

        // resolve the lazily-accrued state to `now`: roll the epoch forward one period per credit earned, up to the cap.
        // Returns the new (credits, epoch). An epoch of 0 (never seeded) starts the first period from `now`. When the
        // store is already at the cap the epoch is kept one period ahead of `now` so the timer keeps running while the
        // bank is full ([A], design 5.1). A non-positive period freezes accrual (returns the input unchanged but clamps).
        public static (int credits, long epoch) Resolve(
            CampaignOpsParams p, int credits, long epoch, long now, bool hasRhapsody)
        {
            int cap = Cap(p);
            int period = PeriodSec(p, hasRhapsody);
            if (credits < 0) credits = 0;
            if (credits > cap) credits = cap;

            if (period <= 0)
                return (credits, epoch);

            if (epoch <= 0)
                epoch = now + period;

            // earn one per elapsed period until caught up or capped
            while (credits < cap && now >= epoch)
            {
                credits++;
                epoch += period;
            }

            // full bank: keep the next-due time a period ahead of now so it never sits in the past
            if (credits >= cap && now >= epoch)
                epoch = now + period;

            return (credits, epoch);
        }

        // whether the char has a credit to spend (after a Resolve).
        public static bool CanSpend(int credits) => credits > 0;

        // spend one credit at accept. Caller checks CanSpend first; this never goes below zero and never refunds. The
        // epoch is left as-is: the current earn period keeps running (a just-spent credit does not reset the clock).
        public static int Spend(int credits) => credits > 0 ? credits - 1 : 0;

        // how many whole credits the char has resolved-and-earned as of `now`, for a menu's num0 (the capture showed 7).
        public static int Held(CampaignOpsParams p, int credits, long epoch, long now, bool hasRhapsody)
        {
            var (c, _) = Resolve(p, credits, epoch, now, hasRhapsody);
            return c;
        }
    }
}
