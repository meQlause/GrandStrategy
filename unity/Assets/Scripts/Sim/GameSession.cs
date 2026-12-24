using System;
using System.Collections.Generic;
using System.IO;
using GS.Core;
using GS.Data;
using GS.Events;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Sim
{
    public sealed partial class GameSession
    {
        private readonly Dictionary<string, CountrySnapshot> _latestByCountry =
            new Dictionary<string, CountrySnapshot>();
        private InsightBook _insight;
        private PolicyForecasts _forecasts;
        private ContentSet _content;
        private EventCatalog _catalog;

        public Simulation Sim { get; private set; }
        public YearSnapshotEventArgs LatestYear { get; private set; }
        public InsightBook Insight => _insight ??= new InsightBook(this);
        public PolicyForecasts Forecasts => _forecasts ??= new PolicyForecasts(this);
        public string PlayerCountryId { get; private set; } = "idn";
        public string SelectedCountryId { get; set; } = "idn";
        public long Week { get; private set; }

        public event Action StateChanged;
        public event Action WeekPassed;

        public void StartNew(string scenarioFolder, long seed, string playerCountryId) =>
            StartFromDirectory(Path.Combine(Application.streamingAssetsPath, scenarioFolder), seed, playerCountryId);

        public void StartFromDirectory(string dir, long seed, string playerCountryId)
        {
            _content = ContentLoader.Load(dir);
            _catalog = EventLoader.Load(dir, _content);
            var world = new Simulation(_content, seed, null, _catalog);
            PlayerCountryId = string.IsNullOrEmpty(playerCountryId) ? "idn" : playerCountryId;
            SelectedCountryId = PlayerCountryId;
            world.SetPlayerCountry(PlayerCountryId);
            HandOverControl(world);
            EventHandler<YearSnapshotEventArgs> adopt = (_, args) => Adopt(args);
            world.YearCompleted += adopt;
            world.RunWeeks(1);
            world.YearCompleted -= adopt;
            Begin(world);
        }

        private void HandOverControl(Simulation world)
        {
            foreach (AdvisorDomain domain in Enum.GetValues(typeof(AdvisorDomain)))
            {
                world.Player.SetAutomation(PlayerCountryId, domain, false);
            }

            world.Choices.HoldEvents(true);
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

            Simulation world = SaveService.LoadFromFile(_content, path, null, _catalog);
            PlayerCountryId = world.PlayerCountryId ?? PlayerCountryId;
            SelectedCountryId = PlayerCountryId;
            Begin(world);
            return true;
        }

        public string FormattedDate() => YearText() + " M" + WeekOfYear();

        public string YearText() => Sim == null ? "2000" : TickScheduler.Resolve(Week).Year.ToString();

        public long WeekOfYear() =>
            Sim == null ? 1 : (TickScheduler.Resolve(Week).Week % TickScheduler.WeeksPerYear) + 1;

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
