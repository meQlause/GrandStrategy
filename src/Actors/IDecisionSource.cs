namespace GS.Actors
{
    public interface IDecisionSource
    {
        Verdict Decide(DecisionContext context);
    }
}
