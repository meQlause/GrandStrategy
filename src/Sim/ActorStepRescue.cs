using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class ActorStep
    {
        public System.Func<string, bool> IsCollapsing { get; set; } = _ => false;

        private bool MustRescue(string countryId, bool isInCrisis) =>
            isInCrisis && IsCollapsing(countryId) && Automation.IsAutomated(countryId, AdvisorDomain.Economy);

        private void Rescue(Country country, StreamKey key, ForecastPlan plan)
        {
            string id = country.CountryId;
            var stance = new Stance(_models.Society.Read(id).Direction, _governments[id].Leader.DelayScale);
            var filter = new CandidateFilter(true, plan.Partners);
            List<Candidate> options = CandidateBuilder
                .Build(_rules.Policy, _models.Finance.Policy(id).Steps, stance, filter)
                .Where(item => item.Label.Kind == CandidateKind.Keep || item.Label.Kind == CandidateKind.Crisis)
                .ToList();
            if (_decisions.DecideForced(country, options, plan) is Verdict verdict)
            {
                Adopt(_governments[id], verdict, new EventStamp(key.Year, id));
            }
        }
    }
}
