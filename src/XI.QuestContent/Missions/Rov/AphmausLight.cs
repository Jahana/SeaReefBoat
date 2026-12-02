// Aphmau's Light (Rhapsodies of Vana'diel Mission 2-9, Log ID 13, Mission ID 62; the Lua header says 2-7), a
// line-for-line port of scripts/missions/rov/2_09_Aphmaus_Light.lua (quest rework C3, R2). Its one section (current):
// Aht Urhgan Whitegate's Imperial Whitegate plays the progress event 166 with text table 0 from ToAU Royal Puppeteer
// (11) on, else UNABLE_TO_PROGRESS_ROV; 166's finish completes the mission (the Cipher: Nashmeira II; Reunited next).
// Kept as the Lua has it: the finish reads no option and ignores mission:complete's answer; UNABLE_TO_PROGRESS_ROV is
// Message priority. Ever Forward's 30039 makes this mission current; its 166 skips it.
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class AphmausLight : MissionScript
    {
        public AphmausLight() : base(XI.Quests.MissionLog.RoV, "APHMAUS_LIGHT") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/2_09_Aphmaus_Light";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                Item = Item.CipherOfNashmeirasAlterEgoIi,
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.Reunited,
            });

            b.State(current: true)
                .Npc(Zone.AhtUrhganWhitegate, Npc.AhtUrhganWhitegate.ImperialWhitegate).OnTrigger(q =>
                {
                    if (q.Player.CurrentMission(MissionLog.Toau) >= Mission.Toau.RoyalPuppeteer)
                    {
                        // NOTE: The first 4 parameters for this event change the available dialogue.  This remains
                        // all zeroes until the player has progressed at least past TOAU21.  No changes are implemented
                        // at this time until viable captures are obtained.

                        return QuestReply.ProgressEvent(166).TextTable(0);
                    }
                    else
                    {
                        return QuestReply.MessageSpecial(Text.AhtUrhganWhitegate.UNABLE_TO_PROGRESS_ROV);
                    }
                })
                .OnEventFinish(Zone.AhtUrhganWhitegate, 166, q =>
                {
                    q.Mission.Complete();
                });
        }
    }
}
