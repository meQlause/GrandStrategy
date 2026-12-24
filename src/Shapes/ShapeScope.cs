using System;
using System.Collections.Generic;

namespace GS.Shapes
{
    internal sealed class ShapeScope
    {
        private readonly ShapeScope? _parent;
        private Dictionary<string, float>? _values;

        public ShapeScope(IReadOnlyDictionary<string, float> inputs, int seed)
        {
            _values = new Dictionary<string, float>(inputs);
            Seed = seed;
        }

        private ShapeScope(ShapeScope parent)
        {
            _parent = parent;
            Seed = parent.Seed;
        }

        public int Seed { get; }

        public ShapeScope Child() => new ShapeScope(this);

        public void Set(string name, float value)
        {
            _values ??= new Dictionary<string, float>();
            _values[name] = value;
        }

        public float Read(string name)
        {
            for (ShapeScope? scope = this; scope != null; scope = scope._parent)
            {
                if (scope._values != null && scope._values.TryGetValue(name, out float value))
                {
                    return value;
                }
            }

            return 0f;
        }

        public float Random(float key)
        {
            unchecked
            {
                uint hash = (uint)Seed * 2654435761u;
                hash ^= (uint)(int)MathF.Round(key * 64f) * 2246822519u;
                hash = (hash ^ (hash >> 15)) * 3266489917u;
                hash = (hash ^ (hash >> 13)) * 668265263u;
                return ((hash ^ (hash >> 16)) & 0xFFFFFF) / 16777216f;
            }
        }
    }
}
