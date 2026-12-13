using System;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class MapPalette
    {
        private const int Size = 256;

        private readonly Color32[] _pixels = new Color32[Size];

        public MapPalette()
        {
            Texture = new Texture2D(Size, 1, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
        }

        public Texture2D Texture { get; }

        public void Fill(WorldIdTable table, Func<string, Color> colorOf, bool isLinear)
        {
            _pixels[0] = new Color32(0, 0, 0, 0);
            for (int i = 0; i < table.All.Count; i++)
            {
                WorldCountryEntry entry = table.All[i];
                if (entry.index > 0 && entry.index < Size)
                {
                    Color color = colorOf(entry.id);
                    _pixels[entry.index] = isLinear ? color.linear : color;
                }
            }

            Texture.SetPixels32(_pixels);
            Texture.Apply(false);
        }
    }
}
