using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CoastFinder
    {
        private const int Directions = 16;

        private readonly PropTerrain _terrain;
        private readonly float _step;
        private readonly List<Vector4> _hits = new List<Vector4>();

        public CoastFinder(PropTerrain terrain, float step)
        {
            _terrain = terrain;
            _step = step;
        }

        public int Count => _hits.Count;

        public void Probe(Vector3 center, float reach, int seed)
        {
            _hits.Clear();
            float offset = PropHash.Unit(seed, 3, 5) * Mathf.PI * 2f / Directions;
            for (int index = 0; index < Directions; index++)
            {
                float angle = offset + index * Mathf.PI * 2f / Directions;
                var direction = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                float distance = March(center, direction, reach);
                if (distance >= 0f)
                {
                    _hits.Add(new Vector4(direction.x, direction.z, distance, 0f));
                }
            }

            _hits.Sort((left, right) => left.z.CompareTo(right.z));
        }

        public Vector3 DirectionAt(int rank)
        {
            Vector4 hit = _hits[rank];
            return new Vector3(hit.x, 0f, hit.y);
        }

        public float DistanceAt(int rank)
        {
            return _hits[rank].z;
        }

        private float March(Vector3 center, Vector3 direction, float reach)
        {
            for (float along = _step; along <= reach; along += _step)
            {
                Vector3 point = center + direction * along;
                if (!_terrain.IsLand(point.x, point.z))
                {
                    return along - _step;
                }
            }

            return -1f;
        }
    }
}
