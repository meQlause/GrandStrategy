using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarBanners
    {
        private const int Cols = 12;
        private const int Rows = 5;
        private const float Tall = 0.62f;
        private const float Stay = 16f;
        private const float RaiseSeconds = 0.9f;
        private const int Most = 10;

        private readonly WarMesh _mesh = new WarMesh("WarBanners", "AtlasWarBanner");
        private readonly List<Banner> _banners = new List<Banner>();

        public void Clear() => _banners.Clear();

        public void Raise(Vector3 spot, Vector4 color)
        {
            if (_banners.Count >= Most)
            {
                _banners.RemoveAt(0);
            }

            _banners.Add(new Banner { Spot = spot, Color = color });
        }

        public void Draw(WarView view)
        {
            if (_banners.Count == 0)
            {
                return;
            }

            _mesh.Clear();
            float size = Mathf.Clamp(view.Unit * 2.1f, view.UnitsPerPoint * 34f, view.UnitsPerPoint * 110f);
            for (int index = _banners.Count - 1; index >= 0; index--)
            {
                Banner banner = _banners[index];
                banner.Age += view.Delta;
                _banners[index] = banner;
                if (banner.Age > Stay)
                {
                    _banners.RemoveAt(index);
                    continue;
                }

                float shown = Mathf.Clamp01(banner.Age * 3f) * Mathf.Clamp01((Stay - banner.Age) * 2f);
                Build(banner, size * shown, view);
            }

            _mesh.Upload();
            _mesh.Draw();
        }

        private void Build(Banner banner, float size, WarView view)
        {
            float share = Mathf.Clamp01(banner.Age / RaiseSeconds);
            float raise = 0.25f + (1f - Mathf.Pow(1f - share, 3f)) * 0.92f;
            Vector3 right = view.Camera.transform.right;
            AddPole(banner, size, right);
            int first = _mesh.Count;
            for (int row = 0; row <= Rows; row++)
            {
                for (int col = 0; col <= Cols; col++)
                {
                    float across = col / (float)Cols;
                    float along = row / (float)Rows;
                    float phase = across * 7f - view.Time * 6.5f;
                    float wave = Mathf.Sin(phase) * 0.075f * across;
                    float drop = along * Tall + raise - 0.06f * across + wave * 0.35f;
                    Vector3 spot = banner.Spot + (right * across + Vector3.up * drop) * size;
                    spot += Vector3.forward * (wave * size);
                    var shape = new Vector4(across, along, Mathf.Cos(phase) * across, 0f);
                    _mesh.Add(spot, banner.Color, shape, Vector4.zero);
                }
            }

            for (int cell = 0; cell < Cols * Rows; cell++)
            {
                int corner = first + cell / Cols * (Cols + 1) + cell % Cols;
                _mesh.Triangle(corner, corner + Cols + 1, corner + 1);
                _mesh.Triangle(corner + 1, corner + Cols + 1, corner + Cols + 2);
            }
        }

        private void AddPole(Banner banner, float size, Vector3 right)
        {
            Vector3 half = right * (size * 0.022f);
            Vector3 top = banner.Spot + Vector3.up * (size * 1.86f);
            int first = _mesh.Add(banner.Spot - half, banner.Color, new Vector4(0f, 0f, 0f, 1f), Vector4.zero);
            _mesh.Add(banner.Spot + half, banner.Color, new Vector4(1f, 0f, 0f, 1f), Vector4.zero);
            _mesh.Add(top - half, banner.Color, new Vector4(0f, 1f, 0f, 1f), Vector4.zero);
            _mesh.Add(top + half, banner.Color, new Vector4(1f, 1f, 0f, 1f), Vector4.zero);
            _mesh.Quad(first);
        }

        private struct Banner
        {
            public Vector3 Spot;
            public Vector4 Color;
            public float Age;
        }
    }
}
