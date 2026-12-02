// Arciela's Resolve (Seekers of Adoulin Mission 4-5-4, Log ID 12, Mission ID 103), a line-for-line port of
// scripts/missions/soa/4_5_4_Arcielas_Resolve.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256, Ploh
// Trishbahk !pos 100.580 -40.150 -63.830 257, Royal Sepulcher !pos 319 -7.5 -300 258. Its one section (current):
// Western Adoulin's Levil plays an event 40 (256, 0, 127, 0, 0, 0, 1999, 4); Eastern Adoulin's Ploh Trishbahk plays a
// progressEvent 1546 (257, 8192, 127, 0, 66977791, 2875743, 4095, 0); Rala Waterways' Royal Sepulcher plays a
// progressEvent 368 (258, 3223117, 1756, 0, 20558, 1452, 309278, 8), whose finish completes the mission (Balamor's
// Ruse next).
// Kept as the Lua has it: 1546 has no finish of its own; 368's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ArcielasResolve : MissionScript
    {
        public ArcielasResolve() : base(XI.Quests.MissionLog.SoA, "ARCIELAS_RESOLVE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_5_4_Arcielas_Resolve";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.BalamorsRuse,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 127, 0, 0, 0, 1999, 4))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                .OnTrigger(QuestReply.ProgressEvent(1546, 257, 8192, 127, 0, 66977791, 2875743, 4095, 0))
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.RoyalSepulcher)
                .OnTrigger(QuestReply.ProgressEvent(368, 258, 3223117, 1756, 0, 20558, 1452, 309278, 8))
                .OnEventFinish(Zone.RalaWaterways, 368, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
