using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    public sealed class ChroniclePanelController
    {
        private const int ChapterLimit = 22;

        private static readonly (double Degrees, string Line)[] Heat =
        {
            (1.5, "Pemanasan global menembus +1,5 °C."),
            (2.0, "Pemanasan global menembus +2,0 °C."),
            (3.0, "Darurat iklim: pemanasan melampaui +3,0 °C."),
        };

        private readonly GameSession _session;
        private readonly List<string> _chapters = new List<string>();
        private readonly SheetWindow _window;
        private int _lastYear = 1999;
        private int _maxAiSeen;
        private int _heatSeen;

        public ChroniclePanelController(Transform canvasRoot, GameSession session)
        {
            _session = session;
            _window = new SheetWindow(canvasRoot, false);
            _session.StateChanged += RecordMilestones;
        }

        public bool IsOpen => _window.IsOpen;

        public void Open()
        {
            _window.Open("kronik", "Kronik dunia (2000–2500)");
            RefreshBody();
        }

        public void Hide() => _window.Hide();

        private void RecordMilestones()
        {
            YearSnapshotEventArgs year = _session.LatestYear;
            if (year == null || year.Year <= _lastYear)
            {
                return;
            }

            _lastYear = year.Year;
            while (_heatSeen < Heat.Length && year.Climate.TemperatureDelta >= Heat[_heatSeen].Degrees)
            {
                Add($"{year.Year}: {Heat[_heatSeen++].Line}");
            }

            foreach (CountrySnapshot country in year.Countries)
            {
                RecordAi(year.Year, country);
            }

            if (year.Year % 10 == 0)
            {
                Add($"{year.Year}: {year.Countries.Count} negara berdaulat, CO₂ {year.Climate.Co2:F0} ppm.");
            }

            if (_window.IsOpen)
            {
                RefreshBody();
            }
        }

        private void RecordAi(int year, CountrySnapshot country)
        {
            int level = country.AiState.AiLevel;
            if (level <= _maxAiSeen || level < 4)
            {
                return;
            }

            _maxAiSeen = level;
            string era = level >= 5 ? "superintelijen" : "AGI";
            Add($"{year}: {country.CountryId.ToUpperInvariant()} mencapai {era}.");
        }

        private void Add(string line)
        {
            _chapters.Add(line);
            if (_chapters.Count > ChapterLimit)
            {
                _chapters.RemoveAt(0);
            }
        }

        private void RefreshBody()
        {
            _window.Clear();
            var eras = _session.Sim?.DominanceEras;
            if (eras != null && eras.Count > 0)
            {
                SectionKit.Heading(_window.Body, "Era dominasi global");
                foreach (DominanceEra era in eras)
                {
                    string span = $"{era.StartYear}–{era.EndYear} ({era.Years} tahun)";
                    SheetList.Line(_window, era.CountryId.ToUpperInvariant(), span);
                }
            }

            SectionKit.Heading(_window.Body, "Catatan sejarah");
            if (_chapters.Count == 0)
            {
                SectionKit.Note(_window.Body, "Kronik akan terisi seiring berjalannya dekade.");
            }

            foreach (string chapter in Enumerable.Reverse(_chapters))
            {
                SheetList.Line(_window, chapter);
            }
        }
    }
}
