using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class MilitaryCharts
    {
        private const int Screen = 2;
        private const string Category = "militer";
        private static readonly string[] Supplies = { "peralatan", "amunisi", "bahan_bakar" };
        private static readonly string[] Arms =
        {
            "pasukan",
            "armada",
            "pesawat",
            "pertahanan_udara",
            "rudal",
            "drone",
        };

        public static IReadOnlyList<SectionEntry> All { get; } =
            new[]
            {
                ChartSections.Left(Screen, 0, Forces),
                ChartSections.Left(Screen, 1, Stores),
                ChartSections.Left(Screen, 2, Front),
                ChartSections.Left(Screen, 3, Peace),
            };

        private static void Forces(RectTransform column, SectionContext context)
        {
            StatBoxes.Add(
                column,
                new[]
                {
                    ChartData.Stat(context, "Pasukan", ChartKeys.Stock("pasukan"), ChartUnit.Amount),
                    ChartData.Stat(context, "Kelelahan", ChartKeys.Stock("kelelahan"), ChartUnit.Number),
                    ChartData.Stat(context, "Kekuatan", ChartKeys.Category(Category), ChartUnit.Score),
                }
            );
            var strength = ChartData.Series(context, ChartKeys.Category(Category), "Kekuatan militer");
            LineChart.Add(column, new ChartSpec("Kekuatan sejak 2000", ChartUnit.Score), new[] { strength });
            Neighbours(column, context);
        }

        private static void Neighbours(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Dibanding tetangga");
            var peers = ChartData.Peers(context, 4);
            var values = peers.Select(id => ChartData.Latest(context, id, ChartKeys.Category(Category))).ToList();
            for (int index = 0; index < peers.Count; index++)
            {
                var row = new BarValue(context.NameOf(peers[index]), values[index], (float)values[index]);
                row.Unit = ChartUnit.Score;
                BarRows.Share(column, row);
            }
        }

        private static void Stores(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Stok perang");
            var series = Supplies
                .Select(id => ChartData.Series(context, ChartKeys.Stock(id), ChartData.Name(id)))
                .ToList();
            StatBoxes.Add(
                column,
                Supplies
                    .Select(id => ChartData.Stat(context, ChartData.Name(id), ChartKeys.Stock(id), ChartUnit.Amount))
                    .ToList()
            );
            LineChart.Add(column, new ChartSpec("Stok sejak 2000", ChartUnit.Amount), series);
        }

        private static void Front(RectTransform column, SectionContext context)
        {
            var war = context.Snapshot?.War;
            if (war == null || !war.AtWar)
            {
                SectionKit.Heading(column, "Front");
                SectionKit.Note(column, "Tidak sedang berperang.");
            }
            else
            {
                FrontLines(column, context, war.OpponentId);
            }

            Arsenal(column, context);
        }

        private static void FrontLines(RectTransform column, SectionContext context, string enemy)
        {
            var strength = new[]
            {
                ChartData.Series(context, ChartKeys.Strength, "Kita"),
                new ChartSeries(context.NameOf(enemy), context.Sim.Chart(enemy, ChartKeys.Strength)),
            };
            var spec = new ChartSpec("Kekuatan di front", ChartUnit.Number) { IsWeekly = true };
            LineChart.Add(column, spec, strength);
            var supply = ChartData.Series(context, ChartKeys.Supply, "Suplai");
            var supplySpec = new ChartSpec("Suplai pasukan kita", ChartUnit.Percent) { IsWeekly = true };
            LineChart.Add(column, supplySpec, new[] { supply });
        }

        private static void Arsenal(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Kekuatan bersenjata");
            foreach (string id in Arms)
            {
                var series = ChartData.Series(context, ChartKeys.Stock(id), ChartData.Name(id));
                var peak = series.Points.Count > 0 ? series.Points.Max(point => point.Value) : 0.0;
                float fill = peak > 0.0 ? (float)(series.Last / peak) : 0f;
                var row = new BarValue(series.Label, series.Last, fill) { Unit = ChartUnit.Amount };
                row.Change = series.Change;
                BarRows.Share(column, row);
            }
        }

        private static void Peace(RectTransform column, SectionContext context)
        {
            var war = context.Snapshot?.War;
            SectionKit.Heading(column, "Wilayah dikuasai");
            if (war == null || !war.AtWar)
            {
                SectionKit.Note(column, "Tidak ada perang yang perlu diakhiri.");
                return;
            }

            InfoRows.Add(column, "Lawan", context.NameOf(war.OpponentId));
            InfoRows.Add(column, "Provinsi dikuasai", war.Held.ToString());
            var share = new BarValue("Bagian wilayah", war.Territory, (float)war.Territory)
            {
                Unit = ChartUnit.Percent,
            };
            BarRows.Share(column, share);
            FrontLines(column, context, war.OpponentId);
        }
    }
}
