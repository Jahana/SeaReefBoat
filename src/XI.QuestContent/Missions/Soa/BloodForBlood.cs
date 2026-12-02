// Blood for Blood (Seekers of Adoulin Mission 5-3-3, Log ID 12, Mission ID 120), a line-for-line port of
// scripts/missions/soa/5_3_3_Blood_for_Blood.lua (quest rework C3 S8). Ominous Postern !pos 118 37.5 20 277. Its one
// section (current): Ra'Kaznar Turris' Ominous Postern plays a progressEvent 2 (277, 3823678, 1756, 0, 277, 1, 0, 0),
// whose finish completes the mission (Reckoning next).
// Kept as the Lua has it: 2's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class BloodForBlood : MissionScript
    {
        public BloodForBlood() : base(XI.Quests.MissionLog.SoA, "BLOOD_FOR_BLOOD") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_3_3_Blood_for_Blood";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Reckoning,
            });

            b.State(current: true)
                .Npc(Zone.RakaznarTurris, Npc.RakaznarTurris.OminousPostern)
                .OnTrigger(QuestReply.ProgressEvent(2, 277, 3823678, 1756, 0, 277, 1, 0, 0))
                .OnEventFinish(Zone.RakaznarTurris, 2, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
