namespace GS.Shapes
{
    internal sealed class PrismSpec
    {
        public PrismSpec(ShapePlane plane, Formula thick, Formula bevel, Formula corner)
        {
            Plane = plane;
            Thick = thick;
            Bevel = bevel;
            Corner = corner;
        }

        public ShapePlane Plane { get; }
        public Formula Thick { get; }
        public Formula Bevel { get; }
        public Formula Corner { get; }
    }
}
