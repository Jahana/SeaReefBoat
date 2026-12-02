// The Purgation (Seekers of Adoulin Mission 3-1-3, Log ID 12, Mission ID 40), a line-for-line port of
// scripts/missions/soa/3_1_3_The_Purgation.lua (quest rework C3 S3). Erminold !pos 50.949 -40 -90.942 257. Its one
// section (current): Western Adoulin's Levil plays 138 (an event); Eastern Adoulin's Erminold plays 1526 (an event
// that replaces the zone's default); entering Eastern Adoulin's trigger area 1 (the cuboid 7 yalms around Ploh
// Trishbahk) plays 1510, whose finish completes the mission (The Key next) and, when the completion answers true, sets
// The Key's Timer var to tomorrow (VanadielUniqueDay() + 1) and takes the four key items of A Curse from the Past
// (player:delKeyItem: the Eternal Flame, the Vial of Untainted Holy Water, the Piece of a Stone Wall and the Weather
// Vane Wings, in that order, with no message).
// Kept as the Lua has it: 1510's finish completes on any option; the Lua's note on Levil: his dialogue repeats over
// several missions and is still to be checked.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ThePurgation : MissionScript
    {
        public ThePurgation() : base(XI.Quests.MissionLog.SoA, "THE_PURGATION") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/3_1_3_The_Purgation";

        // the Lua's purgationKeyItems, in its order
        static readonly int[] PurgationKeyItems =
        {
            KeyItem.EternalFlame,
            KeyItem.VialOfUntaintedHolyWater,
            KeyItem.PieceOfAStoneWall,
            KeyItem.WeatherVaneWings,
        };

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheKey,
            });

            b.State(current: true)
                // TODO: Continue to check if Levil's dialogue changes.  This event has been
                // repeated for several missions.
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(138))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.Erminold)
                    .OnTrigger(QuestReply.Event(1526).ReplaceDefault())
                .OnTriggerAreaEnter(Zone.EasternAdoulin, 1, q => QuestReply.ProgressEvent(1510))
                .OnEventFinish(Zone.EasternAdoulin, 1510, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.SetMissionVar(MissionLog.Soa, Mission.Soa.TheKey, "Timer",
                            q.Player.VanadielUniqueDay + 1);

                        foreach (int keyItem in PurgationKeyItems)
                        {
                            q.Player.DelKeyItem(keyItem);
                        }
                    }
                });
        }
    }
}
