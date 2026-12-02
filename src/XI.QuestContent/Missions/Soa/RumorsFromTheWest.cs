// Rumors from the West (Seekers of Adoulin Mission 1-1, Log ID 12, Mission ID 0), a line-for-line port of
// scripts/missions/soa/1_1_Rumors_from_the_West.lua (quest rework C3 S1). Darcia !pos -36 -1 -15 245. The SoA log's
// current mission is this one by default (a new char's), so its section answers every char that has not moved the
// log on: a hub mission. Its one section (current and ENABLE_SOA 1, but false while NEW_CHARACTER_CUTSCENE is 1 and
// HQuest[newCharacterCS]notSeen is 1): Darcia plays 10117 (0, 40: the dungeon info and asking for work turned off);
// its update answers 1 with 1000000 gil or more, else 0; its finish on option 1 completes the mission (The
// Geomagnetron next) and then gives the Geomagnetron, on option 2 (paid to skip ahead) completes it, takes 1000000
// gil, gives the Adoulinian Charter Permit, completes The Geomagnetron with player:completeMission and adds Onward to
// Adoulin. Northern San d'Oria's, Bastok Markets' and Windurst Woods' zone-ins, outside a Mog House, play 878, 22 and
// 839 while the status's bit 0, 1 and 2 is clear, and each finish sets its bit.
// Kept as the Lua has it: the Geomagnetron is given only when mission:complete answers true (it always does: the
// reward holds no item); option 2 ignores complete's answer and takes the gil whatever the char holds; the update
// reads the gil only, not the option; the three cutscenes are optional and the mission completes without them.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class RumorsFromTheWest : MissionScript
    {
        public RumorsFromTheWest() : base(XI.Quests.MissionLog.SoA, "RUMORS_FROM_THE_WEST") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/1_1_Rumors_from_the_West";

        // mission.areaId
        const int AreaId = MissionLog.Soa;

        // utils.mask.getBit(mask, pos)
        static bool GetBit(int mask, int pos) => (mask & (1 << pos)) != 0;

        // utils.mask.setBit(mask, pos, true)
        static int SetBit(int mask, int pos) => mask | (1 << pos);

        // one city's optional cutscene: the zone-in plays csid while the status's bit is clear, outside a Mog House,
        // and its finish sets the bit
        static void OptionalCutscene(QuestStateBuilder section, ushort zone, int bit, int csid)
        {
            section
                .OnZoneIn(zone, q =>
                {
                    int missionStatus = q.Player.MissionStatus(AreaId);
                    bool seenCS = GetBit(missionStatus, bit);
                    if (!seenCS && !q.Player.InMogHouse)
                    {
                        return QuestReply.Event(csid);
                    }

                    return null;
                })
                .OnEventFinish(zone, csid, q =>
                {
                    int missionStatus = q.Player.MissionStatus(AreaId);
                    missionStatus = SetBit(missionStatus, bit);
                    q.Player.SetMissionStatus(AreaId, missionStatus);
                });
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheGeomagnetron,
            });

            var section = b.State(current: true, when: q =>
            {
                // Hack: don't display until first character intro CS is shown.
                // This is needed because this mission sorts before hidden quests and gets checked first
                if (q.Settings.MainEquals("NEW_CHARACTER_CUTSCENE", 1) &&
                    q.Player.CharVar("HQuest[newCharacterCS]notSeen") == 1)
                {
                    return false;
                }

                return q.Settings.MainEquals("ENABLE_SOA", 1);
            });

            section
                .Npc(Zone.LowerJeuno, Npc.LowerJeuno.Darcia).OnTrigger(q =>
                {
                    const int turnOffDungeonInfo = 8;
                    const int turnOffAskingForWork = 32;

                    return QuestReply.ProgressEvent(10117, 0, turnOffDungeonInfo + turnOffAskingForWork);
                })
                .OnEventUpdate(Zone.LowerJeuno, 10117, q =>
                {
                    int hasEnoughGil = q.Player.Gil >= 1000000 ? 1 : 0;
                    q.Player.UpdateEvent(hasEnoughGil);
                })
                .OnEventFinish(Zone.LowerJeuno, 10117, q =>
                {
                    if (q.Option == 1)
                    {
                        if (q.Mission.Complete())
                        {
                            q.Player.GiveKeyItem(KeyItem.Geomagnetron);
                        }
                    }
                    else if (q.Option == 2)
                    {
                        // Paid to skip ahead, handle this manually
                        q.Mission.Complete();
                        q.Player.DelGil(1000000);
                        q.Player.GiveKeyItem(KeyItem.AdoulinianCharterPermit);
                        q.Player.CompleteMissionRaw(MissionLog.Soa, Mission.Soa.TheGeomagnetron);
                        q.Player.AddMission(MissionLog.Soa, Mission.Soa.OnwardToAdoulin);
                    }
                });

            // Optional CS's
            OptionalCutscene(section, Zone.NorthernSanDoria, 0, 878);
            OptionalCutscene(section, Zone.BastokMarkets, 1, 22);
            OptionalCutscene(section, Zone.WindurstWoods, 2, 839);
        }
    }
}
