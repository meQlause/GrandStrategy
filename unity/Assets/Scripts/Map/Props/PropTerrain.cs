using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PropTerrain
    {
        private static readonly Vector2[] PadCorners =
        {
            Vector2.right,
            Vector2.left,
            Vector2.up,
            Vector2.down,
            new Vector2(1f, 1f).normalized,
            new Vector2(-1f, 1f).normalized,
            new Vector2(1f, -1f).normalized,
            new Vector2(-1f, -1f).normalized,
        };

        private readonly PropGrounding _grounding;
        private readonly LandMask _mask;
        private readonly GroundingSettings _settings;
        private readonly Dictionary<int, Vector3> _anchors = new Dictionary<int, Vector3>();

        public PropTerrain(WorldMap25D map, PropGrounding grounding, GroundingSettings settings)
        {
            _grounding = grounding;
            _settings = settings;
            _mask = map.Land;
            Surface = map.Surface;
        }

        public TerrainSurface Surface { get; }

        public Vector3 CityAnchor(int cityIndex, Vector3 desired)
        {
            if (!_anchors.TryGetValue(cityIndex, out Vector3 anchor))
            {
                PropPlacement placement = _grounding.Resolve(
                    desired,
                    _settings.CitySearchRadius,
                    _settings.CityClearance
                );
                anchor = placement.IsValid ? placement.Position : desired;
                _anchors[cityIndex] = anchor;
            }

            return anchor;
        }

        public bool IsLand(float worldX, float worldZ)
        {
            return _grounding.IsLand(worldX, worldZ);
        }

        public bool IsLandClear(float worldX, float worldZ, float clearance)
        {
            return _grounding.IsLandClear(worldX, worldZ, clearance);
        }

        public float CoastDistance(float worldX, float worldZ)
        {
            return _mask.CoastDistance(worldX, worldZ);
        }

        public bool IsSea(float worldX, float worldZ)
        {
            return _mask.CoastDistance(worldX, worldZ) < 0f;
        }

        public bool IsSeaClear(float worldX, float worldZ, float clearance)
        {
            return IsSea(worldX, worldZ)
                && IsSea(worldX + clearance, worldZ)
                && IsSea(worldX - clearance, worldZ)
                && IsSea(worldX, worldZ + clearance)
                && IsSea(worldX, worldZ - clearance);
        }

        public float Height(float worldX, float worldZ)
        {
            return Surface.HeightAt(worldX, worldZ);
        }

        public float Relief(float worldX, float worldZ, float radius)
        {
            float low = float.MaxValue;
            float high = float.MinValue;
            foreach (float sample in PadSamples(worldX, worldZ, radius))
            {
                low = Mathf.Min(low, sample);
                high = Mathf.Max(high, sample);
            }

            return high - low;
        }

        public float PadHeight(float worldX, float worldZ, float radius)
        {
            float top = float.MinValue;
            foreach (float sample in PadSamples(worldX, worldZ, radius))
            {
                top = Mathf.Max(top, sample);
            }

            return top;
        }

        private float[] PadSamples(float worldX, float worldZ, float radius)
        {
            var samples = new float[PadCorners.Length + 1];
            samples[0] = Height(worldX, worldZ);
            for (int corner = 0; corner < PadCorners.Length; corner++)
            {
                samples[corner + 1] = Height(
                    worldX + PadCorners[corner].x * radius,
                    worldZ + PadCorners[corner].y * radius
                );
            }

            return samples;
        }

        public bool InsideMap(float worldX, float worldZ)
        {
            return Mathf.Abs(worldX) < WorldMap25D.MapWidth * 0.5f && Mathf.Abs(worldZ) < WorldMap25D.MapHeight * 0.5f;
        }
    }
}
