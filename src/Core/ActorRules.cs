namespace GS.Core
{
    public sealed class ActorRules
    {
        public ActorRules(PolicyRules policy, ScoringRules scoring, CapitalRules capital, LeaderRules leaders)
        {
            Policy = policy;
            Scoring = scoring;
            Capital = capital;
            Leaders = leaders;
        }

        public PolicyRules Policy { get; }

        public ScoringRules Scoring { get; }

        public CapitalRules Capital { get; }

        public LeaderRules Leaders { get; }

        public BureaucracyRules Bureaucracy { get; private set; } = BureaucracyRules.None;

        public ActorRules WithBureaucracy(BureaucracyRules bureaucracy)
        {
            return new ActorRules(Policy, Scoring, Capital, Leaders)
            {
                Bureaucracy = bureaucracy ?? BureaucracyRules.None,
            };
        }
    }
}
