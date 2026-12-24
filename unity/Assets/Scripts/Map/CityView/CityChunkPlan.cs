using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityChunkPlan
    {
        private const int Split = 4;
        private const float EaseDown = 0.9f;
        private const float EaseUp = 1.04f;
        private const float EaseRoom = 0.7f;
        private const float EaseLeast = 0.25f;
        private const float Stay = 1.08f;

        private readonly CityAtlas _atlas;
        private readonly bool _isMobile;
        private readonly Dictionary<Metro, CityChunk[]> _cities = new Dictionary<Metro, CityChunk[]>();
        private readonly Dictionary<Vector2Int, CityChunk> _lands = new Dictionary<Vector2Int, CityChunk>();
        private readonly List<CityChunk> _shown = new List<CityChunk>();
        private float _ease = 1f;

        public CityChunkPlan(CityAtlas atlas, bool isMobile)
        {
            _atlas = atlas;
            _isMobile = isMobile;
        }

        public IReadOnlyList<CityChunk> Shown => _shown;

        private CityViewConfig View => _atlas.Config.view;

        public void Refresh(ViewCull cull, Vector3 eye)
        {
            foreach (CityChunk chunk in _shown)
            {
                chunk.View.SetVisible(false);
            }

            _shown.Clear();
            Balance();
            foreach (Metro metro in _atlas.Metros.List.Where(item => item.Bounds.Overlaps(cull.Padded)))
            {
                foreach (CityChunk chunk in ChunksOf(metro))
                {
                    Consider(chunk, cull, eye);
                }
            }

            foreach (CityChunk chunk in LandsIn(cull.Padded))
            {
                Consider(chunk, cull, eye);
            }

            _shown.Sort((left, right) => left.Gap.CompareTo(right.Gap));
            _shown.ForEach(chunk => chunk.View.SetVisible(true));
        }

        public void HideAll()
        {
            _shown.ForEach(chunk => chunk.View.SetVisible(false));
            _shown.Clear();
        }

        public void Forget(float before)
        {
            foreach (CityChunk chunk in _cities.Values.SelectMany(item => item).Concat(_lands.Values))
            {
                if (chunk.IsBuilt && !chunk.IsBusy && chunk.SeenAt < before)
                {
                    chunk.Close();
                }
            }
        }

        private void Balance()
        {
            int most = _isMobile ? View.maxTrianglesMobile : View.maxTriangles;
            int total = CountTriangles();
            if (total > most)
            {
                _ease = Mathf.Max(EaseLeast, _ease * EaseDown);
            }
            else if (total < most * EaseRoom)
            {
                _ease = Mathf.Min(1f, _ease * EaseUp);
            }
        }

        private void Consider(CityChunk chunk, ViewCull cull, Vector3 eye)
        {
            var center = new Vector3(chunk.Window.center.x, 0f, chunk.Window.center.y);
            chunk.Gap = (center - eye).magnitude;
            float full = (_isMobile ? View.fullDistanceMobile : View.fullDistance) * _ease;
            float lite = (_isMobile ? View.liteDistanceMobile : View.liteDistance) * _ease;
            full *= chunk.IsBuilt && chunk.Shown == CityDetail.Full ? Stay : 1f;
            lite *= chunk.IsBuilt && chunk.Shown >= CityDetail.Lite ? Stay : 1f;
            chunk.Wanted = chunk.Gap < full ? CityDetail.Full : CityDetail.Lite;
            chunk.Wanted = chunk.Gap < lite ? chunk.Wanted : CityDetail.Skyline;
            bool isUseful = chunk.Metro != null || chunk.Wanted != CityDetail.Skyline;
            if (isUseful && cull.Sees(center, chunk.Window.width))
            {
                chunk.SeenAt = Time.unscaledTime;
                _shown.Add(chunk);
            }
        }

        private CityChunk[] ChunksOf(Metro metro)
        {
            if (!_cities.TryGetValue(metro, out CityChunk[] chunks))
            {
                chunks = new CityChunk[Split * Split];
                Vector2 size = metro.Bounds.size / Split;
                for (int index = 0; index < chunks.Length; index++)
                {
                    Vector2 low = metro.Bounds.min + Vector2.Scale(new Vector2(index % Split, index / Split), size);
                    chunks[index] = new CityChunk(metro, new Rect(low, size));
                }

                _cities[metro] = chunks;
            }

            return chunks;
        }

        private IEnumerable<CityChunk> LandsIn(Rect window)
        {
            float size = _atlas.Config.nature.chunk;
            for (int row = Mathf.FloorToInt(window.yMin / size); row * size < window.yMax; row++)
            {
                for (int col = Mathf.FloorToInt(window.xMin / size); col * size < window.xMax; col++)
                {
                    var key = new Vector2Int(col, row);
                    if (!_lands.TryGetValue(key, out CityChunk chunk))
                    {
                        chunk = new CityChunk(null, new Rect(new Vector2(col, row) * size, new Vector2(size, size)));
                        _lands[key] = chunk;
                    }

                    yield return chunk;
                }
            }
        }

        private int CountTriangles() => _shown.Sum(chunk => chunk.Triangles);
    }
}
