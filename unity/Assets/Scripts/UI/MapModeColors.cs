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

        public MapModeColors(GameSession session, MapModeCatalog catalog)
        {
            _session = session;
            _catalog = catalog;
        }

        public Color For(MapOverlayMode mode, string id)
        {
            CountrySnapshot snap = _session.ReadCountry(id);
            if (snap == null)
            {
                return Unknown;
            }

            MapModeDef def = _catalog.Of(mode);
            return Color.Lerp(def.lowColor, def.highColor, Level(mode, snap));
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
