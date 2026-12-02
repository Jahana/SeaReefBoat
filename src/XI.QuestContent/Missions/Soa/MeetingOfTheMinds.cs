// Meeting of the Minds (Seekers of Adoulin Mission 1-7, Log ID 12, Mission ID 8), a line-for-line port of
// scripts/missions/soa/1_7_Meeting_of_the_Minds.lua (quest rework C3 S1). Ploh Trishbahk !pos 100.580 -40.150 -63.830
// 257. Its one section (current): Ploh Trishbahk plays 1500 at dinner time (the Vana'diel hour 15 to 22), else 1501;
// 1500's finish takes the Dinner Invitation and completes the mission (Arciela Appears Again next).
// Kept as the Lua has it: isDinnerTime reads VanadielHour() twice; 1501 has no finish; 1500's finish takes the key
// item before completing, on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class MeetingOfTheMinds : MissionScript
    {
        public MeetingOfTheMinds() : base(XI.Quests.MissionLog.SoA, "MEETING_OF_THE_MINDS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/1_7_Meeting_of_the_Minds";

        // isDinnerTime: VanadielHour() >= 15 and VanadielHour() <= 22
        static bool IsDinnerTime(IQuestContext q) => q.Player.VanadielHour >= 15 && q.Player.VanadielHour <= 22;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ArcielaAppearsAgain,
            });

            b.State(current: true)
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (IsDinnerTime(q))
                    {
                        return QuestReply.ProgressEvent(1500);
                    }
                    else
                    {
                        // 257, 2 seem to be consistent parameters (first 2), could be animation, Ploh extends a hand
                        return QuestReply.ProgressEvent(1501);
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1500, q =>
                {
                    q.Player.DelKeyItem(KeyItem.DinnerInvitation);
                    q.Mission.Complete();
                });
        }
    }
}
