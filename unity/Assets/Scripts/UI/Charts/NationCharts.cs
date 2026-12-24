using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class NationCharts
    {
        private const int Screen = 0;

        public static IReadOnlyList<SectionEntry> All { get; } =
            new[]
            {
                ChartSections.Left(Screen, 0, Groups),
                ChartSections.Right(Screen, 0, Stability),
                ChartSections.Right(Screen, 0, People),
                ChartSections.Left(Screen, 1, Welfare),
                ChartSections.Left(Screen, 2, Governance),
                ChartSections.Left(Screen, 3, Direction),
                ChartSections.Right(Screen, 3, NationLeader.Build),
            };

        private static void Groups(RectTransform column, SectionContext context)
        {
            var groups = context.Snapshot?.Society.Satisfaction.Keys.ToList() ?? new List<string>();
            var series = groups
                .Select(id => ChartData.Series(context, ChartKeys.Satisfaction(id), ChartData.Name(id)))
                .ToList();
            LineChart.Add(column, new ChartSpec("Kepuasan tiap kelompok", ChartUnit.Percent), series);
            SectionKit.Heading(column, "Kelompok sekarang");
            foreach (ChartSeries item in series)
            {
                var row = new BarValue(item.Label, item.Last, (float)item.Last) { Unit = ChartUnit.Percent };
                row.Change = item.Change;
                BarRows.Share(column, row);
            }

            Population(column, context);
        }

        private static void Population(RectTransform column, SectionContext context)
        {
            var series = ChartData.Series(context, ChartKeys.Stock("pekerja"), "Penduduk");
            LineChart.Add(column, new ChartSpec("Penduduk", ChartUnit.Amount), new[] { series });
        }

        private static void Stability(RectTransform column, SectionContext context)
        {
            var series = ChartData.Series(context, ChartKeys.Stability, "Stabilitas");
            LineChart.Add(column, new ChartSpec("Stabilitas", ChartUnit.Percent), new[] { series });
            CauseBars.Add(column, context, "stabilitas", "Penyebab stabilitas");
        }

        private static void People(RectTransform column, SectionContext context)
        {
            double young = ChartData.Latest(context, context.Country, ChartKeys.Young);
            double old = ChartData.Latest(context, context.Country, ChartKeys.Elderly);
            double working = System.Math.Max(0.0, 1.0 - young - old);
            SectionKit.Heading(column, "Struktur umur");
            StackedBar.Add(
                column,
                new[]
                {
                    new BarValue("Anak", young, (float)young),
                    new BarValue("Usia kerja", working, (float)working),
                    new BarValue("Lansia", old, (float)old),
                }
            );
            ProvinceBars.Add(column, context);
        }

        private static void Welfare(RectTransform column, SectionContext context)
        {
            StatBoxes.Add(
                column,
                new[]
                {
                    ChartData.Stat(context, "Standar hidup", ChartKeys.Living, ChartUnit.Percent),
                    Inverse(ChartData.Stat(context, "Pengangguran", ChartKeys.Unemployment, ChartUnit.Percent)),
                    Inverse(ChartData.Stat(context, "Lansia", ChartKeys.Elderly, ChartUnit.Percent)),
                }
            );
            var living = ChartData.Series(context, ChartKeys.Living, "Standar hidup");
            LineChart.Add(column, new ChartSpec("Standar hidup", ChartUnit.Percent), new[] { living });
            Population(column, context);
        }

        private static BarValue Inverse(BarValue value)
        {
            value.IsInverse = true;
            return value;
        }

        private static void Governance(RectTransform column, SectionContext context)
        {
            var emissions = new BarValue("Emisi", context.Sim.EmissionsOf(context.Country), 0f);
            StatBoxes.Add(
                column,
                new[]
                {
                    Inverse(ChartData.Stat(context, "Korupsi", ChartKeys.Corruption, ChartUnit.Percent)),
                    ChartData.Stat(context, "Modal politik", ChartKeys.Capital, ChartUnit.Number),
                    emissions,
                }
            );
            Stability(column, context);
            Lenders(column, context);
        }

        private static void Lenders(RectTransform column, SectionContext context)
        {
            var spec = new ChartSpec("Kepercayaan pemberi pinjaman", ChartUnit.Percent)
            {
                Marker = context.Sim.CrisisTrust,
                MarkerText = "Krisis di bawah " + ChartFormat.Value(ChartUnit.Percent, context.Sim.CrisisTrust),
            };
            LineChart.Add(column, spec, new[] { ChartData.Series(context, ChartKeys.Trust, "Kepercayaan") });
        }

        private static void Direction(RectTransform column, SectionContext context)
        {
            var direction = ChartData.Series(context, ChartKeys.Direction, "Arah negara");
            double now = context.Snapshot?.Society.Direction ?? direction.Last;
            SectionKit.Heading(column, "Demokratis – Otoriter");
            DirectionGauge.Add(column, now);
            Lenders(column, context);
            var steady = ChartData.Series(context, ChartKeys.Stability, "Stabilitas");
            LineChart.Add(column, new ChartSpec("Stabilitas", ChartUnit.Percent), new[] { steady });
        }
    }
}
