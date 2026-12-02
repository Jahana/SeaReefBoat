// An assault, the C# InstanceAssault (scripts/globals/assault/container.lua:10-207; quest rework C5 A1). Its data are
// InstanceAssault:new's fields (AssaultData, container.lua:38-62) and its hooks are the instanceObject that register()
// builds (:148-207): each field calls the content's method, which an assault may override and call back
// ("InstanceAssault.methodName(self, ...)" is base.Method(q)). The engine finds it under scripts/assaults (the
// InstanceScript's assault path), and the bridge (ZoneHost.AssaultScripts) also puts its content table at
// xi.assault.contents[assaultID] and in xi.assault.contentsByZone[zoneID] as register() does, for the framework
// functions that stay Lua until every assault is C# (onRunicTrigger, onAssaultUpdate, onEventFinish,
// runeReleaseFinish, onLockboxTrigger: they read the table's assaultID, instanceID, requiredOrders, entranceParams,
// basePoints, suggestedLevel and call its onLockboxOpen).
// onEventUpdate and onEventFinish are set as register() sets them, and do nothing (container.lua:125-129); the engine
// looks for an instance's event hooks under the zones path only (ruling D8), so no statement reaches them.
using System;
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults
{
    // one { baseID = ID.mob.<KEY>, offset = n } group of content.mobs or content.npcs: the ids key and the offset
    public readonly record struct AssaultGroup(string Key, int Offset);

    // InstanceAssault:new's data (container.lua:38-62), each optional field null when the Lua file leaves it out
    public sealed class AssaultData
    {
        // the xi.assault.mission id (assaultID), the instance_list row (instanceID), the instanced zone (zoneID) and
        // its zone_settings name, the instance_list row's instance_name
        public int AssaultId { get; init; }
        public int InstanceId { get; init; }
        public int ZoneId { get; init; }
        public string ZoneFolder { get; init; }
        public string InstanceName { get; init; }
        // xi.assault.assaultArea (assaultArea), the orders key item (requiredOrders), suggestedLevel
        public int AssaultArea { get; init; }
        public int RequiredOrders { get; init; }
        public int SuggestedLevel { get; init; }
        // basePoints and requiredProgress (null: nil)
        public int? BasePoints { get; init; }
        public int? RequiredProgress { get; init; }
        // runeOfReleasePos and ancientBoxPos { x, y, z, rot } (null: {}), releasePos { x, z } (null: {})
        public (double X, double Y, double Z, int Rot)? RuneOfReleasePos { get; init; }
        public (double X, double Y, double Z, int Rot)? AncientBoxPos { get; init; }
        public (int X, int Z)? ReleasePos { get; init; }
        public AssaultEntrance Entrance { get; init; }
        // content.mobs, content.npcs (groups, in the table's order) and content.wallNPCs (ids keys)
        public IReadOnlyList<AssaultGroup> Mobs { get; init; } = Array.Empty<AssaultGroup>();
        public IReadOnlyList<AssaultGroup> Npcs { get; init; } = Array.Empty<AssaultGroup>();
        public IReadOnlyList<string> WallNpcs { get; init; } = Array.Empty<string>();
        // content.loot.appraisalReward and content.loot.bonusLoot (null: nil)
        public IReadOnlyList<BattlefieldLootGroup> AppraisalReward { get; init; }
        public IReadOnlyList<BattlefieldLootGroup> BonusLoot { get; init; }
    }

    public abstract class AssaultScript : InstanceScript
    {
        protected AssaultScript(AssaultData data)
            : base(data.InstanceId, data.ZoneFolder, data.InstanceName, assault: true)
        {
            Data = data;
        }

        public AssaultData Data { get; }

        // ---- register()'s instanceObject (container.lua:159-204) ----

        // registryRequirements: xi.assault.checkRequirements and the Assault Armband
        public override bool RegistryRequirements(IInstanceContext q) =>
            AssaultFramework.CheckRequirements(q.Player, Data) &&
            q.Player.HasKeyItem(KeyItem.AssaultArmband);

        // entryRequirements: xi.assault.checkRequirements
        public override bool EntryRequirements(IInstanceContext q) =>
            AssaultFramework.CheckRequirements(q.Player, Data);

        // onInstanceCreatedCallback: xi.assault.onInstanceCreatedCallback(player, instance, content)
        public override void OnInstanceCreatedCallback(IInstanceContext q) =>
            AssaultFramework.OnInstanceCreatedCallback(q, Data);

        // onInstanceFailure: content:onAssaultFail(instance)
        public override void OnInstanceFailure(IInstanceContext q) => OnAssaultFail(q);

        // ---- InstanceAssault's methods (container.lua:103-146), an assault's to override ----

        // afterInstanceRegister: xi.assault.afterInstanceRegistration(player, self)
        public override void AfterInstanceRegister(IInstanceContext q) =>
            AssaultFramework.AfterInstanceRegistration(q, Data);

        // onInstanceCreated: xi.assault.onInstanceSetup(instance, self)
        public override void OnInstanceCreated(IInstanceContext q) => AssaultFramework.OnInstanceSetup(q, Data);

        // onInstanceTimeUpdate: xi.instance.updateInstanceTime(instance, elapsed, zones[self.zoneID].text)
        public override void OnInstanceTimeUpdate(IInstanceContext q, int elapsed) =>
            q.Engine.UpdateInstanceTime(q.Instance, elapsed, Data.ZoneId);

        // onInstanceProgressUpdate: complete once the progress reaches requiredProgress
        public override void OnInstanceProgressUpdate(IInstanceContext q, int progress)
        {
            if (Data.RequiredProgress is int required && progress >= required && !q.Instance.Completed)
            {
                q.Instance.Complete();
            }
        }

        // onEventUpdate, onEventFinish: empty
        public override void OnEventUpdate(IInstanceContext q, int csid, int option)
        {
        }

        public override void OnEventFinish(IInstanceContext q, int csid, int option)
        {
        }

        // onInstanceComplete: xi.assault.onInstanceComplete(instance, releasePos.x, releasePos.z)
        public override void OnInstanceComplete(IInstanceContext q) =>
            AssaultFramework.OnInstanceComplete(q, Data.ReleasePos);

        // content:onLockboxOpen(player, npc), from xi.assault.onLockboxTrigger (the lockbox's ON_TRIGGER listener):
        // the appraisal reward, else nothing
        public virtual void OnLockboxOpen(IInstanceContext q)
        {
            if (Data.AppraisalReward == null)
            {
                return;
            }

            AssaultFramework.AssaultChestTrigger(q, Data.AppraisalReward,
                Data.BonusLoot ?? Array.Empty<BattlefieldLootGroup>());
        }

        // content:onAssaultFail(instance): xi.assault.onInstanceFailure(instance)
        public virtual void OnAssaultFail(IInstanceContext q) => AssaultFramework.OnInstanceFailure(q);

        // the content table's own functions, which other scripts call through xi.assault.contents[assaultID]
        // (Imperial Agent Rescue's onHatchTrigger, from the hatches' scripts, and findGate, from the Warders'): the
        // bridge puts a closure at each name listed, which runs the override below
        public virtual IReadOnlyList<string> ContentFunctions => Array.Empty<string>();

        // content.onHatchTrigger(player, npc): q.Player and q.Npc
        public virtual void OnHatchTrigger(IInstanceContext q) =>
            throw new NotSupportedException($"{Key} has no onHatchTrigger");

        // content.findGate(mob): the gate, null for nil
        public virtual IBattlefieldMob FindGate(IInstanceContext q, IBattlefieldMob mob) =>
            throw new NotSupportedException($"{Key} has no findGate");

        // the assault's deferred bodies (IAssaultEngine.Timer): one C# function runs them all, made once per binding
        public virtual IReadOnlyList<AssaultTimer> Timers => Array.Empty<AssaultTimer>();
    }
}
