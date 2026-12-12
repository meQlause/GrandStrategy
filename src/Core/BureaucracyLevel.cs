namespace GS.Core
{
    public sealed class BureaucracyLevel
    {
        public BureaucracyLevel(double maintenanceShare, double staffShare, double taxEfficiency)
        {
            MaintenanceShare = maintenanceShare;
            StaffShare = staffShare;
            TaxEfficiency = taxEfficiency;
        }

        public double MaintenanceShare { get; }

        public double StaffShare { get; }

        public double CapitalRateBonus { get; private set; }

        public double CapitalCapBonus { get; private set; }

        public double TaxEfficiency { get; }

        public BureaucracyLevel WithCapital(double rateBonus, double capBonus)
        {
            return new BureaucracyLevel(MaintenanceShare, StaffShare, TaxEfficiency)
            {
                CapitalRateBonus = rateBonus,
                CapitalCapBonus = capBonus,
            };
        }
    }
}
