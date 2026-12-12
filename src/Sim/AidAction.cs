using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal static class AidAction
    {
        public static void Execute(WarField field, WarMove move, string actorId)
        {
            AidRules aid = field.Rules.Aid;
            if (!aid.IsActive || !CanSend(field, actorId, move.TargetId) || !CanFund(field, actorId, aid.Package))
            {
                return;
            }

            Country donor = field.Countries[actorId];
            Country recipient = field.Countries[move.TargetId];
            Transfer(donor, recipient, aid.Package);
            ApplyImpact(field, donor, move.TargetId, aid.Impact);
            Boost(field, recipient, aid.Impact.Boost);
            field.Events.Add(WarEvent.AidSent(field.Year, actorId, move.TargetId));
        }

        private static void ApplyImpact(WarField field, Country donor, string targetId, AidImpact impact)
        {
            string actorId = donor.CountryId;
            Front? targetFront = field.Book.FrontOf(targetId);
            bool isDefender = targetFront != null && targetFront.SideB == targetId;
            bool isAggressor = targetFront != null && targetFront.SideA == targetId;
            double relationGain = impact.RelationGain + (isDefender ? impact.DefenderRelationGain : 0.0);
            NudgeRelations(field, actorId, targetId, relationGain);
            ApplyReputation(donor, impact.ReputationStockId, ReputationDelta(impact, isDefender, isAggressor));
            ApplyStanding(field, actorId, StandingDelta(impact, isDefender, isAggressor));
            if (isAggressor && impact.AggressorRelationPenalty > 0.0)
            {
                PenalizeVictimRelation(field, targetFront!.SideB, actorId, impact.AggressorRelationPenalty);
            }
        }

        private static double ReputationDelta(AidImpact impact, bool isDefender, bool isAggressor)
        {
            double gain = impact.ReputationGain + (isDefender ? impact.DefenderReputationGain : 0.0);
            return gain - (isAggressor ? impact.AggressorReputationPenalty : 0.0);
        }

        private static double StandingDelta(AidImpact impact, bool isDefender, bool isAggressor)
        {
            return (isDefender ? impact.DefenderBonus : 0.0) - (isAggressor ? impact.AggressorPenalty : 0.0);
        }

        private static void ApplyStanding(WarField field, string actorId, double delta)
        {
            if (delta != 0.0)
            {
                field.AddDefenseAid(actorId, delta);
            }
        }

        private static void ApplyReputation(Country donor, string stockId, double delta)
        {
            if (delta >= 0.0)
            {
                donor.Ledger.Add(stockId, delta);
            }
            else
            {
                donor.Ledger.Remove(stockId, -delta);
            }
        }

        private static void PenalizeVictimRelation(WarField field, string victimId, string actorId, double penalty)
        {
            var cause = new RelationCause(RelationKinds.Aid, actorId, -penalty);
            field.Relations.Nudge(victimId, actorId, cause);
        }

        private static bool CanSend(WarField field, string actorId, string targetId)
        {
            return actorId != targetId
                && field.Countries.ContainsKey(actorId)
                && field.Countries.ContainsKey(targetId)
                && field.Book.FrontOf(actorId)?.Involves(targetId) != true;
        }

        private static bool CanFund(WarField field, string actorId, AidPackage package)
        {
            StockLedger ledger = field.Countries[actorId].Ledger;
            return ledger.Get(package.MoneyStockId) >= package.Money
                && ledger.Get(package.GoodsStockId) >= package.Goods;
        }

        private static void Transfer(Country donor, Country recipient, AidPackage package)
        {
            recipient.Ledger.Add(package.MoneyStockId, donor.Ledger.Remove(package.MoneyStockId, package.Money));
            recipient.Ledger.Add(package.GoodsStockId, donor.Ledger.Remove(package.GoodsStockId, package.Goods));
        }

        private static void NudgeRelations(WarField field, string donorId, string recipientId, double gain)
        {
            var cause = new RelationCause(RelationKinds.Aid, donorId, gain);
            field.Relations.Nudge(donorId, recipientId, cause);
            field.Relations.Nudge(recipientId, donorId, cause);
        }

        private static void Boost(WarField field, Country recipient, double boost)
        {
            var modifier = new Modifier(MilitaryKeys.AidSource, MilitaryKeys.Reconstruction, 1.0 + boost, 0.0);
            recipient.Modifiers.Put(modifier);
            foreach (string provinceId in field.Map.HeldBy(recipient.CountryId).ToList())
            {
                field.Damage.Repair(provinceId, recipient);
            }
        }
    }
}
