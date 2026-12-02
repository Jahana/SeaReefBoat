// A Day in the Life of a Pioneer (Seekers of Adoulin Mission 4-1-5, Log ID 12, Mission ID 76), a line-for-line port of
// scripts/missions/soa/4_1_5_A_Day_in_the_Life_of_a_Pioneer.lua (quest rework C3 S5). Levil !pos -87.204 3.350 12.655
// 256. Its one section (current): Western Adoulin's Levil plays a progressEvent 159 (0, 0, 292, 1) when the mission's
// mustZone is not set and its Timer var has come (at or before VanadielUniqueDay(); Ministerial Whispers sets both),
// else 164 (an event); 159's finish completes the mission (Lighting the Way next).
// Kept as the Lua has it: a Timer of 0 has come; the Lua's note on an update (option 1, 'Like Yesterday', seen once,
// perhaps tied to the bond with Arciela) that no handler answers; 159's finish completes on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class ADayInTheLifeOfAPioneer : MissionScript
    {
        public ADayInTheLifeOfAPioneer() : base(XI.Quests.MissionLog.SoA, "A_DAY_IN_THE_LIFE_OF_A_PIONEER") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_1_5_A_Day_in_the_Life_of_a_Pioneer";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.LightingTheWay,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(q =>
                {
                    if (!q.Mission.MustZone &&
                        q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        return QuestReply.ProgressEvent(159, 0, 0, 292, 1);
                    }
                    else
                    {
                        return QuestReply.Event(164);
                    }
                })
                // TODO: There was at least one event update option (1) which updated when selecting
                // 'Like Yesterday.'  This may play along with the Arciela bond hidden variable.
                .OnEventFinish(Zone.WesternAdoulin, 159, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
