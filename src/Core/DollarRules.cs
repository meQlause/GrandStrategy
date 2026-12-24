using System.Collections.Generic;

namespace GS.Core
{
    public sealed class DollarRules
    {
        public DollarRules(IReadOnlyDictionary<string, double> startGdp)
        {
            StartGdp = startGdp;
        }

        public static DollarRules None { get; } = new DollarRules(new Dictionary<string, double>());

        public IReadOnlyDictionary<string, double> StartGdp { get; }

        public bool IsActive => StartGdp.Count > 0;
    }
}
