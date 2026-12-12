using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Research;
using GS.Sim;
using GS.Society;
using NUnit.Framework;
using Axes = System.ValueTuple<double, double, double>;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class NuclearWarTests
    {
        private static readonly string[] ActiveCountries = { "ardenia", "bumira" };

        private static readonly WarMoveKind[] ExpectedMoves =
        {
            WarMoveKind.NuclearThreat,
            WarMoveKind.NuclearTactical,
            WarMoveKind.NuclearStrategic,
        };

        [Test]
        public void StrikesInflictRadiationAndFalloutScaledByPowerAndReach()
        {
            WarField low = FieldWithAxes((0.5, 1.0, 0.0), 0.0, 0.0);
            WarField high = FieldWithAxes((4.0, 1.0, 0.0), 0.0, 0.0);
            NuclearStrike.Execute(low, Move(WarMoveKind.NuclearTactical, "ardenia"), "bumira");
            NuclearStrike.Execute(high, Move(WarMoveKind.NuclearTactical, "ardenia"), "bumira");
            Assert.That(high.Damage.Read("ardenia_a3_1", "radiasi"), Is.GreaterThan(0.0));
            Assert.That(DamageSum(high, "ardenia_a3_1"), Is.GreaterThan(DamageSum(low, "ardenia_a3_1")));
            WarField strategic = FieldWithAxes((2.0, 1.0, 4.0), 0.0, 0.0);
            NuclearStrike.Execute(strategic, Move(WarMoveKind.NuclearStrategic, "ardenia"), "bumira");
            Assert.That(strategic.Damage.Read("ardenia_a1_1", "radiasi"), Is.GreaterThan(0.0));
            Assert.That(strategic.Damage.Read("ardenia_a1_2", "radiasi"), Is.GreaterThan(0.0));
            Assert.That(strategic.Damage.Read("ardenia_a2_1", "radiasi"), Is.GreaterThan(0.0));
        }

        [Test]
        public void HigherSpeedAxisReducesNuclearAirDefenseInterception()
        {
            WarField slow = FieldWithAxes((2.0, 0.2, 0.0), 120.0, 0.0);
            WarField fast = FieldWithAxes((2.0, 8.0, 0.0), 120.0, 0.0);
            NuclearStrike.Execute(slow, Move(WarMoveKind.NuclearTactical, "ardenia"), "bumira");
            NuclearStrike.Execute(fast, Move(WarMoveKind.NuclearTactical, "ardenia"), "bumira");
            Assert.That(DamageSum(fast, "ardenia_a3_1"), Is.GreaterThan(DamageSum(slow, "ardenia_a3_1")));
        }

        [Test]
        public void SecondStrikeTriggersAutomaticallyWhenTargetHasEnoughWarheads()
        {
            WarField armed = FieldWithAxes((1.0, 1.0, 0.0), 0.0, 4.0);
            NuclearStrike.Execute(armed, Move(WarMoveKind.NuclearTactical, "ardenia"), "bumira");
            Assert.That(armed.Countries["ardenia"].Ledger.Get("hulu_ledak"), Is.LessThan(4.0));
            Assert.That(armed.Damage.Read("bumira_b1_1", "radiasi"), Is.GreaterThan(0.0));
            Assert.That(armed.Events.Any(item => item.Kind == WarEventKind.SecondStrike), Is.True);
            WarField unarmed = FieldWithAxes((1.0, 1.0, 0.0), 0.0, 0.5);
            NuclearStrike.Execute(unarmed, Move(WarMoveKind.NuclearTactical, "ardenia"), "bumira");
            Assert.That(unarmed.Damage.Read("bumira_b1_1", "radiasi"), Is.EqualTo(0.0));
            Assert.That(unarmed.Events.Any(item => item.Kind == WarEventKind.SecondStrike), Is.False);
        }

        [Test]
        public void NuclearWinterPenalizesGlobalAgricultureDecaysAndForksCleanly()
        {
            ModelSet models = CreateModels(ContentLoader.Load(DataDirectory.Find()));
            models.ById["bumira"].Ledger.Add("hulu_ledak", 10.0);
            models.War.Book.Open("bumira", "ardenia", 2000);
            WarStep war = models.War;
            war.Apply(Move(WarMoveKind.NuclearStrategic, "ardenia"), "bumira", Array.Empty<ScoreTerm>());
            double sootAfterBlast = war.WinterSoot;
            Assert.That(sootAfterBlast, Is.GreaterThan(0.0));
            Country neutral = models.ById["cyrenex"];
            double farmPenalty = neutral.Modifiers.Resolve("pertanian", 1.0);
            Assert.That(farmPenalty, Is.LessThan(1.0));
            var relations = models.Trade.Relations.ForkForForecast(ActiveCountries);
            WarStep forked = war.Fork(relations, models.Finance);
            war.CloseYear();
            Assert.That(war.WinterSoot, Is.LessThan(sootAfterBlast));
            Assert.That(forked.WinterSoot, Is.EqualTo(sootAfterBlast));
            Assert.That(neutral.Modifiers.Resolve("pertanian", 1.0), Is.GreaterThan(farmPenalty));
        }

        [Test]
        public void ThreatAndStrikePenalizeReputationAndGlobalRelations()
        {
            WarField field = FieldWithAxes((1.0, 1.0, 0.0), 0.0, 0.0);
            field.Countries["bumira"].Ledger.Add("reputasi", 60.0);
            double cyrenexBefore = field.Relations.Get("cyrenex", "bumira");
            NuclearStrike.Execute(field, Move(WarMoveKind.NuclearThreat, "ardenia"), "bumira");
            double repAfterThreat = field.Countries["bumira"].Ledger.Get("reputasi");
            double cyrenexAfterThreat = field.Relations.Get("cyrenex", "bumira");
            Assert.That(repAfterThreat, Is.LessThan(60.0));
            Assert.That(cyrenexAfterThreat, Is.LessThan(cyrenexBefore));
            Assert.That(field.Events.Any(item => item.Kind == WarEventKind.NuclearThreat), Is.True);
            NuclearStrike.Execute(field, Move(WarMoveKind.NuclearTactical, "ardenia"), "bumira");
            Assert.That(field.Countries["bumira"].Ledger.Get("reputasi"), Is.LessThan(repAfterThreat));
            Assert.That(field.Relations.Get("cyrenex", "bumira"), Is.LessThan(cyrenexAfterThreat));
        }

        [Test]
        public void WarCandidatesEmitsNuclearEscalationWhenAtWarWithTechAndStock()
        {
            WarField field = FieldWithAxes((1.0, 1.0, 0.0), 0.0, 0.0);
            var noTech = new WarContext(field.Rules, field.Map, field.Book, "bumira").WithNuclear(false, 5.0);
            var withTech = new WarContext(field.Rules, field.Map, field.Book, "bumira").WithNuclear(true, 5.0);
            var steps = new Dictionary<string, int>();
            Assert.That(WarCandidates.Build(noTech, steps, 1.0).Any(IsNuclear), Is.False);
            var kinds = WarCandidates.Build(withTech, steps, 1.0).Where(IsNuclear).Select(item => item.Edit.War!.Kind);
            Assert.That(kinds, Is.EquivalentTo(ExpectedMoves));
        }

        [Test]
        public void SimulationStartsWithZeroWarheadsAndGatesProductionUntilUnlocked()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var simulation = new Simulation(content, 7);
            simulation.Run(1);
            foreach (Country country in simulation.Countries)
            {
                Assert.That(country.Ledger.Get("hulu_ledak"), Is.EqualTo(0.0));
            }
        }

        private static bool IsNuclear(Candidate item)
        {
            return item.Edit.War?.Kind >= WarMoveKind.NuclearThreat;
        }

        private static WarMove Move(WarMoveKind kind, string targetId)
        {
            return new WarMove(kind, targetId, PeaceTerms.StatusQuo);
        }

        private static double DamageSum(WarField field, string provinceId)
        {
            return field.Damage.Read(provinceId, "produksi")
                + field.Damage.Read(provinceId, "infrastruktur")
                + field.Damage.Read(provinceId, "perumahan")
                + field.Damage.Read(provinceId, "radiasi");
        }

        private static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }

        private static WarField FieldWithAxes(Axes axes, double defense, double defenderWarheads)
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            var field = new WarField(content.World.Politics.War, models.War.Map, models.Trade.Relations, models.Finance)
            {
                Fallback = models.Finance,
                Countries = content.Countries.ToDictionary(country => country.CountryId),
                PopulationId = content.World.Population.PopulationStockId,
                Research = ResearchWithAxes(content, axes),
            };
            field.Book.Open("bumira", "ardenia", 2000);
            StockLedger attacker = field.Countries["bumira"].Ledger;
            StockLedger defender = field.Countries["ardenia"].Ledger;
            attacker.Add("hulu_ledak", 10.0);
            defender.Add("hulu_ledak", defenderWarheads);
            defender.Remove("pertahanan_udara", defender.Get("pertahanan_udara"));
            defender.Add("pertahanan_udara", defense);
            defender.Add(field.Rules.Stocks.AmmoId, 1000.0);
            defender.Add(field.Rules.Stocks.FuelId, 1000.0);
            return field;
        }

        private static ResearchStep ResearchWithAxes(ContentSet content, Axes axes)
        {
            var gains = new Dictionary<string, GainRange>
            {
                [ResearchKeys.PowerAxis] = new GainRange(axes.Item1, axes.Item1),
                [ResearchKeys.SpeedAxis] = new GainRange(axes.Item2, axes.Item2),
                [ResearchKeys.ReachAxis] = new GainRange(axes.Item3, axes.Item3),
            };
            var tier = new TierDefinition(1.0, "test", gains);
            var branch = new ResearchBranch("nuklir_hulu_ledak", new[] { tier }, new List<DirectionDefinition>());
            var links = new ResearchLinks("pendidikan", "uang", 2, Array.Empty<MilitaryEffect>());
            var catalog = new ResearchCatalog(content.Research!.Tuning, new[] { branch }, links);
            var step = new ResearchStep(catalog, content.Countries.Select(item => item.CountryId), 1);
            step.State("bumira").AddKnowledge("nuklir_hulu_ledak", 5.0);
            branch.Unlock(step.State("bumira"));
            return step;
        }
    }
}
