using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;

namespace GS.Sim
{
    internal static class GrowthDrivers
    {
        public static double Read(ModelSet models, Country country, string driverId)
        {
            FinanceReading finance = models.Finance.Read(country.CountryId);
            double output = Math.Max(1e-9, finance.Output);
            switch (driverId)
            {
                case GrowthKeys.Schooling:
                case GrowthKeys.Infrastructure:
                case GrowthKeys.Capital:
                    return country.Ledger.Get(driverId) / output;
                case GrowthKeys.Stability:
                    return models.Society.Read(country.CountryId).Stability;
                case GrowthKeys.Integrity:
                    return 1.0 - Math.Min(1.0, country.Modifiers.Resolve(FinanceKeys.Leakage, 0.0));
                case GrowthKeys.Trade:
                    return Flow(models, country.CountryId) / output;
                default:
                    return Budget(models, country.CountryId);
            }
        }

        private static double Flow(ModelSet models, string countryId)
        {
            return models.Trade.Turnover(countryId);
        }

        private static double Budget(ModelSet models, string countryId)
        {
            return models.Finance.Policy(countryId).Steps.GetValueOrDefault(ResearchKeys.Budget);
        }
    }
}
