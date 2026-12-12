namespace GS.Core
{
    public sealed class PowerEnds
    {
        public PowerEnds(double democratic, double authoritarian)
        {
            Democratic = democratic;
            Authoritarian = authoritarian;
        }

        public double Democratic { get; }

        public double Authoritarian { get; }

        public double PowerAt(double direction)
        {
            return Democratic + ((Authoritarian - Democratic) * direction);
        }
    }
}
