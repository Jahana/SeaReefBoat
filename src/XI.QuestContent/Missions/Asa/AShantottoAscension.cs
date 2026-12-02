// A Shantotto Ascension (A Shantotto Ascension Mission 1, Log ID 11, Mission ID 0), a line-for-line port of
// scripts/missions/asa/01_A_Shantotto_Ascension.lua (quest rework C3 A3). The ASA log's current mission is this one by
// default (id 0: a fresh char's ASA current; the Lua header's GM command is !addmission 11 0), so it plays for every
// char that does not set the log: a hub mission. Its one section (current, ENABLE_ASA 1, main level 10 or more): the
// zone-in of Windurst Walls from Windurst Waters or Windurst Woods plays 510; 510's finish starts 514, whose finish
// completes the mission (Burgeoning Dread next). Kept as the Lua has it: ENABLE_ASA is compared with the number 1 (2,
// or a boolean true, fails); 510's finish starts 514 with player:startEvent (the Lua's "most likely a pos change"
// TODO); the finishes read no option, and 514's ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Asa
{
    public sealed class AShantottoAscension : MissionScript
    {
        public AShantottoAscension() : base(XI.Quests.MissionLog.ASA, "A_SHANTOTTO_ASCENSION") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/asa/01_A_Shantotto_Ascension";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.ASA,
                NextMission = Mission.Asa.BurgeoningDread,
            });

            b.State(current: true, when: q =>
                    q.Settings.MainEquals("ENABLE_ASA", 1) &&
                    q.Player.MainLevel >= 10)
                .OnZoneIn(Zone.WindurstWalls, q =>
                {
                    if (
                        q.Player.PreviousZone == Zone.WindurstWaters ||
                        q.Player.PreviousZone == Zone.WindurstWoods)
                    {
                        return QuestReply.Event(510);
                    }

                    return null;
                })
                .OnEventFinish(Zone.WindurstWalls, 510, q =>
                {
                    // TODO: This is most likely a pos change, followed by onZoneIn event
                    q.Player.StartEvent(514);
                })
                .OnEventFinish(Zone.WindurstWalls, 514, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
