// Burgeoning Dread (A Shantotto Ascension Mission 2, Log ID 11, Mission ID 1), a line-for-line port of
// scripts/missions/asa/02_Burgeoning_Dread.lua (quest rework C3 A3). Its one section (the mission current):
//   East Sarutabaruta: the zone-in from Windurst Woods, not mounted, returns mission:event(71) (the action itself);
//   71's update rolls the kit (2779 + math.randomInt(0, 3)), sends it with player:updateEvent and keeps it in That
//   Which Curdles Blood's Option var; its finish completes the mission (That Which Curdles Blood next).
//   West Sarutabaruta: the zone-in plays 62 from Windurst Waters, 63 from Port Windurst; 62's and 63's updates roll
//   the kit as 71's does, and their finishes complete the mission.
// Kept as the Lua has it: East's zone-in returns the event action, not its cutscene id, so no cutscene plays
// (luautils::OnZoneIn reads the table's [1], which an action lacks) and East Sarutabaruta's own zone-in cutscene is
// dropped with it (QuestReply.AsZoneInAction); 71's update and finish are then never reached. West's finishes
// complete the mission, and West Sarutabaruta's Zone.lua onEventFinish completes it again (its warning lines). The
// updates read no option; the finishes read no option and ignore mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class BurgeoningDread : MissionScript
    {
        // xi.effect.MOUNTED
        private const int Mounted = 252;

        public BurgeoningDread() : base(XI.Quests.MissionLog.ASA, "BURGEONING_DREAD") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/02_Burgeoning_Dread";

        // 71's, 62's and 63's update: the kit rolled, sent, and kept for That Which Curdles Blood
        private static void RollKit(IQuestContext q)
        {
            int kit = 2779 + q.Player.RandomInt(0, 3);
            q.Player.UpdateEvent(kit);
            q.Player.SetMissionVar(MissionLog.Asa, Mission.Asa.ThatWhichCurdlesBlood, "Option", kit);
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.ASA,
                NextMission = Mission.Asa.ThatWhichCurdlesBlood,
            });

            b.State(current: true)
                .OnZoneIn(Zone.EastSarutabaruta, q =>
                {
                    if (
                        q.Player.PreviousZone == Zone.WindurstWoods &&
                        !q.Player.HasStatusEffect(Mounted))
                    {
                        return QuestReply.Event(71).AsZoneInAction();
                    }

                    return null;
                })
                .OnEventUpdate(Zone.EastSarutabaruta, 71, q =>
                {
                    RollKit(q);
                })
                .OnEventFinish(Zone.EastSarutabaruta, 71, q =>
                {
                    q.Mission.Complete();
                })
                .OnZoneIn(Zone.WestSarutabaruta, q =>
                {
                    if (q.Player.PreviousZone == Zone.WindurstWaters)
                    {
                        return QuestReply.Event(62);
                    }
                    else if (q.Player.PreviousZone == Zone.PortWindurst)
                    {
                        return QuestReply.Event(63);
                    }

                    return null;
                })
                .OnEventUpdate(Zone.WestSarutabaruta, 62, q =>
                {
                    RollKit(q);
                })
                .OnEventUpdate(Zone.WestSarutabaruta, 63, q =>
                {
                    RollKit(q);
                })
                .OnEventFinish(Zone.WestSarutabaruta, 62, q =>
                {
                    q.Mission.Complete();
                })
                .OnEventFinish(Zone.WestSarutabaruta, 63, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
