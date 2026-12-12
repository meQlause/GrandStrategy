using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Moves = System.Collections.Generic.IReadOnlyList<GS.Actors.Candidate>;

namespace GS.Actors
{
    public sealed class DecisionContext
    {
        public DecisionContext(Moves candidates, Standing standing, IForecaster forecaster, double capital)
        {
            Capital = capital;
            Candidates = candidates;
            Standing = standing;
            Forecaster = forecaster;
        }

        public double Capital { get; }

        public Moves Candidates { get; }

        public Standing Standing { get; }

        public IForecaster Forecaster { get; }

        public Amounts Power => Standing.Power;

        public AgendaGoal Agenda => Standing.Agenda;

        public Amounts Bias => Standing.Bias;

        public int Year => Standing.Year;

        public double CapitalFill => Standing.CapitalFill;

        public bool MustChoose { get; private set; }

        public DecisionContext WithMustChoose()
        {
            return new DecisionContext(Candidates, Standing, Forecaster, Capital) { MustChoose = true };
        }
    }
}
