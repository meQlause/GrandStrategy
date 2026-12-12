namespace GS.Core
{
    public sealed class DemographyRates
    {
        public DemographyRates(double birth, double death, double starvation, TransitionCurve transition)
        {
            Birth = birth;
            Death = death;
            Starvation = starvation;
            Transition = transition;
        }

        public double Birth { get; }

        public double Death { get; }

        public double Starvation { get; }

        public TransitionCurve Transition { get; }
    }
}
