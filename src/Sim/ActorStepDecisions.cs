using System.Linq;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class ActorStep
    {
        private void Decide(Country country, StreamKey key, bool isInCrisis, ForecastPlan plan)
        {
            string id = country.CountryId;
            var stance = new Stance(_models.Society.Read(id).Direction, _governments[id].Leader.DelayScale);
            var filter = new CandidateFilter(isInCrisis, plan.Partners).WithEmergency(
                EmergencyGate.IsActive(_models, id)
            );
            var built = CandidateBuilder.Build(_rules.Policy, _models.Finance.Policy(id).Steps, stance, filter);
            var allowed = built.Where(item => Automation.AllowsCandidate(id, item)).ToList();
            var all = CandidateScreen.Apply(allowed, plan, _rules.Scoring.Forecast.Scale.Think.MaxCandidates);
            if (_decisions.Decide(country, all, plan) is Verdict verdict)
            {
                Adopt(_governments[id], verdict, new EventStamp(key.Year, id));
            }
        }

        private void Adopt(Government government, Verdict verdict, EventStamp stamp)
        {
            Candidate chosen = verdict.Chosen;
            if (chosen.Label.Kind != CandidateKind.Keep && government.TrySpend(chosen))
            {
                government.Queue.Add(chosen.Edit, chosen.DelayMonths);
                _events[stamp.CountryId].Add(ActorEvent.Adopted(stamp, verdict));
            }
        }
    }
}
