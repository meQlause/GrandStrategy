using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class B7UiFoundationTests
    {
        [Test]
        public void SaveAndLoadReproducesExactDeterministicStateWithPlayerCommands()
        {
            ContentSet firstContent = ContentLoader.Load(DataDirectory.Find());
            var original = new Simulation(firstContent, 7);
            original.SetPlayerCountry("ardenia");
            original.Player.SetAutomation("ardenia", AdvisorDomain.Economy, false);
            original.Run(3);
            var changes = new Dictionary<string, int> { [FiscalPolicy.IncomeTax] = 2 };
            Assert.That(original.Player.ApplyPolicy("ardenia", changes), Is.True);
            original.ChooseResearchDirection("ardenia", "rudal", 1, "berat");
            string path = Path.Combine(Path.GetTempPath(), "gs-b7-save-test.json");
            SaveService.SaveToFile(original, path);
            original.Run(4);
            CountrySnapshot expected = CaptureFinal(original);

            ContentSet secondContent = ContentLoader.Load(DataDirectory.Find());
            Simulation loaded = SaveService.LoadFromFile(secondContent, path);
            Assert.That(loaded.PlayerCountryId, Is.EqualTo("ardenia"));
            Assert.That(loaded.Player.IsAutomated("ardenia", AdvisorDomain.Economy), Is.False);
            loaded.Run(4);
            CountrySnapshot actual = CaptureFinal(loaded);
            File.Delete(path);
            Assert.That(actual.Finance.Output, Is.EqualTo(expected.Finance.Output).Within(1e-9));
            Assert.That(actual.Society.Stability, Is.EqualTo(expected.Society.Stability).Within(1e-9));
            Assert.That(actual.Finance.Debt, Is.EqualTo(expected.Finance.Debt).Within(1e-9));
            Assert.That(actual.ResourceReserve, Is.EqualTo(expected.ResourceReserve).Within(1e-9));
        }

        [Test]
        public void CausalExplainerReturnsFactorsForKeySimulationTopics()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var sim = new Simulation(content, 1, _ => new SilentSource());
            sim.Run(3);
            string[] topics =
            {
                "stabilitas",
                "kepercayaan",
                "defisit",
                "kualitas_sipil",
                "cadangan",
                "iklim",
                "hubungan:cyrenex",
            };
            foreach (string topic in topics)
            {
                CauseReport report = sim.Explain("ardenia", topic);
                Assert.That(report.Topic, Is.EqualTo(topic));
                Assert.That(report.Factors, Is.Not.Empty, "Missing factors for " + topic);
            }
        }

        [Test]
        public void PolicyPreviewApplyAndDomainAutomationControlPlayerLevers()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            var sim = new Simulation(content, 3);
            sim.SetPlayerCountry("ardenia");
            sim.Player.SetAutomation("ardenia", AdvisorDomain.Economy, false);
            sim.Player.SetAutomation("ardenia", AdvisorDomain.Trade, false);
            sim.Player.SetAutomation("ardenia", AdvisorDomain.Research, false);
            var changes = new Dictionary<string, int>
            {
                [FiscalPolicy.IncomeTax] = 2,
                [FinanceKeys.QualityStandard] = 2,
            };
            PolicyPreview preview = sim.Player.PreviewPolicy("ardenia", changes);
            Assert.That(preview.ChangedCount, Is.EqualTo(2));
            Assert.That(preview.TotalCost, Is.GreaterThan(0.0));
            Assert.That(preview.CanAfford, Is.True);
            Assert.That(sim.Player.ApplyPolicy("ardenia", changes), Is.True);
            AdvisorSuggestion? suggestion = sim.Player.Advise("cyrenex", AdvisorDomain.Economy);
            Assert.That(suggestion == null || suggestion.HorizonYears >= 4, Is.True);
        }

        private static CountrySnapshot CaptureFinal(Simulation sim)
        {
            CountrySnapshot? last = null;
            sim.YearCompleted += (_, args) => last = args.Countries.Single(item => item.CountryId == "ardenia");
            sim.Run(1);
            return last!;
        }
    }
}
