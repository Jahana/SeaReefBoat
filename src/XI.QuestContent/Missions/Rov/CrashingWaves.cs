// Crashing Waves (Rhapsodies of Vana'diel Mission 2-2, Log ID 13, Mission ID 46), a line-for-line port of
// scripts/missions/rov/2_02_Crashing_Waves.lua (quest rework C3, R2). Ru'Lude Homepoint 1 !pos -6 3 0.001 243. Its one
// section (current), in Ru'Lude Gardens: trigger area 1 plays the progress event 10244 (hasProgressed, hasProgressed,
// isCurrent, 0) when xi.rhapsodies.charactersAvailable answers true, CoP A Vessel Without a Captain is completed and
// the Retrieve var is 0, with hasProgressed 1 from CoP Darkness Named (358) on and isCurrent 1 past it; else, at the
// Status var 0, the event 10245. 10244's finish: with no free slot, MYSTIC_RETRIEVER (the Cipher: Tenzen II) and
// Retrieve 1; else the cipher (npcUtil.giveItem) and the mission completed (Call to Serve next). 10245's finish sets
// Status 1. The Mystic Retriever, at Retrieve 1, gives the cipher and completes the mission. Kept as the Lua has it:
// the finishes read no option and ignore mission:complete's answer; the Mystic Retriever's talk returns nothing, so
// the talk ends in a release whatever the arm (the Mystic Retriever has no script and no DefaultActions entry);
// 10244's finish ignores npcUtil.giveItem's answer; at Retrieve 1 (the bag full at 10244's finish) area 1 still plays
// the "unable to proceed" event 10245 once (at Status 0), to a char who met every requirement.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class CrashingWaves : MissionScript
    {
        public CrashingWaves() : base(XI.Quests.MissionLog.RoV, "CRASHING_WAVES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_02_Crashing_Waves";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.CallToServe,
            });

            b.State(current: true)
                // Receiving this Alter Ego is required for completing the mission, so we can handle it here.
                .Npc(Zone.RuludeGardens, Npc.RuludeGardens.MysticRetriever).OnTrigger(q =>
                {
                    if (q.Mission.Var("Retrieve") == 1 &&
                        q.Player.GiveItem(Item.CipherOfTenzensAlterEgoIi))
                    {
                        q.Mission.Complete();
                    }

                    return null;
                })
                .OnTriggerAreaEnter(Zone.RuludeGardens, 1, q =>
                {
                    if (q.Player.RhapsodiesCharactersAvailable() &&
                        q.Player.HasCompletedMission(MissionLog.Cop, Mission.Cop.AVesselWithoutACaptain) &&
                        q.Mission.Var("Retrieve") == 0)
                    {
                        // Note: There are 4 parameters that impact the message shown in this state which all appear to
                        // revolve around Tenzen's knowledge of Prishe, and the status of the mission 'Darkness Named.'
                        // This mission is when the two meet for the first time, and it is possible that these
                        // parameters become more granular during the different status in that mission.  We know that a
                        // player who just meets minimum requirements returns all 0 for the first 4 parameters, and
                        // Darkness Named completed returns below.  Param 3 is inferred, as it indicates needing to
                        // complete business in Pso'Xja as Prishe recovers.

                        // Phoenix (sword) CS -----------------.
                        // Pso'Xja Business (1 is cleared) -.  |
                        // Tenzen knowing Prishe --------.  |  |
                        // Soiree in Norg ------------.  |  |  |
                        //                            |  |  |  |
                        // Minimum Progress         : 0, 0, 0, 0
                        // Darkness Named Completed : 1, 1, 1, 0

                        // Fourth parameter involves a no-text addition with Tenzen looking at his sword.  This has not
                        // been observed in any caps to date, and is not included in this implementation.

                        // Additional Note: These seem to be progressive bits.  Each previous value must be set for the
                        // next parameter to cause an impact.

                        int hasProgressed =
                            q.Player.CurrentMission(MissionLog.Cop) >= Mission.Cop.DarknessNamed ? 1 : 0;
                        int isCurrent =
                            q.Player.CurrentMission(MissionLog.Cop) <= Mission.Cop.DarknessNamed ? 0 : 1;

                        return QuestReply.ProgressEvent(10244, hasProgressed, hasProgressed, isCurrent, 0);
                    }
                    else if (q.Mission.Var("Status") == 0)
                    {
                        return QuestReply.Event(10245);
                    }

                    return null;
                })
                .OnEventFinish(Zone.RuludeGardens, 10244, q =>
                {
                    if (q.Player.FreeSlotCount == 0)
                    {
                        q.Text.Special(Text.RuludeGardens.MYSTIC_RETRIEVER, Item.CipherOfTenzensAlterEgoIi);
                        q.Mission.SetVar("Retrieve", 1);
                    }
                    else
                    {
                        q.Player.GiveItem(Item.CipherOfTenzensAlterEgoIi);
                        q.Mission.Complete();
                    }
                })
                .OnEventFinish(Zone.RuludeGardens, 10245, q =>
                {
                    // Unable to proceed message is only displayed once ever.
                    q.Mission.SetVar("Status", 1);
                });
        }
    }
}
