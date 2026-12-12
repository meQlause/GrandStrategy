using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Actors
{
    public sealed class CandidateScorer
    {
        private readonly ScoringRules _rules;
        private readonly DecisionContext _context;

        public CandidateScorer(ScoringRules rules, DecisionContext context)
        {
            _rules = rules;
            _context = context;
        }

        public Scored Score(Candidate candidate, Outlook keep, Outlook other)
        {
            Candidate move = candidate ?? throw new ArgumentNullException(nameof(candidate));
            Outlook before = keep ?? throw new ArgumentNullException(nameof(keep));
            Outlook after = other ?? throw new ArgumentNullException(nameof(other));
            return Compose(move, before, after);
        }

        private static double Delta(Outlook keep, Outlook other, string metric)
        {
            return other.Metrics[metric] - keep.Metrics[metric];
        }

        private static double FinalDelta(Outlook keep, Outlook other, string metric)
        {
            return other.Final[metric] - keep.Final[metric];
        }

        private Scored Compose(Candidate candidate, Outlook keep, Outlook other)
        {
            var terms = new List<ScoreTerm> { Satisfaction(keep, other) };
            foreach (KeyValuePair<string, double> item in _rules.Objectives)
            {
                double delta = Delta(keep, other, item.Key);
                terms.Add(new ScoreTerm(item.Key, delta, item.Value * delta));
            }

            foreach (KeyValuePair<string, double> item in _rules.Risks)
            {
                double delta = FinalDelta(keep, other, item.Key);
                terms.Add(new ScoreTerm(item.Key, delta, Math.Min(0.0, item.Value * delta)));
            }

            foreach (AssetValue asset in _rules.Forecast.Assets)
            {
                double delta = FinalDelta(keep, other, asset.StockId);
                terms.Add(new ScoreTerm(asset.StockId, delta, asset.Weight * delta));
            }

            terms.Add(Agenda(keep, other));
            double price = _rules.Weights.Capital.Price(candidate.Cost, _context.CapitalFill);
            terms.Add(new ScoreTerm(ActorKeys.Capital, candidate.Cost, -price));
            return new Scored(terms.Select(Biased).ToList());
        }

        private ScoreTerm Biased(ScoreTerm term)
        {
            if (term.Name == ActorKeys.Capital || !_context.Bias.TryGetValue(term.Name, out double factor))
            {
                return term;
            }

            return new ScoreTerm(term.Name, term.Delta, term.Value * factor);
        }

        private ScoreTerm Satisfaction(Outlook keep, Outlook other)
        {
            double delta = 0.0;
            foreach (KeyValuePair<string, double> weight in _context.Power)
            {
                delta += weight.Value * (other.Satisfaction[weight.Key] - keep.Satisfaction[weight.Key]);
            }

            return new ScoreTerm(ActorKeys.Satisfaction, delta, _rules.Weights.Satisfaction * delta);
        }

        private ScoreTerm Agenda(Outlook keep, Outlook other)
        {
            AgendaGoal agenda = _context.Agenda;
            double delta = FinalDelta(keep, other, agenda.Metric);
            return new ScoreTerm(agenda.Metric, delta, _rules.Weights.Agenda * agenda.Direction * delta);
        }
    }
}
