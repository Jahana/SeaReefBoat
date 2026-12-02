// To the Victor (Seekers of Adoulin Mission 3-4-1, Log ID 12, Mission ID 52), a line-for-line port of
// scripts/missions/soa/3_4_1_To_the_Victor.lua (quest rework C3 S4). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Levil plays 142 (an event); Masad plays a progressEvent 153 with the Card Jailer Teodor, else
// resets Teodor's dice game (xi.soa.helpers.initGameRound and the local var sessionScore 0) and plays 134 with the
// mission's Status var (an event); 134's updates are the game's turns (xi.soa.helpers.updateMinigameEvent, Lua in
// scripts/missions/soa/helpers.lua, its rolls the Lua's); 134's finish on option 0 starts 153, on
// option 2 sets the Status var to 2, on any other option does nothing; 153's finish completes the mission (the title
// Boomy and Busty, An Extraordinary Gentleman next).
// Kept as the Lua has it: 153's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ToTheVictor : MissionScript
    {
        public ToTheVictor() : base(XI.Quests.MissionLog.SoA, "TO_THE_VICTOR") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_4_1_To_the_Victor";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Title = Title.BoomyAndBusty,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.AnExtraordinaryGentleman,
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

                        return QuestReply.Event(134, q.Mission.Var("Status"));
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
                    else if (q.Option == 2)
                    {
                        q.Mission.SetVar("Status", 2);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 153, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
