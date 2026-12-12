namespace GS.Core
{
    public sealed class CivilWarRules
    {
        public CivilWarRules(int minExtremeYears, int minProvinces, int cooldownYears, double rebelShare)
        {
            MinExtremeYears = minExtremeYears;
            MinProvinces = minProvinces;
            CooldownYears = cooldownYears;
            RebelShare = rebelShare;
        }

        public static CivilWarRules None { get; } = new CivilWarRules(0, 0, 0, 0.0);

        public int MinExtremeYears { get; }

        public int MinProvinces { get; }

        public int CooldownYears { get; }

        public double RebelShare { get; }

        public double MilitaryDefectWeight { get; private set; } = 0.35;

        public double InitialStability { get; private set; } = 0.45;

        public double RelationPenalty { get; private set; } = -0.6;

        public bool IsActive => MinExtremeYears > 0 && MinProvinces >= 2 && RebelShare > 0.0;

        public CivilWarRules WithEffects(double defectWeight, double stability, double relationPenalty)
        {
            return new CivilWarRules(MinExtremeYears, MinProvinces, CooldownYears, RebelShare)
            {
                MilitaryDefectWeight = defectWeight,
                InitialStability = stability,
                RelationPenalty = relationPenalty,
            };
        }
    }
}
