using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class ProgramLeversTests
    {
        private const string Home = "idn";

        private const string Fuel = "subsidy:energi";

        private const string Control = "price:control";

        [Test]
        public void WhileNobodyMovesALeverNoProgramTouchesTheCountry()
        {
            FinanceReading fin = After(1, new Dictionary<string, int>());
            Assert.That(fin.Programs, Is.EqualTo(0.0));
            Assert.That(fin.PriceSupport, Is.EqualTo(0.0));
            Assert.That(fin.Dividend, Is.EqualTo(0.0));
        }

        [Test]
        public void CuttingTheFuelSubsidySavesMoneyAndLowersLiving()
        {
            FinanceReading kept = After(2, new Dictionary<string, int>());
            FinanceReading cut = After(2, Change(Fuel, 0));
            Assert.That(cut.Deficit, Is.LessThan(kept.Deficit));
            Assert.That(cut.LivingStandard, Is.LessThan(kept.LivingStandard));
        }

        [TestCase("sector:industri")]
        [TestCase("stimulus:proyek")]
        [TestCase("stimulus:pajak")]
        [TestCase("subsidy:pangan")]
        public void EverySpendingLeverAddsToTheDeficit(string target)
        {
            FinanceReading kept = After(1, new Dictionary<string, int>());
            FinanceReading spent = After(1, Change(target, 2));
            Assert.That(spent.Deficit, Is.GreaterThan(kept.Deficit));
            Assert.That(spent.Programs + spent.PriceSupport, Is.GreaterThan(0.0));
        }

        [Test]
        public void StateOwnershipPaysTheBudgetAndCostsOutput()
        {
            FinanceReading kept = After(4, new Dictionary<string, int>());
            FinanceReading owned = After(4, Change("ownership:state", 2));
            Assert.That(owned.Dividend, Is.GreaterThan(0.0));
            Assert.That(owned.ConstantOutput, Is.LessThan(kept.ConstantOutput));
        }

        [Test]
        public void PriceControlStaysClosedUntilAnEmergency()
        {
            Simulation sim = Start(Load());
            sim.Run(1);
            Assert.That(sim.Player.IsLeverOpen(Home, Fuel), Is.True);
            Assert.That(sim.Player.IsLeverOpen(Home, Control), Is.False);
            Assert.That(sim.Player.ApplyPolicy(Home, Change(Control, 1)), Is.False);
            Assert.That(sim.Player.IsLeverOpen("chn", Control), Is.True);
        }

        [Test]
        public void ASavedGameReplaysTheNewLevers()
        {
            var original = new Simulation(Load(), 1);
            original.SetPlayerCountry(Home);
            original.Run(1);
            Assert.That(original.Player.ApplyPolicy(Home, Change(Fuel, 1)), Is.True);
            string path = Path.Combine(Path.GetTempPath(), "gs-program-save-test.json");
            SaveService.SaveToFile(original, path);
            FinanceReading expected = Final(original, 1);
            FinanceReading actual = Final(SaveService.LoadFromFile(Load(), path), 1);
            File.Delete(path);
            Assert.That(actual.Output, Is.EqualTo(expected.Output));
            Assert.That(actual.PriceSupport, Is.EqualTo(expected.PriceSupport));
        }

        private static Dictionary<string, int> Change(string target, int step) =>
            new Dictionary<string, int> { { target, step } };

        private static ContentSet Load() =>
            ContentLoader.Load(Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", "world2000_subset")));

        private static Simulation Start(ContentSet content) => new Simulation(content, 1, _ => new SilentSource());

        private static FinanceReading After(int years, Dictionary<string, int> changes)
        {
            ContentSet content = Load();
            var policies = (IDictionary<string, FiscalPolicy>)content.World.Economy.Finance.Policies;
            policies[Home] = policies[Home].With(changes);
            return Final(Start(content), years);
        }

        private static FinanceReading Final(Simulation sim, int years)
        {
            CountrySnapshot? last = null;
            sim.YearCompleted += (_, args) => last = args.Countries.Single(item => item.CountryId == Home);
            sim.Run(years);
            return last!.Finance;
        }
    }
}
