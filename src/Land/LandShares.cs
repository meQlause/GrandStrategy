using System;

namespace GS.Land
{
    public readonly struct LandShares : IEquatable<LandShares>
    {
        private LandShares(double core, double urban, double suburb, double clear)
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

        public static bool operator ==(LandShares left, LandShares right) => left.Equals(right);

        public static bool operator !=(LandShares left, LandShares right) => !left.Equals(right);

        public static LandShares From(LandNeed need, double openCells, ShareRules rules)
        {
            ShareRules tuning = rules ?? throw new ArgumentNullException(nameof(rules));
            double level = need.Development;
            double density = need.Footprint / Math.Max(1.0, openCells);
            double crowded = 1.0 - Math.Exp(-tuning.Gain * density / tuning.UrbanMax);
            double peopled = Math.Sqrt(Math.Min(1.0, density / tuning.FloorDensity));
            double floor = tuning.FloorMax * peopled * Ease(tuning.FloorFrom, tuning.FloorTo, level);
            double urban = Math.Max(tuning.UrbanMax * crowded, floor);
            double suburb = Math.Min(1.0, urban * (1.0 + tuning.SuburbBase + (tuning.SuburbGain * level)));
            double field = tuning.ClearBase + (tuning.ClearGain * level * level);
            double clear = suburb + ((tuning.ClearMax - suburb) * Math.Min(1.0, field * Math.Sqrt(urban)));
            return new LandShares(urban * tuning.CoreShare * level * level, urban, suburb, Math.Max(suburb, clear));
        }

        public static double Ease(double from, double until, double value)
        {
            double part = Math.Clamp((value - from) / Math.Max(1e-9, until - from), 0.0, 1.0);
            return part * part * (3.0 - (2.0 * part));
        }

        public bool Equals(LandShares other) =>
            Math.Abs(Core - other.Core) <= 1e-12
            && Math.Abs(Urban - other.Urban) <= 1e-12
            && Math.Abs(Suburb - other.Suburb) <= 1e-12
            && Math.Abs(Clear - other.Clear) <= 1e-12;

        public override bool Equals(object? obj) => obj is LandShares other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Core, Urban, Suburb, Clear);
    }
}
