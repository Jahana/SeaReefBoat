// Cauterize (Rhapsodies of Vana'diel Mission 2-14, Log ID 13, Mission ID 72), a line-for-line port of
// scripts/missions/rov/2_14_Cauterize.lua (quest rework C3, R3). Cavernous Maws: Batallia Downs !pos -48 0.1 435 105,
// Rolanberry Fields !pos -198 8 361 110, Sauromugue Champaign !pos 369 8 -227 120, Batallia Downs [S] !pos -48 0 435
// 84, Rolanberry Fields [S] !pos -198 8 360 91, Sauromugue Champaign [S] !pos 369 8 -227 98. Its one section (current):
// in each of the six zones the qm_maw plays, when xi.rhapsodies.charactersAvailable answers true (Cait Sith, whom
// Cauterize needs, is not in a WotG mission that holds her), the progress event of the zone's row with its eight
// arguments, the second replaced by 1 from WotG Fork in the Road (49) on, else 0; else it shows the zone's
// UNABLE_TO_PROGRESS (0, 2) at Message priority. The zone's event finish completes the mission (Lightsworm; the reward
// names no next mission, so the RoV current is 0), adds and completes Uncertain Destinations, and adds Ganged Up On.
// Kept as the Lua has it: the finishes read no option and ignore mission:complete's answer.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class Cauterize : MissionScript
    {
        public Cauterize() : base(XI.Quests.MissionLog.RoV, "CAUTERIZE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_14_Cauterize";

        // utils.MAX_UINT32 - n, as the event packet's uint32 reads it
        static int MaxUint32Minus(uint n) => unchecked((int)(uint.MaxValue - n));

        // NOTE: No capture exists which causes the player to land on Uncertain Destinations. It is possible that this
        // requires absolutely no progress in WotG, and is not included in the current implementation. Event parameters
        // are implemented only based on the data below, and may need to be updated in the future.

        // Requirements Note: Contrary to guides, this specific cutscene becomes available at WotG M3 with Cait Sith
        // available.  This CS does not display immediately after that mission CS, and interaction is required with
        // the QM.

        // Additional Note: Goblin Footprint displays various values (0..2) for the first parameter which appears to not
        // impact the CS.  Only the second parameter is consistent.  Params 2 and 3 change on

        // WotG Completed, TOAU Completed :  0, 2, 1 (Ganged Up On 3, Goblin Footprint, No Capture)
        // Current Mission WotG50         :  1, 1, 0
        // Current Mission WotG8          :  1, 0, 0
        // Current Mission WotG3          :  1, 0, 0

        // Default values for mission events: the csid, then its eight arguments.
        static readonly Dictionary<int, int[]> EventIdByZone = new Dictionary<int, int[]>
        {
            [Zone.BatalliaDowns] = new[] { 20, 0, 0, 0, MaxUint32Minus(1), 436377, 183, 624793, 21299 },
            [Zone.RolanberryFields] = new[]
            {
                18, 0, 0, 0, MaxUint32Minus(1), MaxUint32Minus(687432), MaxUint32Minus(1173), 32387, 0,
            },
            [Zone.SauromugueChampaign] = new[]
            {
                19, 0, 0, 0, MaxUint32Minus(1), MaxUint32Minus(2049), MaxUint32Minus(1325423232), 1, 3871,
            },
            [Zone.BatalliaDownsS] = new[] { 23, 0, 0, 0, MaxUint32Minus(1), 1996485631, 2147483519, 3, 0 },
            [Zone.RolanberryFieldsS] = new[] { 19, 0, 0, 0, MaxUint32Minus(1), 0, 1, 0, 7 },
            [Zone.SauromugueChampaignS] = new[] { 31, 0, 0, 0, MaxUint32Minus(1), 0, 4653057, 0, 1 },
        };

        static QuestReply QmOnTrigger(IQuestContext q)
        {
            ushort zoneId = q.Zone;

            if (q.Player.RhapsodiesCharactersAvailable())
            {
                // NOTE: Tables are userdata; make a copy of the desired row before modifying.
                int[] eventPack = (int[])EventIdByZone[zoneId].Clone();

                eventPack[2] = q.Player.CurrentMission(MissionLog.Wotg) >= Mission.Wotg.ForkInTheRoad ? 1 : 0;

                var args = new QuestArg[eventPack.Length - 1];
                for (int i = 1; i < eventPack.Length; i++)
                {
                    args[i - 1] = eventPack[i];
                }

                return QuestReply.ProgressEvent(eventPack[0], args);
            }
            else
            {
                return QuestReply.MessageSpecial(new ZoneText(zoneId, "UNABLE_TO_PROGRESS"), 0, 2);
            }
        }

        static void QmEventFinish(IQuestContext q)
        {
            q.Mission.Complete();

            q.Player.AddMission(MissionLog.Rov, Mission.Rov.UncertainDestinations);
            q.Player.CompleteMissionRaw(MissionLog.Rov, Mission.Rov.UncertainDestinations);

            q.Player.AddMission(MissionLog.Rov, Mission.Rov.GangedUpOn);
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                KeyItem = KeyItem.Lightsworm,
            });

            b.State(current: true)
                .Npc(Zone.BatalliaDowns, Npc.BatalliaDowns.qmmaw).OnTrigger(QmOnTrigger)
                .OnEventFinish(Zone.BatalliaDowns, 20, QmEventFinish)
                .Npc(Zone.RolanberryFields, Npc.RolanberryFields.qmmaw).OnTrigger(QmOnTrigger)
                .OnEventFinish(Zone.RolanberryFields, 18, QmEventFinish)
                .Npc(Zone.SauromugueChampaign, Npc.SauromugueChampaign.qmmaw).OnTrigger(QmOnTrigger)
                .OnEventFinish(Zone.SauromugueChampaign, 19, QmEventFinish)
                .Npc(Zone.BatalliaDownsS, Npc.BatalliaDownsS.qmmaw).OnTrigger(QmOnTrigger)
                .OnEventFinish(Zone.BatalliaDownsS, 23, QmEventFinish)
                .Npc(Zone.RolanberryFieldsS, Npc.RolanberryFieldsS.qmmaw).OnTrigger(QmOnTrigger)
                .OnEventFinish(Zone.RolanberryFieldsS, 19, QmEventFinish)
                .Npc(Zone.SauromugueChampaignS, Npc.SauromugueChampaignS.qmmaw).OnTrigger(QmOnTrigger)
                .OnEventFinish(Zone.SauromugueChampaignS, 31, QmEventFinish);
        }
    }
}
