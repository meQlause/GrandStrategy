using System;
using System.Collections.Generic;
using System.Linq;
using GS.Console;
using NUnit.Framework;

namespace GS.Tests.Console
{
    [TestFixture]
    public sealed class ChronicleTests
    {
        [Test]
        public void OldDecadesBecomeOneChapterButWarLinesStayWhole()
        {
            var chronicle = new Chronicle(2);
            chronicle.Add(2001, string.Empty, new List<string> { "perang pecah" });
            chronicle.Add(2002, "ardenia", new List<string> { "a", "b" });
            chronicle.Add(2003, "bumira", new List<string> { "c" });
            chronicle.Add(2025, "ardenia", new List<string> { "d" });
            List<string> lines = chronicle.Lines.ToList();
            Assert.That(lines, Does.Contain("perang pecah"));
            Assert.That(lines.Any(IsFirstChapter), Is.True);
            Assert.That(lines, Does.Not.Contain("a"));
            Assert.That(lines, Does.Contain("d"));
        }

        [Test]
        public void RecentDecadesKeepEveryLine()
        {
            var chronicle = new Chronicle(3);
            chronicle.Add(2001, "ardenia", new List<string> { "a" });
            chronicle.Add(2012, "ardenia", new List<string> { "b" });
            Assert.That(chronicle.Lines.ToList(), Is.EqualTo(new List<string> { "a", "b" }));
        }

        private static bool IsFirstChapter(string line)
        {
            return line.StartsWith("bab 2000-2009: 3 peristiwa (ardenia 2, bumira 1)", StringComparison.Ordinal);
        }
    }
}
