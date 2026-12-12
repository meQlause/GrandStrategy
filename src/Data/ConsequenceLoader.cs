using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ConsequenceLoader
    {
        public static ConsequenceRules Load(JToken section, ISet<string> metricIds, ISet<string> recipeIds)
        {
            JToken root = section["consequences"] ?? throw new InvalidDataException("society needs 'consequences'");
            var rules = new List<ProductivityRule>();
            foreach (JToken item in ContentCheck.Items(root, "productivity"))
            {
                rules.Add(LoadProductivity(item, metricIds, recipeIds));
            }

            JToken extreme = root["extreme"] ?? throw new InvalidDataException("consequences needs 'extreme'");
            double threshold = ContentCheck.Fraction(extreme, "threshold", "extreme");
            int years = ContentCheck.Count(extreme, "years", "extreme");
            var flights = LoadFlights(root, metricIds);
            var extremeRule = new ExtremeRule(threshold, years);
            return new ConsequenceRules(rules, LoadEmigration(root, metricIds), flights, extremeRule);
        }

        private static GradedBand LoadBand(JToken item, string owner)
        {
            double threshold = ContentCheck.Fraction(item, "threshold", owner);
            double floor = ContentCheck.Fraction(item, "floor", owner);
            if (floor >= threshold)
            {
                throw new InvalidDataException(owner + " needs floor below threshold");
            }

            return new GradedBand(threshold, floor);
        }

        private static ProductivityRule LoadProductivity(JToken item, ISet<string> metricIds, ISet<string> recipeIds)
        {
            string metric = ContentCheck.Text(item, "metric", "productivity rule");
            ContentCheck.Known(metricIds, metric, "productivity rule");
            string owner = "productivity rule '" + metric + "'";
            var targets = new List<string>();
            foreach (JToken target in ContentCheck.Items(item, "targets"))
            {
                string recipeId = target.Value<string>() ?? string.Empty;
                ContentCheck.Known(recipeIds, recipeId, owner);
                targets.Add(recipeId);
            }

            double minimum = ContentCheck.Fraction(item, "minMultiplier", owner);
            return new ProductivityRule(metric, LoadBand(item, owner), targets, minimum);
        }

        private static EmigrationRule LoadEmigration(JToken root, ISet<string> metricIds)
        {
            JToken item = root["emigration"] ?? throw new InvalidDataException("consequences needs 'emigration'");
            string metric = ContentCheck.Text(item, "metric", "emigration");
            ContentCheck.Known(metricIds, metric, "emigration");
            GradedBand band = LoadBand(item, "emigration");
            return new EmigrationRule(metric, band, ContentCheck.Fraction(item, "maxRate", "emigration"));
        }

        private static List<FlightRule> LoadFlights(JToken root, ISet<string> metricIds)
        {
            var flights = new List<FlightRule>();
            foreach (JToken item in ContentCheck.Items(root, "flights"))
            {
                string stock = ContentCheck.Text(item, "stock", "flight");
                string metric = ContentCheck.Text(item, "metric", "flight");
                ContentCheck.Known(metricIds, metric, "flight");
                var band = LoadBand(item, "flight '" + stock + "'");
                var rule = new EmigrationRule(metric, band, ContentCheck.Fraction(item, "maxRate", "flight"));
                flights.Add(new FlightRule(stock, rule));
            }

            return flights;
        }
    }
}
