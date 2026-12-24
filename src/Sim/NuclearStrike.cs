using System;
using GS.Core;

namespace GS.Sim
{
    internal static class NuclearStrike
    {
        public static void Execute(WarField field, WarMove move, string actorId)
        {
            NuclearRules nuclear = field.Rules.Combat.Field.Nuclear;
            if (!nuclear.IsActive || !CanStrike(field, actorId, move.TargetId))
            {
                return;
            }

            if (move.Kind == WarMoveKind.NuclearThreat)
            {
                NuclearEscalation escalation = nuclear.Escalation;
                Penalize(field, field.Countries[actorId], escalation.ReputationStockId, escalation.Threat);
                field.Events.Add(WarEvent.NuclearThreat(field.Year, actorId, move.TargetId));
                return;
            }

            Launch(field, move, actorId, nuclear);
        }

        private static bool CanStrike(WarField field, string actorId, string targetId)
        {
            return field.Countries.ContainsKey(actorId)
                && field.Countries.ContainsKey(targetId)
                && field.Map.Holds(actorId)
                && field.Map.Holds(targetId);
        }

        private static void Launch(WarField field, WarMove move, string actorId, NuclearRules nuclear)
        {
            bool isStrategic = move.Kind == WarMoveKind.NuclearStrategic;
            NuclearStrikeRule rule = isStrategic ? nuclear.Escalation.Strategic : nuclear.Escalation.Tactical;
            Country actor = field.Countries[actorId];
            double fired = actor.Ledger.Remove(nuclear.Delivery.StockId, rule.Payload.Warheads);
            if (fired <= 0.0)
            {
                return;
            }

            string target = Strike(field, new NuclearSalvo(actorId, move.TargetId, fired, rule)) ?? string.Empty;
            Penalize(field, actor, nuclear.Escalation.ReputationStockId, rule.Costs);
            WarEvent note = isStrategic
                ? WarEvent.NuclearStrategic(field.Year, actorId, move.TargetId, target)
                : WarEvent.NuclearTactical(field.Year, actorId, move.TargetId, target);
            field.Events.Add(note);
            SecondStrike(field, move.TargetId, actorId);
        }

        private static void SecondStrike(WarField field, string retaliatorId, string targetId)
        {
            NuclearRules nuclear = field.Rules.Combat.Field.Nuclear;
            SecondStrikeRules rules = nuclear.SecondStrike;
            StockLedger defender = field.Countries[retaliatorId].Ledger;
            double stock = defender.Get(nuclear.Delivery.StockId);
            if (stock < rules.MinStock || rules.MinStock <= 0.0)
            {
                return;
            }

            double scaled = Math.Max(rules.MinStock, stock * rules.RetaliateFraction);
            double desired = Math.Min(rules.RetaliateWarheads, scaled);
            double fired = defender.Remove(nuclear.Delivery.StockId, desired);
            if (fired <= 0.0)
            {
                return;
            }

            var salvo = new NuclearSalvo(retaliatorId, targetId, fired, nuclear.Escalation.Strategic);
            string province = Strike(field, salvo) ?? string.Empty;
            field.Events.Add(WarEvent.SecondStrike(field.Year, retaliatorId, targetId, province));
        }

        private static string? Strike(WarField field, NuclearSalvo salvo)
        {
            NuclearDelivery delivery = field.Rules.Combat.Field.Nuclear.Delivery;
            double speed = field.AxisOf(salvo.AttackerId, delivery.BranchId, ResearchKeys.SpeedAxis);
            Country defender = field.Countries[salvo.DefenderId];
            var incoming = new StrikeSalvo(salvo.Fired, speed, 1.0);
            double surviving = StrikeMath.Defend(field, defender, delivery.Defense, incoming);
            double reach = field.AxisOf(salvo.AttackerId, delivery.BranchId, ResearchKeys.ReachAxis);
            var query = new StrikeQuery(salvo.AttackerId, salvo.DefenderId, reach, delivery.ReachScale);
            string? target = MissileTargets.Select(field, query, salvo.Rule.Damage);
            double power = field.AxisOf(salvo.AttackerId, delivery.BranchId, ResearchKeys.PowerAxis);
            double boost = TechScale.Read(field.Countries[salvo.AttackerId], TechTargets.Warhead);
            double pressure = surviving * (1.0 + power) * boost;
            StrikeMath.Inflict(field.Damage, salvo.Rule.Damage, target, pressure);
            SpreadFallout(field, salvo.Rule, target, pressure);
            field.Winter.AddSoot(salvo.Rule.Payload.Soot * (salvo.Fired / salvo.Rule.Payload.Warheads));
            field.Winter.Apply(field.Countries.Values);
            return target;
        }

        private static void SpreadFallout(WarField field, NuclearStrikeRule rule, string? target, double pressure)
        {
            double spread = rule.Payload.FalloutSpread;
            if (target == null || pressure <= 0.0 || spread <= 0.0)
            {
                return;
            }

            if (!rule.Damage.TryGetValue(rule.FalloutStockId, out double rate))
            {
                return;
            }

            double fallout = StrikeMath.PeriodFraction(rate, pressure) * spread;
            foreach (string neighbourId in field.Map.Province(target).NeighbourIds)
            {
                field.Damage.Inflict(neighbourId, rule.FalloutStockId, fallout);
            }
        }

        private static void Penalize(WarField field, Country actor, string reputationId, NuclearThreatRule penalty)
        {
            actor.Ledger.Remove(reputationId, penalty.ReputationPenalty);
            if (penalty.RelationPenalty == 0.0)
            {
                return;
            }

            var cause = new RelationCause(RelationKinds.Nuclear, actor.CountryId, penalty.RelationPenalty);
            foreach (string otherId in field.Relations.Ids)
            {
                if (otherId != actor.CountryId)
                {
                    field.Relations.Nudge(otherId, actor.CountryId, cause);
                }
            }
        }

        private readonly struct NuclearSalvo
        {
            public NuclearSalvo(string attackerId, string defenderId, double fired, NuclearStrikeRule rule)
            {
                AttackerId = attackerId;
                DefenderId = defenderId;
                Fired = fired;
                Rule = rule;
            }

            public string AttackerId { get; }

            public string DefenderId { get; }

            public double Fired { get; }

            public NuclearStrikeRule Rule { get; }
        }
    }
}
