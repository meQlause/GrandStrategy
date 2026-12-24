using System;

namespace GS.Land
{
    public readonly struct LandLimits : IEquatable<LandLimits>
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

        public static bool operator ==(LandLimits left, LandLimits right) => left.Equals(right);

        public static bool operator !=(LandLimits left, LandLimits right) => !left.Equals(right);

        public static LandLimits From(LandOrder order, int province, LandShares shares)
        {
            LandOrder ranks = order ?? throw new ArgumentNullException(nameof(order));
            double core = ranks.LimitOf(province, shares.Core);
            double urban = ranks.LimitOf(province, shares.Urban);
            double suburb = ranks.LimitOf(province, shares.Suburb);
            return new LandLimits(core, urban, suburb, ranks.LimitOf(province, shares.Clear));
        }

        public bool Equals(LandLimits other) =>
            Math.Abs(Core - other.Core) <= 1e-12
            && Math.Abs(Urban - other.Urban) <= 1e-12
            && Math.Abs(Suburb - other.Suburb) <= 1e-12
            && Math.Abs(Clear - other.Clear) <= 1e-12;

        public override bool Equals(object? obj) => obj is LandLimits other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Core, Urban, Suburb, Clear);
    }
}
