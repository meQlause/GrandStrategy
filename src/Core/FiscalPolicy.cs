using System;
using System.Collections.Generic;
using System.Linq;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Pair = System.Collections.Generic.KeyValuePair<string, double>;

namespace GS.Core
{
    public sealed class FiscalPolicy
    {
        public const string IncomeTax = "tax:income";
        public const string ConsumptionTax = "tax:consumption";
        public const string CorporateTax = "tax:corporate";
        public const string BudgetPrefix = "budget:";
        private const double NeutralCorporateLevel = 0.5;

        private readonly PolicyLevels _levels;
        private readonly Amounts _corporate;
        private readonly double _informal;

        public FiscalPolicy(PolicyLevels levels, Amounts corporate, double informal, double initialDebt)
        {
            _levels = levels ?? throw new ArgumentNullException(nameof(levels));
            _corporate = corporate;
            _informal = informal;
            InitialDebt = initialDebt;
            Taxes = new TaxRates(levels.Value(IncomeTax), levels.Value(ConsumptionTax), Scaled(levels), informal);
            var values = levels.Values();
            Budget = Pick(values, item => item.Key.StartsWith(BudgetPrefix, StringComparison.Ordinal))
                .ToDictionary(item => item.Key.Substring(BudgetPrefix.Length), item => item.Value);
            Trade = Pick(values, item => TradeKeys.IsTrade(item.Key))
                .ToDictionary(item => item.Key, item => item.Value);
        }

        public TaxRates Taxes { get; }

        public Amounts Budget { get; }

        public double InitialDebt { get; }

        public Amounts Trade { get; }

        public IReadOnlyDictionary<string, int> Steps => _levels.Steps;

        public IReadOnlyDictionary<string, int> StartSteps => _levels.Start;

        public double Lever(string target, double fallback) =>
            _levels.Steps.ContainsKey(target) ? _levels.Value(target) : fallback;

        public Amounts Levers()
        {
            return _levels.Values();
        }

        public FiscalPolicy With(IReadOnlyDictionary<string, int> changes)
        {
            return new FiscalPolicy(_levels.With(changes), _corporate, _informal, InitialDebt);
        }

        public FiscalPolicy WithDebt(double initialDebt)
        {
            return new FiscalPolicy(_levels, _corporate, _informal, initialDebt);
        }

        private static IEnumerable<Pair> Pick(Amounts values, Func<Pair, bool> keep)
        {
            return values.Where(keep);
        }

        private Amounts Scaled(PolicyLevels levels)
        {
            if (!levels.Ranges.ContainsKey(CorporateTax))
            {
                return _corporate;
            }

            double scale = levels.Value(CorporateTax) / NeutralCorporateLevel;
            return _corporate.ToDictionary(item => item.Key, item => Math.Min(1.0, item.Value * scale));
        }
    }
}
