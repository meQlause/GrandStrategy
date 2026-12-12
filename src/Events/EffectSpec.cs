namespace GS.Events
{
    public sealed class EffectSpec
    {
        public EffectSpec(string target, double multiplier, double addend, string durationId)
        {
            Target = target;
            Multiplier = multiplier;
            Addend = addend;
            DurationId = durationId;
        }

        public string Target { get; }

        public double Multiplier { get; }

        public double Addend { get; }

        public string DurationId { get; }
    }
}
