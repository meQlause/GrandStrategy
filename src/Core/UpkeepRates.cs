namespace GS.Core
{
    public sealed class UpkeepRates
    {
        public UpkeepRates(double decayPerYear, double unfundedDecay, double moneyPerUnit, double energyPerUnit)
        {
            DecayPerYear = decayPerYear;
            UnfundedDecay = unfundedDecay;
            MoneyPerUnit = moneyPerUnit;
            EnergyPerUnit = energyPerUnit;
        }

        public double DecayPerYear { get; }

        public double UnfundedDecay { get; }

        public double MoneyPerUnit { get; }

        public double EnergyPerUnit { get; }
    }
}
