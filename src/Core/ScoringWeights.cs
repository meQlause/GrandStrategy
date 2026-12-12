namespace GS.Core
{
    public sealed class ScoringWeights
    {
        public ScoringWeights(double satisfaction, double agenda, CapitalPrice capital, double margin)
        {
            Satisfaction = satisfaction;
            Agenda = agenda;
            Capital = capital;
            Margin = margin;
        }

        public double Satisfaction { get; }

        public double Agenda { get; }

        public CapitalPrice Capital { get; }

        public double Margin { get; }
    }
}
