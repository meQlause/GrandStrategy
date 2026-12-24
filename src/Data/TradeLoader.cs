using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class TradeLoader
    {
        public static TradeRules Load(JToken? root, JToken? starts, ISet<string> stockIds, ISet<string> countryIds)
        {
            if (root == null)
            {
                return TradeRules.Closed;
            }

            var tradable = new List<string>();
            foreach (JToken item in ContentCheck.Items(root, "tradable"))
            {
                string id = item.Value<string>() ?? string.Empty;
                ContentCheck.Known(stockIds, id, "tradable");
                ContentCheck.Unique(new HashSet<string>(tradable), id, "tradable stock");
                tradable.Add(id);
            }

            JToken links = Section(root, "links");
            var costs = new LinkCosts(Cost(links, "neighbour"), Cost(links, "sea"));
            var rules = new TradeRules(tradable, costs, LoadReserve(root, stockIds), LoadPrices(root));
            ResponseRules response = SupplyLoader.Response(root["response"], stockIds);
            TradeRules supplied = rules.WithSupply(response, SupplyLoader.Exchange(root["exchange"], tradable));
            return supplied.WithRelations(RelationLoader.Load(root["relations"], starts, countryIds));
        }

        private static JToken Section(JToken root, string key)
        {
            return root[key] ?? throw new InvalidDataException("trade.json needs '" + key + "'");
        }

        private static double Cost(JToken links, string key)
        {
            double value = ContentCheck.Number(links, key, "links");
            return value >= 0.0 ? value : throw new InvalidDataException("links needs a non-negative '" + key + "'");
        }

        private static ReserveRules LoadReserve(JToken root, ISet<string> stockIds)
        {
            JToken section = Section(root, "reserve");
            List<double> months = ContentCheck.Items(section, "months").Select(item => item.Value<double>()).ToList();
            if (months.Count == 0 || months.Any(value => value < 1.0))
            {
                throw new InvalidDataException("reserve needs at least one level of at least one month");
            }

            double fill = ContentCheck.Fraction(section, "fill", "reserve");
            double cheap = ContentCheck.Positive(section, "cheapBelow", "reserve");
            var storage = ContentCheck.Amounts(section, "holdMonths", new HashSet<string>(stockIds), true);
            return new ReserveRules(months, fill, cheap, storage);
        }

        private static PriceRules LoadPrices(JToken root)
        {
            JToken world = Section(root, "worldPrice");
            double floor = ContentCheck.Fraction(world, "floor", "worldPrice");
            double ceiling = ContentCheck.Positive(world, "ceiling", "worldPrice");
            double smoothing = ContentCheck.Fraction(world, "smoothing", "worldPrice");
            double sensitivity = ContentCheck.Number(world, "sensitivity", "worldPrice");
            JToken local = Section(root, "scarcity");
            double reference = ContentCheck.Positive(local, "reference", "scarcity");
            double exponent = ContentCheck.Positive(local, "exponent", "scarcity");
            var scarcity = new ScarcityRule(reference, exponent, ContentCheck.Positive(local, "ceiling", "scarcity"));
            var rule = new WorldPriceRule(sensitivity, smoothing, floor, ceiling);
            return new PriceRules(rule, scarcity, ContentCheck.Positive(root, "spikeThreshold", "trade"));
        }
    }
}
