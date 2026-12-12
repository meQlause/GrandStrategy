using UnityEngine;

namespace GS.Unity.Map
{
    public static class TerrainChunkMesh
    {
        public static (int X, int Z) CellOrigin(NodeAddress address)
        {
            int cells = HdTileFormat.CellsPerTile;
            return (address.TileU * cells, (HdTileFormat.TilesV(address.Level) - 1 - address.TileV) * cells);
        }

        public static Mesh BuildLand(TerrainSurface coarse, HdHeightGrid grid, NodeAddress address)
        {
            int cells = HdTileFormat.CellsPerTile;
            (int cellX0, int cellZ0) = CellOrigin(address);
            int side = cells + 1;
            var verts = new Vector3[side * side];
            var uvs = new Vector2[side * side];
            for (int z = 0; z < side; z++)
            {
                for (int x = 0; x < side; x++)
                {
                    var cell = new Vector2Int(cellX0 + x, cellZ0 + z);
                    int edgeCells = Mathf.Min(Mathf.Min(x, z), Mathf.Min(cells - x, cells - z));
                    verts[z * side + x] = Vertex(coarse, grid, cell, edgeCells);
                    uvs[z * side + x] = new Vector2(
                        (float)cell.x / (grid.Columns - 1),
                        (float)cell.y / (grid.Rows - 1)
                    );
                }
            }

            return Assemble(verts, uvs, GridTriangles(cells));
        }

        private static Vector3 Vertex(TerrainSurface coarse, HdHeightGrid grid, Vector2Int cell, int edgeCells)
        {
            float worldX = ((float)cell.x / (grid.Columns - 1) - 0.5f) * WorldMap25D.MapWidth;
            float worldZ = ((float)cell.y / (grid.Rows - 1) - 0.5f) * WorldMap25D.MapHeight;
            float cellSize = WorldMap25D.MapWidth / (grid.Columns - 1);
            float height = coarse.Mapping.ToWorldY(grid.Meters(cell.x, cell.y), new Vector2(worldX, worldZ), cellSize);
            if (grid.Level > 1)
            {
                float blend = Mathf.SmoothStep(0f, 1f, edgeCells / (float)Mathf.Max(coarse.Mapping.SeamBlendCells, 1));
                height = Mathf.Lerp(coarse.HeightAt(worldX, worldZ), height, blend);
            }

            return new Vector3(worldX, height, worldZ);
        }

        public static Mesh BuildSea(NodeAddress address)
        {
            (float u0, float u1, float v0, float v1) = UvRect(address);
            var verts = new[] { Corner(u0, v0), Corner(u1, v0), Corner(u0, v1), Corner(u1, v1) };
            var uvs = new[] { new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u0, v1), new Vector2(u1, v1) };
            return Assemble(verts, uvs, new[] { 0, 2, 1, 1, 2, 3 });
        }

        public static Bounds LandBounds(NodeAddress address)
        {
            (float u0, float u1, float v0, float v1) = UvRect(address);
            float w = (u1 - u0) * WorldMap25D.MapWidth;
            float d = (v1 - v0) * WorldMap25D.MapHeight;
            float low = WorldMap25D.SeaFloorY;
            float high = WorldMap25D.MaxLandY;
            return new Bounds(
                new Vector3(
                    (u0 - 0.5f) * WorldMap25D.MapWidth + w * 0.5f,
                    (low + high) * 0.5f,
                    (v0 - 0.5f) * WorldMap25D.MapHeight + d * 0.5f
                ),
                new Vector3(w, high - low, d)
            );
        }

        private static (float U0, float U1, float V0, float V1) UvRect(NodeAddress address)
        {
            int tilesU = HdTileFormat.TilesU(address.Level);
            int tilesV = HdTileFormat.TilesV(address.Level);
            int rowFromBottom = tilesV - 1 - address.TileV;
            return (
                (float)address.TileU / tilesU,
                (address.TileU + 1f) / tilesU,
                (float)rowFromBottom / tilesV,
                (rowFromBottom + 1f) / tilesV
            );
        }

        private static Vector3 Corner(float u, float v)
        {
            return new Vector3(
                (u - 0.5f) * WorldMap25D.MapWidth,
                TerrainSurface.WaterLevel,
                (v - 0.5f) * WorldMap25D.MapHeight
            );
        }

        private static int[] GridTriangles(int cells)
        {
            int side = cells + 1;
            var tris = new int[cells * cells * 6];
            int t = 0;
            for (int z = 0; z < cells; z++)
            {
                for (int x = 0; x < cells; x++)
                {
                    int i0 = z * side + x;
                    int i2 = i0 + side;
                    tris[t++] = i0;
                    tris[t++] = i2;
                    tris[t++] = i0 + 1;
                    tris[t++] = i0 + 1;
                    tris[t++] = i2;
                    tris[t++] = i2 + 1;
                }
            }

            return tris;
        }

        private static Mesh Assemble(Vector3[] verts, Vector2[] uvs, int[] tris)
        {
            var mesh = new Mesh
            {
                vertices = verts,
                uv = uvs,
                triangles = tris,
            };
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
