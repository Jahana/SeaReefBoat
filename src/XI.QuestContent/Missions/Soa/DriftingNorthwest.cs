// Drifting Northwest (Seekers of Adoulin Mission 3-6-0, Log ID 12, Mission ID 62), a line-for-line port of
// scripts/missions/soa/3_6_0_Drifting_Northwest.lua (quest rework C3 S4; the Lua header says M3-6). Its one section
// (current): Western Adoulin's Levil plays 144 (an event); Kamihr Drifts' zone-in plays 29, whose finish completes the
// mission (Kumhau, the Flashfrost Naakual next) and, when the completion answers true, takes the Tintinnabulum
// (player:delKeyItem) and sends Kamihr Drifts' LOST_KEYITEM with it.
// Kept as the Lua has it: the zone-in has no condition but the current mission; 29's finish completes on any option;
// LOST_KEYITEM is sent whether or not the char held the Tintinnabulum.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class DriftingNorthwest : MissionScript
    {
        public DriftingNorthwest() : base(XI.Quests.MissionLog.SoA, "DRIFTING_NORTHWEST") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_6_0_Drifting_Northwest";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.KumhauTheFlashfrostNaakual,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(144))
                .OnZoneIn(Zone.KamihrDrifts, q => QuestReply.Event(29))
                .OnEventFinish(Zone.KamihrDrifts, 29, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.DelKeyItem(KeyItem.Tintinnabulum);
                        q.Text.Special(Text.KamihrDrifts.LOST_KEYITEM, KeyItem.Tintinnabulum);
                    }
                });
        }
    }
}
