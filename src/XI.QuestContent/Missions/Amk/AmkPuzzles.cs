// AMK 13's puzzles (quest rework C3 A3): line-for-line ports of the puzzle helpers of scripts/missions/amk/helpers.lua
// (xi.amk.helpers.pipSets, puzzleOneOnTrigger, puzzleTwoOnTrigger, puzzleTwoOnEventUpdate, puzzleTwoOnEventFinish,
// puzzleFourOnEventFinish, with the local assignRandomTriviaQuestions, resetPuzzleVars and stooges) for
// AChallengeYouCouldBeAWinner, the one mission that calls them. helpers.lua stays (AMK 6-10's dig and AMK 13's trivia
// questions are read from it): the trivia questions' answers are its triviaQuestions functions, called through
// q.Player.AmkTriviaAnswers, and their keys in its pairs order through q.Player.AmkTriviaQuestionIds. Kept as the Lua
// has it: puzzle one with no pip set (pipSet 0, so pipSets[-1]) raises at the index of nil; a stooge that is not one
// of the three Option NPCs raises likewise; puzzleTwoOnEventFinish tests the csid it is registered for.
using System;
using System.Collections.Generic;
using System.Linq;
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    internal static class AmkPuzzles
    {
        // xi.amk.helpers.pipSets: [answer 0..9] = { [1] = NW, [2] = W, [3] = SW, [4] = NE, [5] = E, [6] = SE }
        private static readonly Dictionary<int, int[]> PipSets = new Dictionary<int, int[]>
        {
            //               NW W  SW NE E  SE
            [0] = new[] { 4, 5, 4, 3, 2, 3 },
            [1] = new[] { 1, 1, 1, 3, 4, 3 },
            [2] = new[] { 0, 5, 4, 7, 6, 3 },
            [3] = new[] { 2, 5, 2, 3, 4, 3 },
            [4] = new[] { 6, 5, 1, 3, 4, 3 },
            [5] = new[] { 1, 2, 5, 0, 3, 4 },
            [6] = new[] { 1, 2, 3, 0, 3, 4 },
            [7] = new[] { 4, 1, 1, 3, 4, 3 },
            [8] = new[] { 4, 5, 4, 3, 4, 3 },
            [9] = new[] { 4, 5, 1, 3, 4, 3 },
        };

        // llround: a Lua number given to an event as the engine reads it
        private static int LlRound(double d) => (int)Math.Round(d, MidpointRounding.AwayFromZero);

        // xi.amk.helpers.puzzleOneOnTrigger(player, npc, mission, offset)
        public static QuestReply PuzzleOneOnTrigger(IQuestContext q, int offset)
        {
            int pipSet = q.Mission.LocalVar("[p1]pipSet") - 1;
            double x = q.Npc.XPos, y = q.Npc.YPos, z = q.Npc.ZPos;
            if (!PipSets.TryGetValue(pipSet, out var pips))
            {
                throw new InvalidOperationException($"attempt to index a nil value (pipSets[{pipSet}])");
            }

            int element = pips[offset - 1];

            return QuestReply.ProgressEvent(509 + offset,
                LlRound(x * 1000),
                LlRound(z * 1000),
                LlRound(y * 1000),
                element,
                KeyItem.MapOfTheNorthlandsArea);
        }

        // -----------------------------------
        // Puzzle 2 - Trivia!
        // CSID 200 trigger params: question number, correct answer (stoogeNum), previous stooge, stooge location, time
        // limit, current time, player ID?
        // CSID 200 update params:  answer 1, location 1, answer 2, location 2, cs moogle location, time limit, current
        // time, player id?
        // trivia locations: 0 = option one, 1 = option two, 2 = option three
        // Stooge CS locations: 1 = option one, 2 = option two, 3 = option three
        // Variables are named as 'option' if 0-indexed, as 'stooge' if 1-indexed
        // -----------------------------------

        private static void AssignRandomTriviaQuestions(IQuestContext q)
        {
            var questions = q.Player.AmkTriviaQuestionIds().ToList();

            for (int i = 1; i <= 3; i++)
            {
                int index = q.Player.RandomInt(1, questions.Count);
                q.Mission.SetLocalVar("[p2]question" + i, questions[index - 1]);
                questions.RemoveAt(index - 1);
            }
        }

        private static void ResetPuzzleVars(IQuestContext q)
        {
            q.Mission.SetLocalVar("[p2]progress", 0);
            q.Mission.SetLocalVar("[p2]timeLimit", 0);
            q.Mission.SetLocalVar("[p2]question1", 0);
            q.Mission.SetLocalVar("[p2]question2", 0);
            q.Mission.SetLocalVar("[p2]question3", 0);
            q.Mission.SetLocalVar("[p2]correctStooge", 0);
            q.Mission.SetLocalVar("[p2]previousStooge", 0);
        }

        // stooges[npc:getID()]: Answer numbers are 0-indexed references to Option_[One/two/three]. AnswerOne/Two are
        // used in onEventUpdate to determine which Option to point to for wrong and right answers. ie: answerOne = 0
        // points to Option_One. StoogeNum is used in onEventTrigger to determine which npc visual to show. Another NPC
        // raises, as the Lua's index of nil does
        private static (int StoogeNum, int AnswerOne, int AnswerTwo) Stooge(IQuestContext q)
        {
            int id = q.Npc.Id;
            if (id == q.Player.NpcIdOf("OPTION_ONE")) return (1, 1, 2);
            if (id == q.Player.NpcIdOf("OPTION_TWO")) return (2, 0, 2);
            if (id == q.Player.NpcIdOf("OPTION_THREE")) return (3, 0, 1);
            throw new InvalidOperationException($"attempt to index a nil value (stooges[{id}])");
        }

        // xi.amk.helpers.puzzleTwoOnTrigger(player, npc, mission)
        public static QuestReply PuzzleTwoOnTrigger(IQuestContext q)
        {
            int p2Progress = q.Mission.LocalVar("[p2]progress");

            // Starting puzzle, assign questions
            if (p2Progress == 0)
            {
                p2Progress = 1;
                q.Mission.SetLocalVar("[p2]progress", p2Progress);
                AssignRandomTriviaQuestions(q);
            }

            // Puzzle already beaten, show flavor text
            if (
                q.Player.HasKeyItem(KeyItem.GauntletChallengeKupon) ||
                q.Player.CharVar("Mission[10][12]progress") == 3)
            {
                p2Progress = 10;
            }

            int currentQuestion = q.Mission.LocalVar("[p2]question" + p2Progress);
            int correctStooge = q.Mission.LocalVar("[p2]correctStooge");
            int previousStooge = q.Mission.LocalVar("[p2]previousStooge");
            int stoogeNum = Stooge(q).StoogeNum;
            int timeLimit = q.Mission.LocalVar("[p2]timeLimit");

            if (previousStooge != stoogeNum)
            {
                return QuestReply.ProgressEvent(
                    200,
                    p2Progress,
                    currentQuestion,
                    correctStooge,
                    previousStooge,
                    stoogeNum,
                    timeLimit,
                    q.Player.SystemTime);
            }

            return null;
        }

        // xi.amk.helpers.puzzleTwoOnEventUpdate(player, csid, option, npc, mission)
        public static void PuzzleTwoOnEventUpdate(IQuestContext q)
        {
            if (q.Option >= 1 && q.Option <= 3)
            {
                var stooge = Stooge(q);
                int timeLimit = q.Player.SystemTime + 180; // Three minutes
                int p2Progress = q.Mission.LocalVar("[p2]progress");
                int currentQuestion = q.Mission.LocalVar("[p2]question" + p2Progress);
                var answers = q.Player.AmkTriviaAnswers(currentQuestion);

                // Right and wrong answer/stooge has to be randomized in terms of order given to updateEvent
                // Randomize which of the two other options is correct.  Set vars to a default choice, then swap only
                // when answerOne is 2
                int answerOne = q.Player.RandomInt(1, 2);

                // Default: answerOne == 1
                int correctOption = stooge.AnswerOne;
                int answerTwo = 2;

                if (answerOne == 2)
                {
                    correctOption = stooge.AnswerTwo;
                    answerTwo = 1;
                }

                // Store important information for next CS parameters
                // Stooge num is always 1 more than the option
                q.Mission.SetLocalVar("[p2]correctStooge", correctOption + 1);
                // Time limit - > 3 minutes fails
                q.Mission.SetLocalVar("[p2]timeLimit", timeLimit);
                // this tells the stooge that he is or isn't supposed to talk
                q.Mission.SetLocalVar("[p2]previousStooge", stooge.StoogeNum);

                q.Player.UpdateEvent(
                    answers[answerOne - 1],
                    stooge.AnswerOne,
                    answers[answerTwo - 1],
                    stooge.AnswerTwo,
                    currentQuestion,
                    timeLimit,
                    q.Player.SystemTime);
            }
            else if (q.Option == 11)
            {
                // Incorrect Answer
                int randomFlavorText = q.Player.RandomInt(1, 2);
                if (randomFlavorText == 1)
                {
                    q.Text.Special(Text.Xarcabard.INCORRECT_NO_GIFTS);
                }
                else
                {
                    q.Text.Special(Text.Xarcabard.EXACTLY_WRONG);
                }
            }
        }

        // xi.amk.helpers.puzzleTwoOnEventFinish(player, csid, option, npc, mission)
        public static void PuzzleTwoOnEventFinish(IQuestContext q)
        {
            int p2Progress = q.Mission.LocalVar("[p2]progress");
            if (q.Csid == 200)
            {
                if (q.Option == 0)
                {
                    // lost the game, via time or wrong answer - reset vars
                    ResetPuzzleVars(q);
                }
                else if (q.Option == 1)
                {
                    q.Mission.SetLocalVar("[p2]progress", p2Progress + 1);
                }
                else if (q.Option == 2 && p2Progress == 4)
                {
                    // Won game, reset all vars
                    ResetPuzzleVars(q);
                    q.Player.GiveKeyItem(KeyItem.GauntletChallengeKupon);
                    q.Player.DelKeyItem(KeyItem.TriviaChallengeKupon);

                    // Advance to puzzle 3
                    q.Mission.SetVar("progress", 3);
                }
            }
        }

        // xi.amk.helpers.puzzleFourOnEventFinish(player, csid, option, npc, mission)
        public static void PuzzleFourOnEventFinish(IQuestContext q)
        {
            if (q.Option == 1)
            {
                q.Mission.SetVar("cohortIdx", 0);
                q.Player.GiveKeyItem(KeyItem.MegaBonanzaKupon);
                q.Player.DelKeyItem(KeyItem.FestivalSouvenirKupon);

                // Advance to final fight
                q.Mission.SetVar("progress", 5);
            }
        }
    }
}
