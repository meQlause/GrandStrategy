using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class MapPalette
    {
        private const int Size = 256;
        private const int GuestFrom = 200;
        private const int GuestSlots = 50;

        private readonly Color32[] _pixels = new Color32[Size];
        private readonly List<string> _guests = new List<string>();
        private int _next;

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

            for (int guest = 0; guest < _guests.Count; guest++)
            {
                Color color = colorOf(_guests[guest]);
                _pixels[GuestFrom + guest] = isLinear ? color.linear : color;
            }

            Upload();
        }

        public int GuestSlot(string countryId, Color color)
        {
            int guest = _guests.IndexOf(countryId);
            if (guest < 0)
            {
                guest = _guests.Count < GuestSlots ? _guests.Count : _next++ % GuestSlots;
                _guests.RemoveRange(guest, Mathf.Min(1, _guests.Count - guest));
                _guests.Insert(guest, countryId);
                _pixels[GuestFrom + guest] = color.linear;
                Upload();
            }

            return GuestFrom + guest;
        }

        private void Upload()
        {
            Texture.SetPixels32(_pixels);
            Texture.Apply(false);
        }
    }
}
