using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class CauseReport
    {
        public CauseReport(string countryId, string topic, double value, IReadOnlyList<CauseFactor> factors)
        {
            CountryId = countryId;
            Topic = topic;
            Value = value;
            Factors = factors;
        }

        public string CountryId { get; }

        public string Topic { get; }

        public double Value { get; }

        public IReadOnlyList<CauseFactor> Factors { get; }
    }
}
