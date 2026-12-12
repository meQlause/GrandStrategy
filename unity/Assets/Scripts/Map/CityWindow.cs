using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityWindow
    {
        private const int RollSaltOne = 17;
        private const int RollSaltTwo = 3;
        private const float RingPenalty = 1f;

        private readonly List<(int index, float key)> _inside = new List<(int, float)>();
        private readonly Dictionary<int, float> _keys = new Dictionary<int, float>();

        public int Count => _inside.Count;

        public int IndexAt(int rank)
        {
            return _inside[rank].index;
        }

        public bool Has(int index)
        {
            return _keys.ContainsKey(index);
        }

        public float KeyOf(int index)
        {
            return _keys[index];
        }

        public void Collect(IReadOnlyList<Vector3> positions, Rect window, Rect visible)
        {
            _inside.Clear();
            _keys.Clear();
            for (int index = 0; index < positions.Count; index++)
            {
                var spot = new Vector2(positions[index].x, positions[index].z);
                if (!window.Contains(spot))
                {
                    continue;
                }

                float ring = visible.Contains(spot) ? 0f : RingPenalty;
                float key = ring + PropHash.Unit(index, RollSaltOne, RollSaltTwo);
                _inside.Add((index, key));
                _keys[index] = key;
            }

            _inside.Sort((left, right) => left.key.CompareTo(right.key));
        }

        public void Nearest(IReadOnlyList<Vector3> positions, Vector2 center, int limit, List<int> output)
        {
            output.Clear();
            _inside.Sort(
                (left, right) => Gap(positions[left.index], center).CompareTo(Gap(positions[right.index], center))
            );
            for (int rank = 0; rank < _inside.Count && rank < limit; rank++)
            {
                output.Add(_inside[rank].index);
            }
        }

        private static float Gap(Vector3 position, Vector2 center)
        {
            return (new Vector2(position.x, position.z) - center).sqrMagnitude;
        }
    }
}
