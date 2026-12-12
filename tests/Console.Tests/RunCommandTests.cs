using System.Globalization;
using System.IO;
using System.Linq;
using GS.Console;
using NUnit.Framework;

namespace GS.Tests.Console
{
    [TestFixture]
    public sealed class RunCommandTests
    {
        private const string FiscalTail =
            ",interest_paid,deficit,debt,debt_to_output,lender_trust,interest_rate,debt_crisis";

        [Test]
        public void SameSeedWritesIdenticalCsv()
        {
            Assert.That(Csv(1, "first"), Is.EqualTo(Csv(1, "second")));
        }

        [Test]
        public void DifferentSeedWritesDifferentCsv()
        {
            Assert.That(Csv(1, "alpha"), Is.Not.EqualTo(Csv(2, "alpha")));
        }

        [Test]
        public void CsvHasHeaderAndRowPerCountryPerYear()
        {
            string[] lines = Csv(3, "shape").TrimEnd().Split((char)10);
            Assert.That(lines[0], Does.StartWith("year,country,pangan"));
            Assert.That(lines[0], Does.Contain(",unemployment,pangan_per_capita,energi_per_capita,"));
            Assert.That(lines, Has.Length.EqualTo(1 + (31 * 3)));
        }

        [Test]
        public void CsvEndsWithSocietyColumnsAndKeepsEarlierOnesFirst()
        {
            string header = Csv(3, "society").Split((char)10)[0];
            Assert.That(header, Does.Contain(",sat_pekerja,sat_kelas_menengah,"));
            Assert.That(header, Does.Contain(",stabilitas,"));
            Assert.That(header, Does.Contain(",arah_negara,ekstrem,ekstrem_tahun,emigrants,coverage_pangan,"));
        }

        [Test]
        public void CsvEndsWithFiscalColumnsAfterTheCoverageColumns()
        {
            string header = Csv(3, "fiscal").Split((char)10)[0];
            Assert.That(header, Does.Contain(",coverage_barang_industri,output,revenue,spend_kesejahteraan,"));
            Assert.That(header, Does.Contain(FiscalTail));
        }

        [Test]
        public void CsvReportsCostOfLivingLivingStandardAndUnpaid()
        {
            string header = Csv(3, "household").Split((char)10)[0];
            Assert.That(header, Does.Contain(",debt_crisis,biaya_hidup,standar_hidup,unpaid,dana_negara"));
        }

        [Test]
        public void CsvEndsWithTheActorColumnsAfterTheFiscalOnes()
        {
            string header = Csv(3, "actors").Split((char)10)[0];
            Assert.That(header, Does.Contain(",dana_negara,dihapus,political_capital,leader,leader_traits,agenda,"));
            Assert.That(header, Does.Contain(",tax_income,tax_consumption,budget_kesejahteraan,"));
            Assert.That(header, Does.Contain(",military_mobilization,military_quality,"));
        }

        [Test]
        public void CsvAppendsDiplomacyCountsInStableOrder()
        {
            const string tail =
                ",alliances,trade_pacts,organizations,pending_offers,keragaman_identitas,rasio_lansia,inflasi,korupsi,"
                + "cadangan_sumber_daya,kualitas_sipil,penularan_krisis,brain_drain_peneliti";
            string[] lines = Csv(4, "diplomacy").TrimEnd().Split((char)10);
            Assert.That(lines[0].TrimEnd(), Does.EndWith(tail));
            foreach (string line in lines.Skip(1))
            {
                string[] cells = line.Split(',');
                Assert.That(cells.Length, Is.EqualTo(lines[0].Split(',').Length));
                Assert.That(cells.Skip(cells.Length - 12).Take(4).All(cell => int.TryParse(cell, out _)), Is.True);
                CultureInfo culture = CultureInfo.InvariantCulture;
                var tailCells = cells.Skip(cells.Length - 8);
                bool valid = tailCells.All(cell => double.TryParse(cell, NumberStyles.Float, culture, out _));
                Assert.That(valid, Is.True);
            }
        }

        [Test]
        public void KronikAnnouncesLeadersAndPolicyChangesWithTheirReason()
        {
            Csv(1, "notes");
            string[] lines = File.ReadAllLines(Path.Combine(Path.GetTempPath(), "gs-notes-1", "kronik.txt"));
            Assert.That(lines, Has.Some.Matches(@"^\d{4} \w+: pemimpin baru \(.+\), agenda: .+"));
            Assert.That(lines, Has.Some.Matches(@"^\d{4} \w+: (paket )?.+ → .+: .+ [+-]\d\.\d{3}"));
            const string agenda = @"^\d{4} \w+: agenda '.+' (tercapai \(modal politik \+\d\.\d\)|gagal)$";
            Assert.That(lines, Has.Some.Matches(agenda));
        }

        [Test]
        public void KronikFileIsWrittenAndRepeatable()
        {
            Csv(1, "kronik");
            string path = Path.Combine(Path.GetTempPath(), "gs-kronik-1", "kronik.txt");
            Assert.That(File.Exists(path), Is.True);
            string first = File.ReadAllText(path);
            Csv(1, "kronik");
            Assert.That(File.ReadAllText(path), Is.EqualTo(first));
        }

        [Test]
        public void UnknownArgumentFailsWithMessage()
        {
            using var output = new StringWriter();
            string[] args = { "--bogus", "1" };
            Assert.That(RunCommand.Execute(args, output), Is.EqualTo(1));
            Assert.That(output.ToString(), Does.Contain("--bogus"));
        }

        [Test]
        public void CsvEndsWithRankingColumnsAndSummaryIncludesLegacyAndDominance()
        {
            string directory = Path.Combine(Path.GetTempPath(), "gs-ranking-1");
            string[] args = { "--seed", "1", "--years", "20", "--out", directory };
            using var output = new StringWriter();
            Assert.That(RunCommand.Execute(args, output), Is.EqualTo(0));
            string header = File.ReadAllLines(Path.Combine(directory, "yearly.csv"))[0];
            Assert.That(header, Does.Contain(",climate_carbon_tax,"));
            Assert.That(header, Does.Contain(",peringkat,skor_kekuatan,status_kekuatan"));
            Assert.That(header, Does.Contain(",suhu_global,co2_global,muka_laut,"));
            Assert.That(header, Does.Contain(",ai_level,tingkat_otomasi,ai_program,social_ubi,alliances"));
            string summary = output.ToString();
            Assert.That(summary, Does.Contain("peringkat kekuatan akhir:"));
            Assert.That(summary, Does.Contain("skor warisan:"));
            Assert.That(summary, Does.Contain("era dominasi:"));
            Assert.That(summary, Does.Contain("iklim global akhir:"));
            Assert.That(summary, Does.Contain("diplomasi akhir:"));
            Assert.That(summary, Does.Contain("    aliansi:"));
            Assert.That(summary, Does.Contain("    pakta dagang:"));
            Assert.That(summary, Does.Contain("    organisasi:"));
        }

        private static string Csv(int seed, string label)
        {
            string text = seed.ToString(CultureInfo.InvariantCulture);
            string directory = Path.Combine(Path.GetTempPath(), "gs-" + label + "-" + text);
            string[] args = { "--seed", text, "--years", "30", "--out", directory };
            using var output = new StringWriter();
            Assert.That(RunCommand.Execute(args, output), Is.EqualTo(0));
            return File.ReadAllText(Path.Combine(directory, "yearly.csv"));
        }
    }
}
