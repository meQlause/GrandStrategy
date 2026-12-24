namespace GS.Shapes
{
    internal sealed class BeltSpec
    {
        public BeltSpec(Formula width, Formula thick, Formula links, Formula cleat)
        {
            Width = width;
            Thick = thick;
            Links = links;
            Cleat = cleat;
        }

        public Formula Width { get; }
        public Formula Thick { get; }
        public Formula Links { get; }
        public Formula Cleat { get; }
    }
}
