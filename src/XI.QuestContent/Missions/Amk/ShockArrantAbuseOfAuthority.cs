// Shock! Arrant Abuse of Authority (A Moogle Kupo d'Etat Mission 7, Log ID 10, Mission ID 6), a line-for-line port of
// scripts/missions/amk/07_Shock_Arrant_Abuse_of_Authority.lua (quest rework C3 A2). Inconspicuous Door !pos -15 1.300
// 68 244; the Moldy Worm-Eaten Chest comes from the chocobo dig (hobbies/chocobo_digging, xi.amk.helpers.chocoboDig).
// Two sections on the chest, each Upper Jeuno's Inconspicuous Door: without it (the digging minigame) 10189 with the
// digging zone's cutscene (xi.amk.helpers.getDiggingZone, which rolls and saves the zone when none is set, and
// digSites[zone].eventID), a reminder with no finish; with it 10183, whose finish completes the mission (Lender Beware!
// Read the Fine Print next) and takes the chest when the completion succeeded. Kept as the Lua has it: 10183's finish
// reads no option; the reward has no item, so the completion always succeeds and the chest is always taken.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Amk
{
    public sealed class ShockArrantAbuseOfAuthority : MissionScript
    {
        public ShockArrantAbuseOfAuthority() : base(XI.Quests.MissionLog.AMK, "SHOCK_ARRANT_ABUSE_OF_AUTHORITY") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/amk/07_Shock_Arrant_Abuse_of_Authority";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.AMK,
                NextMission = Mission.Amk.LenderBewareReadTheFinePrint,
            });

            // Digging minigame, handled in xi.amk.helpers and chocobo_digging.lua
            b.State(current: true, when: q =>
                    !q.Player.HasKeyItem(KeyItem.MoldyWormEatenChest))
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                // Reminder
                .OnTrigger(q =>
                {
                    // Variable is stored as 1-indexed zone offset, cutscenes are 0-indexed
                    int diggingZone = q.Player.AmkDiggingZone();
                    int diggingZoneCsId = q.Player.AmkDigSiteEventId(diggingZone);
                    return QuestReply.ProgressEvent(10189, diggingZoneCsId);
                });

            // Got the KI
            b.State(current: true, when: q =>
                    q.Player.HasKeyItem(KeyItem.MoldyWormEatenChest))
                .Npc(Zone.UpperJeuno, Npc.UpperJeuno.InconspicuousDoor)
                .OnTrigger(q =>
                {
                    return QuestReply.ProgressEvent(10183);
                })
                .OnEventFinish(Zone.UpperJeuno, 10183, q =>
                {
                    if (q.Mission.Complete())
                    {
                        q.Player.DelKeyItem(KeyItem.MoldyWormEatenChest);
                    }
                });
        }
    }
}
