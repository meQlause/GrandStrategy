using System.Collections.Generic;
using GS.Core;
using GS.Trade;
using NUnit.Framework;

namespace GS.Tests.Trading
{
    [TestFixture]
    public sealed class RelationTradeTests
    {
        [Test]
        public void ASanctionLowersTheTargetsViewOfTheActorAndNotTheReverse()
        {
            TradeWorld world = TradeFixture.World(1.0, TradeFixture.Relations(0.0));
            Participant actor = TradeFixture.Seat("alpha", 0.0, 0.0, Stance("sanction:beta", 1.0));
            world.Settle(new[] { actor, TradeFixture.Seat("beta", 0.0, 0.0) });
            Assert.That(world.Relations.Get("beta", "alpha"), Is.LessThan(-0.09));
            Assert.That(world.Relations.Get("alpha", "beta"), Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void AnExportBanHurtsEveryPartnerAndALowTariffHurtsNobody()
        {
            TradeWorld world = TradeFixture.World(1.0, TradeFixture.Relations(0.0));
            Participant actor = TradeFixture.Seat("alpha", 0.0, 0.0, Stance("ban:pangan", 1.0));
            Participant quiet = TradeFixture.Seat("beta", 0.0, 0.0, Stance("tariff:pangan", 0.05));
            world.Settle(new[] { actor, quiet, TradeFixture.Seat("gamma", 0.0, 0.0) });
            Assert.That(world.Relations.Get("beta", "alpha"), Is.EqualTo(-0.02).Within(1e-9));
            Assert.That(world.Relations.Get("gamma", "alpha"), Is.EqualTo(-0.02).Within(1e-9));
            Assert.That(world.Relations.Get("alpha", "beta"), Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void AHighTariffOnlyHurtsTheSellersThatActuallySupplyTheActor()
        {
            TradeWorld world = TradeFixture.World(1.0, TradeFixture.Relations(0.0));
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0, Stance("tariff:pangan", 0.4));
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            world.Settle(new[] { seller, buyer, TradeFixture.Seat("gamma", 0.0, 0.0) });
            Assert.That(world.Relations.Get("alpha", "beta"), Is.LessThan(0.0));
            Assert.That(world.Relations.Get("gamma", "beta"), Is.EqualTo(0.0).Within(1e-9));
        }

        [Test]
        public void OngoingTradeNudgesBothDirectionsUp()
        {
            TradeWorld world = TradeFixture.World(1.0, TradeFixture.Relations(0.0));
            Participant seller = TradeFixture.Seat("alpha", 1000.0, 0.0);
            world.Settle(new[] { seller, TradeFixture.Seat("beta", 0.0, 100.0) });
            Assert.That(world.Relations.Get("alpha", "beta"), Is.EqualTo(0.01).Within(1e-9));
            Assert.That(world.Relations.Get("beta", "alpha"), Is.EqualTo(0.01).Within(1e-9));
        }

        [Test]
        public void AHostileRelationRaisesTheLandedCostSoTheBuyerGetsLess()
        {
            Participant friendly = Buy(0.0, new RelationStarts(Start(0.0), new RelationStart(0.0, 0.0)));
            Participant hostile = Buy(1.0, new RelationStarts(Start(-1.0), new RelationStart(-1.0, -1.0)));
            Assert.That(hostile.Ledger.Get("uang"), Is.LessThan(friendly.Ledger.Get("uang")));
        }

        [Test]
        public void ARelationBuiltFromAForkDoesNotLeakIntoTheOriginal()
        {
            TradeWorld world = TradeFixture.World(1.0, TradeFixture.Relations(0.0));
            TradeWorld fork = world.Fork();
            Participant actor = TradeFixture.Seat("alpha", 0.0, 0.0, Stance("sanction:beta", 1.0));
            fork.Settle(new[] { actor, TradeFixture.Seat("beta", 0.0, 0.0) });
            Assert.That(world.Relations.Get("beta", "alpha"), Is.EqualTo(0.0));
        }

        private static Dictionary<string, RelationStart> Start(double value)
        {
            var start = new RelationStart(value, value);
            return new Dictionary<string, RelationStart> { { "alpha>beta", start }, { "beta>alpha", start } };
        }

        private static Participant Buy(double cost, RelationStarts starts)
        {
            var impacts = new RelationImpacts(0.0, 0.0, 0.0, 0.0);
            var bands = new List<StabilityBand> { new StabilityBand("netral", -1.0) };
            var rules = new RelationRules(impacts, new RelationTuning(0.0, 0.2 * cost, 0.3, 0.3), bands, starts);
            Participant buyer = TradeFixture.Seat("beta", 0.0, 100.0);
            TradeFixture.World(1.0, rules).Settle(new[] { TradeFixture.Seat("alpha", 1000.0, 0.0), buyer });
            return buyer;
        }

        private static Dictionary<string, double> Stance(string key, double value)
        {
            return new Dictionary<string, double> { { key, value } };
        }
    }
}
