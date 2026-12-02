// Adoulin Calling (Seekers of Adoulin Mission 3-3-2, Log ID 12, Mission ID 47), a line-for-line port of
// scripts/missions/soa/3_3_2_Adoulin_Calling.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256; Boarding
// House !pos -41.693 -0.15 -38.29 257. Its one section (current): Ceizak Battlegrounds' Elmric plays 24 (an event);
// Western Adoulin's Levil plays 141 (an event); Eastern Adoulin's Boarding House door plays 1511, whose finish
// completes the mission (The Disappearance of Nyline next).
// Kept as the Lua has it: 1511's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class AdoulinCalling : MissionScript
    {
        public AdoulinCalling() : base(XI.Quests.MissionLog.SoA, "ADOULIN_CALLING") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_3_2_Adoulin_Calling";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheDisappearanceOfNyline,
            });

            b.State(current: true)
                .Npc(Zone.CeizakBattlegrounds, Npc.CeizakBattlegrounds.Elmric).OnTrigger(QuestReply.Event(24))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(141))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.DoorBoardingHouse)
                    .OnTrigger(QuestReply.ProgressEvent(1511))
                .OnEventFinish(Zone.EasternAdoulin, 1511, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
