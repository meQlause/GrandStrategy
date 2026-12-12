namespace GS.Core
{
    public sealed class PackageRules
    {
        public PackageRules(double discount, int width)
        {
            Discount = discount;
            Width = width;
        }

        public double Discount { get; }

        public int Width { get; }
    }
}
