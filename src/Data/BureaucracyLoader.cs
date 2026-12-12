using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class BureaucracyLoader
    {
        public static BureaucracyRules Load(JToken root, ISet<string> recipeIds)
        {
            const string Owner = "actors bureaucracy";
            JToken? section = root["bureaucracy"];
            if (section == null)
            {
                return BureaucracyRules.None;
            }

            var levels = new List<BureaucracyLevel>();
            foreach (JToken item in ContentCheck.Items(section, "levels"))
            {
                levels.Add(LoadLevel(item, Owner));
            }

            if (levels.Count == 0)
            {
                throw new InvalidDataException(Owner + " needs at least one level");
            }

            return new BureaucracyRules(levels, LoadCrowd(section, recipeIds, Owner));
        }

        private static BureaucracyLevel LoadLevel(JToken item, string owner)
        {
            double maintenance = ContentCheck.Fraction(item, "maintenanceShare", owner);
            double staff = ContentCheck.Fraction(item, "staffShare", owner);
            double tax = ContentCheck.Fraction(item, "taxEfficiency", owner);
            double rate = NonNegative(item, "capitalRateBonus", owner);
            double cap = NonNegative(item, "capitalCapBonus", owner);
            return new BureaucracyLevel(maintenance, staff, tax).WithCapital(rate, cap);
        }

        private static BureaucracyCrowd LoadCrowd(JToken section, ISet<string> recipeIds, string owner)
        {
            double research = NonNegative(section, "researchCrowdOut", owner);
            double economy = NonNegative(section, "economyCrowdOut", owner);
            double minFactor = ContentCheck.Fraction(section, "minResearchFactor", owner);
            var targets = new List<string>();
            foreach (JToken item in ContentCheck.Items(section, "economyTargets"))
            {
                string id = item.Value<string>() ?? string.Empty;
                ContentCheck.Known(recipeIds, id, owner + " economyTargets");
                targets.Add(id);
            }

            return new BureaucracyCrowd(research, economy, minFactor, targets);
        }

        private static double NonNegative(JToken item, string key, string owner)
        {
            double value = ContentCheck.Number(item, key, owner);
            if (value < 0.0)
            {
                throw new InvalidDataException(owner + " needs non-negative '" + key + "'");
            }

            return value;
        }
    }
}
