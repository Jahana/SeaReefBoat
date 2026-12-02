// Balamor's Ruse (Seekers of Adoulin Mission 4-6, Log ID 12, Mission ID 104), a line-for-line port of
// scripts/missions/soa/4_6_0_Balamors_Ruse.lua (quest rework C3 S7). Levil !pos -87.204 3.350 12.655 256. Its one
// section (current):
// - Western Adoulin's Levil plays an event 40 (256, 0, 255, 0, 61110144, 4640962, 3903, 131181);
// - Rala Waterways' Duskbringer Bat, New Moon Bats, Skittering Spider, Spoutdrenched Toad and Waterway Pugil share one
//   death handler (keyItemOnMobDeath): for the killer (optParams.isKiller, or noKiller), on math.randomInt(1, 100) at
//   most 20, every member of the killer's party (player:getParty()) standing in the mob's zone with Balamor's Ruse
//   current gets the Consummate Simulacrum (npcUtil.giveKeyItem);
// - Rala Waterways' zone-in plays 369 at Status 1, whose finish completes the mission (The Charlatan next);
// - Rala Waterways [U]'s finish of 1000 (the fight cleared) sets the mission's Status var to 1 and sends the char to
//   Rala Waterways (setPos 309.98 -5.768 -299.833, rotation 128). Behind the Sluices' instance
//   (scripts/zones/Rala_Waterways_U/instances/behind_the_sluices.lua) starts 1000 for every char inside when it
//   completes, and its registry reads the crank and SoA status 2, not the mission.
// Kept as the Lua has it: the Lua's notes (the mobs and the rate to be measured; the 20% below the capture's rate; 1000
// an assumption until the instance is implemented); the death handler's `player and` always holds (the lookup runs no
// handler without a player), so noKiller (true only with no player) never decides; one roll, drawn in the killer's
// run, gives the key item to every qualifying member, and one who already holds it gets nothing (npcUtil.giveKeyItem);
// 369's and 1000's finishes act on any option (Rala Waterways [U]'s Zone.lua also runs on 1000's option 0, sending the
// char to -530.6 -5.7 59.9).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Soa
{
    public sealed class BalamorsRuse : MissionScript
    {
        public BalamorsRuse() : base(XI.Quests.MissionLog.SoA, "BALAMORS_RUSE") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/soa/4_6_0_Balamors_Ruse";

        // keyItemOnMobDeath's onMobDeath
        private static void KeyItemOnMobDeath(IQuestContext q)
        {
            // TODO: Mobs that grant this KI and the rate in which it drops needs to be measured further.
            // (the Lua's `player and`, which fetches the party, always holds here: no handler runs without a player)
            // Only run once, not once per party member; the 20 is currently set to a lower value than observed in
            // capture.
            if ((q.MobDeath.IsKiller || q.MobDeath.NoKiller) &&
                q.Player.RandomInt(1, 100) <= 20)
            {
                int zoneID = q.Mob.ZoneId; // Fetch the zoneId of the mob to ensure correct zone in case of no killer.

                q.Player.ForEachPartyMember(partyMember =>
                {
                    if (partyMember.ZoneId == zoneID &&
                        partyMember.CurrentMission(MissionLog.Soa) == Mission.Soa.BalamorsRuse)
                    {
                        partyMember.GiveKeyItem(KeyItem.ConsummateSimulacrum);
                    }
                });
            }
        }

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.SoA,
                NextMission = Mission.Soa.TheCharlatan,
            });

            b.State(current: true)
                .Npc(Zone.WesternAdoulin, Npc.WesternAdoulin.Levil)
                .OnTrigger(QuestReply.Event(40, 256, 0, 255, 0, 61110144, 4640962, 3903, 131181))
                // TODO: This might apply to all mobs in zone, but currently only implements mobs that
                // were specifically mentioned in sources.
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.DuskbringerBat).OnMobDeath(KeyItemOnMobDeath)
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.NewMoonBats).OnMobDeath(KeyItemOnMobDeath)
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.SkitteringSpider).OnMobDeath(KeyItemOnMobDeath)
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.SpoutdrenchedToad).OnMobDeath(KeyItemOnMobDeath)
                .Npc(Zone.RalaWaterways, Npc.RalaWaterways.WaterwayPugil).OnMobDeath(KeyItemOnMobDeath)
                .OnZoneIn(Zone.RalaWaterways, q =>
                {
                    if (q.Mission.Var("Status") == 1)
                    {
                        return QuestReply.Event(369);
                    }

                    return null;
                })
                .OnEventFinish(Zone.RalaWaterways, 369, q =>
                {
                    q.Mission.Complete();
                })
                // TODO: The assumption for this mission script is to catch Event 1000 which is
                // sent once the battlefield has been cleared.  This needs to be verified upon
                // implementation of the instance.
                .OnEventFinish(Zone.RalaWaterwaysU, 1000, q =>
                {
                    q.Mission.SetVar("Status", 1);
                    q.Player.SetPos(309.98, -5.768, -299.833, 128, Zone.RalaWaterways);
                });
        }
    }
}
