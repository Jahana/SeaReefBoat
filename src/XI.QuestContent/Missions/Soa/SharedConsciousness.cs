// Shared Consciousness (Seekers of Adoulin Mission 3-3-4, Log ID 12, Mission ID 49), a line-for-line port of
// scripts/missions/soa/3_3_4_Shared_Consciousness.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256;
// Boarding House !pos -41.693 -0.15 -38.29 257. Its one section (current): Western Adoulin's Levil plays 141 (an
// event); Eastern Adoulin's Boarding House door plays 1513, whose finish completes the mission (1000 exp, 1000 bayld,
// the title Sunshine Cadet, Clear Skies next) and, when the completion answers true, sets Clear Skies' Timer var to
// tomorrow (VanadielUniqueDay() + 1).
// Kept as the Lua has it: 1513's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class SharedConsciousness : MissionScript
    {
        public SharedConsciousness() : base(XI.Quests.MissionLog.SoA, "SHARED_CONSCIOUSNESS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_3_4_Shared_Consciousness";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Exp = 1000,
                Bayld = 1000,
                Title = Title.SunshineCadet,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ClearSkies,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(141))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.DoorBoardingHouse)
                    .OnTrigger(QuestReply.ProgressEvent(1513))
                .OnEventFinish(Zone.EasternAdoulin, 1513, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.ClearSkies, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                    }
                });
        }
    }
}
