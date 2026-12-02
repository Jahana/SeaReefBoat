// Against All Odds, the instance (The Ashu Talif, instance 6001, !instance 6001), a line-for-line port of
// scripts/zones/The_Ashu_Talif/instances/against_all_odds.lua (quest rework C5 I1). The Corsair's quest Against All
// Odds (AhtUrhgan/AgainstAllOdds.cs) sends the char here; Arrapago Reef's Cutter enters through xi.instance (Lua,
// instance.lua's lookup row 6001, after The Black Coffin's row 6000). registryRequirements: the Life Float, the quest
// accepted and its Prog 1; entryRequirements: true (a TODO in the Lua). onInstanceCreated spawns Gowam and Yazquhl;
// onInstanceCreatedCallback is xi.instance's; afterInstanceRegister: the float fades (FADES_INTO_NOTHINGNESS) and is
// taken, TIME_TO_COMPLETE (the limit in minutes); onInstanceTimeUpdate is xi.instance.updateInstanceTime with The Ashu
// Talif's texts. onInstanceFailure: for each char, MISSION_FAILED (10, 10) and 102. onInstanceProgressUpdate (Gowam's
// and Yazquhl's deaths add 1 each) completes the run at 2; onInstanceComplete: for each char with the quest accepted
// at Prog 1, Prog 2 and Wait 0, and 102 for each.
// Kept as the Lua has it: afterInstanceRegister messages and takes the float of every char it registers, one with no
// float too (FADES_INTO_NOTHINGNESS all the same).
using XI.Quests;
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.TheAshuTalif
{
    public sealed class AgainstAllOdds : InstanceScript
    {
        public AgainstAllOdds() : base(6001, "The_Ashu_Talif", "against_all_odds") { }

        const string ThisQuest = "AGAINST_ALL_ODDS";

        // ID.mob.<key> (zones[xi.zone.THE_ASHU_TALIF]); nil throws, where the Lua's mobTable would skip it (both keys
        // resolve, so this is unreachable)
        static int MobId(IInstanceContext q, string key) =>
            q.Engine.ZoneMobId(Zone.TheAshuTalif, key) ??
            throw new System.InvalidOperationException($"ID.mob.{key} is nil");

        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.HasKeyItem(KeyItem.LifeFloat) &&
            q.Player.QuestStatus(QuestLog.AhtUrghan, ThisQuest) == QuestStatus.Accepted &&
            q.Player.QuestVar(QuestLog.AhtUrghan, ThisQuest, "Prog") == 1;

        // TODO in the Lua
        public override bool EntryRequirements(IInstanceContext q) => true;

        public override void OnInstanceCreated(IInstanceContext q)
        {
            // mobTable: { ID.mob.GOWAM, ID.mob.YAZQUHL }
            foreach (int v in new[] { MobId(q, "GOWAM"), MobId(q, "YAZQUHL") })
            {
                q.Engine.SpawnMob(v, q.Instance);
            }
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            q.Player.MessageSpecial(q.Text.Id(Text.TheAshuTalif.FADES_INTO_NOTHINGNESS), KeyItem.LifeFloat);
            q.Player.DelKeyItem(KeyItem.LifeFloat);
            q.Player.MessageSpecial(q.Text.Id(Text.TheAshuTalif.TIME_TO_COMPLETE), instance.TimeLimit / 60);
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.TheAshuTalif);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();
            foreach (var v in chars)
            {
                v.MessageSpecial(q.Text.Id(Text.TheAshuTalif.MISSION_FAILED), 10, 10);
                v.StartEvent(102);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress == 2)
            {
                q.Instance.Complete();
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var chars = q.Instance.Chars();
            foreach (var v in chars)
            {
                if (v.QuestStatus(QuestLog.AhtUrghan, ThisQuest) == QuestStatus.Accepted &&
                    v.QuestVar(QuestLog.AhtUrghan, ThisQuest, "Prog") == 1)
                {
                    v.SetQuestVar(QuestLog.AhtUrghan, ThisQuest, "Prog", 2);
                    v.SetQuestVar(QuestLog.AhtUrghan, ThisQuest, "Wait", 0);
                }

                v.StartEvent(102);
            }
        }
    }
}
