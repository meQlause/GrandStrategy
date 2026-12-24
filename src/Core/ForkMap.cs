using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GS.Core
{
    public sealed class ForkMap
    {
        private readonly Dictionary<object, object> _copies = new Dictionary<object, object>(new SameObject());

        [return: NotNullIfNotNull("source")]
        public TItem? Fork<TItem>(TItem? source)
            where TItem : Forkable
        {
            if (source == null)
            {
                return null;
            }

            if (_copies.TryGetValue(source, out object? known))
            {
                return (TItem)known;
            }

            var copy = (TItem)source.Duplicate();
            _copies.Add(source, copy);
            copy.Rewire(this);
            return copy;
        }

        public Dictionary<TKey, TValue> Copy<TKey, TValue>(Dictionary<TKey, TValue> source)
            where TKey : notnull => Copy(source, item => new Dictionary<TKey, TValue>(item, item.Comparer));

        public SlotTable<TKey, TValue> Copy<TKey, TValue>(SlotTable<TKey, TValue> source)
            where TKey : notnull => Copy(source, item => item.Clone());

        public HashSet<TItem> Copy<TItem>(HashSet<TItem> source) =>
            Copy(source, item => new HashSet<TItem>(item, item.Comparer));

        public SortedSet<TItem> Copy<TItem>(SortedSet<TItem> source) =>
            Copy(source, item => new SortedSet<TItem>(item, item.Comparer));

        public TItem[] Copy<TItem>(TItem[] source) => Copy(source, item => (TItem[])item.Clone());

        public TItem Copy<TItem>(TItem source, Func<TItem, TItem> copy)
            where TItem : class
        {
            Func<TItem, TItem> maker = copy ?? throw new ArgumentNullException(nameof(copy));
            if (_copies.TryGetValue(source, out object? known))
            {
                return (TItem)known;
            }

            TItem made = maker(source);
            _copies.Add(source, made);
            return made;
        }

        public Dictionary<TKey, TValue> CopyEach<TKey, TValue>(Dictionary<TKey, TValue> book, Func<TValue, TValue> copy)
            where TKey : notnull =>
            Copy(book, item => item.ToDictionary(pair => pair.Key, pair => copy(pair.Value), item.Comparer));

        public SlotTable<TKey, TValue> CopyEach<TKey, TValue>(SlotTable<TKey, TValue> source, Func<TValue, TValue> copy)
            where TKey : notnull => Copy(source, item => item.CloneWith(copy));

        public IReadOnlyDictionary<TKey, TValue> View<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> source)
            where TKey : notnull => source is Dictionary<TKey, TValue> plain ? Copy(plain) : source;
    }
}
