using System;
using System.Threading;

namespace GS.Sim
{
    internal sealed partial class StepLine
    {
        private const double LastMomentOfAWeek = 0.999;
        private const double ShortestWait = 0.001;

        private double _date;
        private double _speed = 1.0;
        private double _stepDue;
        private double? _yearDue;

        public WorldStep Front
        {
            get
            {
                lock (_gate)
                {
                    return _front;
                }
            }
        }

        public double Date
        {
            get
            {
                lock (_gate)
                {
                    return _date;
                }
            }
        }

        public double Speed
        {
            get => Volatile.Read(ref _speed);
            set => Volatile.Write(ref _speed, value);
        }

        public void Advance(double seconds)
        {
            lock (_gate)
            {
                double next = Math.Min(Tail.Week + LastMomentOfAWeek, _date + (seconds * Rate()));
                _date = Math.Max(_date, next);
            }
        }

        public bool TryShowNext()
        {
            lock (_gate)
            {
                if (_ready.Count == 0 || _date < _ready.Peek().Week)
                {
                    return false;
                }

                _front = _ready.Dequeue();
                Monitor.PulseAll(_gate);
                return true;
            }
        }

        private double Rate()
        {
            long close = StepCosts.NextClose(_front.Week);
            double rate = _speed;
            if (Tail.Week < close - 1)
            {
                rate = Math.Min(rate, (Tail.Week - _date) / Wait(_stepDue));
            }

            if (Tail.Week < close && _years.Count == 0)
            {
                double due = _yearDue ?? Now + _costs.Until(Tail.Week, close);
                rate = Math.Min(rate, (close - _date) / Wait(due));
            }

            return Math.Max(rate, _speed * _rules.SlowestShare);
        }

        private double Wait(double due) => Math.Max(ShortestWait, due - Now);
    }
}
