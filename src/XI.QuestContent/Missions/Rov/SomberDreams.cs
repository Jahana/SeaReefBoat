// Somber Dreams (Rhapsodies of Vana'diel Mission 2-18, Log ID 13, Mission ID 86), a line-for-line port of
// scripts/missions/rov/2_18_Somber_Dreams.lua (quest rework C3, R3). qm_cetus !pos -127.055 -7.849 600.22 89. Its one
// section (current), in Grauberg [S]: qm_cetus at the Status var 0 spawns Cetus (the zone's first entity of that name),
// claimed by the char, and shows SENSE_OF_FOREBODING at Message priority when Cetus is not up; at Status 1 it plays the
// progress event 48, whose finish sets Status 2. qm_conflux at Status 2 plays the progress event 49 (89, 23, 2964, 0,
// 0, 6881300, 0, 0); 49's finish on option 99 moves the char to the Walk of Echoes (-700.042, 0.4, -441.301, 192).
// Cetus's death sets Status 1 and the Abyssal Purveyor title for every alliance member in the zone who has the mission
// current (OnMobDeath's ForAlliance loop runs the handler once per member). The Walk of Echoes' zone-in from Grauberg
// [S] at Status 2 plays 28 when xi.rhapsodies.charactersAvailable answers true (Lilisette and Cait Sith, whom Somber
// Dreams needs, are not in a WotG mission that holds them); 28's update on option 1 answers 3 with WotG Maiden of the
// Dusk completed, else 0; 28's finish on option 1 completes the mission (Of Light and Darkness next). Kept as the Lua
// has it: qm_cetus with Cetus up at Status 0, and at Status 2 or more, returns nothing (qm_cetus has no script and no
// DefaultActions entry: a release), as does qm_conflux below Status 2; the death handler ignores who killed; 28's
// finish ignores mission:complete's answer; a rezone keeps the previous zone, so a rezone in the Walk of Echoes at
// Status 2 plays 28 again.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class SomberDreams : MissionScript
    {
        public SomberDreams() : base(XI.Quests.MissionLog.RoV, "SOMBER_DREAMS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_18_Somber_Dreams";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.OfLightAndDarkness,
            });

            b.State(current: true)
                .Npc(Zone.GraubergS, Npc.GraubergS.qmcetus).OnTrigger(q =>
                {
                    int missionStatus = q.Mission.Var("Status");

                    if (missionStatus == 0)
                    {
                        int nmCetus = q.Player.MobIdByName(Npc.GraubergS.Cetus);

                        if (!q.Player.MobIsSpawnedById(nmCetus))
                        {
                            q.Player.SpawnMobById(nmCetus, claim: true);

                            return QuestReply.MessageSpecial(Text.GraubergS.SENSE_OF_FOREBODING);
                        }
                    }
                    else if (missionStatus == 1)
                    {
                        // NOTE: The second-to-last parameter appears to be progress-based for previous WotG missions;
                        // however, has no impact on this event.

                        return QuestReply.ProgressEvent(48);
                    }

                    return null;
                })
                .Npc(Zone.GraubergS, Npc.GraubergS.qmconflux).OnTrigger(q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        return QuestReply.ProgressEvent(49, 89, 23, 2964, 0, 0, 6881300, 0, 0);
                    }

                    return null;
                })
                .Npc(Zone.GraubergS, Npc.GraubergS.Cetus).OnMobDeath(q =>
                {
                    // NOTE: Current Cetus implementation is set to level 150 until fully implemented.  In addition,
                    // when this mob is implemented, there is a 15 minute (non-displayed) timer mechanice for fight
                    // length, and on failure, the player must zone prior to being able to pop again.  Logging out does
                    // not stop this timer.

                    q.Mission.SetVar("Status", 1);
                    q.Player.SetTitle(Title.AbyssalPurveyor);
                })
                .OnEventFinish(Zone.GraubergS, 48, q =>
                {
                    q.Mission.SetVar("Status", 2);
                })
                .OnEventFinish(Zone.GraubergS, 49, q =>
                {
                    if (q.Option == 99)
                    {
                        q.Player.SetPos(-700.042, 0.4, -441.301, 192, Zone.WalkOfEchoes);
                    }
                })
                .OnZoneIn(Zone.WalkOfEchoes, q =>
                {
                    // TODO: Find if there's a message displayed if not charactersAvailable.  At this time, the event
                    // will not trigger, and mission will not be completed.

                    if (q.Player.PreviousZone == Zone.GraubergS &&
                        q.Mission.Var("Status") == 2 &&
                        q.Player.RhapsodiesCharactersAvailable())
                    {
                        return QuestReply.Event(28);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.WalkOfEchoes, 28, q =>
                {
                    if (q.Option == 1)
                    {
                        int wotgProgress =
                            q.Player.HasCompletedMission(MissionLog.Wotg, Mission.Wotg.MaidenOfTheDusk) ? 3 : 0;

                        // NOTE: There are two impacted lines that depend on the below update parameter.  First is
                        // "Come off it!" where if parameter is 0, it will not display Cait Sith's name, and if non-zero
                        // it will.  The last change is if 3, Lilisette disappears back to her new realm (post-Maiden of
                        // the Dusk), as opposed to running off.

                        q.Player.UpdateEvent(wotgProgress);
                    }
                })
                .OnEventFinish(Zone.WalkOfEchoes, 28, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Mission.Complete();
                    }
                });
        }
    }
}
