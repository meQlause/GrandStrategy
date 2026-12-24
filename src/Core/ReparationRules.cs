using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ReparationRules
    {
        public ReparationRules(double share, IReadOnlyList<string> stockIds)
        {
            Share = share;
            StockIds = stockIds;
        }

        public static ReparationRules None { get; } = new ReparationRules(0.0, new List<string>());

        public double Share { get; }

        public IReadOnlyList<string> StockIds { get; }
    }
}
