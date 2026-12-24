namespace GS.Core
{
    public sealed class GarrisonRules
    {
        public GarrisonRules(double costShare, double troopsPerPerson, double hold)
        {
            CostShare = costShare;
            TroopsPerPerson = troopsPerPerson;
            Hold = hold;
        }

        public static GarrisonRules None { get; } = new GarrisonRules(0.0, 0.0, 0.0);

        public double CostShare { get; }

        public double TroopsPerPerson { get; }

        public double Hold { get; }
    }
}
