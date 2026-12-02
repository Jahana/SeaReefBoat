// Aiming for Ygnas (Seekers of Adoulin Mission 2-6-0, Log ID 12, Mission ID 26), a line-for-line port of
// scripts/missions/soa/2_6_0_Aiming_for_Ygnas.lua (quest rework C3 S2). Ploh Trishbahk !pos 100.580 -40.150 -63.830
// 257. Its one section (current): Western Adoulin's Levil plays 126 (an event); Eastern Adoulin's Ploh Trishbahk plays
// 1505 (257), whose finish completes the mission (Calamity in the Kitchen next).
// Kept as the Lua has it: 1505's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AimingForYgnas : MissionScript
    {
        public AimingForYgnas() : base(XI.Quests.MissionLog.SoA, "AIMING_FOR_YGNAS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_6_0_Aiming_for_Ygnas";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.CalamityInTheKitchen,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(126))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                    .OnTrigger(q => QuestReply.ProgressEvent(1505, 257))
                .OnEventFinish(Zone.EasternAdoulin, 1505, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
