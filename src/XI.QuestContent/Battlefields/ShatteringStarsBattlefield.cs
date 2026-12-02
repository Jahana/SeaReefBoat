// The shared shape of the fifteen Shattering Stars battlefields, the Maat fights of the Jeuno quest Shattering Stars
// (quest rework C3, B1): ported from scripts/battlefields/{Balgas_Dais,Chamber_of_Oracles,Horlais_Peak,QuBia_Arena,
// Waughroon_Shrine}/shattering_stars_<job>.lua. The files differ in their zone, constant, index, entry and exit NPCs,
// testimony and its texts, job and Maat ids; what they share is written once, here. Each battlefield keeps its own
// class (its constant and its LegacyPath, its slot in the containers list).
// A plain Battlefield (Battlefield:new): 10 minutes for one, no support job, debuffs cleaned up, capped at
// xi.settings.main.MAX_LEVEL, entered by the job's testimony (worn on entry: TESTIMONY_WEARS; a worn one is refused:
// TESTIMONY_IS_TORN, in the zone's own text table) and left at the zone's exit NPC. Its first group is Maat, one id
// to an area; its allDeath sets WON. Three fights (the summoner's, the dragoon's and the beastmaster's) have a second
// group, Maat's avatar, wyvern or pet, one id to an area, not spawned with the fight. entryRequirement: the job, level
// 66 or more, and Shattering Stars completed, or accepted with Quest[3][132]tradedTestimony 1; it reads neither
// isRegistrant nor the trade, so a party member is held to it too.
// The testimony's wear on entry is the framework's onBattlefieldEnter, which a Lua module may override
// (modules/era/lua/globals/testimony_single_use.lua: the testimony wears out on one entry); the C# framework runs that
// override as the Lua one does (quest rework C3 PR1), so no class here overrides onBattlefieldEnter.
// Kept Lua quirk: the first group's allDeath sets WON, but it is never reached: each Maat is unkillable
// (setUnkillable(true) in his mob script's onMobSpawn, scripts/zones/<zone>/mobs/Maat_<job>.lua), and his onMobFight
// wins the fight with battlefield:win() once he is under 20% HP while the player stands (the flows' wins: the kill
// leaves him at 1 HP). Three mob scripts have another battlefield:win() too: the WHM's onMobFight at its rage time,
// the NIN's on Mijin Gakure taken at 20% HP or less, the THF's when an item is stolen from him.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields
{
    public abstract class ShatteringStarsBattlefield : BattlefieldScript
    {
        private readonly int job_;

        // maat: MAAT's offset in each area; pet: the second group's (null: the file has none)
        protected ShatteringStarsBattlefield(string constName, int zone, int battlefield, int index, string entryNpc,
                                             string exitNpc, int testimony, ZoneText testimonyWears,
                                             ZoneText testimonyIsTorn, int job, int[] maat, int[] pet = null)
            : base(constName)
        {
            job_ = job;
            var data = new BattlefieldData
            {
                ZoneId = zone,
                BattlefieldId = battlefield,
                MaxPlayers = 1,
                LevelCapSetting = "MAX_LEVEL",
                AllowSubjob = false,
                CleanupDebuffs = true,
                // utils.minutes(10)
                TimeLimit = 10 * 60,
                Index = index,
                EntryNpcs = new[] { entryNpc },
                ExitNpcs = new[] { exitNpc },
                RequiredItems = new BattlefieldRequiredItems
                {
                    Items = new[] { testimony },
                    WearMessage = testimonyWears,
                    WornMessage = testimonyIsTorn,
                },

                Groups =
                {
                    new BattlefieldGroup
                    {
                        AreaMobIds = AreaMobs(maat),

                        AllDeath = (q, mob) =>
                        {
                            q.Battlefield.SetStatus(BattlefieldConst.StatusWon);
                        },
                    },
                },
            };
            if (pet != null)
            {
                data.Groups.Add(new BattlefieldGroup
                {
                    AreaMobIds = AreaMobs(pet),

                    Spawned = false,
                });
            }
            Data = data;
        }

        public sealed override BattlefieldData Data { get; }

        // { { ID.mob.MAAT + a }, { ID.mob.MAAT + b }, { ID.mob.MAAT + c } }: one id to an area
        private static BattlefieldMobId[][] AreaMobs(int[] offsets) => new[]
        {
            new[] { new BattlefieldMobId("MAAT", offsets[0]) },
            new[] { new BattlefieldMobId("MAAT", offsets[1]) },
            new[] { new BattlefieldMobId("MAAT", offsets[2]) },
        };

        public sealed override bool EntryRequirement(IBattlefieldContext q, bool isRegistrant)
        {
            bool jobRequirement = q.Player.MainJob == job_;
            bool levelRequirement = q.Player.MainLevel >= 66;
            var questStatus = q.Player.QuestStatus(XI.Quests.QuestLog.Jeuno, "SHATTERING_STARS");
            bool questRequirement = questStatus == XI.Quests.QuestStatus.Completed ||
                                    (questStatus == XI.Quests.QuestStatus.Accepted &&
                                     q.Player.CharVar("Quest[3][132]tradedTestimony") == 1);

            return jobRequirement && levelRequirement && questRequirement;
        }
    }
}
