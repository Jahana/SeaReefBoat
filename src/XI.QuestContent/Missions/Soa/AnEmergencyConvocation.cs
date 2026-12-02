// An Emergency Convocation (Seekers of Adoulin Mission 4-4-4, Log ID 12, Mission ID 98), a line-for-line port of
// scripts/missions/soa/4_4_4_An_Emergency_Convocation.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256,
// Ploh Trishbahk !pos 100.580 -40.150 -63.830 257. Its one section (current):
// - Western Adoulin's Levil plays an event 40 (256, 0, 5, 975, 3551, 1487, 975, 4);
// - Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1535 (0, 16744959, utils.MAX_UINT32 - 1, 0, 4063, 1999,
//   1985, 0) while the mission's mustZone is not set (A Grave Mistake sets it), else a progressEvent 1542 (257, 0, 5,
//   0, 4061, 1999, 1999, 0);
// - Eastern Adoulin's zone-in plays 1551 at Status 1, 1552 at Status 2; 1551's update on option 1 sends
//   updateEvent(0, 0, 1, 975, 4063, 1999, 1999, 4);
// - 1535's finish sets the Status var to 1, 1551's to 2, each sending the char to Eastern Adoulin (setPos 91.751 -40
//   -63.998, rotation 127); 1552's finish completes the mission (Balamor the Deathborne Xol next) and, when the
//   completion answers true, sets Balamor the Deathborne Xol's Timer var to tomorrow (VanadielUniqueDay() + 1).
// Kept as the Lua has it: the finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AnEmergencyConvocation : MissionScript
    {
        public AnEmergencyConvocation() : base(XI.Quests.MissionLog.SoA, "AN_EMERGENCY_CONVOCATION") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_4_4_An_Emergency_Convocation";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.BalamorTheDeathborneXol,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 5, 975, 3551, 1487, 975, 4))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (!q.Mission.MustZone)
                    {
                        return QuestReply.ProgressEvent(1535, 0, 16744959, unchecked((int)(uint.MaxValue - 1)), 0, 4063,
                            1999, 1985, 0);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(1542, 257, 0, 5, 0, 4061, 1999, 1999, 0);
                    }
                })
                .OnZoneIn(Zone.EasternAdoulin, q =>
                {
                    int missionStatus = q.Mission.Var("Status");

                    if (missionStatus == 1)
                    {
                        return QuestReply.Event(1551);
                    }
                    else if (missionStatus == 2)
                    {
                        return QuestReply.Event(1552);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.EasternAdoulin, 1551, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(0, 0, 1, 975, 4063, 1999, 1999, 4);
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1535, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(91.751, -40, -63.998, 127, Zone.EasternAdoulin);
                })
                .OnEventFinish(Zone.EasternAdoulin, 1551, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.SetPos(91.751, -40, -63.998, 127, Zone.EasternAdoulin);
                })
                .OnEventFinish(Zone.EasternAdoulin, 1552, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.BalamorTheDeathborneXol, "Timer",
                            q.Player.VanadielUniqueDay + 1);
                    }
                });
        }
    }
}
