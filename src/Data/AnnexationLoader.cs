using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class AnnexationLoader
    {
        public static AnnexationRules Load(JToken root, ISet<string> stockIds)
        {
            const string Owner = "war annexation";
            JToken? section = root["annexation"];
            if (section == null)
            {
                return AnnexationRules.None;
            }

            AnnexReputation reputation = Reputation(section, stockIds, Owner);
            AnnexDiplomacy diplomacy = Diplomacy(section, Owner);
            AnnexStability stability = Stability(section, Owner);
            return new AnnexationRules(reputation, diplomacy, stability);
        }

        private static AnnexReputation Reputation(JToken section, ISet<string> stockIds, string owner)
        {
            string reputationStock = KnownStock(section, "reputationStock", stockIds, owner);
            string moneyStock = KnownStock(section, "moneyStock", stockIds, owner);
            double reputation = NonNegative(section, "reputationPerProvince", owner);
            double cost = NonNegative(section, "integrationCostPerProvince", owner);
            return new AnnexReputation(reputationStock, moneyStock, reputation, cost);
        }

        private static AnnexDiplomacy Diplomacy(JToken section, string owner)
        {
            double relation = ContentCheck.Fraction(section, "relationPerProvince", owner);
            double maxRelation = ContentCheck.Fraction(section, "maxRelationPenalty", owner);
            double separatism = ContentCheck.Fraction(section, "initialSeparatism", owner);
            return new AnnexDiplomacy(relation, maxRelation, separatism);
        }

        private static AnnexStability Stability(JToken section, string owner)
        {
            double perProvince = ContentCheck.Fraction(section, "stabilityPerProvince", owner);
            double maxPenalty = ContentCheck.Fraction(section, "maxStabilityPenalty", owner);
            double decay = ContentCheck.Fraction(section, "stabilityDecayPerYear", owner);
            return new AnnexStability(perProvince, maxPenalty, decay);
        }

        private static string KnownStock(JToken item, string key, ISet<string> stocks, string owner)
        {
            string id = ContentCheck.Text(item, key, owner);
            ContentCheck.Known(stocks, id, owner);
            return id;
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
