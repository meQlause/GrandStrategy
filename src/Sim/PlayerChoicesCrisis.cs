using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;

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
            _lastCrisisChoice = _week();
            return true;
        }

        private IReadOnlyList<Candidate> CrisisCandidates(string countryId)
        {
            bool isWaiting = _week() - _lastCrisisChoice < TickScheduler.WeeksPerYear;
            if (isWaiting || !_models.IsLive(countryId) || !_models.Finance.IsInCrisis(countryId))
            {
                return new List<Candidate>();
            }

            PolicyRules rules = _models.Content.World.Politics.Actors.Policy;
            var stance = new Stance(_models.Society.Read(countryId).Direction, 1.0);
            var steps = _models.Finance.Policy(countryId).Steps;
            return CandidateBuilder
                .Build(rules, steps, stance, new CandidateFilter(true, null))
                .Where(item => item.Label.Kind == CandidateKind.Crisis)
                .ToList();
        }
    }
}
