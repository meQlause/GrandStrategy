using System.Collections.Generic;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class ReservesView : IInsightView
    {
        private readonly Dictionary<string, MeterRow> _rows = new Dictionary<string, MeterRow>();
        private readonly RectTransform _column;

        public ReservesView(RectTransform column, SectionContext context)
        {
            _column = column;
            SectionKit.Heading(column, "Kekayaan alam tersisa");
        }

        public void Show(NationCard card)
        {
            foreach (KeyValuePair<string, double> item in card.Reserves)
            {
                if (!_rows.TryGetValue(item.Key, out MeterRow row))
                {
                    row = new MeterRow(_column, InsightRules.IconOf(item.Key), InsightRules.ReserveName(item.Key));
                    row.Mark(card.LowReserve);
                    _rows[item.Key] = row;
                }

                bool isLow = item.Value < card.LowReserve;
                string value = ChartFormat.Value(ChartUnit.Percent, item.Value);
                Color tone = isLow ? UiPalette.Bad : ChartColors.Pick(0);
                row.Show(item.Value, (value, isLow ? "Menipis" : "Cukup"), tone);
            }
        }
    }
}
