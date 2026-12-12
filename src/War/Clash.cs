namespace GS.War
{
    public sealed class Clash
    {
        public Clash(double strengthA, double strengthB, double defenceA, double defenceB)
        {
            StrengthA = strengthA;
            StrengthB = strengthB;
            DefenceA = defenceA;
            DefenceB = defenceB;
        }

        public double StrengthA { get; }

        public double StrengthB { get; }

        public double DefenceA { get; }

        public double DefenceB { get; }
    }
}
