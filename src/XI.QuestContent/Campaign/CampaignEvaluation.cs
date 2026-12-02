// Quest rework C5 CO4 (campaign-allied): the Allied Campaign evaluation pay, pure. A char who fought a campaign battle
// with Allied Tags on earns, at the battle end, EXP (paid as limit points at 99) and Allied Notes. One sample is
// captured (C5-capture-20261123 F6): score resolved to 245 EXP and notes = floor(245 * 0.5) = 122. The 0.5 ratio is
// [R]-locked; the score formula, the divisor and the EXP cap are [A] (ops-design Q6 ruling a) and live behind settings
// so a later capture retunes them with no code change. Festa (the Campaign extravaganza) doubles the pay [R-ish]; the
// player's CAMPAIGN_BONUS mod (935) adds its percent [D].
namespace XI.QuestContent.Campaign
{
    public static class CampaignEvaluation
    {
        // what a battle accrues for one char while tagged (damage/healing dealt, enhancing casts), plus the state that
        // scales the pay (the char's medal rank for the cap, Festa, the CAMPAIGN_BONUS percent)
        public readonly record struct Inputs(
            long Damage, long Healing, int EnhancingCasts, int MedalRank, bool FestaActive, int BonusPercent);

        public readonly record struct Pay(int Exp, int Notes);

        // score = damage + healing + weight * enhancingCasts  [A]
        public static long Score(in Inputs i, in CampaignAlliedParams p) =>
            i.Damage + i.Healing + (long)p.TagEnhancingWeight * i.EnhancingCasts;

        // exp cap = base + perRank * medalRank  [A]
        public static int ExpCap(int medalRank, in CampaignAlliedParams p) =>
            p.TagExpCapBase + p.TagExpCapPerRank * medalRank;

        // exp = min(floor(score / divisor), cap)  [A]; divisor <= 0 is treated as 1 so a misconfig never divides by zero
        public static int Exp(in Inputs i, in CampaignAlliedParams p)
        {
            int divisor = p.TagScoreDivisor > 0 ? p.TagScoreDivisor : 1;
            long raw = Score(i, p) / divisor;
            int cap = ExpCap(i.MedalRank, p);
            if (raw < 0) raw = 0;
            return raw > cap ? cap : (int)raw;
        }

        // notes = floor(exp * permille/1000 * festaMult * (1000 + bonusPercent)/1000)  [R: the 0.5 ratio]
        public static int Notes(int exp, bool festaActive, int bonusPercent, in CampaignAlliedParams p)
        {
            if (exp <= 0) return 0;
            long festa = festaActive ? 2 : 1;
            int bonus = bonusPercent < 0 ? 0 : bonusPercent;
            // multiply before dividing so the floor matches retail's integer pay
            long num = (long)exp * p.TagNotesPermille * festa * (1000 + bonus);
            return (int)(num / 1000 / 1000);
        }

        public static Pay Evaluate(in Inputs i, in CampaignAlliedParams p)
        {
            int exp = Exp(i, p);
            return new Pay(exp, Notes(exp, i.FestaActive, i.BonusPercent, p));
        }
    }
}
