using System.Collections.Generic;
using System.Text;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class ChroniclePanelController
    {
        private readonly GameSession _session;
        private readonly List<string> _chapters = new List<string>();
        private GameObject _panel;
        private Text _body;
        private int _lastYear = 1999;
        private int _maxAiSeen;
        private bool _temp15;
        private bool _temp20;
        private bool _temp30;

        public ChroniclePanelController(Transform canvasRoot, GameSession session)
        {
            _session = session;
            BuildUi(canvasRoot);
            _session.StateChanged += RecordMilestones;
        }

        public void Open()
        {
            _panel.SetActive(true);
            RefreshBody();
        }

        private void BuildUi(Transform root)
        {
            RectTransform panel = UiFactory.Panel(root, "ChroniclePanel", UiFactory.PaperPanel);
            panel.anchorMin = new Vector2(0.14f, 0.12f);
            panel.anchorMax = new Vector2(0.96f, 0.88f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            Text title = UiFactory.Label(panel, "Title", "KRONIK DUNIA (2000 — 2500)", 26);
            title.rectTransform.anchorMin = new Vector2(0.03f, 0.90f);
            title.rectTransform.anchorMax = new Vector2(0.80f, 0.98f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            Button close = UiFactory.ActionButton(
                panel,
                "CloseChronicle",
                "Tutup",
                () => _panel.SetActive(false),
                UiFactory.AccentGold
            );
            RectTransform crt = close.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.82f, 0.90f);
            crt.anchorMax = new Vector2(0.97f, 0.98f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            _body = UiFactory.Label(
                panel,
                "Body",
                "Kronik akan terisi seiring berjalannya dekade.",
                18,
                TextAnchor.UpperLeft
            );
            _body.rectTransform.anchorMin = new Vector2(0.03f, 0.04f);
            _body.rectTransform.anchorMax = new Vector2(0.97f, 0.88f);
            _body.rectTransform.offsetMin = Vector2.zero;
            _body.rectTransform.offsetMax = Vector2.zero;

            _panel = panel.gameObject;
            _panel.SetActive(false);
        }

        private void RecordMilestones()
        {
            YearSnapshotEventArgs yr = _session.LatestYear;
            if (yr == null || yr.Year <= _lastYear)
            {
                return;
            }

            _lastYear = yr.Year;
            if (!_temp15 && yr.Climate.TemperatureDelta >= 1.5)
            {
                _temp15 = true;
                AddChapter($"[{yr.Year}] TONGGAK IKLIM: Pemanasan global menembus +1,5C.");
            }

            if (!_temp20 && yr.Climate.TemperatureDelta >= 2.0)
            {
                _temp20 = true;
                AddChapter($"[{yr.Year}] TONGGAK IKLIM: Pemanasan global menembus +2,0C.");
            }

            if (!_temp30 && yr.Climate.TemperatureDelta >= 3.0)
            {
                _temp30 = true;
                AddChapter($"[{yr.Year}] DARURAT IKLIM: Pemanasan global melampaui +3,0C.");
            }

            for (int i = 0; i < yr.Countries.Count; i++)
            {
                CountrySnapshot c = yr.Countries[i];
                if (c.AiState.AiLevel > _maxAiSeen && c.AiState.AiLevel >= 4)
                {
                    _maxAiSeen = c.AiState.AiLevel;
                    string era = _maxAiSeen >= 5 ? "SUPERINTELIJEN" : "AGI";
                    AddChapter($"[{yr.Year}] TEROBOSAN AI: {c.CountryId.ToUpperInvariant()} mencapai {era}!");
                }
            }

            if (yr.Year % 10 == 0)
            {
                AddChapter(
                    $"[{yr.Year}] Ringkasan Dekade — {yr.Countries.Count} negara berdaulat, CO2 {yr.Climate.Co2:F0} ppm."
                );
            }

            if (_panel.activeSelf)
            {
                RefreshBody();
            }
        }

        private void AddChapter(string line)
        {
            _chapters.Add(line);
            if (_chapters.Count > 22)
            {
                _chapters.RemoveAt(0);
            }
        }

        private void RefreshBody()
        {
            var sb = new StringBuilder();
            if (_session.Sim != null && _session.Sim.DominanceEras.Count > 0)
            {
                sb.AppendLine("=== ERA DOMINASI GLOBAL ===");
                foreach (DominanceEra era in _session.Sim.DominanceEras)
                {
                    sb.AppendLine(
                        $" • {era.CountryId.ToUpperInvariant()}: {era.StartYear}–{era.EndYear} ({era.Years} tahun)"
                    );
                }

                sb.AppendLine();
            }

            sb.AppendLine("=== CATATAN SEJARAH ===");
            for (int i = _chapters.Count - 1; i >= 0; i--)
            {
                sb.AppendLine(_chapters[i]);
            }

            _body.text = sb.ToString();
        }
    }
}
