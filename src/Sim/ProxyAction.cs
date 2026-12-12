using System;
using GS.Core;

namespace GS.Sim
{
    internal static class ProxyAction
    {
        public static bool CanFund(Country donor, WarStocks stocks, ProxyRules proxy)
        {
            StockLedger ledger = donor.Ledger;
            return ledger.Get(proxy.MoneyStockId) >= proxy.Money
                && ledger.Get(stocks.AmmoId) >= proxy.Ammo
                && ledger.Get(stocks.FuelId) >= proxy.Fuel
                && ledger.Get(stocks.EquipmentId) >= proxy.Equipment;
        }

        public static void Execute(WarField field, WarMove move, string actorId)
        {
            ProxyRules proxy = field.Rules.Proxy;
            if (!proxy.IsActive || !CanExecute(field, actorId, move.TargetId, proxy))
            {
                return;
            }

            Front targetFront = field.Book.FrontOf(move.TargetId)!;
            string enemyId = targetFront.Other(move.TargetId);
            Country donor = field.Countries[actorId];
            Country recipient = field.Countries[move.TargetId];
            Transfer(donor, recipient, field.Rules.Stocks, proxy);
            ApplyRelations(field, actorId, move.TargetId, enemyId);
            donor.Ledger.Remove(proxy.ReputationStockId, Math.Max(0.0, proxy.ReputationPenalty));
            if (field.Relations.Get(actorId, enemyId) < proxy.MaxEnemyRelation)
            {
                field.AddDefenseAid(actorId, 1.4);
            }

            field.Events.Add(WarEvent.ProxySent(field.Year, actorId, move.TargetId));
        }

        private static bool CanExecute(WarField field, string actorId, string targetId, ProxyRules proxy)
        {
            Front? targetFront = field.Book.FrontOf(targetId);
            if (actorId == targetId || targetFront == null || targetFront.Involves(actorId))
            {
                return false;
            }

            if (!field.Countries.ContainsKey(actorId) || !field.Countries.ContainsKey(targetId))
            {
                return false;
            }

            return CanFund(field.Countries[actorId], field.Rules.Stocks, proxy);
        }

        private static void Transfer(Country donor, Country recipient, WarStocks stocks, ProxyRules proxy)
        {
            MoveStock(donor, recipient, proxy.MoneyStockId, proxy.Money);
            MoveStock(donor, recipient, stocks.AmmoId, proxy.Ammo);
            MoveStock(donor, recipient, stocks.FuelId, proxy.Fuel);
            MoveStock(donor, recipient, stocks.EquipmentId, proxy.Equipment);
        }

        private static void MoveStock(Country donor, Country recipient, string stockId, double amount)
        {
            if (amount > 0.0 && !string.IsNullOrEmpty(stockId))
            {
                recipient.Ledger.Add(stockId, donor.Ledger.Remove(stockId, amount));
            }
        }

        private static void ApplyRelations(WarField field, string donorId, string targetId, string enemyId)
        {
            ProxyRules proxy = field.Rules.Proxy;
            var support = new RelationCause(RelationKinds.Aid, donorId, proxy.RelationGain);
            field.Relations.Nudge(donorId, targetId, support);
            field.Relations.Nudge(targetId, donorId, support);
            var hostility = new RelationCause(RelationKinds.War, donorId, -proxy.EnemyRelationPenalty);
            field.Relations.Nudge(enemyId, donorId, hostility);
        }
    }
}
