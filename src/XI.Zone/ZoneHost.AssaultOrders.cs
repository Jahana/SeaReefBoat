using System;
using System.Collections.Generic;
using XI.Quests.Authoring;
using XI.Script;

namespace XI.Zone
{
    // The host's facets for the C# Lua global ports' bodies (ILuaGlobalCall.Facet; quest rework C5 O1): the assault
    // tables (IAssaultTables) over the call's live Lua, for the assault port (XI.QuestContent.Assaults.
    // AssaultOrdersPort: scripts/globals/assault/npc_handler.lua's five globals)
    public sealed partial class ZoneHost
    {
        // the facet of the type over the call's Lua state (the player at 1), null for a type the host has none of
        private object LuaGlobalFacet(Type type, LuaState l) =>
            type == typeof(IAssaultTables) ? new LiveAssaultTables(l, 1) :
            type == typeof(XI.QuestContent.Campaign.IAlliedCampaignParams) ? new LiveAlliedCampaignParams(Campaign) :
            type == typeof(XI.QuestContent.Campaign.ICampaignOpsHost) ? new LiveCampaignOps(this, Pc(l, "campaignOps")) :
            null;

        // quest rework C5 CO4: the Allied Campaign port's tunables, from this map's CampaignSettings (the C# defaults and
        // any settings override). A value, not over the Lua, so it stays valid for the body's lifetime
        private sealed class LiveAlliedCampaignParams : XI.QuestContent.Campaign.IAlliedCampaignParams
        {
            public LiveAlliedCampaignParams(CampaignSettings s) { Params = s.AlliedParams(); }
            public XI.QuestContent.Campaign.CampaignAlliedParams Params { get; }
        }

        // quest rework C5 A1: the assault tables over an instance hook's Lua state, the player (for HasOrders) at the
        // slot given (0: none)
        internal static IAssaultTables AssaultTablesAt(LuaState l, int player) => new LiveAssaultTables(l, player);

        // the assault tables over the live Lua (they stay Lua, ruling D5); every read leaves the stack as it found it
        private sealed class LiveAssaultTables : IAssaultTables
        {
            private readonly LuaState lua_;
            private readonly int player_;

            internal LiveAssaultTables(LuaState lua, int player)
            {
                lua_ = lua;
                player_ = player;
            }

            // xi.assault.shops[area][item]
            public AssaultShopChoice? ShopChoice(int area, int item) => Read(() =>
            {
                lua_.GetPath("xi.assault.shops");
                Index(area, "shops");
                Index(item, "shop");
                if (lua_.IsNil(-1)) return (AssaultShopChoice?)null;
                if (!lua_.IsTable(-1))
                    throw new InvalidOperationException("attempt to index a non-table value (choice)");
                int t = lua_.Top;
                return new AssaultShopChoice(Field(t, "itemid"), Field(t, "price"));
            });

            // xi.assault.missionToArea[missionId]
            public int? MissionToArea(int missionId) => Read(() =>
            {
                lua_.GetPath("xi.assault.missionToArea");
                Index(missionId, "missionToArea");
                return lua_.IsNil(-1) ? (int?)null : (int)lua_.ToIntegral(-1);
            });

            // xi.assault.areaData[area].orders / .map
            public int AreaOrders(int area) => AreaField(area, "orders");
            public int AreaMap(int area) => AreaField(area, "map");

            // xi.assault.areaData[area].firefly, nil (null) when the area or the field is
            public int? AreaFirefly(int area) => Read(() =>
            {
                lua_.GetPath("xi.assault.areaData");
                Index(area, "areaData");
                if (!lua_.IsTable(-1)) return (int?)null;
                lua_.GetField(-1, "firefly");
                return lua_.IsNumber(-1) ? (int)lua_.ToIntegral(-1) : (int?)null;
            });

            private int AreaField(int area, string name) => Read(() =>
            {
                lua_.GetPath("xi.assault.areaData");
                Index(area, "areaData");
                if (!lua_.IsTable(-1)) throw new InvalidOperationException("attempt to index a nil value (areaData)");
                return Field(lua_.Top, name);
            });

            // xi.assault.assaultOrders, ipairs order
            public IReadOnlyList<int> AssaultOrders => Read(() =>
            {
                var list = new List<int>();
                lua_.GetPath("xi.assault.assaultOrders");
                if (!lua_.IsTable(-1))
                    throw new InvalidOperationException("bad argument #1 to 'ipairs' (table expected)");
                int t = lua_.Top;
                for (int i = 1; ; i++)
                {
                    lua_.RawGetI(t, i);
                    if (lua_.IsNil(-1)) break;
                    list.Add((int)lua_.ToIntegral(-1));
                    lua_.Pop(1);
                }
                return (IReadOnlyList<int>)list;
            });

            // xi.assault.hasOrders(player)
            public bool HasOrders() => Read(() =>
            {
                lua_.GetPath("xi.assault.hasOrders");
                lua_.PushValue(player_);
                lua_.Call(1, 1);
                return lua_.ToBoolean(-1);
            });

            // the value on top indexed by key (replacing it); a nil or non-table value raises as the Lua's index does
            private void Index(int key, string what)
            {
                if (!lua_.IsTable(-1)) throw new InvalidOperationException($"attempt to index a nil value ({what})");
                lua_.Push((double)key);
                lua_.GetTable(-2);
                lua_.Remove(-2);
            }

            // table.name of the table at t, as a number; a nil or non-number raises, as the Lua's use of it would
            // (canEquipItem(nil), points >= nil)
            private int Field(int t, string name)
            {
                lua_.GetField(t, name);
                if (!lua_.IsNumber(-1)) throw new InvalidOperationException($"a number expected for {name}");
                int v = (int)lua_.ToIntegral(-1);
                lua_.Pop(1);
                return v;
            }

            private T Read<T>(Func<T> body)
            {
                int top = lua_.Top;
                try
                {
                    return body();
                }
                finally
                {
                    lua_.SetTop(top);
                }
            }
        }
    }
}
