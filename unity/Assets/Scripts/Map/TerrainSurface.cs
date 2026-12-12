using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class TerrainSurface
    {
        public const int GridX = HdTileFormat.TilesPerRowAtLevel1 * HdTileFormat.CellsPerTile;
        public const int GridZ = HdTileFormat.RowsAtLevel1 * HdTileFormat.CellsPerTile;
        public const float WaterLevel = 0f;
        private const float CellEpsilon = 0.0001f;

        private readonly float[] _heights;
        private readonly int _cols = GridX + 1;

        public TerrainSurface(HdHeightGrid grid, HeightMapping mapping)
        {
            Grid = grid;
            Mapping = mapping;
            _heights = new float[_cols * (GridZ + 1)];
            float cell = WorldMap25D.MapWidth / GridX;
            for (int row = 0; row <= GridZ; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    var world = new Vector2(
                        ((float)col / GridX - 0.5f) * WorldMap25D.MapWidth,
                        ((float)row / GridZ - 0.5f) * WorldMap25D.MapHeight
                    );
                    _heights[row * _cols + col] = mapping.ToWorldY(grid.Meters(col, row), world, cell);
                }
            }
        }

        public HdHeightGrid Grid { get; }
        public HeightMapping Mapping { get; }

        public float VertexHeight(int col, int row)
        {
            return _heights[row * _cols + col];
        }

        public float HeightAt(float worldX, float worldZ)
        {
            return Sample(worldX, worldZ, out _);
        }

        public float MetersAt(float worldX, float worldZ)
        {
            float gridX = Mathf.Clamp((worldX / WorldMap25D.MapWidth + 0.5f) * GridX, 0f, GridX - CellEpsilon);
            float gridZ = Mathf.Clamp((worldZ / WorldMap25D.MapHeight + 0.5f) * GridZ, 0f, GridZ - CellEpsilon);
            int col = (int)gridX;
            int row = (int)gridZ;
            float low = Mathf.Lerp(Grid.Meters(col, row), Grid.Meters(col + 1, row), gridX - col);
            float high = Mathf.Lerp(Grid.Meters(col, row + 1), Grid.Meters(col + 1, row + 1), gridX - col);
            return Mathf.Lerp(low, high, gridZ - row);
        }

        public bool IsUnderWater(float worldX, float worldZ)
        {
            return HeightAt(worldX, worldZ) < WaterLevel;
        }

        public float Sample(float worldX, float worldZ, out Vector3 normal)
        {
            float gridX = Mathf.Clamp((worldX / WorldMap25D.MapWidth + 0.5f) * GridX, 0f, GridX - CellEpsilon);
            float gridZ = Mathf.Clamp((worldZ / WorldMap25D.MapHeight + 0.5f) * GridZ, 0f, GridZ - CellEpsilon);
            int col = (int)gridX;
            int row = (int)gridZ;
            float fracX = gridX - col;
            float fracZ = gridZ - row;
            float h00 = VertexHeight(col, row);
            float h10 = VertexHeight(col + 1, row);
            float h01 = VertexHeight(col, row + 1);
            float h11 = VertexHeight(col + 1, row + 1);
            float cellX = WorldMap25D.MapWidth / GridX;
            float cellZ = WorldMap25D.MapHeight / GridZ;
            if (fracX + fracZ <= 1f)
            {
                normal = new Vector3(-(h10 - h00) / cellX, 1f, -(h01 - h00) / cellZ).normalized;
                return h00 + fracX * (h10 - h00) + fracZ * (h01 - h00);
            }

            normal = new Vector3(-(h11 - h01) / cellX, 1f, -(h11 - h10) / cellZ).normalized;
            return h11 + (1f - fracX) * (h01 - h11) + (1f - fracZ) * (h10 - h11);
        }
    }
}
