namespace GS.Actors
{
    public sealed class Ranked
    {
        public Ranked(Candidate candidate, double score)
        {
            Candidate = candidate;
            Score = score;
        }

        public Candidate Candidate { get; }

        public double Score { get; }

        public LeverMove Move => Candidate.Label.Moves[0];
    }
}
