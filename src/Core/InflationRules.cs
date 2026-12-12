namespace GS.Core
{
    public sealed class InflationRules
    {
        public InflationRules(double passThrough, double catchUp)
        {
            PassThrough = passThrough;
            CatchUp = catchUp;
        }

        public static InflationRules Neutral { get; } = new InflationRules(0.0, 1.0);

        public double PassThrough { get; }

        public double CatchUp { get; }

        public double DeficitWeight { get; private set; }

        public double DemandWeight { get; private set; }

        public double FoodWeight { get; private set; }

        public double EnergyWeight { get; private set; }

        public double Anchoring { get; private set; }

        public double TrustWeight { get; private set; }

        public double MinLevel { get; private set; }

        public double MaxLevel { get; private set; } = double.PositiveInfinity;

        public bool IsDynamic =>
            DeficitWeight > 0.0 || DemandWeight > 0.0 || FoodWeight > 0.0 || EnergyWeight > 0.0 || Anchoring > 0.0;

        public InflationRules WithDrivers(double deficit, double demand, double food, double energy)
        {
            return new InflationRules(PassThrough, CatchUp)
            {
                DeficitWeight = deficit,
                DemandWeight = demand,
                FoodWeight = food,
                EnergyWeight = energy,
                Anchoring = Anchoring,
                TrustWeight = TrustWeight,
                MinLevel = MinLevel,
                MaxLevel = MaxLevel,
            };
        }

        public InflationRules WithBounds(double anchoring, double trust, double minimum, double maximum)
        {
            return new InflationRules(PassThrough, CatchUp)
            {
                DeficitWeight = DeficitWeight,
                DemandWeight = DemandWeight,
                FoodWeight = FoodWeight,
                EnergyWeight = EnergyWeight,
                Anchoring = anchoring,
                TrustWeight = trust,
                MinLevel = minimum,
                MaxLevel = maximum,
            };
        }
    }
}
