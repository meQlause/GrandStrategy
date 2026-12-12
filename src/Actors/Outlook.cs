using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Actors
{
    public sealed class Outlook
    {
        public Outlook(Amounts satisfaction, Amounts metrics, Amounts final)
        {
            Satisfaction = satisfaction;
            Metrics = metrics;
            Final = final;
        }

        public Amounts Satisfaction { get; }

        public Amounts Metrics { get; }

        public Amounts Final { get; }
    }
}
