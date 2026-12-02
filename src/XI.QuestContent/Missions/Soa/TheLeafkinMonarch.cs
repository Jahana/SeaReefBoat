// The Leafkin Monarch (Seekers of Adoulin Mission 2-7-2, Log ID 12, Mission ID 34), a line-for-line port of
// scripts/missions/soa/2_7_2_The_Leafkin_Monarch.lua (quest rework C3 S2). Ploh Trishbahk's trigger area !pos 100.580
// -40.150 -63.830 257. Its one section (current): entering Eastern Adoulin's trigger area 1 (the cuboid 7 yalms around
// Ploh Trishbahk, registered by the zone's onInitialize) plays 1507, whose finish completes the mission (Yggdrasil
// next) and, when the completion answers true, sets Yggdrasil's Timer var to tomorrow (VanadielUniqueDay() + 1).
// Kept as the Lua has it: 1507's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheLeafkinMonarch : MissionScript
    {
        public TheLeafkinMonarch() : base(XI.Quests.MissionLog.SoA, "THE_LEAFKIN_MONARCH") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_7_2_The_Leafkin_Monarch";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Yggdrasil,
            });

            b.State(current: true)
                .OnTriggerAreaEnter(Zone.EasternAdoulin, 1, q => QuestReply.ProgressEvent(1507))
                .OnEventFinish(Zone.EasternAdoulin, 1507, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.Yggdrasil, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                    }
                });
        }
    }
}
