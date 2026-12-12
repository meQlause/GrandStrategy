using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class WarUpkeepRules
    {
        public WarUpkeepRules(string moneyStockId, string energyStockId, IReadOnlyList<MilitaryUpkeepItem> items)
        {
            MoneyStockId = moneyStockId;
            EnergyStockId = energyStockId;
            Items = items;
        }

        public static WarUpkeepRules None { get; } =
            new WarUpkeepRules(string.Empty, string.Empty, Array.Empty<MilitaryUpkeepItem>());

        public bool IsActive => Items.Count > 0;

        public string MoneyStockId { get; }

        public string EnergyStockId { get; }

        public IReadOnlyList<MilitaryUpkeepItem> Items { get; }
    }
}
