using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class TerritoryMap : Forkable
    {
        private readonly Dictionary<string, Province> _provinces = new Dictionary<string, Province>();
        private readonly List<string> _order = new List<string>();
        private readonly List<string> _home = new List<string>();
        private readonly Dictionary<string, int> _index = new Dictionary<string, int>();
        private readonly Dictionary<string, List<string>> _seaZones = new Dictionary<string, List<string>>();
        private string[] _owner;
        private string[] _controller;
        private SortedSet<int> _moved;
        private TerritoryBuckets _heldBy;
        private TerritoryBuckets _ownedBy;
        private bool _shared;

        public TerritoryMap(IReadOnlyList<Country> countries)
        {
            _heldBy = new TerritoryBuckets();
            _ownedBy = new TerritoryBuckets();
            foreach (Country country in countries ?? throw new ArgumentNullException(nameof(countries)))
            {
                Register(country);
            }

            _owner = _home.ToArray();
            _controller = _home.ToArray();
            _moved = new SortedSet<int>();
        }

        private TerritoryMap(TerritoryMap source)
        {
            _provinces = source._provinces;
            _order = source._order;
            _home = source._home;
            _index = source._index;
            _seaZones = source._seaZones;
            _owner = source._owner;
            _controller = source._controller;
            _moved = source._moved;
            _heldBy = source._heldBy;
            _ownedBy = source._ownedBy;
            _shared = true;
            if (!source._shared)
            {
                source._shared = true;
            }
        }

        public bool HasMoved => _moved.Count > 0;

        public IEnumerable<string> Moved => _moved.Select(index => _order[index]);

        public void PrepareParallel() => _shared = true;

        public TerritoryMap Clone() => new TerritoryMap(this);

        public Province Province(string provinceId) => _provinces[provinceId];

        public IReadOnlyList<string> CoastalIn(string seaZone) =>
            _seaZones.TryGetValue(seaZone, out List<string>? ids) ? ids : Array.Empty<string>();

        public string Home(string provinceId) => _home[_index[provinceId]];

        public string Owner(string provinceId) => _owner[_index[provinceId]];

        public string Controller(string provinceId) => _controller[_index[provinceId]];

        public void Occupy(string provinceId, string byId) => Hand(provinceId, byId);

        public void Annex(string provinceId, string toId)
        {
            EnsureMutable();
            int idx = _index[provinceId];
            _ownedBy.Move(_owner[idx], toId, provinceId);
            _owner[idx] = toId;
            Hand(provinceId, toId);
        }

        public void Restore(string provinceId) => Hand(provinceId, Owner(provinceId));

        public bool Holds(string countryId) => _heldBy.Count(countryId) > 0;

        public IReadOnlyList<string> HeldBy(string countryId) => _heldBy.Get(countryId);

        public IReadOnlyList<string> OwnedBy(string countryId) => _ownedBy.Get(countryId);

        public IEnumerable<string> Gains(string holderId, string ownerId) =>
            _heldBy.Get(holderId).Where(id => Owner(id) == ownerId);

        public HashSet<string> ProvincesOf(IReadOnlyList<string> activeIds)
        {
            IReadOnlyList<string> ids = activeIds ?? throw new ArgumentNullException(nameof(activeIds));
            var set = new HashSet<string>();
            for (int index = 0; index < ids.Count; index++)
            {
                string id = ids[index];
                set.UnionWith(_heldBy.Get(id));
                set.UnionWith(_ownedBy.Get(id));
            }

            return set;
        }

        public double Score(string selfId, string enemyId) =>
            Gains(selfId, enemyId).Sum(id => _provinces[id].ResourceShare)
            - Gains(enemyId, selfId).Sum(id => _provinces[id].ResourceShare);

        public double Share(string countryId) => _heldBy.Get(countryId).Sum(id => _provinces[id].ResourceShare);

        public bool IsOccupied(string provinceId)
        {
            int idx = _index[provinceId];
            return _controller[idx] != _owner[idx];
        }

        protected internal override void Rewire(ForkMap map)
        {
            _owner = map.Copy(_owner);
            _controller = map.Copy(_controller);
            _moved = map.Copy(_moved);
            _heldBy = map.Fork(_heldBy);
            _ownedBy = map.Fork(_ownedBy);
        }

        private void Register(Country country)
        {
            foreach (Province province in country.Provinces)
            {
                string id = province.ProvinceId;
                _provinces[id] = province;
                _index[id] = _order.Count;
                _order.Add(id);
                _home.Add(country.CountryId);
                _heldBy.Add(country.CountryId, id);
                _ownedBy.Add(country.CountryId, id);
                AddCoastal(province);
            }
        }

        private void AddCoastal(Province province)
        {
            foreach (string zone in province.Traits.SeaZones)
            {
                if (!_seaZones.TryGetValue(zone, out List<string>? ports))
                {
                    ports = new List<string>();
                    _seaZones[zone] = ports;
                }

                ports.Add(province.ProvinceId);
            }
        }

        private void EnsureMutable()
        {
            if (!_shared)
            {
                return;
            }

            _owner = (string[])_owner.Clone();
            _controller = (string[])_controller.Clone();
            _moved = new SortedSet<int>(_moved);
            _heldBy = _heldBy.Clone();
            _ownedBy = _ownedBy.Clone();
            _shared = false;
        }

        private void Hand(string provinceId, string byId)
        {
            EnsureMutable();
            int idx = _index[provinceId];
            string previous = _controller[idx];
            _heldBy.Move(previous, byId, provinceId);
            _controller[idx] = byId;
            bool isMoved = _owner[idx] != _home[idx] || _controller[idx] != _home[idx];
            if (isMoved)
            {
                _moved.Add(idx);
            }
            else
            {
                _moved.Remove(idx);
            }
        }
    }
}
