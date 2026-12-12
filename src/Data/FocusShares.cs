namespace GS.Data
{
    public sealed class FocusShares
    {
        public FocusShares(double population, double resources)
        {
            Population = population;
            Resources = resources;
        }

        public double Population { get; }

        public double Resources { get; }
    }
}
