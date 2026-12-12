using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Actors
{
    public sealed class ForecastDecider : IDecisionSource
    {
        private readonly ScoringRules _rules;
        private readonly PackageRules _packages;

        public ForecastDecider(ScoringRules rules, PackageRules packages)
        {
            _rules = rules;
            _packages = packages;
        }

        private double Margin => _rules.Weights.Margin;

        public Verdict Decide(DecisionContext context)
        {
            DecisionContext request = context ?? throw new ArgumentNullException(nameof(context));
            IReadOnlyList<Candidate> candidates = request.Candidates;
            IReadOnlyList<Outlook> outlooks = request.Forecaster.Forecast(candidates);
            var round = new DecisionRound(request, new CandidateScorer(_rules, request), outlooks[0]);
            var singles = round.Score(candidates.Skip(1).ToList(), outlooks, 1);
            double floor = request.MustChoose ? double.NegativeInfinity : Margin;
            Pick? best = DecisionRound.Strongest(singles, floor);
            var ranked = singles.Where(item => item.Candidate.Label.Moves.Count == 1).ToList();
            var scores = ranked.Select(item => new Ranked(item.Candidate, item.Total)).ToList();
            Pick? pair = round.Try(PackageBuilder.Pairs(scores, _packages));
            best = pair != null && pair.Total > (best?.Total ?? Margin) ? pair : best;
            if (best == null)
            {
                return new Verdict(Fallback(request, candidates), new List<ScoreTerm>());
            }

            Pick? more = round.Try(PackageBuilder.Extensions(best.Candidate, scores, _packages));
            best = more != null && more.Total > best.Total + Margin ? more : best;
            return new Verdict(best.Candidate, best.Scored.Leading(), best.Scored.Gains());
        }

        private static Candidate Fallback(DecisionContext request, IReadOnlyList<Candidate> candidates)
        {
            return request.MustChoose && candidates.Count > 1 ? candidates[1] : candidates[0];
        }
    }
}
