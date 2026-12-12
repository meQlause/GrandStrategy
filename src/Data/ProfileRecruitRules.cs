namespace GS.Data
{
    public sealed class ProfileRecruitRules
    {
        public double YouthMin { get; internal set; } = 0.45;

        public double YouthScale { get; internal set; } = 0.8;

        public double WealthThreshold { get; internal set; } = 0.55;

        public double WealthPenalty { get; internal set; } = 0.4;

        public double IntegrationFloor { get; internal set; } = 0.35;

        public double OutputMin { get; internal set; } = 0.5;

        public string EliteName { get; internal set; } = "unggul";

        public double EliteBase { get; internal set; } = 0.7;

        public double EliteEduScale { get; internal set; } = 0.6;

        public double MassBase { get; internal set; } = 0.95;

        public double MassEduScale { get; internal set; } = 0.1;
    }
}
