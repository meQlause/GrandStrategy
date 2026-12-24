using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using GS.Data;
using GS.Events;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class RealtimeClockTests
    {
        private const string Player = "ardenia";
        private const double FrameSeconds = 0.02;

        private static readonly HashSet<string> ReadOnlyByKey = new HashSet<string> { "ModifierSet._resolved" };

        private ContentSet _content = null!;
        private EventCatalog _catalog = null!;

        [OneTimeSetUp]
        public void LoadRules()
        {
            _content = ContentLoader.Load(DataDirectory.Find());
            _catalog = EventLoader.Load(DataDirectory.Find(), _content);
        }

        [Test]
        public void ARealtimeGameWithOrdersEndsExactlyLikeTheSameGamePlayedTurnByTurn()
        {
            using RealtimeClock clock = Started(26.0);
            RunUntil(clock, 30);
            Assert.That(clock.Order(world => Automate(world, AdvisorDomain.Economy)), Is.True);
            RunUntil(clock, 90);
            clock.Speed = 4.0;
            RunUntil(clock, 104);
            Assert.That(clock.Order(world => Automate(world, AdvisorDomain.Military)), Is.True);
            clock.Speed = 26.0;
            RunUntil(clock, 170);
            Simulation shown = clock.Front.Shown;
            Simulation replayed = SaveService.Load(_content, SaveService.Save(shown), null, _catalog);
            IReadOnlyList<string> live = Print(shown.Fork());
            IReadOnlyList<string> turns = Print(replayed.Fork());
            Assert.That(live, Has.Count.EqualTo(turns.Count));
            Assert.That(live.Zip(turns).Where(pair => pair.First != pair.Second).Take(2), Is.Empty);
        }

        [Test]
        public void TheDateOnlyMovesForwardAndNeverPassesAnUnfinishedWeek()
        {
            using RealtimeClock clock = Started(26.0);
            double before = clock.Date;
            var watch = Stopwatch.StartNew();
            while (clock.Front.Week < 110 && watch.Elapsed.TotalSeconds < 60.0)
            {
                clock.Frame(FrameSeconds);
                Assert.That(clock.Date, Is.GreaterThanOrEqualTo(before));
                Assert.That(clock.Date, Is.GreaterThanOrEqualTo(clock.Front.Week));
                before = clock.Date;
                SpinWait.SpinUntil(() => false, 1);
            }

            Assert.That(clock.Front.Week, Is.GreaterThanOrEqualTo(110));
        }

        [Test]
        public void EveryWeekAndEveryYearIsShownOnceInOrder()
        {
            using RealtimeClock clock = Started(26.0);
            var weeks = new List<long>();
            var years = new List<int>();
            clock.Shown += (_, args) =>
            {
                weeks.AddRange(args.Step.Weeks.Select(view => view.Week));
                years.AddRange(args.Step.Year == null ? Array.Empty<int>() : new[] { args.Step.Year.Year });
            };
            RunUntil(clock, 106);
            Assert.That(weeks, Is.EqualTo(Enumerable.Range(1, weeks.Count)));
            Assert.That(years, Is.EqualTo(YearsTurnByTurn(weeks.Count)));
        }

        [Test]
        public void APausedClockHoldsTheDateAndStillTakesOrders()
        {
            using RealtimeClock clock = Started(4.0);
            RunUntil(clock, 5);
            clock.IsPaused = true;
            double date = clock.Date;
            clock.Frame(10.0);
            Assert.That(clock.Order(world => Automate(world, AdvisorDomain.Trade)), Is.True);
            Assert.That(clock.Date, Is.EqualTo(date));
            Assert.That(clock.Front.Shown.Player.IsAutomated(Player, AdvisorDomain.Trade), Is.False);
            Assert.That(clock.CopyFront().Player.IsAutomated(Player, AdvisorDomain.Trade), Is.False);
        }

        [Test]
        public void AStepEndsInTheWeekThatBringsNewsForThePlayer()
        {
            var world = new Simulation(_content, 5, null, _catalog);
            world.SetPlayerCountry(Player);
            world.Choices.HoldEvents(true);
            using var clock = new RealtimeClock(world, new ClockRules()) { Speed = 26.0, IsPaused = false };
            WorldStep? told = null;
            clock.Shown += (_, args) =>
            {
                told = args.Step.News.Count > 0 ? args.Step : told;
                clock.IsPaused = told != null;
            };
            RunUntil(clock, 1500);
            Assert.That(told, Is.Not.Null);
            Assert.That(clock.Front.Week, Is.EqualTo(told!.Week));
            Assert.That(PlayerNews.Read(told.Shown, NewsKinds.All), Is.SupersetOf(told.News));
        }

        private static bool Automate(Simulation world, AdvisorDomain domain)
        {
            world.Player.SetAutomation(Player, domain, false);
            return true;
        }

        private static void RunUntil(RealtimeClock clock, long week)
        {
            var watch = Stopwatch.StartNew();
            while (clock.Front.Week < week && !clock.IsPaused && watch.Elapsed.TotalSeconds < 60.0)
            {
                clock.Frame(FrameSeconds);
                SpinWait.SpinUntil(() => false, 1);
            }
        }

        private List<int> YearsTurnByTurn(int weeks)
        {
            var world = new Simulation(_content, 5, null, _catalog);
            var years = new List<int>();
            world.YearCompleted += (_, args) => years.Add(args.Year);
            world.RunWeeks(weeks);
            return years;
        }

        private IReadOnlyList<string> Print(Simulation world)
        {
            var graph = new ObjectGraph(new ObjectGraph(null, _content, _catalog), world);
            return new WorldPrint(graph, graph.Items, ReadOnlyByKey).Lines;
        }

        private RealtimeClock Started(double speed)
        {
            var world = new Simulation(_content, 5, null, _catalog);
            world.SetPlayerCountry(Player);
            var rules = new ClockRules { PauseOn = Array.Empty<string>() };
            return new RealtimeClock(world, rules) { Speed = speed, IsPaused = false };
        }
    }
}
