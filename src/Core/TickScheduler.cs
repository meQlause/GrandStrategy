namespace GS.Core
{
    public static class TickScheduler
    {
        public const int StartYear = 2000;
        public const int WeeksPerYear = 52;
        public const int MonthsPerYear = 12;

        public static TickInfo Resolve(long week)
        {
            int weekOfYear = (int)(week % WeeksPerYear);
            int year = StartYear + (int)(week / WeeksPerYear);
            TickTier tiers = TickTier.Weekly;
            if (MonthOf(weekOfYear) != MonthOf((weekOfYear + WeeksPerYear - 1) % WeeksPerYear))
            {
                tiers |= TickTier.Monthly;
            }

            if (weekOfYear == 0)
            {
                tiers |= TickTier.Monthly | TickTier.Yearly;
            }

            return new TickInfo(week, year, tiers);
        }

        public static int MonthOfYear(long week)
        {
            return MonthOf((int)(week % WeeksPerYear)) + 1;
        }

        private static int MonthOf(int weekOfYear)
        {
            return weekOfYear * MonthsPerYear / WeeksPerYear;
        }
    }
}
