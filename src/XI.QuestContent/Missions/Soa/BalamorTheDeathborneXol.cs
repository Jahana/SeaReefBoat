// Balamor, the Deathborne Xol (Seekers of Adoulin Mission 4-5, Log ID 12, Mission ID 99), a line-for-line port of
// scripts/missions/soa/4_5_0_Balamor_the_Deathborne_Xol.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256,
// Ploh Trishbahk !pos 100.580 -40.150 -63.830 257. Its one section (current): Western Adoulin's Levil plays an event 40
// (256, 0, 1, 975, 4063, 1999, 1999, 4); Eastern Adoulin's Ploh Trishbahk plays a progressEvent 1536 (257, 23, 2964,
// 0, 87, 203, 1995, 0) once the mission's Timer var (An Emergency Convocation sets it to tomorrow) is at most
// VanadielUniqueDay(), else a progressEvent 1543 (257, 645960362, 4, 0, 67108863, 93232308, 3903, 0); 1536's finish
// completes the mission (Anagnorisis next).
// Kept as the Lua has it: a Timer of 0 (never set) has come; 1536's finish acts on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class BalamorTheDeathborneXol : MissionScript
    {
        public BalamorTheDeathborneXol() : base(XI.Quests.MissionLog.SoA, "BALAMOR_THE_DEATHBORNE_XOL") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_5_0_Balamor_the_Deathborne_Xol";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.Anagnorisis,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 1, 975, 4063, 1999, 1999, 4))
                .Npc(Zone.EasternAdoulin, Npc.EasternAdoulin.PlohTrishbahk).OnTrigger(q =>
                {
                    if (q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(1536, 257, 23, 2964, 0, 87, 203, 1995, 0);
                    }
                    else
                    {
                        return QuestReply.ProgressEvent(1543, 257, 645960362, 4, 0, 67108863, 93232308, 3903, 0);
                    }
                })
                .OnEventFinish(Zone.EasternAdoulin, 1536, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
