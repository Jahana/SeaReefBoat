// The Twin World Trees (Seekers of Adoulin Mission 2-3, Log ID 12, Mission ID 17), a line-for-line port of
// scripts/missions/soa/2_3_The_Twin_World_Trees.lua (quest rework C3 S2). Oscairn !pos -80.214 -0.150 30.717 257.
// Its one section (current): Western Adoulin's Levil plays 127 (an event); entering Eastern Adoulin's trigger area 2
// (the cuboid 7 yalms around Oscairn, registered by the zone's onInitialize) plays 1503 once the mission's Timer var
// has come (VanadielUniqueDay() or later; In the Presence of Royalty sets it to tomorrow), else nothing; 1503's finish
// completes the mission (Honor and Audacity next).
// Kept as the Lua has it: 1503's finish completes on any option; a Timer of 0 has come.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheTwinWorldTrees : MissionScript
    {
        public TheTwinWorldTrees() : base(XI.Quests.MissionLog.SoA, "THE_TWIN_WORLD_TREES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_3_The_Twin_World_Trees";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.HonorAndAudacity,
            });

            b.State(current: true)
                // the Lua's note: this message persists over several missions; once a breakpoint is found it should
                // be a replaceDefault after completion of the initial change
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(127))
                .OnTriggerAreaEnter(Zone.EasternAdoulin, 2, q =>
                {
                    if (q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(1503);
                    }

                    return null;
                })
                .OnEventFinish(Zone.EasternAdoulin, 1503, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
