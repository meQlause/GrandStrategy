using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class ClockRules
    {
        public double StepsPerSecond { get; set; } = 4.0;

        public int StepsAhead { get; set; } = 2;

        public int YearsAhead { get; set; } = 2;

        public int RememberedCloses { get; set; } = 4;

        public double FirstCloseSeconds { get; set; } = 3.0;

        public int PollMilliseconds { get; set; } = 20;

        public double CloseMargin { get; set; } = 1.25;

        public double LeadFactor { get; set; } = 1.5;

        public double LeadSeconds { get; set; } = 0.5;

        public double SlowestShare { get; set; } = 0.02;

        public IReadOnlyCollection<string> PauseOn { get; set; } = NewsKinds.All;
    }
}
