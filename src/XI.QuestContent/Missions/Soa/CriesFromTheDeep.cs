// Cries from the Deep (Seekers of Adoulin Mission 4-4, Log ID 12, Mission ID 93), a line-for-line port of
// scripts/missions/soa/4_4_0_Cries_from_the_Deep.lua (quest rework C3 S6). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current): Western Adoulin's Levil plays 180 (an event); Eastern Adoulin's trigger area 1 (around Ploh
// Trishbahk) plays a progressEvent 1532 (0, 15827327, utils.MAX_UINT32 - 703, 579, 89, 207, 1998, 4); 1532's finish
// sets the mission's Status var to 1 and sends the char to Eastern Adoulin (setPos 91.751 -40 -63.998, rotation 127);
// Eastern Adoulin's zone-in plays 1550 at Status 1; 1550's finish completes the mission (Seeds of Doubt next).
// Kept as the Lua has it: the trigger area plays 1532 at any Status; 1532's and 1550's finishes act on any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class CriesFromTheDeep : MissionScript
    {
        public CriesFromTheDeep() : base(XI.Quests.MissionLog.SoA, "CRIES_FROM_THE_DEEP") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_4_0_Cries_from_the_Deep";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.SeedsOfDoubt,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil).OnTrigger(QuestReply.Event(180))
                .OnTriggerAreaEnter(Zone.EasternAdoulin, 1, q => QuestReply.ProgressEvent(1532, 0, 15827327,
                    unchecked((int)(uint.MaxValue - 703)), 579, 89, 207, 1998, 4))
                .OnZoneIn(Zone.EasternAdoulin, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(1550);
                    }

                    return null;
                })
                .OnEventFinish(Zone.EasternAdoulin, 1532, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(91.751, -40, -63.998, 127, Zone.EasternAdoulin);
                })
                .OnEventFinish(Zone.EasternAdoulin, 1550, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
