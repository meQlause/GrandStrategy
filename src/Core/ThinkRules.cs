namespace GS.Core
{
    public sealed class ThinkRules
    {
        public ThinkRules(int maxCandidates, int turnBudget)
        {
            MaxCandidates = maxCandidates;
            TurnBudget = turnBudget;
        }

        public int MaxCandidates { get; }

        public int TurnBudget { get; }
    }
}
