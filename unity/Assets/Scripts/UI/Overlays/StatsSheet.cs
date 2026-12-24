using System.Linq;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class StatsSheet
    {
        private const int Top = 10;

        private readonly GameSession _session;
        private readonly WorldMap25D _map;
        private readonly SheetWindow _window;

        public StatsSheet(Transform root, GameSession session, WorldMap25D map)
        {
            _session = session;
            _map = map;
            _window = new SheetWindow(root, false);
        }

        public bool IsOpen => _window.IsOpen;

        public void Open()
        {
            _window.Open("peringkat", "Statistik & peringkat");
            Refresh();
        }

        public void Hide() => _window.Hide();

        public void Refresh()
        {
            if (!_window.IsOpen)
            {
                return;
            }

            _window.Clear();
            Country(_session.PlayerCountryId);
            if (_session.SelectedCountryId != _session.PlayerCountryId)
            {
                Country(_session.SelectedCountryId);
            }

            if (_session.LatestYear == null)
            {
                return;
            }

            SectionKit.Heading(_window.Body, "Sepuluh kekuatan terbesar");
            var ranked = _session.LatestYear.Countries.OrderByDescending(country => country.Ranking.Score).Take(Top);
            int place = 1;
            foreach (CountrySnapshot country in ranked)
            {
                string name = $"{place++}. {NameOf(country.CountryId)} · {ChartData.Name(country.Ranking.Tier)}";
                SheetList.Line(_window, name, country.Ranking.Score.ToString("F3", ChartFormat.Culture));
            }
        }

        private void Country(string countryId)
        {
            CountrySnapshot country = _session.ReadCountry(countryId);
            if (country == null)
            {
                return;
            }

            SectionKit.Heading(_window.Body, NameOf(countryId));
            SheetList.Line(_window, "Peringkat", country.Ranking.Rank.ToString());
            SheetList.Line(
                _window,
                "Output",
                MoneyText.Long(_session.Sim.Dollars.Year(country, country.Finance.Output)) + "/tahun"
            );
            SheetList.Line(_window, "Stabilitas", HudNumbers.Value("percent", country.Society.Stability));
            SheetList.Line(_window, "Utang", MoneyText.Long(_session.Sim.Dollars.Year(country, country.Finance.Debt)));
            SheetList.Line(_window, "Mutu barang sipil", HudNumbers.Value("percent", country.Finance.CivilQuality));
            SheetList.Line(_window, "Lansia", HudNumbers.Value("percent", country.ElderlyShare));
        }

        private string NameOf(string countryId) =>
            _map.Table != null && _map.Table.TryById(countryId, out WorldCountryEntry entry)
                ? entry.name
                : countryId.ToUpperInvariant();
    }
}
