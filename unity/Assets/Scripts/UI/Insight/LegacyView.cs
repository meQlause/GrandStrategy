using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class LegacyView
    {
        private const int Most = 8;

        private static readonly Dictionary<string, string> Icons = new Dictionary<string, string>
        {
            { "ekonomi", "ekonomi" },
            { "militer", "militer" },
            { "teknologi", "riset" },
            { "pengaruh", "kepercayaan" },
            { "stabilitas", "stabilitas" },
            { "populasi", "kepuasan" },
        };

        public static void Build(RectTransform column, SectionContext context, int year)
        {
            List<LegacyScore> scores = context.Sim.LegacyScores.ToList();
            int place = scores.FindIndex(item => item.CountryId == context.Player);
            if (place < 0)
            {
                SectionKit.Note(column, "Skor warisan muncul setelah satu tahun berjalan.");
                return;
            }

            LegacyHero.Add(column, context, (scores[place], place + 1), year);
            Facts(column, scores[place]);
            if (context.Sim.DominanceEras.Count > 0)
            {
                EraBand.Add(column, context, year);
            }

            var pair = new ColumnPair(column);
            Fields(pair.Left, scores[place]);
            Eras(pair.Left, context);
            Ranking(pair.Right, context, scores, place);
        }

        private static void Facts(RectTransform column, LegacyScore own)
        {
            var facts = new FactBoxes(column, "Nilai rata-rata", "Nilai akhir", "Tahun di puncak", "Golongan");
            facts.Show(0, ChartFormat.Value(ChartUnit.Score, own.AverageScore), "sepanjang sejarah");
            facts.Show(1, ChartFormat.Value(ChartUnit.Score, own.Last.Score), "dari 100");
            facts.Show(2, own.PeakYears.ToString(), "tahun");
            facts.Show(3, InsightRules.NameOf(own.Last.Tier), "di tahun terakhir");
        }

        private static void Fields(RectTransform column, LegacyScore own)
        {
            SectionKit.Heading(column, "Nilai akhir tiap bidang");
            foreach (KeyValuePair<string, double> item in own.Last.Categories.OrderByDescending(item => item.Value))
            {
                string icon = Icons.TryGetValue(item.Key, out string known) ? known : "peringkat";
                var row = new MeterRow(column, icon, ChartData.Name(item.Key));
                string value = ChartFormat.Value(ChartUnit.Score, item.Value);
                row.Show(item.Value, (value, string.Empty), ChartColors.Pick(0));
            }
        }

        private static void Eras(RectTransform column, SectionContext context)
        {
            IReadOnlyList<TableLine> lines = EraBand.Lines(context);
            SectionKit.Heading(column, "Paling lama mendominasi");
            if (lines.Count == 0)
            {
                SectionKit.Note(column, "Belum ada negara yang unggul jauh selama 10 tahun.");
                return;
            }

            new InsightTable(column, "Negara", ("Berapa kali", 0.5f), ("Lamanya", 0.76f)).Show(lines);
        }

        private static void Ranking(RectTransform column, SectionContext context, List<LegacyScore> scores, int place)
        {
            SectionKit.Heading(column, "Urutan warisan dunia");
            var table = new InsightTable(column, "Negara", ("Rata-rata", 0.52f), ("Di puncak", 0.78f));
            IEnumerable<int> shown = Enumerable.Range(0, System.Math.Min(Most, scores.Count));
            table.Show(shown.Append(place).Distinct().Select(index => Line(context, scores[index], index)).ToList());
        }

        private static TableLine Line(SectionContext context, LegacyScore score, int index) =>
            new TableLine(
                $"{index + 1}. {context.NameOf(score.CountryId)}",
                new TableCell(ChartFormat.Value(ChartUnit.Score, score.AverageScore), score.AverageScore),
                new TableCell(score.PeakYears + " thn")
            )
            {
                Flag = context.Map.Colors.Of(score.CountryId),
                IsMine = score.CountryId == context.Player,
            };
    }
}
