using System;

namespace GS.Core
{
    public sealed class CapacityScaling
    {
        public CapacityScaling(string stockId, double elasticity)
        {
            StockId = stockId;
            Elasticity = elasticity;
        }

        public string StockId { get; }

        public double Elasticity { get; }

        public double Scale(double capacity, double capital, double reference)
        {
            if (reference <= 0.0)
            {
                return capacity;
            }

            return capacity * Math.Pow(Math.Max(0.0, capital) / reference, Elasticity);
        }
    }
}
