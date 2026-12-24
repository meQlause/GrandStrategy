using System;
using System.Collections.Generic;
using System.Linq;
using Pair = System.ValueTuple<string, string>;

namespace GS.Core
{
    public sealed class DiplomacyBook : Forkable
    {
        private HashSet<Pair> _alliances = new HashSet<Pair>();
        private HashSet<Pair> _tradePacts = new HashSet<Pair>();
        private List<PactOffer> _offers = new List<PactOffer>();
        private Dictionary<Pair, int> _cooldowns = new Dictionary<Pair, int>();
        private Dictionary<Pair, int> _espionageCooldowns = new Dictionary<Pair, int>();

        public DiplomacyBook(BilateralRules? rules = null)
        {
            Rules = rules ?? BilateralRules.None;
            Organizations = new OrganizationBook(OrganizationRules.None, 0);
            Espionage = EspionageRules.None;
        }

        public DiplomacyBook(DiplomacyRules rules, long seed = 0)
        {
            DiplomacyRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            Rules = checkedRules.Bilateral;
            Organizations = new OrganizationBook(checkedRules.Organizations, seed);
            Espionage = checkedRules.Espionage;
        }

        private DiplomacyBook(BilateralRules rules, OrganizationBook organizations, EspionageRules espionage)
        {
            Rules = rules;
            Organizations = organizations;
            Espionage = espionage;
        }

        public BilateralRules Rules { get; }

        public OrganizationBook Organizations { get; private set; }

        public EspionageRules Espionage { get; }

        public IReadOnlyList<PactOffer> Offers => _offers;

        public bool HasAlliance(string first, string second) =>
            first != second && _alliances.Contains(DiplomacyBookOps.Key(first, second));

        public bool HasTradePact(string first, string second) =>
            first != second && _tradePacts.Contains(DiplomacyBookOps.Key(first, second));

        public IReadOnlyList<string> AlliesOf(string countryId) => DiplomacyBookOps.PartnersOf(_alliances, countryId);

        public IReadOnlyList<string> TradePartnersOf(string countryId) =>
            DiplomacyBookOps.PartnersOf(_tradePacts, countryId);

        public void AddAlliance(string first, string second)
        {
            if (first != second)
            {
                _alliances.Add(DiplomacyBookOps.Key(first, second));
            }
        }

        public bool RemoveAlliance(string first, string second) =>
            first != second && _alliances.Remove(DiplomacyBookOps.Key(first, second));

        public void AddTradePact(string first, string second)
        {
            if (first != second)
            {
                _tradePacts.Add(DiplomacyBookOps.Key(first, second));
            }
        }

        public bool RemoveTradePact(string first, string second) =>
            first != second && _tradePacts.Remove(DiplomacyBookOps.Key(first, second));

        public void AddOffer(PactOffer offer)
        {
            PactOffer added = offer ?? throw new ArgumentNullException(nameof(offer));
            _offers.RemoveAll(item => DiplomacyBookOps.SameOffer(item, added));
            _offers.Add(added);
        }

        public bool RemoveOffer(string offerId) => _offers.RemoveAll(item => item.OfferId == offerId) > 0;

        public void ExpireOffers(int year) => _offers.RemoveAll(item => item.ExpiresYear <= year);

        public bool IsOnCooldown(string first, string second, int year)
        {
            Pair pair = DiplomacyBookOps.Key(first, second);
            return first != second && DiplomacyBookOps.IsCooling(_cooldowns, pair, year, Rules.ActionCooldownYears);
        }

        public void MarkCooldown(string first, string second, int year)
        {
            if (first != second)
            {
                _cooldowns[DiplomacyBookOps.Key(first, second)] = year;
            }
        }

        public bool IsEspionageOnCooldown(string actorId, string targetId, int year)
        {
            int span = Espionage.ActionCooldownYears;
            bool cooling = DiplomacyBookOps.IsCooling(_espionageCooldowns, (actorId, targetId), year, span);
            return actorId != targetId && cooling;
        }

        public void MarkEspionageCooldown(string actorId, string targetId, int year)
        {
            if (actorId != targetId)
            {
                _espionageCooldowns[(actorId, targetId)] = year;
            }
        }

        public void RemoveCountry(string countryId)
        {
            _alliances.RemoveWhere(pair => DiplomacyBookOps.Involves(pair, countryId));
            _tradePacts.RemoveWhere(pair => DiplomacyBookOps.Involves(pair, countryId));
            _offers.RemoveAll(offer => offer.ProposerId == countryId || offer.TargetId == countryId);
            DiplomacyBookOps.RemoveCountryCooldowns(_cooldowns, countryId);
            DiplomacyBookOps.RemoveCountryCooldowns(_espionageCooldowns, countryId);
            Organizations.RemoveCountry(countryId);
        }

        public DiplomacyBook Clone() => CopyWith(Organizations.Clone(), null);

        public DiplomacyBook ForkForForecast(ISet<string> activeIds)
        {
            ISet<string> active = activeIds ?? throw new ArgumentNullException(nameof(activeIds));
            return CopyWith(Organizations.ForkForForecast(active), active);
        }

        protected internal override void Rewire(ForkMap map)
        {
            _alliances = map.Copy(_alliances);
            _tradePacts = map.Copy(_tradePacts);
            _offers = map.Copy(_offers, list => list.ToList());
            _cooldowns = map.Copy(_cooldowns);
            _espionageCooldowns = map.Copy(_espionageCooldowns);
            Organizations = map.Fork(Organizations);
        }

        private DiplomacyBook CopyWith(OrganizationBook organizations, ISet<string>? active)
        {
            var copy = new DiplomacyBook(Rules, organizations, Espionage);
            DiplomacyBookOps.CopyPairs(_alliances, copy._alliances, active);
            DiplomacyBookOps.CopyPairs(_tradePacts, copy._tradePacts, active);
            IEnumerable<PactOffer> activeOffers =
                active == null ? _offers : _offers.Where(item => DiplomacyBookOps.IsActiveOffer(item, active));
            copy._offers.AddRange(activeOffers);
            DiplomacyBookOps.CopyCooldowns(_cooldowns, copy._cooldowns, active);
            DiplomacyBookOps.CopyCooldowns(_espionageCooldowns, copy._espionageCooldowns, active);
            return copy;
        }
    }
}
