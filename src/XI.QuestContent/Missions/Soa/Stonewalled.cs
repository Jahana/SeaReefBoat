// Stonewalled (Seekers of Adoulin Mission 3-6-3, Log ID 12, Mission ID 67), a line-for-line port of
// scripts/missions/soa/3_6_3_Stonewalled.lua (quest rework C3 S4). Hollowed Pathway !pos 215.371 39.025 -446.368 267.
// Its one section (current): Western Adoulin's Levil plays 152 (an event); Kamihr Drifts' Crawling Cave, while the char
// lacks the Aureate Ball of Fur, gives it (npcUtil.giveKeyItem) and answers with no action, else answers nothing (the
// zone's default plays); Cirdas Caverns [U]'s finish of 1000 (the fight cleared) sets the mission's Status var to 1
// and sends the char to Cirdas Caverns (setPos -100.727 29.696 216.184, rotation 64); Cirdas Caverns' zone-in plays 30
// at Status 1; 30's update on option 1 sends updateEvent(200, 0, 200, 100, utils.MAX_UINT32 - 365347, 1957, 44223,
// 0); 30's finish completes the mission (the Soul Siphon, Salvation next) and, when the completion answers true, sends
// the char to Kamihr Drifts (setPos -210.208 40.218 -447.346, rotation 243).
// Kept as the Lua has it: the Lua's note on 1000 (an assumption, to be checked once the instance is implemented: no
// script or instance sends 1000 in Cirdas Caverns [U]); the Lua's note on 30's update (it may be unnecessary, but was
// observed in a capture); 1000's and 30's finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class Stonewalled : MissionScript
    {
        public Stonewalled() : base(XI.Quests.MissionLog.SoA, "STONEWALLED") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_6_3_Stonewalled";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.SoulSiphon,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Salvation,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(152))
                .Npc(Zone.KamihrDrifts, Npc.KamihrDrifts.CrawlingCave).OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.AureateBallOfFur))
                    {
                        q.Player.GiveKeyItem(KeyItem.AureateBallOfFur);

                        return QuestReply.NoAction();
                    }

                    return null;
                })
                // TODO: The assumption for this mission script is to catch Event 1000 which is
                // sent once the battlefield has been cleared.  This needs to be verified upon
                // implementation of the instance.
                .OnEventFinish(Zone.CirdasCavernsU, 1000, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(-100.727, 29.696, 216.184, 64, Zone.CirdasCaverns);
                })
                .OnZoneIn(Zone.CirdasCaverns, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(30);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.CirdasCaverns, 30, q =>
                {
                    // TODO: This may be unnecessary, but was observed in capture
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(200, 0, 200, 100, unchecked((int)(uint.MaxValue - 365347)), 1957, 44223,
                            0);
                    }
                })
                .OnEventFinish(Zone.CirdasCaverns, 30, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetPos(-210.208, 40.218, -447.346, 243, Zone.KamihrDrifts);
                    }
                });
        }
    }
}
