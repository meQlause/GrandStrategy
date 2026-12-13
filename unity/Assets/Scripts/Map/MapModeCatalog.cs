using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    internal sealed class MapModePayload
    {
        public MapModeDef[] modes = Array.Empty<MapModeDef>();
        public MapPickerLayout picker = new MapPickerLayout();
    }

    public sealed class MapModeCatalog
    {
        private const string ResourcePath = "Map/map_modes";

        private readonly MapModePayload _payload;

        private MapModeCatalog(MapModePayload payload)
        {
            _payload = payload;
        }

        public MapModeDef[] All => _payload.modes;
        public MapPickerLayout Picker => _payload.picker;

        public static MapModeCatalog Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            MapModePayload payload = asset != null ? JsonUtility.FromJson<MapModePayload>(asset.text) : null;
            return new MapModeCatalog(payload ?? new MapModePayload());
        }

        public MapModeDef Of(MapOverlayMode mode)
        {
            string name = mode.ToString();
            foreach (MapModeDef def in _payload.modes)
            {
                if (def.id == name)
                {
                    return def;
                }
            }

            return new MapModeDef
            {
                id = name,
                label = name,
                countryFill = mode == MapOverlayMode.Politik,
            };
        }
    }
}
