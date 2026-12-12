namespace GS.Core
{
    public sealed class WarTerms
    {
        public WarTerms(OccupationRules occupation, ExhaustionRules exhaustion, WarCosts costs, WarRelations relations)
        {
            Occupation = occupation;
            Exhaustion = exhaustion;
            Costs = costs;
            Relations = relations;
        }

        public OccupationRules Occupation { get; }

        public ExhaustionRules Exhaustion { get; }

        public WarCosts Costs { get; }

        public WarRelations Relations { get; }

        public WarTerms WithIdentity(IdentityRules identity)
        {
            return new WarTerms(Occupation.WithIdentity(identity), Exhaustion, Costs, Relations);
        }
    }
}
