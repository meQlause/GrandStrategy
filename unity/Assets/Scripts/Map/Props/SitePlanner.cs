using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class SitePlanner
    {
        private const float CityPad = 1.05f;

        private readonly PlanContext _context;
        private readonly SiteFinder _finder;
        private readonly SiteSpawner _spawner;
        private int _placed;

        public SitePlanner(PlanContext context)
        {
            _context = context;
            _finder = new SiteFinder(context);
            _spawner = new SiteSpawner(context);
        }

        public int Placed => _placed;

        public void Plan(CityLayer cities)
        {
            _placed = 0;
            for (int slot = 0; slot < cities.NearCount && !IsFull(); slot++)
            {
                int index = cities.NearIndex(slot);
                var point = new CityPoint
                {
                    Index = index,
                    Center = _context.Terrain.CityAnchor(index, cities.Positions[index]),
                    Radius = RadiusOf(cities.Cities[index]),
                };
                FillOccupancy(cities, point);
                PlanCity(point, cities.Cities[index]);
            }
        }

        private float RadiusOf(WorldCityEntry entry)
        {
            int tier = Mathf.Clamp(entry.tier - 1, 0, _context.TierRadius.Length - 1);
            return _context.TierRadius[tier] * Mathf.Max(_context.Scale, _context.CityReach);
        }

        private void FillOccupancy(CityLayer cities, CityPoint point)
        {
            _context.Occupancy.Clear();
            float reach = _context.Config.anim.neighbourReach * _context.Scale;
            for (int index = 0; index < cities.Cities.Count; index++)
            {
                Vector3 position = index == point.Index ? point.Center : cities.Positions[index];
                Vector3 offset = position - point.Center;
                if (offset.x * offset.x + offset.z * offset.z <= reach * reach)
                {
                    _context.Occupancy.Add(position.x, position.z, RadiusOf(cities.Cities[index]) * CityPad);
                }
            }
        }

        private void PlanCity(CityPoint point, WorldCityEntry entry)
        {
            CountrySnapshot snap = _context.State.Read(entry.countryId);
            if (!_context.State.IsKnown(snap))
            {
                return;
            }

            MapSite[] sites = _context.Config.sites;
            for (int index = 0; index < sites.Length; index++)
            {
                if (entry.tier >= sites[index].minCityTier && _context.State.Passes(snap, sites[index].requires))
                {
                    point.SiteIndex = index;
                    PlaceSite(sites[index], point, new SpawnInfo(snap, entry.countryId, 0f, point.Index));
                }
            }

            PlanWar(point, entry, snap);
        }

        private void PlaceSite(MapSite site, CityPoint point, SpawnInfo info)
        {
            int count = _context.State.Count(info.Snap, site.amount);
            var detail = new SpawnInfo(
                info.Snap,
                info.CountryId,
                _context.State.Fraction(info.Snap, site.amount),
                info.Seed
            );
            for (int variant = 0; variant < count; variant++)
            {
                SitePlacement place = _finder.Find(site, point, variant);
                if (place.IsValid && _spawner.Spawn(site, place, detail))
                {
                    _placed++;
                }
            }
        }

        private void PlanWar(CityPoint point, WorldCityEntry entry, CountrySnapshot snap)
        {
            MapSite[] effects = _context.Config.war;
            for (int index = 0; index < effects.Length; index++)
            {
                MapSite effect = effects[index];
                if (!_context.State.Passes(snap, effect.requires))
                {
                    continue;
                }

                point.SiteIndex = 100 + index;
                int count = _context.State.Count(snap, effect.amount);
                for (int variant = 0; variant < count; variant++)
                {
                    SitePlacement place = _finder.Find(effect, point, variant);
                    if (place.IsValid)
                    {
                        _spawner.Emit(effect, place);
                    }
                }
            }
        }

        private bool IsFull()
        {
            return _placed >= _context.Profile.maxSites || _context.Statics.Triangles >= _context.Profile.maxTriangles;
        }
    }
}
