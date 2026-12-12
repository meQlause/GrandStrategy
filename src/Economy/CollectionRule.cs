using System;

namespace GS.Economy
{
    internal static class CollectionRule
    {
        public static double Informal(double baseShare, double schooling, double half)
        {
            return baseShare * half / (half + Math.Max(0.0, schooling));
        }

        public static double Direct(double informal)
        {
            return 1.0 - informal;
        }

        public static double Compliance(double rate, double avoidance)
        {
            return 1.0 - Math.Min(1.0, Math.Max(0.0, avoidance * rate));
        }

        public static double Indirect(double informal, double exposure)
        {
            return 1.0 - (informal * exposure);
        }
    }
}
