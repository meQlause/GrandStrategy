using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GS.Console
{
    internal sealed class Chronicle
    {
        private const int DecadeYears = 10;
        private const string ChapterOwner = "bab";
        private readonly int _fullDecades;
        private readonly SortedDictionary<int, List<(string Owner, string Text)>> _decades =
            new SortedDictionary<int, List<(string Owner, string Text)>>();

        public Chronicle(int fullDecades)
        {
            _fullDecades = fullDecades;
        }

        public IEnumerable<string> Lines => _decades.Values.SelectMany(entries => entries.Select(item => item.Text));

        public void Add(int year, string owner, IEnumerable<string> texts)
        {
            int decade = year / DecadeYears;
            if (!_decades.TryGetValue(decade, out List<(string Owner, string Text)>? entries))
            {
                entries = new List<(string Owner, string Text)>();
                _decades[decade] = entries;
            }

            entries.AddRange(texts.Select(text => (owner, text)));
            foreach (int old in _decades.Keys.Where(key => key <= decade - _fullDecades).ToList())
            {
                _decades[old] = Summarise(old, _decades[old]);
            }
        }

        private static List<(string Owner, string Text)> Summarise(int decade, List<(string Owner, string Text)> all)
        {
            if (all.Count > 0 && all[0].Owner == ChapterOwner)
            {
                return all;
            }

            var events = all.Where(item => item.Owner.Length > 0).GroupBy(item => item.Owner).OrderBy(g => g.Key);
            string counts = string.Join(", ", events.Select(group => group.Key + " " + group.Count()));
            int span = decade * DecadeYears;
            string head =
                "bab "
                + span.ToString(CultureInfo.InvariantCulture)
                + "-"
                + (span + DecadeYears - 1).ToString(CultureInfo.InvariantCulture)
                + ": "
                + all.Count(item => item.Owner.Length > 0).ToString(CultureInfo.InvariantCulture)
                + " peristiwa ("
                + counts
                + ")";
            var chapter = new List<(string Owner, string Text)> { (ChapterOwner, head) };
            chapter.AddRange(all.Where(item => item.Owner.Length == 0));
            return chapter;
        }
    }
}
