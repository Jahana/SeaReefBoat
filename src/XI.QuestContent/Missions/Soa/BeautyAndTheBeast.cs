// Beauty and the Beast (Seekers of Adoulin Mission 3-5-0, Log ID 12, Mission ID 57), a line-for-line port of
// scripts/missions/soa/3_5_0_Beauty_and_the_Beast.lua (quest rework C3 S4; the Lua header says M3-5). Ploh Trishbahk
// !pos 100.580 -40.150 -63.830 257. Its one section (current): Ceizak Battlegrounds' Signs of a Struggle plays a
// progressEvent 21, whose finish completes the mission (the Pristine Hair Ribbon, Wildcat with a Gold Pelt next);
// Eastern Adoulin's Ploh Trishbahk plays 5063 (an event, important once: at Default priority after its first time);
// Western Adoulin's Levil plays 143 (an event).
// Kept as the Lua has it: 21's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class BeautyAndTheBeast : MissionScript
    {
        public BeautyAndTheBeast() : base(XI.Quests.MissionLog.SoA, "BEAUTY_AND_THE_BEAST") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_5_0_Beauty_and_the_Beast";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.PristineHairRibbon,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.WildcatWithAGoldPelt,
            });

            b.State(current: true)
                .Npc(Zone.CeizakBattlegrounds, Npc.CeizakBattlegrounds.SignsofaStruggle)
                    .OnTrigger(QuestReply.ProgressEvent(21))
                .OnEventFinish(Zone.CeizakBattlegrounds, 21, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk)
                    .OnTrigger(QuestReply.Event(5063).ImportantOnce())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(143));
        }
    }
}
