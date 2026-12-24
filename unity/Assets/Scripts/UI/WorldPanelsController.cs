using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class WorldPanelsController
    {
        private const int SearchLimit = 10;
        private const int LogLimit = 24;

        private readonly GameSession _session;
        private readonly WorldMap25D _map;
        private readonly MapCamera25D _camera;
        private readonly Action<WorldCountryEntry> _onPickCountry;
        private readonly List<string> _entries = new List<string>();
        private readonly SheetWindow _search;
        private readonly SheetWindow _log;
        private InputField _input;
        private RectTransform _results;

        public WorldPanelsController(
            Transform canvasRoot,
            GameSession session,
            WorldMap25D map,
            MapCamera25D camera,
            Action<WorldCountryEntry> onPickCountry
        )
        {
            _session = session;
            _map = map;
            _camera = camera;
            _onPickCountry = onPickCountry;
            _search = new SheetWindow(canvasRoot, true);
            _log = new SheetWindow(canvasRoot, true);
            BuildSearch();
            _session.StateChanged += CaptureYear;
        }

        public bool IsOpen => _search.IsOpen || _log.IsOpen;

        public void OpenSearch()
        {
            _search.Open("cari", "Cari negara");
            RefreshResults(_input.text);
        }

        public void OpenLog()
        {
            _log.Open("daftar", "Log kejadian dunia");
            RefreshLog();
        }

        public void Hide()
        {
            _search.Hide();
            _log.Hide();
        }

        private void BuildSearch()
        {
            _input = SheetList.Search(_search, RefreshResults);
            _results = SectionKit.Block(_search.Body, "Results", 0f);
            UnityEngine.Object.Destroy(_results.GetComponent<LayoutElement>());
            HudUi.Column(_results.gameObject, UiMetrics.Units(4f), 0);
        }

        private void RefreshResults(string query)
        {
            HudUi.Clear(_results);
            if (_map.Table == null)
            {
                return;
            }

            string wanted = (query ?? string.Empty).Trim().ToUpperInvariant();
            var found = _map
                .Table.All.Where(entry =>
                    entry.name.ToUpperInvariant().Contains(wanted) || entry.id.ToUpperInvariant().Contains(wanted)
                )
                .Take(SearchLimit);
            foreach (WorldCountryEntry entry in found)
            {
                var spec = new ActionSpec("negara", entry.name, string.Empty) { Run = () => Pick(entry) };
                ActionRow.Add(_results, spec, "Pick_" + entry.id);
            }
        }

        private void Pick(WorldCountryEntry entry)
        {
            _search.Hide();
            _camera.FocusOn(entry.uvX, entry.uvY, 0.28f);
            _onPickCountry?.Invoke(entry);
        }

        private void CaptureYear()
        {
            YearSnapshotEventArgs year = _session.LatestYear;
            if (year == null)
            {
                return;
            }

            int wars = year.Countries.Count(country => country.War.AtWar);
            string entry =
                $"{year.Year}: {year.Countries.Count} negara, {wars} berperang, suhu +{year.Climate.TemperatureDelta:F2} °C";
            if (_entries.LastOrDefault() == entry)
            {
                return;
            }

            _entries.Add(entry);
            if (_entries.Count > LogLimit)
            {
                _entries.RemoveAt(0);
            }

            if (_log.IsOpen)
            {
                RefreshLog();
            }
        }

        private void RefreshLog()
        {
            _log.Clear();
            if (_entries.Count == 0)
            {
                SectionKit.Note(_log.Body, "Belum ada kejadian tercatat.");
            }

            for (int index = _entries.Count - 1; index >= 0; index--)
            {
                SheetList.Line(_log, _entries[index]);
            }
        }
    }
}
