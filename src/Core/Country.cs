using System;
using System.Collections.Generic;
using System.Linq;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class Country : Forkable
    {
        private Dictionary<string, RecipeRun> _lastRuns = new Dictionary<string, RecipeRun>();
        private Dictionary<string, double> _poolUse = new Dictionary<string, double>();
        private Dictionary<string, double> _poolScale = new Dictionary<string, double>();

        public Country(string id, StockLedger ledger, Amounts capacities, IReadOnlyList<Province> provinces)
        {
            CountryId = id;
            Ledger = ledger;
            Capacities = capacities;
            Provinces = provinces;
            Identity = IdentityProfile.FromProvinces(provinces, id);
            Age = AgeStructure.Default.Clone();
            Modifiers = new ModifierSet();
            Coverage = new CoverageTracker();
        }

        private Country(Country source)
        {
            CountryId = source.CountryId;
            Ledger = source.Ledger.Clone();
            Capacities = source.Capacities;
            Provinces = source.Provinces;
            Identity = source.Identity;
            Age = source.Age.Clone();
            Modifiers = source.Modifiers.Clone();
            Coverage = source.Coverage.Clone();
            _lastRuns = new Dictionary<string, RecipeRun>(source._lastRuns);
            _poolUse = new Dictionary<string, double>(source._poolUse);
            _poolScale = new Dictionary<string, double>(source._poolScale);
        }

        public string CountryId { get; }

        public StockLedger Ledger { get; private set; }

        public Amounts Capacities { get; }

        public double Scale => Capacities.Values.Sum();

        public IReadOnlyList<Province> Provinces { get; }

        public IdentityProfile Identity { get; private set; }

        public AgeStructure Age { get; private set; }

        public ModifierSet Modifiers { get; private set; }

        public CoverageTracker Coverage { get; private set; }

        public IReadOnlyDictionary<string, RecipeRun> LastRuns => _lastRuns;

        public void UpdateIdentity(IdentityProfile identity)
        {
            Identity = identity ?? throw new ArgumentNullException(nameof(identity));
        }

        public void SetAge(AgeStructure age)
        {
            Age = (age ?? throw new ArgumentNullException(nameof(age))).Clone();
        }

        public Country Clone()
        {
            return new Country(this);
        }

        public void RecordUse(Allocation allocation)
        {
            Allocation checkedAllocation = allocation ?? throw new ArgumentNullException(nameof(allocation));
            foreach (KeyValuePair<string, double> total in checkedAllocation.Totals)
            {
                _poolUse[total.Key] = total.Value;
                _poolScale[total.Key] = checkedAllocation.PoolScale(total.Key);
            }
        }

        public double IdleShare(string stockId)
        {
            double scale = _poolScale.TryGetValue(stockId, out double factor) ? factor : 1.0;
            double pool = Ledger.Get(stockId) * scale;
            if (pool <= 0.0 || !_poolUse.TryGetValue(stockId, out double used))
            {
                return 0.0;
            }

            return Math.Max(0.0, pool - used) / pool;
        }

        public void Record(RecipeRun run)
        {
            RecipeRun checkedRun = run ?? throw new ArgumentNullException(nameof(run));
            _lastRuns[checkedRun.RecipeId] = checkedRun;
        }

        protected internal override void Rewire(ForkMap map)
        {
            _lastRuns = map.Copy(_lastRuns);
            _poolUse = map.Copy(_poolUse);
            _poolScale = map.Copy(_poolScale);
            Ledger = map.Fork(Ledger);
            Age = map.Fork(Age);
            Modifiers = map.Fork(Modifiers);
            Coverage = map.Fork(Coverage);
        }
    }
}
