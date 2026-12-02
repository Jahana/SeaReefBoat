// Assault: Seagull Grounded (Periqia, instance 5601), a line-for-line port of scripts/assaults/Periqia/seagull_grounded.lua
// (quest rework C5 A1). Objective: escort the prisoner Excaliace to the holding area in F-11. The hooks are
// InstanceAssault's (AssaultScript) but onInstanceCreated: InstanceAssault's (the rune, the lockbox, the two mob groups
// spawned), then the four route branches rolled into instance local vars and, if Excaliace is up, the 400 ms escort
// tick armed on him.
//
// The escort is a six-state machine (escortState) run every 400 ms by a self-rearming mob timer (EscortTick), the same
// 400 ms the Lua uses because the instance tick (1 s) is too coarse. Each tick reads the system time and the nearest
// char, runs the state's handler, and (when the handler asks to path) walks Excaliace along a route generated from the
// branch rolls. The route's first 31 waypoints are branch-independent; the branches only steer the full traverse to the
// F-11 rune, which the harness cannot drive (see A1-finish-report.md: no escort traverse, GetSystemTime is a sub-day
// constant, no follow/warp verb), so the waived paths are pinned by fake checks in tests/XI.Verify.Quests instead.
using System;
using System.Collections.Generic;
using XI.Quests.Authoring;

namespace XI.QuestContent.Assaults.Periqia
{
    public sealed class SeagullGrounded : AssaultScript
    {
        // xi.assault.mission.SEAGULL_GROUNDED, xi.assault.instance.SEAGULL_GROUNDED, xi.assault.assaultArea.PERIQIA
        // (scripts/enum/assault.lua)
        public const int AssaultId = 31;
        public const int Instance = 5601;
        public const int Area = 3;

        private const int ZoneId = Zone.Periqia;

        public SeagullGrounded() : base(Content)
        {
        }

        public static readonly AssaultData Content = new AssaultData
        {
            ZoneId = ZoneId,
            ZoneFolder = "Periqia",
            InstanceName = "seagull_grounded",
            AssaultId = AssaultId,
            InstanceId = Instance,
            AssaultArea = Area,
            RequiredOrders = KeyItem.PeriqiaAssaultOrders,

            RuneOfReleasePos = (-495.000, -9.695, -75.000, 0),
            AncientBoxPos = (-495.000, -9.900, -72.000, 0),
            ReleasePos = (5, 11), // "Unlocking Rune of Release (F-11)"

            SuggestedLevel = 70,
            BasePoints = 1100,
            RequiredProgress = 1,

            Entrance = new AssaultEntrance(Instance, new[] { 143, 31, -4, 0, 70, 0, 1 }, (143, 4), (147, 0)),

            Mobs = new[]
            {
                new AssaultGroup(Mob.Periqia.EXCALIACE, 15),
                new AssaultGroup(Mob.Periqia.DEBAUCHER, 1),
            },

            AppraisalReward = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.UnappraisedGloves, 4500 },
                    { Item.UnappraisedBox, 3000 },
                    { Item.UnappraisedSword, 1300 },
                    { Item.UnappraisedPolearm, 1200 },
                },
            },

            BonusLoot = new[]
            {
                new BattlefieldLootGroup
                {
                    { Item.HiPotionP3, 10000 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiPotionTank, 3300 },
                    { Item.None, 6700 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiReraiser, 1700 },
                    { Item.None, 8300 },
                },

                new BattlefieldLootGroup
                {
                    { Item.HiEtherTank, 1200 },
                    { Item.None, 8800 },
                },
            },
        };

        // ---- instance creation ---------------------------------------------------------------------------------------

        public override void OnInstanceCreated(IInstanceContext q)
        {
            // InstanceAssault.onInstanceCreated(self, instance): the rune and the lockbox placed, the mob groups spawned,
            // the lockbox's listener.
            base.OnInstanceCreated(q);

            var instance = q.Instance;

            // Route branches rolled on creation and kept as instance vars. The Lua's `for branch in pairs(section
            // .sideRooms)` is order-undefined; the fixed order here is golden-equivalent: the three draws take the same
            // three RNG values whatever the order (the recorded math.randomInt lines name no branch), and the branch
            // values only steer the waived traverse (route[1..31] is branch-independent). The order and the roll are
            // pinned by C5A1 fake checks. One extra draw follows for the lower fork.
            foreach (string branch in SideRoomNames)
            {
                instance.SetLocalVar("[Seagull]" + branch, q.Engine.RandomInt(0, 1));
            }

            instance.SetLocalVar("[Seagull]lowerFork", q.Engine.RandomInt(0, 1));

            var excaliace = q.Engine.MobById(AssaultFramework.MobId(q, ZoneId, Mob.Periqia.EXCALIACE), instance);
            if (excaliace != null && excaliace.IsSpawned)
            {
                excaliace.Timer(400, EscortTick, instance);
            }
        }

        // ---- deferred callbacks --------------------------------------------------------------------------------------

        // The 400 ms escort tick (scheduleEscortUpdate): it rearms itself unless Excaliace is gone or the run is over.
        private static readonly InstanceCallback EscortTick = new InstanceCallback("escortTick", (q, a) =>
        {
            var excaliace = a.Entity;
            var instance = a.CapturedInstance(0);

            if (!excaliace.IsSpawned || instance.Failed || instance.Completed ||
                excaliace.LocalVar("state") == (uint)EscortState.Done)
            {
                return;
            }

            UpdateEscort(q, excaliace, instance);
            excaliace.Timer(400, EscortTick, instance);
        });

        // mob:timer(2000, ...) at the victory point: Excaliace's second line.
        private static readonly InstanceCallback AnnounceArrival = new InstanceCallback("announceArrival", (q, a) =>
        {
            var excaliace = a.Entity;
            excaliace.ShowText(excaliace, Off(q, 2)); // Hey... It was a short trip, but nothing is ever dull around you, huh?
        });

        // mob:timer(7000, ...) at the victory point: progress 1 spawns the chest and the rune of release.
        private static readonly InstanceCallback SetProgressDone = new InstanceCallback("setProgressDone", (q, a) =>
        {
            a.CapturedInstance(0).SetProgress(1);
        });

        private static readonly IReadOnlyList<InstanceCallback> AllCallbacks =
            new List<InstanceCallback> { EscortTick, AnnounceArrival, SetProgressDone }.AsReadOnly();

        public override IReadOnlyList<InstanceCallback> Callbacks => AllCallbacks;

        // ---- escort tick ---------------------------------------------------------------------------------------------

        private static void UpdateEscort(IInstanceContext q, IBattlefieldMob excaliace, IInstanceRun instance)
        {
            uint pathingState = excaliace.LocalVar("state");
            if (pathingState == (uint)EscortState.Done)
            {
                return;
            }

            uint currentTime = q.Engine.GetSystemTime();
            double playerDistance = double.PositiveInfinity;

            foreach (var player in instance.Chars())
            {
                playerDistance = Math.Min(playerDistance, excaliace.CheckDistance(player));
            }

            if (playerDistance < 10)
            {
                excaliace.SetLocalVar("escortSeen", currentTime);
            }

            int? pathing = pathingState switch
            {
                (uint)EscortState.Waiting => HandleWaiting(q, excaliace, playerDistance),
                (uint)EscortState.Starting => HandleStarting(excaliace),
                (uint)EscortState.Advancing => HandleAdvancing(q, excaliace, instance, currentTime, playerDistance),
                (uint)EscortState.Fleeing => HandleFleeing(q, excaliace, currentTime, playerDistance),
                (uint)EscortState.Resting => HandleResting(q, excaliace, currentTime, playerDistance),
                _ => null,
            };

            if (pathing is not int pathingResult)
            {
                return;
            }

            var route = GenerateRoute(instance);
            uint waypoint = excaliace.LocalVar("waypoint");
            var point = At(route, waypoint);

            if (point == null || currentTime < excaliace.LocalVar("waitTime"))
            {
                return;
            }

            if (!excaliace.AtPoint(point.X, point.Y, point.Z))
            {
                excaliace.PathThrough(new[] { point.X, point.Y, point.Z }, 0);
                return;
            }

            if (pathingResult == (int)EscortState.Advancing)
            {
                if (point.Pause && waypoint > excaliace.LocalVar("pausedThrough"))
                {
                    excaliace.SetLocalVar("pausedThrough", waypoint);
                    excaliace.SetLocalVar("waitTime", currentTime + 17u);
                    return;
                }

                // The goal is the last waypoint on the route, the escape point the first.
                if (waypoint == (uint)route.Count)
                {
                    excaliace.SetLocalVar("state", (uint)EscortState.Done);
                    excaliace.ShowText(excaliace, Off(q, 1)); // Yeah, I got it. Stay here and keep quiet.
                    excaliace.Timer(2000, AnnounceArrival);
                    excaliace.Timer(7000, SetProgressDone, instance);
                    return;
                }

                if (point.Detour != 0 && excaliace.LocalVar("pausedThrough") > waypoint)
                {
                    waypoint = (uint)point.Detour;
                }

                waypoint += 1;
            }
            else
            {
                if (waypoint == 1)
                {
                    excaliace.ShowText(excaliace, Off(q, 3)); // Heh. The Immortals really must be having troubles...
                    excaliace.SetLocalVar("state", (uint)EscortState.Done);
                    instance.Fail();
                    return;
                }

                waypoint = (uint)((point.Rejoin != 0 ? point.Rejoin : (int)waypoint) - 1);
            }

            excaliace.SetLocalVar("waypoint", waypoint);

            var nextPoint = At(route, waypoint);
            if (nextPoint != null)
            {
                excaliace.PathThrough(new[] { nextPoint.X, nextPoint.Y, nextPoint.Z }, 0);
            }
        }

        // ---- state handlers (each returns the pathing state, or null for "nothing more this tick") -------------------

        private static int? HandleWaiting(IInstanceContext q, IBattlefieldMob excaliace, double playerDistance)
        {
            if (playerDistance < 10)
            {
                excaliace.ShowText(excaliace, Off(q, 0)); // Such a lot of trouble for one little corsair...
                excaliace.SetLocalVar("state", (uint)EscortState.Starting);
            }

            return null;
        }

        private static int? HandleStarting(IBattlefieldMob excaliace)
        {
            uint step = excaliace.LocalVar("approachStep") + 1;
            var point = At(StartPoints, step);

            if (point != null)
            {
                if (!excaliace.AtPoint(point.X, point.Y, point.Z))
                {
                    excaliace.PathThrough(new[] { point.X, point.Y, point.Z }, 0);
                    return null;
                }

                excaliace.SetLocalVar("approachStep", step);

                var next = At(StartPoints, step + 1);
                if (next != null)
                {
                    excaliace.PathThrough(new[] { next.X, next.Y, next.Z }, 0);
                    return null;
                }
            }

            // Point 19 is where the Assault begins; the points before it are the escape route.
            excaliace.SetLocalVar("waypoint", 19);
            excaliace.SetLocalVar("state", (uint)EscortState.Advancing);
            return null;
        }

        private static int? HandleAdvancing(IInstanceContext q, IBattlefieldMob excaliace, IInstanceRun instance,
                                            uint currentTime, double playerDistance)
        {
            Flee? flee = null;

            // Excaliace flees when an enemy is near; the higher its level, the faster he runs.
            foreach (var enemy in instance.Mobs())
            {
                if (enemy.Id != excaliace.Id && enemy.IsAlive && excaliace.CheckDistance(enemy) < 12)
                {
                    int levelDifference = enemy.MainLevel - excaliace.MainLevel;

                    foreach (var tier in FleeTiers)
                    {
                        if (levelDifference <= tier.MaxLevelDifference)
                        {
                            flee = new Flee(Off(q, tier.TextOffset), tier.Speed, 15);
                            break;
                        }
                    }

                    break;
                }
            }

            // If Excaliace hasn't been escorted for 10 seconds, he flees.
            if (flee == null && currentTime - excaliace.LocalVar("escortSeen") >= 10)
            {
                flee = new Flee(Off(q, 14), 80, 10); // Now's my chance!
            }

            if (flee is { } f)
            {
                uint waypoint = excaliace.LocalVar("waypoint");
                var fleePoint = At(GenerateRoute(instance), waypoint);

                uint next = (uint)(fleePoint.EscapeVia != 0 ? fleePoint.EscapeVia :
                                   fleePoint.Rejoin != 0 ? fleePoint.Rejoin :
                                   Math.Max((int)waypoint - 1, 1));
                excaliace.SetLocalVar("waypoint", next);
                StartFleeing(q, excaliace, currentTime, f);

                return (int)EscortState.Fleeing;
            }

            if (playerDistance < 2)
            {
                excaliace.ClearPath();
                excaliace.SetLocalVar("waitTime", Math.Max(excaliace.LocalVar("waitTime"), currentTime + 3u));

                if (currentTime >= excaliace.LocalVar("complainTime"))
                {
                    excaliace.ShowText(excaliace, Off(q, 15)); // Okay, okay, you got me! ... step back a bit...please.
                    excaliace.SetLocalVar("complainTime", currentTime + 30u);
                }
            }

            return (int)EscortState.Advancing;
        }

        private static int? HandleFleeing(IInstanceContext q, IBattlefieldMob excaliace, uint currentTime,
                                          double playerDistance)
        {
            if (playerDistance < 6 && currentTime >= excaliace.LocalVar("catchableAt"))
            {
                StopFleeing(q, excaliace, currentTime);
                return null;
            }

            if (currentTime >= excaliace.LocalVar("fleeTime"))
            {
                excaliace.ShowText(excaliace, Off(q, 16)); // <Pant>...<wheeze>...
                excaliace.ClearPath();
                excaliace.SetLocalVar("state", (uint)EscortState.Resting);
                excaliace.SetLocalVar("waitTime", currentTime + 30u);
                return null;
            }

            return (int)EscortState.Fleeing;
        }

        private static int? HandleResting(IInstanceContext q, IBattlefieldMob excaliace, uint currentTime,
                                          double playerDistance)
        {
            if (playerDistance < 6)
            {
                uint reachedAt = excaliace.LocalVar("reachedAt");

                if (reachedAt == 0)
                {
                    excaliace.SetLocalVar("reachedAt", currentTime);
                }
                else if (currentTime >= reachedAt + 2u)
                {
                    StopFleeing(q, excaliace, currentTime);
                }

                return null;
            }

            excaliace.SetLocalVar("reachedAt", 0);

            if (currentTime < excaliace.LocalVar("waitTime"))
            {
                return null;
            }

            StartFleeing(q, excaliace, currentTime, new Flee(null, null, 10));
            return (int)EscortState.Fleeing;
        }

        private static void StartFleeing(IInstanceContext q, IBattlefieldMob excaliace, uint currentTime, Flee flee)
        {
            excaliace.ClearPath();

            if (flee.Text is int text)
            {
                excaliace.ShowText(excaliace, text);
            }

            if (flee.Speed is int speed)
            {
                excaliace.SetBaseSpeed(speed);
            }

            excaliace.SetLocalVar("catchableAt", currentTime + (uint)flee.CatchTime);
            excaliace.SetLocalVar("state", (uint)EscortState.Fleeing);
            excaliace.SetLocalVar("fleeTime", currentTime + (uint)q.Engine.RandomInt(20, 30));
            excaliace.SetLocalVar("reachedAt", 0);
            excaliace.SetLocalVar("waitTime", 0);
        }

        private static void StopFleeing(IInstanceContext q, IBattlefieldMob excaliace, uint currentTime)
        {
            excaliace.ShowText(excaliace, Off(q, 17)); // Damn...
            excaliace.SetBaseSpeed(40);
            excaliace.ClearPath();
            excaliace.SetLocalVar("state", (uint)EscortState.Advancing);
            excaliace.SetLocalVar("reachedAt", 0);
            excaliace.SetLocalVar("waypoint", excaliace.LocalVar("waypoint") + 1);
            excaliace.SetLocalVar("waitTime", currentTime + 7u);
        }

        // ---- route generation (branch-independent for waypoints 1..31; see header) -----------------------------------

        // Rebuilt each tick (the Lua caches by route key; the cache is a per-run optimisation, dropped here so no mutable
        // field is needed, the route being deterministic in the four branch vars). Public so the C5 A1 fake checks can
        // pin the generated route (the full traverse the harness cannot drive) against the four branch rolls.
        public static List<RoutePoint> GenerateRoute(IInstanceRun instance)
        {
            var route = new List<RoutePoint>();

            void Add(Pt point) => route.Add(point.IsRest
                ? new RoutePoint(point.X, point.Y, point.Z) { Pause = true }
                : new RoutePoint(point.X, point.Y, point.Z));

            bool West(string branch) => instance.LocalVar("[Seagull]" + branch) == 1;

            foreach (var point in InitialPath)
            {
                Add(point);

                int junction = route.Count;       // 1-based index of the point just added
                string branch = point.Branch;     // null unless a branch point
                var rooms = branch != null ? SideRoom(branch) : null;

                if (rooms is { } r)
                {
                    var room = West(branch) ? r.West : r.East;

                    for (int i = 0; i < room.Count; i++)
                    {
                        Add(room[i]);
                    }

                    for (int i = room.Count - 2; i >= 0; i--)
                    {
                        Add(room[i]);
                    }

                    route.Add(new RoutePoint(point.X, point.Y, point.Z) { Rejoin = junction });

                    if (!point.IsRest)
                    {
                        route[junction - 1] = new RoutePoint(point.X, point.Y, point.Z);
                    }

                    int count = route.Count;      // #route: the rejoin marker's index
                    route[junction - 1].Detour = count;

                    // The escape route for points inside the side room: each jumps to the rejoin marker.
                    for (int index = junction + 1; index <= count - 1; index++)
                    {
                        var roomPoint = route[index - 1];
                        route[index - 1] = new RoutePoint(roomPoint.X, roomPoint.Y, roomPoint.Z)
                        {
                            Pause = roomPoint.Pause,
                            EscapeVia = count,
                        };
                    }
                }
                else if (branch == "lowerFork")
                {
                    foreach (var forkPoint in West(branch) ? LowerForkWest : LowerForkEast)
                    {
                        Add(forkPoint);
                    }

                    foreach (var finalPoint in FinalPath)
                    {
                        Add(finalPoint);
                    }
                }
            }

            return route;
        }

        // route[waypoint] (1-based, nil past the end): null when out of range, as the Lua's nil index.
        private static T At<T>(IReadOnlyList<T> list, uint index) where T : class =>
            index >= 1 && index <= (uint)list.Count ? list[(int)index - 1] : null;

        // ---- data ----------------------------------------------------------------------------------------------------

        private enum EscortState
        {
            Waiting = 0,   // waiting for someone to approach to start the escort
            Starting = 1,  // walking the start points onto the route
            Advancing = 2, // advancing towards the victory point
            Fleeing = 3,   // fleeing to the escape point
            Resting = 4,   // catching his breath
            Done = 5,      // at the escape point or victory point; no more pathing
        }

        // The speed Excaliace runs at when fleeing, by the level difference to the monster; also the flavour text offset.
        private readonly record struct Tier(int MaxLevelDifference, int TextOffset, int Speed);

        private static readonly IReadOnlyList<Tier> FleeTiers = new[]
        {
            new Tier(-2, 9, 40),   // Over to you.
            new Tier(0, 10, 52),   // What's this guy up to?
            new Tier(1, 11, 68),   // Uh-oh.
            new Tier(2, 12, 80),   // Wh-what the...!?
            new Tier(4, 13, 120),  // H-help!!!
        };

        // a flee's flavour text (an id, or null for none), its base speed (or null) and its catch time, seconds
        private readonly record struct Flee(int? Text, int? Speed, int CatchTime);

        // EXCALIACE_MESSAGE_OFFSET + n (zones[Periqia].text): the escort's lines are offsets from one base id.
        private static int Off(IInstanceContext q, int n) =>
            AssaultFramework.Text(q, ZoneId, "EXCALIACE_MESSAGE_OFFSET") + n;

        // a route node: a section point (coords only) or a generated marker (a rest pause, a rejoin, a detour, an escape).
        // Public so the C5 A1 fake checks can read the generated route; not a field of the script (the validator forbids
        // mutable script fields, not a data record returned from a method).
        public sealed class RoutePoint
        {
            public RoutePoint(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }

            public readonly double X;
            public readonly double Y;
            public readonly double Z;
            public bool Pause;
            public int Rejoin;    // 0 = none
            public int Detour;    // 0 = none
            public int EscapeVia; // 0 = none
        }

        // a section point: its coordinates, whether it is a rest point (a pause), and the branch it opens (or null).
        private sealed class Pt
        {
            public Pt(double x, double y, double z, bool rest = false, string branch = null)
            {
                X = x;
                Y = y;
                Z = z;
                IsRest = rest;
                Branch = branch;
            }

            public readonly double X;
            public readonly double Y;
            public readonly double Z;
            public readonly bool IsRest;
            public readonly string Branch;
        }

        private static readonly IReadOnlyList<string> SideRoomNames =
            new[] { "sideRoomOne", "sideRoomTwo", "sideRoomThree" };

        private static (IReadOnlyList<Pt> West, IReadOnlyList<Pt> East)? SideRoom(string branch) => branch switch
        {
            "sideRoomOne" => (SideRoomOneWest, SideRoomOneEast),
            "sideRoomTwo" => (SideRoomTwoWest, SideRoomTwoEast),
            "sideRoomThree" => (SideRoomThreeWest, SideRoomThreeEast),
            _ => null, // lowerFork: section.sideRooms has no such room
        };

        private static readonly IReadOnlyList<Pt> StartPoints = new[]
        {
            new Pt(-311.427, -16.171, 380.434),
            new Pt(-306.218, -16.394, 376.906),
            new Pt(-304.320, -16.310, 369.537),
            new Pt(-300.172, -16.159, 363.752),
        };

        private static readonly IReadOnlyList<Pt> InitialPath = new[]
        {
            new Pt(-240.000, -15.620, 420.000),
            new Pt(-244.353, -16.109, 419.121),
            new Pt(-253.095, -15.975, 415.364),
            new Pt(-259.992, -16.011, 411.470),
            new Pt(-265.910, -16.386, 414.958),
            new Pt(-270.617, -16.300, 420.347),
            new Pt(-285.937, -16.172, 421.105),
            new Pt(-287.426, -16.190, 421.537),
            new Pt(-293.400, -16.340, 425.800),
            new Pt(-300.280, -15.964, 426.120),
            new Pt(-303.010, -15.637, 418.183),
            new Pt(-299.148, -16.433, 410.676),
            new Pt(-299.382, -16.025, 397.021),
            new Pt(-302.133, -16.135, 390.716),
            new Pt(-302.073, -16.280, 386.479),
            new Pt(-299.586, -16.090, 380.067),
            new Pt(-296.129, -16.319, 375.366),
            new Pt(-295.874, -16.361, 373.553),
            new Pt(-299.382, -16.140, 362.300),
            new Pt(-298.429, -16.140, 342.763),
            new Pt(-308.588, -16.278, 340.953),
            new Pt(-324.166, -16.174, 340.258),
            new Pt(-325.166, -16.178, 340.376),
            new Pt(-331.779, -16.281, 344.733),
            new Pt(-337.689, -16.161, 347.081),
            new Pt(-338.334, -16.128, 347.046),
            new Pt(-342.448, -15.524, 341.266),
            new Pt(-340.097, -16.395, 333.285),
            new Pt(-339.163, -16.312, 324.616),
            new Pt(-339.031, -16.135, 311.706),
            new Pt(-340.000, -15.752, 300.000, rest: true, branch: "sideRoomOne"), // [31]
            new Pt(-339.125, -16.207, 294.714),
            new Pt(-337.400, -16.250, 262.600, branch: "sideRoomTwo"),              // [33]
            new Pt(-339.490, -16.268, 254.195),
            new Pt(-338.807, -16.115, 247.592),
            new Pt(-338.712, -16.355, 222.700, branch: "sideRoomThree"),            // [36]
            new Pt(-339.215, -16.285, 215.881),
            new Pt(-339.162, -16.237, 198.496),
            new Pt(-342.953, -16.159, 192.803),
            new Pt(-343.300, -16.350, 187.100, branch: "lowerFork"),                // [40]
        };

        private static readonly IReadOnlyList<Pt> SideRoomOneWest = new[]
        {
            new Pt(-356.409, -16.132, 299.665),
            new Pt(-362.488, -16.141, 299.575),
            new Pt(-365.691, -16.035, 300.555),
            new Pt(-385.800, -15.693, 300.198),
            new Pt(-389.831, -15.748, 302.730),
            new Pt(-390.031, -15.481, 301.343, rest: true),
        };

        private static readonly IReadOnlyList<Pt> SideRoomOneEast = new[]
        {
            new Pt(-332.645, -16.147, 300.703),
            new Pt(-323.262, -16.104, 299.115),
            new Pt(-317.463, -16.183, 299.061),
            new Pt(-293.495, -15.723, 300.787),
            new Pt(-290.000, -15.245, 300.000, rest: true),
        };

        private static readonly IReadOnlyList<Pt> SideRoomTwoWest = new[]
        {
            new Pt(-345.325, -16.193, 260.865),
            new Pt(-365.063, -16.090, 260.988),
            new Pt(-379.556, -15.808, 259.648),
            new Pt(-385.077, -15.818, 260.303),
            new Pt(-390.000, -15.261, 260.000, rest: true),
        };

        private static readonly IReadOnlyList<Pt> SideRoomTwoEast = new[]
        {
            new Pt(-330.251, -16.139, 260.601),
            new Pt(-311.042, -16.018, 259.619),
            new Pt(-302.363, -15.754, 264.075),
            new Pt(-296.234, -15.803, 261.627),
            new Pt(-290.201, -15.773, 261.328),
            new Pt(-289.513, -15.672, 261.050),
            new Pt(-289.923, -15.312, 260.165, rest: true),
        };

        private static readonly IReadOnlyList<Pt> SideRoomThreeWest = new[]
        {
            new Pt(-346.153, -16.236, 220.347),
            new Pt(-356.428, -16.148, 220.026),
            new Pt(-365.906, -16.005, 220.785),
            new Pt(-386.462, -15.793, 219.010),
            new Pt(-390.000, -15.245, 220.000, rest: true),
        };

        private static readonly IReadOnlyList<Pt> SideRoomThreeEast = new[]
        {
            new Pt(-330.255, -16.139, 220.015),
            new Pt(-317.352, -16.151, 220.591),
            new Pt(-310.799, -16.019, 219.858),
            new Pt(-303.162, -15.843, 219.930),
            new Pt(-291.294, -15.817, 220.836),
            new Pt(-290.696, -15.809, 220.681),
            new Pt(-289.903, -15.365, 219.450, rest: true),
        };

        private static readonly IReadOnlyList<Pt> LowerForkWest = new[]
        {
            new Pt(-349.380, -16.187, 185.222),
            new Pt(-355.752, -16.137, 181.029),
            new Pt(-374.879, -16.187, 178.631),
            new Pt(-377.567, -16.093, 171.737),
            new Pt(-379.308, -16.177, 164.260),
            new Pt(-378.903, -16.287, 151.932),
            new Pt(-384.466, -16.357, 146.695),
            new Pt(-387.182, -16.028, 141.600),
            new Pt(-380.123, -16.109, 125.349),
            new Pt(-379.176, -16.033, 119.887),
            new Pt(-376.252, -16.104, 111.672),
            new Pt(-377.127, -16.459, 106.477),
            new Pt(-379.202, -16.080, 100.783, rest: true), // [13]
            new Pt(-382.994, -16.299, 94.765),
        };

        private static readonly IReadOnlyList<Pt> LowerForkEast = new[]
        {
            new Pt(-334.210, -16.270, 189.140),
            new Pt(-332.380, -16.240, 184.710),
            new Pt(-327.995, -16.120, 183.339),
            new Pt(-322.123, -16.016, 181.003),
            new Pt(-306.962, -16.340, 179.115),
            new Pt(-300.189, -16.111, 174.499),
            new Pt(-299.222, -15.989, 169.554),
            new Pt(-299.522, -16.252, 158.490),
            new Pt(-302.870, -16.210, 152.605),
            new Pt(-302.824, -16.400, 147.329),
            new Pt(-309.356, -16.292, 145.173),
            new Pt(-315.181, -16.151, 141.080),
            new Pt(-324.153, -15.838, 140.443),
            new Pt(-335.726, -15.934, 131.351),
            new Pt(-338.241, -16.079, 123.296),
            new Pt(-338.368, -16.088, 110.702),
            new Pt(-334.235, -16.176, 104.564),
            new Pt(-332.606, -16.200, 103.709),
            new Pt(-311.740, -15.936, 101.007),
            new Pt(-307.578, -15.808, 101.551),
            new Pt(-301.914, -15.782, 97.236),
            new Pt(-300.222, -15.720, 92.478, rest: true), // [22]
            new Pt(-300.000, -15.309, 95.000),
            new Pt(-300.585, -15.539, 95.828),
            new Pt(-306.164, -15.766, 100.870),
            new Pt(-331.173, -16.445, 99.307),
            new Pt(-335.813, -16.195, 100.339),
            new Pt(-359.838, -16.286, 100.703),
            new Pt(-372.999, -16.521, 92.426),
        };

        private static readonly IReadOnlyList<Pt> FinalPath = new[]
        {
            new Pt(-377.160, -16.130, 88.558),
            new Pt(-378.482, -16.139, 84.031),
            new Pt(-379.401, -16.241, 74.315),
            new Pt(-375.370, -15.467, 61.008),
            new Pt(-375.713, -15.573, 56.332),
            new Pt(-377.823, -15.960, 53.003),
            new Pt(-382.155, -16.086, 53.221),
            new Pt(-390.062, -16.052, 58.919),
            new Pt(-405.316, -16.109, 60.108),
            new Pt(-411.645, -16.349, 64.864),
            new Pt(-418.268, -16.196, 67.472),
            new Pt(-422.123, -15.540, 61.139),
            new Pt(-419.891, -16.369, 53.640),
            new Pt(-419.214, -16.145, 34.359),
            new Pt(-421.697, -16.678, 28.603),
            new Pt(-422.582, -16.429, 23.933),
            new Pt(-428.293, -16.132, 18.866),
            new Pt(-428.999, -16.136, 12.626),
            new Pt(-428.412, -16.161, 7.661),
            new Pt(-420.830, -16.096, 6.212),
            new Pt(-420.433, -16.096, 5.663),
            new Pt(-419.332, -16.118, 1.032),
            new Pt(-419.083, -16.131, -5.882),
            new Pt(-416.431, -16.220, -14.212),
            new Pt(-415.198, -15.613, -20.422),
            new Pt(-415.620, -15.638, -21.303),
            new Pt(-419.786, -16.058, -27.061),
            new Pt(-434.263, -16.202, -20.546),
            new Pt(-442.929, -16.171, -20.063),
            new Pt(-452.453, -15.150, -27.295),
            new Pt(-458.569, -10.989, -27.494),
            new Pt(-458.776, -8.647, -34.805),
            new Pt(-457.681, -9.599, -51.307),
            new Pt(-459.024, -10.045, -59.911),
            new Pt(-467.172, -10.172, -64.002),
            new Pt(-478.190, -10.118, -62.838),
            new Pt(-485.000, -9.811, -75.000),
        };
    }
}
