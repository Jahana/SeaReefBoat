// Light in the Darkness, the instance (Ruhotz Silvermines, instance 9300, !instance 9300), a line-for-line port of
// scripts/zones/Ruhotz_Silvermines/instances/light_in_the_darkness.lua (quest rework C5 I1). The Crystal War quest
// Light in the Darkness (CrystalWar/LightInTheDarkness.cs) sends the char here; Pashhow Marshlands [S]'s Corroded Door
// and North Gustaberg [S]'s Stonehoused Adit enter through xi.instance (Lua, instance.lua's lookup row 9300; the next
// row, 9301 Fire in the Hole, has no script, so a char this one refuses makes instance.lua raise). registryRequirements
// and entryRequirements alike: the Mine Shaft Key. onInstanceCreated spawns the ten Quadav (ID.mob.
// SAPPHIRINE_QUADAV_OFFSET + 0 to 9: nine Sapphirine and the Sapphire); onInstanceCreatedCallback is xi.instance's;
// afterInstanceRegister: the key taken, then 4 when the quest is accepted at Prog 4 or 7. onInstanceTimeUpdate (no
// time limit: the row's is 0, and no xi.instance.updateInstanceTime) counts the dead of the ten each second and
// completes the run at seven. onInstanceFailure (xi.instance.clearInstance: the entry NPC talked to again with a run
// still set) for each char: Prog 4 becomes 7, and the char is sent to the Corroded Door in Pashhow Marshlands [S].
// onInstanceProgressUpdate is an empty function. onInstanceComplete: for each char Prog 4 or 7 becomes 5, and 10000.
// Kept as the Lua has it: the dead are counted every second, so the run completes again each second after the
// seventh death (each a new onInstanceComplete, 10000 refused while open) until the chars are gone;
// onInstanceProgressUpdate is an empty function, a field the engine calls.
using XI.Quests;
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.RuhotzSilvermines
{
    public sealed class LightInTheDarkness : InstanceScript
    {
        public LightInTheDarkness() : base(9300, "Ruhotz_Silvermines", "light_in_the_darkness") { }

        const string ProgVar = "Quest[7][19]Prog";
        // onInstanceFailure's setPos: the Corroded Door in Pashhow Marshlands [S]
        public const double FailX = -385.602, FailY = 21.970, FailZ = 456.359;
        public const int FailRot = 0;

        // ID.mob.SAPPHIRINE_QUADAV_OFFSET (zones[xi.zone.RUHOTZ_SILVERMINES]); nil raises, as the Lua's arithmetic does
        static int QuadavOffset(IInstanceContext q) =>
            q.Engine.ZoneMobId(Zone.RuhotzSilvermines, "SAPPHIRINE_QUADAV_OFFSET") ??
            throw new System.InvalidOperationException("ID.mob.SAPPHIRINE_QUADAV_OFFSET is nil");

        public override bool RegistryRequirements(IInstanceContext q) => q.Player.HasKeyItem(KeyItem.MineShaftKey);

        public override bool EntryRequirements(IInstanceContext q) => q.Player.HasKeyItem(KeyItem.MineShaftKey);

        public override void OnInstanceCreated(IInstanceContext q)
        {
            for (int i = 0; i <= 9; i++)
            {
                q.Engine.SpawnMob(QuadavOffset(q) + i, q.Instance);
            }
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            q.Player.DelKeyItem(KeyItem.MineShaftKey);

            var questStatus = q.Player.QuestStatus(QuestLog.CrystalWar, "LIGHT_IN_THE_DARKNESS");
            int questProgVar = q.Player.CharVar(ProgVar);
            if (questStatus == QuestStatus.Accepted && (questProgVar == 4 || questProgVar == 7))
            {
                // TODO in the Lua: Player is not locked during this CS and will aggro the mobs
                q.Player.StartEvent(4);
            }
        }

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed)
        {
            int deadCount = 0;
            for (int i = 0; i <= 9; i++)
            {
                var mob = q.Engine.MobById(QuadavOffset(q) + i, q.Instance);

                if (mob != null && mob.IsDead)
                {
                    deadCount = deadCount + 1;
                }
            }

            if (deadCount >= 7)
            {
                q.Instance.Complete();
            }
        }

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();
            foreach (var v in chars)
            {
                int questProgVar = v.CharVar(ProgVar);
                if (questProgVar == 4)
                {
                    v.SetCharVar(ProgVar, 7);
                }

                v.SetPos(FailX, FailY, FailZ, FailRot, Zone.PashhowMarshlandsS);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var chars = q.Instance.Chars();
            foreach (var v in chars)
            {
                int questProgVar = v.CharVar(ProgVar);
                if (questProgVar == 4 || questProgVar == 7)
                {
                    v.SetCharVar(ProgVar, 5);
                }

                v.StartEvent(10000);
            }
        }
    }
}
