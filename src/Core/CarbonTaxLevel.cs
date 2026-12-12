using System;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class CarbonTaxLevel
    {
        public CarbonTaxLevel(double emissionCut, double revenueRate, Amounts modifiers)
        {
            EmissionCut = emissionCut;
            RevenueRate = revenueRate;
            Modifiers = modifiers ?? throw new ArgumentNullException(nameof(modifiers));
        }

        public double EmissionCut { get; }

        public double RevenueRate { get; }

        public Amounts Modifiers { get; }
    }
}
