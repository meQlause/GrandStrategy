using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class UpkeepLoader
    {
        private const string Owner = "war upkeep";

        public static WarUpkeepRules Load(JToken root, ISet<string> stockIds)
        {
            JToken? section = root["upkeep"];
            if (section == null)
            {
                return WarUpkeepRules.None;
            }

            string money = KnownStock(section, "moneyStock", stockIds);
            string energy = KnownStock(section, "energyStock", stockIds);
            var items = new List<MilitaryUpkeepItem>();
            var seen = new HashSet<string>();
            foreach (JToken entry in ContentCheck.Items(section, "items"))
            {
                string stock = KnownStock(entry, "stock", stockIds);
                ContentCheck.Unique(seen, stock, Owner);
                items.Add(new MilitaryUpkeepItem(stock, ReadRates(entry)));
            }

            return new WarUpkeepRules(money, energy, items);
        }

        private static UpkeepRates ReadRates(JToken entry)
        {
            double decay = ContentCheck.Rate(entry, "decayPerYear", Owner);
            double unfunded = ContentCheck.Rate(entry, "unfundedDecay", Owner);
            double money = NonNegative(entry, "moneyPerUnit");
            double energy = NonNegative(entry, "energyPerUnit");
            return new UpkeepRates(decay, unfunded, money, energy);
        }

        private static string KnownStock(JToken item, string key, ISet<string> stockIds)
        {
            string id = ContentCheck.Text(item, key, Owner);
            ContentCheck.Known(stockIds, id, Owner);
            return id;
        }

        private static double NonNegative(JToken item, string key)
        {
            double value = item[key] == null ? 0.0 : ContentCheck.Number(item, key, Owner);
            if (value < 0.0)
            {
                throw new InvalidDataException(Owner + " needs non-negative '" + key + "'");
            }

            return value;
        }
    }
}
