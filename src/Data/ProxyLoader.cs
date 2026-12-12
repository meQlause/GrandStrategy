using System.Collections.Generic;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ProxyLoader
    {
        public static ProxyRules Load(JToken root, ISet<string> stockIds)
        {
            JToken? section = root["proxy"];
            if (section == null)
            {
                return ProxyRules.None;
            }

            string moneyStock = ContentCheck.Text(section, "moneyStock", "war proxy");
            string repStock = ContentCheck.Text(section, "reputationStock", "war proxy");
            ContentCheck.Known(stockIds, moneyStock, "war proxy");
            ContentCheck.Known(stockIds, repStock, "war proxy");
            double money = ContentCheck.Number(section, "money", "war proxy");
            double ammo = ContentCheck.Number(section, "ammo", "war proxy");
            double fuel = ContentCheck.Number(section, "fuel", "war proxy");
            double equipment = ContentCheck.Number(section, "equipment", "war proxy");
            double cost = ContentCheck.Number(section, "cost", "war proxy");
            double gain = ContentCheck.Number(section, "relationGain", "war proxy");
            double enemyPenalty = ContentCheck.Number(section, "enemyRelationPenalty", "war proxy");
            double repPenalty = ContentCheck.Number(section, "reputationPenalty", "war proxy");
            double maxRelation = section.Value<double?>("maxEnemyRelation") ?? 0.1;
            return new ProxyRules(money, ammo, fuel, equipment)
                .WithImpact(cost, gain, enemyPenalty, repPenalty)
                .WithStocks(moneyStock, repStock, maxRelation);
        }
    }
}
