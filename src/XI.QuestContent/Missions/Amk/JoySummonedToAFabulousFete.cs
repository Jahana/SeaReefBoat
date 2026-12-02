// Joy! Summoned to a Fabulous Fete (A Moogle Kupo d'Etat Mission 12, Log ID 10, Mission ID 11), a line-for-line port
// of scripts/missions/amk/12_Joy_Summoned_to_a_Fabulous_Fete.lua (quest rework C3 A3). Its one section (the mission
// current): the zone-in of Castle Zvahl Baileys plays 88 from any previous zone (a login there too), and its finish
// completes the mission (A Challenge! You Could Be a Winner next). Kept as the Lua has it: the zone-in reads no
// previous zone; the finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class JoySummonedToAFabulousFete : MissionScript
    {
        public JoySummonedToAFabulousFete() : base(XI.Quests.MissionLog.AMK, "JOY_SUMMONED_TO_A_FABULOUS_FETE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/12_Joy_Summoned_to_a_Fabulous_Fete";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.AChallengeYouCouldBeAWinner,
            });

            b.State(current: true)
                .OnZoneIn(Zone.CastleZvahlBaileys, q =>
                {
                    return QuestReply.Event(88);
                })
                .OnEventFinish(Zone.CastleZvahlBaileys, 88, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
