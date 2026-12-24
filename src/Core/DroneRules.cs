using System.Collections.Generic;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class DroneRules
    {
        public DroneRules(string stockId, DroneRates rates, DroneScreen screen, Amounts damage)
        {
            StockId = stockId;
            Rates = rates;
            Screen = screen;
            Damage = damage;
        }

        public static DroneRules None { get; } =
            new DroneRules(
                string.Empty,
                new DroneRates(0.0, 0.0, 0.0, 0.0),
                new DroneScreen(string.Empty, 0.0, 0.0, 0.0),
                new Dictionary<string, double>()
            );

        public string StockId { get; }

        public DroneRates Rates { get; }

        public DroneScreen Screen { get; }

        public Amounts Damage { get; }

        public bool IsActive => StockId.Length > 0;
    }
}
