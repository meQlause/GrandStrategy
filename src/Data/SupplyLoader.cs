using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class SupplyLoader
    {
        public static ResponseRules Response(JToken? section, ISet<string> stockIds)
        {
            if (section == null)
            {
                return ResponseRules.None;
            }

            var recipes = new Dictionary<string, string>();
            JToken links = section["recipes"] ?? throw new InvalidDataException("response needs 'recipes'");
            foreach (JProperty item in links.Children<JProperty>())
            {
                ContentCheck.Known(stockIds, item.Name, "response");
                recipes[item.Name] = item.Value.Value<string>() ?? string.Empty;
            }

            double cut = ContentCheck.Fraction(section, "cut", "response");
            double rise = ContentCheck.Fraction(section, "rise", "response");
            double min = ContentCheck.Fraction(section, "min", "response");
            double max = ContentCheck.Positive(section, "max", "response");
            return new ResponseRules(recipes, (cut, rise), min, max);
        }

        public static ExchangeRules Exchange(JToken? section, IReadOnlyCollection<string> tradable)
        {
            if (section == null)
            {
                return ExchangeRules.None;
            }

            string stock = ContentCheck.Text(section, "stock", "exchange");
            ContentCheck.Known(new HashSet<string>(tradable), stock, "exchange");
            var openness = new Dictionary<string, double>();
            JToken shares = section["openness"] ?? throw new InvalidDataException("exchange needs 'openness'");
            foreach (string id in shares.Children<JProperty>().Select(item => item.Name))
            {
                openness[id] = ContentCheck.Fraction(shares, id, "exchange openness");
            }

            int partners = (int)ContentCheck.Positive(section, "partners", "exchange");
            double drag = ContentCheck.Number(section, "tariffDrag", "exchange");
            var offers = new Dictionary<string, string>();
            foreach (JProperty item in (section["offers"] ?? new JObject()).Children<JProperty>())
            {
                offers[item.Name] = item.Value.Value<string>() ?? string.Empty;
                ContentCheck.Known(new HashSet<string>(tradable), offers[item.Name], "exchange offers");
            }

            return new ExchangeRules(stock, partners, drag, openness).WithOffers(offers);
        }
    }
}
