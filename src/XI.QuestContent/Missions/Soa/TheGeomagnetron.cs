// The Geomagnetron (Seekers of Adoulin Mission 1-2, Log ID 12, Mission ID 1), a line-for-line port of
// scripts/missions/soa/1_2_The_Geomagnetron.lua (quest rework C3 S1). Darcia !pos -36 -1 -15 245. Sections numbered
// from 1 (the Lua's code comments label them "0:" and "1:", the char var SOA's values). Section 1 (current, the char
// var SOA 0): Darcia plays 10117 (1, 32: asking for work turned off); its update prints and answers 1 with
// 1000000 gil or more, else 0; its finish on option 2 (paid to skip ahead) completes the mission (Onward to Adoulin
// next), takes 1000000 gil and gives the Adoulinian Charter Permit. Section 2 (current, SOA 1: a Geomagnetic Fount's
// xi.geomagneticFount.checkFount sets it): Darcia plays 10118, whose finish completes the mission, takes the
// Geomagnetron and gives it again, gives the Adoulinian Charter Permit and sets SOA to 0.
// Kept as the Lua has it: the update's print(hasEnoughGil) (a debugging line in the server log); option 2 takes the
// gil whatever the char holds and ignores complete's answer; 10118's finish takes the Geomagnetron and gives it back
// at once (its message plays again).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheGeomagnetron : MissionScript
    {
        public TheGeomagnetron() : base(XI.Quests.MissionLog.SoA, "THE_GEOMAGNETRON") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/1_2_The_Geomagnetron";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.OnwardToAdoulin,
            });

            // Section 1, the Lua's "0: Use Geomagnetron on a Geomagnetic Fount" (0: the char var SOA's value)
            b.State(current: true, when: q => q.Player.CharVar("SOA") == 0)
                .Npc(Zone.LowerJeuno, Npc.LowerJeuno.Darcia).OnTrigger(q =>
                {
                    const int turnOffAskingForWork = 32;

                    return QuestReply.ProgressEvent(10117, 1, turnOffAskingForWork);
                })
                .OnEventUpdate(Zone.LowerJeuno, 10117, q =>
                {
                    int hasEnoughGil = q.Player.Gil >= 1000000 ? 1 : 0;
                    q.Player.LuaPrint(hasEnoughGil.ToString());
                    q.Player.UpdateEvent(hasEnoughGil);
                })
                .OnEventFinish(Zone.LowerJeuno, 10117, q =>
                {
                    if (q.Option == 2)
                    {
                        // Paid to skip ahead, handle this manually
                        q.Mission.Complete();
                        q.Player.DelGil(1000000);
                        q.Player.GiveKeyItem(KeyItem.AdoulinianCharterPermit);
                    }
                });

            // Section 2, the Lua's "1: Used Geomagnetron" (SOA 1)
            b.State(current: true, when: q => q.Player.CharVar("SOA") == 1)
                .Npc(Zone.LowerJeuno, Npc.LowerJeuno.Darcia).OnTrigger(q => QuestReply.ProgressEvent(10118))
                .OnEventFinish(Zone.LowerJeuno, 10118, q =>
                {
                    q.Mission.Complete();
                    q.Player.DelKeyItem(KeyItem.Geomagnetron);
                    q.Player.GiveKeyItem(KeyItem.Geomagnetron);
                    q.Player.GiveKeyItem(KeyItem.AdoulinianCharterPermit);
                    q.Player.SetCharVar("SOA", 0);
                });
        }
    }
}
