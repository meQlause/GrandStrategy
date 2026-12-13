namespace GS.Sim
{
    public sealed class CauseRow
    {
        public CauseRow(string label, string detail, double impact, string linkedTopic)
        {
            Label = label;
            Detail = detail;
            Impact = impact;
            LinkedTopic = linkedTopic;
        }

        public string Label { get; }

        public string Detail { get; }

        public double Impact { get; }

        public string LinkedTopic { get; }

        public bool CanDrill => LinkedTopic.Length > 0 || Detail.Length > 0;
    }
}
