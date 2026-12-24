using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class SettlementLoader
    {
        private const string Owner = "war settlement";

        public static SettlementRules Load(JToken root)
        {
            JToken? section = root["settlement"];
            if (section == null)
            {
                return SettlementRules.None;
            }

            int truce = ContentCheck.Count(section, "truceYears", Owner);
            int defeats = ContentCheck.Count(section, "defeatsToAnnex", Owner);
            double influence = ContentCheck.Fraction(section, "influence", Owner);
            JToken occupation = section["occupation"] ?? throw new InvalidDataException(Owner + " needs 'occupation'");
            return new SettlementRules(truce, defeats, influence, Occupation(occupation));
        }

        private static PostwarRules Occupation(JToken section)
        {
            const string Source = Owner + " occupation";
            int years = ContentCheck.Count(section, "years", Source);
            double income = ContentCheck.Fraction(section, "incomeShare", Source);
            double cost = ContentCheck.Fraction(section, "garrisonCost", Source);
            double troops = ContentCheck.Positive(section, "troopsPerPerson", Source);
            var garrison = new GarrisonRules(cost, troops, ContentCheck.Fraction(section, "garrisonHold", Source));
            double resistance = ContentCheck.Fraction(section, "resistancePerYear", Source);
            return new PostwarRules(years, income, garrison, resistance);
        }
    }
}
