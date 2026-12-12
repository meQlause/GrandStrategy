using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.War
{
    internal sealed class OccupationIndex
    {
        private static readonly string[] Empty = Array.Empty<string>();

        private readonly Dictionary<string, List<string>> _held = new Dictionary<string, List<string>>();
        private readonly Dictionary<string, double> _lost = new Dictionary<string, double>();

        public OccupationIndex(TerritoryMap map)
        {
            foreach (string provinceId in map.Moved)
            {
                string home = map.Home(provinceId);
                string controller = map.Controller(provinceId);
                if (home != controller)
                {
                    Add(_held, controller, provinceId);
                    _lost[home] = _lost.GetValueOrDefault(home) + map.Province(provinceId).ResourceShare;
                }
            }
        }

        public IReadOnlyList<string> HeldBy(string countryId)
        {
            return _held.TryGetValue(countryId, out List<string>? provinces) ? provinces : Empty;
        }

        public double LostShare(string countryId)
        {
            return _lost.GetValueOrDefault(countryId);
        }

        private static void Add(Dictionary<string, List<string>> values, string countryId, string provinceId)
        {
            if (!values.TryGetValue(countryId, out List<string>? provinces))
            {
                provinces = new List<string>();
                values[countryId] = provinces;
            }

            provinces.Add(provinceId);
        }
    }
}
