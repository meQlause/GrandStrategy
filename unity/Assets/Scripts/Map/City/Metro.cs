using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class Metro
    {
        private const int GridSalt = 5;

        private readonly List<CityCenter> _centers = new List<CityCenter>();

        public Metro(int index, CityCenter first, float radius)
        {
            Index = index;
            Spot = first.Spot;
            Tier = first.Tier;
            _centers.Add(first);
            var size = new Vector2(radius, radius) * 2f;
            Bounds = new Rect(Spot - (size * 0.5f), size);
            GridAngle = CityHash.At(Spot, GridSalt) * Mathf.PI * 0.5f;
        }

        public int Index { get; }
        public Vector2 Spot { get; }
        public int Tier { get; }
        public Rect Bounds { get; }
        public float GridAngle { get; }
        public IReadOnlyList<CityCenter> Centers => _centers;

        public void Join(CityCenter center) => _centers.Add(center);

        public CityCenter Nearest(Vector2 spot)
        {
            CityCenter best = _centers[0];
            foreach (CityCenter center in _centers)
            {
                best = (center.Spot - spot).sqrMagnitude < (best.Spot - spot).sqrMagnitude ? center : best;
            }

            return best;
        }
    }

    internal readonly struct CityCenter
    {
        public CityCenter(Vector2 spot, int tier)
        {
            Spot = spot;
            Tier = tier;
        }

        public Vector2 Spot { get; }
        public int Tier { get; }
    }
}
