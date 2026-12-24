using System.IO;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ProvinceLandLoader
    {
        private const string Owner = "province land";

        public static ProvinceLandRules Load(JToken? root)
        {
            if (root == null)
            {
                return ProvinceLandRules.None;
            }

            JToken level = Section(root, "development");
            JToken space = Section(root, "footprint");
            JToken pace = Section(root, "pace");
            var rules = new ProvinceLandRules
            {
                IsActive = true,
                IncomeLow = ContentCheck.Positive(level, "incomeLow", Owner),
                IncomeHigh = ContentCheck.Positive(level, "incomeHigh", Owner),
                IncomeWeight = ContentCheck.Fraction(level, "incomeWeight", Owner),
                EducationWeight = ContentCheck.Fraction(level, "educationWeight", Owner),
                HealthWeight = ContentCheck.Fraction(level, "healthWeight", Owner),
                TownShareLow = ContentCheck.Fraction(space, "townShareLow", Owner),
                TownShareHigh = ContentCheck.Fraction(space, "townShareHigh", Owner),
                SpaceGain = ContentCheck.Positive(space, "spaceGain", Owner),
                GrowPace = ContentCheck.Fraction(pace, "grow", Owner),
                FadePace = ContentCheck.Fraction(pace, "fade", Owner),
                Stage = CityStageLoader.Load(Section(root, "stage")),
                RuinStock = ContentCheck.Text(root, "ruinStock", Owner),
            };
            return rules.IncomeHigh > rules.IncomeLow
                ? rules
                : throw new InvalidDataException("province land needs incomeHigh above incomeLow");
        }

        private static JToken Section(JToken root, string key) =>
            root[key] ?? throw new InvalidDataException("province-land.json needs '" + key + "'");
    }
}
