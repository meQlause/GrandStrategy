using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisPlaces
    {
        private const float DryLand = 0.02f;
        private const float CityGap = 0.35f;
        private const float WidestProvince = 3.2f;
        private const float TallScore = 110f;
        private const float TownGap = 0.5f;
        private const float GateLimit = -0.4f;
        private const float GateCost = 0.12f;
        private const float LeastTrek = 0.8f;
        private const int AnyOther = -1;

        private readonly WorldMap25D _map;
        private readonly ProvinceLayout _layout;
        private readonly WarGrid _grid;
        private readonly WarCities _cities;
        private readonly SeaSpots _sea;

        public CrisisPlaces(WorldMap25D map, WarTools tools)
        {
            _map = map;
            _layout = tools.Layout;
            _grid = tools.Grid;
            _cities = tools.Cities;
            _sea = tools.Sea;
        }

        public Vector3 Ground(Vector2 spot, float lift = 0f)
        {
            float height = Mathf.Max(TerrainSurface.WaterLevel, _map.Surface.HeightAt(spot.x, spot.y));
            return new Vector3(spot.x, height + lift, spot.y);
        }

        public float CoastGap(Vector2 spot) => _map.Land.CoastDistance(spot.x, spot.y);

        public bool IsLand(Vector2 spot) => CoastGap(spot) > 0f;

        public bool IsDry(Vector2 spot) => CoastGap(spot) > DryLand;

        public bool Sea(Vector2 from, float reach, out Vector2 spot) => _sea.Near(from, Vector2.zero, reach, out spot);

        public float ReachOf(string provinceId)
        {
            float cells = _layout.CellsOf(provinceId).Length;
            return Mathf.Clamp(Mathf.Sqrt(cells / Mathf.PI) * _grid.CellSize, CityGap, WidestProvince);
        }

        public int IndexOf(string countryId) =>
            _map.Table.TryById(countryId, out WorldCountryEntry entry) ? entry.index : 0;

        public int CountryAt(int cell) => _grid.CountryAt(cell);

        public Vector2 Home(string countryId) => _cities.HomeOf(countryId);

        public Color ColorOf(string countryId) => _map.Colors.Of(countryId);

        public Vector2 Locate(CrisisCase item)
        {
            switch (item.Scene.place)
            {
                case "border":
                    return Border(item);
                case "coast":
                    return Shore(CityOf(item.CountryId, item.ProvinceId, false));
                case "slope":
                    return Highest(item.ProvinceId, CityOf(item.CountryId, item.ProvinceId, false));
                case "field":
                    return Field(item.ProvinceId, CityOf(item.CountryId, item.ProvinceId, false));
                default:
                    return CityOf(item.CountryId, item.ProvinceId, item.ProvinceId.Length == 0);
            }
        }

        public Vector2 CityOf(string countryId, string provinceId, bool isCapital)
        {
            List<(Vector2 Spot, int Tier)> cities = _cities.CitiesOf(countryId);
            Vector2 best = provinceId.Length > 0 ? _layout.MiddleOf(provinceId) : Vector2.zero;
            HashSet<int> cells = isCapital ? null : new HashSet<int>(_layout.CellsOf(provinceId));
            int highest = int.MinValue;
            foreach ((Vector2 spot, int tier) in cities)
            {
                bool isInside = cells == null || cells.Contains(_grid.CellAt(spot));
                if (isInside && tier > highest)
                {
                    highest = tier;
                    best = spot;
                }
            }

            return best;
        }

        private Vector2 Border(CrisisCase item)
        {
            int own = IndexOf(item.CountryId);
            int other = item.OtherId.Length > 0 ? IndexOf(item.OtherId) : AnyOther;
            Vector2 home = CityOf(item.CountryId, string.Empty, true);
            Vector2 best = home;
            float shortest = float.MaxValue;
            foreach (int cell in _grid.CellsOf(own))
            {
                float gap = Vector2.Distance(_grid.Center(cell), home);
                if (gap < shortest && Touches(cell, other))
                {
                    shortest = gap;
                    best = _grid.Center(cell);
                }
            }

            return best;
        }

        public bool TryGate(int own, Vector2 home, Vector2 toward, out Vector2 gate)
        {
            Vector2 way = (toward - home).normalized;
            float highest = GateLimit;
            gate = home;
            foreach (int cell in _grid.CellsOf(own))
            {
                Vector2 gap = _grid.Center(cell) - home;
                float score = Vector2.Dot(gap.normalized, way) - gap.magnitude * GateCost;
                if (score > highest && gap.magnitude > LeastTrek && Touches(cell, AnyOther))
                {
                    highest = score;
                    gate = _grid.Center(cell);
                }
            }

            return highest > GateLimit;
        }

        private bool Touches(int cell, int other)
        {
            int own = _grid.CountryAt(cell);
            for (int side = 1; side < 9; side += 2)
            {
                int next = _grid.Shift(cell, side % 3 - 1, side / 3 - 1);
                int found = next >= 0 ? _grid.CountryAt(next) : own;
                if (found == other || (other == AnyOther && found != own && found != 0))
                {
                    return true;
                }
            }

            return false;
        }

        private Vector2 Shore(Vector2 city)
        {
            return Sea(city, CityGap * 2f, out Vector2 sea) ? Vector2.Lerp(city, sea, EdgeShare(city, sea)) : city;
        }

        private float EdgeShare(Vector2 land, Vector2 sea)
        {
            float low = 0f;
            float high = 1f;
            for (int step = 0; step < 8; step++)
            {
                float middle = (low + high) * 0.5f;
                bool isLand = IsLand(Vector2.Lerp(land, sea, middle));
                low = isLand ? middle : low;
                high = isLand ? high : middle;
            }

            return low;
        }

        private Vector2 Highest(string provinceId, Vector2 near) =>
            Best(provinceId, near, spot => Rise(spot) - Mathf.Max(0f, TownGap - Vector2.Distance(spot, near)) * TallScore);

        private float Rise(Vector2 spot) => IsDry(spot) ? _map.Surface.HeightAt(spot.x, spot.y) * TallScore : 0f;

        private Vector2 Field(string provinceId, Vector2 near) =>
            Best(provinceId, near, spot => Vector2.Distance(spot, near) > CityGap && IsDry(spot) ? 1f : 0f);

        private Vector2 Best(string provinceId, Vector2 near, Func<Vector2, float> score)
        {
            Vector2 best = near;
            float highest = float.MinValue;
            foreach (int cell in _layout.CellsOf(provinceId))
            {
                Vector2 spot = _grid.Center(cell);
                float value = score(spot) - Vector2.Distance(spot, near);
                if (value > highest)
                {
                    highest = value;
                    best = spot;
                }
            }

            return best;
        }
    }
}
