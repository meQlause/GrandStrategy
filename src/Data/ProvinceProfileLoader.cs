using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using IdSet = System.Collections.Generic.ISet<string>;

namespace GS.Data
{
    internal static class ProvinceProfileLoader
    {
        private const string Owner = "province profile";

        public static ProvinceProfileRules Load(JToken? section, IdSet stocks, IdSet focuses, IdSet recipes)
        {
            if (section == null)
            {
                return ProvinceProfileRules.Inactive;
            }

            return new ProvinceProfileRules
            {
                IsActive = true,
                CoreThreshold = ContentCheck.Fraction(section, "coreThreshold", Owner),
                InitialAnnexIntegration = ContentCheck.Fraction(section, "initialAnnexIntegration", Owner),
                LevelThresholds = ReadThresholds(section, "levelThresholds", 5),
                IntegrationThresholds = ReadThresholds(section, "integrationThresholds", 3),
                EducationLevels = ReadNames(section, "educationLevels", 5),
                IncomeLevels = ReadNames(section, "incomeLevels", 5),
                HealthLevels = ReadNames(section, "healthLevels", 5),
                UrbanizationLevels = ReadNames(section, "urbanizationLevels", 5),
                YouthLevels = ReadNames(section, "youthLevels", 5),
                IntegrationStages = ReadNames(section, "integrationStages", 3),
                ClassWeights = ProfileSectionLoader.ReadDoubles(section["classWeights"], null),
                Classes = ReadClasses(section["classes"]),
                Health = ProfileSectionLoader.ReadHealth(section["health"], stocks),
                Education = ProfileSectionLoader.ReadEducation(section["education"], stocks, focuses, recipes),
                Income = ProfileSectionLoader.ReadIncome(section["income"]),
                Urbanization = ProfileSectionLoader.ReadUrbanization(section["urbanization"], focuses, recipes),
                Youth = ProfileSectionLoader.ReadYouth(section["youth"]),
                Recruit = ProfileSectionLoader.ReadRecruit(section["recruit"]),
            };
        }

        private static List<double> ReadThresholds(JToken section, string key, int expected)
        {
            var list = ContentCheck.Items(section, key).Select(item => item.Value<double>()).ToList();
            if (list.Count != expected)
            {
                throw new InvalidDataException(Owner + " needs " + expected + " items in '" + key + "'");
            }

            return list;
        }

        private static List<string> ReadNames(JToken section, string key, int expected)
        {
            var list = ContentCheck.Items(section, key).Select(item => item.Value<string>() ?? string.Empty).ToList();
            if (list.Count != expected || list.Any(string.IsNullOrWhiteSpace))
            {
                throw new InvalidDataException(Owner + " needs " + expected + " non-empty items in '" + key + "'");
            }

            return list;
        }

        private static List<ProvinceClassBand> ReadClasses(JToken? section)
        {
            JToken token = section ?? throw new InvalidDataException(Owner + " needs 'classes'");
            var list = new List<ProvinceClassBand>();
            foreach (JToken item in token.Children())
            {
                string id = ContentCheck.Text(item, "id", Owner);
                double min = ContentCheck.Fraction(item, "min", id);
                list.Add(new ProvinceClassBand(id, min));
            }

            if (list.Count == 0)
            {
                throw new InvalidDataException(Owner + " needs non-empty 'classes'");
            }

            return list.OrderBy(item => item.Min).ToList();
        }
    }
}
