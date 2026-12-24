using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Sim
{
    public sealed partial class GameSession
    {
        private const string EventHold = "event";

        private readonly ClockConfig _config = ClockConfig.Load();
        private readonly HashSet<string> _holds = new HashSet<string>();
        private RealtimeClock _clock;
        private bool _resumes;
        private int _speed;

        public event Action PaceChanged;

        public ClockConfig Config => _config;
        public WorldStep Step { get; private set; }
        public int Campaign { get; private set; }
        public int Stamp { get; private set; }
        public double Date => _clock?.Date ?? 0.0;
        public bool IsPaused => _clock == null || _clock.IsPaused;
        public SpeedStep Speed => _config.speeds[_speed];
        public bool CanSlow => _speed > 0;
        public bool CanHurry => _speed < _config.speeds.Length - 1;

        public void Frame(float seconds)
        {
            _clock?.Frame(Mathf.Min(seconds, _config.longestFrameSeconds));
            Forecasts.Tick();
        }

        public void Toggle()
        {
            _holds.Clear();
            _resumes = false;
            Run(IsPaused);
        }

        public void Pause()
        {
            _resumes = false;
            Run(false);
        }

        public void Shift(int steps)
        {
            _speed = Mathf.Clamp(_speed + steps, 0, _config.speeds.Length - 1);
            Run(!IsPaused);
        }

        public void Hold(string reason)
        {
            _resumes |= !IsPaused;
            _holds.Add(reason);
            Run(false);
        }

        public void Release(string reason)
        {
            if (_holds.Remove(reason) && _holds.Count == 0 && _resumes)
            {
                _resumes = false;
                Run(true);
            }
        }

        public void ReleaseEvents()
        {
            if (Sim.Choices.PendingEvents().Count == 0)
            {
                Release(EventHold);
            }
        }

        public bool Order(Func<Simulation, bool> act)
        {
            bool isTaken = _clock.Order(act);
            Stamp++;
            return isTaken;
        }

        public Func<Simulation> Copier()
        {
            RealtimeClock clock = _clock;
            return clock.CopyFront;
        }

        public void AdvanceWeeks(int weeks)
        {
            long end = Week + weeks;
            _clock.Speed = _config.stepsPerSecond;
            while (Week < end)
            {
                _clock.IsPaused = false;
                _clock.Frame(_config.longestFrameSeconds);
                Thread.Sleep(1);
            }

            Run(false);
        }

        public void Close()
        {
            _clock?.Dispose();
            _clock = null;
        }

        private void Begin(Simulation world)
        {
            Close();
            _clock = new RealtimeClock(world, _config.Rules());
            _clock.Shown += (_, args) => Show(args.Step);
            _holds.Clear();
            _resumes = false;
            Campaign++;
            Adopt(_clock.Front);
            Run(false);
            StateChanged?.Invoke();
        }

        private void Show(WorldStep step)
        {
            Adopt(step);
            if (step.Year != null)
            {
                Adopt(step.Year);
            }

            WeekPassed?.Invoke();
            StopForNews(step.News);
            StateChanged?.Invoke();
        }

        private void Adopt(WorldStep step)
        {
            Step = step;
            Sim = step.Shown;
            Week = step.Week;
            Stamp++;
        }

        private void StopForNews(IReadOnlyList<string> news)
        {
            if (news.Count == 0)
            {
                return;
            }

            bool isOnlyEvents = news.All(item => item.StartsWith(NewsKinds.Event, StringComparison.Ordinal));
            if (isOnlyEvents)
            {
                Hold(EventHold);
                return;
            }

            Pause();
        }

        private void Run(bool isRunning)
        {
            _clock.Speed = Speed.weeks;
            _clock.IsPaused = !isRunning;
            PaceChanged?.Invoke();
        }
    }
}
