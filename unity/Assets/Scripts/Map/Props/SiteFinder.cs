using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class SiteFinder
    {
        private readonly PlanContext _context;
        private readonly CoastFinder _coast;

        public SiteFinder(PlanContext context)
        {
            _context = context;
            _coast = new CoastFinder(context.Terrain, context.Config.anim.sampleStep);
        }

        public SitePlacement Find(MapSite site, CityPoint city, int variant)
        {
            float footprint = site.footprint * site.scale * _context.Scale;
            switch (site.kind)
            {
                case "coast":
                    return FindCoast(site, city, variant, false);
                case "sea":
                    return FindCoast(site, city, variant, true);
                default:
                    return FindRing(site, city, variant, footprint);
            }
        }

        private SitePlacement FindRing(MapSite site, CityPoint city, int variant, float footprint)
        {
            for (int attempt = 0; attempt < _context.Config.anim.placeTries; attempt++)
            {
                int salt = variant * 131 + attempt;
                float angle = PropHash.Unit(city.Index, city.SiteIndex, salt) * Mathf.PI * 2f;
                float radius =
                    city.Radius
                    * Mathf.Lerp(site.ringMin, site.ringMax, PropHash.Unit(city.Index, city.SiteIndex, salt + 7));
                var direction = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                Vector3 point = city.Center + direction * radius;
                if (IsRingFit(site, point, footprint))
                {
                    return new SitePlacement(point, direction, true);
                }
            }

            return SitePlacement.None;
        }

        private bool IsRingFit(MapSite site, Vector3 point, float footprint)
        {
            PropTerrain terrain = _context.Terrain;
            if (!terrain.InsideMap(point.x, point.z) || !terrain.IsLandClear(point.x, point.z, footprint * 0.7f))
            {
                return false;
            }

            if (terrain.Height(point.x, point.z) < site.minHeight || !IsCoverFit(site, point))
            {
                return false;
            }

            if (site.padRelief > 0f && terrain.Relief(point.x, point.z, footprint) > site.padRelief)
            {
                return false;
            }

            return _context.Occupancy.IsFree(point.x, point.z, footprint);
        }

        private bool IsCoverFit(MapSite site, Vector3 point)
        {
            if (_context.Field == null || (site.cropMin <= 0f && site.zoneMin <= 0f && site.zoneMax >= 1f))
            {
                return true;
            }

            Color32 cover = _context.Field.At(point.x, point.z);
            float zone = cover.a / 255f;
            return cover.b / 255f >= site.cropMin && zone >= site.zoneMin && zone <= site.zoneMax;
        }

        private SitePlacement FindCoast(MapSite site, CityPoint city, int variant, bool isSea)
        {
            float footprint = site.footprint * site.scale * _context.Scale;
            float reach = _context.Config.anim.coastReach * _context.Scale;
            _coast.Probe(city.Center, reach, city.Index);
            for (int rank = variant; rank < _coast.Count; rank++)
            {
                SitePlacement placement = isSea
                    ? SeaSpot(site, city, rank, footprint)
                    : ShoreSpot(city, rank, footprint);
                if (placement.IsValid)
                {
                    return placement;
                }
            }

            return SitePlacement.None;
        }

        private SitePlacement ShoreSpot(CityPoint city, int rank, float footprint)
        {
            Vector3 direction = _coast.DirectionAt(rank);
            float inset = _context.Config.anim.coastInset * _context.Scale;
            float distance = _coast.DistanceAt(rank) - inset;
            Vector3 point = city.Center + direction * Mathf.Max(distance, 0f);
            bool fits =
                distance > 0f
                && _context.Terrain.IsLandClear(point.x, point.z, footprint * 0.25f)
                && _context.Occupancy.IsFree(point.x, point.z, footprint * 0.8f);
            return fits ? new SitePlacement(point, direction, true) : SitePlacement.None;
        }

        private SitePlacement SeaSpot(MapSite site, CityPoint city, int rank, float footprint)
        {
            Vector3 direction = _coast.DirectionAt(rank);
            float pick = PropHash.Unit(city.Index, city.SiteIndex, rank + 31);
            float distance = _coast.DistanceAt(rank) + city.Radius * Mathf.Lerp(site.ringMin, site.ringMax, pick);
            Vector3 point = city.Center + direction * distance;
            bool fits =
                _context.Terrain.InsideMap(point.x, point.z)
                && _context.Terrain.IsSeaClear(point.x, point.z, footprint)
                && _context.Occupancy.IsFree(point.x, point.z, footprint);
            return fits ? new SitePlacement(point, direction, true) : SitePlacement.None;
        }
    }
}
