// Brave Dawn I (S), the San d'Oria military-training instanced op (quest rework C5 CO7; CampaignOp "brave_dawn_1_s",
// op 61, instance_list 8603). A CampaignInstanceOp run in Everbloom Hollow: the Allied Ensign starts it once the char
// has accepted the op at Rasdinice; the run completes on the objective time-gate and plays the cs 10000 result the
// capture's first run carried (C5-capture-co7 RUN1, L84: num 500 146932096 384; the two u32 reappear in the cs 309
// Rasdinice report). RUN1 auto-fired its result with no examine step, which the time-gate models directly.
namespace XI.QuestContent.Instances.EverbloomHollow
{
    public sealed class BraveDawnI : CampaignInstanceOp
    {
        public BraveDawnI() : base(8603, "brave_dawn_i") { }

        // [A] a plausible clear time for a tier-I training run; the real objective (a kill) is a carry
        protected override int ObjectiveSeconds => 300;

        // C5-capture-co7 RUN1 L84: cs 10000 num 500 146932096 384 [R]
        protected override double ResultArg0 => 500;
        protected override double ResultArg1 => 146932096;
        protected override double ResultArg2 => 384;
    }
}
