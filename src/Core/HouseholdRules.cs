using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class HouseholdRules
    {
        public HouseholdRules(double propensity, SavingsRules savings, double servicesShare, Amounts comfort)
        {
            Propensity = propensity;
            Savings = savings;
            ServicesShare = servicesShare;
            Comfort = comfort;
        }

        public double Propensity { get; }

        public SavingsRules Savings { get; }

        public double ServicesShare { get; }

        public Amounts Comfort { get; }
    }
}
