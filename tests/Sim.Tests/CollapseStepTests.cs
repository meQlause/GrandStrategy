using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class CollapseStepTests
    {
        private const string Parent = "bumira";
        private const int Year = 2040;

        private ModelSet _models = null!;
        private CollapseStep _collapse = null!;

        [SetUp]
        public void Build()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            _models = new ModelSet(content, society, finance, new TierRunner(content));
            _collapse = new CollapseStep(_models, new Breakaway(_models, 1, _models.RegisterChild, null));
        }

        [Test]
        public void ManyProvincesRiseTogetherAfterTheWarning()
        {
            int before = _models.War.Map.OwnedBy(Parent).Count();
            Ruin(12);
            Assert.That(_collapse.Read(Parent).Stage, Is.EqualTo(CollapseStage.Breaking));
            Assert.That(_collapse.Read(Parent).MonthsLeft, Is.EqualTo(1));
            Assert.That(_models.War.Book.Fronts, Is.Empty);
            Ruin(1);
            CollapseReading reading = _collapse.Read(Parent);
            Assert.That(reading.Stage, Is.EqualTo(CollapseStage.InternalWar));
            Assert.That(reading.Rebels, Has.Count.EqualTo(Rules.MaxFactions));
            Assert.That(_models.War.Book.FrontsOf(Parent), Has.Count.EqualTo(Rules.MaxFactions));
            Assert.That(_models.War.Map.OwnedBy(Parent).Count(), Is.EqualTo(1));
            Assert.That(reading.Rebels.Sum(id => _models.War.Map.OwnedBy(id).Count()), Is.EqualTo(before - 1));
            Assert.That(reading.RebelTroops, Is.GreaterThan(0.0));
        }

        [Test]
        public void EnoughTroopsHoldTheProvinces()
        {
            Country parent = _models.ById[Parent];
            for (int month = 0; month < 24; month++)
            {
                parent.Ledger.Add(Troops, parent.Ledger.Get(People) * 0.2);
                Ruin(1);
            }

            Assert.That(_collapse.Read(Parent).Stage, Is.EqualTo(CollapseStage.RestlessRegions));
            Assert.That(_models.War.Book.Fronts, Is.Empty);
        }

        [Test]
        public void PayingDebtsDuringTheWarningStopsTheCountdown()
        {
            Ruin(6);
            Assert.That(_collapse.IsCollapsing(Parent), Is.True);
            _models.Arrears.Set(Parent, 0.3);
            _collapse.Month(Year);
            Assert.That(_collapse.Read(Parent).Stage, Is.EqualTo(CollapseStage.Calm));
            Assert.That(_collapse.IsCollapsing(Parent), Is.False);
        }

        [Test]
        public void LosingTheLastProvinceIsTheEnd()
        {
            Ruin(13);
            string rebel = _collapse.Read(Parent).Rebels[0];
            _models.War.Map.Occupy(_models.War.Map.OwnedBy(Parent).Single(), rebel);
            Front front = _models.War.Book.FrontBetween(Parent, rebel)!;
            Victory.Claim(Field(), front, rebel, Parent);
            _collapse.Month(Year + 1);
            Assert.That(_models.IsLive(Parent), Is.False);
            Assert.That(_models.War.Book.FrontsOf(Parent), Is.Empty);
            Assert.That(_collapse.Read(Parent).HasFallen, Is.True);
            Assert.That(_collapse.Read(Parent).Stage, Is.EqualTo(CollapseStage.Fallen));
        }

        [Test]
        public void PeaceWithOneRebelLeavesTheOtherFrontsOpen()
        {
            Ruin(13);
            IReadOnlyList<string> rebels = _collapse.Read(Parent).Rebels;
            var move = new WarMove(WarMoveKind.Propose, rebels[1], PeaceTerms.StatusQuo);
            _models.War.Apply(move, Parent, new List<ScoreTerm>());
            Assert.That(_models.War.Book.FrontBetween(Parent, rebels[1]), Is.Null);
            Assert.That(_models.War.Book.FrontBetween(Parent, rebels[0]), Is.Not.Null);
        }

        [Test]
        public void RebelsTakeRecognitionUntilTheyReachTheCapital()
        {
            Ruin(13);
            IReadOnlyList<string> rebels = _collapse.Read(Parent).Rebels.ToList();
            _models.War.Book.FrontBetween(Parent, rebels[0])!.Balance = _models.War.Rules.Combat.Battle.CaptureAt * 0.9;
            foreach (string id in rebels)
            {
                _models.War.Offer(new WarMove(WarMoveKind.Propose, id, PeaceTerms.StatusQuo), Parent);
            }

            _collapse.Month(Year);
            Assert.That(_models.War.Book.FrontsOf(Parent).Single().Involves(rebels[0]), Is.True);
            Assert.That(rebels.Skip(1).All(id => _models.War.Book.HasTruce(Parent, id, Year + 1)), Is.True);
            Assert.That(_models.IsLive(rebels[1]), Is.True);
        }

        [Test]
        public void ASingleProvinceStateFightsForItsCapital()
        {
            foreach (string id in _models.War.Map.OwnedBy(Parent).Skip(1).ToList())
            {
                _models.War.Map.Annex(id, "ardenia");
            }

            Ruin(13);
            Assert.That(_collapse.Read(Parent).IsCapitalFight, Is.True);
            Ruin(60);
            Assert.That(_collapse.Read(Parent).HasFallen, Is.True);
            Assert.That(_models.IsLive(Parent), Is.True);
            Assert.That(_collapse.Read(Parent).IsCapitalFight, Is.True);
            Assert.That(_collapse.Read(Parent).RebelTroops, Is.Zero);
        }

        private RevoltRules Rules => _models.Content.Collapse!.Revolt;

        private string Troops => _models.War.Rules.Stocks.TroopsId;

        private string People => _models.Content.World.Population.PopulationStockId;

        private void Ruin(int months)
        {
            for (int month = 0; month < months && !_collapse.Read(Parent).HasFallen; month++)
            {
                _models.Arrears.Set(Parent, 1.0);
                _models.Society.ResetStability(Parent, 0.1);
                _collapse.Month(Year);
            }
        }

        private WarField Field() =>
            new WarField(_models.War.Rules, _models.War.Map, _models.Trade.Relations, _models.Finance)
            {
                Book = _models.War.Book,
                Fallback = _models.Finance,
                Countries = _models.ById,
                PopulationId = People,
                Year = Year,
            };
    }
}
