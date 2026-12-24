using System;

namespace GS.Research
{
    public sealed class TechSet
    {
        private const int Size = 64;

        private readonly TechTree? _tree;
        private readonly ulong[] _bits;

        private TechSet(TechTree? tree, ulong[] bits, int count)
        {
            Count = count;
            _tree = tree;
            _bits = bits;
        }

        public static TechSet Empty { get; } = new TechSet(null, Array.Empty<ulong>(), 0);

        public int Count { get; }

        public static TechSet From(TechTree tree, TechState state)
        {
            TechTree source = tree ?? throw new ArgumentNullException(nameof(tree));
            TechState holder = state ?? throw new ArgumentNullException(nameof(state));
            var bits = new ulong[(source.Nodes.Count + Size - 1) / Size];
            for (int index = 0; index < source.Nodes.Count; index++)
            {
                if (holder.Knows(index) && !source.Nodes[index].Definition.IsDeadEnd)
                {
                    bits[index / Size] |= 1UL << (index % Size);
                }
            }

            return new TechSet(source, bits, holder.KnownCount);
        }

        public bool Knows(string techId)
        {
            int index = _tree?.IndexOf(techId) ?? -1;
            return index >= 0 && (_bits[index / Size] & (1UL << (index % Size))) != 0;
        }
    }
}
