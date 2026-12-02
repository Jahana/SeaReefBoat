// Curses! A Horrifically Harrowing Hex (A Moogle Kupo d'Etat Mission 5, Log ID 10, Mission ID 4), a line-for-line port
// of scripts/missions/amk/05_Curses_A_Horrifically_Harrowing_Hex.lua (quest rework C3 A2). Shantotto !pos 122 -2 112
// 239. Its one section (current): Windurst Walls' Shantotto plays 506 (progressEvent), and its finish completes the
// mission (An Errand! The Professor's Price next). Kept as the Lua has it: the finish reads no option and ignores
// mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class CursesAHorrificallyHarrowingHex : MissionScript
    {
        public CursesAHorrificallyHarrowingHex()
            : base(XI.Quests.MissionLog.AMK, "CURSES_A_HORRIFICALLY_HARROWING_HEX") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/05_Curses_A_Horrifically_Harrowing_Hex";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.AnErrandTheProfessorsPrice,
            });

            b.State(current: true)
                .Npc(Zone.WindurstWalls, Npc.WindurstWalls.Shantotto)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(506);
                })
                .OnEventFinish(Zone.WindurstWalls, 506, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
