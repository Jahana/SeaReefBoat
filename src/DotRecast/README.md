# DotRecast (vendored)

DotRecast.Core, DotRecast.Recast and DotRecast.Detour from [ikpil/DotRecast](https://github.com/ikpil/DotRecast),
tag 2026.3.1 (commit a52e952), under the zlib license in LICENSE.txt. DotRecast is the C# port of
[recastnavigation](https://github.com/recastnavigation/recastnavigation), which the C++ server builds at commit
1078bfe (server/ext/CMakeLists.txt).

The source is vendored rather than taken from NuGet so that baking a navmesh (XI.Zone's NavMeshBuilder) gives the
same bytes as the C++ xi_map --rebuild-navmeshes. **This is an altered version**: every change from upstream is marked
with a `// XI:` comment that names the recastnavigation function it now follows. The other files are unchanged
except for the project files, which build net10.0 only and are not packaged.

The changes, each needed for the bytes to match (checked on all 295 zones that have a collision mesh, 2026-12-04):

- Recast.h's 13-bit span heights (DotRecast: 20), RecastMeshDetail.cpp's 0xffff unset height, and
  rcBuildCompactHeightfield's unsigned short `y` / unsigned char `h` clamps.
- rcBuildContours and rcBuildCompactHeightfield log their errors and go on, where DotRecast threw and the tile was lost.
- rcContext(bool state): the log can be switched off, as the C++ builder runs it; delaunayHull logs through it.
- RcCrtSort: the MSVC runtime's qsort, which recastnavigation sorts with (BV tree, contour holes, hole diagonals),
  in place of Array.Sort, so items that compare equal come out in the C++'s order.
- dtVlerp's `v1 + (v2 - v1) * t` (RcVec3f.Lerp), roundf's half-away-from-zero portal bounds, and connectExtLinks'
  limit of four connecting polys per edge.
