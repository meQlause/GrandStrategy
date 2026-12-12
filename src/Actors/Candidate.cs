using System.Collections.Generic;

namespace GS.Actors
{
    public sealed class Candidate
    {
        public Candidate(CandidateLabel label, PolicyEdit edit, double cost, int delayMonths)
        {
            Label = label;
            Edit = edit;
            Cost = cost;
            DelayMonths = delayMonths;
        }

        public static Candidate Keep { get; } = NewKeep();

        public CandidateLabel Label { get; }

        public PolicyEdit Edit { get; }

        public double Cost { get; }

        public int DelayMonths { get; }

        private static Candidate NewKeep()
        {
            var label = new CandidateLabel(CandidateKind.Keep, string.Empty, 0.0, new List<LeverMove>());
            return new Candidate(label, new PolicyEdit(new Dictionary<string, int>(), null), 0.0, 0);
        }
    }
}
