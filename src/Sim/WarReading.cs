using System.Linq;
using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal static class WarReading
    {
        public static CountryWar Read(WarField field, string countryId)
        {
            TerritoryMap map = field.Map;
            if (!field.Rules.IsActive)
            {
                return new CountryWar(string.Empty, 0.0, 1.0) { Held = map.HeldBy(countryId).Count() };
            }

            WarRules rules = field.Rules;
            Country country = field.Countries[countryId];
            StockLedger ledger = country.Ledger;
            double cover = Supply.Ratio(ledger, rules, ledger.Get(rules.Stocks.TroopsId));
            double ratio = country.Modifiers.Resolve(MilitaryKeys.SupplyAccess, cover);
            double factor = Supply.Factor(ratio, rules) * field.TechOf(countryId);
            double power = ForceRule.Strength(ledger, rules, field.Quality(countryId), factor);
            string enemy = field.Book.FrontOf(countryId)?.Other(countryId) ?? string.Empty;
            return new CountryWar(enemy, power, ratio)
            {
                Held = map.HeldBy(countryId).Count(),
                Territory = map.Share(countryId),
                OccupierId = field.Book.Postwar.Find(countryId)?.OccupierId ?? string.Empty,
            };
        }
    }
}
