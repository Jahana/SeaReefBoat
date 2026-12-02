// A Shrouded Canopy (Seekers of Adoulin Mission 4-3-5, Log ID 12, Mission ID 88), a line-for-line port of
// scripts/missions/soa/4_3_5_A_Shrouded_Canopy.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Western Adoulin's Levil plays a progressEvent 166; Leafallia's zone-in plays 2, whose finish
// completes the mission (Leafallia next).
// Kept as the Lua has it: Leafallia's zone-in has no condition but the current mission; 2's finish completes on any
// option. The way into Leafallia, Kamihr Drifts' Blockaded Path (its own script, a read of the current SoA mission), is
// not this mission's.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AShroudedCanopy : MissionScript
    {
        public AShroudedCanopy() : base(XI.Quests.MissionLog.SoA, "A_SHROUDED_CANOPY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_5_A_Shrouded_Canopy";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Leafallia,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.ProgressEvent(166))
                .OnZoneIn(Zone.Leafallia, q => QuestReply.Event(2))
                .OnEventFinish(Zone.Leafallia, 2, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
