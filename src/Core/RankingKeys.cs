namespace GS.Core
{
    public static class RankingKeys
    {
        public const string Economy = "ekonomi";
        public const string Military = "militer";
        public const string Technology = "teknologi";
        public const string Influence = "pengaruh";
        public const string Stability = "stabilitas";
        public const string Population = "populasi";
        public const string Superpower = "adidaya";
        public const string GreatPower = "kekuatan_besar";
        public const string RegionalPower = "kekuatan_regional";
        public const string MinorPower = "negara_kecil";

        public static readonly string[] Categories =
        {
            Economy,
            Military,
            Technology,
            Influence,
            Stability,
            Population,
        };
    }
}
