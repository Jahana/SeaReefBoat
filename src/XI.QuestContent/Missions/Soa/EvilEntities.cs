// Evil Entities (Seekers of Adoulin Mission 3-3-1, Log ID 12, Mission ID 46), a line-for-line port of
// scripts/missions/soa/3_3_1_Evil_Entities.lua (quest rework C3 S3). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Western Adoulin's Levil plays 141 (an event); Ceizak Battlegrounds' Elmric plays 23, whose finish
// completes the mission (Adoulin Calling next).
// Kept as the Lua has it: 23's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class EvilEntities : MissionScript
    {
        public EvilEntities() : base(XI.Quests.MissionLog.SoA, "EVIL_ENTITIES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_3_1_Evil_Entities";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.AdoulinCalling,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(141))
                .Npc(Zone.CeizakBattlegrounds, Npc.CeizakBattlegrounds.Elmric).OnTrigger(QuestReply.ProgressEvent(23))
                .OnEventFinish(Zone.CeizakBattlegrounds, 23, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
