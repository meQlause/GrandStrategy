using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Research;
using Newtonsoft.Json.Linq;
using Lines = System.Collections.Generic.Dictionary<
    string,
    System.Collections.Generic.IReadOnlyList<GS.Research.TechLineStep>
>;
using NeedTable = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Data
{
    internal static class TechRulesLoader
    {
        private const string Owner = "research tree";

        public static TechRules Load(JToken root, IReadOnlyList<ResearchBranch> lines)
        {
            var channels = ContentCheck.Items(root, "channels").Select(LoadChannel).ToList();
            TechPace pace = LoadPace(Section(root, "pace"));
            TechFuture future = LoadFuture(Section(root, "future"));
            return new TechRules(pace, future, LoadFocus(Section(root, "focus")), channels)
            {
                Lines = LoadLines(root, lines),
            };
        }

        private static JToken Section(JToken root, string key) =>
            root[key] ?? throw new InvalidDataException(Owner + " needs '" + key + "'");

        private static TechPace LoadPace(JToken item)
        {
            double reference = ContentCheck.Positive(item, "reference", Owner);
            double exponent = ContentCheck.Fraction(item, "exponent", Owner);
            return new TechPace(reference, exponent, ContentCheck.Positive(item, "horizon", Owner))
            {
                SpreadDiscount = ContentCheck.Fraction(item, "spreadDiscount", Owner),
                MaxBank = ContentCheck.Number(item, "maxBank", Owner),
                MinCost = ContentCheck.Positive(item, "minCost", Owner),
                MaxCost = ContentCheck.Positive(item, "maxCost", Owner),
                Wander = ContentCheck.Number(item, "wander", Owner),
                Luck = ContentCheck.Fraction(item, "luck", Owner),
                LeapChance = ContentCheck.Fraction(item, "leapChance", Owner),
                LeapFactor = ContentCheck.Fraction(item, "leapFactor", Owner),
            };
        }

        private static TechFuture LoadFuture(JToken item)
        {
            double alive = ContentCheck.Fraction(item, "aliveShare", Owner);
            double first = ContentCheck.Positive(item, "firstYear", Owner);
            return new TechFuture(alive, first, ContentCheck.Positive(item, "lastYear", Owner))
            {
                StartSpan = ContentCheck.Number(item, "startSpan", Owner),
                StartBend = ContentCheck.Positive(item, "startBend", Owner),
                ShortStep = ContentCheck.Positive(item, "shortStep", Owner),
                LongStep = ContentCheck.Positive(item, "longStep", Owner),
                DeadChance = ContentCheck.Fraction(item, "deadChance", Owner),
                RiskyChance = ContentCheck.Fraction(item, "riskyChance", Owner),
                DriftFrom = ContentCheck.Positive(item, "driftFrom", Owner),
                Drift = ContentCheck.Number(item, "drift", Owner),
            };
        }

        private static TechFocusRules LoadFocus(JToken item)
        {
            var weights = ContentCheck.Items(item, "weights").Select(value => (double)value).ToList();
            if (weights.Count != 3 || weights.Any(value => value <= 0.0))
            {
                throw new InvalidDataException(Owner + " focus needs three positive weights");
            }

            var needs = Section(item, "needs")
                .Children<JProperty>()
                .ToDictionary(branch => branch.Name, branch => (NeedTable)LoadNeeds(branch.Value));
            return new TechFocusRules(weights, needs)
            {
                ReviewYears = ContentCheck.Count(item, "reviewYears", Owner),
                Picks = ContentCheck.Count(item, "picks", Owner),
                Taste = ContentCheck.Number(item, "taste", Owner),
                Habit = ContentCheck.Number(item, "habit", Owner),
            };
        }

        private static Dictionary<string, double> LoadNeeds(JToken item) =>
            item.Children<JProperty>().ToDictionary(need => need.Name, need => (double)need.Value);

        private static TechChannel LoadChannel(JToken item)
        {
            string id = ContentCheck.Text(item, "id", Owner);
            var targets = ContentCheck.Items(item, "targets").Select(target => (string)target!).ToList();
            double perPoint = ContentCheck.Positive(item, "perPoint", id);
            var curve = new TechCurve(perPoint, ContentCheck.Number(item, "most", id), (double?)item["least"] ?? 0.0);
            return new TechChannel(id, ContentCheck.Text(item, "name", id), targets, curve)
            {
                IsFromStart = (bool?)item["fromStart"] ?? false,
                IsAddend = (bool?)item["addend"] ?? false,
                GatedRecipe = (string?)item["gates"] ?? string.Empty,
                IsReversed = (bool?)item["reversed"] ?? false,
            };
        }

        private static Lines LoadLines(JToken root, IReadOnlyList<ResearchBranch> lines)
        {
            var steps = new List<(string Tech, TechLineStep Step)>();
            foreach (JToken item in ContentCheck.Items(root, "lines"))
            {
                string tech = ContentCheck.Text(item, "tech", Owner);
                string line = ContentCheck.Text(item, "line", tech);
                int tier = ContentCheck.Count(item, "tier", tech);
                ResearchBranch? branch = lines.FirstOrDefault(known => known.BranchId == line);
                var styles = ContentCheck.Items(item, "styles").Select(style => (string)style!).ToList();
                bool hasStyles = branch != null && styles.All(style => branch.Directions.Any(own => own.Name == style));
                if (branch == null || tier < 1 || tier > branch.Tiers.Count || !hasStyles)
                {
                    throw new InvalidDataException(tech + " points to an unknown research line, tier or style");
                }

                steps.Add((tech, new TechLineStep(line, tier, styles)));
            }

            return steps
                .GroupBy(item => item.Tech, item => item.Step)
                .ToDictionary(group => group.Key, group => (IReadOnlyList<TechLineStep>)group.ToList());
        }
    }
}
