namespace GS.Shapes
{
    internal sealed class ForgeAge
    {
        public ForgeAge(float start, ForgePalette military, ForgePalette civil)
        {
            Start = start;
            Military = military;
            Civil = civil;
        }

        public float Start { get; }
        public ForgePalette Military { get; }
        public ForgePalette Civil { get; }
    }
}
