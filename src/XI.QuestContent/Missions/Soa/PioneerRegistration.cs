// Pioneer Registration (Seekers of Adoulin Mission 1-5, Log ID 12, Mission ID 6), a line-for-line port of
// scripts/missions/soa/1_5_Pioneer_Registration.lua (quest rework C3 S1). Brenton !pos -86.036 3.349 18.121 256.
// Reward: 1000 bayld (BAYLD_RATE applied), the Map of Adoulin, Life on the Frontier next. Section 1 (current):
// Brenton plays 3, whose finish completes the mission and, when that answers true, adds the Pioneer's Badge (no
// message). Section 2 (Pioneer Registration completed, whatever the current mission): ten Western Adoulin NPCs play
// an event that replaces their default: Berstrogus 587, Chanteillie 588, Clemmar 570, Dangueubert 546 (0, 1),
// Nikkhail 584, Nylene 562, Quam_Jitahr 573, Rising_Solstice 580, Ruth 590, Shipilolo 535; 546's finish on option 1
// sends the char to the Mog Garden (setPos 0, 0, 0).
// Kept as the Lua has it: the badge is added with player:addKeyItem, not npcUtil.giveKeyItem (no message), and only
// when mission:complete answers true (it always does: the reward holds no item); section 2 has no current-mission
// check; 546's finish runs whichever action started 546 (Dangueubert's DefaultActions event is 546 too) while
// section 2's check holds.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class PioneerRegistration : MissionScript
    {
        public PioneerRegistration() : base(XI.Quests.MissionLog.SoA, "PIONEER_REGISTRATION") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/1_5_Pioneer_Registration";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Bayld = 1000,
                KeyItem = KeyItem.MapOfAdoulin,
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.LifeOnTheFrontier,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Brenton).OnTrigger(q => QuestReply.ProgressEvent(3))
                .OnEventFinish(Zone.WesternAdoulin, 3, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.AddKeyItem(KeyItem.PioneersBadge);
                    }
                });

            b.State(current: null,
                    when: q => q.Player.HasCompletedMission(MissionLog.Soa, Mission.Soa.PioneerRegistration))
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Berstrogus)
                    .OnTrigger(QuestReply.Event(587).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Chanteillie)
                    .OnTrigger(QuestReply.Event(588).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Clemmar)
                    .OnTrigger(QuestReply.Event(570).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Dangueubert)
                    .OnTrigger(QuestReply.Event(546, 0, 1).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Nikkhail)
                    .OnTrigger(QuestReply.Event(584).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Nylene)
                    .OnTrigger(QuestReply.Event(562).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.QuamJitahr)
                    .OnTrigger(QuestReply.Event(573).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.RisingSolstice)
                    .OnTrigger(QuestReply.Event(580).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Ruth)
                    .OnTrigger(QuestReply.Event(590).ReplaceDefault())
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Shipilolo)
                    .OnTrigger(QuestReply.Event(535).ReplaceDefault())
                .OnEventFinish(Zone.WesternAdoulin, 546, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.SetPos(0, 0, 0, 0, Zone.MogGarden);
                    }
                });
        }
    }
}
