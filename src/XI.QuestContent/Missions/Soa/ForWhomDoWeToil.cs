// For Whom Do We Toil? (Seekers of Adoulin Mission 2-5-2, Log ID 12, Mission ID 23), a line-for-line port of
// scripts/missions/soa/2_5_2_For_Whom_Do_We_Toil.lua (quest rework C3 S2). Sluice Gate #6 !pos -561.522 -7.500 60.002
// 258. Reward: the Note Detailing Seditious Plans, Aiming for Ygnas next. Its one section (current): Western Adoulin's
// Levil plays 126 (an event). In Rala Waterways, the zone-in plays 356 at status 0, whose finish sets status 1;
// Sluice Gate #6 plays 343 at status 1 while the mission's failCount var is under 3 and its Timer var has come
// (VanadielUniqueDay() or later), and at status 2 completes the mission and answers no action, else nothing from the
// mission; 343's finish on option 0 (the password entered right both times) completes the mission, on option 1 (a
// wrong password) adds 1 to failCount, on another option (no answer) sets status 2. In Eastern Adoulin, Wegellion
// plays 1504 (257, 9, 3) at a status over 0 while the mission's Option var is 0, whose finish sets Option 1. In the
// Celennia Memorial Library, Yefafa plays 1 and History 1003 (1) (events); 1003's update on option 1 (the char was
// shown the password) clears failCount and sets the Timer to tomorrow when failCount is 3, then updates the event
// with 284.
// Kept as the Lua has it: 343's finish on option 0 completes at any failCount; the zone-in plays 356 at status 0
// however the char came; 1504's finish sets Option on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ForWhomDoWeToil : MissionScript
    {
        public ForWhomDoWeToil() : base(XI.Quests.MissionLog.SoA, "FOR_WHOM_DO_WE_TOIL") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/2_5_2_For_Whom_Do_We_Toil";

        // mission.areaId
        const int AreaId = MissionLog.Soa;

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.NoteDetailingSeditiousPlans,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.AimingForYgnas,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(126))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.SluiceGate6).OnTrigger(q =>
                {
                    int missionStatus = q.Player.MissionStatus(AreaId);

                    if (missionStatus == 1 &&
                        q.Mission.Var("failCount") < 3 &&
                        q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(343);
                    }
                    else if (missionStatus == 2)
                    {
                        q.Mission.Complete();

                        return QuestReply.NoAction();
                    }

                    return null;
                })
                .OnZoneIn(Zone.RalaWaterways, q =>
                {
                    if (q.Player.MissionStatus(AreaId) == 0)
                    {
                        return QuestReply.Event(356);
                    }

                    return null;
                })
                .OnEventFinish(Zone.RalaWaterways, 343, q =>
                {
                    if (q.Option == 0)
                    {
                        // Password: HGSI entered correctly both times
                        q.Mission.Complete();
                    }
                    else if (q.Option == 1)
                    {
                        // Incorrect Password was Entered
                        q.Mission.IncrementVar("failCount", 1);
                    }
                    else
                    {
                        // Failed to answer, 'Of Course it won't help' during CS
                        q.Player.SetMissionStatus(AreaId, 2);
                    }
                })
                .OnEventFinish(Zone.RalaWaterways, 356, q =>
                {
                    q.Player.SetMissionStatus(AreaId, 1);
                })
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.Wegellion).OnTrigger(q =>
                {
                    if (q.Player.MissionStatus(AreaId) > 0 &&
                        q.Mission.Var("Option") == 0)
                    {
                        return QuestReply.ProgressEvent(1504, 257, 9, 3);
                    }

                    return null;
                })
                .OnEventFinish(Zone.EasternAdoulin, 1504, q =>
                {
                    q.Mission.SetVar("Option", 1);
                })
                .Npc(Zone.CelenniaMemorialLibrary, Npc.CelenniaMemorialLibrary.Yefafa).OnTrigger(QuestReply.Event(1))
                .Npc(Zone.CelenniaMemorialLibrary, Npc.CelenniaMemorialLibrary.History)
                    .OnTrigger(QuestReply.Event(1003, 1))
                .OnEventUpdate(Zone.CelenniaMemorialLibrary, 1003, q =>
                {
                    // Was shown the password
                    if (q.Option == 1)
                    {
                        if (q.Mission.Var("failCount") == 3)
                        {
                            q.Mission.SetVar("failCount", 0);
                            q.Mission.SetVar("Timer", q.Player.VanadielUniqueDay + 1);
                        }

                        q.Player.UpdateEvent(284);
                    }
                });
        }
    }
}
