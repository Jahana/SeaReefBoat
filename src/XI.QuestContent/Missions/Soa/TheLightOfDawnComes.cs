// The Light of Dawn Comes from the East (Seekers of Adoulin Mission 4-3-9, Log ID 12, Mission ID 92), a line-for-line
// port of scripts/missions/soa/4_3_9_The_Light_of_Dawn_Comes.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655
// 256. Its one section (current): Western Adoulin's Levil plays a progressEvent 177 (256, 0, 255, 255, 255, 255, 255,
// 0) when the mission's Timer var has come (at or before VanadielUniqueDay(); The Lightsland sets it), else an event
// 166; 177's finish completes the mission (Cries from the Deep next).
// Kept as the Lua has it: a Timer of 0 has come; 177's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class TheLightOfDawnComes : MissionScript
    {
        public TheLightOfDawnComes() : base(XI.Quests.MissionLog.SoA, "THE_LIGHT_OF_DAWN_COMES") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_3_9_The_Light_of_Dawn_Comes";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.CriesFromTheDeep,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(177, 256, 0, 255, 255, 255, 255, 255, 0);
                    }
                    else
                    {
                        return QuestReply.Event(166);
                    }
                })
                .OnEventFinish(Zone.WesternAdoulin, 177, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
