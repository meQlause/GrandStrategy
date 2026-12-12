using System.Collections.Generic;

namespace GS.Core
{
    public sealed class SocietyReporting
    {
        public SocietyReporting(IReadOnlyList<StabilityBand> bands, int traceSize)
        {
            Bands = bands;
            TraceSize = traceSize;
        }

        public IReadOnlyList<StabilityBand> Bands { get; }

        public int TraceSize { get; }
    }
}
