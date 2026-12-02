// Wisdom of Our Forefathers (Rhapsodies of Vana'diel Mission 2-25, Log ID 13, Mission ID 103), a line-for-line port of
// scripts/missions/rov/2_25_Wisdom_of_Our_Forefathers.lua (quest rework C3, R3). Granite Door (_4fx) !pos 340 -1.899
// 331.656 159. Its one section (current): the Temple of Uggalepih's Granite Door plays the progress event 94 (0, 1, 1,
// utils.MAX_UINT32 - 599, 318489, utils.MAX_UINT32 - 1237, 437038, 0; an action the Lua builds once, as the file
// loads), whose finish completes the mission (Where Divinities Collide next). Kept as the Lua has it: the finish reads
// no option and ignores mission:complete's answer.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class WisdomOfOurForefathers : MissionScript
    {
        public WisdomOfOurForefathers() : base(XI.Quests.MissionLog.RoV, "WISDOM_OF_OUR_FOREFATHERS") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_25_Wisdom_of_Our_Forefathers";

        // utils.MAX_UINT32 - n, as the event packet's uint32 reads it
        static int MaxUint32Minus(uint n) => unchecked((int)(uint.MaxValue - n));

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.WhereDivinitiesCollide,
            });

            b.State(current: true)
                // NOTE: The below parameters are based on minimal completion status, with current CoP mission at
                // Sheltering Doubt.  Additional captures will be necessary to determine second parameter, as the third
                // from full completion status appears to be unused.
                .Npc(Zone.TempleOfUggalepih, Npc.TempleOfUggalepih._4fx).OnTrigger(
                    QuestReply.ProgressEvent(94, 0, 1, 1, MaxUint32Minus(599), 318489, MaxUint32Minus(1237), 437038, 0))
                .OnEventFinish(Zone.TempleOfUggalepih, 94, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
