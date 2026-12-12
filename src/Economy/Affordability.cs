using System;

namespace GS.Economy
{
    internal static class Affordability
    {
        public static double Factor(double money, double cost)
        {
            return cost > 0.0 ? Math.Min(1.0, Math.Max(0.0, money) / cost) : 1.0;
        }
    }
}
