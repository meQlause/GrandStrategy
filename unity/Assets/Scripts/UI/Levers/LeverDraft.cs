using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Unity.UI
{
    internal sealed class LeverDraft
    {
        private readonly SectionContext _context;
        private readonly Dictionary<string, int> _staged = new Dictionary<string, int>();

        public LeverDraft(SectionContext context)
        {
            _context = context;
        }

        public IReadOnlyDictionary<string, int> Staged => _staged;

        public string Opened { get; private set; } = string.Empty;

        public bool TryRange(string target, out LeverRange range) =>
            _context.Sim.LeverRanges.TryGetValue(target, out range) && range.Levels.Count > 0;

        public int Current(string target)
        {
            if (!TryRange(target, out LeverRange range))
            {
                return 0;
            }

            var levers = _context.Session.ReadCountry(_context.Player)?.Actors.Levers;
            if (levers != null && levers.TryGetValue(target, out double value))
            {
                for (int index = 0; index < range.Levels.Count; index++)
                {
                    if (Math.Abs(range.Levels[index] - value) < 0.0001)
                    {
                        return index;
                    }
                }
            }

            return 0;
        }

        public int Shown(string target) => _staged.TryGetValue(target, out int step) ? step : Current(target);

        public bool IsLocked(string target, int step) =>
            step > Current(target) && !_context.Sim.Player.IsLeverOpen(_context.Player, target);

        public void Pick(string target, int step)
        {
            if (IsLocked(target, step))
            {
                return;
            }

            bool isSanction = step > 0 && target.StartsWith("sanction:", StringComparison.Ordinal);
            UiSound.Cue(isSanction ? "tuas:sanksi" : "tuas:takik");
            if (step == Current(target))
            {
                _staged.Remove(target);
            }
            else
            {
                _staged[target] = step;
            }

            _context.Refresh();
        }

        public void Toggle(string target)
        {
            Opened = Opened == target ? string.Empty : target;
            _context.Refresh();
        }

        public void Discard()
        {
            if (_staged.Count > 0)
            {
                UiSound.Cue("tombol:batal");
            }

            _staged.Clear();
            Opened = string.Empty;
        }

        public bool Apply()
        {
            if (
                _staged.Count == 0
                || !_context.Session.Order(world => world.Player.ApplyPolicy(_context.Player, _staged))
            )
            {
                return false;
            }

            _staged.Clear();
            return true;
        }
    }
}
