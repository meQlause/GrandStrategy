namespace GS.Land
{
    public readonly struct LandNeed
    {
        public LandNeed(double development, double footprint, double ruin)
        {
            Development = development;
            Footprint = footprint;
            Ruin = ruin;
        }

        public double Development { get; }

        public double Footprint { get; }

        public double Ruin { get; }

        public LandNeed Toward(LandNeed next, double part)
        {
            return new LandNeed(
                Development + ((next.Development - Development) * part),
                Footprint + ((next.Footprint - Footprint) * part),
                Ruin + ((next.Ruin - Ruin) * part)
            );
        }
    }
}
