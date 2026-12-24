using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityWork
    {
        public CityChunk Chunk { get; set; }
        public CityLayout Layout { get; set; }
        public CityJob Job { get; set; }
        public CityScene[] Scenes { get; set; }
        public int KeepSign { get; set; }
        public Task Run { get; set; }
    }

    internal sealed class CityWorks
    {
        private readonly CityAtlas _atlas;
        private readonly int _workers;
        private readonly List<CityWork> _running = new List<CityWork>();
        private readonly Dictionary<Metro, Task<CityLayout>> _layouts = new Dictionary<Metro, Task<CityLayout>>();
        private readonly LinkedList<Metro> _recent = new LinkedList<Metro>();

        public CityWorks(CityAtlas atlas, bool isMobile)
        {
            _atlas = atlas;
            _workers = isMobile ? atlas.Config.view.workersMobile : atlas.Config.view.workers;
        }

        public bool IsFull => _running.Count + CountLayouts() >= _workers;

        public bool TryLayout(Metro metro, out CityLayout layout)
        {
            layout = null;
            if (_layouts.TryGetValue(metro, out Task<CityLayout> task))
            {
                _recent.Remove(metro);
                _recent.AddLast(metro);
                layout = task.IsCompleted ? task.GetAwaiter().GetResult() : null;
                return layout != null;
            }

            if (!IsFull)
            {
                _layouts[metro] = Task.Run(() => Lay(metro));
                _recent.AddLast(metro);
                Trim();
            }

            return false;
        }

        public void Start(CityWork work)
        {
            work.Chunk.Begin();
            work.Run = Task.Run(() => Build(work));
            _running.Add(work);
        }

        public bool TryTake(out CityWork work)
        {
            work = _running.Find(item => item.Run.IsCompleted);
            if (work == null)
            {
                return false;
            }

            _running.Remove(work);
            if (work.Run.Exception != null)
            {
                Debug.LogException(work.Run.Exception);
                work.Chunk.Drop();
                work = null;
            }

            return work != null;
        }

        private CityLayout Lay(Metro metro)
        {
            return CityLayout.Build(new CityPlot(_atlas.Ground, _atlas.Config, _atlas.Metros, metro), _atlas.Routes);
        }

        private void Build(CityWork work)
        {
            if (work.Layout != null)
            {
                CityBuilder.Build(work.Layout, work.Job);
                return;
            }

            CityBuilder.BuildNature(_atlas.Ground, _atlas.Config, _atlas.Routes, work.Job);
        }

        private int CountLayouts()
        {
            int count = 0;
            foreach (Task<CityLayout> task in _layouts.Values)
            {
                count += task.IsCompleted ? 0 : 1;
            }

            return count;
        }

        private void Trim()
        {
            int limit = Math.Max(1, _atlas.Config.view.layouts);
            while (_layouts.Count > limit && _layouts[_recent.First.Value].IsCompleted)
            {
                _layouts.Remove(_recent.First.Value);
                _recent.RemoveFirst();
            }
        }
    }
}
