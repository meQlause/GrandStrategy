using System.Collections.Generic;

namespace GS.Data
{
    public sealed class ProfileHealthRules
    {
        public string StockId { get; internal set; } = string.Empty;

        public double Half { get; internal set; } = 0.4;

        public double Base { get; internal set; } = 0.4;

        public double Rate { get; internal set; } = 0.15;

        public double DamageWeight { get; internal set; } = 0.85;

        public IReadOnlyDictionary<string, double> Initial { get; internal set; } = new Dictionary<string, double>();

        public double ProductivityWeight { get; internal set; }

        public double ProductivityRef { get; internal set; } = 0.55;

        public double MinProductivity { get; internal set; } = 0.5;
    }
}
