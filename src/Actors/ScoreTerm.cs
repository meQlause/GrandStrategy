namespace GS.Actors
{
    public sealed class ScoreTerm
    {
        public ScoreTerm(string name, double delta, double value)
        {
            Name = name;
            Delta = delta;
            Value = value;
        }

        public string Name { get; }

        public double Delta { get; }

        public double Value { get; }
    }
}
