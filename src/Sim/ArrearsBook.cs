using System.Collections.Generic;
using GS.Core;
using GS.Data;
using GS.Economy;

namespace GS.Sim
{
    internal sealed class ArrearsBook : Forkable
    {
        private readonly CollapseRules? _rules;
        private Dictionary<string, double> _levels = new Dictionary<string, double>();

        public ArrearsBook(CollapseRules? rules)
        {
            _rules = rules;
        }

        public double Level(string countryId) => _levels.GetValueOrDefault(countryId);

        public void Set(string countryId, double level) => _levels[countryId] = level;

        public ArrearsBook Fork(string countryId)
        {
            var copy = new ArrearsBook(_rules);
            if (_levels.TryGetValue(countryId, out double level))
            {
                copy._levels[countryId] = level;
            }

            return copy;
        }

        public PayStress Month(ModelSet models, Country country, CapitalFight? fight)
        {
            if (_rules == null)
            {
                return PayStress.None;
            }

            string id = country.CountryId;
            PayStress stress = models.Finance.Stress(id);
            double level = ArrearsRule.Next(Level(id), stress, _rules.Arrears);
            if (level > 0.0)
            {
                _levels[id] = level;
                CollapseEffects.Apply(models, country, _rules.Effects, fight);
            }

            return stress;
        }

        protected override void Rewire(ForkMap map) => _levels = map.Copy(_levels);
    }
}
