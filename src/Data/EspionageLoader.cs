using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class EspionageLoader
    {
        private const string Owner = "espionage";

        public static EspionageRules Load(JToken section)
        {
            int cooldown = ContentCheck.Count(section, "actionCooldownYears", Owner);
            int maxTargets = ContentCheck.Count(section, "maxTargetsPerTurn", Owner);
            string aiBranchId = ContentCheck.Text(section, "aiBranchId", Owner);
            string reputationStockId = ContentCheck.Text(section, "reputationStockId", Owner);
            double techWeight = DiplomacyLoader.NonNegative(section, "techEdgeWeight", Owner);
            double defenseWeight = DiplomacyLoader.NonNegative(section, "defenseWeight", Owner);
            double detectDefense = DiplomacyLoader.NonNegative(section, "detectDefenseWeight", Owner);
            double detectAttacker = DiplomacyLoader.NonNegative(section, "detectAttackerWeight", Owner);
            (double minSuccess, double maxSuccess) = Range(section, "minSuccessChance", "maxSuccessChance");
            (double minDetect, double maxDetect) = Range(section, "minDetectChance", "maxDetectChance");
            int propagandaDuration = section.Value<int?>("propagandaDurationYears") ?? 2;
            if (propagandaDuration < 1)
            {
                throw new InvalidDataException(Owner + " needs 'propagandaDurationYears' >= 1");
            }

            List<string> sabotageTargets = LoadTargets(section);
            List<EspionageOperationRule> operations = LoadOperations(section);
            return new EspionageRules(cooldown, maxTargets, aiBranchId, reputationStockId)
                .WithWeights(techWeight, defenseWeight, detectDefense, detectAttacker)
                .WithClamp(minSuccess, maxSuccess, minDetect, maxDetect)
                .WithTargets(propagandaDuration, sabotageTargets)
                .WithOperations(operations);
        }

        private static List<string> LoadTargets(JToken section)
        {
            var targets = new List<string>();
            JToken? token = section["sabotageTargets"];
            if (token == null)
            {
                return targets;
            }

            foreach (JToken item in token.Children())
            {
                string? stockId = item.Value<string>();
                if (string.IsNullOrWhiteSpace(stockId))
                {
                    throw new InvalidDataException(Owner + " sabotageTargets cannot contain empty text");
                }

                targets.Add(stockId);
            }

            return targets;
        }

        private static (double Min, double Max) Range(JToken section, string minKey, string maxKey)
        {
            double minValue = ContentCheck.Fraction(section, minKey, Owner);
            double maxValue = ContentCheck.Fraction(section, maxKey, Owner);
            if (maxValue < minValue)
            {
                throw new InvalidDataException(Owner + " needs '" + maxKey + "' >= '" + minKey + "'");
            }

            return (minValue, maxValue);
        }

        private static List<EspionageOperationRule> LoadOperations(JToken section)
        {
            var operations = new List<EspionageOperationRule>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "operations"))
            {
                string id = ContentCheck.Text(item, "id", Owner);
                ContentCheck.Unique(seen, id, "espionage operation");
                operations.Add(ReadOperation(item, id));
            }

            if (operations.Count == 0)
            {
                throw new InvalidDataException(Owner + " needs at least one entry in 'operations'");
            }

            return operations;
        }

        private static EspionageOperationRule ReadOperation(JToken item, string id)
        {
            double capitalCost = DiplomacyLoader.NonNegative(item, "capitalCost", id);
            double moneyCost = DiplomacyLoader.NonNegative(item, "moneyCost", id);
            double baseSuccess = ContentCheck.Fraction(item, "baseSuccess", id);
            double baseDetect = ContentCheck.Fraction(item, "baseDetect", id);
            double relation = ContentCheck.Fraction(item, "relationPenalty", id);
            double reputation = DiplomacyLoader.NonNegative(item, "reputationPenalty", id);
            double effect = ContentCheck.Fraction(item, "effectMagnitude", id);
            var created = new EspionageOperationRule(id, capitalCost, moneyCost, baseSuccess);
            return created.WithEffects(baseDetect, relation, reputation, effect);
        }
    }
}
