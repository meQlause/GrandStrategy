using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class ScoringRules
    {
        public ScoringRules(ScoringWeights weights, Amounts objectives, Amounts risks, ForecastRules forecast)
        {
            Weights = weights;
            Objectives = objectives;
            Risks = risks;
            Forecast = forecast;
        }

        public ScoringWeights Weights { get; }

        public Amounts Objectives { get; }

        public Amounts Risks { get; }

        public ForecastRules Forecast { get; }
    }
}
