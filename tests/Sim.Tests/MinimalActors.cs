using System.Collections.Generic;
using GS.Core;

namespace GS.Tests.Sim
{
    internal static class MinimalActors
    {
        public static PoliticsSetup Politics(string countryId)
        {
            var ends = new PowerEnds(1.0, 1.0);
            var packages = new PackageRules(0.9, 2);
            var costs = new PolicyCosts(ends, ends);
            var policy = new PolicyRules(new List<PolicyLever>(), new List<CrisisOption>(), costs, packages);
            var weights = new ScoringWeights(1.0, 0.5, new CapitalPrice(0.01, 0.0), 0.001);
            var none = new Dictionary<string, double>();
            var forecast = new ForecastRules(2, 2, new List<AssetValue>(), Scale());
            var scoring = new ScoringRules(weights, none, none, forecast);
            var traits = new List<LeaderTrait>
            {
                new LeaderTrait("one", new List<Modifier>(), 1.0, none),
                new LeaderTrait("two", new List<Modifier>(), 0.5, none),
            };
            var agendas = new List<AgendaGoal> { new AgendaGoal("goal", SocietyKeys.Stability, 1.0, 0.1) };
            var leaders = new LeaderRules(traits, agendas, new YearSpan(2, 3), 1.0);
            var actors = new ActorRules(policy, scoring, new CapitalRules(1.0, 4.0, 0.5, 0.3), leaders);
            return new PoliticsSetup(MinimalSociety.Setup(countryId), actors, WarRules.None);
        }

        private static ScaleRules Scale()
        {
            var coarse = new CoarseRules(0.0, 2, 4);
            var history = new HistoryRules(104, 4, 10, 5).WithRecentMonths(24);
            return new ScaleRules(3, new ThinkRules(48, 24), coarse, history);
        }
    }
}
