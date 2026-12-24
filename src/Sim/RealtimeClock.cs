using System;
using System.Threading;
using System.Threading.Tasks;

namespace GS.Sim
{
    public sealed class RealtimeClock : IDisposable
    {
        private readonly StepLine _line;
        private readonly WorldRunner _runner;
        private readonly Task _follower;
        private readonly Task _pathfinder;

        public RealtimeClock(Simulation start, ClockRules rules)
        {
            Simulation world = start ?? throw new ArgumentNullException(nameof(start));
            ClockRules pace = rules ?? throw new ArgumentNullException(nameof(rules));
            var costs = new StepCosts(pace);
            _line = new StepLine(new WorldStep(world), pace, costs);
            _runner = new WorldRunner(costs, pace);
            _follower = Work(false);
            _pathfinder = Work(true);
        }

        public event EventHandler<WorldStepEventArgs>? Shown;

        public bool IsPaused { get; set; } = true;

        public double Speed
        {
            get => _line.Speed;
            set => _line.Speed = Math.Max(0.0, value);
        }

        public double Date => _line.Date;

        public WorldStep Front => _line.Front;

        public void Frame(double seconds)
        {
            if (IsPaused)
            {
                return;
            }

            StopOnFailure(_follower);
            StopOnFailure(_pathfinder);
            _line.Advance(seconds);
            while (!IsPaused && _line.TryShowNext())
            {
                Shown?.Invoke(this, new WorldStepEventArgs(_line.Front));
            }
        }

        public bool Order(Func<Simulation, bool> act) =>
            _line.Order(act ?? throw new ArgumentNullException(nameof(act)));

        public Simulation CopyFront() => _line.CopyFront();

        public void Dispose()
        {
            _line.Close();
            Task.WaitAny(Task.WhenAll(_follower, _pathfinder));
            _line.Dispose();
        }

        private void StopOnFailure(Task work)
        {
            if (work.IsFaulted)
            {
                IsPaused = true;
                work.GetAwaiter().GetResult();
            }
        }

        private Task Work(bool isYear)
        {
            const TaskCreationOptions Long = TaskCreationOptions.LongRunning;
            CancellationToken none = CancellationToken.None;
            return Task.Factory.StartNew(() => Prepare(isYear), none, Long, TaskScheduler.Default);
        }

        private void Prepare(bool isYear)
        {
            Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
            StepJob? job = _line.Next(isYear);
            while (job != null)
            {
                Simulation world = _line.Copy(job.Source);
                _line.Deliver(job, _runner.Finish(job, world));
                job = _line.Next(isYear);
            }
        }
    }
}
