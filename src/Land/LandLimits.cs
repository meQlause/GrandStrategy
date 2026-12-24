using System;

namespace GS.Land
{
    public readonly struct LandLimits
    {
        public LandLimits(double core, double urban, double suburb, double clear)
        {
            Core = core;
            Urban = urban;
            Suburb = suburb;
            Clear = clear;
        }

        public double Core { get; }

        public double Urban { get; }

        public double Suburb { get; }

        public double Clear { get; }

        public static LandLimits Of(LandOrder order, int province, LandShares shares)
        {
            LandOrder ranks = order ?? throw new ArgumentNullException(nameof(order));
            return new LandLimits(
                ranks.LimitOf(province, shares.Core),
                ranks.LimitOf(province, shares.Urban),
                ranks.LimitOf(province, shares.Suburb),
                ranks.LimitOf(province, shares.Clear)
            );
        }
    }
}
