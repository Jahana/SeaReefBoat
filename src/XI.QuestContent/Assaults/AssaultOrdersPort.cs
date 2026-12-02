// scripts/globals/assault/npc_handler.lua's five Lua globals as a C# Lua global port (quest rework C5 O1, on the K1
// seam: XI.Quests.Authoring.LuaGlobalPort). The callers (Whitegate's Yahsra, Isdebaaq, Famad, Lageegee, Bhoy Yhupplo
// and Rytaal) do not change. A giver's eventOffset and assaultArea are its call's arguments 3 and 4 (the trigger) or 5
// and 6 (the update and the finish); the bodies read the assault tables live (IAssaultTables, the host's facet:
// assault/data.lua and container.lua stay Lua, ruling D5). Coverage key assault: each function's label, then the
// arms' (AssaultLabels, fn:<the Lua function>:<arm>)
using System;
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults
{
    public sealed class AssaultOrdersPort : LuaGlobalPort
    {
        public const string Key = "assault";
        public const string File = "scripts/globals/assault/npc_handler.lua";

        public override string CoverageKey => Key;
        public override string LuaFile => File;

        // in the Lua file's order
        public override IReadOnlyList<LuaGlobalFunction> Functions { get; } = new[]
        {
            // xi.assault.onMissionGiverTrigger(player, npc, eventOffset, assaultArea)
            new LuaGlobalFunction("xi.assault.onMissionGiverTrigger", LuaGlobalShape.PlayerNpc, c =>
            {
                AssaultOrders.OnMissionGiverTrigger(c.Q, Arg(c, 3, "eventOffset"), Arg(c, 4, "assaultArea"),
                                                    c.Reached);
                return null;
            }),
            // xi.assault.onMissionGiverUpdate(player, csid, option, npc, eventOffset, assaultArea)
            new LuaGlobalFunction("xi.assault.onMissionGiverUpdate", LuaGlobalShape.PlayerCsidOptionNpc, c =>
            {
                AssaultOrders.OnMissionGiverUpdate(c.Q, c.Facet<IAssaultTables>(), Arg(c, 5, "eventOffset"),
                                                   Arg(c, 6, "assaultArea"), c.Reached);
                return null;
            }),
            // xi.assault.onMissionGiverEventFinish(player, csid, option, npc, eventOffset, assaultArea)
            new LuaGlobalFunction("xi.assault.onMissionGiverEventFinish", LuaGlobalShape.PlayerCsidOptionNpc, c =>
            {
                AssaultOrders.OnMissionGiverEventFinish(c.Q, c.Facet<IAssaultTables>(), Arg(c, 5, "eventOffset"),
                                                        Arg(c, 6, "assaultArea"), c.Reached);
                return null;
            }),
            // xi.assault.onRytaalTrigger(player, npc)
            new LuaGlobalFunction("xi.assault.onRytaalTrigger", LuaGlobalShape.PlayerNpc, c =>
            {
                Rytaal.OnRytaalTrigger(c.Q, c.Facet<IAssaultTables>(), c.Reached);
                return null;
            }),
            // xi.assault.onRytaalEventFinish(player, csid, option, npc)
            new LuaGlobalFunction("xi.assault.onRytaalEventFinish", LuaGlobalShape.PlayerCsidOptionNpc, c =>
            {
                Rytaal.OnRytaalEventFinish(c.Q, c.Facet<IAssaultTables>(), c.Reached);
                return null;
            }),
        };

        public override IReadOnlyList<string> ArmLabels { get; } = AssaultLabels.CoverageLabels();

        // a giver's number argument (eventOffset, assaultArea), rounded half away from zero as the old bridge's
        // ToIntArg and the engine's integral getter. Nil throws everywhere; the Lua raises only on the trigger's paths
        // and on the shop's index (in the update and the finish a nil eventOffset returns silently and a nil
        // assaultArea reads nil until shop[item]), so this is stricter than it: every caller passes both, a literal
        // and an enum constant
        internal static int Arg(ILuaGlobalCall c, int position, string name) =>
            c.Number(position) is double d
                ? (int)Math.Round(d, MidpointRounding.AwayFromZero)
                : throw new InvalidOperationException($"attempt to perform arithmetic on a nil value ({name})");
    }
}
