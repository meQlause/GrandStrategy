using System;
using System.Collections.Generic;

namespace GS.Data
{
    public sealed class SecessionRules
    {
        public double Threshold { get; internal set; }

        public double MaxParentStability { get; internal set; }

        public double AnnexedThreshold { get; internal set; }

        public double MaxAnnexedStability { get; internal set; }

        public double NeighborThreshold { get; internal set; }

        public int MinParentProvinces { get; internal set; }

        public double RelationPenalty { get; internal set; }

        public double StockShareScale { get; internal set; }

        public double ResearchInherit { get; internal set; }

        public double InitialStability { get; internal set; }

        public int CooldownYears { get; internal set; }

        public int AnnexGraceYears { get; internal set; }

        public IReadOnlyList<string> TransferStocks { get; internal set; } = Array.Empty<string>();

        public IReadOnlyList<string> Prefixes { get; internal set; } = Array.Empty<string>();

        public IReadOnlyList<string> Suffixes { get; internal set; } = Array.Empty<string>();
    }
}
