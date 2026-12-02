// Shades of Vengeance, the instance (Periqia, instance 5600, !instance 5600), a line-for-line port of
// scripts/zones/Periqia/instances/shades_of_vengeance.lua (quest rework C5 P1). ToAU 31 Shades of Vengeance
// (Missions/Toau/ShadesOfVengeance.cs) sends the char here; Caedarva Mire's Runic Seal (_273.lua) enters through
// xi.assault.onRunicTrigger, which with no assault orders falls to xi.instance (Lua, instance.lua's lookup row 5600).
// registryRequirements: the mission current and the Periqia Assault Area Entry Permit; entryRequirements: a later
// ToAU mission or the permit. afterInstanceRegister: the permit, when held, fades (FADES_INTO_NOTHINGNESS) and is
// taken; the Cage of Dvucca Fireflies (a temporary item) and TIME_TO_COMPLETE (the time limit in minutes).
// onInstanceCreated spawns the ten K23H1-LAMIA (ID.mob.K23H1_LAMIA + 0 to 9); onInstanceCreatedCallback is
// xi.instance's; onInstanceTimeUpdate is xi.instance.updateInstanceTime with Periqia's texts (the time messages, the
// wipe, the failure by time). onInstanceFailure: for each char of the run, the mission's Timer var (VanadielUniqueDay
// + 1) when on this mission, MISSION_FAILED (10, 10) and 102. onInstanceProgressUpdate completes the run at 10 progress
// (each Lamia's despawn adds 1 to 4: K23H1-LAMIA.lua) once; onInstanceComplete sets status 1 for one on this mission
// and plays 102 for each.
// Kept as the Lua has it: instance:getTimeLimit() / 60 is a Lua division, here an int one; the limit is the row's
// minutes times 60 (no script sets it), so the quotient is whole and the same.
using XI.Quests.Authoring;

namespace XI.QuestContent.Instances.Periqia
{
    public sealed class ShadesOfVengeance : InstanceScript
    {
        public ShadesOfVengeance() : base(5600, "Periqia", "shades_of_vengeance") { }

        const int ToauLog = MissionLog.Toau;
        const int ThisMission = Mission.Toau.ShadesOfVengeance;

        public override bool RegistryRequirements(IInstanceContext q) =>
            q.Player.CurrentMission(ToauLog) == ThisMission &&
            q.Player.HasKeyItem(KeyItem.PeriqiaAssaultAreaEntryPermit);

        public override bool EntryRequirements(IInstanceContext q) =>
            q.Player.CurrentMission(ToauLog) > ThisMission ||
            q.Player.HasKeyItem(KeyItem.PeriqiaAssaultAreaEntryPermit);

        public override void AfterInstanceRegister(IInstanceContext q)
        {
            var instance = q.Engine.InstanceOf(q.Player);

            if (q.Player.HasKeyItem(KeyItem.PeriqiaAssaultAreaEntryPermit))
            {
                q.Player.MessageSpecial(q.Text.Id(Text.Periqia.FADES_INTO_NOTHINGNESS),
                    KeyItem.PeriqiaAssaultAreaEntryPermit);
                q.Player.DelKeyItem(KeyItem.PeriqiaAssaultAreaEntryPermit);
            }

            q.Engine.AddTempItem(q.Player, Item.CageOfDvuccaFireflies);
            q.Player.MessageSpecial(q.Text.Id(Text.Periqia.TIME_TO_COMPLETE), instance.TimeLimit / 60);
        }

        public override void OnInstanceCreated(IInstanceContext q)
        {
            for (int i = 0; i <= 9; i++)
            {
                q.Engine.SpawnMob(K23h1Lamia(q) + i, q.Instance);
            }
        }

        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            q.Engine.OnInstanceCreatedCallback(q.Player, q.Instance);

        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Zone.Periqia);

        public override void OnInstanceFailure(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                if (v.CurrentMission(ToauLog) == ThisMission)
                {
                    v.SetCharVar("Mission[4][30]Timer", q.Engine.VanadielUniqueDay + 1);
                }

                v.MessageSpecial(q.Text.Id(Text.Periqia.MISSION_FAILED), 10, 10);
                v.StartEvent(102);
            }
        }

        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (progress >= 10 && !q.Instance.Completed)
            {
                q.Instance.Complete();
            }
        }

        public override void OnInstanceComplete(IInstanceContext q)
        {
            var chars = q.Instance.Chars();

            foreach (var v in chars)
            {
                if (v.CurrentMission(ToauLog) == ThisMission)
                {
                    v.SetMissionStatus(ToauLog, 1);
                }

                v.StartEvent(102);
            }
        }

        // ID.mob.K23H1_LAMIA (zones[xi.zone.PERIQIA]); nil raises, as the Lua's arithmetic on it does
        static int K23h1Lamia(IInstanceContext q) =>
            q.Engine.ZoneMobId(Zone.Periqia, "K23H1_LAMIA") ??
            throw new System.InvalidOperationException("ID.mob.K23H1_LAMIA is nil");
    }
}
