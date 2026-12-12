using System.Collections.Generic;
using System.Linq;

namespace GS.Actors
{
    internal sealed class DecisionRound
    {
        private readonly DecisionContext _request;
        private readonly CandidateScorer _scorer;
        private readonly Outlook _keep;

        public DecisionRound(DecisionContext request, CandidateScorer scorer, Outlook keep)
        {
            _request = request;
            _scorer = scorer;
            _keep = keep;
        }

        public static Pick? Strongest(IEnumerable<Pick> picks, double floor)
        {
            return picks.Where(item => item.Total > floor).OrderByDescending(item => item.Total).FirstOrDefault();
        }

        public List<Pick> Score(IList<Candidate> list, IReadOnlyList<Outlook> outlooks, int offset)
        {
            return list.Select((item, index) => Rate(item, outlooks[index + offset])).ToList();
        }

        public Pick? Try(IReadOnlyList<Candidate> extra)
        {
            var affordable = extra.Where(item => item.Cost <= _request.Capital).ToList();
            if (affordable.Count == 0)
            {
                return null;
            }

            IReadOnlyList<Outlook> outlooks = _request.Forecaster.Forecast(affordable);
            return Strongest(Score(affordable, outlooks, 0), double.NegativeInfinity);
        }

        private Pick Rate(Candidate candidate, Outlook outlook)
        {
            return new Pick(candidate, _scorer.Score(candidate, _keep, outlook));
        }
    }
}
