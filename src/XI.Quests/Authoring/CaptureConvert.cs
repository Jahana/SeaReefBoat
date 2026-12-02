// XI.Quests -- quest rework C3 PR2 carry: the one place the fake hook-call facets (BattlefieldFakes,
// InstanceFakes) turn a captured value into an int, so a fake check reads a captured number exactly as the
// live engine does. The live CapturedInt (ZoneHost.BattlefieldScripts.cs) is (int)LuaState.ToIntegral,
// i.e. (int)LlRound(lua_tonumber), which mirrors the C++ static_cast<T>(llround(lua_tonumber)): a fraction
// is rounded HALF AWAY FROM ZERO (2.5 -> 3, -2.5 -> -3, 2.49 -> 2), not half to even and not truncated.
// Convert.ToInt32(double) rounds half to EVEN (2.5 -> 2), which disagreed; no port captures a non-integer
// yet, but this keeps the fake and live halves from drifting the day one does.
using System;
using System.Globalization;

namespace XI.Quests.Authoring
{
    internal static class CaptureConvert
    {
        // The same arithmetic as XI.Script LuaState.LlRound (kept in sync by hand: XI.Quests does not
        // reference XI.Script). A number captured by an arming is the only IConvertible a hook ever
        // captures (a string, list or bool is refused at arming time); anything else reads 0, as live does.
        public static int ToInt(object captured)
        {
            if (captured is IConvertible c)
            {
                double d = c.ToDouble(CultureInfo.InvariantCulture);
                long r = d >= -9.2233720368547758E18 && d < 9.2233720368547758E18
                    ? (long)Math.Round(d, MidpointRounding.AwayFromZero)
                    : long.MinValue;
                return (int)r;
            }
            return 0;
        }
    }
}
