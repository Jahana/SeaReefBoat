// Reunited (Rhapsodies of Vana'diel Mission 2-10, Log ID 13, Mission ID 64; the Lua header says 2-7), a
// line-for-line port of scripts/missions/rov/2_10_Reunited.lua (quest rework C3, R2). Its one section (current): Aht
// Urhgan Whitegate's Nadeey plays the progress event 167 with option 0 xi.besieged.getAstralCandescence() (1: the
// global is hard-coded) and text table 0; 167's finish completes the mission (Take Wing next). Kept as the Lua has it:
// the finish reads no option and ignores mission:complete's answer. One difference in when, not what: the Lua builds
// Nadeey's action once, as the file loads, so it reads getAstralCandescence then; the C# reads it at each talk. No
// script or module changes the global, which returns 1 either way.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class Reunited : MissionScript
    {
        public Reunited() : base(XI.Quests.MissionLog.RoV, "REUNITED") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_10_Reunited";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.TakeWing,
            });

            b.State(current: true)
                .Npc(Zone.AhtUrhganWhitegate, Npc.AhtUrhganWhitegate.Nadeey).OnTrigger(q =>
                    QuestReply.ProgressEvent(167).Option(0, q.Player.AstralCandescence).TextTable(0))
                .OnEventFinish(Zone.AhtUrhganWhitegate, 167, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
