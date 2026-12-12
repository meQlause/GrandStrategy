using System;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Data
{
    public sealed class FocusAffinity
    {
        public FocusAffinity(Amounts terrain, Amounts stocks, Amounts technology, FocusShares shares)
        {
            _ = shares ?? throw new ArgumentNullException(nameof(shares));
            Terrain = terrain;
            Stocks = stocks;
            Technology = technology;
            Population = shares.Population;
            Resources = shares.Resources;
        }

        public Amounts Terrain { get; }

        public Amounts Stocks { get; }

        public Amounts Technology { get; }

        public double Population { get; }

        public double Resources { get; }
    }
}
