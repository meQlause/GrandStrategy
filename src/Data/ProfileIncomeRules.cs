using System.Collections.Generic;

namespace GS.Data
{
    public sealed class ProfileIncomeRules
    {
        public double Half { get; internal set; } = 0.7;

        public double Rate { get; internal set; } = 0.12;

        public double HealthFloor { get; internal set; } = 0.4;

        public double IntegrationFloor { get; internal set; } = 0.4;

        public IReadOnlyDictionary<string, double> Initial { get; internal set; } = new Dictionary<string, double>();

        public double MigrationWeight { get; internal set; }

        public double SatisfactionWeight { get; internal set; }
    }
}
