namespace GS.Core
{
    public sealed class ProxyRules
    {
        public ProxyRules(double money, double ammo, double fuel, double equipment)
        {
            Money = money;
            Ammo = ammo;
            Fuel = fuel;
            Equipment = equipment;
        }

        public static ProxyRules None { get; } = new ProxyRules(0.0, 0.0, 0.0, 0.0);

        public double Money { get; }

        public double Ammo { get; }

        public double Fuel { get; }

        public double Equipment { get; }

        public double Cost { get; private set; }

        public double RelationGain { get; private set; }

        public double EnemyRelationPenalty { get; private set; }

        public double ReputationPenalty { get; private set; }

        public double MaxEnemyRelation { get; private set; } = 0.1;

        public string MoneyStockId { get; private set; } = string.Empty;

        public string ReputationStockId { get; private set; } = string.Empty;

        public bool IsActive => (Ammo > 0.0 || Fuel > 0.0 || Equipment > 0.0) && !string.IsNullOrEmpty(MoneyStockId);

        public ProxyRules WithImpact(double cost, double relationGain, double enemyPenalty, double reputationPenalty)
        {
            return new ProxyRules(Money, Ammo, Fuel, Equipment)
            {
                Cost = cost,
                RelationGain = relationGain,
                EnemyRelationPenalty = enemyPenalty,
                ReputationPenalty = reputationPenalty,
                MaxEnemyRelation = MaxEnemyRelation,
                MoneyStockId = MoneyStockId,
                ReputationStockId = ReputationStockId,
            };
        }

        public ProxyRules WithStocks(string moneyStockId, string reputationStockId, double maxEnemyRelation)
        {
            return new ProxyRules(Money, Ammo, Fuel, Equipment)
            {
                Cost = Cost,
                RelationGain = RelationGain,
                EnemyRelationPenalty = EnemyRelationPenalty,
                ReputationPenalty = ReputationPenalty,
                MaxEnemyRelation = maxEnemyRelation,
                MoneyStockId = moneyStockId,
                ReputationStockId = reputationStockId,
            };
        }
    }
}
