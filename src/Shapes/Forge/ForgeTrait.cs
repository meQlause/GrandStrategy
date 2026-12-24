using System;

namespace GS.Shapes
{
    internal sealed class ForgeTrait
    {
        private const double Tiny = 1e-9;

        public string Name { get; set; } = string.Empty;
        public string Over { get; set; } = string.Empty;
        public string Under { get; set; } = string.Empty;
        public string Against { get; set; } = string.Empty;
        public double Low { get; set; }
        public double High { get; set; }

        public float Read(Func<string, double> stock)
        {
            double ratio = Math.Max(stock(Over), Tiny) / Math.Max(stock(Under), Tiny);
            double part = Math.Log(ratio / Low) / Math.Log(High / Low);
            return (float)Math.Clamp(part, 0.0, 1.0);
        }
    }
}
