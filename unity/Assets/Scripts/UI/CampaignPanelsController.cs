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
        private const string Reason = "kabar";

        private readonly GameSession _session;
        private readonly StatsSheet _stats;
        private readonly PauseSheet _pause;
        private readonly SheetWindow _gallery;
        private readonly EventModal _modal;
        private readonly LegacyWindow _legacy;
        private readonly Func<string> _countryName;
        private int _lastCheckedYear = 2000;
        private bool _wasAtWar;
        private bool _hasEnded;
        private bool _isOver;
        private string _story = string.Empty;

        internal CampaignPanelsController(Transform root, WorldMap25D map, PauseContext context)
        {
            _session = context.Session;
            _stats = new StatsSheet(root, _session, map);
            _pause = new PauseSheet(root, context);
            _gallery = new SheetWindow(root, true);
            _modal = new EventModal(root, context.Theme, context.ReturnToMenu)
            {
                Closed = () => _session.Release(Reason),
            };
            var own = new SectionContext(_session, map, () => { }, true);
            _countryName = () => own.NameOf(own.Player);
            _legacy = new LegacyWindow(root, own) { Replay = Replay, Leave = context.ReturnToMenu };
            BuildGallery();
            _session.StateChanged += OnStateChanged;
        }

        public bool IsOpen => _stats.IsOpen || _pause.IsOpen || _gallery.IsOpen || _modal.IsOpen || _legacy.IsOpen;

        public void OpenStats() => _stats.Open();

        public void OpenLegacy() => _legacy.Open(LegacyMode.Now);

        public void OpenPauseMenu() => _pause.Open();

        public void OpenClipGallery() => _gallery.Open("kejadian", "Animasi kejadian");

        public void Hide()
        {
            _stats.Hide();
            _pause.Hide();
            _gallery.Hide();
            _legacy.Hide();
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
            _session.Hold(Reason);
            _modal.Show(title, body, clipFile);
        }

        private void OnStateChanged()
        {
            YearSnapshotEventArgs year = _session.LatestYear;
            if (year == null || year.Year <= _lastCheckedYear)
            {
                return;
            }

            _lastCheckedYear = year.Year;
            _stats.Refresh();
            CountrySnapshot player = _session.ReadCountry(_session.PlayerCountryId);
            if (!ReportEnd(year.Year, player) && !ReportWar(year.Year, player))
            {
                ReportEvent(year.Year, player);
            }
        }

        private bool ReportEnd(int year, CountrySnapshot player)
        {
            if (!_isOver && (player == null || player.War.Held == 0 || Collapse()?.HasFallen == true))
            {
                _isOver = true;
                _session.Pause();
                _story = FallStory(year);
                _legacy.Open(LegacyMode.Fallen, _story);
                return true;
            }

            if (_hasEnded || year < LastYear || player == null)
            {
                return false;
            }

            _hasEnded = true;
            _session.Pause();
            _legacy.Open(LegacyMode.Ending);
            return true;
        }

        private CollapseReading Collapse() => _session.Insight.Collapse(_session.PlayerCountryId);

        private string FallStory(int year)
        {
            CollapseReading reading = Collapse();
            return reading != null && reading.HasFallen
                ? CollapseText.Ending(reading, _countryName())
                : $"Tahun {year}: {_countryName()} kehilangan seluruh wilayahnya.";
        }

        private void Replay(LegacyMode mode)
        {
            if (mode == LegacyMode.Fallen)
            {
                Show("Negara runtuh", _story, "negara_runtuh.mp4");
                return;
            }

            Show("Akhir kampanye", EndingLine(), "peluncuran_roket.mp4");
        }

        private string EndingLine()
        {
            int rank = _session.ReadCountry(_session.PlayerCountryId)?.Ranking.Rank ?? 0;
            return $"{_countryName()} bertahan hingga {LastYear} di peringkat {rank}.";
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
