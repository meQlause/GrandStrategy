using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class SocialProfile
    {
        public SocialProfile(double direction, double stability, Amounts shares)
        {
            Direction = direction;
            Stability = stability;
            Shares = shares;
        }

        public double Direction { get; }

        public double Stability { get; }

        public Amounts Shares { get; }
    }
}
