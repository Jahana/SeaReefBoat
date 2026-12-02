// Numbering Days (Rhapsodies of Vana'diel Mission 2-4, Log ID 13, Mission ID 50), a line-for-line port of
// scripts/missions/rov/2_04_Numbering_Days.lua (quest rework C3, R2). Marble Bridge Eatery (Door) !pos -96.6 -0.2 92.3
// 244. Its one section (current): Upper Jeuno's _6s1 plays the progress event 10221 (0, promathiaMission, 1, 0) at
// priority 1005, promathiaMission 1 once CoP Darkness Named is completed, plus 1 from CoP Flames in the Darkness (718)
// on; 10221's finish completes the mission (Inescapable Binds next). Kept as the Lua has it: the finish reads no option
// and ignores mission:complete's answer; the section does not read xi.rhapsodies.charactersAvailable.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class NumberingDays : MissionScript
    {
        public NumberingDays() : base(XI.Quests.MissionLog.RoV, "NUMBERING_DAYS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_04_Numbering_Days";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.InescapableBinds,
            });

            b.State(current: true)
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno._6s1).OnTrigger(q =>
                {
                    // Note: While the second and third parameters change based on below observations, they
                    // do not appear to have an impact on the event.  The first parameter with a value of 0
                    // has Prishe ready to fight the masked man, and with a value of 1, she appears very calm
                    // and proper.  A 1-value was not observed in caps, and is not implemented at this time.

                    // Unknown -----------------------------.
                    // Unknown --------------------------.  |
                    // Unknown -----------------------.  |  |
                    // See Notes Above ------------.  |  |  |
                    //                             |  |  |  |
                    // Darkness Named            : 0, 1, 1, 0
                    // >= Flames in the Darkness : 0, 2, 1, 0

                    int promathiaMission =
                        q.Player.HasCompletedMission(MissionLog.Cop, Mission.Cop.DarknessNamed) ? 1 : 0;

                    if (q.Player.CurrentMission(MissionLog.Cop) >= Mission.Cop.FlamesInTheDarkness)
                    {
                        promathiaMission = promathiaMission + 1;
                    }

                    return QuestReply.ProgressEvent(10221, 0, promathiaMission, 1, 0).SetPriority(1005);
                })
                .OnEventFinish(Zone.UpperJeuno, 10221, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
