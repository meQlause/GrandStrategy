using System;
using System.Collections.Generic;

namespace GS.Shapes
{
    public sealed class NationDesign
    {
        private const float Settled = 0.4f;
        private const int Notches = 2;

        private readonly Dictionary<string, float> _traits = new Dictionary<string, float>();

        internal NationDesign(string countryId, int seed)
        {
            CountryId = countryId;
            Seed = seed;
        }

        public string CountryId { get; }
        public int Seed { get; }
        public int Version { get; private set; }
        public float Facet { get; internal set; }
        public IReadOnlyDictionary<string, float> Traits => _traits;

        internal float Chance(int salt)
        {
            uint mixed = unchecked(((uint)Seed * 2654435761u) ^ ((uint)salt * 2246822519u));
            mixed = unchecked((mixed ^ (mixed >> 15)) * 3266489917u);
            return ((mixed ^ (mixed >> 13)) & 0xFFFF) / 65535f;
        }

        internal void Learn(string trait, float value)
        {
            bool isKnown = _traits.TryGetValue(trait, out float held);
            if (!isKnown || Math.Abs(value - held) > Settled)
            {
                _traits[trait] = MathF.Round(value * Notches) / Notches;
                Version++;
            }
        }
    }
}
