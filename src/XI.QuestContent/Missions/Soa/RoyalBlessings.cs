// Royal Blessings (Seekers of Adoulin Mission 4-6-2, Log ID 12, Mission ID 107), a line-for-line port of
// scripts/missions/soa/4_6_2_Royal_Blessings.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Western Adoulin's Levil plays a progressEvent 178 (256, 0, 1, 0, 0, 0, 0, 4), whose finish
// completes the mission (Arboreal Rumors next).
// Kept as the Lua has it: the Lua's note (no game-day wait before 178, contrary to BG Wiki); 178's finish acts on any
// option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class RoyalBlessings : MissionScript
    {
        public RoyalBlessings() : base(XI.Quests.MissionLog.SoA, "ROYAL_BLESSINGS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_6_2_Royal_Blessings";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.ArborealRumors,
            });

            b.State(current: true)
                // NOTE: Contrary to BG Wiki, there is not a game-day wait prior to this
                // event becoming available.
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.ProgressEvent(178, 256, 0, 1, 0, 0, 0, 0, 4))
                .OnEventFinish(Zone.WesternAdoulin, 178, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
