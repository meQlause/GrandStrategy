using System;
using System.Collections.Generic;

namespace GS.Unity.UI
{
    public sealed class PercentileScale
    {
        private readonly float[] _sorted;
        private readonly int _classes;

        public PercentileScale(IEnumerable<float> values, int classes)
        {
            _sorted = new List<float>(values).ToArray();
            Array.Sort(_sorted);
            _classes = Math.Max(2, classes);
        }

        public int ClassOf(float value)
        {
            if (_sorted.Length == 0)
            {
                return 0;
            }

            int below = LowerBound(value);
            int equal = LowerBound(float.Epsilon + value) - below;
            float middle = (below + (equal * 0.5f)) / _sorted.Length;
            return Math.Min(_classes - 1, (int)(middle * _classes));
        }

        public float Position(float value) => ClassOf(value) / (float)(_classes - 1);

        private int LowerBound(float value)
        {
            int low = 0;
            int high = _sorted.Length;
            while (low < high)
            {
                int mid = (low + high) / 2;
                if (_sorted[mid] < value)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid;
                }
            }

            return low;
        }
    }
}
