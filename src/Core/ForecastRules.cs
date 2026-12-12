using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ForecastRules
    {
        public ForecastRules(int intervalYears, int horizonYears, IReadOnlyList<AssetValue> assets, ScaleRules scale)
        {
            IntervalYears = intervalYears;
            HorizonYears = horizonYears;
            Assets = assets;
            Scale = scale;
        }

        public int IntervalYears { get; }

        public int HorizonYears { get; }

        public IReadOnlyList<AssetValue> Assets { get; }

        public ScaleRules Scale { get; }

        public double ResearchHalf { get; private set; } = 0.5;

        public double MilitaryHalf { get; private set; } = 0.015;

        public double SanctionHalf { get; private set; } = 1.0;

        public double DebtRatioHalf { get; private set; } = 1.0;

        public double DebtOutputReference { get; private set; } = 1.0;

        public ForecastRules WithResearchHalf(double half)
        {
            ForecastRules copy = Copy();
            copy.ResearchHalf = half;
            return copy;
        }

        public ForecastRules WithMilitaryHalf(double half)
        {
            ForecastRules copy = Copy();
            copy.MilitaryHalf = half;
            return copy;
        }

        public ForecastRules WithSanctionHalf(double half)
        {
            ForecastRules copy = Copy();
            copy.SanctionHalf = half;
            return copy;
        }

        public ForecastRules WithDebtRatioHalf(double half)
        {
            ForecastRules copy = Copy();
            copy.DebtRatioHalf = half;
            return copy;
        }

        public ForecastRules WithDebtOutputReference(double reference)
        {
            ForecastRules copy = Copy();
            copy.DebtOutputReference = reference;
            return copy;
        }

        private ForecastRules Copy()
        {
            return new ForecastRules(IntervalYears, HorizonYears, Assets, Scale)
            {
                ResearchHalf = ResearchHalf,
                MilitaryHalf = MilitaryHalf,
                SanctionHalf = SanctionHalf,
                DebtRatioHalf = DebtRatioHalf,
                DebtOutputReference = DebtOutputReference,
            };
        }
    }
}
