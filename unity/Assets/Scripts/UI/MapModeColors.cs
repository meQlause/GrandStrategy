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

        private readonly GameSession _session;
        private readonly MapModeCatalog _catalog;
        private float _low;
        private float _high = 1f;

        public MapModeColors(GameSession session, MapModeCatalog catalog)
        {
            _session = session;
            _catalog = catalog;
        }

        public void Prepare(MapOverlayMode mode, IEnumerable<string> ids)
        {
            _low = 0f;
            _high = 1f;
            if (!_catalog.Of(mode).normalize)
            {
                return;
            }

            float min = float.MaxValue;
            float max = float.MinValue;
            foreach (string id in ids)
            {
                CountrySnapshot snap = _session.ReadCountry(id);
                if (snap != null)
                {
                    float value = Level(mode, snap);
                    min = Mathf.Min(min, value);
                    max = Mathf.Max(max, value);
                }
            }

            if (max - min > 0.0001f)
            {
                _low = min;
                _high = max;
            }
        }

        public Color For(MapOverlayMode mode, string id)
        {
            CountrySnapshot snap = _session.ReadCountry(id);
            if (snap == null)
            {
                return Unknown;
            }

            MapModeDef def = _catalog.Of(mode);
            return Color.Lerp(def.lowColor, def.highColor, Mathf.InverseLerp(_low, _high, Level(mode, snap)));
        }

        private static float Level(MapOverlayMode mode, CountrySnapshot snap)
        {
            switch (mode)
            {
                case MapOverlayMode.Stabilitas:
                    return Mathf.Clamp01((float)snap.Society.Stability);
                case MapOverlayMode.Ekonomi:
                    return Mathf.Clamp01((float)snap.Ranking.Score);
                case MapOverlayMode.Perang:
                    return snap.War.AtWar ? 1f : 0f;
                default:
                    return 0f;
            }
        }
    }
}
