using System;
using System.IO;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class DiplomacyLoaderTests
    {
        private const string ValidBilateral =
            "\"bilateral\":{\"maxAlliances\":2,\"maxTradePacts\":3,\"actionCooldownYears\":2,"
            + "\"offerExpiryYears\":2,\"allianceMinRelation\":0.1,\"tradePactMinRelation\":0.0,"
            + "\"proposeAllianceCost\":1,\"breakAllianceCost\":1,\"proposeTradePactCost\":1,"
            + "\"breakTradePactCost\":1,\"tradePactLinkDiscount\":0.2,\"tradePactTariffDiscount\":0.2,"
            + "\"tradePactMonthlyRelationDrift\":0.01}";

        private const string ValidBalancing =
            "\"balancing\":{\"superpowerMinScore\":0.7,\"challengerMinScore\":0.4,"
            + "\"gapThreshold\":0.2,\"rivalryPenalty\":0.03,\"threatWeight\":1,\"allianceBalanceWeight\":1}";

        private const string ValidOrganizations =
            "\"organizations\":{\"maxTotal\":4,\"maxPerCountry\":2,\"actionCooldownYears\":2,"
            + "\"types\":[{\"id\":\"blok_ekonomi\",\"minMembers\":2,\"maxMembers\":4,\"minRelation\":0.0,"
            + "\"createCost\":1,\"joinCost\":0.5,\"leaveCost\":0.5,\"sharedDefense\":false,"
            + "\"tradeLinkDiscount\":0.3,\"tradeTariffDiscount\":0.4,\"researchBonus\":0.0}],"
            + "\"proceduralNaming\":{\"prefixesByType\":{\"blok_ekonomi\":[\"Blok\"]},"
            + "\"descriptors\":[\"Utara\"],\"suffixes\":[\"Terpadu\"]},\"initial\":[]}";

        private const string ValidEspionage =
            "\"espionage\":{\"actionCooldownYears\":2,\"maxTargetsPerTurn\":2,"
            + "\"aiBranchId\":\"kecerdasan_buatan\",\"reputationStockId\":\"pangan\","
            + "\"techEdgeWeight\":0.15,\"defenseWeight\":0.15,\"detectDefenseWeight\":0.2,"
            + "\"detectAttackerWeight\":0.1,\"minSuccessChance\":0.05,\"maxSuccessChance\":0.9,"
            + "\"minDetectChance\":0.05,\"maxDetectChance\":0.95,"
            + "\"operations\":[{\"id\":\"curi_teknologi\",\"capitalCost\":1,\"moneyCost\":20,"
            + "\"baseSuccess\":0.45,\"baseDetect\":0.3,\"relationPenalty\":0.2,"
            + "\"reputationPenalty\":0.1,\"effectMagnitude\":0.25}]}";

        private const string ValidJson =
            "{" + ValidBilateral + "," + ValidBalancing + "," + ValidOrganizations + "," + ValidEspionage + "}";

        [Test]
        public void ShippedDiplomacyJsonLoadsBilateralBalancingOrganizationsAndEspionageRules()
        {
            ContentSet content = ContentLoader.Load(DataDirectory.Find());
            DiplomacyRules diplomacy = content.Diplomacy;
            ActorRules actors = content.World.Politics.Actors;

            Assert.That(diplomacy.IsActive, Is.True);
            Assert.That(diplomacy.Bilateral.MaxAlliances, Is.EqualTo(2));
            Assert.That(diplomacy.Bilateral.TradePactLinkDiscount, Is.EqualTo(0.4));
            Assert.That(diplomacy.Bilateral.AllyCombatContribution, Is.EqualTo(0.35));
            Assert.That(diplomacy.Bilateral.BetrayalRelationPenalty, Is.EqualTo(0.35));
            Assert.That(diplomacy.Balancing.IsActive, Is.True);
            Assert.That(diplomacy.Organizations.IsActive, Is.True);
            Assert.That(diplomacy.Organizations.Types, Has.Count.EqualTo(3));
            Assert.That(diplomacy.Organizations.Initial, Is.Empty);
            Assert.That(diplomacy.Organizations.TypeOf("aliansi_militer")!.SharedDefense, Is.True);
            Assert.That(diplomacy.Organizations.TypeOf("aliansi_militer")!.DefenseMultiplier, Is.EqualTo(1.15));
            Assert.That(diplomacy.Organizations.TypeOf("badan_riset")!.ResearchBonus, Is.EqualTo(0.12));
            Assert.That(diplomacy.Organizations.TypeOf("badan_riset")!.ResearchMultiplier, Is.EqualTo(1.12));
            Assert.That(diplomacy.Espionage.IsActive, Is.True);
            Assert.That(diplomacy.Espionage.AiBranchId, Is.EqualTo("kecerdasan_buatan"));
            Assert.That(diplomacy.Espionage.ReputationStockId, Is.EqualTo("reputasi"));
            Assert.That(diplomacy.Espionage.SabotageTargets, Is.Not.Empty);
            Assert.That(diplomacy.Espionage.Operations, Has.Count.EqualTo(3));
            Assert.That(actors.Scoring.Objectives[ActorKeys.AllianceSecurity], Is.EqualTo(0.8));
        }

        [Test]
        public void MissingOptionalDiplomacyJsonFallsBackToNone()
        {
            ContentSet content = ContentLoader.Load(new ContentFixture().Write());
            Assert.That(content.Diplomacy.IsActive, Is.False);
            Assert.That(content.Diplomacy, Is.SameAs(DiplomacyRules.None));
        }

        [TestCase("{" + ValidBalancing + "," + ValidOrganizations + "," + ValidEspionage + "}", "bilateral")]
        [TestCase("{" + ValidBilateral + "," + ValidOrganizations + "," + ValidEspionage + "}", "balancing")]
        [TestCase("{" + ValidBilateral + "," + ValidBalancing + "," + ValidEspionage + "}", "organizations")]
        [TestCase("{" + ValidBilateral + "," + ValidBalancing + "," + ValidOrganizations + "}", "espionage")]
        public void MissingSectionInDiplomacyJsonIsRejected(string json, string expected)
        {
            string directory = new ContentFixture().With("diplomacy.json", json).Write();
            var error = Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
            Assert.That(error!.Message, Does.Contain(expected));
        }

        [TestCase("\"allianceMinRelation\":0.1", "\"allianceMinRelation\":1.5", "allianceMinRelation")]
        [TestCase("\"proposeAllianceCost\":1", "\"proposeAllianceCost\":-1", "proposeAllianceCost")]
        [TestCase("\"gapThreshold\":0.2", "\"gapThreshold\":1.5", "gapThreshold")]
        [TestCase("\"minMembers\":2", "\"minMembers\":1", "minMembers")]
        [TestCase("\"maxSuccessChance\":0.9", "\"maxSuccessChance\":0.01", "maxSuccessChance")]
        [TestCase("\"reputationStockId\":\"pangan\"", "\"reputationStockId\":\"hilang\"", "hilang")]
        [TestCase("\"descriptors\":[\"Utara\"]", "\"descriptors\":[]", "descriptors")]
        public void InvalidDiplomacyValuesAreRejected(string old, string replacement, string expected)
        {
            string text = ValidJson.Replace(old, replacement, StringComparison.Ordinal);
            string directory = new ContentFixture().With("diplomacy.json", text).Write();
            var error = Assert.Throws<InvalidDataException>(() => ContentLoader.Load(directory));
            Assert.That(error!.Message, Does.Contain(expected));
        }

        [Test]
        public void InitialOrganizationMembersAreValidatedAndLoaded()
        {
            string initial =
                "\"initial\":[{\"id\":\"org-1\",\"name\":\"Blok Satu\","
                + "\"typeId\":\"blok_ekonomi\",\"foundedYear\":2000,\"members\":[\"one\",\"two\"]}]";
            string text = ValidJson.Replace("\"initial\":[]", initial, StringComparison.Ordinal);
            string directory = new ContentFixture().With("diplomacy.json", text).Write();
            ContentSet content = ContentLoader.Load(directory);

            Assert.That(content.Diplomacy.Organizations.Initial, Has.Count.EqualTo(1));
            Assert.That(content.Diplomacy.Organizations.Initial[0].Members, Has.Count.EqualTo(2));
        }
    }
}
