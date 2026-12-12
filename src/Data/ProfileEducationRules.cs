using System.Collections.Generic;

namespace GS.Data
{
    public sealed class ProfileEducationRules
    {
        public string StockId { get; internal set; } = string.Empty;

        public double Half { get; internal set; } = 0.8;

        public double Base { get; internal set; } = 0.3;

        public double Rate { get; internal set; } = 0.1;

        public string FocusId { get; internal set; } = string.Empty;

        public double FocusBonus { get; internal set; }

        public double DamagePenalty { get; internal set; }

        public IReadOnlyDictionary<string, double> Initial { get; internal set; } = new Dictionary<string, double>();

        public double CampusBase { get; internal set; } = 0.5;

        public double CampusScale { get; internal set; } = 1.0;

        public IReadOnlyDictionary<string, double> ProductionTargets { get; internal set; } =
            new Dictionary<string, double>();

        public double ProductionRef { get; internal set; } = 0.4;
    }
}
