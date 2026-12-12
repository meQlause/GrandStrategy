using System.Collections.Generic;

namespace GS.Unity.Map
{
    public sealed class ForestGroups
    {
        public const int Tropical = 0;
        public const int Temperate = 1;
        public const int Boreal = 2;
        public const int Plantation = 3;
        private const int BiomeCount = 4;

        private readonly int[] _offsets = new int[BiomeCount];
        private readonly int[] _counts = new int[BiomeCount];

        public ForestGroups(ForestKitConfig config)
        {
            var names = new List<string>();
            Add(names, Tropical, config.tropical);
            Add(names, Temperate, config.temperate);
            Add(names, Boreal, config.boreal);
            Add(names, Plantation, config.plantation);
            Names = names;
        }

        public IReadOnlyList<string> Names { get; }

        public int Pick(int biome, uint hash)
        {
            int count = _counts[biome];
            return count == 0 ? -1 : _offsets[biome] + (int)(hash % (uint)count);
        }

        public bool IsPlantation(int group)
        {
            return _counts[Plantation] > 0 && group >= _offsets[Plantation];
        }

        private void Add(List<string> names, int biome, string[] models)
        {
            _offsets[biome] = names.Count;
            _counts[biome] = models.Length;
            names.AddRange(models);
        }
    }
}
