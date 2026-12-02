// What Lies Beyond (Rhapsodies of Vana'diel Mission 1-13, Log ID 13, Mission ID 30), a line-for-line port of
// scripts/missions/rov/1_13_What_Lies_Beyond.lua (quest rework C3, R1). Oaken Door !pos 97 -7 -12 252. Its one section
// (current): Norg's _700 plays the progress event 278 at priority 1005 with option 5 the wasBlocked var (which A Land
// After Time sets as the char var Mission[13][30]wasBlocked), and Comitiolus plays 6; 278's finish completes the
// mission (The Ties that Bind next), which clears the var. Kept as the Lua has it: the finish reads no option and
// ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class WhatLiesBeyond : MissionScript
    {
        public WhatLiesBeyond() : base(XI.Quests.MissionLog.RoV, "WHAT_LIES_BEYOND") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_13_What_Lies_Beyond";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.TheTiesThatBind,
            });

            b.State(current: true)
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(278).Option(5, q.Mission.Var("wasBlocked")).SetPriority(1005);
                })
                .Npc(Zone.Norg, Npc.Norg.Comitiolus).OnTrigger(QuestReply.Event(6))
                .OnEventFinish(Zone.Norg, 278, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
