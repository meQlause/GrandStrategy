using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class CivilQualityLoader
    {
        public static CivilQualityRules Load(JToken root, FinanceReferences references)
        {
            JToken? section = root["civilQuality"];
            if (section == null)
            {
                return CivilQualityRules.None;
            }

            string target = ContentCheck.Text(section, "targetRecipe", "civilQuality");
            string schooling = ContentCheck.Text(section, "schoolingStock", "civilQuality");
            string capital = ContentCheck.Text(section, "capitalStock", "civilQuality");
            ContentCheck.Known(references.RecipeIds, target, "civilQuality");
            ContentCheck.Known(references.StockIds, schooling, "civilQuality");
            ContentCheck.Known(references.StockIds, capital, "civilQuality");
            double valueBonus = ContentCheck.Fraction(section, "valueBonus", "civilQuality");
            double schoolHalf = ContentCheck.Positive(section, "schoolingHalf", "civilQuality");
            double capitalHalf = ContentCheck.Positive(section, "capitalHalf", "civilQuality");
            double living =
                section["livingBonus"] == null ? 0.0 : ContentCheck.Fraction(section, "livingBonus", "civilQuality");
            List<double> standards = LoadDoubles(section, "standardLevels");
            List<double> volumes = LoadDoubles(section, "volumeFactors");
            if (standards.Count == 0 || standards.Count != volumes.Count)
            {
                string message = "civilQuality needs matching non-empty standardLevels and volumeFactors";
                throw new InvalidDataException(message);
            }

            var rules = new CivilQualityRules(target, schooling, capital, valueBonus);
            return rules.WithCurves(schoolHalf, capitalHalf, living).WithTiers(standards, volumes);
        }

        private static List<double> LoadDoubles(JToken section, string key)
        {
            return ContentCheck.Items(section, key).Select(item => item.Value<double>()).ToList();
        }
    }
}
