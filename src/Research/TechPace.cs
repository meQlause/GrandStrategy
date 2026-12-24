namespace GS.Research
{
    public sealed class TechPace
    {
        public TechPace(double reference, double exponent, double horizon)
        {
            Reference = reference;
            Exponent = exponent;
            Horizon = horizon;
        }

        public double Reference { get; }

        public double Exponent { get; }

        public double Horizon { get; }

        public double SpreadDiscount { get; set; }

        public double MaxBank { get; set; }

        public double MinCost { get; set; }

        public double MaxCost { get; set; }

        public double Wander { get; set; }

        public double Luck { get; set; }

        public double LeapChance { get; set; }

        public double LeapFactor { get; set; }
    }
}
