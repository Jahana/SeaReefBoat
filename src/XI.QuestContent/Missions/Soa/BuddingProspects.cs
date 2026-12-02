// Budding Prospects (Seekers of Adoulin Mission 2-1-0, Log ID 12, Mission ID 11), a line-for-line port of
// scripts/missions/soa/2_1_0_Budding_Prospects.lua (quest rework C3 S1). Masad !pos -28.182 -0.650 -91.991 256. Its
// one section (current): Levil plays 102 (an event); Masad plays 8 once Flavors of Our Lives is completed, or while
// the mission's Timer var is set and has come (VanadielUniqueDay() or later) and the quest's Prog (read through
// xi.quest.getVar) is 2 or more, else he answers nothing from the mission; 8's finish completes the mission (The
// Light Shining in Your Eyes next). Flavors of Our Lives' Masad (Prog 0) sets the Timer to tomorrow.
// Kept as the Lua has it: 8's finish completes on any option.
using XI.Quests;
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class BuddingProspects : MissionScript
    {
        public BuddingProspects() : base(XI.Quests.MissionLog.SoA, "BUDDING_PROSPECTS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_1_0_Budding_Prospects";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheLightShiningInYourEyes,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(102))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Masad).OnTrigger(q =>
                {
                    int waitTimer = q.Mission.Var("Timer");

                    if (q.Player.HasCompletedQuest(QuestLog.Adoulin, "FLAVORS_OF_OUR_LIVES") ||
                        (waitTimer != 0 &&
                         waitTimer <= q.Player.VanadielUniqueDay &&
                         q.Player.QuestVar(QuestLog.Adoulin, "FLAVORS_OF_OUR_LIVES", "Prog") >= 2))
                    {
                        return QuestReply.ProgressEvent(8);
                    }

                    return null;
                })
                .OnEventFinish(Zone.WesternAdoulin, 8, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
