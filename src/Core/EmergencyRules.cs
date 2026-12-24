namespace GS.Core
{
    public sealed class EmergencyRules
    {
        public EmergencyRules(double inflation, double direction)
        {
            Inflation = inflation;
            Direction = direction;
        }

        public static EmergencyRules Always { get; } = new EmergencyRules(double.NegativeInfinity, 0.0);

        public double Inflation { get; }

        public double Direction { get; }

        public bool IsMet(double inflation, double direction) => inflation >= Inflation || direction >= Direction;
    }
}
