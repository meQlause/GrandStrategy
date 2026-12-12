using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class AidLoader
    {
        public static AidRules Load(JToken root, ISet<string> stockIds)
        {
            const string Owner = "war aid";
            JToken? section = root["aid"];
            if (section == null)
            {
                return AidRules.None;
            }

            double minDamage = ContentCheck.Fraction(section, "minDamage", Owner);
            double cost = NonNegative(section, "cost", Owner);
            AidPackage package = Package(section, stockIds, Owner);
            AidImpact impact = Impact(section, stockIds, Owner);
            var rules = new AidRules(minDamage, cost, package, impact);
            JToken? limit = section["maxAidTargets"] ?? section["maxTargets"];
            return limit == null ? rules : rules.WithMaxTargets(MaxTargets(limit, Owner));
        }

        private static int MaxTargets(JToken value, string owner)
        {
            int count = (int)System.Math.Ceiling(value.Value<double>());
            if (count <= 0)
            {
                throw new InvalidDataException(owner + " needs positive 'maxAidTargets'");
            }

            return count;
        }

        private static AidPackage Package(JToken section, ISet<string> stockIds, string owner)
        {
            string moneyStock = KnownStock(section, "moneyStock", stockIds, owner);
            string goodsStock = KnownStock(section, "goodsStock", stockIds, owner);
            double money = NonNegative(section, "money", owner);
            return new AidPackage(moneyStock, goodsStock, money, NonNegative(section, "goods", owner));
        }

        private static AidImpact Impact(JToken section, ISet<string> stockIds, string owner)
        {
            double relationGain = ContentCheck.Fraction(section, "relationGain", owner);
            string reputationStock = KnownStock(section, "reputationStock", stockIds, owner);
            double reputationGain = NonNegative(section, "reputationGain", owner);
            double boost = NonNegative(section, "boost", owner);
            var impact = new AidImpact(relationGain, reputationStock, reputationGain, boost);
            double defBonus = OptionalNonNegative(section, "defenderBonus", owner);
            double defRelation = OptionalFraction(section, "defenderRelationGain", owner);
            double defReputation = OptionalNonNegative(section, "defenderReputationGain", owner);
            double aggPenalty = OptionalNonNegative(section, "aggressorPenalty", owner);
            double aggRelation = OptionalFraction(section, "aggressorRelationPenalty", owner);
            double aggReputation = OptionalNonNegative(section, "aggressorReputationPenalty", owner);
            AidImpact withDefender = impact.WithDefender(defBonus, defRelation, defReputation);
            return withDefender.WithAggressor(aggPenalty, aggRelation, aggReputation);
        }

        private static string KnownStock(JToken item, string key, ISet<string> stocks, string owner)
        {
            string id = ContentCheck.Text(item, key, owner);
            ContentCheck.Known(stocks, id, owner);
            return id;
        }

        private static double OptionalFraction(JToken item, string key, string owner)
        {
            return item[key] == null ? 0.0 : ContentCheck.Fraction(item, key, owner);
        }

        private static double OptionalNonNegative(JToken item, string key, string owner)
        {
            return item[key] == null ? 0.0 : NonNegative(item, key, owner);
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
