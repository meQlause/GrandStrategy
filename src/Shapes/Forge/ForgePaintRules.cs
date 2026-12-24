using System.Collections.Generic;

namespace GS.Shapes
{
    internal sealed class ForgePaintRules
    {
        public float FadeFrom { get; set; }
        public float FadeTo { get; set; }
        public float Warmth { get; set; }
        public float Tone { get; set; }
        public float FuturePattern { get; set; }
        public ShapeColor[] Deep { get; set; } = System.Array.Empty<ShapeColor>();
        public IReadOnlyDictionary<string, float> Future { get; set; } = new Dictionary<string, float>();
        public IReadOnlyDictionary<string, float> Sizes { get; set; } = new Dictionary<string, float>();
    }
}
