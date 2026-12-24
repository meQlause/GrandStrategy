using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;

namespace GS.Unity.UI
{
    internal sealed class SectionContext
    {
        private string _picked = string.Empty;

        private readonly bool _isOwnOnly;

        public SectionContext(GameSession session, WorldMap25D map, Action refresh, bool isOwnOnly = false)
        {
            _isOwnOnly = isOwnOnly;
            Session = session;
            Map = map;
            Refresh = refresh;
        }

        public GameSession Session { get; }

        public WorldMap25D Map { get; }

        public Action Refresh { get; }

        public string Target =>
            _picked.Length > 0 ? _picked : Sim.NeighborsOf(Player).Concat(Partners(Player)).FirstOrDefault() ?? Player;

        public IEnumerable<string> Partners(string countryId)
        {
            var traded = Sim.PartnersOf(countryId, 8).Select(item => item.Country);
            var ranked = Sim.LatestRankings.OrderBy(item => item.Value.Rank).Select(item => item.Key);
            return traded.Concat(ranked).Where(id => id != countryId).Distinct();
        }

        public string Country => _isOwnOnly ? Session.PlayerCountryId : Session.SelectedCountryId;

        public string Player => Session.PlayerCountryId;

        public Simulation Sim => Session.Sim;

        public CountrySnapshot Snapshot => Session.ReadCountry(Country);

        public void Pick(string countryId)
        {
            _picked = countryId;
            Refresh();
        }

        public string NameOf(string countryId) =>
            Map.Table != null && Map.Table.TryById(countryId, out WorldCountryEntry entry) ? entry.name : countryId;
    }
}
