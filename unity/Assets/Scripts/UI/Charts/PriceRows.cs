using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class PriceRows
    {
        public static void Add(RectTransform column, SectionContext context, IReadOnlyList<string> goods)
        {
            double scale = 100.0;
            var series = goods
                .Select(id => (Id: id, Series: ChartData.Series(context, ChartKeys.Price(id), ChartData.Name(id))))
                .Select(item => (item.Series, Scale: scale / context.Sim.BasePrice(item.Id)))
                .ToList();
            double peak = Math.Max(series.Max(item => item.Series.Last * item.Scale), 1e-9);
            foreach (var item in series)
            {
                BarRows.Share(column, Row(item.Series, item.Scale, peak));
            }
        }

        private static BarValue Row(ChartSeries series, double scale, double peak)
        {
            double index = series.Last * scale;
            var row = new BarValue(series.Label, index, (float)(index / peak)) { Unit = ChartUnit.Number };
            row.Change = series.Change * scale;
            row.IsInverse = true;
            return row;
        }
    }
}
