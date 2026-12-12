using System.Collections.Generic;
using System.Linq;
using GS.Events;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class EventLevelLoader
    {
        public static Dictionary<string, StockLevel> Load(JToken root, ISet<string> stocks)
        {
            var levels = new Dictionary<string, StockLevel>();
            foreach (JToken item in ContentCheck.Items(root, "levels"))
            {
                string metric = ContentCheck.Text(item, "metric", "event level");
                string owner = "event level '" + metric + "'";
                string stock = ContentCheck.Text(item, "stock", owner);
                ContentCheck.Known(stocks, stock, owner);
                levels[metric] = new StockLevel(stock, ContentCheck.Positive(item, "half", owner));
            }

            return levels;
        }

        public static HashSet<string> Metrics(JToken root, IEnumerable<string> levelMetrics)
        {
            var names = ContentCheck.Items(root, "metrics").Select(item => item.ToString());
            return new HashSet<string>(names.Concat(levelMetrics));
        }
    }
}
