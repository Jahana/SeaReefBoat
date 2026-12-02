// Clear Skies (Seekers of Adoulin Mission 3-3-5, Log ID 12, Mission ID 50), a line-for-line port of
// scripts/missions/soa/3_3_5_Clear_Skies.lua (quest rework C3 S3; the Lua header names The Disappearance of Nyline,
// M3-3-3, a copy left in it). Levil !pos -87.204 3.350 12.655 256. Its one section (current): Levil plays 133 once the
// mission's Timer var has come (VanadielUniqueDay() or later; Shared Consciousness sets it to tomorrow), else 141 (an
// event); 133's finish completes the mission (100 bayld, The Man in Black next).
// Kept as the Lua has it: 133's finish completes on any option; a Timer of 0 has come.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ClearSkies : MissionScript
    {
        public ClearSkies() : base(XI.Quests.MissionLog.SoA, "CLEAR_SKIES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_3_5_Clear_Skies";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Bayld = 100,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheManInBlack,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(133);
                    }
                    else
                    {
                        return QuestReply.Event(141);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 133, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
