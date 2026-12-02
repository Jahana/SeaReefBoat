using System.Collections.Generic;

// XI.Quests -- the assault data the C# assault globals read (quest rework C5 O1). The tables stay Lua (ruling D5:
// scripts/globals/assault/data.lua, and container.lua's xi.assault.hasOrders until A1), so each member reads the Lua
// at the call, as the replaced Lua indexed it there
namespace XI.Quests.Authoring
{
    // one item of an assault shop (xi.assault.shops[area][item]): its itemid and price
    public readonly record struct AssaultShopChoice(int ItemId, int Price);

    public interface IAssaultTables
    {
        // xi.assault.shops[area][item]: null when the shop has no such entry (the Lua's nil choice). A nil shop raises
        // "attempt to index a nil value", as the Lua's shop[item] does
        AssaultShopChoice? ShopChoice(int area, int item);
        // xi.assault.missionToArea[missionId]: null when nil
        int? MissionToArea(int missionId);
        // xi.assault.areaData[area].orders and .map; a nil area raises as the Lua's index does
        int AreaOrders(int area);
        int AreaMap(int area);
        // (quest rework C5 A1) xi.assault.areaData[area].firefly: null when the area or the field is nil (the Lua's
        // `areaData and areaData.firefly`)
        int? AreaFirefly(int area);
        // xi.assault.assaultOrders, in ipairs order
        IReadOnlyList<int> AssaultOrders { get; }
        // xi.assault.hasOrders(player): the char holds one of the orders key items
        bool HasOrders();
    }

    // the tables over plain fields, for offline checks; HasOrders answers over the given player's key items, as the
    // Lua's loop over xi.assault.assaultOrders does
    public sealed class AssaultTablesFake : IAssaultTables
    {
        public readonly Dictionary<(int Area, int Item), AssaultShopChoice> Shops =
            new Dictionary<(int Area, int Item), AssaultShopChoice>();
        // the areas with a shop table (ShopChoice of another area throws)
        public readonly HashSet<int> ShopAreas = new HashSet<int>();
        public readonly Dictionary<int, int> MissionAreas = new Dictionary<int, int>();
        public readonly Dictionary<int, (int Orders, int Map)> Areas = new Dictionary<int, (int Orders, int Map)>();
        // the areas' fireflies (an area missing here has a nil firefly)
        public readonly Dictionary<int, int> Fireflies = new Dictionary<int, int>();
        public readonly List<int> Orders = new List<int>();
        // the player whose key items HasOrders reads
        public IQuestPlayerView Player { get; set; }

        public AssaultShopChoice? ShopChoice(int area, int item)
        {
            if (!ShopAreas.Contains(area)) throw new System.InvalidOperationException("attempt to index a nil value");
            return Shops.TryGetValue((area, item), out var c) ? c : (AssaultShopChoice?)null;
        }

        public int? MissionToArea(int missionId) => MissionAreas.TryGetValue(missionId, out int a) ? a : (int?)null;

        public int AreaOrders(int area) => Area(area).Orders;
        public int AreaMap(int area) => Area(area).Map;
        public int? AreaFirefly(int area) => Fireflies.TryGetValue(area, out int f) ? f : (int?)null;

        private (int Orders, int Map) Area(int area) =>
            Areas.TryGetValue(area, out var a)
                ? a
                : throw new System.InvalidOperationException("attempt to index a nil value");

        public IReadOnlyList<int> AssaultOrders => Orders;

        public bool HasOrders()
        {
            foreach (int orders in Orders)
                if (Player.HasKeyItem(orders)) return true;
            return false;
        }
    }
}
