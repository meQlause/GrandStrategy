using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace GS.Sim
{
    internal sealed partial class StepLine : IDisposable
    {
        private readonly object _gate = new object();
        private readonly Queue<WorldStep> _ready = new Queue<WorldStep>();
        private readonly Queue<WorldStep> _years = new Queue<WorldStep>();
        private readonly Stopwatch _watch = Stopwatch.StartNew();
        private readonly ClockRules _rules;
        private readonly StepCosts _costs;
        private CancellationTokenSource _stop = new CancellationTokenSource();
        private WorldStep _front;
        private int _branch;
        private bool _isClosed;

        public StepLine(WorldStep front, ClockRules rules, StepCosts costs)
        {
            _front = front;
            _rules = rules;
            _costs = costs;
            _date = front.Week;
        }

        private double Now => _watch.Elapsed.TotalSeconds;

        private WorldStep Tail => _ready.Count > 0 ? _ready.Last() : _front;

        public StepJob? Next(bool isYear)
        {
            lock (_gate)
            {
                while (!_isClosed)
                {
                    StepJob? job = isYear ? PlanYear() : PlanStep();
                    if (job != null)
                    {
                        job.Source.Borrowers++;
                        return job;
                    }

                    Monitor.Wait(_gate, _rules.PollMilliseconds);
                }

                return null;
            }
        }

        public Simulation Copy(WorldStep source)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                return source.Truth.Fork();
            }
            finally
            {
                _costs.SeeFork(watch.Elapsed.TotalSeconds);
                lock (_gate)
                {
                    source.Borrowers--;
                    Monitor.PulseAll(_gate);
                }
            }
        }

        public Simulation CopyFront()
        {
            WorldStep source;
            lock (_gate)
            {
                source = _front;
                source.Borrowers++;
            }

            return Copy(source);
        }

        public void Deliver(StepJob job, WorldStep? step)
        {
            lock (_gate)
            {
                if (step != null && job.Branch == _branch)
                {
                    (job.IsYear ? _years : _ready).Enqueue(step);
                    Monitor.PulseAll(_gate);
                }
            }
        }

        public bool Order(Func<Simulation, bool> act)
        {
            lock (_gate)
            {
                while (_front.Borrowers > 0)
                {
                    Monitor.Wait(_gate);
                }

                bool isTaken = act(_front.Shown);
                act(_front.Truth);
                if (isTaken)
                {
                    DropAhead();
                }

                return isTaken;
            }
        }

        public void Close()
        {
            lock (_gate)
            {
                _isClosed = true;
                DropAhead();
            }
        }

        public void Dispose() => _stop.Dispose();

        private void DropAhead()
        {
            _branch++;
            _ready.Clear();
            _years.Clear();
            _yearDue = null;
            _stop.Cancel();
            _stop = new CancellationTokenSource();
            Monitor.PulseAll(_gate);
        }

        private StepJob? PlanStep()
        {
            long close = StepCosts.NextClose(Tail.Week);
            bool isAtYearEnd = Tail.Week == close - 1;
            if (isAtYearEnd && _years.Count > 0 && _ready.Count < _rules.StepsAhead)
            {
                _ready.Enqueue(_years.Dequeue());
                return PlanStep();
            }

            if (isAtYearEnd || _ready.Count >= _rules.StepsAhead)
            {
                return null;
            }

            int stride = Math.Max(1, (int)Math.Ceiling(_speed / _rules.StepsPerSecond));
            long end = Math.Min(Tail.Week + stride, close - 1);
            _stepDue = Now + _costs.Until(Tail.Week, end);
            return new StepJob(Tail, end, _branch, _stop.Token);
        }

        private StepJob? PlanYear()
        {
            WorldStep source = _years.Count > 0 ? _years.Last() : Tail;
            long close = StepCosts.NextClose(source.Week);
            double cost = _costs.Until(source.Week, close);
            bool isSoon = close - _date < _speed * ((_rules.LeadFactor * cost) + _rules.LeadSeconds);
            if (!isSoon || _years.Count >= _rules.YearsAhead)
            {
                return null;
            }

            _yearDue = Now + cost;
            return new StepJob(source, close, _branch, _stop.Token);
        }
    }
}
