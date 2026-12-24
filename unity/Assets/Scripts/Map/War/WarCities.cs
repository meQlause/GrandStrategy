using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarCities
    {
        private readonly Dictionary<string, List<(Vector2 Spot, int Tier)>> _byCountry =
            new Dictionary<string, List<(Vector2 Spot, int Tier)>>();

        private readonly WorldIdTable _table;

        public WarCities(WorldIdTable table)
        {
            _table = table;
            foreach (WorldCityEntry city in WorldCityTable.Load())
            {
                if (!_byCountry.TryGetValue(city.countryId, out List<(Vector2 Spot, int Tier)> list))
                {
                    list = new List<(Vector2 Spot, int Tier)>();
                    _byCountry[city.countryId] = list;
                }

                list.Add((Place(city.uvX, city.uvY), city.tier + (city.capital ? 1 : 0)));
            }
        }

        public Vector2 Staging(string countryId, Vector2 front, WarArrowConfig config)
        {
            Vector2 best = Home(countryId, front);
            float lowest = float.MaxValue;
            foreach ((Vector2 spot, int tier) in CitiesOf(countryId))
            {
                float gap = Vector2.Distance(spot, front);
                float cost = Mathf.Abs(gap - config.stagingIdeal) - tier * 0.15f;
                if (gap > config.stagingMin && cost < lowest)
                {
                    lowest = cost;
                    best = spot;
                }
            }

            return best;
        }

        public Vector2 Target(string countryId, Vector2 front, int seed)
        {
            List<(Vector2 Spot, int Tier)> cities = CitiesOf(countryId);
            if (cities.Count == 0)
            {
                return Home(countryId, front);
            }

            int first = (int)(PropHash.Unit(seed, 7, 41) * cities.Count);
            Vector2 best = cities[first % cities.Count].Spot;
            for (int index = 0; index < 3; index++)
            {
                Vector2 other = cities[(first + index * 7) % cities.Count].Spot;
                best = Vector2.Distance(other, front) < Vector2.Distance(best, front) ? other : best;
            }

            return best;
        }

        public List<(Vector2 Spot, int Tier)> CitiesOf(string countryId)
        {
            if (!_byCountry.TryGetValue(countryId, out List<(Vector2 Spot, int Tier)> list))
            {
                list = new List<(Vector2 Spot, int Tier)>();
                _byCountry[countryId] = list;
            }

            return list;
        }

        public Vector2 HomeOf(string countryId) => Home(countryId, Vector2.zero);

        private Vector2 Home(string countryId, Vector2 fallback) =>
            _table.TryById(countryId, out WorldCountryEntry entry) ? Place(entry.uvX, entry.uvY) : fallback;

        private static Vector2 Place(float uvX, float uvY) =>
            new Vector2((uvX - 0.5f) * WorldMap25D.MapWidth, (uvY - 0.5f) * WorldMap25D.MapHeight);
    }
}
