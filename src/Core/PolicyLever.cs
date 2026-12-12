namespace GS.Core
{
    public sealed class PolicyLever
    {
        public PolicyLever(string id, string target, LeverRange range, LeverTerms terms)
        {
            LeverId = id;
            Target = target;
            Range = range;
            Terms = terms;
        }

        public string LeverId { get; }

        public string Target { get; }

        public LeverRange Range { get; }

        public LeverTerms Terms { get; }
    }
}
