using System;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class CauseBars
    {
        private const int Most = 4;
        private const string Money = "defisit";

        public static void Add(RectTransform column, SectionContext context, string topic, string title)
        {
            CauseReport report = context.Sim.Explain(context.Country, topic);
            var factors = report
                ?.Factors.Where(item => item.Label != topic + " akhir tahun lalu")
                .OrderByDescending(item => Math.Abs(item.Impact))
                .Take(Most)
                .ToList();
            if (factors == null || factors.Count == 0)
            {
                return;
            }

            SectionKit.Heading(column, title);
            double peak = Math.Max(factors.Max(item => Math.Abs(item.Impact)), 1e-9);
            foreach (CauseFactor factor in factors)
            {
                var row = new BarValue(ChartData.Name(factor.Label), factor.Impact, (float)(factor.Impact / peak));
                row.Unit = topic == Money ? ChartUnit.Amount : ChartUnit.Percent;
                BarRows.Diverge(column, row);
            }
        }
    }
}
