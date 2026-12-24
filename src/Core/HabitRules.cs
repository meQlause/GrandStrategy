namespace GS.Core
{
    public sealed class HabitRules
    {
        public HabitRules(double gainRate, double fadeRate, double weight)
        {
            GainRate = gainRate;
            FadeRate = fadeRate;
            Weight = weight;
        }

        public static HabitRules None { get; } = new HabitRules(0.0, 0.0, 0.0);

        public double GainRate { get; }

        public double FadeRate { get; }

        public double Weight { get; }

        public double Next(double habit, double relief)
        {
            return habit + ((relief > habit ? GainRate : FadeRate) * (relief - habit));
        }
    }
}
