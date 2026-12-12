namespace GS.Research
{
    public sealed class MoneyRates
    {
        public MoneyRates(double scale, double boost)
        {
            Scale = scale;
            Boost = boost;
        }

        public double Scale { get; }

        public double Boost { get; }
    }
}
