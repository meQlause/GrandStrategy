using System.Collections.Generic;
using GS.Core;
using NUnit.Framework;

namespace GS.Tests.Actors
{
    [TestFixture]
    public sealed class LeaderBiasTests
    {
        [Test]
        public void ALeaderWithoutBiasedTraitsHasNoBias()
        {
            Assert.That(ActorFixture.NewLeader(0.2, ActorFixture.Trait("plain", 1.0)).Bias, Is.Empty);
        }

        [Test]
        public void BiasesOfTheSameTermMultiplyAcrossTraits()
        {
            var first = new LeaderTrait("a", new List<Modifier>(), 1.0, Bias("edu", 2.0));
            var second = new LeaderTrait("b", new List<Modifier>(), 1.0, Bias("edu", 1.5));
            var other = new LeaderTrait("c", new List<Modifier>(), 1.0, Bias("stabilitas", 0.5));
            var bias = ActorFixture.NewLeader(0.2, first, second, other).Bias;
            Assert.That(bias["edu"], Is.EqualTo(3.0).Within(1e-9));
            Assert.That(bias["stabilitas"], Is.EqualTo(0.5).Within(1e-9));
        }

        private static Dictionary<string, double> Bias(string term, double factor)
        {
            return new Dictionary<string, double> { { term, factor } };
        }
    }
}
