using System.IO;
using GS.Actors;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class World2000DebtTests
    {
        private const double LargeCountryOutput = 10000.0;

        [TestCase("world2000")]
        [TestCase("world2000_subset")]
        public void GovernmentsGainFromPayingDebtBack(string scenario)
        {
            ActorRules rules = ContentLoader.Load(Folder(scenario)).World.Politics.Actors;
            Assert.That(rules.Scoring.Objectives[ActorKeys.DebtToOutput], Is.LessThan(0.0));
        }

        [TestCase("world2000")]
        [TestCase("world2000_subset")]
        public void SmallCountriesFeelTheirOwnDebt(string scenario)
        {
            ActorRules rules = ContentLoader.Load(Folder(scenario)).World.Politics.Actors;
            Assert.That(rules.Scoring.Forecast.DebtOutputReference, Is.LessThan(LargeCountryOutput));
        }

        private static string Folder(string scenario) =>
            Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", scenario));
    }
}
