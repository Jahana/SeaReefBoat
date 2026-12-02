// Prime Number (Rhapsodies of Vana'diel Mission 2-12, Log ID 13, Mission ID 68; the Lua header says "Take Wing" and
// 2-7), a line-for-line port of scripts/missions/rov/2_12_Prime_Number.lua (quest rework C3, R3). Section 1 (current):
// Alzadaal Undersea Ruins' zone-in plays 124; 124's finish completes the mission (From the Ruins next) and, when the
// completion succeeds, sets the Option var 1 (after mission:complete's cleanup, so it stays). Section 2 (the mission
// completed, that is a later RoV mission current, id 68 being 64 or more, and the Option var 1): The Shrouded Maw's
// zone-in plays 12, whose finish sets Option 0. Kept as the Lua has it: the finishes read no option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class PrimeNumber : MissionScript
    {
        public PrimeNumber() : base(XI.Quests.MissionLog.RoV, "PRIME_NUMBER") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_12_Prime_Number";

        // mission.areaId, mission.missionId
        const int AreaId = MissionLog.Rov;
        const int MissionId = Mission.Rov.PrimeNumber;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.FromTheRuins,
            });

            b.State(current: true)
                .OnZoneIn(Zone.AlzadaalUnderseaRuins, q => QuestReply.Event(124))
                .OnEventFinish(Zone.AlzadaalUnderseaRuins, 124, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Mission.SetVar("Option", 1);
                    }
                });

            b.State(current: null, when: q =>
                    q.Player.HasCompletedMission(AreaId, MissionId) &&
                    q.Mission.Var("Option") == 1)
                .OnZoneIn(Zone.TheShroudedMaw, q => QuestReply.Event(12))
                .OnEventFinish(Zone.TheShroudedMaw, 12, q =>
                {
                    q.Mission.SetVar("Option", 0);
                });
        }
    }
}
