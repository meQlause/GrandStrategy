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
            string value = HudNumbers.Value(def.format, _readings.Value(def));
            _window.Open("kenapa", string.Format(HudStyle.Current.texts.why, def.label.ToLowerInvariant(), value));
            _window.Clear();
            Chart(def);
            Causes(def);
            Outlook(def);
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
            LineChart.Add(_window.Body, new ChartSpec(def.label + " sejak 2000", chart.Unit), series);
        }

        private void Causes(HudIndicatorDef def)
        {
            if (!string.IsNullOrEmpty(def.topic))
            {
                CauseBars.Add(_window.Body, _context, def.topic, "Penyebab, 12 bulan terakhir");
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
