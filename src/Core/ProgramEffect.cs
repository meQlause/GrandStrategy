namespace GS.Core
{
    public sealed class ProgramEffect
    {
        public ProgramEffect(string target, double multiplier, double addend, double years)
        {
            Target = target;
            Multiplier = multiplier;
            Addend = addend;
            Years = years;
        }

        public string Target { get; }

        public double Multiplier { get; }

        public double Addend { get; }

        public double Years { get; }

        public double Span { get; private set; }

        public ProgramEffect WithSpan(double span) =>
            new ProgramEffect(Target, Multiplier, Addend, Years) { Span = span };
    }
}
