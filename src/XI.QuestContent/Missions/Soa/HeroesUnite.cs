// Heroes, Unite! (Seekers of Adoulin Mission 5-1-2, Log ID 12, Mission ID 110), a line-for-line port of
// scripts/missions/soa/5_1_2_Heroes_Unite.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256, Alpine Trail
// !pos -13.479 -1.047 488.863 267. Its one section (current): Western Adoulin's Levil plays an event 40; Kamihr
// Drifts' Alpine Trail plays a progressEvent 60 (267, 300, 200, 100, 4063, 1999, 1999, 0), whose finish on option 1
// sets the mission's Status var to 1 and sends the char to Mount Kamihr (setPos 306.42 -0.073 -24.974, rotation 199);
// Mount Kamihr's zone-in plays 6 at Status 1; 6's update on option 1 (and csid 6) sends updateEvent(10, 23, 1756, 0,
// 0, 1, 0, 0); 6's finish sets the Status var to 2 and sends the char to Kamihr Drifts (setPos -8.495 0.454 487.467,
// rotation 12); Kamihr Drifts' zone-in at Status 2 completes the mission (A Portent Most Ominous next) and plays no
// event.
// Kept as the Lua has it: 6's update tests its csid, which is always 6 there; 6's finish acts on any option; the
// Kamihr Drifts zone-in completes on any zone-in at Status 2.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class HeroesUnite : MissionScript
    {
        public HeroesUnite() : base(XI.Quests.MissionLog.SoA, "HEROES_UNITE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_1_2_Heroes_Unite";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.APortentMostOminous,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(40))
                .Npc(Zone.KamihrDrifts, Npc.KamihrDrifts.AlpineTrail)
                .OnTrigger(QuestReply.ProgressEvent(60, 267, 300, 200, 100, 4063, 1999, 1999, 0))
                .OnZoneIn(Zone.KamihrDrifts, q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        q.Mission.Complete();
                    }

                    return null;
                })
                .OnEventFinish(Zone.KamihrDrifts, 60, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.SetVar("Status", 1);
                        q.Player.SetPos(306.42, -0.073, -24.974, 199, Zone.MountKamihr);
                    }
                })
                .OnZoneIn(Zone.MountKamihr, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(6);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.MountKamihr, 6, q =>
                {
                    if (q.Csid == 6 &&
                        q.Option == 1)
                    {
                        q.Player.UpdateEvent(10, 23, 1756, 0, 0, 1, 0, 0);
                    }
                })
                .OnEventFinish(Zone.MountKamihr, 6, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.SetPos(-8.495, 0.454, 487.467, 12, Zone.KamihrDrifts);
                });
        }
    }
}
