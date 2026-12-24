using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class CapacityScaling
    {
        public CapacityScaling(string stockId, double elasticity, IReadOnlyCollection<string>? natural = null)
        {
            StockId = stockId;
            Elasticity = elasticity;
            Natural = natural ?? Array.Empty<string>();
        }

        public IReadOnlyCollection<string> Natural { get; }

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
