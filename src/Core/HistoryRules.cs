namespace GS.Core
{
    public sealed class HistoryRules
    {
        public HistoryRules(int recentWeeks, int bucketWeeks, int bucketYears, int kronikDecades)
        {
            RecentWeeks = recentWeeks;
            BucketWeeks = bucketWeeks;
            BucketYears = bucketYears;
            KronikDecades = kronikDecades;
        }

        public int RecentWeeks { get; }

        public int RecentMonths { get; private set; }

        public int BucketWeeks { get; }

        public int BucketYears { get; }

        public int KronikDecades { get; }

        public HistoryRules WithRecentMonths(int months)
        {
            return new HistoryRules(RecentWeeks, BucketWeeks, BucketYears, KronikDecades) { RecentMonths = months };
        }
    }
}
