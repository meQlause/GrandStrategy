using System;
using System.Collections.Generic;
using System.Linq;
using GS.Economy;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class EconomyCharts
    {
        private const int Screen = 1;

        public static IReadOnlyList<SectionEntry> All { get; } =
            new[]
            {
                ChartSections.Left(Screen, 0, Budget),
                ChartSections.Left(Screen, 1, Debt),
                ChartSections.Left(Screen, 2, Trade),
                new SectionEntry(new SectionSlot(Screen, 2, ColumnSide.Right, 1), Prices),
            };

        private static void Budget(RectTransform column, SectionContext context)
        {
            FinanceReading now = context.Sim.FinanceNow(context.Country);
            var revenue = Live(context, ("Pendapatan", ChartKeys.Revenue), now.Revenue);
            var spending = Live(context, ("Belanja", ChartKeys.Spending), now.Revenue + now.Deficit);
            spending.IsInverse = true;
            double last = ChartData.Latest(context, context.Country, ChartKeys.Deficit);
            var balance = new BarValue("Saldo", -now.Deficit, 0f)
            {
                Unit = ChartUnit.Amount,
                Change = last - now.Deficit,
            };
            StatBoxes.Add(column, new[] { revenue, spending, balance });
            var spec = new ChartSpec("Output dibanding tetangga", ChartUnit.Amount);
            LineChart.Add(column, spec, ChartData.Compare(context, ChartKeys.Output));
            var areas = context.Snapshot?.Finance.Spending.Keys.ToList() ?? new List<string>();
            var series = areas
                .Select(id => ChartData.Series(context, ChartKeys.Spend(id), ChartData.Name(id)))
                .OrderByDescending(item => item.Last)
                .ToList();
            var shares = new ChartSpec("Belanja negara", ChartUnit.Amount) { IsStacked = true };
            LineChart.Add(column, shares, series);
        }

        private static BarValue Live(SectionContext context, (string Name, string Metric) spec, double value)
        {
            double last = ChartData.Latest(context, context.Country, spec.Metric);
            return new BarValue(spec.Name, value, 0f) { Unit = ChartUnit.Amount, Change = value - last };
        }

        private static void Debt(RectTransform column, SectionContext context)
        {
            double safe = context.Sim.SafeDebtRatio;
            var ratio = new ChartSpec("Utang dibanding output", ChartUnit.Percent)
            {
                Marker = safe,
                MarkerText = "Batas waspada " + ChartFormat.Value(ChartUnit.Percent, safe),
            };
            var debt = ChartData.Series(context, ChartKeys.DebtRatio, "Utang");
            LineChart.Add(column, ratio, new[] { debt });
            double crisis = context.Sim.CrisisTrust;
            var trust = new ChartSpec("Kepercayaan pemberi pinjaman", ChartUnit.Percent)
            {
                Marker = crisis,
                MarkerText = "Krisis di bawah " + ChartFormat.Value(ChartUnit.Percent, crisis),
            };
            LineChart.Add(column, trust, new[] { ChartData.Series(context, ChartKeys.Trust, "Kepercayaan") });
            CauseBars.Add(column, context, "kepercayaan", "Penyebab kepercayaan");
        }

        private static void Trade(RectTransform column, SectionContext context)
        {
            var flows = new[]
            {
                ChartData.Series(context, ChartKeys.Exports, "Ekspor"),
                ChartData.Series(context, ChartKeys.Imports, "Impor"),
            };
            LineChart.Add(column, new ChartSpec("Ekspor dan impor", ChartUnit.Amount), flows);
            Balance(column, context);
            Partners(column, context);
        }

        private static void Balance(RectTransform column, SectionContext context)
        {
            var goods = ChartData.Prefixed(context, ChartKeys.Net(string.Empty));
            if (goods.Count == 0)
            {
                return;
            }

            SectionKit.Heading(column, "Ekspor dikurangi impor");
            var values = goods.Select(id => ChartData.Latest(context, context.Country, ChartKeys.Net(id))).ToList();
            double peak = Math.Max(values.Max(Math.Abs), 1e-9);
            for (int index = 0; index < goods.Count; index++)
            {
                var row = new BarValue(ChartData.Name(goods[index]), values[index], (float)(values[index] / peak));
                row.Unit = ChartUnit.Amount;
                BarRows.Diverge(column, row);
            }
        }

        private static void Partners(RectTransform column, SectionContext context)
        {
            var partners = context.Sim.PartnersOf(context.Country, 3);
            if (partners.Count == 0)
            {
                return;
            }

            SectionKit.Heading(column, "Mitra dagang terbesar");
            foreach ((string country, double share) in partners)
            {
                var row = new BarValue(context.NameOf(country), share, (float)share) { Unit = ChartUnit.Percent };
                BarRows.Share(column, row);
            }
        }

        private static void Prices(RectTransform column, SectionContext context)
        {
            var goods = ChartData
                .Prefixed(context, ChartKeys.Price(string.Empty))
                .Select(id => ChartData.Series(context, ChartKeys.Price(id), ChartData.Name(id)))
                .Where(series => series.Points.Count > 1)
                .ToList();
            if (goods.Count == 0)
            {
                return;
            }

            SectionKit.Heading(column, "Harga dunia, 12 bulan");
            var moves = goods.Select(item => item.Change / Math.Max(item.Last - item.Change, 1e-9)).ToList();
            double peak = Math.Max(moves.Max(Math.Abs), 1e-9);
            for (int index = 0; index < goods.Count; index++)
            {
                var row = new BarValue(goods[index].Label, moves[index], (float)(moves[index] / peak));
                row.Unit = ChartUnit.Percent;
                row.IsInverse = true;
                BarRows.Diverge(column, row);
            }
        }
    }
}
