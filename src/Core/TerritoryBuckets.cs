using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    internal sealed class TerritoryBuckets : Forkable
    {
        private Dictionary<string, List<string>> _lists;
        private HashSet<string>? _owned;

        public TerritoryBuckets()
        {
            _lists = new Dictionary<string, List<string>>();
        }

        private TerritoryBuckets(TerritoryBuckets source)
        {
            _lists = new Dictionary<string, List<string>>(source._lists);
            _owned = new HashSet<string>();
        }

        public TerritoryBuckets Clone()
        {
            return new TerritoryBuckets(this);
        }

        public IReadOnlyList<string> Get(string countryId)
        {
            return _lists.TryGetValue(countryId, out List<string>? list) ? list : Array.Empty<string>();
        }

        public int Count(string countryId)
        {
            return _lists.TryGetValue(countryId, out List<string>? list) ? list.Count : 0;
        }

        public void Add(string countryId, string provinceId)
        {
            EnsureOwned(countryId).Add(provinceId);
        }

        public void Move(string fromId, string toId, string provinceId)
        {
            if (fromId == toId)
            {
                return;
            }

            EnsureOwned(fromId).Remove(provinceId);
            EnsureOwned(toId).Add(provinceId);
        }

        protected internal override void Rewire(ForkMap map)
        {
            _lists = map.CopyEach(_lists, list => list.ToList());
            _owned = _owned == null ? null : map.Copy(_owned);
        }

        private List<string> EnsureOwned(string countryId)
        {
            if (!_lists.TryGetValue(countryId, out List<string>? list))
            {
                list = new List<string>();
                _lists[countryId] = list;
                _owned?.Add(countryId);
                return list;
            }

            if (_owned != null && _owned.Add(countryId))
            {
                list = new List<string>(list);
                _lists[countryId] = list;
            }

            return list;
        }
    }
}
