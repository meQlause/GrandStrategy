namespace GS.Core
{
    public sealed class AnnexDiplomacy
    {
        public AnnexDiplomacy(double relationPerProvince, double maxRelationPenalty, double initialSeparatism)
        {
            RelationPerProvince = relationPerProvince;
            MaxRelationPenalty = maxRelationPenalty;
            InitialSeparatism = initialSeparatism;
        }

        public static AnnexDiplomacy None { get; } = new AnnexDiplomacy(0.0, 0.0, 0.0);

        public double RelationPerProvince { get; }

        public double MaxRelationPenalty { get; }

        public double InitialSeparatism { get; }
    }
}
