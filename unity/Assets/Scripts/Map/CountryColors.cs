using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    internal sealed class CountryColorEntry
    {
        public string id = string.Empty;
        public string color = string.Empty;
    }

    [Serializable]
    internal sealed class CountryColorPayload
    {
        public CountryColorEntry[] countries = Array.Empty<CountryColorEntry>();
    }

    public sealed class CountryColors
    {
        private static readonly Color Fallback = new Color(0.62f, 0.62f, 0.62f, 1f);

        private readonly Dictionary<string, Color> _byId = new Dictionary<string, Color>();

        public CountryColors(string json)
        {
            CountryColorPayload payload = JsonUtility.FromJson<CountryColorPayload>(json);
            foreach (CountryColorEntry entry in payload?.countries ?? Array.Empty<CountryColorEntry>())
            {
                if (ColorUtility.TryParseHtmlString(entry.color, out Color parsed))
                {
                    _byId[entry.id] = parsed;
                }
            }
        }

        public Color Of(string id)
        {
            return id != null && _byId.TryGetValue(id, out Color color) ? color : Fallback;
        }
    }
}
