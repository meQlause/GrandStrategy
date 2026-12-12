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

        public int BucketWeeks { get; }

        public int BucketYears { get; }

        public int KronikDecades { get; }
    }
}
