// Quest rework C5 CO4 (campaign-allied): the campaign medals, pure. A medal (key items 924 Bronze Ribbon of Service ..
// 943 Medal of Altana, rank 0..20 counted consecutively by AlliedSigil.GetMedalRank) carries a 30-day Earth seal; an
// Evaluation Official (Alfred, cs 315/314 [R]) runs an evaluation at most every 120 Earth hours (1 hour with Rhapsody in
// Mauve) and promotes, holds (the captured "reset my seal": same rank, a fresh 30-day seal) or demotes. Captured in
// C5-capture-20261123 F3: the seal days-left read -1187 (expired) then 30 after a status-quo re-seal. The thresholds and
// the WotG demotion floor are [A] (ops-design Q6, F10) and settings-backed. All times are Earth epoch seconds (the
// facet's SystemTime); the rank/threshold arithmetic is pure.
namespace XI.QuestContent.Campaign
{
    public enum CampaignEvalOutcome { Hold, Promote, Demote }

    public static class CampaignMedalRules
    {
        public const int MaxRank = KeyItem.MedalOfAltana - KeyItem.BronzeRibbonOfService + 1; // 20
        private const long SecondsPerDay = 86400;

        // the Earth epoch at which a seal taken now expires
        public static long SealExpiry(long now, int validDays) => now + (long)validDays * SecondsPerDay;

        // days left on a seal (negative when expired; floor toward minus infinity so -1187 reproduces, not -1186)
        public static int DaysLeft(long sealEpoch, long now)
        {
            long diff = sealEpoch - now;
            long days = diff / SecondsPerDay;
            if (diff < 0 && diff % SecondsPerDay != 0) days -= 1; // C# truncates toward zero; take the floor
            return (int)days;
        }

        public static bool MedalValid(long sealEpoch, long now) => now < sealEpoch;

        // an evaluation is due when the cooldown has elapsed (evalEpoch 0 = never evaluated = ready)
        public static bool EvalDue(long evalEpoch, long now) => now >= evalEpoch;

        // the next time an evaluation becomes due after one now
        public static long NextEvalEpoch(long now, bool hasRhapsody, in CampaignAlliedParams p)
        {
            int hours = hasRhapsody ? p.EvalHoursRhapsody : p.EvalHours;
            return now + (long)hours * 3600;
        }

        // promote when the points reach the next rank's threshold; demote when they fall below this rank's and the rank
        // is above the WotG floor; else hold. threshold(r) = promotionPoints * r, so rank r needs promotionPoints*(r+1).
        public static CampaignEvalOutcome Evaluate(int points, int rank, in CampaignAlliedParams p)
        {
            if (rank < MaxRank && points >= (long)p.PromotionPoints * (rank + 1)) return CampaignEvalOutcome.Promote;
            if (rank > 0 && rank > p.DemotionWotgFloor && points < (long)p.PromotionPoints * rank)
                return CampaignEvalOutcome.Demote;
            return CampaignEvalOutcome.Hold;
        }

        // the key item granted on a promotion from rank r (0-based medals: rank r means 924..924+r-1 held, so the next
        // is 924 + r) and removed on a demotion (the top held, 924 + r - 1)
        public static int PromotedMedal(int rank) => KeyItem.BronzeRibbonOfService + rank;
        public static int DemotedMedal(int rank) => KeyItem.BronzeRibbonOfService + rank - 1;

        // the points left after a promotion consumes one rank's worth (never negative)
        public static int PointsAfterPromotion(int points, int rank, in CampaignAlliedParams p)
        {
            long left = points - (long)p.PromotionPoints * (rank + 1);
            return left < 0 ? 0 : (int)left;
        }
    }
}
