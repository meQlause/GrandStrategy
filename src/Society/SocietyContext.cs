using System;

namespace GS.Society
{
    public struct SocietyContext : IEquatable<SocietyContext>
    {
        public double CivilLiberty { get; set; }

        public double Bureaucracy { get; set; }

        public double Automation { get; set; }

        public bool IsReformist { get; set; }

        public double MilitaryPowerShare { get; set; }

        public static bool operator ==(SocietyContext left, SocietyContext right) => left.Equals(right);

        public static bool operator !=(SocietyContext left, SocietyContext right) => !left.Equals(right);

        public bool Equals(SocietyContext other)
        {
            return Math.Abs(CivilLiberty - other.CivilLiberty) <= 1e-12
                && Math.Abs(Bureaucracy - other.Bureaucracy) <= 1e-12
                && Math.Abs(Automation - other.Automation) <= 1e-12
                && IsReformist == other.IsReformist
                && Math.Abs(MilitaryPowerShare - other.MilitaryPowerShare) <= 1e-12;
        }

        public override bool Equals(object? obj) => obj is SocietyContext other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(CivilLiberty, Bureaucracy, Automation, IsReformist, MilitaryPowerShare);
    }
}
