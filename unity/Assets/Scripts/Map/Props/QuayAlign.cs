using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class QuayAlign
    {
        private const int Scan = 12;
        private const int Bisections = 10;
        private const float MinGradient = 1e-6f;

        private readonly PlanContext _context;

        public QuayAlign(PlanContext context)
        {
            _context = context;
        }

        public SitePlacement Align(MapSite site, SitePlacement rough, float scale)
        {
            float reach = site.footprint * scale + _context.Config.anim.coastInset * _context.Scale;
            if (!TryFindCoast(rough.Position, rough.Direction, reach, out Vector3 coast))
            {
                return SitePlacement.None;
            }

            Vector3 normal = SeaNormal(coast);
            if (normal == Vector3.zero)
            {
                return SitePlacement.None;
            }

            Vector3 position = coast - normal * (site.quay * scale);
            return IsFit(site, position, normal, scale)
                ? new SitePlacement(position, normal, true).Flipped()
                : SitePlacement.None;
        }

        private bool TryFindCoast(Vector3 origin, Vector3 direction, float reach, out Vector3 coast)
        {
            PropTerrain terrain = _context.Terrain;
            coast = origin;
            for (int step = 0; step < Scan; step++)
            {
                float near = Mathf.Lerp(-reach, reach, step / (float)Scan);
                float far = Mathf.Lerp(-reach, reach, (step + 1) / (float)Scan);
                Vector3 first = origin + direction * near;
                Vector3 second = origin + direction * far;
                if (terrain.CoastDistance(first.x, first.z) >= 0f && terrain.CoastDistance(second.x, second.z) < 0f)
                {
                    coast = Bisect(origin, direction, new Vector2(near, far));
                    return true;
                }
            }

            return false;
        }

        private Vector3 Bisect(Vector3 origin, Vector3 direction, Vector2 span)
        {
            float land = span.x;
            float sea = span.y;
            for (int index = 0; index < Bisections; index++)
            {
                float middle = (land + sea) * 0.5f;
                Vector3 point = origin + direction * middle;
                if (_context.Terrain.CoastDistance(point.x, point.z) >= 0f)
                {
                    land = middle;
                }
                else
                {
                    sea = middle;
                }
            }

            return origin + direction * land;
        }

        private Vector3 SeaNormal(Vector3 point)
        {
            float step = _context.Config.anim.gradientStep;
            PropTerrain terrain = _context.Terrain;
            var gradient = new Vector3(
                terrain.CoastDistance(point.x + step, point.z) - terrain.CoastDistance(point.x - step, point.z),
                0f,
                terrain.CoastDistance(point.x, point.z + step) - terrain.CoastDistance(point.x, point.z - step)
            );
            return gradient.sqrMagnitude > MinGradient ? -gradient.normalized : Vector3.zero;
        }

        private bool IsFit(MapSite site, Vector3 position, Vector3 normal, float scale)
        {
            float half = site.footprint * scale;
            Vector3 front = position + normal * (site.quay * scale);
            Vector3 side = new Vector3(normal.z, 0f, -normal.x) * (half * 0.8f);
            float tolerance = _context.Config.anim.quayTolerance * half;
            PropTerrain terrain = _context.Terrain;
            bool isStraight =
                Mathf.Abs(terrain.CoastDistance(front.x + side.x, front.z + side.z)) <= tolerance
                && Mathf.Abs(terrain.CoastDistance(front.x - side.x, front.z - side.z)) <= tolerance;
            return isStraight
                && terrain.IsLandClear(position.x, position.z, half * 0.25f)
                && _context.Occupancy.IsFree(position.x, position.z, half * 0.8f);
        }
    }
}
