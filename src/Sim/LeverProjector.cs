using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using Move = System.ValueTuple<System.Collections.Generic.IReadOnlyDictionary<string, int>, int>;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    internal static class LeverProjector
    {
        public static PolicyProjection? Run(ModelSet models, ActorStep actors, string id, Move move)
        {
            if (!actors.TryGovernment(id, out Government? government))
            {
                return null;
            }

            PolicyRules rules = models.Content.World.Politics.Actors.Policy;
            Steps current = models.Finance.Policy(id).Steps;
            Dictionary<string, int> valid = AdvisorEngine.ValidChanges(rules, current, move.Item1);
            Country country = models.ById[id];
            ForecastPlan plan = ForecastPlans.For(models, country, new StreamKey(0, TickScheduler.StartYear, 0));
            var forecaster = new CountryForecaster(models, country, government!.Queue, plan);
            var label = new CandidateLabel(CandidateKind.Step, string.Empty, 0.0, new List<LeverMove>());
            var moved = new Candidate(label, new PolicyEdit(valid, null), 0.0, move.Item2);
            IReadOnlyList<Outlook> outlooks = forecaster.ForecastMonthly(new[] { Candidate.Keep, moved });
            int months = TickScheduler.MonthsPerYear;
            return new PolicyProjection(months, move.Item2, Summarize(outlooks[0]), Summarize(outlooks[1]));
        }

        private static Dictionary<string, double> Summarize(Outlook outlook)
        {
            return new Dictionary<string, double>
            {
                { HudMetricIds.Stability, outlook.Metrics[SocietyKeys.Stability] },
                { HudMetricIds.Trust, outlook.Metrics[ActorKeys.Trust] },
                { HudMetricIds.DebtLoad, outlook.Metrics[ActorKeys.DebtToOutput] },
                { HudMetricIds.Output, outlook.Metrics[HudMetricIds.Output] },
                { HudMetricIds.Budget, outlook.Metrics[HudMetricIds.Budget] },
                { HudMetricIds.Satisfaction, HudMetricReader.MeanSatisfaction(outlook.Satisfaction.Values.ToList()) },
            };
        }
    }
}
