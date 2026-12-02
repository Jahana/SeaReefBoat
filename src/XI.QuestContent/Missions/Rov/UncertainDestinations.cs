// Uncertain Destinations (Rhapsodies of Vana'diel Mission 2-15, Log ID 13, Mission ID 78), a line-for-line port of
// scripts/missions/rov/2_15_Uncertain_Destinations.lua (quest rework C3, R3). One section (the mission current) with
// no handler: the Lua leaves the mission blank, since Cauterize's finish adds and completes it in one go and adds
// Ganged Up On. The reward table's next mission is kept as the Lua has it, though no handler here completes the
// mission.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class UncertainDestinations : MissionScript
    {
        public UncertainDestinations() : base(XI.Quests.MissionLog.RoV, "UNCERTAIN_DESTINATIONS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_15_Uncertain_Destinations";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.GangedUpOn,
            });

            // NOTE: This mission is left intentionally blank at this time, as there is no existing capture in which the
            // player lands on this mission.  All captures indicate that it is completed during Cauterize, and the
            // player is moved directly to Ganged Up On.

            // It is possible this mission was only used in the initial implementation of RoV, prior to future missions
            // becoming available.
            b.State(current: true);
        }
    }
}
