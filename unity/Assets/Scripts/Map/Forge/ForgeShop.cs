using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GS.Unity.Map
{
    internal sealed class ForgeShop
    {
        private const int Workers = 2;
        private const int WorkersMobile = 1;
        private const double FrameMilliseconds = 2.0;

        private static ForgeShop _shared;

        private readonly Stack<ForgeJob> _waiting = new Stack<ForgeJob>();
        private readonly Queue<ForgeJob> _done = new Queue<ForgeJob>();
        private readonly Stopwatch _watch = new Stopwatch();
        private readonly int _workers = Application.isMobilePlatform ? WorkersMobile : Workers;
        private ForgeTools _tools;
        private int _running;

        public static ForgeShop Shared
        {
            get
            {
                if (_shared == null)
                {
                    _shared = new ForgeShop { _tools = ForgeTools.Load() };
                    ForgeTicker.Begin(_shared);
                }

                return _shared;
            }
        }

        public void Add(ForgeJob job)
        {
            lock (_waiting)
            {
                _waiting.Push(job);
                if (_running < _workers)
                {
                    _running++;
                    Task.Run(Drain);
                }
            }
        }

        public void Tick()
        {
            _watch.Restart();
            while (_watch.Elapsed.TotalMilliseconds < FrameMilliseconds && TryTake(out ForgeJob job))
            {
                if (job.Fault != null)
                {
                    Debug.LogException(job.Fault);
                }

                job.Finish();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => _shared = null;

        private bool TryTake(out ForgeJob job)
        {
            lock (_done)
            {
                job = _done.Count > 0 ? _done.Dequeue() : null;
                return job != null;
            }
        }

        private void Drain()
        {
            while (TryPop(out ForgeJob job))
            {
                try
                {
                    job.Work(_tools);
                }
                catch (Exception error)
                {
                    job.Fault = error;
                }

                lock (_done)
                {
                    _done.Enqueue(job);
                }
            }
        }

        private bool TryPop(out ForgeJob job)
        {
            lock (_waiting)
            {
                job = _waiting.Count > 0 ? _waiting.Pop() : null;
                _running -= job == null ? 1 : 0;
                return job != null;
            }
        }
    }
}
