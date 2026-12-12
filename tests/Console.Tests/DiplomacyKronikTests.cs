using System.Collections.Generic;
using System.Linq;
using GS.Console;
using GS.Sim;
using NUnit.Framework;

namespace GS.Tests.Console
{
    [TestFixture]
    public sealed class DiplomacyKronikTests
    {
        [Test]
        public void RendersBilateralOrganizationAndEspionageRecordsOnceInSourceOrder()
        {
            var records = new List<DiplomacyRecord>
            {
                new DiplomacyRecord(2001, "ardenia", "bumira", "tawaran"),
                new DiplomacyRecord(2001, "ardenia", "bumira", "aliansi"),
                new DiplomacyRecord(2001, "bumira", "ardenia", "pakta_dagang"),
                new DiplomacyRecord(2002, "bumira", "ardenia", "putus_aliansi"),
                new DiplomacyRecord(2003, "ardenia", "bloc_1", "organisasi_dibentuk"),
                new DiplomacyRecord(2004, "bumira", "bloc_1", "organisasi_gabung"),
                new DiplomacyRecord(2005, "bumira", "bloc_1", "organisasi_keluar"),
                new DiplomacyRecord(2006, string.Empty, "blok_1", "organisasi_bubar"),
                new DiplomacyRecord(2007, "ardenia", "bumira", "spionase"),
            };

            List<string> lines = DiplomacyKronik.Lines(records).ToList();

            Assert.That(lines, Has.Count.EqualTo(records.Count));
            Assert.That(lines[0], Is.EqualTo("2001 diplomasi: ardenia menawarkan pakta dagang kepada bumira"));
            Assert.That(lines[1], Is.EqualTo("2001 diplomasi: ardenia dan bumira bersekutu"));
            Assert.That(lines[2], Does.Contain("menandatangani pakta dagang"));
            Assert.That(lines[3], Does.Contain("mengakhiri aliansi"));
            Assert.That(lines[4], Does.Contain("membentuk organisasi"));
            Assert.That(lines[5], Does.Contain("bergabung dengan organisasi"));
            Assert.That(lines[6], Does.Contain("keluar dari organisasi"));
            Assert.That(lines[7], Is.EqualTo("2006 diplomasi: organisasi blok_1 dibubarkan"));
            Assert.That(lines[8], Does.Contain("menjalankan spionase"));
        }
    }
}
