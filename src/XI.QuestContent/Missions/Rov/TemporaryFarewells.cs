// Temporary Farewells (Rhapsodies of Vana'diel Mission 2-20, Log ID 13, Mission ID 94), a line-for-line port of
// scripts/missions/rov/2_20_Temporary_Farewells.lua (quest rework C3, R3). qm_rov2_20 !pos -44.741 -23.753 568.504 25.
// Its one section (current): Misareaux Coast's qm_rov2_20 plays the progress event 15 (25, 23, 2964; an action the Lua
// builds once, as the file loads), whose finish completes the mission (Brushing Up next). Kept as the Lua has it: the
// finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class TemporaryFarewells : MissionScript
    {
        public TemporaryFarewells() : base(XI.Quests.MissionLog.RoV, "TEMPORARY_FAREWELLS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_20_Temporary_Farewells";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.BrushingUp,
            });

            b.State(current: true)
                // NOTE: No observed impact between minimal requirements vs fully completed for the below event.
                .Npc(Zone.MisareauxCoast, Npc.MisareauxCoast.qmrov220)
                .OnTrigger(QuestReply.ProgressEvent(15, 25, 23, 2964))
                .OnEventFinish(Zone.MisareauxCoast, 15, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
