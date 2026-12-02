// Teodor's Summons (Seekers of Adoulin Mission 5-3, Log ID 12, Mission ID 116), a line-for-line port of
// scripts/missions/soa/5_3_0_Teodors_Summons.lua (quest rework C3 S8). Levil !pos -87.204 3.350 12.655 256, Alpine
// Trail !pos -13.479 -1.047 488.863 267. Its one section (current): Western Adoulin's Levil plays an event 40 (256, 0,
// 5, 0, 0, 0, 0, 4); Kamihr Drifts' Alpine Trail plays a progressEvent 61 (267, 0, 0, 0, 144546, utils.MAX_UINT32 -
// 1728, 635049, 0), whose finish on option 1 sets the mission's Status var to 1 and sends the char to Mount Kamihr
// (setPos 306.42 -0.051 -24.974, rotation 199); the Mount Kamihr zone-in plays 7 at Status 1; 7's update on option 1
// sends updateEvent(10, 23, 1756, 0, 0, 1, 0, 0); 7's finish completes the mission (the Ash Runic Board; The Seventh
// Guardian next), then sends the char to Kamihr Drifts (setPos -8.495 0.454 487.467, rotation 12).
// Kept as the Lua has it: 7's finish acts on any option, and sets the char down whatever the completion answered.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TeodorsSummons : MissionScript
    {
        public TeodorsSummons() : base(XI.Quests.MissionLog.SoA, "TEODORS_SUMMONS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_3_0_Teodors_Summons";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.AshRunicBoard,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheSeventhGuardian,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 5, 0, 0, 0, 0, 4))
                .Npc(Zone.KamihrDrifts, Npc.KamihrDrifts.AlpineTrail)
                .OnTrigger(QuestReply.ProgressEvent(61, 267, 0, 0, 0, 144546, unchecked((int)(uint.MaxValue - 1728)),
                    635049, 0))
                .OnEventFinish(Zone.KamihrDrifts, 61, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.SetVar("Status", 1);
                        q.Player.SetPos(306.42, -0.051, -24.974, 199, Zone.MountKamihr);
                    }
                })
                .OnZoneIn(Zone.MountKamihr, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(7);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.MountKamihr, 7, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(10, 23, 1756, 0, 0, 1, 0, 0);
                    }
                })
                .OnEventFinish(Zone.MountKamihr, 7, q =>
                {
                    q.Mission.Complete();
                    q.Player.SetPos(-8.495, 0.454, 487.467, 12, Zone.KamihrDrifts);
                });
        }
    }
}
