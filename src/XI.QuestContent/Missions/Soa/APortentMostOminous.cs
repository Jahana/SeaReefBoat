// A Portent Most Ominous (Seekers of Adoulin Mission 5-1-3, Log ID 12, Mission ID 111), a line-for-line port of
// scripts/missions/soa/5_1_3_A_Portent_Most_Ominous.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256,
// Aged Stump !pos -27.233 -2 33.508 281. Its one section (current): Western Adoulin's Levil plays an event 40 (256, 0,
// 256); Leafallia's Aged Stump plays a progressEvent 10 (281, 3447009, 1756, 0, 13991935, 5668390, 4095, 131184),
// whose finish completes the mission (the Sky-Blue Pome and the Sun-Yellow Pome, in that order; Yggdrasil Beckons
// next).
// Kept as the Lua has it: 10's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class APortentMostOminous : MissionScript
    {
        public APortentMostOminous() : base(XI.Quests.MissionLog.SoA, "A_PORTENT_MOST_OMINOUS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_1_3_A_Portent_Most_Ominous";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItems = new[] { KeyItem.SkyBluePome, KeyItem.SunYellowPome },
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.YggdrasilBeckons,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(40, 256, 0, 256))
                .Npc(Zone.Leafallia, Npc.Leafallia.AgedStump)
                .OnTrigger(QuestReply.ProgressEvent(10, 281, 3447009, 1756, 0, 13991935, 5668390, 4095, 131184))
                .OnEventFinish(Zone.Leafallia, 10, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
