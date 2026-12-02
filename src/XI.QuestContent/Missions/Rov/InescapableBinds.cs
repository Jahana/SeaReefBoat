// Inescapable Binds (Rhapsodies of Vana'diel Mission 2-5, Log ID 13, Mission ID 52), a line-for-line port of
// scripts/missions/rov/2_05_Inescapable_Binds.lua (quest rework C3, R2). Its one section (current, and
// xi.rhapsodies.charactersAvailable true and the Boarding Permit held): Aht Urhgan Whitegate's zone-in plays 165 with
// text table 0 ({ 165, 0 }); 165's update answers (toauProgress, 0, copProgress, 0, 0, 0, 0, 0), toauProgress 1 from
// ToAU Royal Puppeteer (11) on, plus 1 once ToAU Passing Glory is completed, copProgress 1 once CoP The Warriors Path
// is completed; 165's finish completes the mission (Ever Forward next). The other way out of the mission, the Boarding
// Permit's (Desert Winds next), is The Road to Aht Urhgan's (Jeuno/TheRoadToAhtUrhgan.cs). Kept as the Lua has it:
// the update reads no option; the finish reads no option and ignores mission:complete's answer; Desert Winds holds the
// same zone section (DesertWinds.cs).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class InescapableBinds : MissionScript
    {
        public InescapableBinds() : base(XI.Quests.MissionLog.RoV, "INESCAPABLE_BINDS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_05_Inescapable_Binds";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.EverForward,
            });

            b.State(current: true, when: q =>
                    q.Player.RhapsodiesCharactersAvailable() &&
                    q.Player.HasKeyItem(KeyItem.BoardingPermit))
                // There's two ways to complete this mission: Either by obtaining a Boarding Permit which
                // will activate Desert Winds, or to zone into Aht Urhgan, which will complete this mission
                // and activate Ever Forward.  The latter is what this script covers.

                // For the scenario of obtaining a Boarding Permit, this mission is completed in the quest
                // script for "The Road to Aht Urhgan"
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
