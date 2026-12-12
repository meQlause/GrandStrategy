namespace GS.Core
{
    public sealed class PowerTier
    {
        public PowerTier(string name, double minScore, double minShare)
        {
            Name = name;
            MinScore = minScore;
            MinShare = minShare;
        }

        public string Name { get; }

        public double MinScore { get; }

        public double MinShare { get; }
    }
}
