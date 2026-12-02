// Desert Winds (Rhapsodies of Vana'diel Mission 2-6, Log ID 13, Mission ID 54), a line-for-line port of
// scripts/missions/rov/2_06_Desert_Winds.lua (quest rework C3, R2). Its one section (current): Aht Urhgan Whitegate's
// zone-in plays 165 with text table 0 ({ 165, 0 }); 165's update answers (toauProgress, 0, copProgress, 0, 0, 0, 0,
// 0), toauProgress 1 from ToAU Royal Puppeteer (11) on, plus 1 once ToAU Passing Glory is completed, copProgress 1
// once CoP The Warriors Path is completed; 165's finish completes the mission (Ever Forward next). Kept as the Lua has
// it: the Lua duplicates Inescapable Binds' zone section on purpose (a Unity Warp could reach Whitegate with this
// mission current), without its check's other parts; the update reads no option; the finish reads no option and
// ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class DesertWinds : MissionScript
    {
        public DesertWinds() : base(XI.Quests.MissionLog.RoV, "DESERT_WINDS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_06_Desert_Winds";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.EverForward,
            });

            // We should be guaranteed that the player has not been to TOAU areas if this
            // mission is active, but there could be the possibility that Unity Warp could
            // bypass this.  Duplicating code across Inescapable Binds and this mission
            // in order to ensure that this case is covered.  Event 164 was observed in caps,
            // but no longer appears capable of displaying the palace-related cutscenes.
            b.State(current: true)
                .OnZoneIn(Zone.AhtUrhganWhitegate, q =>
                {
                    return QuestReply.Event(165).TextTable(0);
                })
                .OnEventUpdate(Zone.AhtUrhganWhitegate, 165, q =>
                {
                    int toauProgress =
                        q.Player.CurrentMission(MissionLog.Toau) >= Mission.Toau.RoyalPuppeteer ? 1 : 0;
                    int copProgress =
                        q.Player.HasCompletedMission(MissionLog.Cop, Mission.Cop.TheWarriorsPath) ? 1 : 0;

                    if (q.Player.HasCompletedMission(MissionLog.Toau, Mission.Toau.PassingGlory))
                    {
                        toauProgress = toauProgress + 1;
                    }

                    // NOTE: No capture has been provided with the second parameter being non-zero.  This may align
                    // with having completed TOAU9, but no further progress made.  Not implemented at this time based
                    // on speculation.  These breakpoints align with available caps, and may need future tweaking.

                    // Warrior's Path ---------------------.
                    // Plot foiled/Astral Cand. --------.  |
                    // Palace/Salaheem/Trusted  -----.  |  |
                    //                               |  |  |
                    // TOAU17 Completed           :  2, 0, 0
                    // TOAU12 Completed           :  1, 0, 0
                    // No TOAU Progress           :  0, 0, 0

                    q.Player.UpdateEvent(toauProgress, 0, copProgress, 0, 0, 0, 0, 0);
                })
                .OnEventFinish(Zone.AhtUrhganWhitegate, 165, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
