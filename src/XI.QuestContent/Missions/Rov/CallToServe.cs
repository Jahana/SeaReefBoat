// Call to Serve (Rhapsodies of Vana'diel Mission 2-3, Log ID 13, Mission ID 48), a line-for-line port of
// scripts/missions/rov/2_03_Call_to_Serve.lua (quest rework C3, R2). Its one section (current), in Port Jeuno: the
// zone-in plays 399 when xi.rhapsodies.charactersAvailable answers true and the Retrieve var is 0; else, at the Status
// var 0, 402. 399's update on option 1 answers (0, hasCompletedDarkness, 1, 1), with hasCompletedDarkness 2 once CoP
// Darkness Named is completed, else 0. 399's finish: with no free slot, MYSTIC_RETRIEVER (the Cipher: Prishe II) and
// Retrieve 1; else the cipher (npcUtil.giveItem) and the mission completed (Numbering Days next). 402's finish sets
// Status 1. The Mystic Retriever, at Retrieve 1, gives the cipher and completes the mission. Kept as the Lua has it:
// the finishes read no option and ignore mission:complete's answer; the Mystic Retriever's talk returns nothing, so
// the talk ends in a release whatever the arm (the Mystic Retriever has no script and no DefaultActions entry); 399's
// finish ignores npcUtil.giveItem's answer; at Retrieve 1 (the bag full at 399's finish) the zone-in still plays the
// "unable to proceed" event 402 once (at Status 0), to a char who met every requirement.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class CallToServe : MissionScript
    {
        public CallToServe() : base(XI.Quests.MissionLog.RoV, "CALL_TO_SERVE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_03_Call_to_Serve";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.NumberingDays,
            });

            b.State(current: true)
                // Receiving this Alter Ego is required for completing the mission, so we can handle it here.
                .Npc(Zone.PortJeuno, Npc.PortJeuno.MysticRetriever).OnTrigger(q =>
                {
                    if (q.Mission.Var("Retrieve") == 1 &&
                        q.Player.GiveItem(Item.CipherOfPrishesAlterEgoIi))
                    {
                        q.Mission.Complete();
                    }

                    return null;
                })
                .OnZoneIn(Zone.PortJeuno, q =>
                {
                    if (q.Player.RhapsodiesCharactersAvailable() &&
                        q.Mission.Var("Retrieve") == 0)
                    {
                        // Note: Working with the assumption that there are four variable parameters for this mission,
                        // the following observations have been made.  The first parameter *does* have an impact on
                        // dialogue however, it was not observed in caps (A 1-value makes Prishe sound at best more
                        // vulnerable).  The second parameter seems to align with having completed Darkness Named,
                        // which like previous events, moves from a 0-value to 2.

                        // Unknown ----------------------------.
                        // Unknown -------------------------.  |
                        // CoP Progress  ----------------.  |  |
                        // Unknown -------------------.  |  |  |
                        //                            |  |  |  |
                        // Minimum Progress         : 0, 0, 1, 1
                        // Darkness Named Completed : 0, 2, 1, 1

                        // Inferring the second parameter to the above scheme, and leaving the other three values as
                        // static.

                        return QuestReply.Event(399);
                    }
                    else if (q.Mission.Var("Status") == 0)
                    {
                        return QuestReply.Event(402);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.PortJeuno, 399, q =>
                {
                    if (q.Option == 1)
                    {
                        int hasCompletedDarkness =
                            q.Player.HasCompletedMission(MissionLog.Cop, Mission.Cop.DarknessNamed) ? 2 : 0;

                        q.Player.UpdateEvent(0, hasCompletedDarkness, 1, 1);
                    }
                })
                .OnEventFinish(Zone.PortJeuno, 399, q =>
                {
                    if (q.Player.FreeSlotCount == 0)
                    {
                        q.Text.Special(Text.PortJeuno.MYSTIC_RETRIEVER, Item.CipherOfPrishesAlterEgoIi);
                        q.Mission.SetVar("Retrieve", 1);
                    }
                    else
                    {
                        q.Player.GiveItem(Item.CipherOfPrishesAlterEgoIi);
                        q.Mission.Complete();
                    }
                })
                .OnEventFinish(Zone.PortJeuno, 402, q =>
                {
                    // Unable to proceed message is only displayed once ever.
                    q.Mission.SetVar("Status", 1);
                });
        }
    }
}
