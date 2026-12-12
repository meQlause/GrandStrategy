using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class PropGrounding
    {
        private readonly TerrainSurface _surface;
        private readonly LandMask _mask;
        private readonly GroundingSettings _settings;

        public PropGrounding(TerrainSurface surface, LandMask mask, GroundingSettings settings)
        {
            _surface = surface;
            _mask = mask;
            _settings = settings;
        }

        public bool IsLandClear(float worldX, float worldZ, float clearance)
        {
            return IsLand(worldX, worldZ)
                && IsLand(worldX + clearance, worldZ)
                && IsLand(worldX - clearance, worldZ)
                && IsLand(worldX, worldZ + clearance)
                && IsLand(worldX, worldZ - clearance);
        }

        public bool IsLand(float worldX, float worldZ)
        {
            return _mask.IsCountryLand(worldX, worldZ)
                && _mask.CoastDistance(worldX, worldZ) >= _settings.MinCoastDistance;
        }

        public PropPlacement Resolve(Vector3 desired, float searchRadius, float clearance)
        {
            if (IsLandClear(desired.x, desired.z, clearance))
            {
                return Ground(desired.x, desired.z, 0f);
            }

            for (int ring = 1; ring <= _settings.SearchRings; ring++)
            {
                float radius = searchRadius * ring / _settings.SearchRings;
                for (int step = 0; step < _settings.SearchSamplesPerRing; step++)
                {
                    float angle = step * Mathf.PI * 2f / _settings.SearchSamplesPerRing;
                    float px = desired.x + Mathf.Cos(angle) * radius;
                    float pz = desired.z + Mathf.Sin(angle) * radius;
                    if (IsLandClear(px, pz, clearance))
                    {
                        return Ground(px, pz, radius);
                    }
                }
            }

            return new PropPlacement(false, desired, Vector3.up, 0f);
        }

        private PropPlacement Ground(float worldX, float worldZ, float shift)
        {
            float height = _surface.Sample(worldX, worldZ, out Vector3 normal);
            return new PropPlacement(true, new Vector3(worldX, height, worldZ), normal, shift);
        }
    }
}
