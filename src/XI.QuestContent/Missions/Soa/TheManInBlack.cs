// The Man in Black (Seekers of Adoulin Mission 3-4-0, Log ID 12, Mission ID 51), a line-for-line port of
// scripts/missions/soa/3_4_0_The_Man_in_Black.lua (quest rework C3 S4; the Lua header says M3-4). Levil !pos -87.204
// 3.350 12.655 256. Its one section (current): Levil plays 142 (an event); Masad plays a progressEvent 153 with the
// Card Jailer Teodor, else resets Teodor's dice game (xi.soa.helpers.initGameRound and the local var sessionScore 0)
// and plays 134 (0) (an event); 134's updates are the game's turns (xi.soa.helpers.updateMinigameEvent, Lua in
// scripts/missions/soa/helpers.lua, its rolls the Lua's); 134's finish on option 0 starts 153, on any
// other option sets To the Victor's Status var to the option and completes the mission (To the Victor next); 153's
// finish completes the mission, then completes To the Victor with player:completeMission and adds An Extraordinary
// Gentleman.
// Kept as the Lua has it: 134's finish completes on every option but 0, and stores that option as To the Victor's
// Status (the Lua's note: 1 is the first time on To the Victor, 2 is after a loss); 153's finish completes on any
// option and ignores complete's answer; To the Victor is completed raw there (its reward, the title Boomy and Busty,
// is not given).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheManInBlack : MissionScript
    {
        public TheManInBlack() : base(XI.Quests.MissionLog.SoA, "THE_MAN_IN_BLACK") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_4_0_The_Man_in_Black";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ToTheVictor,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(142))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Masad).OnTrigger(q =>
                {
                    if (q.Player.HasKeyItem(KeyItem.CardJailerTeodor))
                    {
                        return QuestReply.ProgressEvent(153);
                    }
                    else
                    {
                        q.Player.SoaInitGameRound();
                        q.Player.SetLocalVar("sessionScore", 0);

                        return QuestReply.Event(134, 0); // 1 is first time on To the Victor, 2 is after loss
                    }
                })
                .OnEventUpdate(Zone.WesternAdoulin, 134, q =>
                {
                    q.Player.SoaUpdateMinigameEvent(q.Csid, q.Option);
                })
                .OnEventFinish(Zone.WesternAdoulin, 134, q =>
                {
                    if (q.Option == 0)
                    {
                        q.Player.StartEvent(153);
                    }
                    else
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.ToTheVictor, "Status", q.Option);
                        q.Mission.Complete();
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 153, q =>
                {
                    q.Mission.Complete();

                    q.Player.CompleteMissionRaw(MissionLog.Soa, Mission.Soa.ToTheVictor);
                    q.Player.AddMission(MissionLog.Soa, Mission.Soa.AnExtraordinaryGentleman);
                });
        }
    }
}
