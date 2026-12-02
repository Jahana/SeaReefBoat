// A Moogle Kupo d'Etat (A Moogle Kupo d'Etat Mission 1, Log ID 10, Mission ID 0), a line-for-line port of
// scripts/missions/amk/01_A_Moogle_Kupo_dEtat.lua (quest rework C3 A2). The AMK log's current mission is this one by
// default (id 0: a fresh char's AMK current; the Lua header's GM command is !addmission 10 0), so it plays for every
// char that does not set the log: a hub mission. Its one section (current, ENABLE_AMK 1, in a Mog House of the char's
// own nation, main level 10 or more, the hidden Mog House Exposition's notSeen 0) holds the same table in every Mog
// House zone (xi.moghouse.moghouseZones): the Moogle plays 30023 (progressEvent), and its finish completes the mission
// (Drenched! It Began with a Raindrop next). Kept as the Lua has it: ENABLE_AMK is compared with the number 1 (2, or a
// boolean true, fails); the table is in all 21 Mog House zones, though the home-nation test holds only in the ten
// nation city zones (San d'Oria 230-232, Bastok 234-236, Windurst 238-241), so the Jeuno, Aht Urhgan, Adoulin and past
// zones' handlers never run; the finish completes on any option and ignores mission:complete's answer; the Lua's
// "Does there need to be onZoneIn here?" TODO.
using XI.QuestContent.OtherAreas;
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class AMoogleKupoDetat : MissionScript
    {
        public AMoogleKupoDetat() : base(XI.Quests.MissionLog.AMK, "A_MOOGLE_KUPO_DETAT") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/01_A_Moogle_Kupo_dEtat";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.DrenchedItBeganWithARaindrop,
            });

            var section = b.State(current: true, when: q =>
                q.Settings.MainEquals("ENABLE_AMK", 1) &&
                q.Player.InMogHouseInHomeNation &&
                q.Player.MainLevel >= 10 &&
                q.Player.CharVar("HQuest[moghouseExpo]notSeen") == 0);

            // TODO: Does there need to be onZoneIn here?
            // moogleTriggerEvent in each Mog House zone
            foreach (var (zoneId, moogle) in MogHouse.Moogles)
            {
                section
                    .Npc(zoneId, moogle)
                    .OnTrigger(q =>
                    {
                        return QuestReply.ProgressEvent(30023);
                    })
                    .OnEventFinish(zoneId, 30023, q =>
                    {
                        q.Mission.Complete();
                    });
            }
        }
    }
}
