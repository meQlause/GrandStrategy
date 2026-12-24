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
        private const float HueStep = 0.618034f;
        private const float Strength = 0.66f;
        private const float Brightness = 0.78f;
        private const int HashPrime = 31;
        private const int HueSteps = 997;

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
            if (string.IsNullOrEmpty(id))
            {
                return Fallback;
            }

            if (!_byId.TryGetValue(id, out Color color))
            {
                color = Invented(id);
                _byId[id] = color;
            }

            return color;
        }

        private static Color Invented(string id)
        {
            int hash = 0;
            foreach (char letter in id)
            {
                hash = unchecked((hash * HashPrime) + letter);
            }

            float hue = Mathf.Repeat(((hash & int.MaxValue) % HueSteps) * HueStep, 1f);
            return Color.HSVToRGB(hue, Strength, Brightness);
        }
    }
}
