using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GS.Core
{
    public sealed class SlotTable<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
        where TKey : notnull
    {
        private readonly Dictionary<TKey, int> _places;
        private readonly List<(bool IsUsed, KeyValuePair<TKey, TValue> Item)> _slots;
        private readonly List<int> _free;

        public SlotTable()
        {
            _places = new Dictionary<TKey, int>();
            _slots = new List<(bool IsUsed, KeyValuePair<TKey, TValue> Item)>();
            _free = new List<int>();
        }

        private SlotTable(SlotTable<TKey, TValue> source)
        {
            _places = new Dictionary<TKey, int>(source._places);
            _slots = new List<(bool IsUsed, KeyValuePair<TKey, TValue> Item)>(source._slots);
            _free = new List<int>(source._free);
        }

        public int Count => _places.Count;

        public IEnumerable<TKey> Keys => this.Select(item => item.Key);

        public IEnumerable<TValue> Values => this.Select(item => item.Value);

        public TValue this[TKey key]
        {
            get => _slots[_places[key]].Item.Value;
            set => Put(key, value);
        }

        public SlotTable<TKey, TValue> Clone() => new SlotTable<TKey, TValue>(this);

        public SlotTable<TKey, TValue> CloneWith(Func<TValue, TValue> copyValue)
        {
            Func<TValue, TValue> maker = copyValue ?? throw new ArgumentNullException(nameof(copyValue));
            SlotTable<TKey, TValue> clone = Clone();
            foreach (KeyValuePair<TKey, TValue> item in this)
            {
                clone[item.Key] = maker(item.Value);
            }

            return clone;
        }

        public SlotTable<TKey, TValue> Packed()
        {
            var packed = new SlotTable<TKey, TValue>();
            foreach (KeyValuePair<TKey, TValue> item in this)
            {
                packed[item.Key] = item.Value;
            }

            return packed;
        }

        public bool ContainsKey(TKey key) => _places.ContainsKey(key);

        public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            bool isKnown = _places.TryGetValue(key, out int place);
            value = isKnown ? _slots[place].Item.Value : default!;
            return isKnown;
        }

        public bool Remove(TKey key)
        {
            if (!_places.TryGetValue(key, out int place))
            {
                return false;
            }

            _places.Remove(key);
            _slots[place] = default;
            _free.Add(place);
            return true;
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            for (int place = 0; place < _slots.Count; place++)
            {
                if (_slots[place].IsUsed)
                {
                    yield return _slots[place].Item;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private void Put(TKey key, TValue value)
        {
            if (!_places.TryGetValue(key, out int place))
            {
                place = TakePlace();
                _places[key] = place;
            }

            _slots[place] = (true, new KeyValuePair<TKey, TValue>(key, value));
        }

        private int TakePlace()
        {
            if (_free.Count == 0)
            {
                _slots.Add(default);
                return _slots.Count - 1;
            }

            int place = _free[_free.Count - 1];
            _free.RemoveAt(_free.Count - 1);
            return place;
        }
    }
}
