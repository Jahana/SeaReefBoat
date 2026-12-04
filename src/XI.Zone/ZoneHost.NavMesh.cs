using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using DotRecast.Detour;

namespace XI.Zone
{
    // zone.yaml's navmesh block (ZoneNavMeshData, convertNavMesh): the bake's per-zone overrides, the triangles to drop
    // (skip_planes, skip_spheres) and the knobs it sets (off_mesh_links, off_mesh_max_drop, off_mesh_reach,
    // walkable_slope_angle, agent_max_climb; absent: the caller's value)
    public sealed class ZoneNavMeshData
    {
        public List<float> SkipPlanes = new List<float>();
        public List<NavMeshSkipSphere> SkipSpheres = new List<NavMeshSkipSphere>();
        public bool? OffMeshLinks;
        public float? OffMeshMaxDrop, OffMeshReach, WalkableSlopeAngle, AgentMaxClimb;

        private static float F(object o) => float.Parse((string)o, CultureInfo.InvariantCulture);

        private static float? OptF(Dictionary<string, object> m, string key) => m.Str(key) is string s ? F(s) : null;

        public static ZoneNavMeshData Parse(Dictionary<string, object> m)
        {
            var data = new ZoneNavMeshData
            {
                OffMeshLinks = m.Str("off_mesh_links") is string links ? links == "true" : null,
                OffMeshMaxDrop = OptF(m, "off_mesh_max_drop"),
                OffMeshReach = OptF(m, "off_mesh_reach"),
                WalkableSlopeAngle = OptF(m, "walkable_slope_angle"),
                AgentMaxClimb = OptF(m, "agent_max_climb"),
            };
            foreach (var plane in m.List("skip_planes")) data.SkipPlanes.Add(F(plane));
            foreach (var item in m.List("skip_spheres"))
            {
                var sphere = (Dictionary<string, object>)item;
                var center = sphere.List("center");
                if (center.Count != 3) throw new FormatException("a navmesh skip sphere's center needs three values");
                data.SkipSpheres.Add(new NavMeshSkipSphere { X = F(center[0]), Y = F(center[1]), Z = F(center[2]), Radius = F(sphere.Str("radius")) });
            }
            return data;
        }
    }

    // CZone::LoadNavMesh / RebuildNavMesh / navMesh(): a zone's navmesh, navmeshes/<zone_settings name>.nav, loaded the
    // first time something asks for it, with LoadRoamRegions' warning for a region that does not sit on it. A zone
    // without a file (or every zone, with RebuildNavMeshes: --rebuild-navmeshes) has one baked from its collision mesh
    // (NavMeshBuilder) and saved to that file; a zone with no collision mesh has none, and its paths are straight lines
    // (PathFind.cs). NavMeshDir null turns navmeshes off altogether. The C++ bakes at zone load; here the first ask is
    // the load. A rebuild (CLuaZone::reloadNavmesh / rebuildNavmesh, the GM !reloadnavmesh / !rebuildnavmesh) bakes on
    // a worker and the zone takes the new mesh at the start of a later tick (the C++'s postToMainThread).
    public sealed partial class ZoneHost
    {
        public string NavMeshDir;

        // MapConfig::rebuildNavmeshes (--rebuild-navmeshes): bake every navmesh, never loading a file
        public bool RebuildNavMeshes;

        private readonly List<(ushort Zone, string File, Task<DtNavMesh> Bake)> navMeshRebuilds_ = new List<(ushort, string, Task<DtNavMesh>)>();

        public DetourNavMesh NavMeshOf(ushort zone)
        {
            if (NavMeshDir == null) return null;
            var info = ZoneInfoOf(zone);
            if (info.NavMeshLoaded) return info.NavMesh;
            info.NavMeshLoaded = true;
            string file = NavMeshFile(info);
            info.NavMesh = RebuildNavMeshes ? null : DetourNavMesh.Load(file, zone, log_);
            if (info.NavMesh == null) info.NavMesh = BakeNavMesh(info, new NavMeshConfig(), file);
            if (info.NavMesh != null)
                foreach (var region in info.Regions.Values)
                    if (!region.HasWalkableSurface(info.NavMesh, new System.Random(zone)))
                        log_($"LoadRoamRegions: {region.Name} does not sit on the navmesh of zone {zone}");
            return info.NavMesh;
        }

        private string NavMeshFile(ZoneInfo info) => Path.Combine(NavMeshDir, info.Name + ".nav");

        // LoadNavMesh's bake: the zone's overrides, the build, installNavMesh, save
        private DetourNavMesh BakeNavMesh(ZoneInfo info, NavMeshConfig config, string file)
        {
            var xiMesh = XiMeshOf(info.Id);
            if (xiMesh == null) return null;
            ApplyNavMeshOverrides(info, config);
            DotRecast.Detour.DtNavMesh built;
            try
            {
                built = new NavMeshBuilder(xiMesh).Build(info.Name, info.Id, config, log_);
            }
            catch (Exception ex)
            {
                // CZone::LoadNavMesh: a bake that fails leaves the zone without a navmesh (straight-line paths)
                log_($"CZone::LoadNavMesh: Build failed for zone ({info.Name}): {ex.GetBaseException().Message}");
                return null;
            }
            var navMesh = DetourNavMesh.Install(built, info.Id, log_);
            navMesh?.Save(file);
            return navMesh;
        }

        // CZone::RebuildNavMesh: the overrides applied now, the bake on a worker, the mesh taken by the zone (and saved)
        // once it is done (InstallRebuiltNavMeshes)
        public void RebuildNavMesh(ushort zone, NavMeshConfig configIn)
        {
            if (NavMeshDir == null) return;
            var info = ZoneInfoOf(zone);
            var xiMesh = XiMeshOf(zone);
            var config = configIn.Clone();
            ApplyNavMeshOverrides(info, config);
            string name = info.Name;
            var bake = Task.Run(() => xiMesh == null ? null : new NavMeshBuilder(xiMesh).Build(name, zone, config, log_));
            lock (navMeshRebuilds_) navMeshRebuilds_.Add((zone, NavMeshFile(info), bake));
        }

        // the finished rebuilds, each installed, saved and made the zone's navmesh
        private void InstallRebuiltNavMeshes()
        {
            if (navMeshRebuilds_.Count == 0) return;
            lock (navMeshRebuilds_)
            {
                for (int i = 0; i < navMeshRebuilds_.Count; i++)
                {
                    var (zone, file, bake) = navMeshRebuilds_[i];
                    if (!bake.IsCompleted) continue;
                    navMeshRebuilds_.RemoveAt(i--);
                    if (bake.IsFaulted)
                    {
                        log_($"CZone::RebuildNavMesh: Build failed for zone ({zone}): {bake.Exception?.GetBaseException().Message}");
                        continue;
                    }
                    var navMesh = DetourNavMesh.Install(bake.Result, zone, log_);
                    if (navMesh == null) continue;
                    navMesh.Save(file);
                    var info = ZoneInfoOf(zone);
                    info.NavMesh = navMesh;
                    info.NavMeshLoaded = true;
                }
            }
        }

        // whether a rebuild is still baking, for the verify suites
        public bool NavMeshRebuildPending
        {
            get
            {
                lock (navMeshRebuilds_) return navMeshRebuilds_.Count > 0;
            }
        }

        // CZone::applyNavMeshOverrides: the zone's lists join whatever the caller asked for, and the knobs it sets
        // replace the caller's. The seeds come from the data files (the C++ bakes before the zone's mobs, NPCs and
        // regions exist): each spawn placed at a point (a patrol: its route instead, its position is a placeholder),
        // each NPC, each zone line's origin, each region's outer corners.
        private void ApplyNavMeshOverrides(ZoneInfo info, NavMeshConfig config)
        {
            var data = info.NavMeshData ?? new ZoneNavMeshData();
            config.YSkipPlanes.AddRange(data.SkipPlanes);
            config.SkipSpheres.AddRange(data.SkipSpheres);
            config.GenerateOffMeshLinks = data.OffMeshLinks ?? config.GenerateOffMeshLinks;
            config.OffMeshMaxDrop = data.OffMeshMaxDrop ?? config.OffMeshMaxDrop;
            config.OffMeshHorizReach = data.OffMeshReach ?? config.OffMeshHorizReach;
            config.WalkableSlopeAngle = data.WalkableSlopeAngle ?? config.WalkableSlopeAngle;
            config.AgentMaxClimb = data.AgentMaxClimb ?? config.AgentMaxClimb;

            var dir = Path.Combine(dataDir_, "zones", ZoneInfo.FolderName(info.Name));
            var mobsPath = Path.Combine(dir, "mobs.yaml");
            if (File.Exists(mobsPath))
            {
                foreach (var spawn in MobsFile.Load(mobsPath, enums_).Spawns)
                {
                    if (!spawn.Placed || spawn.Regions.Count != 0) continue;
                    if (spawn.Route.Count == 0) config.Seeds.Add((spawn.X, spawn.Y, spawn.Z));
                    config.Seeds.AddRange(spawn.Route);
                }
            }

            // npcs.yaml as the dataset reads it: every npc, its `at` (the origin without one)
            var npcsPath = Path.Combine(dir, "npcs.yaml");
            if (File.Exists(npcsPath) && MiniYaml.Load(npcsPath).MapOrNull("npcs") is { } npcs)
            {
                foreach (var (_, value) in npcs)
                {
                    if (value is not Dictionary<string, object> npc) continue;
                    var at = npc.List("at");
                    config.Seeds.Add(at.Count >= 3
                        ? (float.Parse((string)at[0], CultureInfo.InvariantCulture), float.Parse((string)at[1], CultureInfo.InvariantCulture),
                           float.Parse((string)at[2], CultureInfo.InvariantCulture))
                        : (0.0f, 0.0f, 0.0f));
                }
            }

            foreach (var line in info.ZoneLines.Values) config.Seeds.Add((line.OriginX, line.OriginY, line.OriginZ));

            var regionsPath = Path.Combine(dir, "regions.yaml");
            if (File.Exists(regionsPath))
                foreach (var region in RoamRegion.Load(regionsPath).Values) config.Seeds.AddRange(region.OuterRing);
        }
    }
}
