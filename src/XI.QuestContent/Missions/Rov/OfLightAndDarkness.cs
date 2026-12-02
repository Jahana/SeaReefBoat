// Of Light and Darkness (Rhapsodies of Vana'diel Mission 2-19, Log ID 13, Mission ID 92), a line-for-line port of
// scripts/missions/rov/2_19_Of_Light_and_Darkness.lua (quest rework C3, R3). Oaken Door !pos 97 -7 -12 252. Its one
// section (current): Norg's _700 (Oaken Door) plays the progress event 285 (an action the Lua builds once, as the file
// loads), whose finish completes the mission (Temporary Farewells next). Kept as the Lua has it: the finish reads no
// option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class OfLightAndDarkness : MissionScript
    {
        public OfLightAndDarkness() : base(XI.Quests.MissionLog.RoV, "OF_LIGHT_AND_DARKNESS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_19_Of_Light_and_Darkness";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.TemporaryFarewells,
            });

            b.State(current: true)
                // NOTE: No observed impact between minimal requirements vs fully completed for the below event.
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(QuestReply.ProgressEvent(285))
                .OnEventFinish(Zone.Norg, 285, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
