using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LinkGraph
    {
        private readonly List<CityLink> _links = new List<CityLink>();
        private readonly IReadOnlyList<WorldCityEntry> _cities;
        private readonly IReadOnlyList<Vector3> _positions;

        public LinkGraph(IReadOnlyList<WorldCityEntry> cities, IReadOnlyList<Vector3> positions, MapAssetsConfig config)
        {
            _cities = cities;
            _positions = positions;
            var byCountry = new Dictionary<string, List<int>>();
            for (int index = 0; index < cities.Count; index++)
            {
                if (!byCountry.TryGetValue(cities[index].countryId, out List<int> list))
                {
                    list = new List<int>();
                    byCountry[cities[index].countryId] = list;
                }

                list.Add(index);
            }

            foreach (KeyValuePair<string, List<int>> item in byCountry)
            {
                BuildCountry(item.Value, config);
            }
        }

        public IReadOnlyList<CityLink> Links => _links;

        private void BuildCountry(List<int> members, MapAssetsConfig config)
        {
            members.Sort((left, right) => Weight(_cities[right]).CompareTo(Weight(_cities[left])));
            int count = Mathf.Min(members.Count, config.linkCities);
            var joined = new List<int> { members[0] };
            var country = new List<CityLink>();
            while (joined.Count < count)
            {
                CityLink link = NearestOutside(members, joined, count);
                country.Add(link);
            }

            country.RemoveAll(link => link.Length < config.linkMinLength);
            country.Sort((left, right) => right.Importance.CompareTo(left.Importance));
            for (int rank = 0; rank < country.Count; rank++)
            {
                country[rank].Rank = rank;
            }

            _links.AddRange(country);
        }

        private CityLink NearestOutside(List<int> members, List<int> joined, int count)
        {
            float best = float.MaxValue;
            int from = 0;
            int target = 0;
            for (int other = 1; other < count; other++)
            {
                int candidate = members[other];
                if (joined.Contains(candidate))
                {
                    continue;
                }

                foreach (int inside in joined)
                {
                    float distance = (_positions[inside] - _positions[candidate]).sqrMagnitude;
                    if (distance < best)
                    {
                        best = distance;
                        from = inside;
                        target = candidate;
                    }
                }
            }

            joined.Add(target);
            float importance = Weight(_cities[from]) + Weight(_cities[target]) - Mathf.Sqrt(best) * 0.001f;
            return new CityLink(_cities[from].countryId, _positions[from], _positions[target], importance);
        }

        private static float Weight(WorldCityEntry city)
        {
            return city.tier + (city.capital ? 0.5f : 0f);
        }
    }
}
