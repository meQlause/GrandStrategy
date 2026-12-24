using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisDirector
    {
        private const float LiveBonus = 0.8f;

        private readonly CrisisBook _book;
        private readonly CrisisTools _tools;
        private readonly Func<string> _playerId;
        private readonly List<CrisisEntry> _entries = new List<CrisisEntry>();
        private readonly Dictionary<string, CrisisEntry> _byKey = new Dictionary<string, CrisisEntry>();
        private readonly HashSet<string> _present = new HashSet<string>();
        private readonly List<CrisisScene> _live = new List<CrisisScene>();
        private int _era;
        private int _version = -1;

        public CrisisDirector(CrisisBook book, CrisisTools tools, Func<string> playerId)
        {
            _book = book;
            _tools = tools;
            _playerId = playerId;
        }

        public IReadOnlyList<CrisisScene> Live => _live;
        public IReadOnlyList<CrisisEntry> Entries => _entries;

        public void Sync()
        {
            if (_version == _book.Version)
            {
                return;
            }

            bool isRestart = _version < 0 || _era != _book.Era;
            if (isRestart)
            {
                _entries.Clear();
                _byKey.Clear();
            }

            _version = _book.Version;
            _era = _book.Era;
            _present.Clear();
            foreach (CrisisCase item in _book.Cases)
            {
                Adopt(item, !isRestart);
            }

            foreach (CrisisEntry entry in _entries)
            {
                entry.IsOver = !_present.Contains(entry.Case.Key);
            }
        }

        public void Rank(CrisisLens lens, float week)
        {
            Retire();
            Locate(lens.Target);
            float reach = lens.Distance * _tools.Config.budget.reach;
            foreach (CrisisEntry entry in _entries)
            {
                float gap = entry.Scene != null ? Vector2.Distance(entry.Spot, lens.Target) : float.MaxValue;
                float bonus = (entry.IsOwn ? _tools.Config.budget.ownBonus : 1f) * (entry.IsLive ? LiveBonus : 1f);
                entry.Rank = gap < reach + entry.Case.Severity ? gap * bonus : float.MaxValue;
            }

            _entries.Sort((first, second) => first.Rank.CompareTo(second.Rank));
            _live.Clear();
            for (int index = 0; index < _entries.Count; index++)
            {
                Choose(_entries[index], index < _tools.Budget.Scenes && _entries[index].Rank < float.MaxValue, week);
            }
        }

        private void Choose(CrisisEntry entry, bool isLive, float week)
        {
            if (isLive && !entry.IsLive && !entry.IsFresh)
            {
                entry.Scene.Jump(week);
            }

            entry.IsLive = isLive;
            entry.IsFresh &= !isLive;
            if (isLive)
            {
                entry.Scene.IsOver = entry.IsOver;
                _live.Add(entry.Scene);
            }
        }

        private void Adopt(CrisisCase item, bool isFresh)
        {
            _present.Add(item.Key);
            if (!_byKey.TryGetValue(item.Key, out CrisisEntry entry))
            {
                entry = new CrisisEntry(item, isFresh);
                _byKey[item.Key] = entry;
                _entries.Add(entry);
            }

            entry.Case = item;
            entry.IsOwn = item.CountryId == _playerId() || item.OtherId == _playerId();
            if (entry.Scene != null)
            {
                entry.Scene.Case = item;
            }
        }

        private void Retire()
        {
            for (int index = _entries.Count - 1; index >= 0; index--)
            {
                CrisisEntry entry = _entries[index];
                if (entry.IsOver && (!entry.IsLive || entry.Scene.IsGone))
                {
                    _byKey.Remove(entry.Case.Key);
                    _entries.RemoveAt(index);
                }
            }
        }

        private void Locate(Vector2 target)
        {
            CrisisEntry next = null;
            float shortest = float.MaxValue;
            foreach (CrisisEntry entry in _entries)
            {
                if (entry.Scene == null)
                {
                    float gap = Vector2.Distance(_tools.Places.Home(entry.Case.CountryId), target);
                    gap = entry.IsOwn ? 0f : gap;
                    next = gap < shortest ? entry : next;
                    shortest = Mathf.Min(shortest, gap);
                }
            }

            if (next != null)
            {
                next.Scene = new CrisisScene(next.Case, _tools);
            }
        }
    }
}
