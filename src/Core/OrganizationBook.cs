using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed partial class OrganizationBook : Forkable
    {
        private readonly long _seed;
        private List<Organization> _organizations = new List<Organization>();
        private Dictionary<string, int> _cooldowns = new Dictionary<string, int>(StringComparer.Ordinal);
        private int _nextSequence = 1;

        public OrganizationBook(OrganizationRules? rules = null, long seed = 0)
        {
            Rules = rules ?? OrganizationRules.None;
            _seed = seed;
            OrganizationBookOps.SeedInitial(Rules, _organizations);
        }

        public event EventHandler<OrganizationDissolvedEventArgs>? OrganizationDissolved;

        public OrganizationRules Rules { get; }

        public IReadOnlyList<Organization> All => _organizations;

        public Organization? Find(string organizationId)
        {
            return _organizations.FirstOrDefault(item => item.OrganizationId == organizationId);
        }

        public IReadOnlyList<Organization> ForCountry(string countryId)
        {
            return _organizations.Where(item => item.Contains(countryId)).ToList();
        }

        public bool IsOnCooldown(string countryId, int year)
        {
            return _cooldowns.TryGetValue(countryId, out int marked) && year < marked + Rules.ActionCooldownYears;
        }

        public void MarkCooldown(string countryId, int year)
        {
            if (!string.IsNullOrWhiteSpace(countryId))
            {
                _cooldowns[countryId] = year;
            }
        }

        public Organization? Create(string founderId, string partnerId, string typeId, int year)
        {
            if (!CanCreate(founderId, partnerId, typeId))
            {
                return null;
            }

            string id = NextUniqueId(typeId);
            var used = new HashSet<string>(_organizations.Select(item => item.Name), StringComparer.OrdinalIgnoreCase);
            string name = new OrganizationNamer(Rules.ProceduralNaming, _seed).NextName(typeId, _nextSequence, used);
            _nextSequence++;
            var created = new Organization(id, name, typeId, year);
            created.AddMember(founderId);
            created.AddMember(partnerId);
            _organizations.Add(created);
            return created;
        }

        public bool Join(string organizationId, string countryId)
        {
            Organization? found = Find(organizationId);
            OrganizationTypeRule? type = found == null ? null : Rules.TypeOf(found.TypeId);
            if (found == null || type == null || found.Contains(countryId))
            {
                return false;
            }

            if (found.Members.Count >= type.MaxMembers || ForCountry(countryId).Count >= Rules.MaxPerCountry)
            {
                return false;
            }

            return found.AddMember(countryId);
        }

        public bool Leave(string organizationId, string countryId)
        {
            Organization? found = Find(organizationId);
            if (found == null || !found.RemoveMember(countryId))
            {
                return false;
            }

            DissolveSmall(countryId);
            return true;
        }

        public int DissolveSmall() => DissolveSmall(null);

        public void RemoveCountry(string countryId)
        {
            for (int index = 0; index < _organizations.Count; index++)
            {
                _organizations[index].RemoveMember(countryId);
            }

            DissolveSmall(countryId);
            _cooldowns.Remove(countryId);
        }

        public double DuesShare(string countryId) => OrganizationBookOps.DuesShare(this, countryId);

        public (double LinkDiscount, double TariffDiscount) BestTradeDiscounts(string first, string second) =>
            OrganizationBookOps.Discounts(this, first, second);

        public bool HasSharedDefense(string first, string second) =>
            OrganizationBookOps.HasSharedDefense(this, first, second);

        public OrganizationBook Clone() => CopyWith(null);

        public OrganizationBook ForkForForecast(ISet<string> activeIds)
        {
            return CopyWith(activeIds ?? throw new ArgumentNullException(nameof(activeIds)));
        }

        private OrganizationBook CopyWith(ISet<string>? activeIds)
        {
            var result = new OrganizationBook(Rules, _seed);
            result._organizations.Clear();
            result._nextSequence = _nextSequence;
            foreach (Organization org in _organizations)
            {
                OrganizationBookOps.CopyOrganization(org, result._organizations, activeIds);
            }

            result.DissolveSmall();
            IEnumerable<KeyValuePair<string, int>> entries =
                activeIds == null ? _cooldowns : _cooldowns.Where(item => activeIds.Contains(item.Key));
            foreach (KeyValuePair<string, int> entry in entries)
            {
                result._cooldowns[entry.Key] = entry.Value;
            }

            return result;
        }

        private bool CanCreate(string founderId, string partnerId, string typeId)
        {
            if (!Rules.IsActive || string.IsNullOrWhiteSpace(founderId) || string.IsNullOrWhiteSpace(partnerId))
            {
                return false;
            }

            OrganizationTypeRule? type = Rules.TypeOf(typeId);
            bool validType = founderId != partnerId && type != null && type.MaxMembers >= 2;
            bool underCaps =
                _organizations.Count < Rules.MaxTotal
                && ForCountry(founderId).Count < Rules.MaxPerCountry
                && ForCountry(partnerId).Count < Rules.MaxPerCountry;
            return validType && underCaps;
        }

        private string NextUniqueId(string typeId)
        {
            string candidate = typeId + ":" + _nextSequence;
            while (Find(candidate) != null)
            {
                _nextSequence++;
                candidate = typeId + ":" + _nextSequence;
            }

            return candidate;
        }

        private bool IsTooSmall(Organization item)
        {
            OrganizationTypeRule? type = Rules.TypeOf(item.TypeId);
            int minimum = type == null ? 1 : type.MinMembers;
            return item.Members.Count < minimum;
        }

        private int DissolveSmall(string? triggerId)
        {
            if (OrganizationDissolved == null)
            {
                return _organizations.RemoveAll(IsTooSmall);
            }

            List<Organization> dissolved = _organizations.Where(IsTooSmall).ToList();
            foreach (Organization organization in dissolved)
            {
                _organizations.Remove(organization);
                OrganizationDissolved?.Invoke(this, new OrganizationDissolvedEventArgs(organization, triggerId));
            }

            return dissolved.Count;
        }
    }
}
