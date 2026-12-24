using System;
using System.Collections.Generic;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarReplay
    {
        private readonly GameSession _session;
        private readonly WarReplayConfig _config;
        private readonly List<WarFrame> _frames = new List<WarFrame>();
        private object _source;
        private List<WarMoment> _upcoming;
        private float _shown;
        private float _rate;
        private float _hold;

        public WarReplay(GameSession session, WarReplayConfig config)
        {
            _session = session;
            _config = config;
            Restart();
        }

        public event Action<WarMoment> Reached;
        public event Action Restarted;

        public WarFrame Current => _frames[0];
        public WarFrame Next => _frames.Count > 1 ? _frames[1] : _frames[0];
        public float Fraction => _shown;
        public bool IsMoving => _frames.Count > 1 || _hold > 0f;
        public bool IsShort { get; private set; }

        public IReadOnlyList<WarMoment> Upcoming => _upcoming ??= WarMomentFinder.Between(Current, Next);

        public void Record()
        {
            if (!ReferenceEquals(_source, _session.Sim) || _session.Sim.CurrentWeek < _frames[^1].Week)
            {
                Restart();
                return;
            }

            _frames.Add(Read());
            _upcoming = _frames.Count == 2 ? null : _upcoming;
        }

        public void Commit()
        {
            if (!ReferenceEquals(_source, _session.Sim))
            {
                Restart();
                return;
            }

            float weeks = _frames.Count - 1 - _shown;
            IsShort = weeks > _config.shortFrom;
            _rate = Mathf.Max(0.05f, weeks / _config.Seconds(weeks));
        }

        public void Advance(float delta)
        {
            float left = delta;
            if (_hold > 0f)
            {
                float used = Mathf.Min(_hold, left);
                _hold -= used;
                left -= used;
            }

            _shown += _frames.Count > 1 ? left * _rate : 0f;
            while (_shown >= 1f && _frames.Count > 1)
            {
                Step();
            }

            _shown = _frames.Count > 1 ? _shown : 0f;
        }

        private void Step()
        {
            IReadOnlyList<WarMoment> moments = Upcoming;
            _frames.RemoveAt(0);
            _upcoming = null;
            _shown -= 1f;
            foreach (WarMoment moment in moments)
            {
                Reached?.Invoke(moment);
                Pause(moment);
            }
        }

        private void Pause(WarMoment moment)
        {
            if (moment.Involves(_session.PlayerCountryId))
            {
                _hold = Mathf.Max(_hold, IsShort ? _config.holdShort : _config.holdLong);
                _shown = 0f;
            }
        }

        private void Restart()
        {
            _source = _session.Sim;
            _frames.Clear();
            _frames.Add(Read());
            _shown = 0f;
            _hold = 0f;
            _upcoming = null;
            Restarted?.Invoke();
        }

        private WarFrame Read() =>
            new WarFrame(_session.Sim.CurrentWeek, _session.Sim.ReadFronts(), _session.Sim.ReadMovedGround());
    }
}
