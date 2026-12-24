using System;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    public sealed class CampaignPanelsController
    {
        private const int LastYear = 2500;

        private readonly GameSession _session;
        private readonly StatsSheet _stats;
        private readonly PauseSheet _pause;
        private readonly SheetWindow _gallery;
        private readonly EventModal _modal;
        private int _lastCheckedYear = 2000;
        private bool _wasAtWar;
        private bool _hasEnded;
        private bool _isOver;

        internal CampaignPanelsController(Transform root, WorldMap25D map, PauseContext context)
        {
            _session = context.Session;
            _stats = new StatsSheet(root, _session, map);
            _pause = new PauseSheet(root, context);
            _gallery = new SheetWindow(root, true);
            _modal = new EventModal(root, context.Theme, context.ReturnToMenu);
            BuildGallery();
            _session.StateChanged += OnStateChanged;
        }

        public bool IsOpen => _stats.IsOpen || _pause.IsOpen || _gallery.IsOpen || _modal.IsOpen;

        public void OpenStats() => _stats.Open();

        public void OpenPauseMenu() => _pause.Open();

        public void OpenClipGallery() => _gallery.Open("kejadian", "Animasi kejadian");

        public void Hide()
        {
            _stats.Hide();
            _pause.Hide();
            _gallery.Hide();
        }

        private void BuildGallery()
        {
            for (int index = 0; index < ClipCatalog.All.Length; index++)
            {
                (string file, string title, _) = ClipCatalog.All[index];
                SheetList.Action(_gallery, ("Clip_" + index, "kejadian", title), () => Preview(title, file));
            }
        }

        private void Preview(string title, string file)
        {
            _gallery.Hide();
            Show(title, "Pratinjau. Klip ini juga terputar saat kejadiannya berlangsung.", file);
        }

        private void Show(string title, string body, string clipFile)
        {
            _session.IsPaused = true;
            _modal.Show(title, body, clipFile);
        }

        private void OnStateChanged()
        {
            _stats.Refresh();
            YearSnapshotEventArgs year = _session.LatestYear;
            if (year == null || year.Year <= _lastCheckedYear)
            {
                return;
            }

            _lastCheckedYear = year.Year;
            CountrySnapshot player = _session.ReadCountry(_session.PlayerCountryId);
            if (!ReportEnd(year.Year, player) && !ReportWar(year.Year, player))
            {
                ReportEvent(year.Year, player);
            }
        }

        private bool ReportEnd(int year, CountrySnapshot player)
        {
            string code = _session.PlayerCountryId.ToUpperInvariant();
            if (!_isOver && (player == null || player.War.Held == 0))
            {
                _isOver = true;
                Show("Negara runtuh", $"Tahun {year}: {code} kehilangan seluruh wilayahnya.", "negara_runtuh.mp4");
                return true;
            }

            if (_hasEnded || year < LastYear || player == null)
            {
                return false;
            }

            _hasEnded = true;
            string body = $"{code} bertahan hingga {LastYear} di peringkat {player.Ranking.Rank}.";
            Show("Akhir kampanye", body, "peluncuran_roket.mp4");
            return true;
        }

        private bool ReportWar(int year, CountrySnapshot player)
        {
            if (player == null)
            {
                return false;
            }

            bool isNew = player.War.AtWar && !_wasAtWar;
            _wasAtWar = player.War.AtWar;
            if (isNew)
            {
                string enemy = player.War.OpponentId.ToUpperInvariant();
                Show($"Perang pecah ({year})", $"Konflik bersenjata melawan {enemy} dimulai.", "perang_front.mp4");
            }

            return isNew;
        }

        private void ReportEvent(int year, CountrySnapshot player)
        {
            if (player?.GameEvents == null || player.GameEvents.Count == 0)
            {
                return;
            }

            EventRecord record = player.GameEvents[0];
            string choice = string.IsNullOrEmpty(record.ChoiceName) ? "otomatis" : record.ChoiceName;
            string label = ChartData.Name(record.Label);
            Show($"Kejadian {year}", $"{label}. Tindakan: {choice}.", ClipCatalog.Match(record.Label));
        }
    }
}
