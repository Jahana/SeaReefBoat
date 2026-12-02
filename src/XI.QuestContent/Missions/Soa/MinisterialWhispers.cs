// Ministerial Whispers (Seekers of Adoulin Mission 4-1-4, Log ID 12, Mission ID 75), a line-for-line port of
// scripts/missions/soa/4_1_4_Ministerial_Whispers.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655 256,
// Kipligg !pos -32 0 22 256. Its one section (current): Western Adoulin's Kipligg plays 163 (an event at priority 101,
// so Kipligg's own script never answers in its place); Levil plays a progressEvent 158, whose finish completes the
// mission (500 bayld, A Day in the Life of a Pioneer next) and, when the completion answers true, sets A Day in the
// Life of a Pioneer's Timer var to tomorrow (VanadielUniqueDay() + 1) and its mustZone (xi.mission.setMustZone).
// Kept as the Lua has it: the Lua's note on Kipligg (the priority overrides the default logic in the NPC script);
// 158's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class MinisterialWhispers : MissionScript
    {
        public MinisterialWhispers() : base(XI.Quests.MissionLog.SoA, "MINISTERIAL_WHISPERS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_1_4_Ministerial_Whispers";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Bayld = 500,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ADayInTheLifeOfAPioneer,
            });

            b.State(current: true)
                // TODO: This overrides default logic in NPC script
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Kipligg).OnTrigger(QuestReply.Event(163).SetPriority(101))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.ProgressEvent(158))
                .OnEventFinish(Zone.WesternAdoulin, 158, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.ADayInTheLifeOfAPioneer, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                        q.Player.SetMissionMustZone(MissionLog.Soa, Mission.Soa.ADayInTheLifeOfAPioneer);
                    }
                });
        }
    }
}
