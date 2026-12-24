using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;
using GS.Research;
using Incomes = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal sealed partial class ResearchStep
    {
        private readonly ResearchCatalog _catalog;
        private readonly long _seed;
        private readonly ResearchStep? _fallback;
        private readonly Dictionary<string, ResearchState> _states = new Dictionary<string, ResearchState>();
        private readonly HashSet<string> _breakthroughs = new HashSet<string>();
        private readonly Dictionary<string, int> _leaders = new Dictionary<string, int>();
        private Dictionary<string, double> _powers = new Dictionary<string, double>();
        private bool _powersShared;

        public ResearchStep(ResearchCatalog catalog, IEnumerable<string> ids, long seed, Incomes? incomes = null)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _seed = seed;
            Tech =
                catalog.Tech == null
                    ? null
                    : new TechDesk(catalog, catalog.Tech, seed, incomes ?? new Dictionary<string, double>());
            Board = Tech == null ? null : new TechBoard(Tech, this);
            foreach (string id in ids)
            {
                ResearchState state = ResearchState.ForCountry(seed, id);
                Tech?.Begin(state, id);
                _states[id] = state;
                _powers[id] = _catalog.Power(state);
            }
        }

        private ResearchStep(ResearchStep source, IEnumerable<string> activeIds)
        {
            _catalog = source._catalog;
            _seed = source._seed;
            _fallback = source._fallback ?? source;
            _powers = source._powers;
            _powersShared = true;
            Tech = source.Tech?.Fork();
            foreach (string id in activeIds.Where(source._states.ContainsKey))
            {
                _states[id] = source._states[id].Clone();
            }
        }

        public TechDesk? Tech { get; }

        public void PrepareParallel() => _powersShared = true;

        public ResearchStep Fork() => new ResearchStep(this, _states.Keys);

        public ResearchStep Fork(IReadOnlyList<string> activeIds) => new ResearchStep(this, activeIds);

        public void Register(string countryId, string parentId, double inherit)
        {
            if (!_states.ContainsKey(countryId))
            {
                ResearchState state = ResearchState.ForCountry(_seed, countryId);
                if (_states.TryGetValue(parentId, out ResearchState? parent))
                {
                    Inherit(state, parent, inherit);
                }

                _states[countryId] = state;
                SetPower(countryId, _catalog.Power(state));
            }
        }

        public void UpdateBrainDrain(IReadOnlyList<Country> live, ModelSet models) =>
            BrainDrainStep.Update(live, _states, _catalog, models);

        public double BrainDrain(string countryId) => TryState(countryId, out var state) ? state!.Abroad : 0.0;

        public void Month(IReadOnlyList<Country> countries, FinanceModel? finance = null, AiRules? aiRules = null)
        {
            _breakthroughs.Clear();
            ResearchLinks links = _catalog.Links;
            Dictionary<string, int> leaders = OpenMonth(countries);
            double periodShare = 1.0 / TickScheduler.MonthsPerYear;
            foreach (Country country in countries)
            {
                int level = BudgetLevel(country.CountryId, links.BudgetLevel, finance);
                double yearly = _catalog.Tuning.Budget(level, country.Ledger.Get(links.MoneyStock));
                double spent = country.Ledger.Remove(links.MoneyStock, yearly * periodShare);
                double factor = ResearchFactor(country.CountryId, finance);
                double orgScale = country.Modifiers.Resolve(DiplomacyKeys.ResearchTarget, 1.0);
                double educated = country.Ledger.Get(links.EducatedStock) * factor * orgScale;
                ResearchState state = _states[country.CountryId];
                double boost = AiStep.ResearchBoost(country, state, _catalog, aiRules);
                var input = new ResearchInput(educated, spent, state.Abroad, periodShare).WithCompute(boost);
                Discover(country, state, input, leaders);
            }
        }

        public bool HasBreakthrough(string countryId) => _breakthroughs.Contains(countryId);

        public void StealKnowledge(string thiefId, string targetId, double fraction)
        {
            if (fraction <= 0.0 || !TryState(thiefId, out var thief) || !TryState(targetId, out var target))
            {
                return;
            }

            if (Tech != null)
            {
                Tech.Engine.Steal(thief!, target!, fraction);
                return;
            }

            if (ResearchVariantChooser.Steal(_catalog, thief!, target!, fraction))
            {
                SetPower(thiefId, _catalog.Power(thief!));
            }
        }

        public ResearchState State(string countryId) => _states[countryId];

        public double Progress(string id) => TryState(id, out var state) ? _catalog.Progress(state!) : 0.0;

        public double Knowledge(string id) => TryState(id, out var state) ? _catalog.Knowledge(state!) : 0.0;

        public IReadOnlyDictionary<string, double> Powers() => _powers;

        public IReadOnlyDictionary<string, int> Tiers(string countryId) =>
            _catalog.Branches.ToDictionary(branch => branch.BranchId, branch => branch.Tier(_states[countryId]));

        public double Attribute(string countryId, string branchId, string axis)
        {
            ResearchBranch? branch = _catalog.Branch(branchId);
            if (branch == null)
            {
                return 0.0;
            }

            if (_states.TryGetValue(countryId, out ResearchState? state))
            {
                return branch.Attribute(axis, state);
            }

            return TryState(countryId, out ResearchState? shared) ? branch.ReadAttribute(axis, shared!) : 0.0;
        }

        public int Tier(string countryId, string branchId) =>
            TryState(countryId, out ResearchState? state) ? _catalog.Branch(branchId)?.Tier(state!) ?? 0 : 0;

        private static int BudgetLevel(string id, int fallback, FinanceModel? finance) =>
            finance != null && finance.Knows(id)
                ? finance.Policy(id).Steps.GetValueOrDefault(ResearchKeys.Budget, fallback)
                : fallback;

        private static double ResearchFactor(string id, FinanceModel? finance)
        {
            bool known = finance != null && finance.Knows(id);
            int step = known ? finance!.Policy(id).Steps.GetValueOrDefault(GovernanceKeys.Bureaucracy) : 0;
            return known ? finance!.Rules.Bureaucracy.ResearchFactor(step) : 1.0;
        }

        private void SetPower(string countryId, double power)
        {
            if (_powersShared)
            {
                _powers = new Dictionary<string, double>(_powers);
                _powersShared = false;
            }

            _powers[countryId] = power;
        }

        private bool TryState(string id, out ResearchState? state) =>
            _states.TryGetValue(id, out state) || (_fallback != null && _fallback.TryState(id, out state));
    }
}
