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
    public sealed class PostwarStepTests
    {
        private const string Occupier = "bumira";
        private const string Occupied = "cyrenex";
        private const string Third = "ardenia";

        [Test]
        public void AnOccupationEndsWhenItsTermIsOver()
        {
            WarField field = Field(0.0);
            PostwarStep.Monthly(field);
            Assert.That(field.Book.Postwar.IsOccupied(Occupied), Is.True);
            field.Year = 2003;
            PostwarStep.Monthly(field);
            Assert.That(field.Book.Postwar.IsOccupied(Occupied), Is.False);
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.OccupationEnded), Is.True);
        }

        [Test]
        public void AThinGarrisonLosesToResistanceSoonerThanAFullOne()
        {
            Assert.That(MonthsHeld(0.0), Is.LessThan(MonthsHeld(1.0)));
        }

        [Test]
        public void ResistanceAlsoEndsTheInfluenceOfTheOccupier()
        {
            WarField field = Field(1.0);
            field.Book.MarkVictory(Occupier, Occupied, 2010);
            field.Book.Postwar.Of(Occupied)!.Resistance = 1.0;
            PostwarStep.Monthly(field);
            Assert.That(field.Book.BeatenBy(Occupier, 2001), Is.Empty);
            Assert.That(field.Book.HasTruce(Occupier, Occupied, 2001), Is.True);
        }

        [Test]
        public void AnOccupiedCountryCannotStartAWarOrBeAttacked()
        {
            WarField field = Field(0.0);
            Declare(field, Occupied, Third);
            Declare(field, Third, Occupied);
            Assert.That(field.Book.Fronts, Is.Empty);
            var context = new WarContext(field.Rules, field.Map, field.Book, Occupied);
            var moves = WarCandidates.Build(context, new Dictionary<string, int>(), 1.0);
            Assert.That(moves.Any(item => item.Edit.War?.Kind == WarMoveKind.Declare), Is.False);
        }

        private static void Declare(WarField field, string actorId, string targetId) =>
            WarResolution.Apply(
                field,
                new WarMove(WarMoveKind.Declare, targetId, PeaceTerms.StatusQuo),
                actorId,
                new List<ScoreTerm>()
            );

        private static int MonthsHeld(double troopsPerPerson)
        {
            WarField field = Field(1.0);
            StockLedger ledger = field.Countries[Occupier].Ledger;
            string troops = field.Rules.Stocks.TroopsId;
            ledger.Remove(troops, ledger.Get(troops));
            ledger.Add(troops, troopsPerPerson * field.Countries[Occupied].Ledger.Get(field.PopulationId));
            int months = 0;
            while (field.Book.Postwar.IsOccupied(Occupied) && months < 1000)
            {
                PostwarStep.Monthly(field);
                months++;
            }

            return months;
        }

        private static WarField Field(double resistance)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            var models = new ModelSet(content, society, finance, new TierRunner(content));
            var occupation = new PostwarRules(3, 0.15, new GarrisonRules(0.01, 0.01, 0.8), resistance);
            var field = new WarField(
                world.Politics.War.WithSettlement(new SettlementRules(10, 3, 0.5, occupation)),
                models.War.Map,
                models.Trade.Relations,
                finance
            )
            {
                Fallback = finance,
                Countries = content.Countries.ToDictionary(country => country.CountryId),
                PopulationId = world.Population.PopulationStockId,
                Year = 2000,
            };
            field.Book.Postwar.Open(new PostwarOccupation(Occupier, Occupied, 2000, 2003));
            return field;
        }
    }
}
