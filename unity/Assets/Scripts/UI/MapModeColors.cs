using System.Collections.Generic;
using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    public sealed class MapModeColors
    {
        private static readonly Color Unknown = new Color(0.5f, 0.5f, 0.5f, 0.4f);

        private const double PeoplePerWorker = 30000.0;

        private readonly GameSession _session;
        private readonly MapModeCatalog _catalog;
        private float _low;
        private float _high = 1f;
        private PercentileScale _percentiles;
        private bool _useOutput;

        public MapModeColors(GameSession session, MapModeCatalog catalog)
        {
            _session = session;
            _catalog = catalog;
        }

        public void Prepare(MapOverlayMode mode, IEnumerable<string> ids)
        {
            _low = 0f;
            _high = 1f;
            _percentiles = null;
            _useOutput = AnyOutput(ids);
            MapModeDef def = _catalog.Of(mode);
            if (!def.normalize)
            {
                return;
            }

            var values = new List<float>();
            foreach (string id in ids)
            {
                CountrySnapshot snap = _session.ReadCountry(id);
                if (snap != null)
                {
                    values.Add(Level(mode, snap));
                }
            }

            if (def.classes > 1)
            {
                _percentiles = new PercentileScale(values, def.classes);
                return;
            }

            if (values.Count == 0)
            {
                return;
            }

            float min = Mathf.Min(values.ToArray());
            float max = Mathf.Max(values.ToArray());
            if (max - min > 0.0001f)
            {
                _low = min;
                _high = max;
            }
        }

        private bool AnyOutput(IEnumerable<string> ids)
        {
            foreach (string id in ids)
            {
                CountrySnapshot snap = _session.ReadCountry(id);
                if (snap != null && snap.Finance.Output > 0.0)
                {
                    return true;
                }
            }

            return false;
        }

        public Color For(MapOverlayMode mode, string id)
        {
            CountrySnapshot snap = _session.ReadCountry(id);
            if (snap == null)
            {
                return Unknown;
            }

            MapModeDef def = _catalog.Of(mode);
            float value = Level(mode, snap);
            float position =
                _percentiles != null ? _percentiles.Position(value) : Mathf.InverseLerp(_low, _high, value);
            if (def.hasSelf && id == _session.PlayerCountryId)
            {
                return def.selfColor;
            }

            return def.Ramp(position);
        }

        public float Value(MapOverlayMode mode, string id)
        {
            CountrySnapshot snap = _session.ReadCountry(id);
            return snap == null ? 0f : Level(mode, snap);
        }

        public int ClassOf(MapOverlayMode mode, string id) =>
            _percentiles == null ? -1 : _percentiles.ClassOf(Value(mode, id));

        private float Level(MapOverlayMode mode, CountrySnapshot snap)
        {
            switch (mode)
            {
                case MapOverlayMode.Stabilitas:
                    return Mathf.Clamp01((float)snap.Society.Stability);
                case MapOverlayMode.Ekonomi:
                    return PerCapitaOutput(snap);
                case MapOverlayMode.Hubungan:
                    return PlayerRelation(snap.CountryId);
                case MapOverlayMode.Kemajuan:
                    return (float)ProgressScale.Of(_session.Insight, snap.CountryId);
                case MapOverlayMode.Perang:
                    return WarLevel(snap.War);
                default:
                    return 0f;
            }
        }

        private static float WarLevel(CountryWar war)
        {
            float held = string.IsNullOrEmpty(war.OccupierId) ? 0f : 0.5f;
            return war.AtWar ? 1f : held;
        }

        private float PlayerRelation(string id) =>
            (float)(_session.Sim.Relations.Get(_session.PlayerCountryId, id) + 1.0) * 0.5f;

        private float PerCapitaOutput(CountrySnapshot snap)
        {
            MapModeDef def = _catalog.Of(MapOverlayMode.Ekonomi);
            double people = Amount(snap, def.peopleStock);
            if (_session.Sim.Dollars.IsActive && people > 0.0)
            {
                return (float)(_session.Sim.Dollars.Yearly(snap.CountryId) / (people * PeoplePerWorker));
            }

            if (people <= 0.0)
            {
                return 0f;
            }

            double numerator = _useOutput ? snap.Finance.Output : Amount(snap, def.capitalStock);
            return (float)(numerator / people);
        }

        private static double Amount(CountrySnapshot snap, string stock) =>
            snap.Stocks.TryGetValue(stock, out double value) ? value : 0.0;
    }
}
