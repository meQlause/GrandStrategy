namespace GS.Shapes
{
    public sealed class ForgePaint
    {
        public ForgePaint(ForgePalette palette, ShapeColor second, ShapeColor third)
        {
            Palette = palette;
            Second = second;
            Third = third;
        }

        public ForgePalette Palette { get; }
        public ShapeColor Second { get; }
        public ShapeColor Third { get; }
        public ForgePattern Pattern { get; internal set; }
        public float PatternSize { get; internal set; }
        public float PatternStrength { get; internal set; }
        public float PatternSeed { get; internal set; }
    }
}
