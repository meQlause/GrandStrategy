using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class LineChart
    {
        private const float HeadHeight = 28f;
        private const float LegendHeight = 20f;
        private const float AxisWidth = 40f;
        private const float EndWidth = 34f;
        private const float MoneyEndWidth = 52f;

        private readonly ChartSpec _spec;
        private readonly IReadOnlyList<ChartSeries> _series;
        private readonly ChartScale _scale;
        private readonly IReadOnlyList<ChartSeries> _drawn;
        private RectTransform _well;
        private bool _isTable;

        private LineChart(ChartSpec spec, IReadOnlyList<ChartSeries> series)
        {
            _spec = spec;
            _series = series.Take(ChartColors.Count).ToList();
            _drawn = spec.IsStacked ? ChartStack.Sum(_series) : _series;
            _scale = ChartScale.Fit(_drawn, spec.IsStacked ? 0.0 : spec.Marker);
        }

        public static void Add(RectTransform column, ChartSpec spec, IReadOnlyList<ChartSeries> series) =>
            new LineChart(spec, series).Build(column);

        private void Build(RectTransform column)
        {
            float legend = _series.Count > 1 ? LegendHeight : 0f;
            float total = HeadHeight + _spec.Height + legend + 6f;
            RectTransform block = SectionKit.Block(column, "Chart", total);
            BuildHead(block);
            var top = new Vector4(0f, 1f, 1f, 1f);
            var box = new Vector4(0f, -HeadHeight - _spec.Height, 0f, -HeadHeight);
            _well = SectionKit.Well(block, top, box);
            BuildPlot();
            if (legend > 0f)
            {
                var strip = new Vector4(0f, 6f, 0f, 6f + LegendHeight);
                ChartLegend.Build(SectionKit.Area(block, "Legend", new Vector4(0f, 0f, 1f, 0f), strip), _series);
            }
        }

        private void BuildHead(RectTransform block)
        {
            var top = new Vector4(0f, 1f, 1f, 1f);
            var box = new Vector4(0f, -HeadHeight, -50f, 0f);
            Text title = SectionKit.Write(SectionKit.Area(block, "Title", top, box), _spec.Title, 14.5f);
            title.font = UiFactory.FontOf(UiFontRole.Heading);
            title.color = UiPalette.BronzeLight;
            Button table = UiFactory.ActionButton(block, "Table", "Tabel", Toggle, null, null, UiMetrics.Font(12f));
            var corner = new Vector4(1f, 1f, 1f, 1f);
            UiPlace.Set(table.GetComponent<RectTransform>(), corner, new Vector4(-44f, -HeadHeight + 3f, 0f, -1f));
        }

        private void Toggle()
        {
            _isTable = !_isTable;
            HudUi.Clear(_well);
            if (_isTable)
            {
                ChartTableView.Build(_well, _spec, _series);
            }
            else
            {
                BuildPlot();
            }
        }

        private void BuildPlot()
        {
            if (_series.All(item => item.Points.Count == 0))
            {
                Text empty = SectionKit.Write(_well, "Belum ada catatan.", 12f, TextAnchor.MiddleCenter);
                empty.color = UiPalette.Muted;
                return;
            }

            var full = new Vector4(0f, 0f, 1f, 1f);
            var inner = new Vector4(AxisWidth, 18f, -(ChartFormat.IsMoney(_spec.Unit) ? MoneyEndWidth : EndWidth), -8f);
            RectTransform plot = SectionKit.Area(_well, "Plot", full, inner);
            ChartLabels.Grid(plot, _scale, _spec);
            var lines = new GameObject("Lines", typeof(RectTransform), typeof(LineGraphic));
            lines.transform.SetParent(plot, false);
            UiFactory.Stretch(lines.GetComponent<RectTransform>());
            var graphic = lines.GetComponent<LineGraphic>();
            graphic.IsStacked = _spec.IsStacked;
            graphic.Show(_drawn, _scale, _spec.Unit == ChartUnit.Rank);
            if (!_spec.IsStacked)
            {
                ChartLabels.Ends(plot, _scale, _spec, _series);
            }

            ChartLabels.Times(plot, _scale, _spec);
        }
    }
}
