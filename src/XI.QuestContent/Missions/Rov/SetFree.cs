// Set Free (Rhapsodies of Vana'diel Mission 1-4, Log ID 13, Mission ID 4), a line-for-line port of
// scripts/missions/rov/1_04_Set_Free.lua (quest rework C3, R1). Abelard !pos -52 -11 -13 248; Ekokoko !pos -78 -24 28
// 249. Its one section (current): Selbina's Abelard takes a trade of exactly three Clumps of Bee Pollen at status 1
// with the progress event 178 (0, 0, 0, 0, 0, 0, hasJob(0) as 1 or 0), and Mhaura's Ekokoko three Mandragora Dewdrops
// at status 2 with the progress event 370 (the same arguments); each talk plays 181 (Abelard) or 373 (Ekokoko) as an
// importantOnce event. 178's and 370's finish (handleTradeEventFinish): without the support job unlocked
// (player:hasJob(0) false), the Gilgamesh's Introductory Letter; with it, the Copper A.M.A.N. Voucher, and on no room
// for it nothing more; then the status read, the trade taken, the mission completed (The Beginning next) and the
// status set back. Kept as the Lua has it: the finish reads no option; the 369 reminder its TODO names has no handler.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class SetFree : MissionScript
    {
        public SetFree() : base(XI.Quests.MissionLog.RoV, "SET_FREE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_04_Set_Free";

        // mission.areaId
        const int AreaId = MissionLog.Rov;

        // handleTradeEventFinish
        static void HandleTradeEventFinish(IQuestContext q)
        {
            if (!q.Player.HasJob(0))
            {
                q.Player.GiveKeyItem(KeyItem.GilgameshsIntroductoryLetter);
            }
            else
            {
                if (!q.Player.GiveItem(Item.CopperAmanVoucher))
                {
                    // Do not complete mission or confirm trade if the player is not
                    // able to receive the reward.  Instead, bail out here.
                    return;
                }
            }

            int pathId = q.Player.MissionStatus(AreaId);

            q.Trade.Complete();
            q.Mission.Complete();
            q.Player.SetMissionStatus(AreaId, pathId);
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.TheBeginning,
            });

            b.State(current: true)
                .Npc(Zone.Selbina, Npc.Selbina.Abelard)
                .OnTrade(q =>
                {
                    if (q.Trade.Matches((Item.ClumpOfBeePollen, 3)) &&
                        q.Player.MissionStatus(AreaId) == 1)
                    {
                        return QuestReply.ProgressEvent(178, 0, 0, 0, 0, 0, 0, q.Player.HasJob(0) ? 1 : 0).FinishingAtStart();
                    }

                    return null;
                })
                .OnTrigger(q => QuestReply.Event(181).ImportantOnce())
                .OnEventFinish(Zone.Selbina, 178, HandleTradeEventFinish)
                .Npc(Zone.Mhaura, Npc.Mhaura.Ekokoko)
                .OnTrade(q =>
                {
                    if (q.Trade.Matches((Item.MandragoraDewdrop, 3)) &&
                        q.Player.MissionStatus(AreaId) == 2)
                    {
                        return QuestReply.ProgressEvent(370, 0, 0, 0, 0, 0, 0, q.Player.HasJob(0) ? 1 : 0).FinishingAtStart();
                    }

                    return null;
                })
                .OnTrigger(q => QuestReply.Event(373).ImportantOnce())
                // TODO: There may be reminder dialog here, need captures to confirm (Possibly Event 369)
                .OnEventFinish(Zone.Mhaura, 370, HandleTradeEventFinish);
        }
    }
}
