using System;
using System.Collections.Generic;
using GS.Sim;

namespace GS.Unity.Sim
{
    public sealed class InsightBook
    {
        private readonly GameSession _session;
        private readonly Dictionary<string, NationCard> _nations = new Dictionary<string, NationCard>();
        private readonly Dictionary<string, ProvinceCard> _provinces = new Dictionary<string, ProvinceCard>();
        private readonly Dictionary<string, CollapseReading> _collapses = new Dictionary<string, CollapseReading>();
        private readonly Dictionary<string, IReadOnlyList<string>> _held =
            new Dictionary<string, IReadOnlyList<string>>();
        private int _stamp = -1;

        public InsightBook(GameSession session)
        {
            _session = session;
        }

        public NationCard Nation(string countryId) => Find(_nations, countryId, id => _session.Sim.ReadNationCard(id));

        public ProvinceCard Province(string provinceId) =>
            Find(_provinces, provinceId, id => _session.Sim.ReadProvinceCard(id));

        public CollapseReading Collapse(string countryId) =>
            Find(_collapses, countryId, id => _session.Sim.ReadCollapse(id));

        public IReadOnlyList<string> ProvincesOf(string countryId) =>
            Find(_held, countryId, id => _session.Sim.ProvincesOf(id)) ?? Array.Empty<string>();

        private T Find<T>(Dictionary<string, T> cards, string key, Func<string, T> read)
            where T : class
        {
            if (_session.Sim == null || string.IsNullOrEmpty(key))
            {
                return null;
            }

            Renew();
            if (!cards.TryGetValue(key, out T card))
            {
                card = read(key);
                cards[key] = card;
            }

            return card;
        }

        private void Renew()
        {
            if (_stamp == _session.Stamp)
            {
                return;
            }

            _stamp = _session.Stamp;
            _nations.Clear();
            _provinces.Clear();
            _held.Clear();
            _collapses.Clear();
        }
    }
}
