namespace GS.Core
{
    public sealed class LinkCosts
    {
        public LinkCosts(double neighbour, double sea)
        {
            Neighbour = neighbour;
            Sea = sea;
        }

        public double Neighbour { get; }

        public double Sea { get; }
    }
}
