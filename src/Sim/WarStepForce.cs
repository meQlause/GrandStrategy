using System;
using System.Linq;
using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal sealed partial class WarStep
    {
        public double StrengthOf(Country country, StockLedger force, bool isLoyal)
        {
            double cover = Supply.Ratio(country.Ledger, Rules, force.Get(Rules.Stocks.TroopsId));
            double factor = Supply.Factor(cover, Rules) * _field.TechOf(country.CountryId);
            double morale = isLoyal ? country.Modifiers.Resolve(MilitaryKeys.QualityPower, 1.0) : 1.0;
            return ForceRule.Strength(force, Rules, _field.Quality(country.CountryId), factor * morale);
        }

        public double HoldOf(Country country, double troopsPerPerson)
        {
            double people = country.Ledger.Get(_field.PopulationId);
            double morale = country.Modifiers.Resolve(CollapseEffects.Loyalty, 1.0);
            double troops = country.Ledger.Get(Rules.Stocks.TroopsId) * morale;
            return people > 0.0 ? troops / Math.Max(1e-9, people * troopsPerPerson) : 1.0;
        }

        private void RunFronts(double weeks)
        {
            var bound = _field.Book.Fronts.Where(item => IsBoundFront(item, _field.Countries)).ToList();
            foreach (Front front in bound.Where(item => _field.Book.Fronts.Contains(item)))
            {
                FrontFight.Run(_field, front, weeks);
            }
        }
    }
}
