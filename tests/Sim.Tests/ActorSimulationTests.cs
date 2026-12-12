using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;
using Sources = System.Func<string, GS.Actors.IDecisionSource?>;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ActorSimulationTests
    {
        private const string Income = FiscalPolicy.IncomeTax;

        [Test]
        public void ForecastingNeverPerturbsTheMainRun()
        {
            List<YearSnapshotEventArgs> probing = Run(3, 60, id => new ProbingSource());
            List<YearSnapshotEventArgs> silent = Run(3, 60, id => new SilentSource());
            Assert.That(Fingerprint(probing), Is.EqualTo(Fingerprint(silent)));
        }

        [Test]
        public void TheSameSeedGivesTheSameGovernments()
        {
            Assert.That(Fingerprint(Run(4, 60, null)), Is.EqualTo(Fingerprint(Run(4, 60, null))));
        }

        [Test]
        public void LeaderRotationAddsRandomnessThatDivergesBetweenSeeds()
        {
            Assert.That(Leaders(Run(1, 80, null)), Is.Not.EqualTo(Leaders(Run(2, 80, null))));
        }

        [Test]
        public void LeadersRotateAndEachNewLeaderIsAnnounced()
        {
            List<YearSnapshotEventArgs> snapshots = Run(1, 80, null);
            IReadOnlyList<CountrySnapshot> final = snapshots[snapshots.Count - 1].Countries;
            Assert.That(final, Is.Not.Empty);
            Assert.That(final.Max(country => country.Actors.LeaderNumber), Is.GreaterThan(5));
            var events = snapshots.SelectMany(year => year.Countries).SelectMany(Events);
            Assert.That(events.Select(item => item.Kind), Does.Contain(ActorEventKind.LeaderStarted));
        }

        [Test]
        public void ADifferentDecisionSourceCanBePluggedInPerCountry()
        {
            List<YearSnapshotEventArgs> snapshots = Run(1, 20, id => id == "bumira" ? new FirstMoveSource() : null);
            int last = snapshots.FindLastIndex(year => year.Countries.Any(country => country.CountryId == "bumira"));
            Assert.That(last, Is.GreaterThan(0));
            Assert.That(IncomeTax(snapshots, "bumira", last), Is.Not.EqualTo(IncomeTax(snapshots, "bumira", 0)));
            Assert.That(IncomeTax(snapshots, "cyrenex", 0), Is.EqualTo(0.24));
        }

        [Test]
        public void CrisisOptionsAreOfferedOnlyWhileTheCountryIsInACrisis()
        {
            var offers = new Dictionary<string, List<Offer>>();
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Sources sources = id => Record(offers, id, new SpendingSource());
            List<YearSnapshotEventArgs> snapshots = Run(content, 2, 120, sources);
            bool anyCrisis = false;
            foreach (KeyValuePair<string, List<Offer>> item in offers)
            {
                for (int call = 0; call < item.Value.Count; call++)
                {
                    bool isInCrisis = Country(snapshots[item.Value[call].Year - 2000], item.Key).Finance.IsInCrisis;
                    Assert.That(!item.Value[call].HasOption || isInCrisis, Is.True);
                    anyCrisis |= item.Value[call].HasOption;
                }
            }

            Assert.That(anyCrisis, Is.True);
        }

        private static RecordingSource Record(Dictionary<string, List<Offer>> log, string id, IDecisionSource inner)
        {
            log[id] = new List<Offer>();
            return new RecordingSource(log[id], inner);
        }

        private static IEnumerable<ActorEvent> Events(CountrySnapshot country)
        {
            return country.Actors.Events;
        }

        private static CountrySnapshot Country(YearSnapshotEventArgs year, string id)
        {
            return year.Countries.Single(country => country.CountryId == id);
        }

        private static double IncomeTax(List<YearSnapshotEventArgs> snapshots, string id, int index)
        {
            return Country(snapshots[index], id).Actors.Levers[Income];
        }

        private static List<YearSnapshotEventArgs> Run(long seed, int years, Sources? sources)
        {
            return Run(ContentLoader.Load(DataDirectory.Find()), seed, years, sources);
        }

        private static List<YearSnapshotEventArgs> Run(ContentSet content, long seed, int years, Sources? sources)
        {
            var snapshots = new List<YearSnapshotEventArgs>();
            var simulation = new Simulation(content, seed, sources);
            simulation.YearCompleted += (sender, snapshot) => snapshots.Add(snapshot);
            simulation.Run(years);
            return snapshots;
        }

        private static List<string> Leaders(IEnumerable<YearSnapshotEventArgs> snapshots)
        {
            return snapshots.SelectMany(year => year.Countries).Select(Describe).ToList();
        }

        private static string Describe(CountrySnapshot country)
        {
            ActorReading actors = country.Actors;
            return actors.LeaderNumber + string.Join("+", actors.Traits) + actors.AgendaId;
        }

        private static List<double> Fingerprint(IEnumerable<YearSnapshotEventArgs> snapshots)
        {
            return snapshots.SelectMany(year => year.Countries).SelectMany(Numbers).ToList();
        }

        private static IEnumerable<double> Numbers(CountrySnapshot country)
        {
            return country
                .Stocks.Values.Append(country.Society.Stability)
                .Append(country.Finance.Debt)
                .Append(country.Finance.Trust)
                .Append(country.Actors.Capital)
                .Concat(country.Actors.Levers.Values);
        }

        private sealed class Offer
        {
            public Offer(int year, bool hasOption)
            {
                Year = year;
                HasOption = hasOption;
            }

            public int Year { get; }

            public bool HasOption { get; }
        }

        private sealed class RecordingSource : IDecisionSource
        {
            private readonly List<Offer> _offers;
            private readonly IDecisionSource _inner;

            public RecordingSource(List<Offer> offers, IDecisionSource inner)
            {
                _offers = offers;
                _inner = inner;
            }

            public Verdict Decide(DecisionContext context)
            {
                bool hasOption = context.Candidates.Any(candidate => candidate.Label.Subject == "gagal_bayar");
                _offers.Add(new Offer(context.Year, hasOption));
                return _inner.Decide(context);
            }
        }
    }
}
