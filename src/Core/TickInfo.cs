namespace GS.Core
{
    public sealed class TickInfo
    {
        public TickInfo(long week, int year, TickTier tiers)
        {
            Week = week;
            Year = year;
            Tiers = tiers;
        }

        public long Week { get; }

        public int Year { get; }

        public TickTier Tiers { get; }

        public bool Fires(TickTier tier)
        {
            return (Tiers & tier) == tier;
        }
    }
}
