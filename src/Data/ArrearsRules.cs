namespace GS.Data
{
    public sealed class ArrearsRules
    {
        public double Tolerance { get; internal set; }

        public double BrokenWeight { get; internal set; }

        public double UnpaidWeight { get; internal set; }

        public double MaxGain { get; internal set; }

        public double Leak { get; internal set; }

        public double Recovery { get; internal set; }
    }
}
