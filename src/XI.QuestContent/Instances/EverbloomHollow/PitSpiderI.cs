// Pit Spider I (S), the San d'Oria offensive instanced op (quest rework C5 CO7; CampaignOp "pit_spider_1_s", op 11,
// instance_list 8604). A CampaignInstanceOp run in Everbloom Hollow: the Allied Ensign starts it once the char has
// accepted the op at Rasdinice; the run completes on the objective time-gate and plays the cs 10000 result the
// capture's second run carried (C5-capture-co7 RUN2, L142/143: num 300 2550 67066, sent twice). RUN2's real objective
// was examining TwilightAureola (cs 1) before the result -- [A] the time-gate stands in for that examine step.
namespace XI.QuestContent.Instances.EverbloomHollow
{
    public sealed class PitSpiderI : CampaignInstanceOp
    {
        public PitSpiderI() : base(8604, "pit_spider_i") { }

        // [A] a plausible clear time; the real objective (examine TwilightAureola / a kill) is a carry
        protected override int ObjectiveSeconds => 300;

        // C5-capture-co7 RUN2 L142/143: cs 10000 num 300 2550 67066 [R]
        protected override double ResultArg0 => 300;
        protected override double ResultArg1 => 2550;
        protected override double ResultArg2 => 67066;
    }
}
