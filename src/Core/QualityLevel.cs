namespace GS.Core
{
    public sealed class QualityLevel
    {
        public QualityLevel(string name, double yield, double power, double wear)
        {
            Name = name;
            Yield = yield;
            Power = power;
            Wear = wear;
        }

        public string Name { get; }

        public double Yield { get; }

        public double Power { get; }

        public double Wear { get; }
    }
}
