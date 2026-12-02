// Resonance (Rhapsodies of Vana'diel Mission 1-2, Log ID 13, Mission ID 2), a line-for-line port of
// scripts/missions/rov/1_02_Resonance.lua (quest rework C3, R1). Its one section (current, status 0): the Mhaura
// zone-in plays 368, whose finish completes the mission (Emissary from the Seas next) and sets status 2 (the Mhaura
// path); the Selbina zone-in plays 176, whose finish completes it and sets status 1 (the Selbina path). Kept as the Lua
// has it: each finish completes on any option, and sets the status only when mission:complete answers true, which it
// always does (the reward has no item).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class Resonance : MissionScript
    {
        public Resonance() : base(XI.Quests.MissionLog.RoV, "RESONANCE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_02_Resonance";

        // mission.areaId
        const int AreaId = MissionLog.Rov;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.EmissaryFromTheSeas,
            });

            b.State(current: true, status: 0)
                .OnZoneIn(Zone.Mhaura, q =>
                {
                    return QuestReply.Event(368);
                })
                .OnEventFinish(Zone.Mhaura, 368, q =>
                {
                    if (q.Mission.Complete())
                    {
                        // Set Status for Emissary from the Seas - Mhaura Path
                        q.Player.SetMissionStatus(AreaId, 2);
                    }
                })
                .OnZoneIn(Zone.Selbina, q =>
                {
                    return QuestReply.Event(176);
                })
                .OnEventFinish(Zone.Selbina, 176, q =>
                {
                    if (q.Mission.Complete())
                    {
                        // Set Status for Emissary from the Seas - Selbina Path
                        q.Player.SetMissionStatus(AreaId, 1);
                    }
                });
        }
    }
}
