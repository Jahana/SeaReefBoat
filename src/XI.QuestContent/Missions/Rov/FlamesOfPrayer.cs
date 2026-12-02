// Flames of Prayer (Rhapsodies of Vana'diel Mission 1-6, Log ID 13, Mission ID 10), a line-for-line port of
// scripts/missions/rov/1_06_Flames_of_Prayer.lua (quest rework C3, R1). Oaken Door !pos 97 -7 -12 252. Its one section
// (current): Norg's _700 plays 277 at priority 1005 with option 7 the char's rank in its own nation at 3 or more (1,
// else 0); 277's finish completes the mission (Rhapsody in White, The Path Untraveled next). Kept as the Lua has it:
// the finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class FlamesOfPrayer : MissionScript
    {
        public FlamesOfPrayer() : base(XI.Quests.MissionLog.RoV, "FLAMES_OF_PRAYER") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_06_Flames_of_Prayer";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.RhapsodyInWhite,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.ThePathUntraveled,
            });

            b.State(current: true)
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(q =>
                {
                    int isRank3 = q.Player.Rank(q.Player.Nation) >= 3 ? 1 : 0;

                    return QuestReply.Event(277).Option(7, isRank3).SetPriority(1005);
                })
                .OnEventFinish(Zone.Norg, 277, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
