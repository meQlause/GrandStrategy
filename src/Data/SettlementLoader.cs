using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class SettlementLoader
    {
        private const string Owner = "war settlement";

        public static SettlementRules Load(JToken root, ISet<string> stockIds)
        {
            JToken? section = root["settlement"];
            if (section == null)
            {
                return SettlementRules.None;
            }

            int truce = ContentCheck.Count(section, "truceYears", Owner);
            int defeats = ContentCheck.Count(section, "defeatsToAnnex", Owner);
            double influence = ContentCheck.Fraction(section, "influence", Owner);
            double share = ContentCheck.Fraction(section, "reparations", Owner);
            var reparations = new ReparationRules(share, Stocks(section, stockIds));
            return new SettlementRules(truce, defeats, influence, reparations);
        }

        private static List<string> Stocks(JToken section, ISet<string> stockIds)
        {
            var ids = ContentCheck.Items(section, "reparationStocks").Select(item => item.Value<string>()!).ToList();
            foreach (string id in ids)
            {
                ContentCheck.Known(stockIds, id, Owner);
            }

            return ids;
        }
    }
}
