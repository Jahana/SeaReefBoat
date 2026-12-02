// Sacrifice (Rhapsodies of Vana'diel Mission 2-17, Log ID 13, Mission ID 83), a line-for-line port of
// scripts/missions/rov/2_17_Sacrifice.lua (quest rework C3, R3). Ornate Door (_521) !pos -700 -20.25 -303.398 89. Its
// one section (current): in the Walk of Echoes the zone-in plays 26 below WotG Fate in Haze (25) when
// xi.rhapsodies.charactersAvailable answers true (Lilisette and Cait Sith, whom Sacrifice needs, are not in a WotG
// mission that holds them); 26's finish sets the Status var 1. The Ornate Door, at Status 1 or less: when
// charactersAvailable answers false it shows CANNOT_PROGRESS_MISSION (0, 2); else with the Crystal War quest A
// Forbidden Reunion accepted CANNOT_PROGRESS_QUEST (0, 1); else with Champion of the Dawn accepted
// CANNOT_PROGRESS_QUEST (0, 0); else it plays the progress event 27 (0, 0, 0, 3000, 0, 0, 0, 0), whose finish sets
// Status 2 and moves the char to Grauberg [S] (-123.494, -8.006, 599.561, 126). Grauberg [S]'s zone-in at Status 2
// plays 47, whose finish completes the mission (Somber Dreams next). Kept as the Lua has it: the door's messages are
// player:messageSpecial and the talk returns nothing, so the door falls through: another container's reply follows if
// one answers (WotG When Wills Collide's 1 at its Status 0, Maiden of the Dusk's 5 at its Status 2), else nothing
// answers (no script, no default: a release); the zone-in plays 26 whatever the Status, so a char at Status 2 who
// zones into the Walk of Echoes again sees 26 and goes back to Status 1; the finishes read no option and ignore
// mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class Sacrifice : MissionScript
    {
        public Sacrifice() : base(XI.Quests.MissionLog.RoV, "SACRIFICE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_17_Sacrifice";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.SomberDreams,
            });

            b.State(current: true)
                .Npc(Zone.WalkOfEchoes, Npc.WalkOfEchoes._521).OnTrigger(q =>
                {
                    // NOTE: These initial checks are intentional fallthroughs to other potential calls to allow for the
                    // message to be displayed and still trigger other events or default action to match retail
                    // behavior.  This also implements a non-retail behavior by displaying the proper message for
                    // "Champion of the Dawn" blocking status, in which retail displays "A Forbidden Reunion" for both
                    // blocking quests.

                    if (q.Mission.Var("Status") <= 1)
                    {
                        if (!q.Player.RhapsodiesCharactersAvailable())
                        {
                            q.Text.Special(Text.WalkOfEchoes.CANNOT_PROGRESS_MISSION, 0, 2);
                        }
                        else if (q.Player.QuestStatus(XI.Quests.QuestLog.CrystalWar, "A_FORBIDDEN_REUNION") ==
                                 XI.Quests.QuestStatus.Accepted)
                        {
                            q.Text.Special(Text.WalkOfEchoes.CANNOT_PROGRESS_QUEST, 0, 1);
                        }
                        else if (q.Player.QuestStatus(XI.Quests.QuestLog.CrystalWar, "CHAMPION_OF_THE_DAWN") ==
                                 XI.Quests.QuestStatus.Accepted)
                        {
                            q.Text.Special(Text.WalkOfEchoes.CANNOT_PROGRESS_QUEST, 0, 0);
                        }
                        else
                        {
                            // NOTE: Parameter 1 changes, but no text change was noted in comparisons.  The below event
                            // call is not modified at this time.

                            // WotG Minimum  : 0, 0, 0
                            // Fate in Haze  : 0, 0, 0
                            // WotG Complete : 1, 0, 0

                            return QuestReply.ProgressEvent(27, 0, 0, 0, 3000, 0, 0, 0, 0);
                        }
                    }

                    return null;
                })
                .OnZoneIn(Zone.WalkOfEchoes, q =>
                {
                    // TODO: This event was observed with a character at minimum requirements for the mission, but not
                    // seen while Fate in Haze was active, or WotG and additional quests completed.  This may need to be
                    // updated over time as more data becomes available.

                    if (q.Player.CurrentMission(MissionLog.Wotg) < Mission.Wotg.FateInHaze &&
                        q.Player.RhapsodiesCharactersAvailable())
                    {
                        return QuestReply.Event(26);
                    }

                    return null;
                })
                .OnEventFinish(Zone.WalkOfEchoes, 26, q =>
                {
                    q.Mission.SetVar("Status", 1);
                })
                .OnEventFinish(Zone.WalkOfEchoes, 27, q =>
                {
                    q.Mission.SetVar("Status", 2);
                    q.Player.SetPos(-123.494, -8.006, 599.561, 126, Zone.GraubergS);
                })
                .OnZoneIn(Zone.GraubergS, q =>
                {
                    if (q.Mission.Var("Status") == 2)
                    {
                        return QuestReply.Event(47);
                    }

                    return null;
                })
                .OnEventFinish(Zone.GraubergS, 47, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
