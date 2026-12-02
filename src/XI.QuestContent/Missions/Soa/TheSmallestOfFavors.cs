// The Smallest of Favors (Seekers of Adoulin Mission 3-2-2, Log ID 12, Mission ID 44), a line-for-line port of
// scripts/missions/soa/3_2_2_The_Smallest_of_Favors.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256. Its
// one section (current): Western Adoulin's Levil plays 141 (an event); a zone-in to Ceizak Battlegrounds from Western
// Adoulin plays 20 once the mission's Timer var has come (VanadielUniqueDay() or later; Dark Clouds Ahead sets it to
// tomorrow), else nothing; 20's finish completes the mission (Summoned by Spirits next).
// Kept as the Lua has it: 20's finish completes on any option; a Timer of 0 has come; the Lua's TODO (a Waypoint
// teleport to Ceizak should not count) is left open.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheSmallestOfFavors : MissionScript
    {
        public TheSmallestOfFavors() : base(XI.Quests.MissionLog.SoA, "THE_SMALLEST_OF_FAVORS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_2_2_The_Smallest_of_Favors";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.SummonedBySpirits,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(141))
                // prevZone is player:getPreviousZone() (the same value: both are CharData.PrevZone)
                .OnZoneIn(Zone.CeizakBattlegrounds, q =>
                {
                    // TODO: Do not include Waypoint teleports to Ceizak

                    if (q.Player.PreviousZone == Zone.WesternAdoulin &&
                        q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.Event(20);
                    }

                    return null;
                })
                .OnEventFinish(Zone.CeizakBattlegrounds, 20, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
