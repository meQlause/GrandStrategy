using System.Collections.Generic;

namespace GS.Sim
{
    internal sealed class ForecastPlan
    {
        public ForecastPlan(StreamKey key, int horizonYears, ISet<string> partners)
        {
            Key = key;
            HorizonYears = horizonYears;
            Partners = partners;
        }

        public StreamKey Key { get; }

        public int HorizonYears { get; }

        public ISet<string> Partners { get; }
    }
}
