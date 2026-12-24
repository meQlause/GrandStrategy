using System;
using System.Collections.Generic;

namespace GS.Land
{
    public sealed class LandPlan
    {
        private const double BuiltTop = 255.0;

        private readonly SpreadRules _rules;
        private readonly SpreadField _field;

        public LandPlan(LandSurvey survey, SpreadRules rules, IReadOnlyList<TownSite> cities, long seed)
        {
            Survey = survey ?? throw new ArgumentNullException(nameof(survey));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _field = new SpreadField(survey, rules, seed);
            SeedReal(cities ?? throw new ArgumentNullException(nameof(cities)));
            _field.Spread();
            var sites = new List<TownSite>(cities);
            foreach (TownSite town in new TownFinder(survey, rules, seed).Find(_field))
            {
                _field.Seed(town.Cell, town.Birth);
                sites.Add(town);
            }

            _field.Spread();
            Sites = sites;
        }

        public LandSurvey Survey { get; }

        public IReadOnlyList<TownSite> Sites { get; }

        public double CostAt(int cell) => _field.IsProtected(cell) ? _rules.MaxCost : _field.CostAt(cell);

        public LandOrder OrderFor(int provinceCount) => new LandOrder(Survey, _field, provinceCount);

        public ushort[] Encode()
        {
            var codes = new ushort[Survey.CellCount];
            for (int cell = 0; cell < codes.Length; cell++)
            {
                codes[cell] = (ushort)Math.Round(CostAt(cell) / _rules.MaxCost * ushort.MaxValue);
            }

            return codes;
        }

        private void SeedReal(IReadOnlyList<TownSite> cities)
        {
            for (int cell = 0; cell < Survey.CellCount; cell++)
            {
                int built = Survey.BuiltAt(cell);
                if (built >= _rules.BuiltFrom)
                {
                    _field.Seed(cell, _rules.BuiltDelay * (1.0 - Math.Sqrt(built / BuiltTop)));
                }
            }

            foreach (TownSite city in cities)
            {
                _field.Seed(city.Cell, city.Birth);
            }
        }
    }
}
