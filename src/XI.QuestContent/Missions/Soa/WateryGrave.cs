// Watery Grave (Seekers of Adoulin Mission 5-3-2, Log ID 12, Mission ID 118), a line-for-line port of
// scripts/missions/soa/5_3_2_Watery_Grave.lua (quest rework C3 S8). Its one section (current):
// - the Rala Waterways zone-in plays 375 at Status 1;
// - the Rala Waterways afterZoneIn, while the char lacks the Ash Runic Board, the mission's Status var is 0 and its
//   Timer var is at most VanadielUniqueDay(), takes the Blank Ash Runic Board (player:delKeyItem, no message) and
//   gives the Ash Runic Board;
// - 375's finish completes the mission (Blood for Blood next) and, when the completion answers true, takes the Blank
//   Ash Runic Board, sends Rala Waterways' KEYITEM_LOST with it, gives the Aged Undying Naakual Crest and Teodor's
//   Blood Sigil, sends THREE_BLOOD_SIGILS_PULSE and gives the Crystallized Psyche;
// - Rala Waterways [U]'s 1000 finish sets the Status var to 1 and sends the char to Rala Waterways (setPos 256 -5.768
//   60, rotation 128).
// Kept as the Lua has it: 1000 is the Behind the Sluices instance's (its onInstanceComplete starts it for every char
// inside, whatever the mission); KEYITEM_LOST is sent whether or not the blank board was held; the finishes act on
// any option.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class WateryGrave : MissionScript
    {
        public WateryGrave() : base(XI.Quests.MissionLog.SoA, "WATERY_GRAVE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/5_3_2_Watery_Grave";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.BloodForBlood,
            });

            b.State(current: true)
                .OnZoneIn(Zone.RalaWaterways, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(375);
                    }

                    return null;
                })
                .OnAfterZoneIn(Zone.RalaWaterways, q =>
                {
                    if (!q.Player.HasKeyItem(KeyItem.AshRunicBoard) &&
                        q.Mission.Var("Status") == 0 &&
                        q.Mission.Var("Timer") <= q.Player.VanadielUniqueDay)
                    {
                        q.Player.DelKeyItem(KeyItem.BlankAshRunicBoard);
                        q.Player.GiveKeyItem(KeyItem.AshRunicBoard);
                    }

                    return null;
                })
                .OnEventFinish(Zone.RalaWaterways, 375, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.DelKeyItem(KeyItem.BlankAshRunicBoard);
                        q.Text.Special(Text.RalaWaterways.KEYITEM_LOST, KeyItem.BlankAshRunicBoard);
                        q.Player.GiveKeyItem(KeyItem.AgedUndyingNaakualCrest);
                        q.Player.GiveKeyItem(KeyItem.TeodorsBloodSigil);
                        q.Text.Special(Text.RalaWaterways.THREE_BLOOD_SIGILS_PULSE);
                        q.Player.GiveKeyItem(KeyItem.CrystallizedPsyche);
                    }
                })
                .OnEventFinish(Zone.RalaWaterwaysU, 1000, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(256, -5.768, 60, 128, Zone.RalaWaterways);
                });
        }
    }
}
