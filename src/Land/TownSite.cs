using System;

namespace GS.Land
{
    public readonly struct TownSite : IEquatable<TownSite>
    {
        public TownSite(int cell, double birth, int cityIndex)
        {
            Cell = cell;
            Birth = birth;
            CityIndex = cityIndex;
        }

        public int Cell { get; }

        public double Birth { get; }

        public int CityIndex { get; }

        public bool IsReal => CityIndex >= 0;

        public static bool operator ==(TownSite left, TownSite right) => left.Equals(right);

        public static bool operator !=(TownSite left, TownSite right) => !left.Equals(right);

        public bool Equals(TownSite other) =>
            Cell == other.Cell && Math.Abs(Birth - other.Birth) <= 1e-12 && CityIndex == other.CityIndex;

        public override bool Equals(object? obj) => obj is TownSite other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Cell, Birth, CityIndex);
    }
}
