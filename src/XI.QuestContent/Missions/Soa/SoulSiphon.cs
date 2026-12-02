// Soul Siphon (Seekers of Adoulin Mission 3-6-2, Log ID 12, Mission ID 66), a line-for-line port of
// scripts/missions/soa/3_6_2_Soul_Siphon.lua (quest rework C3 S4). Hollowed Pathway !pos 215.371 39.025 -446.368 267.
// Its one section (current): Western Adoulin's Levil plays 152 (an event); Kamihr Drifts' Hollowed Pathway plays a
// progressEvent 32, whose finish on option 0 sets the mission's Status var to 1 and sends the char to Cirdas Caverns
// (setPos 495.312 29.905 379.563, rotation 112); Cirdas Caverns' zone-in plays 29 at Status 1, whose finish sets Status
// 2 and sends the char to Kamihr Drifts (setPos -210.208 40.218 -447.346, rotation 243); Kamihr Drifts' zone-in at
// Status 2 completes the mission and plays nothing (Stonewalled next).
// Kept as the Lua has it: the completion is in the zone-in itself, with no cutscene; 29's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class SoulSiphon : MissionScript
    {
        public SoulSiphon() : base(XI.Quests.MissionLog.SoA, "SOUL_SIPHON") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_6_2_Soul_Siphon";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Stonewalled,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(152))
                .Npc(Zone.KamihrDrifts, Npc.KamihrDrifts.HollowedPathway).OnTrigger(QuestReply.ProgressEvent(32))
                .OnZoneIn(Zone.KamihrDrifts, q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        q.Mission.Complete();
                    }

                    return null;
                })
                .OnEventFinish(Zone.KamihrDrifts, 32, q =>
                {
                    if (q.Option == 0)
                    {
                        q.Mission.SetVar("Status", 1);
                        q.Player.SetPos(495.312, 29.905, 379.563, 112, Zone.CirdasCaverns);
                    }
                })
                .OnZoneIn(Zone.CirdasCaverns, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(29);
                    }

                    return null;
                })
                .OnEventFinish(Zone.CirdasCaverns, 29, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.SetPos(-210.208, 40.218, -447.346, 243, Zone.KamihrDrifts);
                });
        }
    }
}
