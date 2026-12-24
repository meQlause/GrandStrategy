namespace GS.Sim
{
    public sealed class TechGainReading
    {
        public TechGainReading(string name, double change, bool isGood)
        {
            Name = name;
            Change = change;
            IsGood = isGood;
        }

        public string Name { get; }

        public double Change { get; }

        public bool IsGood { get; }
    }
}
