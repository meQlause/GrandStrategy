using System;
using System.Collections.Generic;
using GS.Core;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Society
{
    [TestFixture]
    public sealed class GovernanceDriftTests
    {
        [Test]
        public void AuthoritarianBureaucracyAndUnrestRaiseCorruptionAndLeakage()
        {
            SocietyModel model = Model(0.8);
            Country country = Country();
            var context = new SocietyContext
            {
                CivilLiberty = 0.0,
                Bureaucracy = 1.0,
                Automation = 0.0,
                IsReformist = false,
                MilitaryPowerShare = 0.2,
            };
            double start = model.Read("one").Corruption;
            for (int year = 0; year < 4; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 0.0 } });
                model.Step(country, context);
            }

            SocietyReading reading = model.Read("one");
            Assert.That(reading.Corruption, Is.GreaterThan(start));
            Assert.That(country.Modifiers.Resolve(FinanceKeys.Leakage, 0.0), Is.GreaterThan(0.0));
        }

        [Test]
        public void DemocraticStableReformistReducesCorruptionAndLeakage()
        {
            SocietyModel model = Model(0.9);
            Country country = Country();
            var corrupting = new SocietyContext
            {
                CivilLiberty = 0.0,
                Bureaucracy = 1.0,
                IsReformist = false,
            };
            for (int year = 0; year < 5; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 0.0 } });
                model.Step(country, corrupting);
            }

            double peak = model.Read("one").Corruption;
            double peakLeakage = country.Modifiers.Resolve(FinanceKeys.Leakage, 0.0);
            var reforming = new SocietyContext
            {
                CivilLiberty = 1.0,
                Bureaucracy = 0.2,
                IsReformist = true,
            };
            for (int year = 0; year < 12; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 1.0 } });
                model.Step(country, reforming);
            }

            Assert.That(model.Read("one").Corruption, Is.LessThan(peak));
            Assert.That(country.Modifiers.Resolve(FinanceKeys.Leakage, 0.0), Is.LessThan(peakLeakage));
        }

        [Test]
        public void MixedPressureReachesEquilibriumWithoutClipping()
        {
            SocietyModel model = Model(0.6);
            Country country = Country();
            var context = new SocietyContext
            {
                CivilLiberty = 0.0,
                Bureaucracy = 1.0,
                Automation = 0.0,
                IsReformist = false,
                MilitaryPowerShare = 0.0,
            };
            double previous = 0.0;
            double latest = 0.0;
            for (int year = 0; year < 200; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 1.0 } });
                model.Step(country, context);
                previous = latest;
                latest = model.Read("one").Corruption;
            }

            Assert.That(latest, Is.LessThan(0.99));
            Assert.That(Math.Abs(latest - previous), Is.LessThan(0.01));
        }

        [Test]
        public void CivilLibertyAndAutomationShiftDirectionAndPowerWeights()
        {
            SocietyModel model = Model(0.5);
            Country country = Country();
            double startElite = model.Read("one").Power["elite"];
            var tighten = new SocietyContext
            {
                CivilLiberty = 0.0,
                Automation = 0.9,
                MilitaryPowerShare = 0.5,
            };
            StepYears(model, country, tighten, 5);
            SocietyReading afterTighten = model.Read("one");
            Assert.That(afterTighten.Direction, Is.GreaterThan(0.5));
            Assert.That(afterTighten.Power["elite"], Is.GreaterThan(startElite));
            var open = new SocietyContext
            {
                CivilLiberty = 1.0,
                Automation = 0.0,
                MilitaryPowerShare = 0.0,
            };
            StepYears(model, country, open, 15);
            SocietyReading afterOpen = model.Read("one");
            Assert.That(afterOpen.Direction, Is.LessThan(afterTighten.Direction));
            Assert.That(afterOpen.Power["workers"], Is.GreaterThan(afterTighten.Power["workers"]));
        }

        [Test]
        public void ForkIsolatesDriftedDirectionAndCorruption()
        {
            SocietyModel model = Model(0.5);
            SocietyModel fork = model.Fork("one");
            Country country = Country();
            var context = new SocietyContext
            {
                CivilLiberty = 0.0,
                Bureaucracy = 1.0,
                Automation = 0.8,
            };
            double origDir = model.Read("one").Direction;
            double origCorrupt = model.Read("one").Corruption;
            for (int year = 0; year < 3; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 0.0 } });
                fork.Step(country, context);
            }

            Assert.That(fork.Read("one").Direction, Is.Not.EqualTo(origDir));
            Assert.That(fork.Read("one").Corruption, Is.GreaterThan(origCorrupt));
            Assert.That(model.Read("one").Direction, Is.EqualTo(origDir));
            Assert.That(model.Read("one").Corruption, Is.EqualTo(origCorrupt));
        }

        private static void StepYears(SocietyModel model, Country country, SocietyContext input, int years)
        {
            for (int year = 0; year < years; year++)
            {
                country.Coverage.Record(new Dictionary<string, double> { { "food", 1.0 } });
                model.Step(country, input);
            }
        }

        private static Country Country()
        {
            var ledger = new StockLedger();
            ledger.Add("pop", 1000.0);
            return new Country("one", ledger, new Dictionary<string, double>(), new List<Province>());
        }

        private static SocietyModel Model(double direction)
        {
            var corruption = new CorruptionRules(0.05, 0.04, 0.8, 0.25).WithFactors(0.5, 0.03, 0.2);
            var drift = new DirectionDriftRules(0.08, 0.05, 0.45, 0.03);
            SocietyRules rules = TestRules.Rules().WithGovernance(corruption, drift);
            var profiles = new Dictionary<string, SocialProfile> { { "one", TestRules.Profile(direction) } };
            return new SocietyModel(new SocietySetup(rules, profiles), "pop");
        }
    }
}
