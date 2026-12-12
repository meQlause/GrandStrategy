namespace GS.Sim
{
    public sealed class MigrationFlow
    {
        public MigrationFlow(string origin, string target, double people, string cause)
        {
            Origin = origin;
            Target = target;
            People = people;
            Cause = cause;
        }

        public string Origin { get; }

        public string Target { get; }

        public double People { get; }

        public string Cause { get; }

        public bool IsRefugee { get; internal set; }
    }
}
