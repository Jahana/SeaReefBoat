// The Path Untraveled (Rhapsodies of Vana'diel Mission 1-7, Log ID 13, Mission ID 12), a line-for-line port of
// scripts/missions/rov/1_07_The_Path_Untraveled.lua (quest rework C3, R1). Shattered Telepoint (Konschtat) !pos 135 19
// 220 108; (La Theine) !pos 334 19 -60 102; (Tahrongi) !pos 179 35 255 117; Gilgamesh !pos 122.452 -9.009 -12.052 252.
// Section 1 (current): the Shattered Telepoint of Konschtat Highlands plays 3, of La Theine Plateau 14 and of Tahrongi
// Canyon 41, each at priority 1005 with option 0 the zone id and option 7 isLionGhost (Zilart's The Celestial Nexus
// completed: 1, else 0); each finish completes the mission (At Heaven's Door next). Section 2 (current, the generic
// messages): Norg's _700 shows DOOR_IS_LOCKED and Gilgamesh plays 263. Kept as the Lua has it: each telepoint reads
// isLionGhost on its own; the finishes read no option and ignore mission:complete's answer. Retail over the Lua: option
// 0 (the Lua passes only [7]); retail's Tahrongi cs 41 has num[0] = 117 (retailtap-20261115-160607 18:23:49, RD1 R3).
// Konschtat's 3 and La Theine's 14 are not captured; they take the zone id too, as the same telepoints' events in A
// Land After Time (1-11) do in the Lua and on retail (Konschtat cs 4 num[0] = 108).
using XI.Quests.Authoring;

namespace XI.QuestContent.Missions.Rov
{
    public sealed class ThePathUntraveled : MissionScript
    {
        public ThePathUntraveled() : base(XI.Quests.MissionLog.RoV, "THE_PATH_UNTRAVELED") { }

        // the require name of the Lua file this mission replaces: its slot in the containers list
        public override string LegacyPath => "scripts/missions/rov/1_07_The_Path_Untraveled";

        protected override void Build(MissionScriptBuilder b)
        {
            b.Reward(new MissionReward
            {
                NextLog = XI.Quests.MissionLog.RoV,
                NextMission = Mission.Rov.AtTheHeavensDoor,
            });

            b.State(current: true)
                .Npc(Zone.KonschtatHighlands, Npc.KonschtatHighlands.ShatteredTelepoint).OnTrigger(q =>
                {
                    // TODO: This parameter may change after the completion of Apocolypse Nigh where Lion is freed
                    // from the crystal.  This could impact this parameter, along with several successive missions.
                    // All successive missions use the isLionGhost variable, and can be used to replace should this
                    // be verified.
                    int isLionGhost =
                        q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheCelestialNexus) ? 1 : 0;

                    return QuestReply.Event(3).Option(0, q.Zone).Option(7, isLionGhost).SetPriority(1005);
                })
                .OnEventFinish(Zone.KonschtatHighlands, 3, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.LaTheinePlateau, Npc.LaTheinePlateau.ShatteredTelepoint).OnTrigger(q =>
                {
                    int isLionGhost =
                        q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheCelestialNexus) ? 1 : 0;

                    return QuestReply.Event(14).Option(0, q.Zone).Option(7, isLionGhost).SetPriority(1005);
                })
                .OnEventFinish(Zone.LaTheinePlateau, 14, q =>
                {
                    q.Mission.Complete();
                })
                .Npc(Zone.TahrongiCanyon, Npc.TahrongiCanyon.ShatteredTelepoint).OnTrigger(q =>
                {
                    int isLionGhost =
                        q.Player.HasCompletedMission(MissionLog.Zilart, Mission.Zilart.TheCelestialNexus) ? 1 : 0;

                    return QuestReply.Event(41).Option(0, q.Zone).Option(7, isLionGhost).SetPriority(1005);
                })
                .OnEventFinish(Zone.TahrongiCanyon, 41, q =>
                {
                    q.Mission.Complete();
                });

            // Generic Messages
            b.State(current: true)
                .Npc(Zone.Norg, Npc.Norg._700).OnTrigger(QuestReply.MessageSpecial(Text.Norg.DOOR_IS_LOCKED))
                // NOTE: This might not be accessible
                .Npc(Zone.Norg, Npc.Norg.Gilgamesh).OnTrigger(QuestReply.Event(263));
        }
    }
}
