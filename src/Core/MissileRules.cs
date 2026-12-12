using System.Collections.Generic;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class MissileRules
    {
        private static readonly MissileRates EmptyRates = new MissileRates(0.0, 0.0, new Dictionary<string, double>());

        public MissileRules(string stockId, string branchId, MissileRates rates, MissileDefense? defense = null)
        {
            StockId = stockId;
            BranchId = branchId;
            Rates = rates;
            Defense = defense ?? MissileDefense.None;
        }

        public static MissileRules None { get; } =
            new MissileRules(string.Empty, string.Empty, EmptyRates, MissileDefense.None);

        public string StockId { get; }

        public string BranchId { get; }

        public MissileRates Rates { get; }

        public MissileDefense Defense { get; }

        public double FireRate => Rates.FireRate;

        public double ReachScale => Rates.ReachScale;

        public Amounts Damage => Rates.Damage;

        public bool IsActive => !string.IsNullOrEmpty(StockId);
    }
}
