using System.Collections.Generic;
using GS.Sim;
using GS.Unity.Sim;

namespace GS.Unity.UI
{
    internal sealed class HudReadings
    {
        private readonly GameSession _session;
        private readonly Dictionary<string, string> _links = HudStyle.Current.LinkTable();
        private readonly Dictionary<string, PolicyProjection> _projections = new Dictionary<string, PolicyProjection>();
        private long _projectionWeek = -1;

        public HudReadings(GameSession session)
        {
            _session = session;
        }

        public bool IsReady => _session.Sim != null && _session.Sim.PlayerCountryId != null;

        public double Value(HudIndicatorDef def) => IsReady ? _session.Sim.Player.Hud.Value(def.id) : 0.0;

        public HudTrend Trend(HudIndicatorDef def)
        {
            IReadOnlyList<double> series = IsReady ? _session.Sim.Player.Hud.Series(def.id) : new double[0];
            return HudTrend.From(series, HudStyle.Current.format.trendMonths);
        }

        public IReadOnlyList<CauseRow> Rows(HudIndicatorDef def)
        {
            if (!IsReady || string.IsNullOrEmpty(def.topic))
            {
                return new CauseRow[0];
            }

            return CauseRows.From(_session.Explain(_session.PlayerCountryId, def.topic), _links);
        }

        public IReadOnlyList<CauseRow> Chain(CauseRow row) =>
            CauseChain.Build(
                topic => _session.Explain(_session.PlayerCountryId, topic),
                _links,
                row,
                HudStyle.Current.format.chainDepth
            );

        public LeverView Lever(HudIndicatorDef def)
        {
            if (!IsReady || string.IsNullOrEmpty(def.lever))
            {
                return null;
            }

            if (!_session.Sim.LeverRanges.TryGetValue(def.lever, out GS.Core.LeverRange range))
            {
                return null;
            }

            CountrySnapshot snap = _session.ReadCountry(_session.PlayerCountryId);
            double level = snap != null && snap.Actors.Levers.TryGetValue(def.lever, out double found) ? found : 0.0;
            return new LeverView(def.lever, range, range.Floor(level));
        }

        public PolicyProjection Project(string lever, int step)
        {
            long week = _session.Sim.CurrentWeek;
            if (week != _projectionWeek)
            {
                _projections.Clear();
                _projectionWeek = week;
            }

            string key = lever + "#" + step;
            if (!_projections.TryGetValue(key, out PolicyProjection projection))
            {
                projection = _session.Sim.Player.Hud.Project(new Dictionary<string, int> { [lever] = step });
                _projections[key] = projection;
            }

            return projection;
        }

        public bool Apply(string lever, int step) =>
            _session.Sim.Player.ApplyPolicy(_session.PlayerCountryId, new Dictionary<string, int> { [lever] = step });
    }
}
