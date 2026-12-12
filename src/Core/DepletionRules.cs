using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class DepletionRules
    {
        public DepletionRules(IReadOnlyList<DepletionEntry> entries, double discoveryRate, double lowThreshold)
        {
            Entries = entries;
            DiscoveryRate = discoveryRate;
            LowThreshold = lowThreshold;
        }

        public static DepletionRules None { get; } = new DepletionRules(Array.Empty<DepletionEntry>(), 0.0, 0.0);

        public IReadOnlyList<DepletionEntry> Entries { get; }

        public double DiscoveryRate { get; }

        public double LowThreshold { get; }

        public bool IsActive => Entries.Count > 0;
    }
}
