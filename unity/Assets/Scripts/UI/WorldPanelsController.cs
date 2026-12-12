using System;
using System.Collections.Generic;
using System.Text;
using GS.Core;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class WorldPanelsController
    {
        private readonly GameSession _session;
        private readonly WorldMap25D _map;
        private readonly MapCamera25D _camera;
        private readonly Action<WorldCountryEntry> _onPickCountry;
        private readonly List<string> _logEntries = new List<string>();
        private GameObject _searchPanel;
        private InputField _searchInput;
        private RectTransform _searchList;
        private GameObject _logPanel;
        private Text _logText;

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
            BuildSearchPanel(canvasRoot);
            BuildLogPanel(canvasRoot);
            _session.StateChanged += CaptureYearLog;
        }

        public void OpenSearch()
        {
            _logPanel.SetActive(false);
            _searchPanel.SetActive(true);
            RefreshSearch(_searchInput.text);
        }

        public void OpenLog()
        {
            _searchPanel.SetActive(false);
            _logPanel.SetActive(true);
            RefreshLogText();
        }

        public bool ProposeAlliance(string targetId) =>
            _session.Sim != null
            && _session.Sim.ProposeDiplomacy(
                _session.PlayerCountryId,
                new DiplomacyMove(DiplomacyMoveKind.ProposeAlliance, targetId, null)
            );

        public bool ProposeTradePact(string targetId) =>
            _session.Sim != null
            && _session.Sim.ProposeDiplomacy(
                _session.PlayerCountryId,
                new DiplomacyMove(DiplomacyMoveKind.ProposeTradePact, targetId, null)
            );

        private void BuildSearchPanel(Transform root)
        {
            RectTransform panel = UiFactory.Panel(root, "SearchPanel", UiFactory.PaperPanel);
            panel.anchorMin = new Vector2(0.50f, 0.14f);
            panel.anchorMax = new Vector2(0.96f, 0.88f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            Text title = UiFactory.Label(panel, "Title", "Cari Negara (192)", 24);
            title.rectTransform.anchorMin = new Vector2(0.03f, 0.90f);
            title.rectTransform.anchorMax = new Vector2(0.75f, 0.98f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            Button close = UiFactory.ActionButton(
                panel,
                "CloseSearch",
                "Tutup",
                () => _searchPanel.SetActive(false),
                UiFactory.AccentGold
            );
            RectTransform crt = close.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.77f, 0.90f);
            crt.anchorMax = new Vector2(0.97f, 0.98f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            RectTransform inputBg = UiFactory.Panel(panel, "InputBg", UiFactory.PaperDark);
            inputBg.anchorMin = new Vector2(0.03f, 0.80f);
            inputBg.anchorMax = new Vector2(0.97f, 0.88f);
            inputBg.offsetMin = Vector2.zero;
            inputBg.offsetMax = Vector2.zero;
            _searchInput = inputBg.gameObject.AddComponent<InputField>();
            Text textComp = UiFactory.Label(inputBg, "Text", string.Empty, 20);
            UiFactory.Stretch(textComp.rectTransform, 10f, 4f);
            _searchInput.textComponent = textComp;
            _searchInput.onValueChanged.AddListener(RefreshSearch);

            _searchList = UiFactory.Panel(panel, "List", new Color(0f, 0f, 0f, 0.14f));
            _searchList.anchorMin = new Vector2(0.03f, 0.03f);
            _searchList.anchorMax = new Vector2(0.97f, 0.78f);
            _searchList.offsetMin = Vector2.zero;
            _searchList.offsetMax = Vector2.zero;
            var v = _searchList.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(6, 6, 6, 6);
            v.spacing = 6f;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            _searchPanel = panel.gameObject;
            _searchPanel.SetActive(false);
        }

        private void BuildLogPanel(Transform root)
        {
            RectTransform panel = UiFactory.Panel(root, "LogPanel", UiFactory.PaperPanel);
            panel.anchorMin = new Vector2(0.50f, 0.14f);
            panel.anchorMax = new Vector2(0.96f, 0.88f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            Text title = UiFactory.Label(panel, "Title", "Log Kejadian Dunia", 24);
            title.rectTransform.anchorMin = new Vector2(0.03f, 0.90f);
            title.rectTransform.anchorMax = new Vector2(0.75f, 0.98f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            Button close = UiFactory.ActionButton(
                panel,
                "CloseLog",
                "Tutup",
                () => _logPanel.SetActive(false),
                UiFactory.AccentGold
            );
            RectTransform crt = close.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.77f, 0.90f);
            crt.anchorMax = new Vector2(0.97f, 0.98f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            _logText = UiFactory.Label(panel, "Body", "Belum ada kejadian tercatat.", 18, TextAnchor.UpperLeft);
            _logText.rectTransform.anchorMin = new Vector2(0.03f, 0.04f);
            _logText.rectTransform.anchorMax = new Vector2(0.97f, 0.88f);
            _logText.rectTransform.offsetMin = Vector2.zero;
            _logText.rectTransform.offsetMax = Vector2.zero;

            _logPanel = panel.gameObject;
            _logPanel.SetActive(false);
        }

        private void RefreshSearch(string query)
        {
            for (int i = _searchList.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(_searchList.GetChild(i).gameObject);
            }

            if (_map == null || _map.Table == null)
            {
                return;
            }

            string q = (query ?? string.Empty).Trim().ToUpperInvariant();
            int shown = 0;
            for (int i = 0; i < _map.Table.All.Count && shown < 10; i++)
            {
                WorldCountryEntry entry = _map.Table.All[i];
                bool match =
                    q.Length == 0
                    || entry.name.ToUpperInvariant().Contains(q)
                    || entry.id.ToUpperInvariant().Contains(q);
                if (!match)
                {
                    continue;
                }

                WorldCountryEntry captured = entry;
                Button btn = UiFactory.ActionButton(
                    _searchList,
                    "Pick_" + entry.id,
                    $"{entry.name} ({entry.id.ToUpperInvariant()})",
                    () =>
                    {
                        _searchPanel.SetActive(false);
                        _camera.FocusOn(captured.uvX, captured.uvY, 0.28f);
                        _onPickCountry?.Invoke(captured);
                    }
                );
                btn.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;
                shown++;
            }
        }

        private void CaptureYearLog()
        {
            YearSnapshotEventArgs year = _session.LatestYear;
            if (year == null)
            {
                return;
            }

            int wars = 0;
            foreach (CountrySnapshot c in year.Countries)
            {
                if (c.War.AtWar)
                {
                    wars++;
                }
            }

            string entry =
                $"[{year.Year}] Negara aktif: {year.Countries.Count} | Berperang: {wars} | Suhu: +{year.Climate.TemperatureDelta:F2}C";
            if (_logEntries.Count == 0 || _logEntries[_logEntries.Count - 1] != entry)
            {
                _logEntries.Add(entry);
                if (_logEntries.Count > 24)
                {
                    _logEntries.RemoveAt(0);
                }
            }

            if (_logPanel.activeSelf)
            {
                RefreshLogText();
            }
        }

        private void RefreshLogText()
        {
            var sb = new StringBuilder();
            for (int i = _logEntries.Count - 1; i >= 0; i--)
            {
                sb.AppendLine(_logEntries[i]);
            }

            _logText.text = sb.Length > 0 ? sb.ToString() : "Belum ada kejadian tercatat.";
        }
    }
}
