using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using Ranges = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.LeverRange>;

namespace GS.Data
{
    internal static class TradeStanceLoader
    {
        public static Dictionary<string, int> Load(JToken item, FinanceReferences refs, string id, Ranges ranges)
        {
            var stance = new Dictionary<string, int>();
            JToken section = item["trade"] ?? new JObject();
            var stocks = refs.Tradable.ToList();
            var others = refs.CountryIds.Where(other => other != id).ToList();
            Fill(stance, section["tariff"], new StanceKind(TradeKeys.Tariff, stocks), ranges);
            Fill(stance, section["reserve"], new StanceKind(TradeKeys.Reserve, stocks), ranges);
            Fill(stance, section["ban"], new StanceKind(TradeKeys.Ban, stocks), ranges);
            Fill(stance, section["sanction"], new StanceKind(TradeKeys.Sanction, others), ranges);
            AddImmigration(stance, item, ranges);
            return stance;
        }

        private static void AddImmigration(Dictionary<string, int> stance, JToken item, Ranges ranges)
        {
            if (ranges.ContainsKey(MigrationKeys.Immigration))
            {
                const string key = MigrationKeys.Immigration;
                stance[key] = LevelChoice.Pick(item, "immigration", ranges, key);
            }
        }

        private static void Fill(Dictionary<string, int> stance, JToken? group, StanceKind kind, Ranges ranges)
        {
            var known = new HashSet<string>(kind.Ids);
            foreach (JProperty property in group?.Children<JProperty>() ?? Enumerable.Empty<JProperty>())
            {
                ContentCheck.Known(known, property.Name, "trade " + kind.Prefix);
            }

            foreach (string id in kind.Ids)
            {
                bool isNamed = group?[id] != null;
                stance[kind.Prefix + id] = isNamed ? LevelChoice.Pick(group, id, ranges, kind.Prefix + id) : 0;
            }
        }
    }
}
