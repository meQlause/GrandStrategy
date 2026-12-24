using System;
using System.Collections.Generic;
using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal sealed class FrontSide
    {
        private readonly WarField _field;
        private readonly Country _country;
        private readonly QualityLevel _quality;
        private readonly double _troopWeeks;
        private readonly double _occupationShare;
        private readonly double _split;

        public FrontSide(WarField field, string countryId, string enemyId, double weeks)
        {
            _field = field;
            _country = field.Countries[countryId];
            _quality = field.Quality(countryId);
            Border = FrontLine.Border(field.Map, countryId, enemyId);
            _troopWeeks =
                _country.Ledger.Get(field.Rules.Stocks.TroopsId)
                * weeks
                * TechScale.Read(_country, TechTargets.SupplyNeed);
            double supply = Supply.Ratio(_country.Ledger, field.Rules, _troopWeeks);
            _split = 1.0 / Math.Max(1, field.Book.CountFronts(countryId));
            Ratio = _country.Modifiers.Resolve(MilitaryKeys.SupplyAccess, supply);
            _occupationShare =
                OccupationModifiers.LostShare(field.Map, countryId)
                + OccupationModifiers.HeldShare(field.Map, countryId);
        }

        public string CountryId => _country.CountryId;

        public IReadOnlyList<string> Border { get; }

        public double Ratio { get; }

        public double Strength
        {
            get
            {
                double factor = Supply.Factor(Ratio, _field.Rules) * _field.TechOf(_country.CountryId);
                return _split * ForceRule.EffectiveStrength(_country, _field.Rules, _quality, factor);
            }
        }

        public double Defence => FrontLine.Defence(_field.Map, _field.Rules.Combat.Battle, Border);

        public void Spend(double losses, double weeks)
        {
            WarRules rules = _field.Rules;
            Supply.Consume(_country.Ledger, rules, _troopWeeks * _split);
            ForceRule.Wear(_country.Ledger, rules, _quality, weeks * _split);
            double hurt = losses * TechScale.Read(_country, TechTargets.Losses);
            double fallen = _country.Ledger.Remove(rules.Stocks.TroopsId, hurt);
            var strain = new WarStrain(fallen, _occupationShare, weeks);
            ExhaustionRule.Accrue(_country.Ledger, rules.Terms.Exhaustion, _field.PopulationId, strain);
        }

        public void Strain(double weeks)
        {
            ExhaustionRules rules = _field.Rules.Terms.Exhaustion;
            var strain = new WarStrain(0.0, _occupationShare, weeks);
            ExhaustionRule.Accrue(_country.Ledger, rules, _field.PopulationId, strain);
        }
    }
}
