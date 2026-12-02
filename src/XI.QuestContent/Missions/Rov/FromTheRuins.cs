// From the Ruins (Rhapsodies of Vana'diel Mission 2-13, Log ID 13, Mission ID 70; the Lua header says "Aphmau's Light",
// 2-7 and !addmission 13 62), a line-for-line port of scripts/missions/rov/2_13_From_the_Ruins.lua (quest rework C3,
// R3). Its one section
// (current): Aht Urhgan Whitegate's Imperial Whitegate plays the progress event 169 with option 0 param0 (0), option 1
// param1 and text table 0; 169's finish completes the mission (Rhapsody in Crimson; Cauterize next). Kept as the Lua
// has it: param1 is the boolean hasCompletedMission(WotG, The Will of the World), and ParseEvent reads an option only
// when it is a number (the C++ get_or<uint32>, the C# OptU32), so option 1 is always sent as 0 whatever the WotG
// mission; the finish reads no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class FromTheRuins : MissionScript
    {
        public FromTheRuins() : base(XI.Quests.MissionLog.RoV, "FROM_THE_RUINS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_13_From_the_Ruins";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.RhapsodyInCrimson,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.Cauterize,
            });

            b.State(current: true)
                .Npc(Zone.AhtUrhganWhitegate, Npc.AhtUrhganWhitegate.ImperialWhitegate).OnTrigger(q =>
                {
                    // NOTE: The first two event parameters adjust based on WotG progress.  Implementation will need to
                    // be adjusted as more captures become available, and is limited at this time to what has been
                    // observed.

                    int param0 = 0;
                    bool param1 =
                        q.Player.HasCompletedMission(MissionLog.Wotg, Mission.Wotg.TheWillOfTheWorld);

                    return QuestReply.ProgressEvent(169).Option(0, param0).Option(1, AsEventOption(param1))
                        .TextTable(0);
                })
                .OnEventFinish(Zone.AhtUrhganWhitegate, 169, q =>
                {
                    q.Mission.Complete();
                });
        }

        // what ParseEvent makes of a Lua boolean in the option table: not a number, so 0 (an option of 0 is not sent)
        static int AsEventOption(bool value) => 0;
    }
}
