using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class MissileLoader
    {
        public static MissileRules Load(JToken root, ISet<string> stocks, ISet<string> damageKinds)
        {
            JToken? section = root["missiles"];
            if (section == null)
            {
                return MissileRules.None;
            }

            string stockId = ContentCheck.Text(section, "stock", "missiles");
            ContentCheck.Known(stocks, stockId, "missiles");
            string branchId = ContentCheck.Text(section, "branch", "missiles");
            double fireRate = ContentCheck.Fraction(section, "fireRate", "missiles");
            double reachScale = NonNegative(section, "reachScale", "missiles");
            Dictionary<string, double> damage = ContentCheck.Amounts(section, "damage", damageKinds, true);
            if (damage.Values.Any(fraction => fraction > 1.0))
            {
                throw new InvalidDataException("missiles damage must be a fraction");
            }

            var rates = new MissileRates(fireRate, reachScale, damage);
            return new MissileRules(stockId, branchId, rates, LoadDefense(section, stocks));
        }

        private static MissileDefense LoadDefense(JToken section, ISet<string> stocks)
        {
            string? defenseStock = section.Value<string>("defenseStock");
            if (string.IsNullOrWhiteSpace(defenseStock))
            {
                return MissileDefense.None;
            }

            ContentCheck.Known(stocks, defenseStock, "missiles");
            double cost = ContentCheck.Fraction(section, "defenseCost", "missiles");
            double intercept = NonNegative(section, "intercept", "missiles");
            double speedScale = NonNegative(section, "speedScale", "missiles");
            return new MissileDefense(defenseStock, cost, intercept, speedScale);
        }

        private static double NonNegative(JToken item, string key, string owner)
        {
            double value = ContentCheck.Number(item, key, owner);
            if (value < 0.0)
            {
                throw new InvalidDataException(owner + " needs non-negative '" + key + "'");
            }

            return value;
        }
    }
}
