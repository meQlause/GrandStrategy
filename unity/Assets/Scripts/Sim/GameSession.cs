using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using GS.Core;
using GS.Data;
using GS.Events;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Sim
{
    public sealed class GameSession
    {
        private readonly Dictionary<string, CountrySnapshot> _latestByCountry =
            new Dictionary<string, CountrySnapshot>();
        private InsightBook _insight;
        private ContentSet _content;
        private EventCatalog _catalog;
        private YearSnapshotEventArgs _closedYear;

        public Simulation Sim { get; private set; }
        public YearSnapshotEventArgs LatestYear { get; private set; }
        public InsightBook Insight => _insight ??= new InsightBook(this);
        public string PlayerCountryId { get; private set; } = "idn";
        public string SelectedCountryId { get; set; } = "idn";
        public bool IsPaused { get; set; } = true;
        public int SpeedLevel { get; set; } = 1;
        public bool IsBusy { get; private set; }
        public long Week { get; private set; }

        public event Action StateChanged;
        public event Action WeekPassed;
        public event Action BusyChanged;

        public void StartNew(string scenarioFolder, long seed, string playerCountryId) =>
            StartFromDirectory(Path.Combine(Application.streamingAssetsPath, scenarioFolder), seed, playerCountryId);

        public void StartFromDirectory(string dir, long seed, string playerCountryId)
        {
            _content = ContentLoader.Load(dir);
            _catalog = EventLoader.Load(dir, _content);
            Sim = new Simulation(_content, seed, null, _catalog);
            PlayerCountryId = string.IsNullOrEmpty(playerCountryId) ? "idn" : playerCountryId;
            SelectedCountryId = PlayerCountryId;
            Sim.SetPlayerCountry(PlayerCountryId);
            HandOverControl();
            Sim.YearCompleted += OnYearCompleted;
            Sim.RunWeeks(1);
            Settle();
        }

        private void HandOverControl()
        {
            foreach (AdvisorDomain domain in Enum.GetValues(typeof(AdvisorDomain)))
            {
                Sim.Player.SetAutomation(PlayerCountryId, domain, false);
            }

            Sim.Choices.HoldEvents(true);
        }

        public void StepWeek() => AdvanceWeeks(1);

        public void AdvanceWeeks(int weeks)
        {
            if (Sim == null || weeks <= 0)
            {
                return;
            }

            for (int week = 0; week < weeks; week++)
            {
                Sim.RunWeeks(1);
                PassWeek();
            }

            Settle();
        }

        public IEnumerator AdvanceInBackground(int weeks)
        {
            if (Sim == null || IsBusy)
            {
                yield break;
            }

            SetBusy(true);
            try
            {
                for (int week = 0; week < weeks; week++)
                {
                    Task step = Task.Run(() => Sim.RunWeeks(1));
                    while (!step.IsCompleted)
                    {
                        yield return null;
                    }

                    step.GetAwaiter().GetResult();
                    PassWeek();
                }
            }
            finally
            {
                SetBusy(false);
                Settle();
            }
        }

        public CountrySnapshot ReadCountry(string countryId) =>
            !string.IsNullOrEmpty(countryId) && _latestByCountry.TryGetValue(countryId, out CountrySnapshot snap)
                ? snap
                : null;

        public CauseReport Explain(string countryId, string topic) => Sim?.Explain(countryId, topic);

        public string SavePath() => Path.Combine(Application.persistentDataPath, "quicksave.json");

        public void QuickSave()
        {
            if (Sim != null)
            {
                SaveService.SaveToFile(Sim, SavePath());
            }
        }

        public bool QuickLoad()
        {
            string path = SavePath();
            if (_content == null || !File.Exists(path))
            {
                return false;
            }

            Sim = SaveService.LoadFromFile(_content, path, null, _catalog);
            Sim.YearCompleted += OnYearCompleted;
            PlayerCountryId = Sim.PlayerCountryId ?? PlayerCountryId;
            SelectedCountryId = PlayerCountryId;
            Settle();
            return true;
        }

        public string FormattedDate() => YearText() + " M" + WeekOfYear();

        public string YearText() => Sim == null ? "2000" : TickScheduler.Resolve(Week).Year.ToString();

        public long WeekOfYear() =>
            Sim == null ? 1 : (TickScheduler.Resolve(Week).Week % TickScheduler.WeeksPerYear) + 1;

        private void SetBusy(bool isBusy)
        {
            IsBusy = isBusy;
            BusyChanged?.Invoke();
        }

        private void PassWeek()
        {
            Week = Sim.CurrentWeek;
            WeekPassed?.Invoke();
        }

        private void Settle()
        {
            Week = Sim.CurrentWeek;
            if (_closedYear != null)
            {
                Adopt(_closedYear);
                _closedYear = null;
            }

            StateChanged?.Invoke();
        }

        private void OnYearCompleted(object sender, YearSnapshotEventArgs args) => _closedYear = args;

        private void Adopt(YearSnapshotEventArgs year)
        {
            LatestYear = year;
            _latestByCountry.Clear();
            foreach (CountrySnapshot snap in year.Countries)
            {
                _latestByCountry[snap.CountryId] = snap;
            }
        }
    }
}
