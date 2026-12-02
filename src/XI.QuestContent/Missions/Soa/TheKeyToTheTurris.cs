// The Key to the Turris (Seekers of Adoulin Mission 5-2-2, Log ID 12, Mission ID 114), a line-for-line port of
// scripts/missions/soa/5_2_2_The_Key_to_the_Turris.lua (quest rework C3 S8). Levil !pos -87.204 3.350 12.655 256. Its
// one section (current): Western Adoulin's Levil plays an event 40 (256, 0, 5, 0, 0, 0, 0, 4); Ra'Kaznar Turris'
// Ominous Postern plays a progressEvent 1 (0, 3530831, 2964, 627, 277, 1, 0, 0), whose finish sets the mission's
// Status var to 1 and sends the char to Kamihr Drifts (setPos -277.5 19.999 59.9, rotation 0); the Kamihr Drifts
// zone-in plays 58 at Status 1, whose finish completes the mission (Teodor's Summons next).
// Kept as the Lua has it: the finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheKeyToTheTurris : MissionScript
    {
        public TheKeyToTheTurris() : base(XI.Quests.MissionLog.SoA, "THE_KEY_TO_THE_TURRIS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_2_2_The_Key_to_the_Turris";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TeodorsSummons,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 5, 0, 0, 0, 0, 4))
                .Npc(Zone.RakaznarTurris, Npc.RakaznarTurris.OminousPostern)
                .OnTrigger(QuestReply.ProgressEvent(1, 0, 3530831, 2964, 627, 277, 1, 0, 0))
                .OnEventFinish(Zone.RakaznarTurris, 1, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(-277.5, 19.999, 59.9, 0, Zone.KamihrDrifts);
                })
                .OnZoneIn(Zone.KamihrDrifts, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(58);
                    }

                    return null;
                })
                .OnEventFinish(Zone.KamihrDrifts, 58, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
