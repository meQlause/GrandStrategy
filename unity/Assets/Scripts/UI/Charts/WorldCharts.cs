using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class WorldCharts
    {
        private const int Screen = 4;
        private const int Rows = 7;

        public static IReadOnlyList<SectionEntry> All { get; } =
            new[]
            {
                ChartSections.Left(Screen, 0, Diplomacy),
                new SectionEntry(new SectionSlot(Screen, 1, ColumnSide.Left, 1), Membership),
                ChartSections.Left(Screen, 2, Intelligence),
                ChartSections.Left(Screen, 3, Climate),
                ChartSections.Right(Screen, 3, Effects),
                ChartSections.Left(Screen, 4, Ranking),
                ChartSections.Right(Screen, 4, Scores),
            };

        private static void Diplomacy(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Hubungan dan kekuatan");
            Targets(column, context, new[] { Relation(context), Military(context), Trend() });
            Trade(column, context, "Dagang dengan semua negara");
        }

        private static void Membership(RectTransform column, SectionContext context) =>
            Trade(column, context, "Ekspor dan impor");

        private static void Trade(RectTransform column, SectionContext context, string title)
        {
            var trade = new[]
            {
                ChartData.Series(context, ChartKeys.Exports, "Ekspor"),
                ChartData.Series(context, ChartKeys.Imports, "Impor"),
            };
            LineChart.Add(column, new ChartSpec(title, ChartUnit.Amount), trade);
        }

        private static void Intelligence(RectTransform column, SectionContext context)
        {
            Odds(column, context, "Peluang terhadap " + context.NameOf(context.Target), odds => odds.SuccessChance);
            Odds(column, context, "Risiko ketahuan", odds => odds.DetectChance);
            SectionKit.Heading(column, "Pilih sasaran");
            Targets(column, context, new[] { Technology(context), Relation(context), Trend() });
        }

        private static void Odds(
            RectTransform column,
            SectionContext context,
            string title,
            Func<GS.Core.EspionageOutcome, double> pick
        )
        {
            SectionKit.Heading(column, title);
            foreach (var operation in context.Sim.EspionageOperations)
            {
                var odds = context.Sim.EspionageOdds(context.Player, context.Target, operation.OperationId);
                double value = odds == null ? 0.0 : pick(odds);
                var row = new BarValue(ChartData.Name(operation.OperationId), value, (float)value);
                row.Unit = ChartUnit.Percent;
                BarRows.Share(column, row);
            }
        }

        private static void Targets(RectTransform column, SectionContext context, NationColumn[] columns)
        {
            var near = context.Sim.NeighborsOf(context.Player).ToList();
            var strong = context
                .Sim.LatestRankings.Where(item => item.Key != context.Player)
                .OrderBy(item => item.Value.Rank)
                .Select(item => item.Key);
            var rows = near.Concat(strong).Distinct().Take(Rows).ToList();
            NationTable table = NationTable.Create(context, columns, rows);
            table.Chosen = context.Target;
            table.Picked = context.Pick;
            table.Build(column);
        }

        private static NationColumn Relation(SectionContext context) =>
            new NationColumn(
                "Hubungan",
                NationCell.Relation,
                id => context.Sim.Relations.Read(context.Player, id).Value
            );

        private static NationColumn Military(SectionContext context) =>
            new NationColumn("Militer", NationCell.Bar, id => Score(context, id, "militer")) { Unit = ChartUnit.Score };

        private static NationColumn Technology(SectionContext context) =>
            new NationColumn("Teknologi", NationCell.Bar, id => Score(context, id, "teknologi"))
            {
                Unit = ChartUnit.Score,
            };

        private static NationColumn Trend() => new NationColumn("Tren output", NationCell.Trend, id => 0.0);

        private static double Score(SectionContext context, string id, string category) =>
            ChartData.Latest(context, id, ChartKeys.Category(category));

        private static void Climate(RectTransform column, SectionContext context)
        {
            var heat = ChartData.World(context, ChartKeys.Temperature, "Suhu");
            LineChart.Add(column, new ChartSpec("Kenaikan suhu dunia (°C)", ChartUnit.Number), new[] { heat });
            var carbon = ChartData.World(context, ChartKeys.Co2, "CO₂");
            LineChart.Add(column, new ChartSpec("CO₂ di udara", ChartUnit.Number), new[] { carbon });
        }

        private static void Effects(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Dampak ke kita");
            var climate = context.Sim.Climate;
            InfoRows.Add(
                column,
                "Kenaikan suhu",
                ChartFormat.Value(ChartUnit.Number, climate.TemperatureDelta) + " °C"
            );
            InfoRows.Add(column, "Muka laut", ChartFormat.Value(ChartUnit.Number, climate.SeaLevelMeters) + " m");
            double ours = context.Sim.EmissionsOf(context.Player);
            InfoRows.Add(column, "Emisi kita", ChartFormat.Value(ChartUnit.Number, ours));
        }

        private static void Ranking(RectTransform column, SectionContext context)
        {
            var spec = new ChartSpec("Peringkat kekuatan dunia", ChartUnit.Rank) { Height = 150f };
            LineChart.Add(column, spec, ChartData.Compare(context, ChartKeys.Rank).Take(3).ToList());
            Targets(column, context, new[] { Military(context), Technology(context), Trend() });
        }

        private static void Scores(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Skor kita per bidang");
            foreach (
                var item in context.Sim.LatestRankings.TryGetValue(context.Country, out var ranking)
                    ? ranking.Categories.ToList()
                    : new List<KeyValuePair<string, double>>()
            )
            {
                var series = ChartData.Series(context, ChartKeys.Category(item.Key), ChartData.Name(item.Key));
                var row = new BarValue(series.Label, item.Value, (float)item.Value) { Unit = ChartUnit.Score };
                row.Change = series.Change;
                BarRows.Share(column, row);
            }
        }
    }
}
