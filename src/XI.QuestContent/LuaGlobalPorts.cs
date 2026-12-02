// The framework files whose Lua globals run on C# (quest rework C5 K1; XI.Quests.Authoring.LuaGlobalPort). The bridge
// (ZoneHost.LuaGlobalPorts.cs) installs each at the engine's start and the golden harness counts each port's flows
// under its coverage key. A new port adds one line here.
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent
{
    public static class LuaGlobalPorts
    {
        public static IReadOnlyList<LuaGlobalPort> All { get; } = new LuaGlobalPort[]
        {
            new Campaign.AlliedSigil(),
            new Campaign.CampaignOpsPort(),
            new Campaign.CampaignOpsInstancedPort(),
            new Assaults.AssaultOrdersPort(),
        };
    }
}
