// Past Imperfect (Rhapsodies of Vana'diel Mission 2-23, Log ID 13, Mission ID 100), a line-for-line port of
// scripts/missions/rov/2_23_Past_Imperfect.lua (quest rework C3, R3). Oaken Door !pos 97 -7 -12 252. Its one section
// (current): Norg's _700 (Oaken Door), when xi.rhapsodies.charactersAvailable answers true (Tenzen, whom Past
// Imperfect needs, is not in a CoP mission that holds him), plays the progress event 286 (rotzParam): 1 with Zilart The
// Temple of Uggalepih current, else 2 with it completed, else 0; else it shows UNABLE_TO_PROGRESS_MISSION (1). 286's
// finish completes the mission (The Cursed Temple next). Kept as the Lua has it: the message is player:messageSpecial
// and the talk returns nothing, so the door falls through to its DefaultActions DOOR_IS_LOCKED; the finish reads no
// option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class PastImperfect : MissionScript
    {
        public PastImperfect() : base(XI.Quests.MissionLog.RoV, "PAST_IMPERFECT") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_23_Past_Imperfect";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.TheCursedTemple,
            });

            b.State(current: true)
                // NOTE: In observed captures, ZM2 took priority for first interaction with the Oaken Door.  This may be
                // random, and is currently set to the same priority (Sample size of 1).  In addition, this event was
                // blocked with CoP missions active (Dawn), which gave the messageSpecial below and falling back to
                // event 5.
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(q =>
                {
                    if (q.Player.RhapsodiesCharactersAvailable())
                    {
                        int rotzParam = 0;

                        if (q.Player.CurrentMission(MissionLog.Zilart) == Mission.Zilart.TheTempleOfUggalepih)
                        {
                            rotzParam = 1;
                        }
                        else if (q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheTempleOfUggalepih))
                        {
                            rotzParam = 2;
                        }

                        return QuestReply.ProgressEvent(286, rotzParam);
                    }
                    else
                    {
                        // NOTE: This is a non-blocking message, but displayed on interaction with the door.
                        q.Text.Special(Text.Norg.UNABLE_TO_PROGRESS_MISSION, 1);
                    }

                    return null;
                })
                .OnEventFinish(Zone.Norg, 286, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
