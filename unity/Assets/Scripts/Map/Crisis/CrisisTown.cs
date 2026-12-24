using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal readonly struct TownPost
    {
        public TownPost(Vector2 spot, Vector2 heading, float half)
        {
            Spot = spot;
            Heading = heading;
            Half = half;
        }

        public Vector2 Spot { get; }
        public Vector2 Heading { get; }
        public float Half { get; }
    }

    internal sealed class CrisisTown
    {
        private const float LeastTurn = 24f;
        private const int OpenGates = 8;

        private readonly Dictionary<float, List<TownPost>> _rings = new Dictionary<float, List<TownPost>>();
        private readonly Dictionary<Vector2, List<CityHouse>> _blocks = new Dictionary<Vector2, List<CityHouse>>();
        private readonly CityFind _find;

        public CrisisTown(Vector2 heart, CityFind find)
        {
            Heart = heart;
            Camp = heart;
            _find = find;
        }

        public Vector2 Heart { get; }
        public Vector2 Camp { get; set; }
        public Vector2 CampAxis { get; set; } = Vector2.right;
        public List<Vector2> Stands { get; } = new List<Vector2>();
        public List<TownPost> Queue { get; } = new List<TownPost>();

        public List<TownPost> Ring(float radius)
        {
            if (!_rings.TryGetValue(radius, out List<TownPost> ring))
            {
                ring = _find != null ? Crossings(radius) : Gates(radius);
                _rings[radius] = ring;
            }

            return ring;
        }

        public List<CityHouse> Block(float inner, float radius)
        {
            var key = new Vector2(inner, radius);
            if (!_blocks.TryGetValue(key, out List<CityHouse> block))
            {
                block = _find != null ? _find.Houses.FindAll(house => IsBetween(house, inner, radius)) : new List<CityHouse>();
                block.Sort((first, second) => first.Roll.CompareTo(second.Roll));
                _blocks[key] = block;
            }

            return block;
        }

        private bool IsBetween(CityHouse house, float inner, float radius)
        {
            float gap = Vector2.Distance(house.Spot, Heart);
            return house.Use >= LotUse.House && gap >= inner && gap <= radius;
        }

        private List<TownPost> Crossings(float radius)
        {
            var found = new List<TownPost>();
            foreach (CityStreet street in _find.Streets)
            {
                for (int index = 1; index < street.Line.Count; index++)
                {
                    Vector2 spot = street.Line[index];
                    float before = Vector2.Distance(street.Line[index - 1], Heart) - radius;
                    float after = Vector2.Distance(spot, Heart) - radius;
                    if (before * after <= 0f)
                    {
                        Vector2 heading = (spot - street.Line[index - 1]).normalized * Mathf.Sign(after - before);
                        found.Add(new TownPost(spot, heading, _find.HalfOf(street)));
                    }
                }
            }

            found.Sort((first, second) => second.Half.CompareTo(first.Half));
            return Spread(found);
        }

        private List<TownPost> Spread(List<TownPost> found)
        {
            var kept = new List<TownPost>();
            foreach (TownPost post in found)
            {
                if (!kept.Exists(other => Vector2.Angle(other.Spot - Heart, post.Spot - Heart) < LeastTurn))
                {
                    kept.Add(post);
                }
            }

            return kept;
        }

        private List<TownPost> Gates(float radius)
        {
            var gates = new List<TownPost>();
            for (int index = 0; index < OpenGates; index++)
            {
                Vector2 way = CityLine.Turn(index * Mathf.PI * 2f / OpenGates);
                gates.Add(new TownPost(Heart + way * radius, way, 0f));
            }

            return gates;
        }
    }
}
