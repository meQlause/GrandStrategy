using System.Collections.Generic;

namespace GS.Unity.Map
{
    internal sealed class CityQueue<TItem>
    {
        private readonly List<Entry> _heap = new List<Entry>();
        private int _pushed;

        public void Push(TItem item, float rank)
        {
            var entry = new Entry(item, rank, _pushed++);
            _heap.Add(entry);
            int slot = _heap.Count - 1;
            while (slot > 0 && entry.IsBefore(_heap[(slot - 1) / 2]))
            {
                _heap[slot] = _heap[(slot - 1) / 2];
                slot = (slot - 1) / 2;
            }

            _heap[slot] = entry;
        }

        public bool TryPop(out TItem item, out float rank)
        {
            if (_heap.Count == 0)
            {
                item = default;
                rank = 0f;
                return false;
            }

            item = _heap[0].Item;
            rank = _heap[0].Rank;
            Entry last = _heap[_heap.Count - 1];
            _heap.RemoveAt(_heap.Count - 1);
            if (_heap.Count > 0)
            {
                Sink(last);
            }

            return true;
        }

        private void Sink(Entry entry)
        {
            int slot = 0;
            while (true)
            {
                int child = (slot * 2) + 1;
                if (child >= _heap.Count)
                {
                    break;
                }

                child += child + 1 < _heap.Count && _heap[child + 1].IsBefore(_heap[child]) ? 1 : 0;
                if (!_heap[child].IsBefore(entry))
                {
                    break;
                }

                _heap[slot] = _heap[child];
                slot = child;
            }

            _heap[slot] = entry;
        }

        private readonly struct Entry
        {
            private readonly int _order;

            public Entry(TItem item, float rank, int order)
            {
                Item = item;
                Rank = rank;
                _order = order;
            }

            public TItem Item { get; }
            public float Rank { get; }

            public bool IsBefore(Entry other)
            {
                return Rank < other.Rank || (Rank == other.Rank && _order < other._order);
            }
        }
    }
}
