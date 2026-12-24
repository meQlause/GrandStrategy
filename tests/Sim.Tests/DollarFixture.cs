using System.Collections.Generic;
using System.IO;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;

namespace GS.Tests.Sim
{
    internal static class DollarFixture
    {
        public static ContentSet Content() =>
            ContentLoader.Load(Path.Combine(DataDirectory.Find(), "..", "world2000_subset"));

        public static ModelSet Models(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }

        public static void CloseBooks(ModelSet models)
        {
            foreach (Country country in models.Countries)
            {
                foreach (KeyValuePair<string, double> capacity in country.Capacities)
                {
                    country.Record(new RecipeRun(capacity.Key, capacity.Value, null));
                }

                models.Finance.BeginMonth(country);
                models.Finance.CloseYear(country);
            }
        }

        public static Simulation Run(ContentSet content, long weeks)
        {
            var sim = new Simulation(content, 7);
            sim.SetPlayerCountry("idn");
            sim.RunWeeks(weeks);
            return sim;
        }
    }
}
