using GS.Core;

namespace GS.Sim
{
    internal static class ForecastPlans
    {
        public static ForecastPlan For(ModelSet models, Country country, StreamKey key)
        {
            return For(models, country, key, MeanPopulation(models));
        }

        public static ForecastPlan For(ModelSet models, Country country, StreamKey key, double meanPopulation)
        {
            ForecastRules rules = Rules(models);
            int horizon = IsCoarse(models, country, meanPopulation)
                ? rules.Scale.Coarse.HorizonYears
                : rules.HorizonYears;
            return new ForecastPlan(key, horizon, ActivePartners.For(models, country.CountryId));
        }

        public static double MeanPopulation(ModelSet models)
        {
            string people = models.Content.World.Population.PopulationStockId;
            double total = 0.0;
            int count = 0;
            for (int index = 0; index < models.Countries.Count; index++)
            {
                Country item = models.Countries[index];
                if (models.IsLive(item.CountryId))
                {
                    total += item.Ledger.Get(people);
                    count++;
                }
            }

            return count > 0 ? total / count : 0.0;
        }

        public static bool IsCoarse(ModelSet models, Country country, double meanPopulation)
        {
            if (models.War.Book.IsAtWar(country.CountryId))
            {
                return false;
            }

            string people = models.Content.World.Population.PopulationStockId;
            return country.Ledger.Get(people) < Rules(models).Scale.Coarse.Share * meanPopulation;
        }

        private static ForecastRules Rules(ModelSet models)
        {
            return models.Content.World.Politics.Actors.Scoring.Forecast;
        }
    }
}
