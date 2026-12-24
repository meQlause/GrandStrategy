using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class ForestPlanner
    {
        private static readonly float[] ProbeX = { 0f, -1f, 1f, -1f, 1f };
        private static readonly float[] ProbeZ = { 0f, -1f, -1f, 1f, 1f };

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

        internal LandGrowth Land { get; set; }

        public float ScaleFor(Rect window, float baseScale)
        {
            float ratio = Mathf.Sqrt(Mathf.Max(Expected(window, baseScale) / MaxTiles, 1f));
            return GrowBy(baseScale, ratio);
        }

        internal float Plan(ViewCull cull, Vector3 target, float scale, List<ForestTile> output)
        {
            float current = scale;
            Collect(cull.Padded, target, current, output);
            while (output.Count > MaxTiles)
            {
                current = GrowBy(current, Mathf.Sqrt((float)output.Count / MaxTiles));
                Collect(cull.Padded, target, current, output);
            }

            return current;
        }

        private void Collect(Rect window, Vector3 target, float scale, List<ForestTile> output)
        {
            output.Clear();
            float cell = _config.tileKit * scale;
            Vector2Int low = CellOf(window.xMin, window.yMin, cell);
            Vector2Int high = CellOf(window.xMax, window.yMax, cell);
            for (int cellZ = low.y; cellZ <= high.y; cellZ++)
            {
                for (int cellX = low.x; cellX <= high.x; cellX++)
                {
                    TryAdd(new Vector2Int(cellX, cellZ), cell, target, output);
                }
            }
        }

        private float GrowBy(float scale, float ratio)
        {
            float steps = Mathf.Ceil(Mathf.Log(ratio) / Mathf.Log(_config.scaleStep));
            return scale * Mathf.Pow(_config.scaleStep, steps);
        }

        public bool Accepts(float centerX, float centerZ, float cell, out int group)
        {
            float reach = cell * _config.coastProbe;
            uint hash = CellHash(centerX, centerZ, cell);
            for (int probe = 0; probe < ProbeX.Length; probe++)
            {
                float probeX = centerX + ProbeX[probe] * reach;
                float probeZ = centerZ + ProbeZ[probe] * reach;
                if (_grounding.IsLand(probeX, probeZ) && TryGroup(probeX, probeZ, hash, out group))
                {
                    return true;
                }
            }

            group = -1;
            return false;
        }

        private void TryAdd(Vector2Int index, float cell, Vector3 target, List<ForestTile> output)
        {
            float centerX = (index.x + 0.5f) * cell - WorldMap25D.MapWidth * 0.5f;
            float centerZ = (index.y + 0.5f) * cell - WorldMap25D.MapHeight * 0.5f;
            bool isInside =
                Mathf.Abs(centerX) < WorldMap25D.MapWidth * 0.5f && Mathf.Abs(centerZ) < WorldMap25D.MapHeight * 0.5f;
            bool isCity = Land != null && Land.UrbanAt(centerX, centerZ) > cell / WorldMap25D.MapHeight;
            if (!isInside || isCity || !Accepts(centerX, centerZ, cell, out int group))
            {
                return;
            }

            float dx = centerX - target.x;
            float dz = centerZ - target.z;
            output.Add(new ForestTile(new Vector2(centerX, centerZ), group, dx * dx + dz * dz));
        }

        private float Expected(Rect window, float scale)
        {
            float cell = _config.tileKit * scale;
            return window.width * window.height * _config.coverage / (cell * cell);
        }

        private bool TryGroup(float probeX, float probeZ, uint hash, out int group)
        {
            int biome = BiomeOf(_field.At(probeX, probeZ));
            group = biome < 0 ? -1 : _groups.Pick(biome, hash);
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
