using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using DotRecast.Core;
using DotRecast.Core.Numerics;
using DotRecast.Detour;
using DotRecast.Recast;

namespace XI.Zone
{
    // navmesh_config.h's NavMeshSkipSphere: a world-space sphere that carves stray triangles out of the collision data
    public struct NavMeshSkipSphere
    {
        public float X, Y, Z, Radius;
    }

    // navmesh_config.h's NavMeshConfig: the Recast knobs, the triangles to strip from the gather (ySkipPlanes,
    // skipSpheres), the positions something is known to stand on (seeds: a surface buried under other ground is kept
    // when one sits on it) and the auto-generated off-mesh drop links. Copy, then change: the C++ passes it by value.
    public sealed class NavMeshConfig
    {
        public float CellSize = 0.5f;
        public float CellHeight = 0.2f;
        public float WalkableSlopeAngle = 46.0f;
        public float AgentHeight = 2.0f;
        public float AgentRadius = 0.0f;
        public float AgentMaxClimb = 1.0f;
        public float MaxEdgeLen = 0.0f;
        public float MaxSimplificationError = 1.3f;
        public int MinRegionArea = 8;
        public int MergeRegionArea = 20;
        public int MaxVertsPerPoly = 6;
        public float DetailSampleDist = 6.0f;
        public float DetailSampleMaxError = 1.0f;
        public int TileSize = 64;

        public bool FilterLowHangingObstacles = true;
        public bool FilterLedgeSpans = true;
        public bool FilterWalkableLowHeightSpans = true;

        // world Y planes: a triangle with all three vertices on one (within Y_SKIP_PLANE_TOLERANCE) is dropped
        public List<float> YSkipPlanes = new List<float>();
        // a triangle with all three vertices inside one is dropped
        public List<NavMeshSkipSphere> SkipSpheres = new List<NavMeshSkipSphere>();
        // world positions (the game's own axes) something stands on: spawn points, routes, NPCs, zone lines, region corners
        public List<(float X, float Y, float Z)> Seeds = new List<(float, float, float)>();

        public bool GenerateOffMeshLinks = true;
        public float OffMeshMaxDrop = 5.0f;    // largest vertical drop a link may bridge
        public float OffMeshHorizReach = 3.0f; // largest horizontal ledge to landing offset

        public NavMeshConfig Clone()
        {
            var c = (NavMeshConfig)MemberwiseClone();
            c.YSkipPlanes = new List<float>(YSkipPlanes);
            c.SkipSpheres = new List<NavMeshSkipSphere>(SkipSpheres);
            c.Seeds = new List<(float, float, float)>(Seeds);
            return c;
        }
    }

    // navmesh/navmesh_builder.cpp: a zone's navmesh baked from its collision mesh, the Recast tile pipeline of
    // RecastDemo's Sample_TileMesh run per 64-cell tile (DotRecast's port of the same recastnavigation Recast),
    // then XI's passes: per-tile drop links across the ledges Recast severs, the buried surfaces (ground under other
    // ground no seed stands on) switched off, the links into them and the links between two parts that walk to each
    // other anyway switched off too. The tiles build in parallel (the C++'s worker-thread batches) and join the mesh
    // in grid order, so the result does not depend on the threads.
    public sealed class NavMeshBuilder
    {
        // Recast/Detour constants (not tunable)
        private const int SamplePolyflagsWalk = 0x0001;     // RecastDemo/Include/Sample.h
        private const int SamplePolyflagsDisabled = 0x0010; // the flag the query filter excludes
        private const int TileBorderPadding = 8;            // extra cells beyond walkableRadius for tile stitching
        private const float MinDetailSampleDist = 0.9f;     // Recast clamps non-zero detailSampleDist to >= 0.9
        private const int DtMaxTileBits = 14;               // dtNavMesh max bits for tile indexing
        private const int DtTotalRefBits = 22;              // dtNavMesh total bits for tile + poly refs
        private const int MaxVertsPerPolygon = 6;           // DT_VERTS_PER_POLYGON

        private const float XimeshCellSize = 4.0f;         // each ximesh grid cell covers 4x4 world units
        private const float YSkipPlaneTolerance = 0.01f;

        private const int OffmeshMaxPerTile = 256;         // hard cap; excess dropped with a warning
        private const float OffmeshDedupDist = 1.0f;       // links whose start AND end are within this are dupes

        private const int RcNullArea = 0;                  // RC_NULL_AREA
        private const int RcWalkableArea = 63;             // RC_WALKABLE_AREA
        private const int RcMeshNullIdx = 0xffff;          // RC_MESH_NULL_IDX
        private const int RcContourTessWallEdges = 0x01;   // RC_CONTOUR_TESS_WALL_EDGES, rcBuildContours' default
        private const int DtOffmeshConBidir = 1;           // DT_OFFMESH_CON_BIDIR
        private const int DtTileFreeData = 1;              // DT_TILE_FREE_DATA

        private static readonly float FloatMax = float.MaxValue, FloatLowest = float.MinValue;

        // GatheredMesh: world (then Detour) vertices, indices, per-triangle area
        private sealed class GatheredMesh
        {
            public readonly List<float> Verts = new List<float>();
            public readonly List<int> Indices = new List<int>();
            public readonly List<int> Areas = new List<int>();
        }

        // TileResult: the tile's Detour data and, per ground poly, whether up-facing collision geometry covers it
        private sealed class TileResult
        {
            public int Tx, Ty;
            public DtMeshData Data;
            public int OffMeshCount;
            public bool[] Covered = Array.Empty<bool>();
        }

        // TileOffMeshConnections: one tile's links, in the SoA layout dtNavMeshCreateParams wants (Detour space)
        private sealed class TileOffMeshConnections
        {
            public float[] Verts = Array.Empty<float>(); // 6 per link: start xyz, end xyz
            public float[] Rad = Array.Empty<float>();
            public int[] Flags = Array.Empty<int>();
            public int[] Areas = Array.Empty<int>();
            public int[] Dir = Array.Empty<int>();
            public int Count;
        }

        // the per-tile rcConfig values the pipeline reads
        private sealed class TileConfig
        {
            public int Width, Height, TileSize, BorderSize;
            public float Cs, Ch;
            public float[] Bmin = new float[3], Bmax = new float[3];
            public float WalkableSlopeAngle;
            public int WalkableHeight, WalkableClimb, WalkableRadius, MaxEdgeLen;
            public float MaxSimplificationError;
            public int MinRegionArea, MergeRegionArea, MaxVertsPerPoly;
            public float DetailSampleDist, DetailSampleMaxError;

            public TileConfig Copy()
            {
                var c = (TileConfig)MemberwiseClone();
                c.Bmin = (float[])Bmin.Clone();
                c.Bmax = (float[])Bmax.Clone();
                return c;
            }
        }

        // PreTransformedBlock: a placed block's world-space vertices, and whether its winding flips
        private sealed class PreTransformedBlock
        {
            public float[] WorldVerts;
            public bool FlipWinding;
        }

        private readonly XiMesh xiMesh_;
        private readonly ushort gridWidth_, gridHeight_;
        private readonly float[] worldBmin_ = { FloatMax, FloatMax, FloatMax };
        private readonly float[] worldBmax_ = { FloatLowest, FloatLowest, FloatLowest };
        private readonly Dictionary<uint, PreTransformedBlock> preTransformed_ = new Dictionary<uint, PreTransformedBlock>();
        private int cellMargin_; // extra ximesh cells a gather covers so every triangle over the box is found

        // the world-space copy of every placed block, and the world bounds
        public NavMeshBuilder(XiMesh xiMesh)
        {
            xiMesh_ = xiMesh;
            gridWidth_ = xiMesh.GridWidth;
            gridHeight_ = xiMesh.GridHeight;
            int cellCount = gridWidth_ * gridHeight_;
            for (int cellIndex = 0; cellIndex < cellCount; cellIndex++)
            {
                var (offset, count) = xiMesh.CellAt(cellIndex);
                for (int r = 0; r < count; r++)
                {
                    var (blockIdx, placementIdx) = xiMesh.EntryAt(offset + r);
                    uint key = (uint)blockIdx << 16 | placementIdx;
                    if (preTransformed_.ContainsKey(key)) continue;

                    float[] rot = xiMesh.PlacementRotation(placementIdx), trans = xiMesh.PlacementTranslation(placementIdx);
                    float det = rot[0] * (rot[4] * rot[8] - rot[5] * rot[7]) -
                                rot[3] * (rot[1] * rot[8] - rot[2] * rot[7]) +
                                rot[6] * (rot[1] * rot[5] - rot[2] * rot[4]);
                    float[] vertices = xiMesh.BlockVertices(blockIdx);
                    var ptb = new PreTransformedBlock { WorldVerts = new float[vertices.Length], FlipWinding = det > 0.0f };
                    for (int v = 0; v < vertices.Length; v += 3)
                    {
                        float x = vertices[v], y = vertices[v + 1], z = vertices[v + 2];
                        float wx = rot[0] * x + rot[3] * y + rot[6] * z + trans[0];
                        float wy = rot[1] * x + rot[4] * y + rot[7] * z + trans[1];
                        float wz = rot[2] * x + rot[5] * y + rot[8] * z + trans[2];
                        ptb.WorldVerts[v] = wx;
                        ptb.WorldVerts[v + 1] = wy;
                        ptb.WorldVerts[v + 2] = wz;
                        worldBmin_[0] = Math.Min(worldBmin_[0], wx);
                        worldBmax_[0] = Math.Max(worldBmax_[0], wx);
                        worldBmin_[1] = Math.Min(worldBmin_[1], wy);
                        worldBmax_[1] = Math.Max(worldBmax_[1], wy);
                        worldBmin_[2] = Math.Min(worldBmin_[2], wz);
                        worldBmax_[2] = Math.Max(worldBmax_[2], wz);
                    }
                    preTransformed_[key] = ptb;
                }
            }
        }

        private (int Cx, int Cz) WorldToCell(float x, float z) =>
            ((int)MathF.Floor(x / XimeshCellSize) + gridWidth_ / 2, (int)MathF.Floor(z / XimeshCellSize) + gridHeight_ / 2);

        // a triangle sits on a skip plane when all three vertices are within tolerance of it
        private static bool OnYSkipPlane(float y0, float y1, float y2, List<float> ySkipPlanes)
        {
            foreach (float plane in ySkipPlanes)
                if (MathF.Abs(y0 - plane) <= YSkipPlaneTolerance && MathF.Abs(y1 - plane) <= YSkipPlaneTolerance &&
                    MathF.Abs(y2 - plane) <= YSkipPlaneTolerance)
                    return true;
            return false;
        }

        // a triangle is carved out when all three vertices fall inside a skip sphere
        private static bool InsideSkipSphere(float[] w, int v0, int v1, int v2, List<NavMeshSkipSphere> skipSpheres)
        {
            static bool Contains(in NavMeshSkipSphere s, float[] w, int at)
            {
                float dx = w[at] - s.X, dy = w[at + 1] - s.Y, dz = w[at + 2] - s.Z;
                float dx2 = dx * dx, dy2 = dy * dy, dz2 = dz * dz;
                return dx2 + dy2 + dz2 <= s.Radius * s.Radius;
            }
            foreach (var sphere in skipSpheres)
                if (Contains(sphere, w, v0) && Contains(sphere, w, v1) && Contains(sphere, w, v2)) return true;
            return false;
        }

        private bool Skipped(PreTransformedBlock ptb, ushort[] indices, int tri, NavMeshConfig config, out int v0, out int v1, out int v2)
        {
            v0 = indices[tri * 3] * 3;
            v1 = indices[tri * 3 + 1] * 3;
            v2 = indices[tri * 3 + 2] * 3;
            float[] w = ptb.WorldVerts;
            return OnYSkipPlane(w[v0 + 1], w[v1 + 1], w[v2 + 1], config.YSkipPlanes) ||
                   InsideSkipSphere(w, v0, v1, v2, config.SkipSpheres);
        }

        // getFilteredWorldBounds: the bounds of the triangles the skips leave
        private void GetFilteredWorldBounds(NavMeshConfig config, float[] bmin, float[] bmax)
        {
            if (config.YSkipPlanes.Count == 0 && config.SkipSpheres.Count == 0)
            {
                Array.Copy(worldBmin_, bmin, 3);
                Array.Copy(worldBmax_, bmax, 3);
                return;
            }
            for (int axis = 0; axis < 3; axis++)
            {
                bmin[axis] = FloatMax;
                bmax[axis] = FloatLowest;
            }
            foreach (var (key, ptb) in preTransformed_)
            {
                int block = (int)(key >> 16);
                ushort[] indices = xiMesh_.BlockIndices(block);
                int triCount = xiMesh_.BlockMetas(block).Length;
                for (int tri = 0; tri < triCount; tri++)
                {
                    if (Skipped(ptb, indices, tri, config, out int v0, out int v1, out int v2)) continue;
                    float[] w = ptb.WorldVerts;
                    for (int axis = 0; axis < 3; axis++)
                    {
                        bmin[axis] = Math.Min(bmin[axis], Math.Min(w[v0 + axis], Math.Min(w[v1 + axis], w[v2 + axis])));
                        bmax[axis] = Math.Max(bmax[axis], Math.Max(w[v0 + axis], Math.Max(w[v1 + axis], w[v2 + axis])));
                    }
                }
            }
        }

        // measureCellMargin: a block is registered in one cell but its triangles can reach well past it; the worst
        // reach, in cells, widens every gather so a tile finds all the geometry over it
        private void MeasureCellMargin(NavMeshConfig config)
        {
            var boxes = new Dictionary<uint, (float XMin, float ZMin, float XMax, float ZMax)>();
            foreach (var (key, ptb) in preTransformed_)
            {
                int block = (int)(key >> 16);
                ushort[] indices = xiMesh_.BlockIndices(block);
                int triCount = xiMesh_.BlockMetas(block).Length;
                float xMin = FloatMax, zMin = FloatMax, xMax = FloatLowest, zMax = FloatLowest;
                for (int tri = 0; tri < triCount; tri++)
                {
                    if (Skipped(ptb, indices, tri, config, out int v0, out int v1, out int v2)) continue;
                    float[] w = ptb.WorldVerts;
                    xMin = Math.Min(xMin, Math.Min(w[v0], Math.Min(w[v1], w[v2])));
                    zMin = Math.Min(zMin, Math.Min(w[v0 + 2], Math.Min(w[v1 + 2], w[v2 + 2])));
                    xMax = Math.Max(xMax, Math.Max(w[v0], Math.Max(w[v1], w[v2])));
                    zMax = Math.Max(zMax, Math.Max(w[v0 + 2], Math.Max(w[v1 + 2], w[v2 + 2])));
                }
                if (xMin <= xMax) boxes[key] = (xMin, zMin, xMax, zMax);
            }

            float worst = 0.0f;
            for (int cellIndex = 0; cellIndex < xiMesh_.CellCount; cellIndex++)
            {
                float cellX0 = (cellIndex % gridWidth_ - gridWidth_ / 2) * XimeshCellSize;
                float cellZ0 = (cellIndex / gridWidth_ - gridHeight_ / 2) * XimeshCellSize;
                var (offset, count) = xiMesh_.CellAt(cellIndex);
                for (int r = 0; r < count; r++)
                {
                    var (blockIdx, placementIdx) = xiMesh_.EntryAt(offset + r);
                    if (!boxes.TryGetValue((uint)blockIdx << 16 | placementIdx, out var box)) continue;
                    worst = Math.Max(worst, Math.Max(cellX0 - box.XMin, Math.Max(box.XMax - (cellX0 + XimeshCellSize),
                        Math.Max(cellZ0 - box.ZMin, box.ZMax - (cellZ0 + XimeshCellSize)))));
                }
            }
            cellMargin_ = (int)MathF.Ceiling(worst / XimeshCellSize);
        }

        // gatherTrianglesInAABB: the world triangles of every block in the cells under the box (and the margin), each
        // block once, the barrier triangles as RC_NULL_AREA
        private void GatherTrianglesInAABB(float[] bmin, float[] bmax, GatheredMesh output, NavMeshConfig config)
        {
            var (cxMin, czMin) = WorldToCell(bmin[0], bmin[2]);
            var (cxMax, czMax) = WorldToCell(bmax[0], bmax[2]);
            int xStart = Math.Max(0, cxMin - cellMargin_);
            int xEnd = Math.Min(gridWidth_ - 1, cxMax + cellMargin_);
            int zStart = Math.Max(0, czMin - cellMargin_);
            int zEnd = Math.Min(gridHeight_ - 1, czMax + cellMargin_);
            bool filtering = config.YSkipPlanes.Count > 0 || config.SkipSpheres.Count > 0;

            var visited = new HashSet<uint>();
            for (int cz = zStart; cz <= zEnd; cz++)
            {
                for (int cx = xStart; cx <= xEnd; cx++)
                {
                    var (offset, count) = xiMesh_.CellAt(cz * gridWidth_ + cx);
                    for (int r = 0; r < count; r++)
                    {
                        var (blockIdx, placementIdx) = xiMesh_.EntryAt(offset + r);
                        uint key = (uint)blockIdx << 16 | placementIdx;
                        if (!visited.Add(key)) continue;
                        if (!preTransformed_.TryGetValue(key, out var ptb)) continue;

                        ushort[] indices = xiMesh_.BlockIndices(blockIdx);
                        byte[] metas = xiMesh_.BlockMetas(blockIdx);
                        int vertexBase = output.Verts.Count / 3;
                        output.Verts.AddRange(ptb.WorldVerts);
                        for (int tri = 0; tri < metas.Length; tri++)
                        {
                            if (filtering && Skipped(ptb, indices, tri, config, out _, out _, out _)) continue;
                            int i0 = vertexBase + indices[tri * 3], i1 = vertexBase + indices[tri * 3 + 1], i2 = vertexBase + indices[tri * 3 + 2];
                            if (ptb.FlipWinding)
                            {
                                output.Indices.Add(i2);
                                output.Indices.Add(i1);
                                output.Indices.Add(i0);
                            }
                            else
                            {
                                output.Indices.Add(i0);
                                output.Indices.Add(i1);
                                output.Indices.Add(i2);
                            }
                            // TriangleMeta: material:4 barrier:1
                            output.Areas.Add((metas[tri] >> 4 & 1) != 0 ? RcNullArea : RcWalkableArea);
                        }
                    }
                }
            }
        }

        private static RcVec3f Vec(float[] a, int at = 0) => new RcVec3f(a[at], a[at + 1], a[at + 2]);

        // dtClosestHeightPointTriangle on flat arrays; h is only written on a hit, as the C++'s reference out
        private static bool ClosestHeight(float px, float pz, float[] a, int ia, float[] b, int ib, float[] c, int ic, ref float h)
        {
            if (!DtUtils.ClosestHeightPointTriangle(new RcVec3f(px, 0.0f, pz), Vec(a, ia), Vec(b, ib), Vec(c, ic), out float y)) return false;
            h = y;
            return true;
        }

        // dtTriArea2D
        private static float TriArea2D(float[] v, int a, int b, int c)
        {
            float abx = v[b] - v[a], abz = v[b + 2] - v[a + 2];
            float acx = v[c] - v[a], acz = v[c + 2] - v[a + 2];
            return acx * abz - abx * acz;
        }

        // buildOffMeshConnections: scan each walkable poly's ledge (border) edges; where a walkable surface of this
        // tile's own detail mesh sits below within the drop window, link the ledge down to it. Whether the landing was
        // walk-reachable anyway is decided on the assembled mesh (DisableRedundantOffMeshLinks). Detour space, Y up.
        private static TileOffMeshConnections BuildOffMeshConnections(RcPolyMesh pmesh, RcPolyMeshDetail dmesh, NavMeshConfig config,
            int tileX, int tileY, List<float[]> barriers, Action<string> log)
        {
            int vertsPerPoly = pmesh.nvp;
            float cellSize = pmesh.cs, cellHeight = pmesh.ch;
            var boundsMin = pmesh.bmin;
            float minDrop = config.AgentMaxClimb; // below this Recast already connects in-mesh
            float maxDrop = config.OffMeshMaxDrop;
            float maxReach = Math.Max(config.OffMeshHorizReach, config.AgentRadius);
            float linkRadius = Math.Max(config.AgentRadius, cellSize);

            void PolyVertToWorld(int vertIndex, float[] o)
            {
                o[0] = boundsMin.X + pmesh.verts[vertIndex * 3] * cellSize;
                o[1] = boundsMin.Y + pmesh.verts[vertIndex * 3 + 1] * cellHeight;
                o[2] = boundsMin.Z + pmesh.verts[vertIndex * 3 + 2] * cellSize;
            }

            // per-poly xz box of the detail surface, to cull the height search
            var aabb = new (float XMin, float XMax, float ZMin, float ZMax)[pmesh.npolys];
            for (int p = 0; p < pmesh.npolys; p++)
            {
                int detailBase = dmesh.meshes[p * 4], detailVertCount = dmesh.meshes[p * 4 + 1];
                float xmin = FloatMax, xmax = FloatLowest, zmin = FloatMax, zmax = FloatLowest;
                for (int i = 0; i < detailVertCount; i++)
                {
                    int v = (detailBase + i) * 3;
                    xmin = Math.Min(xmin, dmesh.verts[v]);
                    xmax = Math.Max(xmax, dmesh.verts[v]);
                    zmin = Math.Min(zmin, dmesh.verts[v + 2]);
                    zmax = Math.Max(zmax, dmesh.verts[v + 2]);
                }
                aabb[p] = (xmin, xmax, zmin, zmax);
            }

            // the highest walkable detail-surface Y at (x, z) within [loY, hiY], the source poly left out
            bool SampleBelow(float x, float z, float loY, float hiY, int srcPoly, out float outY)
            {
                bool found = false;
                float best = FloatLowest;
                for (int p = 0; p < pmesh.npolys; p++)
                {
                    if (p == srcPoly || pmesh.areas[p] != RcWalkableArea) continue;
                    var box = aabb[p];
                    if (x < box.XMin - 0.01f || x > box.XMax + 0.01f || z < box.ZMin - 0.01f || z > box.ZMax + 0.01f) continue;
                    int detailBase = dmesh.meshes[p * 4], triBase = dmesh.meshes[p * 4 + 2], triCount = dmesh.meshes[p * 4 + 3];
                    for (int t = 0; t < triCount; t++)
                    {
                        int tri = (triBase + t) * 4;
                        float y = 0.0f;
                        if (ClosestHeight(x, z, dmesh.verts, (detailBase + dmesh.tris[tri]) * 3, dmesh.verts, (detailBase + dmesh.tris[tri + 1]) * 3,
                                dmesh.verts, (detailBase + dmesh.tris[tri + 2]) * 3, ref y) && y >= loY && y <= hiY && y > best)
                        {
                            best = y;
                            found = true;
                        }
                    }
                }
                outY = found ? best : 0.0f;
                return found;
            }

            // barrier triangles reduced to xz segments (their longest xz edge) and a Y span, to veto links through walls
            var walls = new List<(float X1, float Z1, float X2, float Z2, float YMin, float YMax)>(barriers.Count);
            foreach (var b in barriers)
            {
                int bi = 0, bj = 1;
                float bd = -1.0f;
                for (int i = 0; i < 3; i++)
                    for (int j = i + 1; j < 3; j++)
                    {
                        float dx = b[i * 3] - b[j * 3], dz = b[i * 3 + 2] - b[j * 3 + 2];
                        float dd = dx * dx + dz * dz;
                        if (dd > bd)
                        {
                            bd = dd;
                            bi = i;
                            bj = j;
                        }
                    }
                walls.Add((b[bi * 3], b[bi * 3 + 2], b[bj * 3], b[bj * 3 + 2], Math.Min(b[1], Math.Min(b[4], b[7])), Math.Max(b[1], Math.Max(b[4], b[7]))));
            }

            static float Side(float px, float pz, float qx, float qz, float rx, float rz) => (rz - pz) * (qx - px) - (rx - px) * (qz - pz);

            // segment (a -> b) crosses segment (c -> d) in the xz-plane
            static bool SegmentsCrossXZ(float[] a, float[] b, float cx, float cz, float dx, float dz)
            {
                float d1 = Side(cx, cz, dx, dz, a[0], a[2]);
                float d2 = Side(cx, cz, dx, dz, b[0], b[2]);
                float d3 = Side(a[0], a[2], b[0], b[2], cx, cz);
                float d4 = Side(a[0], a[2], b[0], b[2], dx, dz);
                return (d1 > 0.0f) != (d2 > 0.0f) && (d3 > 0.0f) != (d4 > 0.0f);
            }

            // only a wall rising more than a climb above the ledge blocks the drop; one at the ledge is its own drop-face
            bool CrossesBarrier(float[] start, float[] end)
            {
                float ledgeY = Math.Max(start[1], end[1]);
                foreach (var w in walls)
                {
                    if (w.YMax <= ledgeY + config.AgentMaxClimb) continue;
                    if (SegmentsCrossXZ(start, end, w.X1, w.Z1, w.X2, w.Z2)) return true;
                }
                return false;
            }

            var candidates = new List<(float[] Start, float[] End)>();
            float[] worldVert = new float[3], edgeA = new float[3], edgeB = new float[3];
            for (int p = 0; p < pmesh.npolys; p++)
            {
                if (pmesh.areas[p] != RcWalkableArea) continue;
                int poly = p * 2 * vertsPerPoly;

                int vertCount = 0;
                float cx = 0.0f, cy = 0.0f, cz = 0.0f;
                for (int j = 0; j < vertsPerPoly; j++)
                {
                    if (pmesh.polys[poly + j] == RcMeshNullIdx) break;
                    PolyVertToWorld(pmesh.polys[poly + j], worldVert);
                    cx += worldVert[0];
                    cy += worldVert[1];
                    cz += worldVert[2];
                    vertCount++;
                }
                if (vertCount < 3) continue;
                cx /= vertCount;
                cy /= vertCount;
                cz /= vertCount;

                for (int j = 0; j < vertCount; j++)
                {
                    // only ledge edges: RC_MESH_NULL_IDX is a solid border; internal neighbours and tile portals are skipped
                    if (pmesh.polys[poly + vertsPerPoly + j] != RcMeshNullIdx) continue;

                    PolyVertToWorld(pmesh.polys[poly + j], edgeA);
                    PolyVertToWorld(pmesh.polys[poly + (j + 1) % vertCount], edgeB);
                    // dtVlerp(edgeMid, edgeA, edgeB, 0.5f)
                    float midX = edgeA[0] + (edgeB[0] - edgeA[0]) * 0.5f;
                    float midY = edgeA[1] + (edgeB[1] - edgeA[1]) * 0.5f;
                    float midZ = edgeA[2] + (edgeB[2] - edgeA[2]) * 0.5f;

                    // outward (away from the centroid), in the xz-plane
                    float outwardX = midX - cx, outwardZ = midZ - cz;
                    float outwardLen = MathF.Sqrt(outwardX * outwardX + outwardZ * outwardZ);
                    if (outwardLen < 1e-4f) continue;
                    outwardX /= outwardLen;
                    outwardZ /= outwardLen;

                    float ledgeY = midY;
                    float landingX = 0.0f, landingY = 0.0f, landingZ = 0.0f;
                    bool foundLanding = false;
                    for (float reach = linkRadius; reach <= maxReach + 1e-3f; reach += 0.5f)
                    {
                        float probeX = midX + outwardX * reach, probeZ = midZ + outwardZ * reach;
                        if (SampleBelow(probeX, probeZ, ledgeY - maxDrop, ledgeY - minDrop, p, out landingY))
                        {
                            landingX = probeX;
                            landingZ = probeZ;
                            foundLanding = true;
                            break; // the nearest landing wins
                        }
                    }
                    if (!foundLanding) continue;

                    var start = new[] { midX - outwardX * linkRadius, ledgeY, midZ - outwardZ * linkRadius }; // just inside the source poly
                    var end = new[] { landingX, landingY, landingZ };
                    if (CrossesBarrier(start, end)) continue; // a drop through a wall or rail, not an open ledge
                    candidates.Add((start, end));
                }
            }

            // near-duplicate links (a long ledge spans many edges: parallel dupes)
            static float DistSqr(float[] a, float[] b)
            {
                float dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2];
                return dx * dx + dy * dy + dz * dz;
            }
            var unique = new List<(float[] Start, float[] End)>();
            foreach (var c in candidates)
            {
                bool dupe = false;
                foreach (var u in unique)
                    if (DistSqr(c.Start, u.Start) < OffmeshDedupDist * OffmeshDedupDist && DistSqr(c.End, u.End) < OffmeshDedupDist * OffmeshDedupDist)
                    {
                        dupe = true;
                        break;
                    }
                if (!dupe) unique.Add(c);
            }

            if (unique.Count > OffmeshMaxPerTile)
            {
                log($"NavMeshBuilder: tile ({tileX}, {tileY}) generated {unique.Count} off-mesh links, capping at {OffmeshMaxPerTile}");
                unique.RemoveRange(OffmeshMaxPerTile, unique.Count - OffmeshMaxPerTile);
            }

            int count = unique.Count;
            var output = new TileOffMeshConnections
            {
                Count = count,
                Verts = new float[count * 6],
                Rad = new float[count],
                Flags = new int[count],
                Areas = new int[count],
                Dir = new int[count],
            };
            for (int i = 0; i < count; i++)
            {
                Array.Copy(unique[i].Start, 0, output.Verts, i * 6, 3);
                Array.Copy(unique[i].End, 0, output.Verts, i * 6 + 3, 3);
                // all links walkable and two-way (mirroring retail mob pathing)
                output.Rad[i] = linkRadius;
                output.Flags[i] = SamplePolyflagsWalk;
                output.Areas[i] = RcWalkableArea;
                output.Dir[i] = DtOffmeshConBidir;
            }
            return output;
        }

        // the full Recast tile pipeline: RecastDemo/Source/Sample_TileMesh.cpp:794-830
        private TileResult BuildTile(int tx, int ty, TileConfig cfg, NavMeshConfig config, float tileWorldSize, Action<string> log)
        {
            // the tile's box in Detour space, grown by the border so adjacent tiles connect
            float[] tileBmin = { cfg.Bmin[0] + tx * tileWorldSize, cfg.Bmin[1], cfg.Bmin[2] + ty * tileWorldSize };
            float[] tileBmax = { cfg.Bmin[0] + (tx + 1) * tileWorldSize, cfg.Bmax[1], cfg.Bmin[2] + (ty + 1) * tileWorldSize };
            float[] expandedBmin = { tileBmin[0] - cfg.BorderSize * cfg.Cs, tileBmin[1], tileBmin[2] - cfg.BorderSize * cfg.Cs };
            float[] expandedBmax = { tileBmax[0] + cfg.BorderSize * cfg.Cs, tileBmax[1], tileBmax[2] + cfg.BorderSize * cfg.Cs };

            // the gather runs in world space (Y and Z negated back)
            float[] gatherBmin = { expandedBmin[0], -expandedBmax[1], -expandedBmax[2] };
            float[] gatherBmax = { expandedBmax[0], -expandedBmin[1], -expandedBmin[2] };
            var tileMesh = new GatheredMesh();
            GatherTrianglesInAABB(gatherBmin, gatherBmax, tileMesh, config);
            if (tileMesh.Verts.Count == 0) return null;

            // to Detour space (negate Y and Z)
            float[] verts = tileMesh.Verts.ToArray();
            for (int i = 0; i < verts.Length; i += 3)
            {
                verts[i + 1] = -verts[i + 1];
                verts[i + 2] = -verts[i + 2];
            }
            int[] indices = tileMesh.Indices.ToArray();
            int numTris = indices.Length / 3;

            var tileCfg = cfg.Copy();
            tileCfg.Width = tileCfg.TileSize + tileCfg.BorderSize * 2;
            tileCfg.Height = tileCfg.TileSize + tileCfg.BorderSize * 2;
            tileCfg.Bmin = expandedBmin;
            tileCfg.Bmax = expandedBmax;

            RcPolyMesh pmesh;
            RcPolyMeshDetail dmesh;
            try
            {
                var ctx = new RcContext(false);
                var solid = new RcHeightfield(tileCfg.Width, tileCfg.Height, Vec(tileCfg.Bmin), Vec(tileCfg.Bmax), tileCfg.Cs, tileCfg.Ch, tileCfg.BorderSize);

                // walkable triangles, the barriers forced unwalkable, then rasterized
                int[] triAreas = RcRecast.MarkWalkableTriangles(ctx, tileCfg.WalkableSlopeAngle, verts, indices, numTris, new RcAreaModification(RcWalkableArea));
                for (int i = 0; i < numTris; i++)
                    if (tileMesh.Areas[i] == RcNullArea) triAreas[i] = RcNullArea;
                RcRasterizations.RasterizeTriangles(ctx, verts, indices, triAreas, numTris, solid, tileCfg.WalkableClimb);

                if (config.FilterLowHangingObstacles) RcFilters.FilterLowHangingWalkableObstacles(ctx, tileCfg.WalkableClimb, solid);
                if (config.FilterLedgeSpans) RcFilters.FilterLedgeSpans(ctx, tileCfg.WalkableHeight, tileCfg.WalkableClimb, solid);
                if (config.FilterWalkableLowHeightSpans) RcFilters.FilterWalkableLowHeightSpans(ctx, tileCfg.WalkableHeight, solid);

                // compact heightfield, erosion, regions (the heightfield's border size is rcBuildRegions')
                var chf = RcCompacts.BuildCompactHeightfield(ctx, tileCfg.WalkableHeight, tileCfg.WalkableClimb, solid);
                RcAreas.ErodeWalkableArea(ctx, tileCfg.WalkableRadius, chf);
                RcRegions.BuildDistanceField(ctx, chf);
                RcRegions.BuildRegions(ctx, chf, tileCfg.MinRegionArea, tileCfg.MergeRegionArea);

                var cset = RcContours.BuildContours(ctx, chf, tileCfg.MaxSimplificationError, tileCfg.MaxEdgeLen, RcContourTessWallEdges);
                if (cset.conts.Count == 0) return null;

                pmesh = RcMeshs.BuildPolyMesh(ctx, cset, tileCfg.MaxVertsPerPoly);
                dmesh = RcMeshDetails.BuildPolyMeshDetail(ctx, pmesh, chf, tileCfg.DetailSampleDist, tileCfg.DetailSampleMaxError);
                if (pmesh == null || dmesh == null) return null;
            }
            catch (Exception e)
            {
                // a Recast step that fails (its C++ returns false; DotRecast throws a plain Exception) leaves the tile out
                log($"NavMeshBuilder: tile ({tx}, {ty}) failed: {e.Message}");
                return null;
            }

            for (int i = 0; i < pmesh.npolys; i++)
                if (pmesh.areas[i] == RcWalkableArea) pmesh.flags[i] = SamplePolyflagsWalk;

            // cover: up-facing collision geometry more than a climb above every corner of the poly and its centre
            bool CoveredAt(float px, float py, float pz)
            {
                for (int i = 0; i < numTris; i++)
                {
                    if (tileMesh.Areas[i] == RcNullArea) continue;
                    int a = indices[i * 3] * 3, b = indices[i * 3 + 1] * 3, c = indices[i * 3 + 2] * 3;
                    if (TriArea2D(verts, a, b, c) <= 0.0f) continue;
                    float height = 0.0f;
                    if (ClosestHeight(px, pz, verts, a, verts, b, verts, c, ref height) && height > py + config.AgentMaxClimb) return true;
                }
                return false;
            }

            var covered = new bool[pmesh.npolys];
            var corners = new List<(float X, float Y, float Z)>();
            for (int p = 0; p < pmesh.npolys; p++)
            {
                int poly = p * 2 * pmesh.nvp;
                corners.Clear();
                for (int j = 0; j < pmesh.nvp && pmesh.polys[poly + j] != RcMeshNullIdx; j++)
                {
                    int v = pmesh.polys[poly + j] * 3;
                    corners.Add((pmesh.bmin.X + pmesh.verts[v] * pmesh.cs, pmesh.bmin.Y + pmesh.verts[v + 1] * pmesh.ch, pmesh.bmin.Z + pmesh.verts[v + 2] * pmesh.cs));
                }
                bool all = true;
                foreach (var corner in corners)
                    if (!CoveredAt(corner.X, corner.Y, corner.Z))
                    {
                        all = false;
                        break;
                    }
                if (!all) continue;

                float count = corners.Count;
                float centreX = 0.0f, centreY = 0.0f, centreZ = 0.0f;
                foreach (var corner in corners)
                {
                    centreX += corner.X / count;
                    centreZ += corner.Z / count;
                }

                // the centre's height comes from the poly's own detail surface
                int detailVerts = dmesh.meshes[p * 4] * 3, detailTriBase = dmesh.meshes[p * 4 + 2], detailTriCount = dmesh.meshes[p * 4 + 3];
                bool onSurface = false;
                for (int t = 0; t < detailTriCount && !onSurface; t++)
                {
                    int tri = (detailTriBase + t) * 4;
                    onSurface = ClosestHeight(centreX, centreZ, dmesh.verts, detailVerts + dmesh.tris[tri] * 3, dmesh.verts, detailVerts + dmesh.tris[tri + 1] * 3,
                        dmesh.verts, detailVerts + dmesh.tris[tri + 2] * 3, ref centreY);
                }
                covered[p] = onSurface && CoveredAt(centreX, centreY, centreZ);
            }

            // the auto-generated drop / step links across ledges, kept off walls and rails
            var offMesh = new TileOffMeshConnections();
            if (config.GenerateOffMeshLinks)
            {
                var barriers = new List<float[]>();
                for (int i = 0; i < numTris; i++)
                {
                    if (tileMesh.Areas[i] != RcNullArea) continue;
                    int i0 = indices[i * 3] * 3, i1 = indices[i * 3 + 1] * 3, i2 = indices[i * 3 + 2] * 3;
                    barriers.Add(new[] { verts[i0], verts[i0 + 1], verts[i0 + 2], verts[i1], verts[i1 + 1], verts[i1 + 2], verts[i2], verts[i2 + 1], verts[i2 + 2] });
                }
                offMesh = BuildOffMeshConnections(pmesh, dmesh, config, tx, ty, barriers, log);
            }

            var option = new DtNavMeshCreateParams
            {
                verts = pmesh.verts,
                vertCount = pmesh.nverts,
                polys = pmesh.polys,
                polyFlags = pmesh.flags,
                polyAreas = pmesh.areas,
                polyCount = pmesh.npolys,
                nvp = pmesh.nvp,
                detailMeshes = dmesh.meshes,
                detailVerts = dmesh.verts,
                detailVertsCount = dmesh.nverts,
                detailTris = dmesh.tris,
                detailTriCount = dmesh.ntris,
                offMeshConVerts = offMesh.Verts,
                offMeshConRad = offMesh.Rad,
                offMeshConFlags = offMesh.Flags,
                offMeshConAreas = offMesh.Areas,
                offMeshConDir = offMesh.Dir,
                offMeshConUserID = null, // unused; Detour leaves the ids 0 when null
                offMeshConCount = offMesh.Count,
                userId = 0,
                tileX = tx,
                tileZ = ty,
                tileLayer = 0,
                bmin = pmesh.bmin,
                bmax = pmesh.bmax,
                walkableHeight = config.AgentHeight,
                walkableRadius = config.AgentRadius,
                walkableClimb = config.AgentMaxClimb,
                cs = tileCfg.Cs,
                ch = tileCfg.Ch,
                buildBvTree = true,
            };
            var data = DtNavMeshBuilder.CreateNavMeshData(option);
            if (data == null) return null;
            return new TileResult { Tx = tx, Ty = ty, Data = data, OffMeshCount = offMesh.Count, Covered = covered };
        }

        // buildAsync: the tile grid over the filtered world bounds, every tile built, the tiles joined in grid order,
        // then the buried surfaces and the redundant drop links switched off. Null when there is nothing to build.
        public DtNavMesh Build(string zoneName, ushort zoneId, NavMeshConfig config, Action<string> log)
        {
            log ??= _ => { };
            float[] worldBmin = new float[3], worldBmax = new float[3];
            GetFilteredWorldBounds(config, worldBmin, worldBmax);
            MeasureCellMargin(config);

            // no geometry (an empty or null ximesh): nothing to build
            if (worldBmin[0] > worldBmax[0]) return null;

            // to Detour space (negate Y and Z, swap min / max)
            float[] detourBmin = { worldBmin[0], -worldBmax[1], -worldBmax[2] };
            float[] detourBmax = { worldBmax[0], -worldBmin[1], -worldBmin[2] };

            var watch = Stopwatch.StartNew();

            // rcConfig: RecastDemo/Source/Sample_TileMesh.cpp's boilerplate
            float cs = config.CellSize, ch = config.CellHeight;
            int walkableRadius = (int)MathF.Ceiling(config.AgentRadius / cs);
            var cfg = new TileConfig
            {
                TileSize = config.TileSize,
                BorderSize = walkableRadius + TileBorderPadding,
                Cs = cs,
                Ch = ch,
                Bmin = detourBmin,
                Bmax = detourBmax,
                WalkableSlopeAngle = config.WalkableSlopeAngle,
                WalkableHeight = (int)MathF.Ceiling(config.AgentHeight / ch),
                WalkableClimb = (int)MathF.Floor(config.AgentMaxClimb / ch),
                WalkableRadius = walkableRadius,
                MaxEdgeLen = config.MaxEdgeLen > 0.0f ? (int)(config.MaxEdgeLen / cs) : 0,
                MaxSimplificationError = config.MaxSimplificationError,
                MinRegionArea = config.MinRegionArea,
                MergeRegionArea = config.MergeRegionArea,
                MaxVertsPerPoly = config.MaxVertsPerPoly,
                DetailSampleDist = config.DetailSampleDist < MinDetailSampleDist ? 0.0f : cs * config.DetailSampleDist,
                DetailSampleMaxError = ch * config.DetailSampleMaxError,
            };

            // rcCalcGridSize
            int gridW = (int)((cfg.Bmax[0] - cfg.Bmin[0]) / cfg.Cs + 0.5f);
            int gridH = (int)((cfg.Bmax[2] - cfg.Bmin[2]) / cfg.Cs + 0.5f);
            float tileWorldSize = cfg.TileSize * cfg.Cs;
            int tw = (gridW + cfg.TileSize - 1) / cfg.TileSize;
            int th = (gridH + cfg.TileSize - 1) / cfg.TileSize;

            var tileCoords = new List<(int Tx, int Ty)>(tw * th);
            for (int ty = 0; ty < th; ty++)
                for (int tx = 0; tx < tw; tx++)
                    tileCoords.Add((tx, ty));

            int tileBits = 0;
            for (int v = tw * th; v > 0; v >>= 1) tileBits++;
            tileBits = Math.Min(tileBits, DtMaxTileBits);
            int polyBits = DtTotalRefBits - tileBits;

            var navParams = new DtNavMeshParams
            {
                orig = Vec(cfg.Bmin),
                tileWidth = tileWorldSize,
                tileHeight = tileWorldSize,
                maxTiles = 1 << tileBits,
                maxPolys = 1 << polyBits,
            };
            var navMesh = new DtNavMesh();
            if (navMesh.Init(navParams, MaxVertsPerPolygon).Failed())
            {
                log($"NavMeshBuilder::build: Could not init dtNavMesh ({zoneId})");
                return null;
            }

            // the tiles, in parallel (each its own Recast context); addTile is not thread-safe, so they join in order
            var results = new TileResult[tileCoords.Count];
            Parallel.For(0, tileCoords.Count, i => results[i] = BuildTile(tileCoords[i].Tx, tileCoords[i].Ty, cfg, config, tileWorldSize, log));

            int tilesBuilt = 0, offMeshCons = 0;
            foreach (var result in results)
            {
                if (result?.Data == null) continue;
                if (navMesh.AddTile(result.Data, DtTileFreeData, 0, out _).Failed()) continue;
                tilesBuilt++;
                offMeshCons += result.OffMeshCount;
            }
            if (tilesBuilt == 0)
            {
                log($"NavMeshBuilder::build: No tiles built ({zoneId})");
                return null;
            }

            var query = new DtNavMeshQuery(navMesh);
            var components = new WalkComponents(navMesh, query);
            int buriedPolys = DisableBuriedPolys(navMesh, query, components, results, config);
            DisableLinksIntoDisabledPolys(navMesh);
            offMeshCons -= DisableRedundantOffMeshLinks(navMesh, components);

            log($"Built {tilesBuilt} nav tiles ({offMeshCons} off-mesh links, {buriedPolys} buried polys disabled) in {tw}x{th} grid for {zoneName} ({zoneId}) in {watch.ElapsedMilliseconds}ms");
            return navMesh;
        }

        // every ground poly of the assembled mesh, the off-mesh connection polys left out
        private static void ForEachGroundPoly(DtNavMesh navMesh, Action<DtMeshTile, int, long> fn)
        {
            for (int i = 0; i < navMesh.GetMaxTiles(); i++)
            {
                var tile = navMesh.GetTile(i);
                if (tile?.data?.header == null) continue;
                long polyBase = navMesh.GetPolyRefBase(tile);
                for (int p = 0; p < tile.data.header.polyCount; p++)
                    if (tile.data.polys[p].GetPolyType() != DtPolyTypes.DT_POLYTYPE_OFFMESH_CONNECTION)
                        fn(tile, p, polyBase | (long)p);
            }
        }

        // every off-mesh connection of the assembled mesh, with its tile and the tile's poly ref base
        private static void ForEachOffMeshConnection(DtNavMesh navMesh, Action<DtMeshTile, long, DtOffMeshConnection> fn)
        {
            for (int i = 0; i < navMesh.GetMaxTiles(); i++)
            {
                var tile = navMesh.GetTile(i);
                if (tile?.data?.header == null) continue;
                long polyBase = navMesh.GetPolyRefBase(tile);
                for (int c = 0; c < tile.data.header.offMeshConCount; c++) fn(tile, polyBase, tile.data.offMeshCons[c]);
            }
        }

        // the two ground polys a connection joins, read off its poly's links: edge 0 the start, edge 1 the landing;
        // an end is 0 while its tile is missing
        private static long[] OffMeshEnds(DtMeshTile tile, DtOffMeshConnection con)
        {
            var ends = new long[2];
            for (int l = tile.data.polys[con.poly].firstLink; l != DtDetour.DT_NULL_LINK; l = tile.links[l].next)
                ends[tile.links[l].edge] = tile.links[l].refs;
            return ends;
        }

        // whether a seam link joins two surfaces that meet within the climb height (Detour links tiles with twice
        // that slack and always links crossing edges, enough to step off a beach onto the sea plane under it); sampled
        // at both ends of the shared sub-segment and its middle
        private static bool SeamMeets(DtNavMeshQuery query, DtMeshTile tile, DtPoly poly, DtLink link)
        {
            float[] v = tile.data.verts;
            int s = poly.verts[link.edge] * 3, e = poly.verts[(link.edge + 1) % poly.vertCount] * 3;
            float[] samples = { link.bmin / 255.0f, link.bmax / 255.0f, (link.bmin + link.bmax) / 510.0f };
            foreach (float t in samples)
            {
                var point = new RcVec3f(v[s] + (v[e] - v[s]) * t, v[s + 1] + (v[e + 1] - v[s + 1]) * t, v[s + 2] + (v[e + 2] - v[s + 2]) * t);
                query.ClosestPointOnPoly(link.refs, point, out var closest, out _);
                if (MathF.Abs(closest.Y - point.Y) <= tile.data.header.walkableClimb) return true;
            }
            return false;
        }

        // union-find over the ground polys joined by in-mesh links, seam links only where the surfaces meet
        private sealed class WalkComponents
        {
            private readonly Dictionary<long, long> parent_ = new Dictionary<long, long>();

            public WalkComponents(DtNavMesh navMesh, DtNavMeshQuery query)
            {
                ForEachGroundPoly(navMesh, (tile, p, polyRef) =>
                {
                    var poly = tile.data.polys[p];
                    for (int l = poly.firstLink; l != DtDetour.DT_NULL_LINK; l = tile.links[l].next)
                    {
                        var link = tile.links[l];
                        navMesh.GetTileAndPolyByRefUnsafe(link.refs, out _, out var linkPoly);
                        if (linkPoly.GetPolyType() == DtPolyTypes.DT_POLYTYPE_OFFMESH_CONNECTION) continue;
                        if (link.side == 0xff || SeamMeets(query, tile, poly, link)) Unite(polyRef, link.refs);
                    }
                });
            }

            public long Root(long x)
            {
                while (true)
                {
                    if (!parent_.TryGetValue(x, out long parent))
                    {
                        parent_[x] = x;
                        return x;
                    }
                    if (parent == x) return x;
                    if (!parent_.TryGetValue(parent, out long grandparent)) parent_[parent] = grandparent = parent;
                    parent_[x] = grandparent;
                    x = grandparent;
                }
            }

            private void Unite(long a, long b)
            {
                long rootA = Root(a), rootB = Root(b);
                if (rootA != rootB) parent_[rootA] = rootB;
            }
        }

        private static void DisablePoly(DtNavMesh navMesh, long polyRef)
        {
            navMesh.GetPolyFlags(polyRef, out int flags);
            navMesh.SetPolyFlags(polyRef, flags | SamplePolyflagsDisabled);
        }

        // a drop link is kept only where its two ends sit on different walk islands; the poly stays in the tile and
        // the query filter skips it
        private static int DisableRedundantOffMeshLinks(DtNavMesh navMesh, WalkComponents components)
        {
            int disabled = 0;
            ForEachOffMeshConnection(navMesh, (tile, polyBase, con) =>
            {
                var ends = OffMeshEnds(tile, con);
                if (ends[0] != 0 && ends[1] != 0 && (tile.data.polys[con.poly].flags & SamplePolyflagsDisabled) == 0 &&
                    components.Root(ends[0]) == components.Root(ends[1]))
                {
                    DisablePoly(navMesh, polyBase | (long)con.poly);
                    disabled++;
                }
            });
            return disabled;
        }

        // a surface with ground over every part of it, like the sea plane running on under a beach, is only ever
        // reached by a snap, which then leaves the mob under the ground: every walk-connected component with no
        // uncovered poly and no seed on it is switched off. Drop links do not join components here, since the beach's
        // own ledges drop onto the buried plane.
        private static int DisableBuriedPolys(DtNavMesh navMesh, DtNavMeshQuery query, WalkComponents components, TileResult[] results, NavMeshConfig config)
        {
            var exposedRoots = new HashSet<long>();

            // a seed is a retail position, so it sits within a step of its floor
            var seedExtents = new RcVec3f(2.0f, 4.0f, 2.0f);
            var filter = new DtQueryDefaultFilter();
            foreach (var seed in config.Seeds)
            {
                var point = new RcVec3f(seed.X, -seed.Y, -seed.Z);
                if (query.FindNearestPoly(point, seedExtents, filter, out long polyRef, out _, out _).Succeeded() && polyRef != 0)
                    exposedRoots.Add(components.Root(polyRef));
            }

            foreach (var result in results)
            {
                if (result?.Data == null) continue;
                var tile = navMesh.GetTileByRef(navMesh.GetTileRefAt(result.Tx, result.Ty, 0));
                if (tile == null) continue;
                long polyBase = navMesh.GetPolyRefBase(tile);
                for (int p = 0; p < result.Covered.Length; p++)
                    if (!result.Covered[p]) exposedRoots.Add(components.Root(polyBase | (long)p));
            }

            int disabled = 0;
            ForEachGroundPoly(navMesh, (_, _, polyRef) =>
            {
                if (!exposedRoots.Contains(components.Root(polyRef)))
                {
                    DisablePoly(navMesh, polyRef);
                    disabled++;
                }
            });
            return disabled;
        }

        // a partial path may still end on a link whose landing is off, so a link touching a disabled poly goes too
        private static void DisableLinksIntoDisabledPolys(DtNavMesh navMesh)
        {
            ForEachOffMeshConnection(navMesh, (tile, polyBase, con) =>
            {
                foreach (long end in OffMeshEnds(tile, con))
                {
                    if (end != 0 && navMesh.GetPolyFlags(end, out int flags).Succeeded() && (flags & SamplePolyflagsDisabled) != 0)
                    {
                        DisablePoly(navMesh, polyBase | (long)con.poly);
                        return;
                    }
                }
            });
        }
    }
}
