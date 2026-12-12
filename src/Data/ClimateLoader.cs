using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;

namespace GS.Data
{
    internal static class ClimateLoader
    {
        private const string Owner = "climate";

        public static ClimateRules Load(JToken? root, ISet<string> recipeIds, Ranges ranges)
        {
            if (root == null)
            {
                return ClimateRules.None;
            }

            ClimateAtmosphere atmosphere = LoadAtmosphere(root);
            ClimateCoastal coastal = LoadCoastal(root, recipeIds);
            ClimateFarmImpact farmImpact = LoadFarmImpact(root);
            var emissions = ContentCheck.Amounts(root, "emissions", recipeIds, true);
            if (emissions.Count == 0)
            {
                throw new InvalidDataException("climate.json needs at least one entry in 'emissions'");
            }

            string branch = root.Value<string>("cleanTechBranch") ?? string.Empty;
            double perTier = NonNegative(root, "cleanTechReductionPerTier", Owner);
            var rules = new ClimateRules(atmosphere, coastal, farmImpact, emissions).WithCleanTech(branch, perTier);
            return rules.WithPolicy(LoadCarbonTax(root, recipeIds, ranges), LoadMilestones(root));
        }

        private static ClimateAtmosphere LoadAtmosphere(JToken root)
        {
            double initial = ContentCheck.Positive(root, "initialCo2", Owner);
            double baseline = ContentCheck.Positive(root, "baselineCo2", Owner);
            double sink = ContentCheck.Fraction(root, "naturalSink", Owner);
            double warming = NonNegative(root, "warmingPerCo2", Owner);
            double scale = NonNegative(root, "warmingScalePpm", Owner);
            return new ClimateAtmosphere(initial, baseline, sink).WithWarming(warming, scale);
        }

        private static ClimateCoastal LoadCoastal(JToken root, ISet<string> recipeIds)
        {
            double perDegree = NonNegative(root, "seaLevelPerDegree", Owner);
            double rate = ContentCheck.Fraction(root, "seaLevelRate", Owner);
            JToken? section = root["coastal"];
            if (section == null)
            {
                return new ClimateCoastal(perDegree, rate, 0.0, 1.0);
            }

            double penalty = NonNegative(section, "penaltyPerMeter", "climate coastal");
            double minFactor = ContentCheck.Fraction(section, "minFactor", "climate coastal");
            var targets = new List<string>();
            foreach (JToken item in ContentCheck.Items(section, "targets"))
            {
                string id = item.Value<string>() ?? string.Empty;
                ContentCheck.Known(recipeIds, id, "climate coastal targets");
                targets.Add(id);
            }

            double threshold = NonNegative(section, "damageThresholdMeters", "climate coastal");
            double damage = NonNegative(section, "landDamagePerMeter", "climate coastal");
            return new ClimateCoastal(perDegree, rate, penalty, minFactor).WithTargets(targets, threshold, damage);
        }

        private static ClimateFarmImpact LoadFarmImpact(JToken root)
        {
            JToken section = root["farmImpact"] ?? throw new InvalidDataException("climate.json needs 'farmImpact'");
            double minFactor = ContentCheck.Positive(section, "minFactor", "climate farmImpact");
            double maxFactor = ContentCheck.Positive(section, "maxFactor", "climate farmImpact");
            if (maxFactor < minFactor)
            {
                throw new InvalidDataException("climate farmImpact needs maxFactor >= minFactor");
            }

            JToken bandsSection =
                section["bands"] ?? throw new InvalidDataException("climate farmImpact needs 'bands'");
            var bands = new Dictionary<string, ClimateBandCurve>();
            foreach (JProperty property in bandsSection.Children<JProperty>())
            {
                double linear = ContentCheck.Number(property.Value, "linear", property.Name);
                double quadratic = ContentCheck.Number(property.Value, "quadratic", property.Name);
                bands[property.Name] = new ClimateBandCurve(linear, quadratic);
            }

            return new ClimateFarmImpact(bands, minFactor, maxFactor);
        }

        private static CarbonTaxRules LoadCarbonTax(JToken root, ISet<string> recipeIds, Ranges ranges)
        {
            JToken? section = root["carbonTaxLever"];
            if (section == null)
            {
                return CarbonTaxRules.None;
            }

            var levels = new List<CarbonTaxLevel>();
            foreach (JToken item in ContentCheck.Items(section, "levels"))
            {
                double cut = ContentCheck.Fraction(item, "emissionCut", "carbonTax level");
                double revenue = NonNegative(item, "revenueRate", "carbonTax level");
                var modifiers = ContentCheck.Amounts(item, "modifiers", recipeIds, true);
                levels.Add(new CarbonTaxLevel(cut, revenue, modifiers));
            }

            if (ranges.TryGetValue(ClimateKeys.CarbonTax, out LeverRange? range) && levels.Count != range.Levels.Count)
            {
                throw new InvalidDataException("carbonTaxLever needs one level per actors climate:carbon_tax level");
            }

            double baseRisk = ContentCheck.Fraction(section, "baseRiskExposure", "carbonTaxLever");
            double riskScale = ContentCheck.Positive(section, "riskWarmingScale", "carbonTaxLever");
            return new CarbonTaxRules(levels, baseRisk, riskScale);
        }

        private static ClimateMilestones LoadMilestones(JToken root)
        {
            JToken? section = root["milestones"];
            if (section == null)
            {
                return ClimateMilestones.None;
            }

            var temps = ContentCheck.Items(section, "temperatures").Select(item => item.Value<double>()).ToList();
            var sea = ContentCheck.Items(section, "seaLevels").Select(item => item.Value<double>()).ToList();
            return new ClimateMilestones(temps, sea);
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
