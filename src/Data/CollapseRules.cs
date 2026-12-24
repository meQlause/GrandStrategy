namespace GS.Data
{
    public sealed class CollapseRules
    {
        public CollapseRules(ArrearsRules arrears, ArrearsEffects effects, RevoltRules revolt)
        {
            Arrears = arrears;
            Effects = effects;
            Revolt = revolt;
        }

        public ArrearsRules Arrears { get; }

        public ArrearsEffects Effects { get; }

        public RevoltRules Revolt { get; }

        public double UnpaidArmy { get; internal set; }

        public double RestlessRegions { get; internal set; }

        public double Breaking { get; internal set; }

        public double Release { get; internal set; }
    }
}
