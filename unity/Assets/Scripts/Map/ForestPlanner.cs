using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class ForestPlanner
    {
        private static readonly Comparison<ForestTile> ByRoll = (left, right) => left.Roll.CompareTo(right.Roll);

        private const float RingPenalty = 1f;

        private readonly ForestKitConfig _config;
        private readonly ForestGroups _groups;
        private readonly ForestField _field;
        private readonly PropGrounding _grounding;

        public ForestPlanner(ForestKitConfig config, ForestGroups groups, ForestField field, PropGrounding grounding)
        {
            _config = config;
            _groups = groups;
            _field = field;
            _grounding = grounding;
        }

        public int MaxTiles { get; set; } = int.MaxValue;

        public float ScaleFor(Rect window, float baseScale)
        {
            float cell = _config.tileKit * baseScale;
            float expected = window.width * window.height * _config.coverage / (cell * cell);
            float ratio = Mathf.Min(Mathf.Sqrt(Mathf.Max(expected / MaxTiles, 1f)), _config.maxGrow);
            float steps = Mathf.Ceil(Mathf.Log(ratio) / Mathf.Log(_config.scaleStep));
            return baseScale * Mathf.Pow(_config.scaleStep, steps);
        }

        internal void Plan(ViewCull cull, Vector3 target, float scale, List<ForestTile> output)
        {
            output.Clear();
            float cell = _config.tileKit * scale;
            Rect window = cull.Padded;
            Vector2Int low = CellOf(window.xMin, window.yMin, cell);
            Vector2Int high = CellOf(window.xMax, window.yMax, cell);
            for (int cellZ = low.y; cellZ <= high.y; cellZ++)
            {
                for (int cellX = low.x; cellX <= high.x; cellX++)
                {
                    TryAdd(new Vector2Int(cellX, cellZ), cell, new ForestView(cull.Ground, target), output);
                }
            }

            output.Sort(ByRoll);
            if (output.Count > MaxTiles)
            {
                output.RemoveRange(MaxTiles, output.Count - MaxTiles);
            }
        }

        public bool Accepts(float centerX, float centerZ, float cell, out int group)
        {
            return TryGroup(centerX, centerZ, cell, out group) && _grounding.IsLand(centerX, centerZ);
        }

        private void TryAdd(Vector2Int index, float cell, ForestView view, List<ForestTile> output)
        {
            float centerX = (index.x + 0.5f) * cell - WorldMap25D.MapWidth * 0.5f;
            float centerZ = (index.y + 0.5f) * cell - WorldMap25D.MapHeight * 0.5f;
            bool isInside =
                Mathf.Abs(centerX) < WorldMap25D.MapWidth * 0.5f && Mathf.Abs(centerZ) < WorldMap25D.MapHeight * 0.5f;
            if (!isInside || !Accepts(centerX, centerZ, cell, out int group))
            {
                return;
            }

            float dx = centerX - view.Target.x;
            float dz = centerZ - view.Target.z;
            float roll = (CellHash(centerX, centerZ, cell) >> 8) / (float)(1 << 24);
            roll += view.Ground.Contains(new Vector2(centerX, centerZ)) ? 0f : RingPenalty;
            output.Add(new ForestTile(new Vector2(centerX, centerZ), group, dx * dx + dz * dz, roll));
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
            int limitX = Mathf.CeilToInt(WorldMap25D.MapWidth / cell);
            int limitZ = Mathf.CeilToInt(WorldMap25D.MapHeight / cell);
            int cellX = Mathf.Clamp(Mathf.FloorToInt((worldX + WorldMap25D.MapWidth * 0.5f) / cell), 0, limitX);
            int cellZ = Mathf.Clamp(Mathf.FloorToInt((worldZ + WorldMap25D.MapHeight * 0.5f) / cell), 0, limitZ);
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
