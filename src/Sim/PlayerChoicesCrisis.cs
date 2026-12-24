using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    public sealed partial class PlayerChoices
    {
        private bool ChooseCrisisDirect(string countryId, string optionId)
        {
            Candidate? option = CrisisCandidates(countryId).FirstOrDefault(item => item.Label.Subject == optionId);
            if (option == null || !_actors.TryGovernment(countryId, out Government? government))
            {
                return false;
            }

            if (!government!.TrySpend(option.Cost, CapitalReasons.Policy))
            {
                return false;
            }

            government.Queue.Add(option.Edit, option.DelayMonths);
            _lastCrisisChoice = _week.Now;
            return true;
        }

        private IReadOnlyList<Candidate> CrisisCandidates(string countryId)
        {
            bool isWaiting = _week.Now - _lastCrisisChoice < CrisisWait(countryId);
            if (isWaiting || !_models.IsLive(countryId) || !_models.Finance.IsInCrisis(countryId))
            {
                return new List<Candidate>();
            }

            PolicyRules rules = _models.Content.World.Politics.Actors.Policy;
            var stance = new Stance(_models.Society.Read(countryId).Direction, 1.0);
            var steps = _models.Finance.Policy(countryId).Steps;
            var options = CandidateBuilder
                .Build(rules, steps, stance, new CandidateFilter(true, null))
                .Where(item => item.Label.Kind == CandidateKind.Crisis);
            return IsCollapsing(countryId) && _actors.TryGovernment(countryId, out Government? government)
                ? CapitalGate.Within(options, government!.Capital)
                : options.ToList();
        }

        private int CrisisWait(string countryId)
        {
            CollapseRules? rules = _models.Content.Collapse;
            return rules != null && IsCollapsing(countryId) ? rules.Revolt.CrisisWeeks : TickScheduler.WeeksPerYear;
        }
    }
}
