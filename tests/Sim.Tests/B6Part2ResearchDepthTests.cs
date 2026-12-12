using System.Linq;
using GS.Data;
using GS.Research;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class B6Part2ResearchDepthTests
    {
        private static readonly string[] Pair = { "ardenia", "bumira" };

        [Test]
        public void BrainDrainShiftsResearchersTowardHighStabilityOpenCountries()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            Assert.That(content.Research!.Tuning.BrainDrain.IsActive, Is.True);
            var sim = new Simulation(content, 1, _ => new SilentSource());
            CountrySnapshot? bumira = null;
            CountrySnapshot? cyrenex = null;
            sim.YearCompleted += (_, args) =>
            {
                bumira = args.Countries.Single(item => item.CountryId == "bumira");
                cyrenex = args.Countries.Single(item => item.CountryId == "cyrenex");
            };
            sim.Run(3);
            Assert.That(cyrenex!.ResearcherBrainDrain, Is.GreaterThan(0.0));
            Assert.That(bumira!.ResearcherBrainDrain, Is.LessThan(0.0));
            Assert.That(sim.ChooseResearchDirection("cyrenex", "rudal", 1, "cepat"), Is.True);
        }

        [Test]
        public void ResearchTraditionBoostsRepeatedVariantDirection()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ResearchCatalog catalog = content.Research!;
            ResearchBranch branch = catalog.Branch("rudal")!;
            Assert.That(branch.Variants.IsActive, Is.True);
            ResearchState repeated = ResearchState.ForCountry(1, "ardenia");
            double knowledge = branch.Tiers[1].Threshold + 1.0;
            repeated.AddKnowledge("rudal", knowledge);
            branch.Unlock(repeated);
            repeated.Choose("rudal", 1, "berat");
            repeated.Choose("rudal", 2, "berat");
            ResearchState plain = repeated.Clone();
            double withTradition = branch.Attribute("daya", repeated);
            double withoutTradition = branch.WithVariants(VariantRules.None).ReadAttribute("daya", plain);
            Assert.That(withTradition, Is.GreaterThan(withoutTradition));
        }

        [Test]
        public void StolenResearchInheritsDirectionWithDegradation()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            ResearchCatalog catalog = content.Research!;
            var step = new ResearchStep(catalog, Pair, 7);
            ResearchBranch branch = catalog.Branch("rudal")!;
            double threshold = branch.Tiers[0].Threshold + 5.0;
            step.State("ardenia").AddKnowledge("rudal", threshold);
            branch.Unlock(step.State("ardenia"));
            Assert.That(step.ChooseDirection("ardenia", "rudal", 1, "berat"), Is.True);
            step.StealKnowledge("bumira", "ardenia", 1.0);
            Assert.That(step.State("bumira").Choices("rudal")[1], Is.EqualTo("berat"));
            ResearchState fresh = ResearchState.ForCountry(7, "bumira");
            fresh.AddKnowledge("rudal", threshold);
            branch.Unlock(fresh);
            double stolen = step.State("bumira").Realised("rudal", 1, "daya");
            double native = fresh.Realised("rudal", 1, "daya");
            Assert.That(stolen, Is.LessThan(native));
        }
    }
}
