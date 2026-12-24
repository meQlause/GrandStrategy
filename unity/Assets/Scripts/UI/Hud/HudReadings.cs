using System.Collections.Generic;
using GS.Sim;
using GS.Unity.Sim;

namespace GS.Unity.UI
{
    internal sealed class HudReadings
    {
        private readonly GameSession _session;
        private readonly Dictionary<string, string> _links = HudStyle.Current.LinkTable();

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
    }
}
