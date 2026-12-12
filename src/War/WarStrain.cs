namespace GS.War
{
    public sealed class WarStrain
    {
        public WarStrain(double losses, double occupiedShare, double weeks)
        {
            Losses = losses;
            OccupiedShare = occupiedShare;
            Weeks = weeks;
        }

        public double Losses { get; }

        public double OccupiedShare { get; }

        public double Weeks { get; }
    }
}
