using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class StartRelationTests
    {
        private RelationBook _book = null!;

        [OneTimeSetUp]
        public void LoadWorld2000()
        {
            string dir = Path.GetFullPath(Path.Combine(DataDirectory.Find(), "..", "world2000"));
            ContentSet content = ContentLoader.Load(dir);
            var ids = content.Countries.Select(country => country.CountryId).ToList();
            _book = new RelationBook(content.World.Economy.Trade.Relations, ids);
        }

        [TestCase("idn", "mys")]
        [TestCase("usa", "gbr")]
        [TestCase("fra", "deu")]
        [TestCase("usa", "jpn")]
        public void CloseAlliesAndNeighboursStartFriendly(string first, string second)
        {
            Assert.That(_book.Rules.BandOf(_book.Get(first, second)), Is.EqualTo("bersahabat"));
            Assert.That(_book.Get(second, first), Is.EqualTo(_book.Get(first, second)));
        }

        [TestCase("ind", "pak")]
        [TestCase("isr", "syr")]
        [TestCase("prk", "kor")]
        [TestCase("usa", "cub")]
        [TestCase("chn", "twn")]
        [TestCase("arm", "aze")]
        public void KnownHostilitiesStartNegative(string first, string second)
        {
            Assert.That(_book.Get(first, second), Is.LessThan(-0.15));
        }

        [Test]
        public void CountryWithoutVoteDataStartsNeutralTowardsUnlinkedPartner()
        {
            Assert.That(_book.Get("che", "fra"), Is.EqualTo(0.0));
        }

        [Test]
        public void StartValuesStayInsideTheRelationRange()
        {
            var values = _book.Ids.SelectMany(first => _book.Ids.Select(second => _book.Get(first, second)));
            Assert.That(values.All(value => value >= -1.0 && value <= 1.0), Is.True);
        }
    }
}
