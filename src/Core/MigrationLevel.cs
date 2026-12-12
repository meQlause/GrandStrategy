namespace GS.Core
{
    public sealed class MigrationLevel
    {
        public MigrationLevel(string name, double cap, double selectivity)
        {
            Name = name;
            Cap = cap;
            Selectivity = selectivity;
        }

        public string Name { get; }

        public double Cap { get; }

        public double Selectivity { get; }

        public double Room(double population)
        {
            return Cap * population;
        }
    }
}
