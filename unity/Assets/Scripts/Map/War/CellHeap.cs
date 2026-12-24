using System;

namespace GS.Unity.Map
{
    internal sealed class CellHeap
    {
        private float[] _keys = new float[1024];
        private int[] _items = new int[1024];

        public int Count { get; private set; }

        public void Clear() => Count = 0;

        public void Push(int item, float key)
        {
            if (Count == _items.Length)
            {
                Array.Resize(ref _items, Count * 2);
                Array.Resize(ref _keys, Count * 2);
            }

            int slot = Count++;
            while (slot > 0 && _keys[(slot - 1) / 2] > key)
            {
                _keys[slot] = _keys[(slot - 1) / 2];
                _items[slot] = _items[(slot - 1) / 2];
                slot = (slot - 1) / 2;
            }

            _keys[slot] = key;
            _items[slot] = item;
        }

        public int Pop(out float key)
        {
            int top = _items[0];
            key = _keys[0];
            Count--;
            Sink(_items[Count], _keys[Count]);
            return top;
        }

        private void Sink(int item, float key)
        {
            int slot = 0;
            int child = 1;
            while (child < Count)
            {
                child += child + 1 < Count && _keys[child + 1] < _keys[child] ? 1 : 0;
                if (_keys[child] >= key)
                {
                    break;
                }

                _keys[slot] = _keys[child];
                _items[slot] = _items[child];
                slot = child;
                child = slot * 2 + 1;
            }

            _keys[slot] = key;
            _items[slot] = item;
        }
    }
}
