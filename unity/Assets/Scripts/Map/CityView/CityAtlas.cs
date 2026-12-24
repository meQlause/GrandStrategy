using System.Collections.Generic;
using System.Linq;
using GS.Land;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityAtlas
    {
        private CityAtlas(ICityGround ground, CityFormConfig config, IEnumerable<CityCenter> towns)
        {
            Ground = ground;
            Config = config;
            Metros = new MetroPlan(ground, config.metro, towns);
            Routes = new RouteBook(ground, config, Metros);
            Palettes = CityPalette.LoadAll(config);
        }

        public ICityGround Ground { get; }
        public CityFormConfig Config { get; }
        public MetroPlan Metros { get; }
        public RouteBook Routes { get; }
        public Dictionary<string, CityPalette> Palettes { get; }

        public static CityAtlas Build(ICityGround ground, CityFormConfig config, CityTowns towns)
        {
            return new CityAtlas(ground, config, towns.List());
        }
    }

    internal sealed class CityTowns
    {
        private readonly IReadOnlyList<TownSite> _sites;
        private readonly List<WorldCityEntry> _cities = WorldCityTable.Load();
        private readonly WarGrid _grid;

        public CityTowns(LandGrowth land)
        {
            _sites = land.Plan.Sites;
            _grid = land.Grid;
        }

        public IEnumerable<CityCenter> List() => _sites.Select(Center);

        private CityCenter Center(TownSite site)
        {
            if (!site.IsReal)
            {
                return new CityCenter(_grid.Center(site.Cell), 0);
            }

            WorldCityEntry city = _cities[site.CityIndex];
            var spot = new Vector2(
                (city.uvX - 0.5f) * WorldMap25D.MapWidth,
                (city.uvY - 0.5f) * WorldMap25D.MapHeight
            );
            return new CityCenter(spot, city.tier);
        }
    }
}
