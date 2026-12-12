using System.Collections.Generic;
using GS.Core;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Society
{
    [TestFixture]
    public sealed class StabilityTraceTests
    {
        private static readonly Dictionary<string, double> Power = new Dictionary<string, double>
        {
            { "workers", 0.5 },
            { "elite", 0.5 },
        };

        [Test]
        public void NoPreviousYearGivesNoTrace()
        {
            var empty = new Dictionary<string, double>();
            var none = new Dictionary<string, Aspiration>();
            var trace = new StabilityTrace(TestRules.Rules());
            Assert.That(trace.Compute(Power, Appraise(1.0, 0.6), new Appraisal(empty, none)), Is.Empty);
        }

        [Test]
        public void LargestChangeComesFirstAndSizeIsLimited()
        {
            var trace = new StabilityTrace(TestRules.Rules());
            List<Contribution> result = trace.Compute(Power, Appraise(0.4, 0.6), Appraise(1.0, 0.6));
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].GroupId, Is.EqualTo("elite"));
            Assert.That(result[0].NeedId, Is.EqualTo("food"));
            Assert.That(result[0].Delta, Is.LessThan(0.0));
        }

        [Test]
        public void RisingExpectationIsReportedAsANegativeContribution()
        {
            var trace = new StabilityTrace(TestRules.Rules());
            List<Contribution> result = trace.Compute(Power, Appraise(1.0, 0.9), Appraise(1.0, 0.6));
            Assert.That(result[0].NeedId, Is.EqualTo(SocietyKeys.Expectation));
            Assert.That(result[0].Delta, Is.LessThan(0.0));
        }

        private static Appraisal Appraise(double food, double expectation)
        {
            var levels = new Dictionary<string, double> { { "food", food }, { SocietyKeys.Jobs, 1.0 } };
            var expectations = new Dictionary<string, Aspiration>
            {
                { "workers", new Aspiration(expectation, 1.0) },
                { "elite", new Aspiration(0.6, 1.0) },
            };
            return new Appraisal(levels, expectations);
        }
    }
}
