// Waking the Colossus / Divine Interference, the instance (Nyzul Isle, instance 7702, !instance 7702), a line-for-line
// port of scripts/zones/Nyzul_Isle/instances/waking_the_colossus.lua (quest rework C5 I1). The quests Waking the
// Colossus and Divine Interference (AhtUrhgan/WakingTheColossus.cs, DivineInterference.cs) send the char here;
// Alzadaal Undersea Ruins' Runic Seal (_20m) enters through xi.instance (Lua, instance.lua's lookup row 7702, whose
// eighth event argument getInstanceName sets: 1 for Divine Interference accepted or completed, else 0).
// registryRequirements and entryRequirements alike: the Lightning Cell and Waking the Colossus' Prog 3 or more, or
// Divine Interference's (Waking's read first, Divine's only when Waking's is below 3). onInstanceCreated spawns
// Alexander; onInstanceCreatedCallback is xi.instance's, then 405's update (3 x 7) for each party member in the
// entrance zone; afterInstanceRegister: TIME_TO_COMPLETE (the limit in minutes), the cell taken, LIGHTNING_CELL_SPARKS;
// onInstanceTimeUpdate is xi.instance.updateInstanceTime with Nyzul Isle's texts. onInstanceFailure: for each char,
// MISSION_FAILED (10, 10) and 1. onInstanceProgressUpdate (Alexander's despawn adds 1: Alexander_WTC.lua) completes the
// run at 1; onInstanceComplete: for each char 1, then Waking's Prog 4 when Waking is accepted, else Divine's when
// Divine is accepted. onEventFinish (every event finish in the run, in place of Nyzul Isle's Zone.lua): the player's
// instance read first (getInstance, then getChars: a nil instance raises there), then on csid 1 each char of the run
// sent to Alzadaal Undersea Ruins at 180, -0.05, 20.
using XI.Quests;
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.NyzulIsle
{
    public sealed class WakingTheColossus : InstanceScript
    {
        public WakingTheColossus() : base(7702, "Nyzul_Isle", "waking_the_colossus") { }

        const string Waking = "WAKING_THE_COLOSSUS";
        const string Divine = "DIVINE_INTERFERENCE";
        // onEventFinish's setPos: Alzadaal Undersea Ruins, by the Runic Seal
        public const double ExitX = 180, ExitY = -0.05, ExitZ = 20;
        public const int ExitRot = 0;

        // ID.mob.<key> (zones[xi.zone.NYZUL_ISLE]); nil raises, as the Lua's use of it does
        static int MobId(IInstanceContext q, string key) =>
            q.Engine.ZoneMobId(Zone.NyzulIsle, key) ??
            throw new System.InvalidOperationException($"ID.mob.{key} is nil");

        static bool HasRequirements(IInstanceContext q) =>
            q.Player.HasKeyItem(KeyItem.LightningCell) &&
            (q.Player.QuestVar(QuestLog.AhtUrghan, Waking, "Prog") >= 3 ||
             q.Player.QuestVar(QuestLog.AhtUrghan, Divine, "Prog") >= 3);

        public override bool RegistryRequirements(IInstanceContext q) => HasRequirements(q);

        public override bool EntryRequirements(IInstanceContext q) => HasRequirements(q);

        public override void OnInstanceCreated(IInstanceContext q) =>
            q.Engine.SpawnMob(MobId(q, "ALEXANDER_WTC"), q.Instance);

        public override void OnInstanceCreatedCallback(IInstanceContext q)
        {
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

            // Kill the Nyzul Isle update spam
            foreach (var v in q.Player.Party())
            {
                if (v.ZoneId == q.Instance.EntranceZoneId)
                {
                    v.UpdateEvent(405, 3, 3, 3, 3, 3, 3, 3);
                }
            }
        }

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Player.MessageSpecial(q.Text.Id(Text.NyzulIsle.TIME_TO_COMPLETE), instance.TimeLimit / 60);

            q.Player.DelKeyItem(KeyItem.LightningCell);
            q.Player.MessageSpecial(q.Text.Id(Text.NyzulIsle.LIGHTNING_CELL_SPARKS), KeyItem.LightningCell);
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.NyzulIsle);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.NyzulIsle.MISSION_FAILED), 10, 10);
                v.StartEvent(1);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress == 1)
            {
                q.Instance.Complete();
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                v.StartEvent(1);
                if (v.QuestStatus(QuestLog.AhtUrghan, Waking) == QuestStatus.Accepted)
                {
                    v.SetQuestVar(QuestLog.AhtUrghan, Waking, "Prog", 4);
                }
                else if (v.QuestStatus(QuestLog.AhtUrghan, Divine) == QuestStatus.Accepted)
                {
                    v.SetQuestVar(QuestLog.AhtUrghan, Divine, "Prog", 4);
                }
            }
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            // instance:getChars() on a nil instance raises, as the Lua's call does
            var chars = (instance ?? throw new System.InvalidOperationException("attempt to index local 'instance'"))
                .Chars();

            if (csid == 1)
            {
                foreach (var v in chars)
                {
                    v.SetPos(ExitX, ExitY, ExitZ, ExitRot, Zone.AlzadaalUnderseaRuins);
                }
            }
        }
    }
}
