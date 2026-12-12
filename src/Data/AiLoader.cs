using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;
using References = GS.Data.FinanceReferences;

namespace GS.Data
{
    internal static class AiLoader
    {
        private const string Owner = "ai";

        public static AiRules Load(JToken? root, References references, Ranges ranges)
        {
            if (root == null)
            {
                return AiRules.None;
            }

            AiStocks stocks = LoadStocks(root, references);
            AiDecayRules tuning = LoadDecay(root, references.RecipeIds);
            List<AiAutomationTier> tiers = LoadTiers(root);
            AiMilitaryRules military = LoadMilitary(root, references.RecipeIds);
            List<AiProgramLevel> programs = LoadPrograms(root, ranges);
            List<AiUbiLevel> ubiLevels = LoadUbi(root, ranges);
            List<string> milestones = LoadMilestones(root);
            return new AiRules(stocks, tuning, tiers, military).WithPolicy(programs, ubiLevels, milestones);
        }

        private static AiStocks LoadStocks(JToken root, References references)
        {
            string branchId = ContentCheck.Text(root, "branchId", Owner);
            string compute = Stock(root, "computeStock", references.StockIds);
            string chip = Stock(root, "chipStock", references.StockIds);
            string workers = Stock(root, "workerStock", references.StockIds);
            string energy = Stock(root, "energyStock", references.StockIds);
            string money = Stock(root, "moneyStock", references.StockIds);
            string chipRecipe = Recipe(root, "chipRecipe", references.RecipeIds);
            string centerRecipe = Recipe(root, "dataCenterRecipe", references.RecipeIds);
            return new AiStocks(branchId, compute, chip, workers).WithExtras(energy, money, chipRecipe, centerRecipe);
        }

        private static AiDecayRules LoadDecay(JToken root, ISet<string> recipeIds)
        {
            double chipDecay = ContentCheck.Fraction(root, "chipObsolescencePerYear", Owner);
            double computeDecay = ContentCheck.Fraction(root, "computeDecayPerYear", Owner);
            double half = ContentCheck.Positive(root, "computeHalf", Owner);
            double baseBoost = NonNegative(root, "baseResearchBoost", Owner);
            double minLabor = ContentCheck.Positive(root, "minLaborFactor", Owner);
            if (minLabor > 1.0)
            {
                throw new InvalidDataException("ai minLaborFactor must be in (0, 1]");
            }

            var targets = new List<string>();
            foreach (JToken item in ContentCheck.Items(root, "economyTargets"))
            {
                string id = item.Value<string>() ?? string.Empty;
                ContentCheck.Known(recipeIds, id, "ai economyTargets");
                targets.Add(id);
            }

            return new AiDecayRules(chipDecay, computeDecay, half, baseBoost).WithAutomation(minLabor, targets);
        }

        private static List<AiAutomationTier> LoadTiers(JToken root)
        {
            var tiers = new List<AiAutomationTier>();
            foreach (JToken item in ContentCheck.Items(root, "automation"))
            {
                double outputBonus = NonNegative(item, "outputBonus", "ai automation");
                double laborCut = ContentCheck.Fraction(item, "laborCut", "ai automation");
                double researchBoost = NonNegative(item, "researchBoost", "ai automation");
                tiers.Add(new AiAutomationTier(outputBonus, laborCut, researchBoost));
            }

            return tiers;
        }

        private static AiMilitaryRules LoadMilitary(JToken root, ISet<string> recipeIds)
        {
            JToken? section = root["military"];
            if (section == null)
            {
                return AiMilitaryRules.None;
            }

            int minTier = ContentCheck.Count(section, "minTier", "ai military");
            double production = NonNegative(section, "productionBonus", "ai military");
            double power = NonNegative(section, "powerBonus", "ai military");
            var recipes = new List<string>();
            foreach (JToken item in ContentCheck.Items(section, "recipes"))
            {
                string id = item.Value<string>() ?? string.Empty;
                ContentCheck.Known(recipeIds, id, "ai military recipes");
                recipes.Add(id);
            }

            return new AiMilitaryRules(minTier, production, power, recipes);
        }

        private static List<AiProgramLevel> LoadPrograms(JToken root, Ranges ranges)
        {
            var levels = new List<AiProgramLevel>();
            foreach (JToken item in ContentCheck.Items(root, "program"))
            {
                double gdpShare = ContentCheck.Fraction(item, "gdpShare", "ai program");
                double capacity = ContentCheck.Positive(item, "capacityFactor", "ai program");
                levels.Add(new AiProgramLevel(gdpShare, capacity));
            }

            if (ranges.TryGetValue(AiKeys.ProgramLever, out LeverRange? range) && levels.Count != range.Levels.Count)
            {
                throw new InvalidDataException("ai program needs one level per actors ai:program level");
            }

            return levels;
        }

        private static List<AiUbiLevel> LoadUbi(JToken root, Ranges ranges)
        {
            var levels = new List<AiUbiLevel>();
            foreach (JToken item in ContentCheck.Items(root, "ubi"))
            {
                double gdpShare = ContentCheck.Fraction(item, "gdpShare", "ai ubi");
                double security = ContentCheck.Fraction(item, "workSecurity", "ai ubi");
                levels.Add(new AiUbiLevel(gdpShare, security));
            }

            if (ranges.TryGetValue(AiKeys.UbiLever, out LeverRange? range) && levels.Count != range.Levels.Count)
            {
                throw new InvalidDataException("ai ubi needs one level per actors social:ubi level");
            }

            return levels;
        }

        private static List<string> LoadMilestones(JToken root)
        {
            JToken? section = root["milestoneTiers"];
            if (section == null)
            {
                return new List<string>();
            }

            return section.Select(item => item.Value<string>() ?? string.Empty).ToList();
        }

        private static string Stock(JToken root, string key, ISet<string> stockIds)
        {
            string id = ContentCheck.Text(root, key, Owner);
            ContentCheck.Known(stockIds, id, Owner + " " + key);
            return id;
        }

        private static string Recipe(JToken root, string key, ISet<string> recipeIds)
        {
            string id = ContentCheck.Text(root, key, Owner);
            ContentCheck.Known(recipeIds, id, Owner + " " + key);
            return id;
        }

        private static double NonNegative(JToken root, string key, string owner)
        {
            double value = ContentCheck.Number(root, key, owner);
            return value >= 0.0 ? value : throw new InvalidDataException(owner + " needs a non-negative '" + key + "'");
        }
    }
}
