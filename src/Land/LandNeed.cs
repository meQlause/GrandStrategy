using System;

namespace GS.Land
{
    public readonly struct LandNeed : IEquatable<LandNeed>
    {
        public LandNeed(double development, double footprint, double ruin)
        {
            Development = development;
            Footprint = footprint;
            Ruin = ruin;
        }

        public double Development { get; }

        public double Footprint { get; }

        public double Ruin { get; }

        public static bool operator ==(LandNeed left, LandNeed right) => left.Equals(right);

        public static bool operator !=(LandNeed left, LandNeed right) => !left.Equals(right);

        public LandNeed Toward(LandNeed next, double part)
        {
            double development = Development + ((next.Development - Development) * part);
            double footprint = Footprint + ((next.Footprint - Footprint) * part);
            return new LandNeed(development, footprint, Ruin + ((next.Ruin - Ruin) * part));
        }

        public bool Equals(LandNeed other) =>
            Math.Abs(Development - other.Development) <= 1e-12
            && Math.Abs(Footprint - other.Footprint) <= 1e-12
            && Math.Abs(Ruin - other.Ruin) <= 1e-12;

        public override bool Equals(object? obj) => obj is LandNeed other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Development, Footprint, Ruin);
    }
}
