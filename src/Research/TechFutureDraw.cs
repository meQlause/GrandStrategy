using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Needs = System.Collections.Generic.IReadOnlyList<System.Collections.Generic.IReadOnlyList<string>>;

namespace GS.Research
{
    internal sealed class TechFutureDraw
    {
        private const long StreamKey = 0x7E5EA7C4L;
        private const string AliveKey = "alive_";

        private readonly TechContent _content;
        private readonly TechFuture _rules;
        private readonly long _seed;
        private readonly Dictionary<string, TechFamily> _families;
        private readonly Dictionary<string, string> _firsts = new Dictionary<string, string>();
        private readonly Dictionary<string, double> _turns = new Dictionary<string, double>();

        public TechFutureDraw(TechContent content, long seed)
        {
            _content = content;
            _rules = content.Rules.Future;
            _seed = seed;
            _families = content.Families.ToDictionary(item => item.FamilyId);
        }

        public List<TechDefinition> Draw()
        {
            var found = new List<TechDefinition>();
            foreach (IGrouping<string, TechFamily> branch in _content.Families.GroupBy(item => item.Place.BranchId))
            {
                TakeTurns(branch.Where(IsAlive).ToList(), StreamOf(branch.Key));
            }

            foreach (TechFamily family in _content.Families.Where(item => _turns.ContainsKey(item.FamilyId)))
            {
                Grow(family, StreamOf(family.FamilyId), found);
            }

            found.AddRange(_content.Technologies.Select(Drift));
            return found.Select(Link).ToList();
        }

        private static List<TItem> Shuffle<TItem>(IReadOnlyList<TItem> items, SeededRandom stream) =>
            items
                .Select(item => (Item: item, Key: stream.NextDouble()))
                .OrderBy(pair => pair.Key)
                .Select(pair => pair.Item)
                .ToList();

        private bool IsAlive(TechFamily family) =>
            StreamOf(AliveKey + family.FamilyId).NextDouble() < _rules.AliveShare;

        private void TakeTurns(IReadOnlyList<TechFamily> families, SeededRandom stream)
        {
            List<TechFamily> order = Shuffle(families, stream);
            for (int turn = 0; turn < order.Count; turn++)
            {
                double share = (turn + stream.NextDouble()) / order.Count;
                _turns[order[turn].FamilyId] = Math.Pow(share, _rules.StartBend);
            }
        }

        private void Grow(TechFamily family, SeededRandom stream, List<TechDefinition> found)
        {
            double opens = _content.Branches.First(item => item.BranchId == family.Place.BranchId).OpensAt;
            double year = Math.Max(opens, _rules.FirstYear) + (_turns[family.FamilyId] * Span(opens));
            string? previous = null;
            foreach (TechName name in Shuffle(family.Names, stream))
            {
                if (year > _rules.LastYear)
                {
                    return;
                }

                double risk = name.IsRisky ? _rules.RiskyChance : _rules.DeadChance;
                found.Add(
                    new TechDefinition(name.TechId, name.Name, family.Place, year)
                    {
                        Design = family.Design,
                        Needs = previous == null ? family.Needs : new[] { new[] { previous } },
                        IsVisible = family.IsVisible,
                        IsDeadEnd = stream.NextDouble() < risk,
                        IsFixed = false,
                    }
                );
                _firsts.TryAdd(family.FamilyId, name.TechId);
                previous = name.TechId;
                year += stream.NextRange(_rules.ShortStep, _rules.LongStep);
            }
        }

        private double Span(double opens) => opens > _rules.FirstYear ? _rules.StartSpan / 2.0 : _rules.StartSpan;

        private TechDefinition Drift(TechDefinition item)
        {
            if (item.Year < _rules.DriftFrom)
            {
                return item;
            }

            return item.Moved(item.Year + StreamOf(item.TechId).NextRange(-_rules.Drift, _rules.Drift));
        }

        private TechDefinition Link(TechDefinition item)
        {
            item = item.Moved(item.Year);
            item.Needs = Resolve(item.Needs);
            return item;
        }

        private List<IReadOnlyList<string>> Resolve(Needs needs) =>
            needs
                .Select(group => (IReadOnlyList<string>)group.Select(Resolve).Where(id => id.Length > 0).ToList())
                .Where(group => group.Count > 0)
                .ToList();

        private string Resolve(string need) =>
            _families.ContainsKey(need) ? _firsts.GetValueOrDefault(need, string.Empty) : need;

        private SeededRandom StreamOf(string key) => SeededRandom.Split(_seed, StreamKey, StableKey.Hash(key));
    }
}
