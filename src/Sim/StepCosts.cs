using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal sealed class StepCosts
    {
        private const double Memory = 0.8;

        private readonly object _gate = new object();
        private readonly Queue<double> _closes = new Queue<double>();
        private readonly ClockRules _rules;
        private double _fork;
        private double _week;

        public StepCosts(ClockRules rules)
        {
            _rules = rules;
        }

        public static bool IsClosing(long week) => (week + 1) % TickScheduler.WeeksPerYear == 0;

        public static long NextClose(long week) =>
            ((week / TickScheduler.WeeksPerYear) + 1) * TickScheduler.WeeksPerYear;

        public void SeeFork(double seconds)
        {
            lock (_gate)
            {
                _fork = Blend(_fork, seconds);
            }
        }

        public void SeeWeek(long week, double seconds)
        {
            lock (_gate)
            {
                if (!IsClosing(week))
                {
                    _week = Blend(_week, seconds);
                    return;
                }

                _closes.Enqueue(seconds);
                while (_closes.Count > _rules.RememberedCloses)
                {
                    _closes.Dequeue();
                }
            }
        }

        public double Until(long from, long end)
        {
            lock (_gate)
            {
                bool closes = end % TickScheduler.WeeksPerYear == 0;
                double plain = Math.Max(0L, end - from - (closes ? 1L : 0L)) * _week;
                double heaviest = _closes.DefaultIfEmpty(_rules.FirstCloseSeconds).Max();
                return _fork + _fork + plain + (closes ? _rules.CloseMargin * heaviest : 0.0);
            }
        }

        private static double Blend(double known, double seen) =>
            known > 0.0 ? (known * Memory) + (seen * (1.0 - Memory)) : seen;
    }
}
