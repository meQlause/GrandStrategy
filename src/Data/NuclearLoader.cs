using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using Ids = System.Collections.Generic.ISet<string>;

namespace GS.Data
{
    internal static class NuclearLoader
    {
        public static NuclearRules Load(JToken root, Ids stocks, Ids recipes, Ids damageKinds)
        {
            JToken? section = root["nuclear"];
            if (section == null)
            {
                return NuclearRules.None;
            }

            NuclearDelivery delivery = LoadDelivery(section, stocks);
            NuclearEscalation escalation = LoadEscalation(section, stocks, damageKinds);
            return new NuclearRules(delivery, escalation, LoadSecondStrike(section), LoadWinter(section, recipes));
        }

        private static NuclearDelivery LoadDelivery(JToken section, Ids stocks)
        {
            string stockId = KnownId(section, "stock", stocks, "nuclear");
            string branchId = ContentCheck.Text(section, "branch", "nuclear");
            int minTier = ContentCheck.Count(section, "minTier", "nuclear");
            double reachScale = NonNegative(section, "reachScale", "nuclear");
            var delivery = new NuclearDelivery(stockId, branchId, minTier, reachScale);
            return delivery.WithDefense(LoadDefense(section, stocks));
        }

        private static MissileDefense LoadDefense(JToken section, Ids stocks)
        {
            string? defenseStock = section.Value<string>("defenseStock");
            if (string.IsNullOrWhiteSpace(defenseStock))
            {
                return MissileDefense.None;
            }

            ContentCheck.Known(stocks, defenseStock, "nuclear");
            double cost = ContentCheck.Fraction(section, "defenseCost", "nuclear");
            double intercept = NonNegative(section, "intercept", "nuclear");
            return new MissileDefense(defenseStock, cost, intercept, NonNegative(section, "speedScale", "nuclear"));
        }

        private static NuclearEscalation LoadEscalation(JToken section, Ids stocks, Ids damageKinds)
        {
            string reputation = KnownId(section, "reputationStock", stocks, "nuclear");
            string fallout = KnownId(section, "falloutStock", damageKinds, "nuclear");
            JToken threatNode = section["threat"] ?? throw new InvalidDataException("nuclear needs 'threat'");
            NuclearThreatRule threat = LoadThreat(threatNode, "nuclear threat");
            NuclearStrikeRule tactical = LoadStrike(section, "tactical", damageKinds, fallout);
            NuclearStrikeRule strategic = LoadStrike(section, "strategic", damageKinds, fallout);
            return new NuclearEscalation(reputation, threat, tactical, strategic);
        }

        private static NuclearStrikeRule LoadStrike(JToken section, string key, Ids damageKinds, string fallout)
        {
            string owner = "nuclear " + key;
            JToken item = section[key] ?? throw new InvalidDataException("nuclear needs '" + key + "'");
            NuclearThreatRule costs = LoadThreat(item, owner);
            double warheads = ContentCheck.Positive(item, "warheads", owner);
            double soot = NonNegative(item, "soot", owner);
            var payload = new NuclearPayload(warheads, soot, ContentCheck.Rate(item, "falloutSpread", owner));
            Dictionary<string, double> damage = ContentCheck.Amounts(item, "damage", damageKinds, true);
            if (damage.Values.Any(fraction => fraction > 1.0))
            {
                throw new InvalidDataException(owner + " damage must be a fraction");
            }

            return new NuclearStrikeRule(costs, payload, damage, fallout);
        }

        private static NuclearThreatRule LoadThreat(JToken item, string owner)
        {
            double capital = NonNegative(item, "capitalCost", owner);
            double reputation = NonNegative(item, "reputationPenalty", owner);
            double relation = ContentCheck.Number(item, "relationPenalty", owner);
            if (relation > 0.0)
            {
                throw new InvalidDataException(owner + " needs non-positive 'relationPenalty'");
            }

            return new NuclearThreatRule(capital, reputation, relation);
        }

        private static SecondStrikeRules LoadSecondStrike(JToken section)
        {
            const string Owner = "nuclear secondStrike";
            JToken item = section["secondStrike"] ?? throw new InvalidDataException("nuclear needs 'secondStrike'");
            double minStock = ContentCheck.Positive(item, "minStock", Owner);
            double fraction = ContentCheck.Fraction(item, "retaliateFraction", Owner);
            return new SecondStrikeRules(minStock, fraction, ContentCheck.Positive(item, "retaliateWarheads", Owner));
        }

        private static NuclearWinterRules LoadWinter(JToken section, Ids recipes)
        {
            const string Owner = "nuclear winter";
            JToken item = section["winter"] ?? throw new InvalidDataException("nuclear needs 'winter'");
            string recipe = KnownId(item, "recipe", recipes, Owner);
            double decay = ContentCheck.Fraction(item, "decayPerYear", Owner);
            double maxPenalty = ContentCheck.Fraction(item, "maxFarmPenalty", Owner);
            return new NuclearWinterRules(recipe, decay, maxPenalty, ContentCheck.Positive(item, "halfSoot", Owner));
        }

        private static string KnownId(JToken item, string key, Ids known, string owner)
        {
            string id = ContentCheck.Text(item, key, owner);
            ContentCheck.Known(known, id, owner);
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
