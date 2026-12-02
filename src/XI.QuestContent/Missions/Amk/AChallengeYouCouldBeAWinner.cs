// A Challenge! You Could Be a Winner (A Moogle Kupo d'Etat Mission 13, Log ID 10, Mission ID 12), a line-for-line
// port of scripts/missions/amk/13_A_Challenge_You_Could_Be_a_Winner.lua (quest rework C3 A3), its puzzle helpers in
// AmkPuzzles. The var progress is the mission's (Mission[10][12]progress); the [p1]/[p2]/[p3] vars are its local
// vars. Six sections, each for the AMK mission this one or later unless said:
//   1 (no Gauntlet Challenge Kupon): Castle Zvahl Baileys' Shadowy Pillar 100 (3), whose finish sets progress 1 from
//   0;
//   2-a (progress 1 or a later mission; no Pocket Mogbomb, no Trivia Challenge Kupon; no need to zone): Beaucedine's
//   Lonely Evergreen 504, whose finish sets progress 1 from 0 and, on option 1, the need to zone;
//   2-b (progress 1; no Mogbomb, no Trivia Kupon; the need to zone): the Evergreen 503; the Goblin Grenadier without
//   the Map of the Northlands Area 509 (an event), with no pip set 508 (the map), else the day hint and 507 (hints
//   used + 2, the answer, the map, the Mogbomb, the map); each of the six pips puzzle one's event (AmkPuzzles);
//   507's update zeroes the map markers; 507's finish counts a hint (options 1, 2), resets the puzzle (3), or on a
//   right answer (5, 6, 7) clears the need to zone, gives the Mogbomb and, for 5 and 6, 300 or 180 seconds of Flee;
//   508's finish rolls the pip set (1..10, the answer + 1);
//   2-c (progress 1; the Mogbomb): the Evergreen 502 (the Mogbomb, the Trivia Kupon); the Grenadier the take-prize
//   reminder; 502's finish takes the Mogbomb, gives the Trivia Kupon, progress 2;
//   3 (progress 2; the Trivia Kupon): the Evergreen 501 (the kupon); Xarcabard's three Option NPCs puzzle two's
//   trigger, 200's update and finish puzzle two's (AmkPuzzles);
//   4 (progress 3; the Gauntlet Kupon): the Option NPCs puzzle two's trigger; the Shadowy Pillar 100 (1 without the
//   need to zone, else 2); the Flame of Fate removes Level Restriction, then 101 (4 without the need to zone, 1 past
//   the time limit, else 2); 100's finish on option 1 starts the run (the need to zone, the eight-minute limit, Level
//   Restriction, then Invisible, Deodorize and Sneak for 3-7 minutes times SNEAK_INVIS_DURATION_MULTIPLIER), on
//   option 2 refreshes the three; 101's finish on option 1 gives the Festival Souvenir Kupon, takes the Gauntlet
//   Kupon, progress 4, then with a time limit set restores MP and HP and clears it;
//   5 (progress 4; the Festival Kupon): the Flame of Fate 101 (3); Castle Zvahl Keep's Ominous Pillar 100 (1 and the
//   cohort rolled and kept on the NPC when none is chosen, else 2; the cohort - 1); each Craggy Pillar its event
//   (right or wrong, its cohort, 1, its place, the cohort - 1) once a cohort is chosen, else NOTHING_OUT_OF_ORDINARY;
//   100's finish keeps the NPC's cohort on any option but 0; 101-104's finish puzzle four's;
//   6 (the mission current; progress 5; the Mega Bonanza Kupon): the Throne Room's _4l1 4 (165), whose finish
//   completes the mission (Smash! A Malevolent Menace next).
// Kept as the Lua has it: GRENADIER_DAY_HINT and GRENADIER_TAKE_PRIZE are not in Beaucedine Glacier's IDs.lua, so
// the Grenadier's messageSpecial raises (q.Text.SpecialOrNil): with a pip set 507 is never played, so 507's update
// and finish are never reached, and the Mogbomb's reminder raises before its nil reply; with no pip set (0, or the
// reset of option 3) a pip raises at pipSets[-1]; section 1's check refuses only while the Gauntlet Kupon is held,
// and 101's finish takes it, so a char past puzzle three gets section 1's pillar (100 (3)) again; section 2-a's check
// holds for any later mission without the Mogbomb or the Trivia Kupon; a Craggy Pillar's place is not read by the
// finish.
using System;
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class AChallengeYouCouldBeAWinner : MissionScript
    {
        // xi.effect
        private const int Flee = 32;
        private const int Invisible = 69;
        private const int Deodorize = 70;
        private const int Sneak = 71;
        private const int LevelRestriction = 143;

        public AChallengeYouCouldBeAWinner() : base(XI.Quests.MissionLog.AMK, "A_CHALLENGE_YOU_COULD_BE_A_WINNER") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/13_A_Challenge_You_Could_Be_a_Winner";

        // currentMission >= mission.missionId
        private static bool ThisOrLater(IQuestCheck q) =>
            q.Player.CurrentMission(MissionLog.Amk) >= Mission.Amk.AChallengeYouCouldBeAWinner;

        // https://www.bg-wiki.com/ffxi/Kupo_Mission_13 : "The effect durations are random. They can be 3-7 minutes
        // long. "
        private static int BuffDuration(IQuestContext q) =>
            (int)Math.Floor(q.Player.RandomInt(3, 7) * 60 * q.Settings.MainNumber("SNEAK_INVIS_DURATION_MULTIPLIER"));

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.SmashAMalevolentMenace,
            });

            // Part 1: Castle Zvahl Baileys
            b.State(current: null, when: q =>
                    ThisOrLater(q) &&
                    !q.Player.HasKeyItem(KeyItem.GauntletChallengeKupon))
                .Npc(Zone.CastleZvahlBaileys, Npc.CastleZvahlBaileys.ShadowyPillar)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(100, 3);
                })
                .OnEventFinish(Zone.CastleZvahlBaileys, 100, q =>
                {
                    if (q.Mission.Var("progress") == 0)
                    {
                        q.Mission.SetVar("progress", 1);
                    }
                });

            // Part 2-a: Beaucedine Glacier
            b.State(current: null, when: q =>
                    ThisOrLater(q) &&
                    (q.Mission.Var("progress") == 1 ||
                    q.Player.CurrentMission(MissionLog.Amk) > Mission.Amk.AChallengeYouCouldBeAWinner) &&
                    !q.Player.HasKeyItem(KeyItem.PocketMogbomb) &&
                    !q.Player.HasKeyItem(KeyItem.TriviaChallengeKupon) &&
                    q.Player.NeedToZone == false)
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.LonelyEvergreen)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(504);
                })
                .OnEventFinish(Zone.BeaucedineGlacier, 504, q =>
                {
                    if (q.Mission.Var("progress") == 0)
                    {
                        q.Mission.SetVar("progress", 1);
                    }

                    if (q.Option == 1)
                    {
                        q.Player.SetNeedToZone(true);
                    }
                });

            // Part 2-b: Beaucedine Glacier - Puzzle 1
            b.State(current: null, when: q =>
                    ThisOrLater(q) &&
                    q.Mission.Var("progress") == 1 &&
                    !q.Player.HasKeyItem(KeyItem.PocketMogbomb) &&
                    !q.Player.HasKeyItem(KeyItem.TriviaChallengeKupon) &&
                    q.Player.NeedToZone == true)
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.LonelyEvergreen)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(503);
                })
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.GoblinGrenadier)
                .OnTrigger(q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.MapOfTheNorthlandsArea))
                    {
                        return QuestReply.Event(509);
                    }

                    int answer = q.Mission.LocalVar("[p1]pipSet") - 1;

                    if (answer < 0)
                    {
                        return QuestReply.ProgressEvent(508, KeyItem.MapOfTheNorthlandsArea);
                    }
                    else
                    {
                        int today = q.Player.VanadielDayOfTheWeek;
                        int tomorrow = (today + 1) % 8;
                        int hintsUsed = q.Mission.LocalVar("[p1]hintsUsed");

                        // zones[player:getZoneID()].text.GRENADIER_DAY_HINT: not in Beaucedine's IDs.lua, so nil
                        q.Text.SpecialOrNil(new ZoneText(Zone.BeaucedineGlacier, "GRENADIER_DAY_HINT"), today,
                                            tomorrow);

                        return QuestReply.ProgressEvent(
                            507,
                            hintsUsed + 2,
                            answer,
                            KeyItem.MapOfTheNorthlandsArea,
                            KeyItem.PocketMogbomb,
                            KeyItem.MapOfTheNorthlandsArea);
                    }
                })
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.NorthwesternPip)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleOneOnTrigger(q, 1);
                })
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.WesternPip)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleOneOnTrigger(q, 2);
                })
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.SouthwesternPip)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleOneOnTrigger(q, 3);
                })
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.NortheasternPip)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleOneOnTrigger(q, 4);
                })
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.EasternPip)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleOneOnTrigger(q, 5);
                })
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.SoutheasternPip)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleOneOnTrigger(q, 6);
                })
                .OnEventUpdate(Zone.BeaucedineGlacier, 507, q =>
                {
                    // This updateEvent updates the markers on the map to track which pips have already been found,
                    // and can alter what the map shows when a pip is checked.  If not called here, the args
                    // for hints used and answer get input as markers and erroneously show incorrect pips
                    // All zeros = only show what have been found so far
                    q.Player.UpdateEvent(0, 0, 0, 0, 0, 0);
                })
                .OnEventFinish(Zone.BeaucedineGlacier, 507, q =>
                {
                    if (
                        q.Option == 1 || // Used first hint
                        q.Option == 2)   // Used second hint
                    {
                        int hintsUsed = q.Mission.LocalVar("[p1]hintsUsed");
                        q.Mission.SetLocalVar("[p1]hintsUsed", hintsUsed + 1);
                    }
                    else if (q.Option == 3)
                    {
                        // wrong answer, reset puzzle
                        q.Mission.SetLocalVar("[p1]pipSet", 0);
                        q.Mission.SetLocalVar("[p1]hintsUsed", 0);
                        q.Player.SetNeedToZone(false);
                    }
                    // elseif option == 4 then
                    //     Player chooses to exit the chat, or tries to get a third hint,
                    //     which doesn't exist.  Two hints max
                    else if (
                        q.Option == 5 || // Correct answer, no hints used
                        q.Option == 6 || // Correct answer, one hint used
                        q.Option == 7)   // Correct answer, two hints used
                    {
                        q.Player.SetNeedToZone(false);
                        q.Player.GiveKeyItem(KeyItem.PocketMogbomb);

                        // Add flee affect, base 5 minutes for no hints used, 3 for 1 hint, no flee for 2 hints
                        if (q.Option == 5 || q.Option == 6)
                        {
                            int fleeDuration = q.Option == 5 ? 300 : 180;
                            q.Player.AddStatusEffectForDuration(Flee, 10000, fleeDuration);
                        }
                    }
                })
                .OnEventFinish(Zone.BeaucedineGlacier, 508, q =>
                {
                    // Pipset offset by 1 to account for saving 0 as a variable.  When retrieving, subtract 1
                    q.Mission.SetLocalVar("[p1]pipSet", q.Player.RandomInt(1, 10)); // range: 0 - 9
                });

            // Part 2-c: Beaucedine Glacier
            b.State(current: null, when: q =>
                    ThisOrLater(q) &&
                    q.Mission.Var("progress") == 1 &&
                    q.Player.HasKeyItem(KeyItem.PocketMogbomb))
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.LonelyEvergreen)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(502, KeyItem.PocketMogbomb, KeyItem.TriviaChallengeKupon);
                })
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.GoblinGrenadier)
                .OnTrigger(q =>
                {
                    // Reminder to take mogbomb to lonely evergreen moogle (zones[player:getZoneID()].text
                    // .GRENADIER_TAKE_PRIZE: not in Beaucedine's IDs.lua, so nil)
                    q.Text.SpecialOrNil(new ZoneText(Zone.BeaucedineGlacier, "GRENADIER_TAKE_PRIZE"),
                                        KeyItem.PocketMogbomb);
                    return null;
                })
                .OnEventFinish(Zone.BeaucedineGlacier, 502, q =>
                {
                    q.Player.DelKeyItem(KeyItem.PocketMogbomb);
                    q.Player.GiveKeyItem(KeyItem.TriviaChallengeKupon);
                    q.Mission.SetVar("progress", 2);
                });

            // Part 3: Xarcabard - Puzzle 2
            b.State(current: null, when: q =>
                    ThisOrLater(q) &&
                    q.Mission.Var("progress") == 2 &&
                    q.Player.HasKeyItem(KeyItem.TriviaChallengeKupon))
                .Npc(Zone.BeaucedineGlacier, Npc.BeaucedineGlacier.LonelyEvergreen)
                .OnTrigger(q =>
                {
                    // Reminder text
                    return QuestReply.ProgressEvent(501, KeyItem.TriviaChallengeKupon);
                })
                .Npc(Zone.Xarcabard, Npc.Xarcabard.OptionOne)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleTwoOnTrigger(q);
                })
                .Npc(Zone.Xarcabard, Npc.Xarcabard.OptionTwo)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleTwoOnTrigger(q);
                })
                .Npc(Zone.Xarcabard, Npc.Xarcabard.OptionThree)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleTwoOnTrigger(q);
                })
                .OnEventUpdate(Zone.Xarcabard, 200, q =>
                {
                    AmkPuzzles.PuzzleTwoOnEventUpdate(q);
                })
                .OnEventFinish(Zone.Xarcabard, 200, q =>
                {
                    AmkPuzzles.PuzzleTwoOnEventFinish(q);
                });

            // Part 4: Castle Zvahl Baileys - Puzzle 3
            b.State(current: null, when: q =>
                    ThisOrLater(q) &&
                    q.Mission.Var("progress") == 3 &&
                    q.Player.HasKeyItem(KeyItem.GauntletChallengeKupon))
                .Npc(Zone.Xarcabard, Npc.Xarcabard.OptionOne)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleTwoOnTrigger(q);
                })
                .Npc(Zone.Xarcabard, Npc.Xarcabard.OptionTwo)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleTwoOnTrigger(q);
                })
                .Npc(Zone.Xarcabard, Npc.Xarcabard.OptionThree)
                .OnTrigger(q =>
                {
                    return AmkPuzzles.PuzzleTwoOnTrigger(q);
                })
                .Npc(Zone.CastleZvahlBaileys, Npc.CastleZvahlBaileys.ShadowyPillar)
                .OnTrigger(q =>
                {
                    if (!q.Player.NeedToZone)
                    {
                        return QuestReply.ProgressEvent(100, 1);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(100, 2);
                    }
                })
                .Npc(Zone.CastleZvahlBaileys, Npc.CastleZvahlBaileys.FlameofFate)
                .OnTrigger(q =>
                {
                    q.Player.DelStatusEffect(LevelRestriction);

                    if (!q.Player.NeedToZone)
                    {
                        return QuestReply.ProgressEvent(101, 4);
                    }
                    else if (q.Mission.LocalVar("[p3]timeLimit") < q.Player.SystemTime)
                    {
                        return QuestReply.ProgressEvent(101, 1);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(101, 2);
                    }
                })
                .OnEventFinish(Zone.CastleZvahlBaileys, 100, q =>
                {
                    if (q.Option == 1)
                    {
                        // Start run
                        q.Player.SetNeedToZone(true);
                        // utils.minutes(8)
                        q.Mission.SetLocalVar("[p3]timeLimit", q.Player.SystemTime + 8 * 60);
                        q.Player.AddStatusEffectWithPower(LevelRestriction, 1);

                        int buffDuration = BuffDuration(q);
                        q.Player.AddStatusEffectForDuration(Invisible, 1, buffDuration, 10);
                        q.Player.AddStatusEffectForDuration(Deodorize, 1, buffDuration, 10);
                        q.Player.AddStatusEffectForDuration(Sneak, 1, buffDuration, 10);
                    }
                    else if (q.Option == 2)
                    {
                        // Player came back to refresh buffs
                        int buffDuration = BuffDuration(q);
                        q.Player.AddStatusEffectForDuration(Invisible, 1, buffDuration, 10);
                        q.Player.AddStatusEffectForDuration(Deodorize, 1, buffDuration, 10);
                        q.Player.AddStatusEffectForDuration(Sneak, 1, buffDuration, 10);
                    }
                })
                .OnEventFinish(Zone.CastleZvahlBaileys, 101, q =>
                {
                    if (q.Option == 1)
                    {
                        // Won the game!
                        q.Player.GiveKeyItem(KeyItem.FestivalSouvenirKupon);
                        q.Player.DelKeyItem(KeyItem.GauntletChallengeKupon);

                        // Advance to puzzle 4
                        q.Mission.SetVar("progress", 4);
                    }

                    if (q.Mission.LocalVar("[p3]timeLimit") > 0)
                    {
                        q.Player.SetMP(q.Player.MaxMP);
                        q.Player.SetHP(q.Player.MaxHP);
                        q.Mission.SetLocalVar("[p3]timeLimit", 0);
                    }
                });

            // Part 5: Castle Zvahl Keep - Puzzle 4
            b.State(current: null, when: q =>
                    ThisOrLater(q) &&
                    q.Mission.Var("progress") == 4 &&
                    q.Player.HasKeyItem(KeyItem.FestivalSouvenirKupon))
                .Npc(Zone.CastleZvahlBaileys, Npc.CastleZvahlBaileys.FlameofFate)
                .OnTrigger(q =>
                {
                    // Reminder text
                    return QuestReply.ProgressEvent(101, 3);
                })
                .Npc(Zone.CastleZvahlKeep, Npc.CastleZvahlKeep.OminousPillar)
                .OnTrigger(q =>
                {
                    int correctCohortIdx = q.Mission.Var("cohortIdx");
                    int eventArg = 2;

                    if (correctCohortIdx == 0)
                    {
                        correctCohortIdx = q.Player.RandomInt(1, 4);
                        // Save cohort temporarily
                        q.Npc.SetLocalVar("cohortIdx", correctCohortIdx);
                        eventArg = 1;
                    }

                    return QuestReply.ProgressEvent(100, eventArg, correctCohortIdx - 1);
                })
                .Npc(Zone.CastleZvahlKeep, Npc.CastleZvahlKeep.CraggyPillar)
                .OnTrigger(q =>
                {
                    var craggyPillars = q.Player.NpcIdsOf("CRAGGY_PILLAR");
                    int id = q.Npc.Id;
                    (int EventId, int CohortIdx, int Location) crag =
                        id == craggyPillars[0] ? (101, 1, 0) : // Kupignol
                        id == craggyPillars[1] ? (102, 3, 1) : // Kupert
                        id == craggyPillars[2] ? (103, 2, 2) : // Kupuckl
                        id == craggyPillars[3] ? (104, 0, 3) : // Kupatete
                        throw new InvalidOperationException($"attempt to index a nil value (cohorts[{id}])");
                    int correctCohortIdx = q.Mission.Var("cohortIdx") - 1;
                    int result = 2; // Wrong answer

                    if (crag.CohortIdx == correctCohortIdx)
                    {
                        result = 1; // Correct answer
                    }

                    if (correctCohortIdx >= 0)
                    {
                        return QuestReply.ProgressEvent(crag.EventId, result, crag.CohortIdx, 1, crag.Location,
                                                        correctCohortIdx);
                    }
                    else
                    {
                        return QuestReply.MessageSpecial(Text.CastleZvahlKeep.NOTHING_OUT_OF_ORDINARY);
                    }
                })
                .OnEventFinish(Zone.CastleZvahlKeep, 100, q =>
                {
                    if (q.Option != 0)
                    {
                        q.Mission.SetVar("cohortIdx", q.Npc.LocalVar("cohortIdx"));
                    }
                })
                .OnEventFinish(Zone.CastleZvahlKeep, 101, q =>
                {
                    AmkPuzzles.PuzzleFourOnEventFinish(q);
                })
                .OnEventFinish(Zone.CastleZvahlKeep, 102, q =>
                {
                    AmkPuzzles.PuzzleFourOnEventFinish(q);
                })
                .OnEventFinish(Zone.CastleZvahlKeep, 103, q =>
                {
                    AmkPuzzles.PuzzleFourOnEventFinish(q);
                })
                .OnEventFinish(Zone.CastleZvahlKeep, 104, q =>
                {
                    AmkPuzzles.PuzzleFourOnEventFinish(q);
                });

            // Part 6: Throne Room - Cutscene
            b.State(current: true, when: q =>
                    q.Mission.Var("progress") == 5 &&
                    q.Player.HasKeyItem(KeyItem.MegaBonanzaKupon))
                .Npc(Zone.ThroneRoom, Npc.ThroneRoom._4l1)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(4, 165);
                })
                .OnEventFinish(Zone.ThroneRoom, 4, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
