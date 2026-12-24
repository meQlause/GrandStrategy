using System;

namespace GS.Core
{
    public sealed class HomeRules
    {
        public HomeRules(double yearlyLoss, double elasticity, double maxFactor)
        {
            YearlyLoss = yearlyLoss;
            Elasticity = elasticity;
            MaxFactor = maxFactor;
        }

        public static HomeRules None { get; } = new HomeRules(0.0, 0.0, 1.0);

        public bool IsActive => Elasticity > 0.0;

        public double YearlyLoss { get; }

        public double Elasticity { get; }

        public double MaxFactor { get; }

        public double BirthFactor(double room) =>
            IsActive ? Math.Min(MaxFactor, Math.Pow(Math.Max(1.0, room), Elasticity)) : 1.0;

        public double NextRoom(double room, double growth, double years)
        {
            if (!IsActive)
            {
                return 1.0;
            }

            double vacated = room / Math.Max(0.01, 1.0 + (growth * years));
            double kept = 1.0 + ((vacated - 1.0) * (1.0 - (YearlyLoss * years)));
            return Math.Max(1.0, kept);
        }
    }
}
