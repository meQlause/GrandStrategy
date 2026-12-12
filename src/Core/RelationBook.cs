using System;
using System.Collections.Generic;
using System.Linq;
using PairMap = System.Collections.Generic.Dictionary<(string Holder, string Target), double>;
using PairSet = System.Collections.Generic.HashSet<(string Holder, string Target)>;

namespace GS.Core
{
    public sealed class RelationBook
    {
        private readonly RelationBook? _fallback;
        private readonly bool _trackHistory;
        private readonly List<string> _ids;
        private readonly PairMap _values;
        private readonly PairMap _baselines;
        private readonly PairSet _dirty = new PairSet();
        private readonly List<(string Holder, string Target)> _settled = new List<(string, string)>();
        private PairMap _start;
        private PairMap _before;
        private RelationTally _year;
        private RelationTally _last;

        public RelationBook(RelationRules rules, IEnumerable<string> ids)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _ids = (ids ?? throw new ArgumentNullException(nameof(ids))).ToList();
            _values = new PairMap();
            _baselines = new PairMap();
            RelationPairOps.InitAll(_ids, Rules, _values, _baselines);
            RelationPairOps.SeedDirty(_values, _baselines, _dirty);
            _start = new PairMap(_values);
            _before = new PairMap(_values);
            _year = new RelationTally();
            _last = new RelationTally();
            _trackHistory = true;
        }

        private RelationBook(RelationBook source, bool trackHistory, IEnumerable<string>? activeIds)
        {
            Rules = source.Rules;
            _ids = activeIds == null ? source._ids : activeIds.Distinct().ToList();
            _values = new PairMap();
            _baselines = source._baselines;
            RelationPairOps.CopyAll(_ids, source, _values);
            if (activeIds == null)
            {
                _dirty = new PairSet(source._dirty);
            }
            else
            {
                _dirty = new PairSet(_values.Keys);
            }

            _start = trackHistory ? Filter(source._start) : new PairMap();
            _before = trackHistory ? Filter(source._before) : new PairMap();
            _year = trackHistory ? source._year.Copy() : new RelationTally();
            _last = trackHistory ? source._last.Copy() : new RelationTally();
            _trackHistory = trackHistory;
            _fallback = activeIds == null ? source._fallback : source;
        }

        public RelationRules Rules { get; }

        public IReadOnlyList<string> Ids => _ids;

        public RelationBook Clone() => new RelationBook(this, true, null);

        public RelationBook ForkForForecast(IEnumerable<string> activeIds) => new RelationBook(this, false, activeIds);

        public void Register(string countryId)
        {
            if (_ids.Contains(countryId))
            {
                return;
            }

            foreach (string other in _ids)
            {
                AddPair(countryId, other);
                AddPair(other, countryId);
            }

            _ids.Add(countryId);
        }

        public double Get(string holder, string target)
        {
            if (holder == target)
            {
                return 0.0;
            }

            return _values.TryGetValue((holder, target), out double value)
                ? value
                : _fallback?.Get(holder, target) ?? 0.0;
        }

        public double Mean(string first, string second) => (Get(first, second) + Get(second, first)) / 2.0;

        public double Extra(string first, string second) => Rules.Extra(Mean(first, second));

        public void Nudge(string holder, string target, RelationCause cause)
        {
            RelationCause added = cause ?? throw new ArgumentNullException(nameof(cause));
            var key = (holder, target);
            _values[key] = RelationRules.Clamp(Get(holder, target) + added.Amount);
            _dirty.Add(key);
            if (_trackHistory)
            {
                _year.Add(holder, target, added);
            }
        }

        public void Settle()
        {
            _settled.Clear();
            foreach ((string Holder, string Target) key in _dirty)
            {
                SettlePair(key);
            }

            for (int index = 0; index < _settled.Count; index++)
            {
                _dirty.Remove(_settled[index]);
            }
        }

        public void CloseYear()
        {
            if (!_trackHistory)
            {
                return;
            }

            _before = _start;
            _start = new PairMap(_values);
            _last = _year;
            _year = new RelationTally();
        }

        public RelationReading Read(string holder, string target)
        {
            double now = Get(holder, target);
            if (!_before.TryGetValue((holder, target), out double before) && _fallback != null)
            {
                return _fallback.Read(holder, target);
            }

            before = holder == target ? 0.0 : before;
            RelationCause? cause = _last.Top(holder, target, Math.Sign(now - before));
            return new RelationReading(now, Rules.BandOf(now), before, cause);
        }

        public double Reciprocity(string id) => RelationPairOps.AverageOthers(this, id, false);

        public double Hostility(string id) => RelationPairOps.AverageOthers(this, id, true);

        private void SettlePair((string Holder, string Target) key)
        {
            double baseline = _baselines.TryGetValue(key, out double found) ? found : Baseline(key.Holder, key.Target);
            double current = _values[key];
            double next = Rules.Drift(current, baseline);
            double delta = next - current;
            if (Math.Abs(delta) > 1e-15)
            {
                _values[key] = next;
                if (_trackHistory)
                {
                    _year.Add(key.Holder, key.Target, new RelationCause(RelationKinds.Recovery, string.Empty, delta));
                }
            }

            if (Math.Abs(next - baseline) <= 1e-12 && Math.Abs(delta) <= 1e-12)
            {
                _settled.Add(key);
            }
        }

        private double Baseline(string holder, string target) => Rules.Start(holder, target).Baseline;

        private void AddPair(string holder, string target)
        {
            var key = (holder, target);
            RelationStart start = Rules.Start(holder, target);
            _values[key] = start.Initial;
            _baselines[key] = start.Baseline;
            _start[key] = start.Initial;
            _before[key] = start.Initial;
            if (Math.Abs(start.Initial - start.Baseline) > 1e-12)
            {
                _dirty.Add(key);
            }
        }

        private PairMap Filter(PairMap source) => _values.Keys.ToDictionary(key => key, key => source[key]);
    }
}
