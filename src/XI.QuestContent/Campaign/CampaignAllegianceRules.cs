// Quest rework C5 CO4 (campaign-allied): realignment, pure. A char's campaign allegiance is set by the initiation quests
// (Steamed Rams and the like, other increments); switching it later has a cost (CO4-design section 5, ops-design model):
// realigning to a nation the char has joined before costs 300 Allied Notes [W]; rejoining a nation the char has *left*
// costs two medal ranks [W]. A first-time join is free. The mask bits are the nations 1 San d'Oria / 2 Bastok / 3
// Windurst (bit n set = that nation). The rule is defined and tested here; the NPC wiring that spends the notes and docks
// the ranks at an initiation NPC is a carry (the initiation quests live elsewhere), but CO5+ and that later port reuse
// this.
namespace XI.QuestContent.Campaign
{
    public static class CampaignAllegianceRules
    {
        public readonly record struct RealignCost(int Notes, int MedalRankPenalty);

        public static int Bit(int nation) => nation >= 1 && nation <= 3 ? 1 << nation : 0;

        // the cost to take `target` as the new allegiance, given the nations joined before and the nations left
        public static RealignCost CostToJoin(int target, int joinedBeforeMask, int hasLeftMask, in CampaignAlliedParams p)
        {
            int bit = Bit(target);
            if (bit == 0) return new RealignCost(0, 0);
            bool left = (hasLeftMask & bit) != 0;
            if (left) return new RealignCost(p.RealignNotes, 2);        // rejoining a nation left: notes + two ranks
            bool joinedBefore = (joinedBeforeMask & bit) != 0;
            if (joinedBefore) return new RealignCost(p.RealignNotes, 0); // realigning to one joined before: notes only
            return new RealignCost(0, 0);                                // a first-time join is free
        }
    }
}
