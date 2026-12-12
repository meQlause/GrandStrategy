using System.Collections.Generic;

namespace GS.Data
{
    public sealed class ProfileUrbanRules
    {
        public double Base { get; internal set; } = 0.25;

        public double Rate { get; internal set; } = 0.06;

        public double DensityScale { get; internal set; } = 0.25;

        public IReadOnlyDictionary<string, double> FocusBonuses { get; internal set; } =
            new Dictionary<string, double>();

        public IReadOnlyDictionary<string, double> Initial { get; internal set; } = new Dictionary<string, double>();

        public IReadOnlyDictionary<string, double> AgglomerationTargets { get; internal set; } =
            new Dictionary<string, double>();

        public string TradeFocus { get; internal set; } = string.Empty;

        public double TradeBonus { get; internal set; }

        public double ProductionRef { get; internal set; } = 0.4;

        public double DamageScale { get; internal set; }
    }
}
