using System.Collections.Generic;
using GS.Core;
using GS.Data;
using Profile = GS.Sim.ProvinceProfileValues;

namespace GS.Sim
{
    internal sealed class ProvinceIntegrationBook
    {
        private readonly ProvinceLifeRules _rules;
        private readonly Dictionary<string, string> _policies = new Dictionary<string, string>();
        private readonly Dictionary<string, int> _annexedYear = new Dictionary<string, int>();
        private readonly Dictionary<string, string> _owners = new Dictionary<string, string>();
        private readonly Dictionary<string, Profile> _profiles = new Dictionary<string, Profile>();

        public ProvinceIntegrationBook(ProvinceLifeRules rules, IReadOnlyDictionary<string, Country> homes)
        {
            _rules = rules;
            foreach (Country country in homes.Values)
            {
                foreach (Province province in country.Provinces)
                {
                    string id = province.ProvinceId;
                    _owners[id] = country.CountryId;
                    _profiles[id] = ProvinceProfileStep.Initial(province, rules.Profile);
                }
            }
        }

        private ProvinceIntegrationBook(ProvinceIntegrationBook source, IEnumerable<string> activeProvinces)
        {
            _rules = source._rules;
            foreach (string id in activeProvinces)
            {
                if (source._policies.TryGetValue(id, out string? policy))
                {
                    _policies[id] = policy;
                }

                if (source._annexedYear.TryGetValue(id, out int year))
                {
                    _annexedYear[id] = year;
                }

                if (source._owners.TryGetValue(id, out string? owner))
                {
                    _owners[id] = owner;
                }

                if (source._profiles.TryGetValue(id, out Profile? profile))
                {
                    _profiles[id] = profile.Clone();
                }
            }
        }

        public ProvinceProfileRules ProfileRules => _rules.Profile;

        public ProvinceIntegrationBook Fork(IEnumerable<string> activeProvinces) =>
            new ProvinceIntegrationBook(this, activeProvinces);

        public Profile? ProfileOf(string provinceId) => _profiles.GetValueOrDefault(provinceId);

        public string ReadPolicy(string provinceId) =>
            _policies.GetValueOrDefault(provinceId, IntegrationPolicyRule.Default.PolicyId);

        public IntegrationPolicyRule PolicyOf(string provinceId) => _rules.IntegrationPolicy(ReadPolicy(provinceId));

        public void SetPolicy(string provinceId, string policyId)
        {
            if (policyId == IntegrationPolicyRule.Default.PolicyId)
            {
                _policies.Remove(provinceId);
                return;
            }

            _policies[provinceId] = policyId;
        }

        public void OnAnnexed(IEnumerable<string> provinceIds, string toId, int year)
        {
            foreach (string id in provinceIds)
            {
                _owners[id] = toId;
                _annexedYear[id] = year;
                _policies.Remove(id);
                if (_profiles.TryGetValue(id, out Profile? profile))
                {
                    profile.Integration = _rules.Profile.InitialAnnexIntegration;
                }
            }
        }

        public void EstablishCore(IEnumerable<string> provinceIds, string ownerId)
        {
            foreach (string id in provinceIds)
            {
                _owners[id] = ownerId;
                _annexedYear.Remove(id);
                _policies.Remove(id);
                if (_profiles.TryGetValue(id, out Profile? profile))
                {
                    profile.Integration = 1.0;
                }
            }
        }

        public bool IsCore(string provinceId)
        {
            return _rules.Profile.IsActive
                && _profiles.TryGetValue(provinceId, out Profile? profile)
                && profile.Integration >= _rules.Profile.CoreThreshold;
        }

        public bool IsForeignAnnexed(string provinceId, TerritoryMap map, string ownerId)
        {
            SyncOwner(provinceId, map);
            return map.Home(provinceId) != ownerId && !IsCore(provinceId);
        }

        public bool InAnnexGrace(string provinceId, int year, int graceYears)
        {
            return graceYears > 0 && _annexedYear.TryGetValue(provinceId, out int since) && (year - since) < graceYears;
        }

        public double Upkeep(string countryId, TerritoryMap map)
        {
            double total = 0.0;
            foreach (string id in map.HeldBy(countryId))
            {
                total += PolicyOf(id).CapitalUpkeep;
            }

            return total;
        }

        public void UpdateYearly(IReadOnlyList<ProvinceSample> open, Country country)
        {
            if (!_rules.Profile.IsActive)
            {
                return;
            }

            for (int index = 0; index < open.Count; index++)
            {
                ProvinceSample sample = open[index];
                string id = sample.ProvinceId;
                if (!_profiles.TryGetValue(id, out Profile? current))
                {
                    continue;
                }

                sample.PolicyId = ReadPolicy(id);
                Profile next = ProvinceProfileStep.Update(sample, country, current, _rules);
                _profiles[id] = next;
                if (next.Integration >= _rules.Profile.CoreThreshold)
                {
                    _policies.Remove(id);
                }
            }
        }

        public ProvinceProfileReading? ReadProfile(string provinceId)
        {
            return _profiles.TryGetValue(provinceId, out Profile? values)
                ? ProvinceProfileStep.Read(provinceId, ReadPolicy(provinceId), values, _rules.Profile)
                : null;
        }

        private void SyncOwner(string provinceId, TerritoryMap map)
        {
            string actual = map.Owner(provinceId);
            if (!_owners.TryGetValue(provinceId, out string? recorded) || recorded == actual)
            {
                return;
            }

            _owners[provinceId] = actual;
            _policies.Remove(provinceId);
            bool isHome = actual == map.Home(provinceId);
            if (isHome)
            {
                _annexedYear.Remove(provinceId);
            }
            else
            {
                _annexedYear[provinceId] = TickScheduler.StartYear;
            }

            if (_profiles.TryGetValue(provinceId, out Profile? profile))
            {
                profile.Integration = isHome ? 1.0 : _rules.Profile.InitialAnnexIntegration;
            }
        }
    }
}
