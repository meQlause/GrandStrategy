using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Events;

namespace GS.Sim
{
    internal sealed class EventReach
    {
        private const string RegionPrefix = "region:";

        private readonly ModelSet _models;
        private readonly List<string> _countryIds;
        private readonly List<string> _provinceIds;
        private readonly HashSet<string> _provinceSet;

        public EventReach(ModelSet models)
        {
            _models = models;
            _countryIds = models.Countries.Select(country => country.CountryId).ToList();
            var provinces = models.Countries.SelectMany(country => country.Provinces);
            _provinceIds = provinces.Select(province => province.ProvinceId).ToList();
            _provinceSet = new HashSet<string>(_provinceIds);
        }

        public void Register(string countryId)
        {
            if (!_countryIds.Contains(countryId))
            {
                _countryIds.Add(countryId);
            }
        }

        public IReadOnlyList<string> Ids(EventScope scope)
        {
            switch (scope)
            {
                case EventScope.Province:
                    return _provinceIds;
                case EventScope.Country:
                    return _countryIds.Where(_models.IsLive).ToList();
                case EventScope.Regional:
                    return _countryIds.Where(_models.IsLive).Select(id => RegionPrefix + id).ToList();
                default:
                    return new List<string>();
            }
        }

        public bool IsProvince(string scopeId)
        {
            return _provinceSet.Contains(scopeId);
        }

        public string Chooser(string scopeId)
        {
            return Countries(scopeId)[0];
        }

        public IReadOnlyList<string> Countries(string scopeId)
        {
            if (IsProvince(scopeId))
            {
                return new List<string> { _models.War.Map.Controller(scopeId) };
            }

            if (!scopeId.StartsWith(RegionPrefix, StringComparison.Ordinal))
            {
                return new List<string> { scopeId };
            }

            string hub = scopeId.Substring(RegionPrefix.Length);
            var all = new List<string> { hub };
            all.AddRange(Neighbours(hub));
            return all;
        }

        private IEnumerable<string> Neighbours(string hub)
        {
            TerritoryMap map = _models.War.Map;
            return map.HeldBy(hub)
                .SelectMany(id => map.Province(id).NeighbourIds)
                .Select(map.Controller)
                .Where(other => other != hub)
                .Distinct()
                .OrderBy(other => other, StringComparer.Ordinal);
        }
    }
}
