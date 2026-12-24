using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class GrowthLoader
    {
        public static GrowthRules Load(JToken? root, ISet<string> countryIds)
        {
            if (root == null)
            {
                return GrowthRules.None;
            }

            JToken frontier = Section(root, "frontier");
            JToken catchUp = Section(root, "catchUp");
            double income = ContentCheck.Positive(frontier, "incomePerCapita", "growth");
            double yearly = ContentCheck.Fraction(frontier, "yearlyGrowth", "growth");
            double rate = ContentCheck.Fraction(catchUp, "rate", "growth");
            var pace = new GrowthPace(income, yearly, rate, ContentCheck.Positive(catchUp, "fadeYears", "growth"));
            var rules = new GrowthRules(pace, LoadPolicy(Section(root, "policy")), LoadShocks(Section(root, "shocks")));
            JToken start = Section(root, "start");
            Dictionary<string, double> incomes = Column(start, "income", countryIds);
            return rules.WithStart(incomes, Column(start, "momentum", countryIds), LoadSpills(root));
        }

        private static List<GrowthSpill> LoadSpills(JToken root)
        {
            var spills = new List<GrowthSpill>();
            foreach (JToken item in ContentCheck.Items(root, "spills"))
            {
                string target = ContentCheck.Text(item, "target", "growth spill");
                double elasticity = ContentCheck.Fraction(item, "elasticity", "growth spill");
                spills.Add(new GrowthSpill(target, elasticity, ContentCheck.Positive(item, "scale", "growth spill")));
            }

            return spills;
        }

        private static JToken Section(JToken root, string key) =>
            root[key] ?? throw new InvalidDataException("growth.json needs '" + key + "'");

        private static GrowthPolicy LoadPolicy(JToken section)
        {
            var known = new HashSet<string>(GrowthKeys.Drivers);
            var drivers = new List<GrowthDriver>();
            foreach (JToken item in ContentCheck.Items(section, "drivers"))
            {
                string id = ContentCheck.Text(item, "id", "growth driver");
                ContentCheck.Known(known, id, "growth driver");
                double weight = ContentCheck.Positive(item, "weight", "growth driver");
                drivers.Add(new GrowthDriver(id, weight, ContentCheck.Positive(item, "half", "growth driver")));
            }

            double gain = ContentCheck.Fraction(section, "gain", "growth policy");
            return new GrowthPolicy(drivers, gain, ContentCheck.Fraction(section, "reference", "growth policy"));
        }

        private static GrowthShocks LoadShocks(JToken section)
        {
            double war = ContentCheck.Fraction(section, "war", "growth shocks");
            double crisis = ContentCheck.Fraction(section, "crisis", "growth shocks");
            double min = ContentCheck.Number(section, "min", "growth shocks");
            double max = ContentCheck.Number(section, "max", "growth shocks");
            return max > min
                ? new GrowthShocks(war, crisis, min, max)
                : throw new InvalidDataException("growth shocks need min < max");
        }

        private static Dictionary<string, double> Column(JToken start, string key, ISet<string> countryIds)
        {
            JToken section = Section(start, key);
            return countryIds.ToDictionary(id => id, id => ContentCheck.Number(section, id, "growth " + key));
        }
    }
}
