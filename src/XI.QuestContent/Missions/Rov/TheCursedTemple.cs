// The Cursed Temple (Rhapsodies of Vana'diel Mission 2-24, Log ID 13, Mission ID 102), a line-for-line port of
// scripts/missions/rov/2_24_The_Cursed_Temple.lua (quest rework C3, R3). Granite Door (_4fx) !pos 340 -1.899 331.656
// 159. Its one section (current), in the Temple of Uggalepih: the zone-in plays 93 with Zilart The Temple of Uggalepih
// completed and the Status var 0; 93's finish sets Status 1. The Granite Door, with that Zilart mission completed,
// plays the progress event 94 (1, 3, 340159, utils.MAX_UINT32 - 10, 323822, utils.MAX_UINT32 - 1813, 640938, 0); else
// it shows UNABLE_TO_PROGRESS_MISSION (4). 94's finish completes the mission (Wisdom of Our Forefathers current, the
// reward's next mission), adds Wisdom of Our Forefathers again (the engine logs "addMission: overwriting current
// mission 103 of log 13 with 103"), completes it and adds Where Divinities Collide. Kept as the Lua has it: the message
// is player:messageSpecial and the talk returns nothing, so the door falls through: to its DefaultActions DOOR_LOCKED,
// and on alternate talks to npcs/_4fx.lua (DOOR_LOCKED below z 332, else its event 26); the finishes read no option
// and ignore mission:complete's answer. Zilart's The Temple of Uggalepih
// (Missions/Zilart/TheTempleOfUggalepih.cs) also moves this mission on to Wisdom of Our Forefathers.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class TheCursedTemple : MissionScript
    {
        public TheCursedTemple() : base(XI.Quests.MissionLog.RoV, "THE_CURSED_TEMPLE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_24_The_Cursed_Temple";

        // utils.MAX_UINT32 - n, as the event packet's uint32 reads it
        static int MaxUint32Minus(uint n) => unchecked((int)(uint.MaxValue - n));

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.WisdomOfOurForefathers,
            });

            b.State(current: true)
                .Npc(Zone.TempleOfUggalepih, Npc.TempleOfUggalepih._4fx).OnTrigger(q =>
                {
                    if (q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheTempleOfUggalepih))
                    {
                        // NOTE: The below parameters are based on full mission completion status, and will require
                        // additional captures to determine the first and second parameter breakdown.

                        return QuestReply.ProgressEvent(94, 1, 3, 340159, MaxUint32Minus(10), 323822,
                            MaxUint32Minus(1813), 640938, 0);
                    }
                    else
                    {
                        // NOTE: This is an intential fallthrough to default action.  onZoneIn event will also not occur
                        q.Text.Special(Text.TempleOfUggalepih.UNABLE_TO_PROGRESS_MISSION, 4);
                    }

                    return null;
                })
                .OnZoneIn(Zone.TempleOfUggalepih, q =>
                {
                    // NOTE: This event appears to only be played if the player has completed ZM4 prior to logging this
                    // mission.  On ZM4 complete, if this mission is active, the player will be moved to Wisdom of our
                    // Forefathers, where this is not present.

                    if (q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheTempleOfUggalepih) &&
                        q.Mission.Var("Status") == 0)
                    {
                        return QuestReply.Event(93);
                    }

                    return null;
                })
                .OnEventFinish(Zone.TempleOfUggalepih, 93, q =>
                {
                    q.Mission.SetVar("Status", 1);
                })
                .OnEventFinish(Zone.TempleOfUggalepih, 94, q =>
                {
                    q.Mission.Complete();

                    q.Player.AddMission(MissionLog.Rov, Mission.Rov.WisdomOfOurForefathers);
                    q.Player.CompleteMissionRaw(MissionLog.Rov, Mission.Rov.WisdomOfOurForefathers);

                    q.Player.AddMission(MissionLog.Rov, Mission.Rov.WhereDivinitiesCollide);
                });
        }
    }
}
