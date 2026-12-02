// A Crystalline Prophecy (A Crystalline Prophecy Mission 1, Log ID 9, Mission ID 0), a line-for-line port of
// scripts/missions/acp/01_A_Crystalline_Prophecy.lua (quest rework C3 A1). The ACP log's current mission is this one by
// default (id 0: a fresh char's ACP current; the Lua header's GM command is !addmission 9 0), so it plays for every
// char that does not set the log: a hub mission. Its one section
// (current, ENABLE_ACP 1, main level 10 or more): the zone-in of Lower Jeuno plays 10094; its update on option 1
// answers whether Verena and the Sibyl are left out of the cutscene, and its finish completes the mission (The Echo
// Awakens next). Kept as the Lua has it: ENABLE_ACP is compared with the number 1 (2, or a boolean true, fails); the
// update answers nothing on another option; Verena is left out for a Zilart current from Return to Delkfutt's Tower up
// to, not including, Awakening, so a char whose Zilart log has no current mission (65535, a fresh char's) reads as past
// it; the finish completes on any option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Acp
{
    public sealed class ACrystallineProphecy : MissionScript
    {
        public ACrystallineProphecy() : base(XI.Quests.MissionLog.ACP, "A_CRYSTALLINE_PROPHECY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/acp/01_A_Crystalline_Prophecy";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.ACP,
                NextMission = Mission.Acp.TheEchoAwakens,
            });

            b.State(current: true, when: q =>
                    q.Settings.MainEquals("ENABLE_ACP", 1) &&
                    q.Player.MainLevel >= 10)
                .OnZoneIn(Zone.LowerJeuno, q =>
                {
                    return QuestReply.Event(10094);
                })
                .OnEventUpdate(Zone.LowerJeuno, 10094, q =>
                {
                    if (q.Option == 1)
                    {
                        // Parameters 1 and 2 determine if certain NPCs will appear in the CS.
                        // Default values of 0 = They appear.
                        int noVerena = 0;
                        int noSibyl = 0;

                        if (
                            // Verena is kidnapped and then in plot coma.
                            q.Player.CurrentMission(MissionLog.Zilart) >= Mission.Zilart.ReturnToDelkfuttsTower &&
                            // Verena appears in Tenshodo cutscene, recovered.
                            q.Player.CurrentMission(MissionLog.Zilart) < Mission.Zilart.Awakening)
                        {
                            noVerena = 1;
                        }

                        if (q.Player.HasCompletedMission(MissionLog.Windurst, Mission.Windurst.MoonReading))
                        {
                            noSibyl = 1;
                        }

                        q.Player.UpdateEvent(noVerena, noSibyl, 0, 0, 0, 0, 0, 0);
                    }
                })
                .OnEventFinish(Zone.LowerJeuno, 10094, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
