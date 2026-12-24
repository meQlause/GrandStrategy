using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechChannel
    {
        public TechChannel(string id, string name, IReadOnlyList<string> targets, TechCurve curve)
        {
            ChannelId = id;
            Name = name;
            Targets = targets;
            Curve = curve;
        }

        public string ChannelId { get; }

        public string Name { get; }

        public IReadOnlyList<string> Targets { get; }

        public TechCurve Curve { get; }

        public string GatedRecipe { get; set; } = string.Empty;

        public bool IsFromStart { get; set; }

        public bool IsAddend { get; set; }

        public bool IsReversed { get; set; }

        public double Value(double points) => IsReversed ? -Curve.Value(points) : Curve.Value(points);
    }
}
