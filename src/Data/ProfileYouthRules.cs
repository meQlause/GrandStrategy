using System.Collections.Generic;

namespace GS.Data
{
    public sealed class ProfileYouthRules
    {
        public double Base { get; internal set; } = 0.8;

        public double Rate { get; internal set; } = 0.05;

        public double EducationWeight { get; internal set; } = 0.3;

        public double UrbanizationWeight { get; internal set; } = 0.25;

        public double MigrationBonus { get; internal set; } = 0.2;

        public IReadOnlyDictionary<string, double> Initial { get; internal set; } = new Dictionary<string, double>();
    }
}
