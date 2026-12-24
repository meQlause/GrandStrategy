using System;

namespace GS.Land
{
    public readonly struct ProvinceSeat : IEquatable<ProvinceSeat>
    {
        public ProvinceSeat(string provinceId, string homeId, double peopleShare)
        {
            ProvinceId = provinceId;
            HomeId = homeId;
            PeopleShare = peopleShare;
        }

        public string ProvinceId { get; }

        public string HomeId { get; }

        public double PeopleShare { get; }

        public static bool operator ==(ProvinceSeat left, ProvinceSeat right) => left.Equals(right);

        public static bool operator !=(ProvinceSeat left, ProvinceSeat right) => !left.Equals(right);

        public bool Equals(ProvinceSeat other) =>
            ProvinceId == other.ProvinceId
            && HomeId == other.HomeId
            && Math.Abs(PeopleShare - other.PeopleShare) <= 1e-12;

        public override bool Equals(object? obj) => obj is ProvinceSeat other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(ProvinceId, HomeId, PeopleShare);
    }
}
