using System;

namespace GS.Core
{
    public sealed class TransitionCurve
    {
        public TransitionCurve(TransitionCurves curves, double floor, string schoolingStockId)
        {
            Curves = curves;
            Floor = floor;
            SchoolingStockId = schoolingStockId;
        }

        public TransitionCurves Curves { get; }

        public double Floor { get; }

        public string SchoolingStockId { get; }

        public double Birth(double baseRate, LivingConditions conditions)
        {
            LivingConditions living = conditions ?? throw new ArgumentNullException(nameof(conditions));
            double pressure =
                Curves.Cost.Factor(living.CostOfLiving)
                * Curves.Schooling.Factor(living.Schooling)
                * Curves.Prosperity.Factor(living.Prosperity);
            return baseRate * (Floor + ((1.0 - Floor) * pressure));
        }
    }
}
