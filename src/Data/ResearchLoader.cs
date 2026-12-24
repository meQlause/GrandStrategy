using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Research;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    public static class ResearchLoader
    {
        public static ResearchCatalog? Load(string directory, ISet<string> stockIds)
        {
            JToken? root = ContentFiles.ReadOptional(directory, ContentFiles.Research);
            if (root == null)
            {
                return null;
            }

            var branches = ContentCheck.Items(root, "branches").Select(LoadBranch).ToList();
            if (branches.Count == 0)
            {
                throw new InvalidDataException("research needs at least one branch");
            }

            if (branches.Select(branch => branch.BranchId).Distinct().Count() != branches.Count)
            {
                throw new InvalidDataException("research has a duplicate branch id");
            }

            ResearchTuning tuning = LoadTuning(root);
            List<ResearchBranch> wired = branches.Select(item => item.WithVariants(tuning.Variants)).ToList();
            ResearchLinks links = LoadLinks(root, stockIds, wired);
            return new ResearchCatalog(tuning, wired, links) { Tech = TechLoader.Load(directory, root, wired) };
        }

        private static ResearchLinks LoadLinks(JToken root, ISet<string> stockIds, List<ResearchBranch> branches)
        {
            string educated = ContentCheck.Text(root, "educatedStock", "research");
            string money = ContentCheck.Text(root, "moneyStock", "research");
            ContentCheck.Known(stockIds, educated, "research");
            ContentCheck.Known(stockIds, money, "research");
            int level = ContentCheck.Count(root, "budgetLevel", "research");
            var branchIds = new HashSet<string>(branches.Select(branch => branch.BranchId));
            List<MilitaryEffect> effects = ContentCheck
                .Items(root, "militaryEffects")
                .Select(item => LoadEffect(item, branchIds))
                .ToList();
            return new ResearchLinks(educated, money, level, effects);
        }

        private static MilitaryEffect LoadEffect(JToken item, ISet<string> branchIds)
        {
            string branch = ContentCheck.Text(item, "branch", "research effect");
            ContentCheck.Known(branchIds, branch, "research effect");
            string axis = ContentCheck.Text(item, "axis", "research effect '" + branch + "'");
            double scale = ContentCheck.Number(item, "scale", "research effect '" + branch + "'");
            return new MilitaryEffect(branch, axis, scale);
        }

        private static ResearchTuning LoadTuning(JToken root)
        {
            JToken people = root["people"] ?? throw new InvalidDataException("research needs 'people'");
            JToken money = root["money"] ?? throw new InvalidDataException("research needs 'money'");
            double share = ContentCheck.Rate(people, "researcherShare", "research people");
            double pull = ContentCheck.Number(people, "maxPull", "research people");
            double payScale = ContentCheck.Positive(people, "payScale", "research people");
            double scale = ContentCheck.Positive(money, "scale", "research money");
            double boost = ContentCheck.Number(money, "boost", "research money");
            var rates = new PeopleRates(share, pull, payScale);
            var funding = new MoneyRates(scale, boost);
            var levels = ContentCheck.Items(root, "levels").Select(LoadLevel).ToList();
            if (levels.Count == 0)
            {
                throw new InvalidDataException("research needs at least one budget level");
            }

            var tuning = new ResearchTuning(rates, funding, ContentCheck.Number(root, "catchUp", "research"), levels);
            return tuning.WithBrainDrain(LoadBrainDrain(root)).WithVariants(LoadVariants(root));
        }

        private static BrainDrainRules LoadBrainDrain(JToken root)
        {
            JToken? section = root["brainDrain"];
            if (section == null)
            {
                return BrainDrainRules.None;
            }

            double rate = ContentCheck.Fraction(section, "rate", "research brainDrain");
            double maxLoss = ContentCheck.Fraction(section, "maxLossShare", "research brainDrain");
            double budget = ContentCheck.Fraction(section, "budgetWeight", "research brainDrain");
            double stability = ContentCheck.Fraction(section, "stabilityWeight", "research brainDrain");
            double direction =
                section["directionWeight"] == null
                    ? 0.0
                    : ContentCheck.Fraction(section, "directionWeight", "research brainDrain");
            double decay =
                section["decay"] == null ? 0.05 : ContentCheck.Fraction(section, "decay", "research brainDrain");
            return new BrainDrainRules(rate, maxLoss, budget, stability).WithDrift(direction, decay);
        }

        private static VariantRules LoadVariants(JToken root)
        {
            JToken? section = root["variants"];
            if (section == null)
            {
                return VariantRules.None;
            }

            double step = ContentCheck.Fraction(section, "traditionStep", "research variants");
            double cap = ContentCheck.Fraction(section, "maxTraditionBonus", "research variants");
            double degrade = ContentCheck.Fraction(section, "stealDegrade", "research variants");
            return new VariantRules(step, cap, degrade);
        }

        private static BudgetLevel LoadLevel(JToken item)
        {
            string name = ContentCheck.Text(item, "name", "research level");
            return new BudgetLevel(name, ContentCheck.Rate(item, "gdpShare", "research level '" + name + "'"));
        }

        private static ResearchBranch LoadBranch(JToken item)
        {
            string id = ContentCheck.Text(item, "id", "research branch");
            string owner = "research branch '" + id + "'";
            var tiers = ContentCheck.Items(item, "tiers").Select(tier => LoadTier(tier, owner)).ToList();
            bool isRising = tiers.Zip(tiers.Skip(1), (low, high) => high.Threshold > low.Threshold).All(ok => ok);
            if (tiers.Count == 0 || !isRising)
            {
                throw new InvalidDataException(owner + " needs tiers with rising thresholds");
            }

            RequireSameAxes(tiers, owner);
            var directions = ContentCheck.Items(item, "directions").Select(LoadDirection).ToList();
            return new ResearchBranch(id, tiers, directions);
        }

        private static TierDefinition LoadTier(JToken tier, string owner)
        {
            double threshold = ContentCheck.Positive(tier, "threshold", owner);
            return new TierDefinition(threshold, ContentCheck.Text(tier, "name", owner), Ranges(tier, owner));
        }

        private static DirectionDefinition LoadDirection(JToken direction)
        {
            string name = ContentCheck.Text(direction, "name", "research direction");
            return new DirectionDefinition(name, Axes(direction, "weights", "research direction '" + name + "'"));
        }

        private static void RequireSameAxes(List<TierDefinition> tiers, string owner)
        {
            var every = new HashSet<string>(tiers.SelectMany(tier => tier.Gains.Keys));
            if (tiers.Any(tier => !every.SetEquals(tier.Gains.Keys)))
            {
                throw new InvalidDataException(owner + " needs every tier to cover every axis");
            }
        }

        private static Dictionary<string, GainRange> Ranges(JToken tier, string owner)
        {
            JToken section = tier["gains"] ?? throw new InvalidDataException(owner + " needs 'gains'");
            var ranges = new Dictionary<string, GainRange>();
            foreach (JProperty axis in section.Children<JProperty>())
            {
                string where = owner + " gain '" + axis.Name + "'";
                double min = ContentCheck.Number(axis.Value, "min", where);
                double max = ContentCheck.Number(axis.Value, "max", where);
                if (min < 0.0 || max < min)
                {
                    throw new InvalidDataException(where + " needs 0 <= min <= max");
                }

                ranges[axis.Name] = new GainRange(min, max);
            }

            return ranges;
        }

        private static Dictionary<string, double> Axes(JToken item, string key, string owner)
        {
            JToken section = item[key] ?? throw new InvalidDataException(owner + " needs '" + key + "'");
            return section.Children<JProperty>().ToDictionary(axis => axis.Name, axis => (double)axis.Value);
        }
    }
}
