using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class ProvinceLifeReading
    {
        public double Moved { get; internal set; }

        public double Inequality { get; internal set; }

        public double Pressure { get; internal set; }

        public string PressureProvince { get; internal set; } = string.Empty;

        public double Campus { get; internal set; }

        public double Tourism { get; internal set; }

        public double AverageEducation { get; internal set; }

        public double AverageIntegration { get; internal set; } = 1.0;

        public double AverageYouth { get; internal set; }

        public IReadOnlyList<string> Alarms { get; internal set; } = new List<string>();

        public IReadOnlyList<string> FocusChanges { get; internal set; } = new List<string>();
    }
}
