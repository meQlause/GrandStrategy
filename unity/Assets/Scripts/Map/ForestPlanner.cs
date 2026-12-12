using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class ForestPlanner
    {
        private static readonly Comparison<ForestTile> ByDistance = (left, right) =>
            left.DistSq.CompareTo(right.DistSq);

        private readonly ForestKitConfig _config;
        private readonly ForestGroups _groups;
        private readonly ForestField _field;
        private readonly PropGrounding _grounding;
        private readonly Plane[] _planes = new Plane[6];

        public ForestPlanner(ForestKitConfig config, ForestGroups groups, ForestField field, PropGrounding grounding)
        {
            _config = config;
            _groups = groups;
            _field = field;
            _grounding = grounding;
        }

        public int MaxTiles { get; set; } = int.MaxValue;

        public void Plan(Camera view, Vector3 target, KitScaleLevel level, List<ForestTile> output)
        {
            output.Clear();
            GeometryUtility.CalculateFrustumPlanes(view, _planes);
            float cell = _config.tileKit * level.scale;
            Vector2Int low = CellOf(target.x - level.radius, target.z - level.radius, cell);
            Vector2Int high = CellOf(target.x + level.radius, target.z + level.radius, cell);
            for (int cellZ = low.y; cellZ <= high.y; cellZ++)
            {
                for (int cellX = low.x; cellX <= high.x; cellX++)
                {
                    TryAdd(cellX, cellZ, cell, target, output);
                }
            }

            output.Sort(ByDistance);
            if (output.Count > MaxTiles)
            {
                output.RemoveRange(MaxTiles, output.Count - MaxTiles);
            }

            Feather(output, Mathf.Min(level.radius, Mathf.Sqrt(output.Count > 0 ? output[^1].DistSq : 0f)), cell);
        }

        private void Feather(List<ForestTile> output, float edge, float cell)
        {
            float start = edge * _config.fadeStart;
            int kept = 0;
            for (int index = 0; index < output.Count; index++)
            {
                ForestTile tile = output[index];
                float keep = Mathf.InverseLerp(edge, start, Mathf.Sqrt(tile.DistSq));
                float roll = (CellHash(tile.X, tile.Z, cell) >> 8) / (float)(1 << 24);
                if (keep > roll)
                {
                    output[kept++] = tile;
                }
            }

            output.RemoveRange(kept, output.Count - kept);
        }

        public bool Accepts(float centerX, float centerZ, float cell, out int group)
        {
            return TryGroup(centerX, centerZ, cell, out group) && _grounding.IsLand(centerX, centerZ);
        }

        private void TryAdd(int cellX, int cellZ, float cell, Vector3 target, List<ForestTile> output)
        {
            float centerX = (cellX + 0.5f) * cell - WorldMap25D.MapWidth * 0.5f;
            float centerZ = (cellZ + 0.5f) * cell - WorldMap25D.MapHeight * 0.5f;
            var bounds = new Bounds(new Vector3(centerX, 0.1f, centerZ), new Vector3(cell * 1.3f, 1f, cell * 1.3f));
            bool isInside =
                Mathf.Abs(centerX) < WorldMap25D.MapWidth * 0.5f && Mathf.Abs(centerZ) < WorldMap25D.MapHeight * 0.5f;
            if (
                !isInside
                || !GeometryUtility.TestPlanesAABB(_planes, bounds)
                || !Accepts(centerX, centerZ, cell, out int group)
            )
            {
                return;
            }

            float dx = centerX - target.x;
            float dz = centerZ - target.z;
            output.Add(new ForestTile(centerX, centerZ, group, dx * dx + dz * dz));
        }

        private bool TryGroup(float centerX, float centerZ, float cell, out int group)
        {
            int biome = BiomeOf(_field.At(centerX, centerZ));
            group = biome < 0 ? -1 : _groups.Pick(biome, CellHash(centerX, centerZ, cell));
            return group >= 0;
        }

        private int BiomeOf(Color32 sample)
        {
            float zone = sample.a / 255f;
            bool isTropical = zone < 0.25f;
            if (sample.r / 255f >= _config.minForest)
            {
                bool isBoreal = sample.g / 255f >= _config.needleBoreal || zone > 0.75f;
                return isBoreal ? ForestGroups.Boreal : (isTropical ? ForestGroups.Tropical : ForestGroups.Temperate);
            }

            bool isCrop = sample.b / 255f >= _config.minCrop;
            return isCrop && isTropical ? ForestGroups.Plantation : -1;
        }

        private static Vector2Int CellOf(float worldX, float worldZ, float cell)
        {
            int cellX = Mathf.Clamp(Mathf.FloorToInt((worldX + WorldMap25D.MapWidth * 0.5f) / cell), 0, int.MaxValue);
            int cellZ = Mathf.Clamp(Mathf.FloorToInt((worldZ + WorldMap25D.MapHeight * 0.5f) / cell), 0, int.MaxValue);
            return new Vector2Int(cellX, cellZ);
        }

        private static uint CellHash(float centerX, float centerZ, float cell)
        {
            unchecked
            {
                int cellX = Mathf.FloorToInt(centerX / cell);
                int cellZ = Mathf.FloorToInt(centerZ / cell);
                uint hash = (uint)(cellX * 73856093) ^ (uint)(cellZ * 19349663);
                hash ^= hash >> 13;
                return hash * 1274126177u;
            }
        }
    }
}
