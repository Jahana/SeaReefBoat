// Dark Clouds Ahead (Seekers of Adoulin Mission 3-2-1, Log ID 12, Mission ID 43), a line-for-line port of
// scripts/missions/soa/3_2_1_Dark_Clouds_Ahead.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Levil plays 132, whose finish completes the mission (The Smallest of Favors next) and, when the
// completion answers true, sets The Smallest of Favors' Timer var to tomorrow (VanadielUniqueDay() + 1).
// Kept as the Lua has it: 132's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class DarkCloudsAhead : MissionScript
    {
        public DarkCloudsAhead() : base(XI.Quests.MissionLog.SoA, "DARK_CLOUDS_AHEAD") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_2_1_Dark_Clouds_Ahead";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheSmallestOfFavors,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.ProgressEvent(132))
                .OnEventFinish(Zone.WesternAdoulin, 132, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.TheSmallestOfFavors, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                    }
                });
        }
    }
}
