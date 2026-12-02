// Silver Sea Remnants, the instance (Salvage; Silver Sea Remnants, instance 7600, !instance 7600), a line-for-line port
// of scripts/zones/Silver_Sea_Remnants/instances/silver_sea_remnants.lua (quest rework C5 I2). Only the GM !instance
// command makes this run: Alzadaal Undersea Ruins' Gilded Gateway (_20t.lua) answers NOTHING_HAPPENS and no lookup
// entry or other script leads into it (ruling D2: ported, every hook waived, the fake checks pin each body).
// registryRequirements and entryRequirements: level 65 and the Remnants Permit. onInstanceCreated: stage 1, progress 1;
// onInstanceCreatedCallback is xi.instance's. afterInstanceRegister unequips MAIN to BACK, puts on the five pathos
// (Encumbrance, Obliviscence, Omerta, Impairment, Debilitation, 6000 s each), gives the Cage of S. Remnants Fireflies
// (a temporary item) and takes the permit. onInstanceTimeUpdate is xi.instance.updateInstanceTime with the zone's
// texts; onInstanceFailure despawns every mob of the run and tells each char MISSION_FAILED (10, 10) with cutscene 1.
// onTriggerAreaEnter, onInstanceProgressUpdate, onInstanceComplete and onEventUpdate are empty functions;
// onEventFinish: 1 sends every char to Alzadaal Undersea Ruins (580, 0, 500).
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.SilverSeaRemnants
{
    public sealed class SilverSeaRemnants : InstanceScript
    {
        public SilverSeaRemnants() : base(7600, "Silver_Sea_Remnants", "silver_sea_remnants") { }

        // xi.effect.ENCUMBRANCE_I .. DEBILITATION (scripts/enum/effect.codegen.lua:259-263)
        public const int EncumbranceI = 259, Obliviscence = 260, Impairment = 261, Omerta = 262, Debilitation = 263;
        // the pathos' duration, seconds
        public const int PathosDuration = 6000;
        // onEventFinish's setPos in Alzadaal Undersea Ruins
        public const double ExitX = 580, ExitY = 0, ExitZ = 500;
        public const int ExitRot = 192;

        // Requirements for the first player registering the instance
        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.MainLevel >= 65 && q.Player.HasKeyItem(KeyItem.RemnantsPermit);

        // Requirements for further players entering an already-registered instance
        public override bool EntryRequirements(IInstanceContext q) =>
            q.Player.MainLevel >= 65 && q.Player.HasKeyItem(KeyItem.RemnantsPermit);

        // Called on the instance once it is created and ready
        public override void OnInstanceCreated(IInstanceContext q)
        {
            q.Instance.SetStage(1);
            q.Instance.SetProgress(1);
        }

        // Once the instance is ready inform the requester that it's ready
        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

        // When the player zones into the instance
        public override void AfterInstanceRegister(IInstanceContext q)
        {
            for (int i = Slot.Main; i <= Slot.Back; i++)
            {
                q.Engine.UnequipItem(q.Player, i);
            }

            q.Player.AddStatusEffectForDuration(EncumbranceI, 0xFFFF, PathosDuration);
            q.Player.AddStatusEffectForDuration(Obliviscence, 1, PathosDuration);
            q.Player.AddStatusEffectForDuration(Omerta, 0x3F, PathosDuration);
            q.Player.AddStatusEffectForDuration(Impairment, 3, PathosDuration);
            q.Player.AddStatusEffectForDuration(Debilitation, 0x1FF, PathosDuration);
            q.Engine.AddTempItem(q.Player, Item.CageOfSRemnantsFireflies);
            q.Player.DelKeyItem(KeyItem.RemnantsPermit);
        }

        // Instance 'tick'
        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.SilverSeaRemnants);

        // On fail
        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();
            var mobs = q.Instance.Mobs();

            foreach (var entity in mobs)
            {
                q.Engine.DespawnMob(entity.Id, q.Instance);
            }

            foreach (var players in chars)
            {
                players.MessageSpecial(q.Text.Id(Text.SilverSeaRemnants.MISSION_FAILED), 10, 10);
                players.StartCutscene(1);
            }
        }

        public override void OnTriggerAreaEnter(IInstanceContext q)
        {
        }

        // When something in the instance calls: instance:setProgress(...)
        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
        }

        // On win
        public override void OnInstanceComplete(IInstanceContext q)
        {
        }

        // Standard event hooks, these will take priority over everything apart from m_event.Script
        // Omitting this will fallthrough to the same calls in the Zone.lua
        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
            var instance = q.Engine.InstanceOf(q.Player);
            var chars = instance.Chars();

            if (csid == 1)
            {
                foreach (var players in chars)
                {
                    players.SetPos(ExitX, ExitY, ExitZ, ExitRot, Zone.AlzadaalUnderseaRuins);
                }
            }
        }
    }
}
