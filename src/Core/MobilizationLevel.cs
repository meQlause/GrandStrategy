namespace GS.Core
{
    public sealed class MobilizationLevel
    {
        public MobilizationLevel(string name, double troopShare, double production)
        {
            Name = name;
            TroopShare = troopShare;
            Production = production;
        }

        public string Name { get; }

        public double TroopShare { get; }

        public double Production { get; }
    }
}
