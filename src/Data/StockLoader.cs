using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class StockLoader
    {
        public static List<StockDefinition> Load(JToken root)
        {
            var stocks = new List<StockDefinition>();
            var seen = new HashSet<string>();
            foreach (JToken item in root.Children())
            {
                string id = ContentCheck.Text(item, "id", "stock");
                ContentCheck.Unique(seen, id, "stock");
                string name = ContentCheck.Text(item, "name", "stock '" + id + "'");
                stocks.Add(new StockDefinition(id, name, ContentCheck.Rate(item, "decayRate", "stock '" + id + "'")));
            }

            return stocks;
        }
    }
}
