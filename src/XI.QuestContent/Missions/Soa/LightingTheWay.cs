// Lighting the Way (Seekers of Adoulin Mission 4-2-0, Log ID 12, Mission ID 77), a line-for-line port of
// scripts/missions/soa/4_2_0_Lighting_the_Way.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655 256, Alpine
// Trail !pos -13.479 -1.047 488.863 267. Its one section (current): Western Adoulin's Levil plays 165 (an event);
// Kamihr Drifts' Alpine Trail plays a progressEvent 44, whose finish on option 1 sets the mission's Status var to 1
// and sends the char to Mount Kamihr (setPos 306.42 -0.051 -24.974, rotation 199); Mount Kamihr's zone-in plays 1 at
// Status 1; 1's update on option 1 (and csid 1) sends updateEvent(0, 23, 1756, 0, 0, 1, 0, 0); 1's finish sets Status
// 2 and sends the char to Kamihr Drifts (setPos -8.495 0.454 487.467, rotation 12); Kamihr Drifts' zone-in at Status 2
// completes the mission (the title Knower of Untruths, Sajj'aka next) and plays no event.
// Kept as the Lua has it: 1's update tests its csid, which is always 1 there; 1's finish acts on any option; the
// completion is in the zone-in itself, with no cutscene.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class LightingTheWay : MissionScript
    {
        public LightingTheWay() : base(XI.Quests.MissionLog.SoA, "LIGHTING_THE_WAY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_2_0_Lighting_the_Way";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Title = Title.KnowerOfUntruths,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Sajjaka,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(165))
                .Npc(Zone.KamihrDrifts, Npc.KamihrDrifts.AlpineTrail).OnTrigger(QuestReply.ProgressEvent(44))
                .OnZoneIn(Zone.KamihrDrifts, q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        q.Mission.Complete();
                    }

                    return null;
                })
                .OnEventFinish(Zone.KamihrDrifts, 44, q =>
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
                        return QuestReply.Event(1);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.MountKamihr, 1, q =>
                {
                    if (q.Csid == 1 &&
                        q.Option == 1)
                    {
                        q.Player.UpdateEvent(0, 23, 1756, 0, 0, 1, 0, 0);
                    }
                })
                .OnEventFinish(Zone.MountKamihr, 1, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.SetPos(-8.495, 0.454, 487.467, 12, Zone.KamihrDrifts);
                });
        }
    }
}
