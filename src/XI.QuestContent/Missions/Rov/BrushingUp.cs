// Brushing Up (Rhapsodies of Vana'diel Mission 2-21, Log ID 13, Mission ID 96), a line-for-line port of
// scripts/missions/rov/2_21_Brushing_Up.lua (quest rework C3, R3). qm_rov2_20 !pos -44.741 -23.753 568.504 25. Its one
// section (current): Misareaux Coast's qm_rov2_20 plays the progress event 16 (25; an action the Lua builds once, as
// the file loads); 16's finish on an option other than 0 completes the mission (Keep On Giving next), then writes Keep
// On Giving's Option var (xi.mission.setVar) as the option less 1: the dish Keep On Giving asks for. Kept as the Lua
// has it: the finish ignores mission:complete's answer and writes the var whatever it answered; an option past 3 from
// the client writes an Option that Keep On Giving's table does not hold.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class BrushingUp : MissionScript
    {
        public BrushingUp() : base(XI.Quests.MissionLog.RoV, "BRUSHING_UP") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_21_Brushing_Up";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.KeepOnGiving,
            });

            b.State(current: true)
                // NOTE: No observed impact between minimal requirements vs fully completed for the below event.
                .Npc(Zone.MisareauxCoast, Npc.MisareauxCoast.qmrov220).OnTrigger(QuestReply.ProgressEvent(16, 25))
                .OnEventFinish(Zone.MisareauxCoast, 16, q =>
                {
                    if (q.Option != 0)
                    {
                        q.Mission.Complete();
                        q.Player.SetMissionVar(MissionLog.Rov, Mission.Rov.KeepOnGiving, "Option", q.Option - 1);
                    }
                });
        }
    }
}
