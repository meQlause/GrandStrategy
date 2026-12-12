namespace GS.Actors
{
    public sealed class PendingChange
    {
        public PendingChange(PolicyEdit edit, int monthsLeft)
        {
            Edit = edit;
            MonthsLeft = monthsLeft;
        }

        public PolicyEdit Edit { get; }

        public int MonthsLeft { get; }
    }
}
