using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using CandList = System.Collections.Generic.IReadOnlyList<GS.Actors.Candidate>;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    internal static class AdvisorEngine
    {
        public static (double Cost, int Delay, int Count) TallyChanges(PolicyRules rules, Steps cur, Steps req, int del)
        {
            double cost = 0.0;
            int delay = 0;
            int count = 0;
            foreach (PolicyLever lever in rules.Levers)
            {
                if (IsValidMove(lever, cur, req, out _))
                {
                    cost += lever.Terms.Cost;
                    delay = Math.Max(delay, lever.Terms.IsDelayed ? del : 0);
                    count++;
                }
            }

            return (cost, delay, count);
        }

        public static Dictionary<string, int> ValidChanges(PolicyRules rules, Steps cur, Steps req)
        {
            var valid = new Dictionary<string, int>();
            foreach (PolicyLever lever in rules.Levers)
            {
                if (IsValidMove(lever, cur, req, out int next))
                {
                    valid[lever.Target] = next;
                }
            }

            return valid;
        }

        public static AdvisorSuggestion? Advise(ModelSet models, ActorStep actors, string id, AdvisorDomain? domain)
        {
            if (!models.IsLive(id) || !actors.TryGovernment(id, out Government? government))
            {
                return null;
            }

            Country country = models.ById[id];
            int aiTier = models.Research?.Tier(id, models.Content.AiRules.Stocks.BranchId) ?? 0;
            ForecastPlan basePlan = ForecastPlans.For(models, country, new StreamKey(0, TickScheduler.StartYear, 0));
            int horizon = basePlan.HorizonYears + (aiTier / 2);
            var plan = new ForecastPlan(basePlan.Key, horizon, basePlan.Partners);
            var stance = new Stance(models.Society.Read(id).Direction, government!.Leader.DelayScale);
            CandList built = Candidates(models, id, stance, plan);
            var scoped = domain == null ? built : built.Where(item => MatchesDomain(item, domain.Value)).ToList();
            int limit = models.Content.World.Politics.Actors.Scoring.Forecast.Scale.Think.MaxCandidates;
            Verdict? verdict = actors.Decisions.Decide(country, CandidateScreen.Apply(scoped, plan, limit), plan);
            if (verdict == null || verdict.Chosen.Label.Kind == CandidateKind.Keep)
            {
                return null;
            }

            Candidate picked = verdict.Chosen;
            AdvisorDomain resolved = domain ?? ResolveDomain(picked);
            double gain = verdict.Reasons.Sum(item => item.Value);
            var suggestion = new AdvisorSuggestion(resolved, picked.Label.Subject, picked.Cost, horizon);
            return suggestion.WithDetails(gain, verdict.Motives, picked.Edit.Changes);
        }

        private static bool IsValidMove(PolicyLever lever, Steps cur, Steps req, out int next) =>
            req.TryGetValue(lever.Target, out next)
            && cur.TryGetValue(lever.Target, out int now)
            && next != now
            && next >= 0
            && next < lever.Range.Levels.Count;

        private static AdvisorDomain ResolveDomain(Candidate picked)
        {
            string? first = picked.Edit.Changes.Keys.FirstOrDefault();
            return first == null ? AdvisorDomain.Economy : DomainAutomation.DomainOfTarget(first);
        }

        private static bool MatchesDomain(Candidate item, AdvisorDomain domain)
        {
            if (item.Label.Kind == CandidateKind.Keep)
            {
                return true;
            }

            if (item.Label.Kind == CandidateKind.Crisis)
            {
                return domain == AdvisorDomain.Economy;
            }

            return item.Edit.Changes.Keys.All(target => DomainAutomation.DomainOfTarget(target) == domain);
        }

        private static CandList Candidates(ModelSet mod, string id, Stance sta, ForecastPlan plan)
        {
            PolicyRules policy = mod.Content.World.Politics.Actors.Policy;
            Steps steps = mod.Finance.Policy(id).Steps;
            bool crisis = mod.Finance.IsInCrisis(id);
            var filter = new CandidateFilter(crisis, plan.Partners).WithEmergency(EmergencyGate.IsActive(mod, id));
            return CandidateBuilder.Build(policy, steps, sta, filter);
        }
    }
}
