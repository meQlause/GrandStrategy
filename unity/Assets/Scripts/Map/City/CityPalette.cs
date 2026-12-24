using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityPalette
    {
        private const int HexLength = 7;
        private const int HexBase = 16;

        private static readonly Color32 Missing = new Color32(200, 200, 200, 0);

        private readonly Dictionary<string, Color32[]> _colors = new Dictionary<string, Color32[]>();

        public CityPalette(CityFormConfig config, CityStyleConfig style)
        {
            Add(config.colors);
            Add(style.colors);
            Houses = style.houses;
        }

        public string Houses { get; }

        public static Dictionary<string, CityPalette> LoadAll(CityFormConfig config)
        {
            var palettes = new Dictionary<string, CityPalette>();
            foreach (CityStyleConfig style in config.styles)
            {
                var palette = new CityPalette(config, style);
                foreach (string name in style.uses.Append(style.name))
                {
                    palettes[name] = palette;
                }
            }

            return palettes;
        }

        public Color32 Find(string name, float roll)
        {
            if (!_colors.TryGetValue(name, out Color32[] list) || list.Length == 0)
            {
                return Missing;
            }

            return list[Mathf.Min((int)(roll * list.Length), list.Length - 1)];
        }

        private void Add(CityColorConfig[] colors)
        {
            foreach (CityColorConfig color in colors)
            {
                _colors[color.name] = color.hex.Select(Parse).ToArray();
            }
        }

        private static Color32 Parse(string hex)
        {
            if (hex.Length != HexLength)
            {
                return Missing;
            }

            byte Part(int start) => System.Convert.ToByte(hex.Substring(start, 2), HexBase);
            return new Color32(Part(1), Part(3), Part(5), 0);
        }
    }
}
