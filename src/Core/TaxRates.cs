using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class TaxRates
    {
        public TaxRates(double income, double consumption, Amounts corporate, double informal)
        {
            Income = income;
            Consumption = consumption;
            Corporate = corporate;
            Informal = informal;
        }

        public double Income { get; }

        public double Consumption { get; }

        public Amounts Corporate { get; }

        public double Informal { get; }
    }
}
