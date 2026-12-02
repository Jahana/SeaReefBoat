// The shared shape of the six Cloisters' Sugar-Coated Directive battlefields (A Shantotto Ascension Mission 4's
// fights, quest rework C3 A4): ported from scripts/battlefields/Cloister_of_{Flames,Frost,Gales,Storms,Tides,Tremors}/
// sugar-coated_directive.lua. The files differ in their zone, constant, index, NPCs, Domina's seal, mission var and
// avatar only; what they share is written once, here. Each battlefield keeps its own class (its constant and its
// LegacyPath, its slot in the containers list).
// A BattlefieldMission of 30 minutes for six, trusts allowed, no experience lost, capped at
// xi.settings.main.MAX_LEVEL, entered at the cloister's entrance and left at its protocrystal. The mission is the ASA
// log's Sugar-Coated Directive, entered by its mission var Mission[11][3]<avatar> at 1 (the entrance sets it, the
// mission's POWER_STYMIES arm) with the cloister's Domina's seal, which every entrant needs and entry keeps. The win
// grants 400 experience once per JST day (BattlefieldMission's finish). One group: the avatar's ASA prime of each
// area (the prime's key + 0, 1, 2), whose allDeath wins the fight. No hook is overridden: the win is
// BattlefieldMission's (battlefieldWin while the mission is current, the 32001), which the mission's entrance reads.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields
{
    public abstract class SugarCoatedDirectiveBattlefield : BattlefieldScript
    {
        // seal: the Domina's seal entry needs; avatar: the mission var's name (Mission[11][3]<avatar>); prime: the
        // IDs.lua mob key of the avatar's ASA prime
        protected SugarCoatedDirectiveBattlefield(string constName, int zone, int battlefield, int index,
                                                  string entryNpc, string exitNpc, int seal, string avatar,
                                                  string prime) : base(constName)
        {
            Data = new BattlefieldMissionData
            {
                ZoneId = zone,
                BattlefieldId = battlefield,
                CanLoseExp = false,
                IsMission = true,
                AllowTrusts = true,
                MaxPlayers = 6,
                LevelCapSetting = "MAX_LEVEL",
                // utils.minutes(30)
                TimeLimit = 30 * 60,
                Index = index,
                EntryNpcs = new[] { entryNpc },
                ExitNpcs = new[] { exitNpc },

                RequiredKeyItems = new BattlefieldRequiredKeyItems
                {
                    Items = { seal },
                    Keep = true,
                },
                MissionArea = XI.Quests.MissionLog.ASA,
                Mission = XI.QuestContent.Mission.Asa.SugarCoatedDirective,
                RequiredVar = "Mission[11][3]" + avatar,
                RequiredValue = 1,

                GrantXP = 400,

                Groups =
                {
                    new BattlefieldGroup
                    {
                        AreaMobIds = new[]
                        {
                            new[] { new BattlefieldMobId(prime) },
                            new[] { new BattlefieldMobId(prime, 1) },
                            new[] { new BattlefieldMobId(prime, 2) },
                        },

                        AllDeath = (q, mob) =>
                        {
                            q.Battlefield.SetStatus(BattlefieldConst.StatusWon);
                        },
                    },
                },
            };
        }

        public sealed override BattlefieldData Data { get; }
    }
}
