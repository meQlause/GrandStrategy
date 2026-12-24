using System.Collections.Generic;

namespace GS.Data
{
    public sealed class CityStageRules
    {
        public IReadOnlyList<(double Knowledge, double Stage)> Knots { get; internal set; } =
            new List<(double Knowledge, double Stage)>();

        public double KnowledgeOffset { get; internal set; } = 1.0;

        public string BonusBranch { get; internal set; } = string.Empty;

        public int BonusTier { get; internal set; }

        public double BonusStage { get; internal set; }

        public double LevelLow { get; internal set; }

        public double LevelHigh { get; internal set; } = 1.0;

        public double BuiltLow { get; internal set; }

        public double BuiltHigh { get; internal set; } = 1.0;

        public double BuiltGain { get; internal set; }

        public double BuiltBase { get; internal set; }

        public double PaceUp { get; internal set; }

        public double PaceDown { get; internal set; }
    }
}
