using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using IdSet = System.Collections.Generic.ISet<string>;
using PackageList = System.Collections.Generic.List<GS.Data.ProvinceFocusPackage>;
using StockSet = System.Collections.Generic.ISet<string>;

namespace GS.Data
{
    internal static class ProvinceFocusLoader
    {
        private const double WholeTolerance = 0.000001;

        public static ProvinceFocusRules? Load(JToken? root, ContentSet content, FinanceReferences references)
        {
            if (root == null)
            {
                return null;
            }

            const string owner = "province focus";
            int years = ReadCount(root, "reviewYears", owner);
            var recipeWeights = ReadWeights(root, references.RecipeIds);
            var packages = ReadPackages(root, content, references.StockIds, recipeWeights.Keys.ToHashSet());
            if (!packages.Any(item => item.Affinity.Stocks.Count == 0 && item.Affinity.Technology.Count == 0))
            {
                throw new InvalidDataException(owner + " needs a package with no stock or technology requirements");
            }

            var rules = new ProvinceFocusRules(years, recipeWeights, packages, content.Recipes);
            var focusIds = packages.Select(item => item.FocusId).ToHashSet();
            string populationId = content.World.Population.PopulationStockId;
            rules.Life = ProvinceLifeLoader.Load(root["life"], populationId, references.StockIds, focusIds);
            rules.Life.Identity = content.Identity;
            JToken? profile = root["life"]?["profile"];
            IdSet recipes = references.RecipeIds;
            rules.Life.Profile = ProvinceProfileLoader.Load(profile, references.StockIds, focusIds, recipes);
            return rules;
        }

        private static PackageList ReadPackages(JToken root, ContentSet content, StockSet stocks, StockSet recipes)
        {
            var seen = new HashSet<string>();
            var branches =
                content.Research?.Branches.Select(branch => branch.BranchId).ToHashSet() ?? new HashSet<string>();
            var damage = content.World.Politics.War.Combat.Field.Damage.Select(kind => kind.StockId).ToHashSet();
            var packages = new List<ProvinceFocusPackage>();
            foreach (JToken item in ContentCheck.Items(root, "packages"))
            {
                string id = ContentCheck.Text(item, "id", "province focus");
                ContentCheck.Unique(seen, id, "province focus");
                var affinity = ReadAffinity(item, stocks, branches, id);
                var production = ContentCheck.Amounts(item, "production", recipes, false);
                var vulnerability = ContentCheck.Amounts(item, "vulnerability", damage, false);
                ValidateAmounts(production.Values.Concat(vulnerability.Values), id);
                packages.Add(new ProvinceFocusPackage(id, affinity, production, vulnerability));
            }

            return packages.OrderBy(item => item.FocusId, StringComparer.Ordinal).ToList();
        }

        private static Dictionary<string, double> ReadWeights(JToken root, ISet<string> recipes)
        {
            var weights = ContentCheck.Amounts(root, "recipes", recipes, false);
            if (weights.Count == 0 || weights.Values.Any(value => !double.IsFinite(value) || value > 1.0))
            {
                throw new InvalidDataException("province focus recipe weights must be within [0, 1]");
            }

            return weights;
        }

        private static FocusAffinity ReadAffinity(JToken item, ISet<string> stocks, ISet<string> branches, string id)
        {
            var terrain = new Dictionary<string, double>();
            foreach (JProperty property in item["terrain"]?.Children<JProperty>() ?? Enumerable.Empty<JProperty>())
            {
                terrain.Add(property.Name, property.Value.Value<double>());
            }

            var requiredStocks = ContentCheck.Amounts(item, "stockMinimums", stocks, true);
            var requiredTiers = ContentCheck.Amounts(item, "technologyTiers", branches, true);
            if (requiredTiers.Values.Any(value => !IsWhole(value) || value > int.MaxValue))
            {
                throw new InvalidDataException(id + " requires whole technology tiers");
            }

            double population = item.Value<double?>("populationAffinity") ?? 0.0;
            double resources = item.Value<double?>("resourceAffinity") ?? 0.0;
            var focusValues = terrain.Values.Append(population).Append(resources);
            ValidateAmounts(focusValues.Concat(requiredStocks.Values).Concat(requiredTiers.Values), id);
            return new FocusAffinity(terrain, requiredStocks, requiredTiers, new FocusShares(population, resources));
        }

        private static int ReadCount(JToken root, string key, string owner)
        {
            double count = ContentCheck.Positive(root, key, owner);
            if (!IsWhole(count) || count > int.MaxValue)
            {
                throw new InvalidDataException(owner + " needs a whole number of years");
            }

            return (int)count;
        }

        private static bool IsWhole(double value)
        {
            return Math.Abs(value - Math.Truncate(value)) <= WholeTolerance;
        }

        private static void ValidateAmounts(IEnumerable<double> amounts, string id)
        {
            if (amounts.Any(value => !double.IsFinite(value)))
            {
                throw new InvalidDataException(id + " has a non-finite focus value");
            }
        }
    }
}
