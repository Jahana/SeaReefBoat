// At Heaven's Door (Rhapsodies of Vana'diel Mission 1-8, Log ID 13, Mission ID 18), a line-for-line port of
// scripts/missions/rov/1_08_At_Heavens_Door.lua (quest rework C3, R1). Undulating Confluence !pos -204.531 -20.027
// 75.318 126. Its one section (current): Qufim Island's Undulating Confluence plays 63 at priority 1005 with option 0
// the zone id and option 7 isLionGhost (Zilart's The Celestial Nexus completed: 1, else 0), whose finish completes the
// mission (The Lion's Roar next); Norg's _700 shows DOOR_IS_LOCKED. Kept as the Lua has it: the finish reads no option
// and ignores mission:complete's answer. Retail over the Lua: option 0 (the Lua passes only [7]); retail's cs 63 has
// num[0] = 126 (retailtap-20261121-184455 19:35:34, RD1 R3).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class AtTheHeavensDoor : MissionScript
    {
        public AtTheHeavensDoor() : base(XI.Quests.MissionLog.RoV, "AT_THE_HEAVENS_DOOR") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_08_At_Heavens_Door";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.TheLionsRoar,
            });

            b.State(current: true)
                .Npc(Zone.QufimIsland, Npc.QufimIsland.UndulatingConfluence).OnTrigger(q =>
                {
                    int isLionGhost =
                        q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheCelestialNexus) ? 1 : 0;

                    return QuestReply.Event(63).Option(0, q.Zone).Option(7, isLionGhost).SetPriority(1005);
                })
                .OnEventFinish(Zone.QufimIsland, 63, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(QuestReply.MessageSpecial(Text.Norg.DOOR_IS_LOCKED));
        }
    }
}
