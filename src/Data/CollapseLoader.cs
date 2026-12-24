using System.IO;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class CollapseLoader
    {
        private const string Owner = "collapse";

        public static CollapseRules? Load(JToken? root)
        {
            if (root == null)
            {
                return null;
            }

            JToken stages = Section(root, "stages");
            ArrearsRules arrears = LoadArrears(Section(root, "arrears"));
            ArrearsEffects effects = LoadEffects(Section(root, "effects"));
            var rules = new CollapseRules(arrears, effects, LoadRevolt(Section(root, "revolt")))
            {
                UnpaidArmy = ContentCheck.Fraction(stages, "unpaidArmy", Owner),
                RestlessRegions = ContentCheck.Fraction(stages, "restlessRegions", Owner),
                Breaking = ContentCheck.Fraction(stages, "breaking", Owner),
                Release = ContentCheck.Fraction(stages, "release", Owner),
            };
            bool isRising = rules.UnpaidArmy < rules.RestlessRegions && rules.RestlessRegions <= rules.Breaking;
            return isRising ? rules : throw new InvalidDataException(Owner + " stages must rise");
        }

        private static ArrearsRules LoadArrears(JToken section) =>
            new ArrearsRules
            {
                Tolerance = ContentCheck.Number(section, "tolerance", Owner),
                BrokenWeight = ContentCheck.Fraction(section, "brokenWeight", Owner),
                UnpaidWeight = ContentCheck.Fraction(section, "unpaidWeight", Owner),
                MaxGain = ContentCheck.Fraction(section, "maxGain", Owner),
                Leak = ContentCheck.Fraction(section, "leak", Owner),
                Recovery = ContentCheck.Fraction(section, "recovery", Owner),
            };

        private static ArrearsEffects LoadEffects(JToken section)
        {
            double from = ContentCheck.Fraction(section, "from", Owner);
            if (from >= 1.0)
            {
                throw new InvalidDataException(Owner + " effects need 'from' below 1");
            }

            return new ArrearsEffects
            {
                From = from,
                Stability = ContentCheck.Fraction(section, "stability", Owner),
                Morale = ContentCheck.Fraction(section, "morale", Owner),
                Desertion = ContentCheck.Fraction(section, "desertion", Owner),
                Separatism = ContentCheck.Fraction(section, "separatism", Owner),
            };
        }

        private static RevoltRules LoadRevolt(JToken section) =>
            new RevoltRules
            {
                MaxStability = ContentCheck.Fraction(section, "maxStability", Owner),
                TroopsPerPerson = ContentCheck.Positive(section, "troopsPerPerson", Owner),
                MinSeparatism = ContentCheck.Fraction(section, "minSeparatism", Owner),
                WarningMonths = ContentCheck.Count(section, "warningMonths", Owner),
                MaxFactions = ContentCheck.Count(section, "maxFactions", Owner),
                CooldownYears = ContentCheck.Count(section, "cooldownYears", Owner),
                CrisisWeeks = ContentCheck.Count(section, "crisisWeeks", Owner),
                RecogniseBelow = ContentCheck.Fraction(section, "recogniseBelow", Owner),
                Defection = ContentCheck.Fraction(section, "defection", Owner),
                MilitiaShare = ContentCheck.Fraction(section, "militiaShare", Owner),
                NewOrderTrust = ContentCheck.Fraction(section, "newOrderTrust", Owner),
                NewOrderStability = ContentCheck.Fraction(section, "newOrderStability", Owner),
            };

        private static JToken Section(JToken root, string key) =>
            root[key] ?? throw new InvalidDataException(Owner + " needs '" + key + "'");
    }
}
