using System.Collections.Generic;
using GS.Actors;
using GS.Core;

namespace GS.Tests.Actors
{
    internal static class ActorFixture
    {
        public const string Tax = "tax:income";
        public const string Welfare = "budget:welfare";

        public static readonly PackageRules Packages = new PackageRules(0.9, 2);

        public static PolicyRules Policy()
        {
            var names = new List<string> { "rendah", "normal", "tinggi" };
            var taxRange = new LeverRange(new List<double> { 0.1, 0.2, 0.3 }, names);
            var welfareRange = new LeverRange(new List<double> { 0.0, 0.04, 0.1 }, names);
            var levers = new List<PolicyLever>
            {
                new PolicyLever("pajak_penghasilan", Tax, taxRange, new LeverTerms(1.0, true, "revenue")),
                new PolicyLever("anggaran_welfare", Welfare, welfareRange, new LeverTerms(0.5, false, "spending")),
            };
            var options = new List<CrisisOption>
            {
                new CrisisOption("penghematan", null, 0.5, 0.5),
                new CrisisOption("gagal_bayar", new DebtRelief(0.9, 0.5), 1.0, 6.0),
            };
            var costs = new PolicyCosts(new PowerEnds(24.0, 4.0), new PowerEnds(2.0, 0.5));
            return new PolicyRules(levers, options, costs, Packages);
        }

        public static Dictionary<string, int> Current()
        {
            return new Dictionary<string, int>
            {
                { Tax, 1 },
                { Welfare, 1 },
                { "budget:health", 0 },
            };
        }

        public static ScoringRules Scoring(double margin)
        {
            var assets = new List<AssetValue> { new AssetValue("edu", 2.0, 1.0) };
            var weights = new ScoringWeights(1.0, 0.5, new CapitalPrice(0.01, 4.0), margin);
            var objectives = new Dictionary<string, double> { { SocietyKeys.Stability, 1.0 } };
            var risks = new Dictionary<string, double> { { ActorKeys.DebtToOutput, -1.0 } };
            return new ScoringRules(weights, objectives, risks, new ForecastRules(2, 4, assets, Scale()));
        }

        public static AgendaGoal Agenda()
        {
            return new AgendaGoal("turunkan_utang", ActorKeys.DebtToOutput, -1.0, 0.1);
        }

        public static Outlook Outlook(double workers, double elite, double stability, double debt)
        {
            var satisfaction = new Dictionary<string, double> { { "workers", workers }, { "elite", elite } };
            var metrics = new Dictionary<string, double>
            {
                { SocietyKeys.Stability, stability },
                { ActorKeys.DebtToOutput, debt },
                { "edu", 0.5 },
            };
            return new Outlook(satisfaction, metrics, metrics);
        }

        public static Outlook WithEdu(Outlook source, double edu)
        {
            var metrics = new Dictionary<string, double>(source.Metrics);
            metrics["edu"] = edu;
            return new Outlook(source.Satisfaction, metrics, metrics);
        }

        public static Dictionary<string, double> Power(double workers, double elite)
        {
            return new Dictionary<string, double> { { "workers", workers }, { "elite", elite } };
        }

        public static LeaderTrait Trait(string id, double delayScale)
        {
            return new LeaderTrait(id, new List<Modifier>(), delayScale, new Dictionary<string, double>());
        }

        public static TermStart Start(double debt)
        {
            var metrics = new Dictionary<string, double> { { ActorKeys.DebtToOutput, debt } };
            return new TermStart(2000, 1, metrics);
        }

        public static Leader NewLeader(double debt, params LeaderTrait[] traits)
        {
            return new Leader(Start(debt), traits, Agenda(), 2005);
        }

        public static Dictionary<string, double> Debt(double value)
        {
            return new Dictionary<string, double> { { ActorKeys.DebtToOutput, value } };
        }

        public static DecisionContext Context(IReadOnlyList<Candidate> moves, IForecaster forecaster)
        {
            var standing = new Standing(Power(0.5, 0.5), NewLeader(0.2), 2002, 1.0);
            return new DecisionContext(moves, standing, forecaster, 10.0);
        }

        public static Candidate Move(string name, double cost)
        {
            var label = new CandidateLabel(CandidateKind.Step, name, 1.0, new List<LeverMove>());
            return new Candidate(label, Candidate.Keep.Edit, cost, 0);
        }

        private static ScaleRules Scale()
        {
            var coarse = new CoarseRules(0.0, 2, 4);
            var history = new HistoryRules(104, 4, 10, 5).WithRecentMonths(24);
            return new ScaleRules(3, new ThinkRules(48, 24), coarse, history);
        }
    }
}
