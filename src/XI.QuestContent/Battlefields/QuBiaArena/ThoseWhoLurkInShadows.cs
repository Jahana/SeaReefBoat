// Those Who Lurk in Shadows (Qu'Bia Arena, A Crystalline Prophecy Mission 7's fight), a line-for-line port of
// scripts/battlefields/QuBia_Arena/those_who_lurk_in_shadows.lua (quest rework C3 A1). A BattlefieldMission of 30
// minutes for six, trusts allowed, no experience lost, capped at xi.settings.main.MAX_LEVEL, entered at BC_Entrance
// (index 20) and left at Burning_Circle, marked experimental (the framework doubles its mobs' levels and tells each
// entrant; xi.settings.map.BCNM_ENABLE_EXPERIMENTAL off leaves it out of the menu). The mission is the ACP log's Those
// Who Lurk in Shadows III, entered at ACP status 0 with the Mark of Seed, which entry takes (LOST_KEYITEM). Each area
// (stride 4 from SEED_ORC) holds four Seed Orcs, one group whose allDeath wins the fight. onEventFinishWin (the 32001
// finish) replaces BattlefieldMission's (it has no title and no grantXP): with the mission current it is completed and
// Remember Me in Your Dreams added, through player:completeMission and player:addMission, not the mission's reward;
// then a char without the Ivory Key whose ACP current is this mission or later gets LastIvoryKey at the next JST
// midnight and the Ivory Key (npcUtil.giveKeyItem). Kept as the Lua has it: the finish reads no csid and no option; its
// "move to mission script" TODO; the key goes to any winner past the mission without the key, a helper too; the second
// test reads the current after the first has moved it on, so this mission is never current there.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.QuBiaArena
{
    public sealed class ThoseWhoLurkInShadows : BattlefieldScript
    {
        public ThoseWhoLurkInShadows() : base("THOSE_WHO_LURK_IN_SHADOWS") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/QuBia_Arena/those_who_lurk_in_shadows";

        // qubiaID.mob.SEED_ORC + offset
        static BattlefieldMobId S(int offset) => new BattlefieldMobId(Mob.QubiaArena.SEED_ORC, offset);

        public override BattlefieldData Data { get; } = new BattlefieldMissionData
        {
            ZoneId = Zone.QubiaArena,
            BattlefieldId = Battlefield.ThoseWhoLurkInShadows,
            CanLoseExp = false,
            IsMission = true,
            AllowTrusts = true,
            MaxPlayers = 6,
            LevelCapSetting = "MAX_LEVEL",
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 20,
            EntryNpcs = new[] { Npc.QubiaArena.BCEntrance },
            ExitNpcs = new[] { Npc.QubiaArena.BurningCircle },
            MissionArea = XI.Quests.MissionLog.ACP,
            Mission = XI.QuestContent.Mission.Acp.ThoseWhoLurkInShadowsIii,
            MissionStatusArea = XI.Quests.MissionLog.ACP,
            RequiredMissionStatus = 0,
            RequiredKeyItems = new BattlefieldRequiredKeyItems
            {
                Items = { KeyItem.MarkOfSeed },
                Message = Text.QubiaArena.LOST_KEYITEM,
            },

            Experimental = true,

            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { S(0), S(1), S(2), S(3) },
                        new[] { S(4), S(5), S(6), S(7) },
                        new[] { S(8), S(9), S(10), S(11) },
                    },

                    AllDeath = (q, mob) =>
                    {
                        q.Battlefield.SetStatus(BattlefieldConst.StatusWon);
                    },
                },
            },
        };

        // TODO: This should be moved to mission script once converted to Interaction Framework
        public override void OnEventFinishWin(IBattlefieldContext q, int csid, int option)
        {
            var player = q.Player;

            if (player.CurrentMission(MissionLog.Acp) == XI.QuestContent.Mission.Acp.ThoseWhoLurkInShadowsIii)
            {
                player.CompleteMissionRaw(MissionLog.Acp, XI.QuestContent.Mission.Acp.ThoseWhoLurkInShadowsIii);
                player.AddMission(MissionLog.Acp, XI.QuestContent.Mission.Acp.RememberMeInYourDreams);
            }

            if (
                !player.HasKeyItem(KeyItem.IvoryKey) &&
                player.CurrentMission(MissionLog.Acp) >= XI.QuestContent.Mission.Acp.ThoseWhoLurkInShadowsIii)
            {
                player.SetCharVar("LastIvoryKey", player.JstMidnight);
                player.GiveKeyItem(KeyItem.IvoryKey);
            }
        }
    }
}
