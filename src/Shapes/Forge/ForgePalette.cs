using System.Collections.Generic;

namespace GS.Shapes
{
    public sealed class ForgePalette
    {
        public const int Slots = 8;

        public ForgePalette(IReadOnlyList<ShapeColor> colors, IReadOnlyList<float> rough, IReadOnlyList<float> metal)
        {
            Colors = colors;
            Rough = rough;
            Metal = metal;
        }

        public IReadOnlyList<ShapeColor> Colors { get; }
        public IReadOnlyList<float> Rough { get; }
        public IReadOnlyList<float> Metal { get; }
        public float Emit { get; internal set; }
        public float Edge { get; internal set; }

        internal static ForgePalette Mix(ForgePalette early, ForgePalette late, float part)
        {
            var colors = new ShapeColor[Slots];
            var rough = new float[Slots];
            var metal = new float[Slots];
            for (int slot = 0; slot < Slots; slot++)
            {
                colors[slot] = ShapeColor.Mix(early.Colors[slot], late.Colors[slot], part);
                rough[slot] = Blend(early.Rough[slot], late.Rough[slot], part);
                metal[slot] = Blend(early.Metal[slot], late.Metal[slot], part);
            }

            return new ForgePalette(colors, rough, metal)
            {
                Emit = Blend(early.Emit, late.Emit, part),
                Edge = Blend(early.Edge, late.Edge, part),
            };
        }

        private static float Blend(float early, float late, float part) => early + ((late - early) * part);
    }
}
