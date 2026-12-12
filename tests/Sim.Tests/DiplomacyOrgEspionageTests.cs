using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.Economy;
using GS.Sim;
using GS.Society;
using NUnit.Framework;

namespace GS.Tests.Sim
{
    [TestFixture]
    public sealed class DiplomacyOrgEspionageTests
    {
        [Test]
        public void EspionageStealsTechSabotagesAppliesPropagandaAndPenalizesDetection()
        {
            ModelSet models = SetupEspionageModels(out ContentSet content);
            Country attacker = models.ById["ardenia"];
            Country target = models.ById["cyrenex"];
            double baseTech = models.Research!.Knowledge("ardenia");
            double baseGoods = target.Ledger.Get("barang_industri");
            double baseRel = models.Trade.Relations.Get("cyrenex", "ardenia");

            Func<bool> stole = () => models.Research.Knowledge("ardenia") > baseTech;
            Func<bool> sabotaged = () => target.Ledger.Get("barang_industri") < baseGoods;
            Func<bool> swayed = () => Stability(target) < 0.5;
            Func<bool> caught = () => models.Trade.Relations.Get("cyrenex", "ardenia") < baseRel;
            int year = RunUntil(models, DiplomacyKeys.StealTech, 2002, stole);
            year = RunUntil(models, DiplomacyKeys.Sabotage, year, sabotaged);
            year = RunUntil(models, DiplomacyKeys.Propaganda, year, swayed);
            year = caught() ? year : RunUntil(models, DiplomacyKeys.StealTech, year, caught);

            Assert.That(models.Research.Knowledge("ardenia"), Is.GreaterThan(baseTech));
            Assert.That(target.Ledger.Get("barang_industri"), Is.LessThan(baseGoods));
            Assert.That(Stability(target), Is.LessThan(0.5));
            Assert.That(models.Trade.Relations.Get("cyrenex", "ardenia"), Is.LessThan(baseRel));
            Assert.That(attacker.Ledger.Get("reputasi"), Is.LessThan(10.0));
            int expireAt = year + content.Diplomacy.Espionage.PropagandaDurationYears;
            models.Diplomacy.CloseYear(expireAt, models, new Dictionary<string, PowerRanking>());
            Assert.That(Stability(target), Is.EqualTo(0.5).Within(1e-9));
        }

        [Test]
        public void FullSimulationWithDiplomacyIsDeterministicAcrossIdenticalSeeds()
        {
            List<YearSnapshotEventArgs> first = RunYears(5, 8);
            List<YearSnapshotEventArgs> second = RunYears(5, 8);

            Assert.That(first, Has.Count.EqualTo(second.Count));
            for (int index = 0; index < first.Count; index++)
            {
                for (int seat = 0; seat < first[index].Countries.Count; seat++)
                {
                    CountrySnapshot left = first[index].Countries[seat];
                    CountrySnapshot right = second[index].Countries[seat];
                    Assert.That(left.Stocks["uang"], Is.EqualTo(right.Stocks["uang"]).Within(1e-12));
                    Assert.That(left.Diplomacy.Allies, Is.EqualTo(right.Diplomacy.Allies));
                    Assert.That(left.Diplomacy.TradePartners, Is.EqualTo(right.Diplomacy.TradePartners));
                    Assert.That(left.Diplomacy.OrganizationNames, Is.EqualTo(right.Diplomacy.OrganizationNames));
                    Assert.That(left.Diplomacy.Events.Count, Is.EqualTo(right.Diplomacy.Events.Count));
                }
            }
        }

        private static ModelSet SetupEspionageModels(out ContentSet content)
        {
            content = ContentLoader.Load(DataDirectory.Find());
            ModelSet models = CreateModels(content);
            models.SeedDiplomacy(1);
            IEnumerable<string> ids = models.Countries.Select(item => item.CountryId);
            models.Research = new ResearchStep(content.Research!, ids, 42);
            models.ById["ardenia"].Ledger.Add("uang", 2000.0);
            models.ById["ardenia"].Ledger.Add("reputasi", 10.0);
            models.Research.State("cyrenex").AddKnowledge("kecerdasan_buatan", 200.0);
            return models;
        }

        private static double Stability(Country target)
        {
            return target.Modifiers.Resolve(SocietyKeys.Stability, 0.5);
        }

        private static int RunUntil(ModelSet models, string operationId, int startYear, Func<bool> check)
        {
            int year = startYear;
            for (int attempt = 0; attempt < 12; attempt++)
            {
                RunEspionage(models, operationId, year);
                year += 3;
                if (check())
                {
                    return year;
                }
            }

            return year;
        }

        private static void RunEspionage(ModelSet models, string operationId, int year)
        {
            models.Diplomacy.SetYear(year);
            var move = new DiplomacyMove(DiplomacyMoveKind.RunEspionage, "cyrenex", operationId);
            Assert.That(models.Diplomacy.ApplyLive(move, "ardenia", models), Is.True);
        }

        private static List<YearSnapshotEventArgs> RunYears(long seed, int years)
        {
            var snapshots = new List<YearSnapshotEventArgs>();
            var sim = new Simulation(ContentLoader.Load(DataDirectory.Find()), seed);
            sim.YearCompleted += (sender, args) => snapshots.Add(args);
            sim.Run(years);
            return snapshots;
        }

        private static ModelSet CreateModels(ContentSet content)
        {
            WorldRules world = content.World;
            var finance = new FinanceModel(world.Economy.Finance, content.Recipes, world.Population);
            var society = new SocietyModel(world.Politics.Society, world.Population.PopulationStockId);
            return new ModelSet(content, society, finance, new TierRunner(content));
        }
    }
}
