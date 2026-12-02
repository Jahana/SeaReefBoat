// Rosulatia's Promise (Seekers of Adoulin Mission 4-3-7, Log ID 12, Mission ID 90), a line-for-line port of
// scripts/missions/soa/4_3_7_Rosulatias_Promise.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256, Heroic
// Footprints !pos -19.381 -0.403 17.465 281. Its one section (current): Western Adoulin's Levil plays a progressEvent
// 166; Leafallia's Heroic Footprints play a progressEvent 3 (0, 2957690, 1756, 0, 58029558, 583232, 4095, 131184); 3's
// update on option 1 sends updateEvent(3, 0, 1756, 0, 58029558, 583232, 4905, 131184); 3's finish completes the mission
// (The Lightsland next) and, when the completion answers true, takes the World Tree Sapling (player:delKeyItem) and
// sends Leafallia's LOST_KEYITEM with it.
// Kept as the Lua has it: LOST_KEYITEM is sent whether or not the char held the sapling; 3's finish acts on any
// option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class RosulatiasPromise : MissionScript
    {
        public RosulatiasPromise() : base(XI.Quests.MissionLog.SoA, "ROSULATIAS_PROMISE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_7_Rosulatias_Promise";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheLightsland,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.ProgressEvent(166))
                .Npc(Zone.Leafallia, Npc.Leafallia.HeroicFootprints)
                .OnTrigger(QuestReply.ProgressEvent(3, 0, 2957690, 1756, 0, 58029558, 583232, 4095, 131184))
                .OnEventUpdate(Zone.Leafallia, 3, q =>
                {
                    if (q.Option == 1)
                    {
                        q.Player.UpdateEvent(3, 0, 1756, 0, 58029558, 583232, 4905, 131184);
                    }
                })
                .OnEventFinish(Zone.Leafallia, 3, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.DelKeyItem(KeyItem.WorldTreeSapling);
                        q.Text.Special(Text.Leafallia.LOST_KEYITEM, KeyItem.WorldTreeSapling);
                    }
                });
        }
    }
}
