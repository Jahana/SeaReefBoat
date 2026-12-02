// Divine Might (La'Loff Amphitheater), a line-for-line port of
// scripts/battlefields/LaLoff_Amphitheater/divine_might.lua (quest rework C3, B6). A plain Battlefield: index 5, 30
// minutes for 18, capped at xi.settings.main.MAX_LEVEL, no experience lost, trusts allowed, the Ark Pentasphere traded
// to qm1_1, qm1_2, qm1_3, qm1_4, qm1_5 and worn on entry (THE_SEAL_FADES), a worn one refused (INK_HAS_FADED with the
// item), no exit NPC. entryRequirement: Divine Might or Divine Might (Repeat) accepted or completed (the file's own
// method). Four groups by id per area: the five Ark Angels, superlinked, whose allDeath sets WON (no crate, no loot),
// and the pets their mob scripts call (Ark Angel MR's tiger and mandragora, Ark Angel GK's wyvern), spawned false;
// Ark_Angel_GK.lua and Ark_Angel_MR.lua read the pets' ids from this content's groups 4 and 2 or 3.
using XI.Quests.Authoring;

namespace XI.QuestContent.Battlefields.LaloffAmphitheater
{
    public sealed class DivineMight : BattlefieldScript
    {
        public DivineMight() : base("DIVINE_MIGHT") { }

        // the require name of the Lua file this battlefield replaces: its slot in the containers list
        public override string LegacyPath => "scripts/battlefields/LaLoff_Amphitheater/divine_might";

        public override BattlefieldData Data { get; } = new BattlefieldData
        {
            ZoneId = Zone.LaloffAmphitheater,
            BattlefieldId = Battlefield.DivineMight,
            CanLoseExp = false,
            AllowTrusts = true,
            MaxPlayers = 18,
            LevelCapSetting = "MAX_LEVEL",
            // utils.minutes(30)
            TimeLimit = 30 * 60,
            Index = 5,
            EntryNpcs = new[]
            {
                Npc.LaloffAmphitheater.qm11,
                Npc.LaloffAmphitheater.qm12,
                Npc.LaloffAmphitheater.qm13,
                Npc.LaloffAmphitheater.qm14,
                Npc.LaloffAmphitheater.qm15,
            },
            RequiredItems = new BattlefieldRequiredItems
            {
                Items = new[] { Item.ArkPentasphere },
                WearMessage = Text.LaloffAmphitheater.THE_SEAL_FADES,
                WornMessage = Text.LaloffAmphitheater.INK_HAS_FADED,
                WornMessageArgs = new[] { Item.ArkPentasphere },
            },
            Groups =
            {
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[]
                        {
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_HM, 24),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 22),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_EV, 16),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_TT, 14),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_GK, 12),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_HM, 32),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 30),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_EV, 24),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_TT, 22),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_GK, 20),
                        },
                        new[]
                        {
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_HM, 40),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 38),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_EV, 32),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_TT, 30),
                            new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_GK, 28),
                        },
                    },

                    Superlink = true,
                    AllDeath = (q, mob) => q.Battlefield.SetStatus(BattlefieldConst.StatusWon),
                },

                // AAMR: Tiger
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 23) },
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 31) },
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 39) },
                    },

                    Spawned = false,
                },

                // AAMR: Mandragora
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 24) },
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 32) },
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_MR, 40) },
                    },

                    Spawned = false,
                },

                // AAGK: Wyvern
                new BattlefieldGroup
                {
                    AreaMobIds = new[]
                    {
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_GK, 13) },
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_GK, 21) },
                        new[] { new BattlefieldMobId(Mob.LaloffAmphitheater.ARK_ANGEL_GK, 29) },
                    },

                    Spawned = false,
                },
            },
        };

        // Players must be on the quest or have completed the quest to enter the battlefield.
        public override bool EntryRequirement(IBattlefieldContext q, bool isRegistrant)
        {
            return q.Player.QuestStatus(XI.Quests.QuestLog.Outlands, "DIVINE_MIGHT") >=
                       XI.Quests.QuestStatus.Accepted ||
                   q.Player.QuestStatus(XI.Quests.QuestLog.Outlands, "DIVINE_MIGHT_REPEAT") >=
                       XI.Quests.QuestStatus.Accepted;
        }
    }
}
