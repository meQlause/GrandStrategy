using System;
using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class KenapaWindow
    {
        private readonly SectionContext _context;
        private readonly HudReadings _readings;
        private readonly SheetWindow _window;

        public KenapaWindow(Transform parent, SectionContext context, HudReadings readings)
        {
            _context = context;
            _readings = readings;
            _window = new SheetWindow(parent, true);
        }

        public Action<int, int> OpenLevers { get; set; }

        public Action Closed
        {
            set => _window.Closed = value;
        }

        public bool IsOpen => _window.IsOpen;

        public HudIndicatorDef Current { get; private set; }

        public void Show(HudIndicatorDef def)
        {
            Current = def;
            bool isGrowth = def.id == GrowthRow.Topic;
            Open(def, isGrowth);
            Chart(def);
            Causes(def);
            if (!isGrowth)
            {
                Outlook(def);
            }

            Button levers = UiFactory.ActionButton(
                _window.Body,
                "OpenLevers",
                "Buka tuas terkait",
                Leave,
                null,
                null,
                UiMetrics.Font(14.5f)
            );
            HudUi.Size(levers.gameObject, -1f, UiMetrics.Units(44f));
        }

        public void Hide() => _window.Hide();

        private void Open(HudIndicatorDef def, bool isGrowth)
        {
            bool isPending = isGrowth && !GrowthRow.IsKnown(_context);
            string value = isGrowth ? GrowthRow.Rate(_context) : Long(def, _readings.Value(def));
            string subject = def.label.ToLowerInvariant();
            string title = isPending ? $"Kenapa {subject}?" : string.Format(HudStyle.Current.texts.why, subject, value);
            _window.Open("kenapa", title);
            _window.Clear();
            if (isPending)
            {
                SectionKit.Note(_window.Body, "Laju dihitung setelah tahun pertama selesai.");
            }
        }

        private void Leave()
        {
            (int screen, int tab) = KenapaContent.LeverPlace(Current.id);
            Hide();
            OpenLevers?.Invoke(screen, tab);
        }

        private void Chart(HudIndicatorDef def)
        {
            var chart = KenapaContent.Chart(_context, def.id);
            var series = chart.Lines.Select(line => ChartData.Series(_context, line.Metric, line.Label)).ToList();
            string subject = def.id == GrowthRow.Topic ? "Output" : def.label;
            LineChart.Add(_window.Body, new ChartSpec(subject + " sejak 2000", chart.Unit), series);
        }

        private static string Long(HudIndicatorDef def, double value) =>
            def.format == "dollar" ? MoneyText.Long(value) : HudNumbers.Value(def.format, value);

        private void Causes(HudIndicatorDef def)
        {
            if (!string.IsNullOrEmpty(def.topic))
            {
                string title = def.id == GrowthRow.Topic ? "Penyusun laju tahun ini" : "Penyebab, 12 bulan terakhir";
                CauseBars.Add(_window.Body, _context, def.topic, title);
            }
        }

        private void Outlook(HudIndicatorDef def)
        {
            HudTrend trend = _readings.Trend(def);
            SectionKit.Heading(_window.Body, "Kalau tidak diubah");
            double size = Math.Abs(trend.Delta);
            string message =
                size < HudStyle.Current.format.zeroEpsilon
                    ? "Diperkirakan tetap."
                    : $"Masih akan {(trend.Delta > 0.0 ? "naik" : "turun")} sekitar "
                        + HudNumbers.Delta(def.format, size).TrimStart('+')
                        + " dalam setahun.";
            SectionKit.Note(_window.Body, message);
        }
    }
}
