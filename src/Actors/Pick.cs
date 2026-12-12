namespace GS.Actors
{
    internal sealed class Pick
    {
        public Pick(Candidate candidate, Scored scored)
        {
            Candidate = candidate;
            Scored = scored;
        }

        public Candidate Candidate { get; }

        public Scored Scored { get; }

        public double Total => Scored.Total;
    }
}
