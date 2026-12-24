using System.Collections.Generic;
using GS.Core;
using OpRule = GS.Core.EspionageOperationRule;
using Pair = System.ValueTuple<GS.Core.Country, GS.Core.Country>;

namespace GS.Sim
{
    internal static class EspionageOps
    {
        public static bool ApplyLive(DiplomacyStep step, DiplomacyMove move, string actorId, ModelSet models)
        {
            if (TryPrepare(step, move, actorId, models) is not Prepared prep)
            {
                return false;
            }

            EspionageOutcome estimate = Estimate(prep);
            EspionageOutcome outcome = EspionageMath.Resolve(estimate, step.NextRoll(), step.NextRoll());
            if (outcome.Succeeded)
            {
                ExecuteEffect(prep, prep.Operation.EffectMagnitude);
            }

            if (outcome.Detected)
            {
                ApplyDetection(prep, 1.0);
            }

            string status = outcome.Succeeded ? "berhasil" : "gagal";
            string detail =
                prep.Operation.OperationId + ":" + status + (outcome.Detected ? ":terdeteksi" : string.Empty);
            step.Record(new DiplomacyRecord(step.Year, actorId, move.TargetId, "spionase") { Detail = detail });
            return true;
        }

        public static EspionageOutcome? Odds(ModelSet models, (string Actor, string Target) pair, string operationId)
        {
            EspionageRules rules = models.Content.Diplomacy.Espionage;
            OpRule? operation = rules.IsActive ? rules.OperationOf(operationId) : null;
            bool hasBoth = models.ById.ContainsKey(pair.Actor) && models.ById.ContainsKey(pair.Target);
            if (operation == null || !hasBoth)
            {
                return null;
            }

            EspionageProfile attacker = ProfileOf(models, models.ById[pair.Actor]);
            EspionageProfile defender = ProfileOf(models, models.ById[pair.Target]);
            return EspionageMath.Estimate(rules, operation, attacker, defender);
        }

        public static void ApplyForecast(DiplomacyStep step, DiplomacyMove move, string actorId, ModelSet models)
        {
            if (TryPrepare(step, move, actorId, models) is not Prepared prep)
            {
                return;
            }

            EspionageOutcome estimate = Estimate(prep);
            double expected = estimate.SuccessChance * prep.Operation.EffectMagnitude;
            if (expected > 0.0)
            {
                ExecuteEffect(prep, expected);
            }

            ApplyDetection(prep, estimate.DetectChance);
        }

        private static Prepared? TryPrepare(DiplomacyStep step, DiplomacyMove move, string actorId, ModelSet models)
        {
            EspionageRules rules = step.Rules.Espionage;
            OpRule? operation = rules.IsActive && move.ExtraId != null ? rules.OperationOf(move.ExtraId) : null;
            Country? actor = FindCountry(step, models, actorId);
            Country? target = FindCountry(step, models, move.TargetId);
            string moneyId = models.Finance.Rules.Money.FundsStockId;
            if (operation == null || actor == null || target == null || actor.Ledger.Get(moneyId) < operation.MoneyCost)
            {
                return null;
            }

            actor.Ledger.Remove(moneyId, operation.MoneyCost);
            if (!step.IsForecast)
            {
                step.Book.MarkEspionageCooldown(actorId, move.TargetId, step.Year);
            }

            return new Prepared(step, models, (actor, target), operation);
        }

        private static Country? FindCountry(DiplomacyStep step, ModelSet models, string countryId)
        {
            if (step.IsForecast)
            {
                return models.War.FindCountry(countryId);
            }

            return models.War.FindCountry(countryId) ?? models.ById.GetValueOrDefault(countryId);
        }

        private static EspionageOutcome Estimate(Prepared prep)
        {
            EspionageProfile attacker = ProfileOf(prep.Models, prep.Actor);
            EspionageProfile defender = ProfileOf(prep.Models, prep.Target);
            return EspionageMath.Estimate(prep.Step.Rules.Espionage, prep.Operation, attacker, defender);
        }

        private static EspionageProfile ProfileOf(ModelSet models, Country country)
        {
            string id = country.CountryId;
            double research = (models.Research?.Progress(id) ?? 0.0) + TechScale.Edge(country, TechTargets.SpyReach);
            double aiLevel = AiStep.AutomationLevel(country, models, models.Research);
            int step = models.Finance.Knows(id)
                ? models.Finance.Policy(id).Steps.GetValueOrDefault(GovernanceKeys.Bureaucracy)
                : 0;
            double bureaucracy = models.Content.World.Politics.Actors.Bureaucracy.CapacityLevel(step);
            double shield = TechScale.Edge(country, TechTargets.SpyShield);
            return new EspionageProfile(research, aiLevel, bureaucracy + shield);
        }

        private static void ExecuteEffect(Prepared prep, double magnitude)
        {
            string opId = prep.Operation.OperationId;
            if (opId == DiplomacyKeys.StealTech)
            {
                prep.Models.Research?.StealKnowledge(prep.Actor.CountryId, prep.Target.CountryId, magnitude);
                return;
            }

            if (opId == DiplomacyKeys.Sabotage)
            {
                SabotageStocks(prep.Target, prep.Step.Rules.Espionage.SabotageTargets, magnitude);
                return;
            }

            if (opId != DiplomacyKeys.Propaganda)
            {
                return;
            }

            if (!prep.Step.IsForecast)
            {
                prep.Step.ApplyPropaganda(prep.Target, prep.Step.Year, magnitude);
                return;
            }

            string source = DiplomacyKeys.PropagandaSource;
            var mod = new Modifier(source, SocietyKeys.Stability, 1.0, -magnitude);
            prep.Target.Modifiers.Put(mod);
        }

        private static void SabotageStocks(Country target, IReadOnlyList<string> stockIds, double fraction)
        {
            for (int index = 0; index < stockIds.Count; index++)
            {
                string stockId = stockIds[index];
                target.Ledger.Remove(stockId, target.Ledger.Get(stockId) * fraction);
            }
        }

        private static void ApplyDetection(Prepared prep, double scale)
        {
            if (scale <= 0.0)
            {
                return;
            }

            OpRule operation = prep.Operation;
            if (operation.RelationPenalty > 0.0)
            {
                double penalty = -operation.RelationPenalty * scale;
                var cause = new RelationCause(RelationKinds.Rivalry, prep.Actor.CountryId, penalty);
                prep.Models.Trade.Relations.Nudge(prep.Target.CountryId, prep.Actor.CountryId, cause);
            }

            string repId = prep.Step.Rules.Espionage.ReputationStockId;
            if (operation.ReputationPenalty > 0.0 && !string.IsNullOrEmpty(repId))
            {
                prep.Actor.Ledger.Remove(repId, operation.ReputationPenalty * scale);
            }
        }

        private readonly struct Prepared
        {
            public Prepared(DiplomacyStep step, ModelSet models, Pair pair, OpRule operation)
            {
                Step = step;
                Models = models;
                Actor = pair.Item1;
                Target = pair.Item2;
                Operation = operation;
            }

            public DiplomacyStep Step { get; }
            public ModelSet Models { get; }
            public Country Actor { get; }
            public Country Target { get; }
            public OpRule Operation { get; }
        }
    }
}
