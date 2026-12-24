using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Research
{
    public sealed class ResearchState : Forkable
    {
        private readonly long _seed;
        private Dictionary<string, double> _focus = new Dictionary<string, double>();
        private Dictionary<string, Dictionary<int, string>> _choices =
            new Dictionary<string, Dictionary<int, string>>();

        private Dictionary<(string Branch, int Tier), Dictionary<string, double>> _realised =
            new Dictionary<(string Branch, int Tier), Dictionary<string, double>>();

        private SlotTable<string, Dictionary<string, double>> _merged =
            new SlotTable<string, Dictionary<string, double>>();

        private StockLedger _knowledge = new StockLedger();

        private ResearchState(long seed)
        {
            _seed = seed;
        }

        public int Level { get; private set; }

        public double Abroad { get; private set; }

        public int UnlockedTiers => _realised.Count;

        public IReadOnlyDictionary<string, double> Focus => _focus;

        public static ResearchState ForCountry(long worldSeed, string countryId)
        {
            long seed = (long)SeededRandom.Split(worldSeed, KeyOf(countryId)).NextBits();
            return new ResearchState(seed);
        }

        public ResearchState Clone()
        {
            var copy = new ResearchState(_seed)
            {
                Level = Level,
                Abroad = Abroad,
                _knowledge = _knowledge.Clone(),
            };
            foreach (KeyValuePair<string, Dictionary<int, string>> item in _choices)
            {
                copy._choices[item.Key] = new Dictionary<int, string>(item.Value);
            }

            foreach (KeyValuePair<(string Branch, int Tier), Dictionary<string, double>> item in _realised)
            {
                copy._realised[item.Key] = new Dictionary<string, double>(item.Value);
            }

            foreach (KeyValuePair<string, double> item in _focus)
            {
                copy._focus[item.Key] = item.Value;
            }

            foreach (KeyValuePair<string, Dictionary<string, double>> item in _merged)
            {
                copy._merged[item.Key] = new Dictionary<string, double>(item.Value);
            }

            return copy;
        }

        public double Knowledge(string branchId) => _knowledge.Get(branchId);

        public void AddKnowledge(string branchId, double amount)
        {
            _knowledge.Add(branchId, amount);
            ClearMerged(branchId);
        }

        public void SetLevel(int level) => Level = level;

        public void SetAbroad(double abroad) => Abroad = abroad;

        public void SetFocus(string branchId, double weight) => _focus[branchId] = weight;

        public SeededRandom StreamFor(string branchId, int tier) => SeededRandom.Split(_seed, KeyOf(branchId), tier);

        public bool HasRealised(string branchId, int tier) => _realised.ContainsKey((branchId, tier));

        public void SetRealised(string branchId, int tier, Dictionary<string, double> gains)
        {
            _realised[(branchId, tier)] = gains;
            ClearMerged(branchId);
        }

        public double Realised(string branchId, int tier, string axis)
        {
            return _realised.TryGetValue((branchId, tier), out Dictionary<string, double>? gains)
                ? gains.GetValueOrDefault(axis)
                : 0.0;
        }

        public void Degrade(string branchId, int tier, double factor)
        {
            if (!_realised.TryGetValue((branchId, tier), out Dictionary<string, double>? gains))
            {
                return;
            }

            foreach (string axis in gains.Keys.ToList())
            {
                gains[axis] *= factor;
            }

            ClearMerged(branchId);
        }

        public bool HasChoice(string branchId, int tier)
        {
            return _choices.TryGetValue(branchId, out Dictionary<int, string>? byTier) && byTier.ContainsKey(tier);
        }

        public int TraditionCount(string branchId, int beforeTier, string direction)
        {
            if (!_choices.TryGetValue(branchId, out Dictionary<int, string>? byTier))
            {
                return 0;
            }

            return byTier.Count(item => item.Key < beforeTier && item.Value == direction);
        }

        public void Choose(string branchId, int tier, string direction)
        {
            if (!_choices.TryGetValue(branchId, out Dictionary<int, string>? byTier))
            {
                byTier = new Dictionary<int, string>();
                _choices[branchId] = byTier;
            }

            byTier[tier] = direction;
            ClearMerged(branchId);
        }

        public IReadOnlyDictionary<int, string> Choices(string branchId)
        {
            return _choices.TryGetValue(branchId, out Dictionary<int, string>? byTier)
                ? byTier
                : new Dictionary<int, string>();
        }

        internal bool TryMerged(string branchId, string axis, out double value)
        {
            value = 0.0;
            return _merged.TryGetValue(branchId, out Dictionary<string, double>? byAxis)
                && byAxis.TryGetValue(axis, out value);
        }

        internal void StoreMerged(string branchId, string axis, double value)
        {
            if (!_merged.TryGetValue(branchId, out Dictionary<string, double>? byAxis))
            {
                byAxis = new Dictionary<string, double>();
                _merged[branchId] = byAxis;
            }

            byAxis[axis] = value;
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _focus = forks.Copy(_focus);
            _choices = forks.CopyEach(_choices, forks.Copy);
            _realised = forks.CopyEach(_realised, forks.Copy);
            _merged = forks.CopyEach(_merged, forks.Copy);
            _knowledge = forks.Fork(_knowledge);
        }

        private static long KeyOf(string text)
        {
            return StableKey.Hash(text ?? throw new ArgumentNullException(nameof(text)));
        }

        private void ClearMerged(string branchId) => _merged.Remove(branchId);
    }
}
